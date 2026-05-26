namespace B3.Cdb.Api.Services.Interfaces;

public interface ICdbCalculator
{
    decimal CalculateGrossAmount(
        decimal initialValue,
        int months
    );
}