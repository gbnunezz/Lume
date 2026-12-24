using CommonTestUtilities.Builder.Entities;
using Lume.Application.CommonServices.Validators;
using Lume.Exception.Resources.Address;
using Shouldly;

namespace ValidatorTest.Address;

public class AddressValidatorTest
{
    [Fact]
    public void Success_Address_Validation()
    {
        var address = AddressBuilder.Build();

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeTrue();
        response.Errors.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999_999)]
    [InlineData(100_000_000)]
    public void Failure_Cep_Invalid(int cep)
    {
        var address = AddressBuilder.Build();
        address.Cep = cep;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.CEP_INVALID);
    }

    [Theory]
    [InlineData("         ")]
    [InlineData("")]
    [InlineData(null)]
    public void Failure_Country_Empty(string? country)
    {
        var address = AddressBuilder.Build();
        address.Country = country!;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.COUNTRY_REQUIRED);
    }

    [Theory]
    [InlineData("US")]
    [InlineData("PT")]
    [InlineData("XX")]
    public void Failure_Country_Not_Supported(string country)
    {
        var address = AddressBuilder.Build();
        address.Country = country;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.COUNTRY_NOT_SUPPORTED);
    }

    [Theory]
    [InlineData("         ")]
    [InlineData("")]
    [InlineData(null)]
    public void Failure_State_Empty(string? state)
    {
        var address = AddressBuilder.Build();
        address.State = state!;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.STATE_REQUIRED);
    }

    [Theory]
    [InlineData("XX")]
    [InlineData("NY")]
    [InlineData("Rio Grande")]
    public void Failure_State_Invalid(string state)
    {
        var address = AddressBuilder.Build();
        address.State = state;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.STATE_INVALID);
    }

    [Theory]
    [InlineData("         ")]
    [InlineData("")]
    [InlineData(null)]
    public void Failure_City_Empty(string? city)
    {
        var address = AddressBuilder.Build();
        address.City = city!;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.CITY_REQUIRED);
    }

    [Theory]
    [InlineData("         ")]
    [InlineData("")]
    [InlineData(null)]
    public void Failure_Neighborhood_Empty(string? neighborhood)
    {
        var address = AddressBuilder.Build();
        address.Neighborhood = neighborhood!;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.NEIGHBORHOOD_REQUIRED);
    }

    [Theory]
    [InlineData("         ")]
    [InlineData("")]
    [InlineData(null)]
    public void Failure_Street_Empty(string? street)
    {
        var address = AddressBuilder.Build();
        address.Street = street!;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.STREET_REQUIRED);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Failure_Number_Invalid(int number)
    {
        var address = AddressBuilder.Build();
        address.Number = number;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.NUMBER_GREATER_THAN_ZERO);
    }

    [Fact]
    public void Failure_AdditionalInformation_MaxLength()
    {
        var address = AddressBuilder.Build();
        address.AdditionalInformation = new string('A', 201);

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceAddressErrors.ADDITIONAL_INFORMATION_MAX_LENGTH);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Success_AdditionalInformation_Optional(string? additionalInformation)
    {
        var address = AddressBuilder.Build();
        address.AdditionalInformation = additionalInformation;

        var response = new AddressValidator().Validate(address);

        response.IsValid.ShouldBeTrue();
        response.Errors.ShouldBeEmpty();
    }
}