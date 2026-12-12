namespace FisioMarca.Application.Features.TreatmentPlans.DTOs;

/// <summary>
/// Fila que se enviara al tipo de tabla dbo.TreatmentPlanDetailInput.
/// Los tipos y el orden deben coincidir con el tipo definido en SQL Server.
/// </summary>
public sealed record TreatmentPlanDetailInputDto(
    int ServiceId,
    short SessionsRecommended,
    decimal? FrequencyPerWeek,
    short? RecommendedIntervalDays,
    string? ProfessionalInstructions,
    bool CanCombineInSameAppointment);
