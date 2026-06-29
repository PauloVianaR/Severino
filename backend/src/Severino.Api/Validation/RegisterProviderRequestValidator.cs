using FluentValidation;
using Severino.Api.Contracts.Auth;

namespace Severino.Api.Validation;

public class RegisterProviderRequestValidator : AbstractValidator<RegisterProviderRequest>
{
    public RegisterProviderRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Senha deve conter ao menos uma letra maiuscula.")
            .Matches(@"[a-z]").WithMessage("Senha deve conter ao menos uma letra minuscula.")
            .Matches(@"[0-9]").WithMessage("Senha deve conter ao menos um numero.")
            .Matches(@"[\W_]").WithMessage("Senha deve conter ao menos um caractere especial.");
        RuleFor(x => x.Phone).MaximumLength(20);
        RuleFor(x => x.ServiceRadiusKm).GreaterThan(0).LessThanOrEqualTo(100);

        When(x => x.Address != null, () =>
        {
            RuleFor(x => x.Address!.Street).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Address!.City).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Address!.State).NotEmpty().Length(2);
            RuleFor(x => x.Address!.ZipCode).NotEmpty().MaximumLength(10);
        });
    }
}
