
using FisioMarca.Application.Features.Catalog.DTOs;

namespace FisioMarca.Application.Features.Catalog.Interfaces;

public interface ICatalogRepository
{
    Task<IReadOnlyList<ServiceListItemDto>> GetServicesAsync(
        int? categoryId,
        string? search,
        bool includeUnpublished,
        CancellationToken cancellationToken);

    Task<int> SaveServiceAsync(
        int? serviceId,
        ServiceSaveRequestDto request,
        CancellationToken cancellationToken);
}
