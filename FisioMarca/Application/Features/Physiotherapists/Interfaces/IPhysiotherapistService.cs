using FisioMarca.Application.Features.Physiotherapists.DTOs;

namespace FisioMarca.Application.Features.Physiotherapists.Interfaces;

public interface IPhysiotherapistService
{
    Task<IReadOnlyList<SpecialtyOptionDto>> GetActiveSpecialtiesAsync(
        CancellationToken cancellationToken);

    Task<RegisterPhysiotherapistResponseDto?> RegisterAsync(
        RegisterPhysiotherapistRequestDto request,
        CancellationToken cancellationToken);

    Task<bool> SetBookableAsync(
    int physiotherapistId,
    bool isBookable,
    CancellationToken cancellationToken);
}