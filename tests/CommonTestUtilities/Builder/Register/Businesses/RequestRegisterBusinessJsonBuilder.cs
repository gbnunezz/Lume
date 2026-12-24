using Bogus;
using CommonTestUtilities.Builder.Entities;
using Lume.Communication.Request.Businesses;
using Lume.Domain.Enum;

namespace CommonTestUtilities.Builder.Register.Businesses;

public static class RequestRegisterBusinessJsonBuilder
{
    public static RequestRegisterBusinessJson Build()
    {
        return new Faker<RequestRegisterBusinessJson>("pt_BR")
            .RuleFor(request => request.ShortName, faker => faker.Company.CompanyName().Length > 60
                ? faker.Company.CompanyName()[..60]
                : faker.Company.CompanyName())
            .RuleFor(request => request.FullName, faker => faker.Company.CompanyName())
            .RuleFor(request => request.Description, faker => faker.Lorem.Sentence().OrNull(faker, 0.2f))
            .RuleFor(request => request.Address, _ => AddressBuilder.Build())
            .RuleFor(request => request.Sector, faker => faker.PickRandom<Sector>())
            .Generate();
    }
}