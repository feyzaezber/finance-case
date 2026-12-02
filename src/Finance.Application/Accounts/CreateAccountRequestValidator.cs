using FluentValidation;

namespace Finance.Application.Accounts;

//bu sınıf hesap oluşturma isteğinde gönderilen verileri kontrol ediyor.
public class CreateAccountRequestValidator : AbstractValidator<CreateAccountRequest>
{
    private static readonly string[] SupportedCurrencies = ["TRY", "USD", "EUR"];

    public CreateAccountRequestValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("Müşteri zorunludur.");
        RuleFor(x => x.Currency).NotEmpty().WithMessage("Para birimi zorunludur.")
            .Must(c => SupportedCurrencies.Contains(c))
            .WithMessage("Desteklenen para birimleri: TRY, USD, EUR.");
    }
}
