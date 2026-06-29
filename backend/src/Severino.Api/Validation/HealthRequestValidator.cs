using FluentValidation;

namespace Severino.Api.Validation;

public sealed class HealthRequestValidator : AbstractValidator<string>
{
    public HealthRequestValidator()
    {
        RuleFor(value => value).NotNull();
    }
}