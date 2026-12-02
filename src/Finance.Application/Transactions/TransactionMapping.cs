using Finance.Domain.Entities;

namespace Finance.Application.Transactions;

internal static class TransactionMapping
{
    public static TransactionResponse ToResponse(this Transaction t) => new(
        t.Id, t.ReferenceNumber, t.Type, t.Status, t.SourceAccountId, t.DestinationAccountId,
        t.Amount, t.Currency, t.FailureReason, t.CreatedAt, t.CompletedAt);
}
