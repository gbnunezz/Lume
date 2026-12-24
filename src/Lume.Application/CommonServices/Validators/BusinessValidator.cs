using FluentValidation;
using Lume.Communication.Request.Businesses;
using Lume.Exception.Resources.Businesses;

namespace Lume.Application.CommonServices.Validators;

public sealed class BusinessValidator : AbstractValidator<RequestRegisterBusinessJson>
{
    public BusinessValidator()
    {
        RuleFor(business => business.ShortName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ResourceBusinessErrors.BUSINESS_SHORT_NAME_REQUIRED)
            .MaximumLength(60).WithMessage(ResourceBusinessErrors.BUSINESS_SHORT_NAME_MAX_LENGTH);

        RuleFor(business => business.FullName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ResourceBusinessErrors.BUSINESS_FULL_NAME_REQUIRED)
            .MaximumLength(200).WithMessage(ResourceBusinessErrors.BUSINESS_FULL_NAME_MAX_LENGTH);

        RuleFor(business => business.Description)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(500).WithMessage(ResourceBusinessErrors.BUSINESS_DESCRIPTION_MAX_LENGTH);

        RuleFor(business => business.Address)
            .NotNull().WithMessage(ResourceBusinessErrors.ADDRESS_REQUIRED)
            .SetValidator(new AddressValidator());

        RuleFor(business => business.Sector)
            .IsInEnum().WithMessage(ResourceBusinessErrors.SECTOR_INVALID);
    }
}