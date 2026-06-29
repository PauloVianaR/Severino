using FluentValidation;
using Severino.Api.Contracts.Catalog;

namespace Severino.Api.Validation;

public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(255);
        RuleFor(x => x.Icon).MaximumLength(120);
    }
}
