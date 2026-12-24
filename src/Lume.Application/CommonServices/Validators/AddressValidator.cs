using FluentValidation;
using Lume.Domain.ValueObjects;
using Lume.Exception.Resources.Address;

namespace Lume.Application.CommonServices.Validators;

public sealed class AddressValidator : AbstractValidator<Address>
{
    private static readonly HashSet<string> SupportedCountries =
        new(StringComparer.OrdinalIgnoreCase) { "BR" };

    private static readonly HashSet<string> BrazilianStates =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA",
            "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN",
            "RS", "RO", "RR", "SC", "SP", "SE", "TO"
        };

    public AddressValidator()
    {
        RuleFor(address => address.Cep)
            .InclusiveBetween(1_000_000, 99_999_999)
            .WithMessage(ResourceAddressErrors.CEP_INVALID);

        RuleFor(address => address.Country)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ResourceAddressErrors.COUNTRY_REQUIRED)
            .Must(country => SupportedCountries.Contains(country))
            .WithMessage(ResourceAddressErrors.COUNTRY_NOT_SUPPORTED);

        RuleFor(address => address.State)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ResourceAddressErrors.STATE_REQUIRED)
            .Must(state => BrazilianStates.Contains(state))
            .WithMessage(ResourceAddressErrors.STATE_INVALID);

        RuleFor(address => address.City)
            .NotEmpty().WithMessage(ResourceAddressErrors.CITY_REQUIRED);

        RuleFor(address => address.Neighborhood)
            .NotEmpty().WithMessage(ResourceAddressErrors.NEIGHBORHOOD_REQUIRED);

        RuleFor(address => address.Street)
            .NotEmpty().WithMessage(ResourceAddressErrors.STREET_REQUIRED);

        RuleFor(address => address.Number)
            .GreaterThan(0).WithMessage(ResourceAddressErrors.NUMBER_GREATER_THAN_ZERO);

        RuleFor(address => address.AdditionalInformation)
            .MaximumLength(200)
            .When(address => address.AdditionalInformation is not null)
            .WithMessage(ResourceAddressErrors.ADDITIONAL_INFORMATION_MAX_LENGTH);
    }
}