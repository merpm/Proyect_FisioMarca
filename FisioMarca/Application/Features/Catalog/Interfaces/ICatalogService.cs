
using FisioMarca.Application.Features.Catalog.DTOs;

namespace FisioMarca.Application.Features.Catalog.Interfaces;

public interface ICatalogService
{
    Task<IReadOnlyList<ServiceListItemDto>> GetPublishedServicesAsync(
        ServiceCatalogQueryDto query,
        CancellationToken cancellationToken);

    Task<int> SaveServiceAsync(
        int? serviceId,
        ServiceSaveRequestDto request,
        CancellationToken cancellationToken);
}
