
using FisioMarca.Application.Features.Catalog.DTOs;
using FisioMarca.Application.Features.Catalog.Interfaces;
using FisioMarca.Domain.Exceptions;

namespace FisioMarca.Application.Features.Catalog.Services;

public sealed class CatalogService : ICatalogService
{
    private static readonly HashSet<string> AllowedServiceTypes =
        new(StringComparer.Ordinal)
        {
            "EVALUATION",
            "TREATMENT",
            "WELLNESS"
        };

    private readonly ICatalogRepository _repository;

    public CatalogService(ICatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ServiceListItemDto>>
        GetPublishedServicesAsync(
            ServiceCatalogQueryDto query,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = string.IsNullOrWhiteSpace(query.Search)
            ? null
            : query.Search.Trim();

        return await _repository.GetServicesAsync(
            query.CategoryId,
            search,
            includeUnpublished: false,
            cancellationToken);
    }

    public async Task<int> SaveServiceAsync(
        int? serviceId,
        ServiceSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var serviceName = request.ServiceName.Trim();
        var serviceType = request.ServiceType.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(serviceName))
        {
            throw new BusinessRuleException(
                "El nombre del servicio es obligatorio.");
        }

        if (!AllowedServiceTypes.Contains(serviceType))
        {
            throw new BusinessRuleException(
                "El tipo de servicio no es valido.");
        }

        if (request.DurationMinutes is < 5 or > 480)
        {
            throw new BusinessRuleException(
                "La duracion debe estar entre 5 y 480 minutos.");
        }

        if (request.Price < 0)
        {
            throw new BusinessRuleException(
                "El precio no puede ser negativo.");
        }

        if (serviceType == "EVALUATION" &&
            request.RequiresActivePlan == true)
        {
            throw new BusinessRuleException(
                "Una evaluacion no puede exigir un plan activo.");
        }

        if (request.IsPublished &&
            (request.Price <= 0 || !request.IsActive))
        {
            throw new BusinessRuleException(
                "Para publicar un servicio debe estar activo y tener un precio mayor que cero.");
        }

        request.ServiceName = serviceName;
        request.ServiceType = serviceType;

        return await _repository.SaveServiceAsync(
            serviceId,
            request,
            cancellationToken);
    }
}
