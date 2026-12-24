using Bogus;
using Lume.Domain.ValueObjects;

namespace CommonTestUtilities.Builder.Entities;

public static class AddressBuilder
{
    private static readonly string[] SupportedCountries = ["BR"];
    private static readonly string[] BrazilianStates =
    [
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA",
        "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN",
        "RS", "RO", "RR", "SC", "SP", "SE", "TO"
    ];

    public static Address Build()
    {
        return new Faker<Address>("pt_BR")
            .RuleFor(address => address.Cep, faker => faker.Random.Int(10_000_000, 99_999_999))
            .RuleFor(address => address.Country, faker => faker.PickRandom(SupportedCountries))
            .RuleFor(address => address.State, faker => faker.PickRandom(BrazilianStates))
            .RuleFor(address => address.City, faker => faker.Address.City())
            .RuleFor(address => address.Neighborhood, faker => faker.Address.County())
            .RuleFor(address => address.Street, faker => faker.Address.StreetName())
            .RuleFor(address => address.Number, faker => faker.Random.Int(1, 9999))
            .RuleFor(address => address.AdditionalInformation, faker => faker.Address.SecondaryAddress().OrNull(faker, 0.4f))
            .Generate();
    }
}