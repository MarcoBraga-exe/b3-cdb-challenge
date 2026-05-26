using B3.Cdb.Api.Services;
using FluentAssertions;

namespace B3.Cdb.Tests.Services;

public class CdbCalculatorTests
{
    [Fact]
    public void Should_Calculate_Gross_Amount()
    {
        // Arrange
        var calculator =
            new CdbCalculator();

        decimal initialValue = 1000;
        int months = 12;

        // Act
        var result =
            calculator
                .CalculateGrossAmount(
                    initialValue,
                    months);

        // Assert
        result.Should()
            .BeGreaterThan(1000);
    }

    [Theory]
    [InlineData(1000, 2)]
    [InlineData(1000, 6)]
    [InlineData(1000, 12)]
    [InlineData(1000, 36)]
    public void Should_Return_Value_Greater_Than_Initial(
        decimal initialValue,
        int months)
    {
        // Arrange
        var calculator =
            new CdbCalculator();

        // Act
        var result =
            calculator
                .CalculateGrossAmount(
                    initialValue,
                    months);

        // Assert
        result.Should()
            .BeGreaterThan(
                initialValue);
    }
}