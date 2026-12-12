# ============================================================
# FisioMarca - Backend: arquetipo por capas en un solo proyecto
# Ejecutar desde la carpeta que contiene FisioMarca.sln
# No crea proyectos adicionales ni modifica archivos existentes.
# ============================================================

$project = Join-Path (Get-Location) 'FisioMarca'
$csproj = Join-Path $project 'FisioMarca.csproj'

if (!(Test-Path $csproj)) {
    throw "No se encontro '$csproj'. Ejecuta este script desde la carpeta que contiene FisioMarca.sln."
}

$folders = @(
    'Controllers\V1',

    'Application\Common\Models',
    'Application\Common\Responses',

    'Application\Features\Auth\DTOs',
    'Application\Features\Auth\Interfaces',
    'Application\Features\Auth\Services',

    'Application\Features\Patients\DTOs',
    'Application\Features\Patients\Interfaces',
    'Application\Features\Patients\Services',

    'Application\Features\Physiotherapists\DTOs',
    'Application\Features\Physiotherapists\Interfaces',
    'Application\Features\Physiotherapists\Services',

    'Application\Features\Catalog\DTOs',
    'Application\Features\Catalog\Interfaces',
    'Application\Features\Catalog\Services',

    'Application\Features\Evaluations\DTOs',
    'Application\Features\Evaluations\Interfaces',
    'Application\Features\Evaluations\Services',

    'Application\Features\TreatmentPlans\DTOs',
    'Application\Features\TreatmentPlans\Interfaces',
    'Application\Features\TreatmentPlans\Services',

    'Application\Features\Cart\DTOs',
    'Application\Features\Cart\Interfaces',
    'Application\Features\Cart\Services',

    'Application\Features\Appointments\DTOs',
    'Application\Features\Appointments\Interfaces',
    'Application\Features\Appointments\Services',

    'Application\Features\Payments\DTOs',
    'Application\Features\Payments\Interfaces',
    'Application\Features\Payments\Services',

    'Application\Features\Agenda\DTOs',
    'Application\Features\Agenda\Interfaces',
    'Application\Features\Agenda\Services',

    'Application\Features\Reports\DTOs',
    'Application\Features\Reports\Interfaces',
    'Application\Features\Reports\Services',

    'Domain\Enums',
    'Domain\Constants',
    'Domain\Exceptions',
    'Domain\Rules',

    # Estos dos directorios se llenan al ejecutar EF Core Scaffolding.
    'Infrastructure\Persistence\Entities',
    'Infrastructure\Persistence\Context',

    # Estos directorios contienen codigo escrito por nosotros.
    'Infrastructure\Persistence\Repositories',
    'Infrastructure\Persistence\SqlServer\TableValuedParameters',
    'Infrastructure\Security',
    'Infrastructure\BackgroundJobs',

    'Middleware',
    'Extensions'
)

foreach ($folder in $folders) {
    $path = Join-Path $project $folder
    New-Item -ItemType Directory -Path $path -Force | Out-Null
}

$files = @{}

$files['Infrastructure\Persistence\SqlServer\StoredProcedureNames.cs'] = @'
namespace FisioMarca.Infrastructure.Persistence.SqlServer;

/// <summary>
/// Nombres centralizados de los procedimientos almacenados de FisioMarcaDB.
/// Mantener estos nombres alineados con database/03_StoredProcedures.sql.
/// </summary>
public static class StoredProcedureNames
{
    public const string ServiceCategorySave = "dbo.usp_ServiceCategory_Save";
    public const string ServiceList = "dbo.usp_Service_List";
    public const string ServiceSave = "dbo.usp_Service_Save";

    public const string CartGetOrCreateActive = "dbo.usp_Cart_GetOrCreateActive";
    public const string CartAddItem = "dbo.usp_Cart_AddItem";
    public const string CartRemoveItem = "dbo.usp_Cart_RemoveItem";

    public const string AvailabilityGetSlots = "dbo.usp_Availability_GetSlots";
    public const string AppointmentCreateFromCart = "dbo.usp_Appointment_CreateFromCart";
    public const string TreatmentSessionSetRecommendation = "dbo.usp_TreatmentSession_SetRecommendation";
    public const string TreatmentPlanCreate = "dbo.usp_TreatmentPlan_Create";

    public const string PaymentRegister = "dbo.usp_Payment_Register";
    public const string PaymentApprove = "dbo.usp_Payment_Approve";
    public const string PaymentReject = "dbo.usp_Payment_Reject";

    public const string AppointmentReschedule = "dbo.usp_Appointment_Reschedule";
    public const string AppointmentExpirePendingPayments = "dbo.usp_Appointment_ExpirePendingPayments";
    public const string TherapistGetAgenda = "dbo.usp_Therapist_GetAgenda";
    public const string AppointmentMarkCompleted = "dbo.usp_Appointment_MarkCompleted";
    public const string PatientSearch = "dbo.usp_Patient_Search";
    public const string ReportAppointments = "dbo.usp_Report_Appointments";
    public const string EvaluationSave = "dbo.usp_Evaluation_Save";
    public const string TherapistScheduleSave = "dbo.usp_TherapistSchedule_Save";
    public const string TherapistScheduleBlock = "dbo.usp_TherapistSchedule_Block";
    public const string AppointmentCancel = "dbo.usp_Appointment_Cancel";
}
'@

$files['Infrastructure\Persistence\SqlServer\StoredProcedureExecutor.cs'] = @'
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace FisioMarca.Infrastructure.Persistence.SqlServer;

/// <summary>
/// Componente compartido para ejecutar procedimientos almacenados.
/// Los repositorios deciden que SP y parametros utilizar; esta clase
/// administra la conexion, el comando y la lectura de resultados.
/// </summary>
public sealed class StoredProcedureExecutor
{
    private readonly string _connectionString;

    public StoredProcedureExecutor(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("FisioMarcaConnection")
            ?? throw new InvalidOperationException(
                "No se encontro la cadena de conexion 'FisioMarcaConnection'.");
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(
        string procedureName,
        Func<SqlDataReader, T> map,
        IEnumerable<SqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);
        ArgumentNullException.ThrowIfNull(map);

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = 30
        };

        AddParameters(command, parameters);

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var results = new List<T>();
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(map(reader));
        }

        return results;
    }

    public async Task<int> ExecuteAsync(
        string procedureName,
        IEnumerable<SqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = 30
        };

        AddParameters(command, parameters);

        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddParameters(
        SqlCommand command,
        IEnumerable<SqlParameter>? parameters)
    {
        if (parameters is null)
        {
            return;
        }

        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }
    }
}
'@

$files['Application\Features\TreatmentPlans\DTOs\TreatmentPlanDetailInputDto.cs'] = @'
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
'@

$files['Infrastructure\Persistence\SqlServer\TableValuedParameters\TreatmentPlanDetailInputTableFactory.cs'] = @'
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
'@

foreach ($relativePath in $files.Keys) {
    $fullPath = Join-Path $project $relativePath
    $parent = Split-Path $fullPath -Parent
    New-Item -ItemType Directory -Path $parent -Force | Out-Null

    if (Test-Path $fullPath) {
        Write-Host "Se conserva archivo existente: $relativePath" -ForegroundColor Yellow
    }
    else {
        Set-Content -Path $fullPath -Value $files[$relativePath] -Encoding UTF8
        Write-Host "Creado: $relativePath" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Arquetipo Backend FisioMarca generado." -ForegroundColor Green
Write-Host "No se crearon proyectos adicionales ni se sobrescribieron archivos." -ForegroundColor Cyan
Write-Host "Entities y Context se generaran despues con EF Core Scaffolding." -ForegroundColor Yellow
