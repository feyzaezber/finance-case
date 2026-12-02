using FluentValidation;

namespace Finance.Application.Customers;

//FluentValidation, gelen verinin belirlediğimiz kurallara uygun olup olmadığını kontrol eder.
//Uzunluk sınırları, CustomerConfiguration'daki HasMaxLength değerleriyle aynı. Böylece taşma hatası veritabanına gitmeden API'de yakalanır.
public class SaveCustomerRequestValidator : AbstractValidator<SaveCustomerRequest>
{
    public SaveCustomerRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad zorunludur.")
            .MaximumLength(100).WithMessage("Ad en fazla 100 karakter olabilir.");
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad zorunludur.")
            .MaximumLength(100).WithMessage("Soyad en fazla 100 karakter olabilir.");
        RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta zorunludur.")
            .EmailAddress().WithMessage("E-posta formatı geçersiz.")
            .MaximumLength(255);
        RuleFor(x => x.Phone).MaximumLength(20)
            .WithMessage("Telefon en fazla 20 karakter olabilir.");
    }
}