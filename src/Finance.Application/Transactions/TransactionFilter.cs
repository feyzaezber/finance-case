using Finance.Domain.Enums;

namespace Finance.Application.Transactions;

// Sorgu parametreleri: hepsi opsiyonel
public class TransactionFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public TransactionType? Type { get; init; }
    public decimal? MinAmount { get; init; }
    public decimal? MaxAmount { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string SortBy { get; init; } = "createdAt";   // createdAt | amount
    public string SortDir { get; init; } = "desc";       // asc | desc
}
