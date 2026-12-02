using FluentValidation;

namespace Finance.Application.Transactions;

public class TransactionFilterValidator : AbstractValidator<TransactionFilter>
{
    public TransactionFilterValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("Sayfa en az 1 olmalıdır.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("Sayfa boyutu 1 ile 100 arasında olmalıdır.");
        RuleFor(x => x.SortBy).Must(s => s.ToLowerInvariant() is "createdat" or "amount")
            .WithMessage("Sıralama alanı createdAt veya amount olmalıdır.");
        RuleFor(x => x.SortDir).Must(s => s.ToLowerInvariant() is "asc" or "desc")
            .WithMessage("Sıralama yönü asc veya desc olmalıdır.");
        RuleFor(x => x).Must(x => x.From is null || x.To is null || x.From <= x.To)
            .WithMessage("Başlangıç tarihi bitiş tarihinden büyük olamaz.");
        RuleFor(x => x).Must(x => x.MinAmount is null || x.MaxAmount is null || x.MinAmount <= x.MaxAmount)
            .WithMessage("Minimum tutar maksimum tutardan büyük olamaz.");
    }
}
