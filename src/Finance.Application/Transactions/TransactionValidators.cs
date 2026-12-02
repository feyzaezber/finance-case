using FluentValidation;

namespace Finance.Application.Transactions;

//Bu dosyanın görevi, API'ye gelen para yatırma, çekme ve transfer isteklerinin işleme alınmadan önce geçerli olup olmadığını kontrol etmek.
internal static class AmountRules
{
    public static IRuleBuilderOptions<T, decimal> MustBeValidAmount<T>(this IRuleBuilder<T, decimal> rule)
        => rule.GreaterThan(0).WithMessage("Tutar sıfırdan büyük olmalıdır.")
               .PrecisionScale(15, 4, true).WithMessage("Tutar en fazla 4 ondalık basamak içerebilir.");
}

public class AccountAmountRequestValidator : AbstractValidator<AccountAmountRequest>
{
    public AccountAmountRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty().WithMessage("Hesap zorunludur.");
        RuleFor(x => x.Amount).MustBeValidAmount();
    }
}

public class TransferRequestValidator : AbstractValidator<TransferRequest>
{
    public TransferRequestValidator()
    {
        RuleFor(x => x.SourceAccountId).NotEmpty().WithMessage("Gönderen hesap zorunludur.");
        RuleFor(x => x.DestinationAccountId).NotEmpty().WithMessage("Alıcı hesap zorunludur.");
        RuleFor(x => x).Must(x => x.SourceAccountId != x.DestinationAccountId)
            .WithMessage("Gönderen ve alıcı hesap aynı olamaz.");
        RuleFor(x => x.Amount).MustBeValidAmount();
    }
}
