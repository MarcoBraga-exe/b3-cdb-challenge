using B3.Cdb.Api.DTOs;
using B3.Cdb.Api.Services.Interfaces;

namespace B3.Cdb.Api.Endpoints;

public static class CdbEndpoints
{
    public static void MapCdbEndpoints(
        this WebApplication app)
    {
       app.MapPost(
    "/cdb/calculate",
    (
        CdbRequestDto request,
        ICdbService cdbService
    ) =>
    {
        var result =
            cdbService.Calculate(
                request);

        return Results.Ok(result);
    })
    .WithName("CalculateCdb");
    }
}