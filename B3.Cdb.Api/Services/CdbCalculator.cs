using B3.Cdb.Api.Constants;
using B3.Cdb.Api.Services.Interfaces;

namespace B3.Cdb.Api.Services;

public class CdbCalculator : ICdbCalculator
{
    public decimal CalculateGrossAmount(
        decimal initialValue,
        int months)
    {
        decimal amount = initialValue;

        for (int i = 0; i < months; i++)
        {
            amount *= 1 +
            (
                FinancialConstants.CDI *
                FinancialConstants.TB
            );
        }

        return decimal.Round(amount, 2);
    }
}