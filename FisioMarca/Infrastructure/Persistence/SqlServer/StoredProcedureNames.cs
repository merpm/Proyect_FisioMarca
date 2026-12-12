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
