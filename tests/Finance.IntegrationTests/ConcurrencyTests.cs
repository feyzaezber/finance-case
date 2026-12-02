using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Finance.IntegrationTests;

public class ConcurrencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private record AccountDto(Guid Id, decimal Balance);
    private record CustomerDto(Guid Id);

    // --- Yardımcı metotlar ---

    private async Task<Guid> CreateAccountAsync(decimal initialBalance)
    {
        var customerResponse = await _client.PostAsJsonAsync("/api/customers", new
        {
            firstName = "Test",
            lastName = "Kullanici",
            email = $"{Guid.NewGuid()}@test.com",
            phone = "5550000000"
        });
        var customer = await customerResponse.Content.ReadFromJsonAsync<CustomerDto>();

        var accountResponse = await _client.PostAsJsonAsync("/api/accounts",
            new { customerId = customer!.Id, currency = "TRY" });
        var account = await accountResponse.Content.ReadFromJsonAsync<AccountDto>();

        var deposit = await _client.PostAsJsonAsync("/api/transactions/deposit",
            new { accountId = account!.Id, amount = initialBalance });
        Assert.Equal(HttpStatusCode.OK, deposit.StatusCode);
        return account.Id;
    }

    private async Task<decimal> GetBalanceAsync(Guid accountId)
    {
        var account = await _client.GetFromJsonAsync<AccountDto>($"/api/accounts/{accountId}");
        return account!.Balance;
    }

    // --- Testler ---

    [Fact]
    public async Task ParallelTransfersInBothDirections_KeepTotalBalanceAndDoNotDeadlock()
    {
        var accountA = await CreateAccountAsync(1000m);
        var accountB = await CreateAccountAsync(1000m);

        // 50 paralel transfer: çift indeksler A->B, tek indeksler B->A (karşılıklı = deadlock riski)
        var tasks = Enumerable.Range(0, 50).Select(i => Task.Run(async () =>
        {
            var (from, to) = i % 2 == 0 ? (accountA, accountB) : (accountB, accountA);
            var response = await _client.PostAsJsonAsync("/api/transactions/transfer",
                new { sourceAccountId = from, destinationAccountId = to, amount = (decimal)(i + 1) });
            return response.StatusCode;
        })).ToArray();

        var statusCodes = await Task.WhenAll(tasks);

        // Hiçbir istek 500 (deadlock vb.) dönmemeli; bakiyeler yeterli olduğu için hepsi 200 olmalı
        Assert.All(statusCodes, code => Assert.Equal(HttpStatusCode.OK, code));

        var balanceA = await GetBalanceAsync(accountA);
        var balanceB = await GetBalanceAsync(accountB);

        Assert.Equal(2000m, balanceA + balanceB);   // para yoktan var olmadı, yok olmadı
        // Sıradan bağımsız beklenen sonuç: A: 1000 - 625 + 650, B: 1000 + 625 - 650
        Assert.Equal(1025m, balanceA);
        Assert.Equal(975m, balanceB);
    }

    [Fact]
    public async Task ParallelWithdrawals_NeverOverdrawAccount()
    {
        var account = await CreateAccountAsync(100m);

        // 100 TL bakiyeden 30 kez 10 TL çekmeye çalış: tam 10'u başarılı olabilir
        var tasks = Enumerable.Range(0, 30).Select(_ => Task.Run(async () =>
        {
            var response = await _client.PostAsJsonAsync("/api/transactions/withdraw",
                new { accountId = account, amount = 10m });
            return response.StatusCode;
        })).ToArray();

        var statusCodes = await Task.WhenAll(tasks);

        Assert.Equal(10, statusCodes.Count(c => c == HttpStatusCode.OK));
        Assert.Equal(20, statusCodes.Count(c => c == HttpStatusCode.UnprocessableEntity));
        Assert.Equal(0m, await GetBalanceAsync(account));
    }
}
