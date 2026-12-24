using CommonTestUtilities.Builder.Register.Businesses;
using Lume.Application.CommonServices.Validators;
using Lume.Domain.Enum;
using Lume.Exception.Resources.Businesses;
using Shouldly;

namespace ValidatorTest.Business;

public class BusinessValidatorTest
{
    [Fact]
    public void Success_Business_Validation()
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeTrue();
        response.Errors.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("         ")]
    [InlineData("")]
    [InlineData(null)]
    public void Failure_ShortName_Empty(string? shortName)
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();
        request.ShortName = shortName!;

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceBusinessErrors.BUSINESS_SHORT_NAME_REQUIRED);
    }

    [Fact]
    public void Failure_ShortName_MaxLength()
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();
        request.ShortName = new string('A', 61);

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceBusinessErrors.BUSINESS_SHORT_NAME_MAX_LENGTH);
    }

    [Theory]
    [InlineData("         ")]
    [InlineData("")]
    [InlineData(null)]
    public void Failure_FullName_Empty(string? fullName)
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();
        request.FullName = fullName!;

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceBusinessErrors.BUSINESS_FULL_NAME_REQUIRED);
    }

    [Fact]
    public void Failure_FullName_MaxLength()
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();
        request.FullName = new string('A', 201);

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceBusinessErrors.BUSINESS_FULL_NAME_MAX_LENGTH);
    }

    [Fact]
    public void Failure_Description_MaxLength()
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();
        request.Description = new string('A', 501);

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceBusinessErrors.BUSINESS_DESCRIPTION_MAX_LENGTH);
    }

    [Fact]
    public void Failure_Address_Null()
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();
        request.Address = null!;

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceBusinessErrors.ADDRESS_REQUIRED);
    }

    [Fact]
    public void Failure_Sector_Invalid()
    {
        var request = RequestRegisterBusinessJsonBuilder.Build();
        request.Sector = (Sector)999;

        var response = new BusinessValidator().Validate(request);

        response.IsValid.ShouldBeFalse();
        response.Errors.ShouldHaveSingleItem()
            .ErrorMessage.ShouldBe(ResourceBusinessErrors.SECTOR_INVALID);
    }
}