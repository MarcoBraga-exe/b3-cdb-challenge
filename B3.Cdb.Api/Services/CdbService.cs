using B3.Cdb.Api.DTOs;
using B3.Cdb.Api.Services.Interfaces;

namespace B3.Cdb.Api.Services;

public class CdbService : ICdbService
{
    private readonly ICdbCalculator _cdbCalculator;
    private readonly ITaxCalculator _taxCalculator;

    public CdbService(
        ICdbCalculator cdbCalculator,
        ITaxCalculator taxCalculator)
    {
        _cdbCalculator = cdbCalculator;
        _taxCalculator = taxCalculator;
    }

    public CdbResponseDto Calculate(
        CdbRequestDto request)
    {
        Validate(request);

        var grossAmount =
            _cdbCalculator
                .CalculateGrossAmount(
                    request.InitialValue,
                    request.Months);

        var profit =
            grossAmount -
            request.InitialValue;

        var tax =
            _taxCalculator
                .CalculateTax(
                    profit,
                    request.Months);

        var netAmount =
            grossAmount - tax;

        return new CdbResponseDto
        {
            GrossAmount = grossAmount,
            NetAmount = decimal.Round(
                netAmount,
                2)
        };
    }

    private static void Validate(
        CdbRequestDto request)
    {
        if (request.InitialValue <= 0)
        {
            throw new ArgumentException(
                "Initial value must be positive.");
        }

        if (request.Months <= 1)
        {
            throw new ArgumentException(
                "Months must be greater than one.");
        }
    }
}