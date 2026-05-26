namespace B3.Cdb.Api.Services.Interfaces;

public interface ITaxCalculator
{
    decimal CalculateTax(
        decimal profit,
        int months);
}