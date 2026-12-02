using Finance.Domain.Enums;

namespace Finance.Application.Transactions;

// Yatırma ve çekme aynı alanları taşır, tek kayıt yeterli
public record AccountAmountRequest(Guid AccountId, decimal Amount); //Para yatırma ve çekme için hesap numarası ve tutar alır.

public record TransferRequest(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount); //Gönderen hesap, alıcı hesap ve tutarı alır.

public record TransactionResponse(
    Guid Id, string ReferenceNumber, TransactionType Type, TransactionStatus Status,
    Guid? SourceAccountId, Guid? DestinationAccountId, decimal Amount, string Currency,
    string? FailureReason, DateTime CreatedAt, DateTime? CompletedAt); //Gerçekleşen işlemin bilgilerini dışarıya döndürür.
