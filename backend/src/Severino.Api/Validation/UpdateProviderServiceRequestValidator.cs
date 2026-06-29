using FluentValidation;
using Severino.Api.Contracts.Catalog;

namespace Severino.Api.Validation;

public class UpdateProviderServiceRequestValidator : AbstractValidator<UpdateProviderServiceRequest>
{
    public UpdateProviderServiceRequestValidator()
    {
        RuleFor(x => x.CustomPrice).GreaterThanOrEqualTo(0).When(x => x.CustomPrice.HasValue);
        RuleFor(x => x.CustomRadiusKm).GreaterThanOrEqualTo(0).When(x => x.CustomRadiusKm.HasValue);
    }
}
