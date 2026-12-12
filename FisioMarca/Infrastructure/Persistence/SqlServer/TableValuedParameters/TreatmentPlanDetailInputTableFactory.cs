using System.Data;
using FisioMarca.Application.Features.TreatmentPlans.DTOs;

namespace FisioMarca.Infrastructure.Persistence.SqlServer.TableValuedParameters;

/// <summary>
/// Convierte los detalles del plan en un DataTable compatible con
/// dbo.TreatmentPlanDetailInput.
/// </summary>
public static class TreatmentPlanDetailInputTableFactory
{
    public static DataTable Create(IEnumerable<TreatmentPlanDetailInputDto> details)
    {
        ArgumentNullException.ThrowIfNull(details);

        var table = new DataTable();
        table.Columns.Add("ServiceId", typeof(int));
        table.Columns.Add("SessionsRecommended", typeof(short));
        table.Columns.Add("FrequencyPerWeek", typeof(decimal));
        table.Columns.Add("RecommendedIntervalDays", typeof(short));
        table.Columns.Add("ProfessionalInstructions", typeof(string));
        table.Columns.Add("CanCombineInSameAppointment", typeof(bool));

        foreach (var detail in details)
        {
            table.Rows.Add(
                detail.ServiceId,
                detail.SessionsRecommended,
                detail.FrequencyPerWeek.HasValue
                    ? detail.FrequencyPerWeek.Value
                    : DBNull.Value,
                detail.RecommendedIntervalDays.HasValue
                    ? detail.RecommendedIntervalDays.Value
                    : DBNull.Value,
                detail.ProfessionalInstructions is not null
                    ? detail.ProfessionalInstructions
                    : DBNull.Value,
                detail.CanCombineInSameAppointment);
        }

        return table;
    }
}
