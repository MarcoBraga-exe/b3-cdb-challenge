using B3.Cdb.Api.Services;
using FluentAssertions;

namespace B3.Cdb.Tests.Services;

public class TaxCalculatorTests
{
    [Theory]
    [InlineData(100, 6, 22.5)]
    [InlineData(100, 12, 20)]
    [InlineData(100, 24, 17.5)]
    [InlineData(100, 25, 15)]
    public void Should_Calculate_Correct_Tax(
        decimal profit,
        int months,
        decimal expectedTax)
    {
        // Arrange
        var calculator =
            new TaxCalculator();

        // Act
        var result =
            calculator.CalculateTax(
                profit,
                months);

        // Assert
        result.Should()
            .Be(expectedTax);
    }
}