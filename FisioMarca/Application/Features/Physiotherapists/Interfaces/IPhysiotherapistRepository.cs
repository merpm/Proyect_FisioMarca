using FisioMarca.Application.Features.Physiotherapists.DTOs;

namespace FisioMarca.Application.Features.Physiotherapists.Interfaces;

public interface IPhysiotherapistRepository
{
    Task<IReadOnlyList<SpecialtyOptionDto>> GetActiveSpecialtiesAsync(
        CancellationToken cancellationToken);

    Task<(int UserId, int PhysiotherapistId)?> RegisterAsync(
        RegisterPhysiotherapistRequestDto request,
        string passwordHash,
        CancellationToken cancellationToken);

    Task<bool> SetBookableAsync(
    int physiotherapistId,
    bool isBookable,
    CancellationToken cancellationToken);
}