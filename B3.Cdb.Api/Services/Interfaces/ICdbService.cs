using B3.Cdb.Api.DTOs;

namespace B3.Cdb.Api.Services.Interfaces;

public interface ICdbService
{
    CdbResponseDto Calculate(
        CdbRequestDto request);
}