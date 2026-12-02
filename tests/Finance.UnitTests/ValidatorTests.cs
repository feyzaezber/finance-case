
using Finance.Application.Accounts;
using Finance.Application.Customers;
using Finance.Application.Transactions;
using Xunit;

namespace Finance.UnitTests;

public class ValidatorTests
{
    [Fact]
    public void Transfer_SameAccount_IsInvalid()
    {
        var id = Guid.NewGuid();
        var result = new TransferRequestValidator().Validate(new TransferRequest(id, id, 10m));
        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Transfer_NonPositiveAmount_IsInvalid(double amount)
    {
        var result = new TransferRequestValidator()
            .Validate(new TransferRequest(Guid.NewGuid(), Guid.NewGuid(), (decimal)amount));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Amount_WithMoreThanFourDecimals_IsInvalid()
    {
        var result = new AccountAmountRequestValidator()
            .Validate(new AccountAmountRequest(Guid.NewGuid(), 1.12345m));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Amount_ValidRequest_Passes()
    {
        var result = new AccountAmountRequestValidator()
            .Validate(new AccountAmountRequest(Guid.NewGuid(), 10.5m));
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("TRY", true)]
    [InlineData("USD", true)]
    [InlineData("JPY", false)]
    [InlineData("", false)]
    public void CreateAccount_CurrencyWhitelist(string currency, bool expected)
    {
        var result = new CreateAccountRequestValidator()
            .Validate(new CreateAccountRequest(Guid.NewGuid(), currency));
        Assert.Equal(expected, result.IsValid);
    }

    [Theory]
    [InlineData("ali@test.com", true)]
    [InlineData("gecersiz-eposta", false)]
    [InlineData("", false)]
    public void Customer_EmailFormat(string email, bool expected)
    {
        var result = new SaveCustomerRequestValidator()
            .Validate(new SaveCustomerRequest("Ali", "Veli", email, null));
        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void Filter_InvalidPageSortAndRanges_AreRejected()
    {
        var validator = new TransactionFilterValidator();
        Assert.False(validator.Validate(new TransactionFilter { Page = 0 }).IsValid);
        Assert.False(validator.Validate(new TransactionFilter { PageSize = 101 }).IsValid);
        Assert.False(validator.Validate(new TransactionFilter { SortBy = "id; DROP TABLE" }).IsValid);
        Assert.False(validator.Validate(new TransactionFilter { MinAmount = 10, MaxAmount = 5 }).IsValid);
        Assert.True(validator.Validate(new TransactionFilter()).IsValid);
    }
}

