using FluentValidation;
using Severino.Api.Contracts.Catalog;

namespace Severino.Api.Validation;

public class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequest>
{
    public CreateServiceRequestValidator()
    {
        RuleFor(x => x.CategoryId).Must(x => x > 0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BasePrice).GreaterThanOrEqualTo(0).When(x => x.BasePrice.HasValue);
    }
}

