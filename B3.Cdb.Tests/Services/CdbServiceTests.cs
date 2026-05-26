using B3.Cdb.Api.DTOs;
using B3.Cdb.Api.Services;
using B3.Cdb.Api.Services.Interfaces;
using FluentAssertions;
using Moq;

namespace B3.Cdb.Tests.Services;

public class CdbServiceTests
{
    [Fact]
    public void Should_Calculate_Gross_And_Net_Amount()
    {
        // Arrange
        var cdbCalculatorMock =
            new Mock<ICdbCalculator>();

        var taxCalculatorMock =
            new Mock<ITaxCalculator>();

        cdbCalculatorMock
            .Setup(x =>
                x.CalculateGrossAmount(
                    1000,
                    12))
            .Returns(1200);

        taxCalculatorMock
            .Setup(x =>
                x.CalculateTax(
                    200,
                    12))
            .Returns(40);

        var service =
            new CdbService(
                cdbCalculatorMock.Object,
                taxCalculatorMock.Object);

        var request =
            new CdbRequestDto
            {
                InitialValue = 1000,
                Months = 12
            };

        // Act
        var result =
            service.Calculate(
                request);

        // Assert
        result.GrossAmount
            .Should()
            .Be(1200);

        result.NetAmount
            .Should()
            .Be(1160);
    }

    [Fact]
    public void Should_Throw_Exception_When_Initial_Value_Is_Invalid()
    {
        // Arrange
        var service =
            new CdbService(
                Mock.Of<ICdbCalculator>(),
                Mock.Of<ITaxCalculator>());

        var request =
            new CdbRequestDto
            {
                InitialValue = 0,
                Months = 12
            };

        // Act
        Action action = () =>
            service.Calculate(request);

        // Assert
        action.Should()
            .Throw<ArgumentException>()
            .WithMessage(
                "Initial value must be positive.");
    }

    [Fact]
    public void Should_Throw_Exception_When_Months_Is_Invalid()
    {
        // Arrange
        var service =
            new CdbService(
                Mock.Of<ICdbCalculator>(),
                Mock.Of<ITaxCalculator>());

        var request =
            new CdbRequestDto
            {
                InitialValue = 1000,
                Months = 1
            };

        // Act
        Action action = () =>
            service.Calculate(request);

        // Assert
        action.Should()
            .Throw<ArgumentException>()
            .WithMessage(
                "Months must be greater than one.");
    }
}