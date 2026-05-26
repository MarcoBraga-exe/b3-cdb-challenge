using B3.Cdb.Api.Services.Interfaces;

namespace B3.Cdb.Api.Services;

public class TaxCalculator : ITaxCalculator
{
    public decimal CalculateTax(
        decimal profit,
        int months)
    {
        decimal taxRate = months switch
        {
            <= 6 => 0.225m,
            <= 12 => 0.20m,
            <= 24 => 0.175m,
            _ => 0.15m
        };

        return decimal.Round(
            profit * taxRate,
            2);
    }
}