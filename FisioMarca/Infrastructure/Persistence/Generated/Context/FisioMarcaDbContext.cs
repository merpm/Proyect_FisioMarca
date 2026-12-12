using System;
using System.Collections.Generic;
using FisioMarca.Infrastructure.Persistence.Generated.Entities;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Generated.Context;

public partial class FisioMarcaDbContext : DbContext
{
    public FisioMarcaDbContext(DbContextOptions<FisioMarcaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentDetail> AppointmentDetails { get; set; }

    public virtual DbSet<AppointmentStatusHistory> AppointmentStatusHistories { get; set; }

    public virtual DbSet<BlockedSchedule> BlockedSchedules { get; set; }

    public virtual DbSet<BusinessSetting> BusinessSettings { get; set; }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<CartItem> CartItems { get; set; }

    public virtual DbSet<Evaluation> Evaluations { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<Physiotherapist> Physiotherapists { get; set; }

    public virtual DbSet<PhysiotherapistSpecialty> PhysiotherapistSpecialties { get; set; }

    public virtual DbSet<RescheduleHistory> RescheduleHistories { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServiceCategory> ServiceCategories { get; set; }

    public virtual DbSet<Specialty> Specialties { get; set; }

    public virtual DbSet<TherapistSchedule> TherapistSchedules { get; set; }

    public virtual DbSet<TreatmentPlan> TreatmentPlans { get; set; }

    public virtual DbSet<TreatmentPlanDetail> TreatmentPlanDetails { get; set; }

    public virtual DbSet<TreatmentPlanSession> TreatmentPlanSessions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasIndex(e => new { e.PatientId, e.StartsAt, e.AppointmentStatus }, "IX_Appointments_Patient_Date").IsDescending(false, true, false);

            entity.HasIndex(e => new { e.PhysiotherapistId, e.StartsAt, e.EndsAt, e.AppointmentStatus }, "IX_Appointments_Therapist_Range");

            entity.Property(e => e.AppointmentStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("PENDING_PAYMENT", "DF_Appointments_Status");
            entity.Property(e => e.AppointmentType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CancellationReason).HasMaxLength(500);
            entity.Property(e => e.CancelledAt).HasPrecision(0);
            entity.Property(e => e.CompletedAt).HasPrecision(0);
            entity.Property(e => e.ConfirmedAt).HasPrecision(0);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Appointments_CreatedAt");
            entity.Property(e => e.EndsAt).HasPrecision(0);
            entity.Property(e => e.HoldExpiresAt).HasPrecision(0);
            entity.Property(e => e.PatientNotes).HasMaxLength(1000);
            entity.Property(e => e.RescheduleLimit).HasDefaultValue((byte)2, "DF_Appointments_RescheduleLimit");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.StartsAt).HasPrecision(0);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_CreatedBy");

            entity.HasOne(d => d.Patient).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_Patients");

            entity.HasOne(d => d.Physiotherapist).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.PhysiotherapistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_Physiotherapists");
        });

        modelBuilder.Entity<AppointmentDetail>(entity =>
        {
            entity.HasIndex(e => new { e.AppointmentId, e.LineNumber }, "UQ_AppointmentDetails_Line").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_AppointmentDetails_CreatedAt");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Appointment).WithMany(p => p.AppointmentDetails)
                .HasForeignKey(d => d.AppointmentId)
                .HasConstraintName("FK_AppointmentDetails_Appointments");

            entity.HasOne(d => d.Service).WithMany(p => p.AppointmentDetails)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppointmentDetails_Services");

            entity.HasOne(d => d.TreatmentPlanSession).WithMany(p => p.AppointmentDetails)
                .HasForeignKey(d => d.TreatmentPlanSessionId)
                .HasConstraintName("FK_AppointmentDetails_PlanSessions");
        });

        modelBuilder.Entity<AppointmentStatusHistory>(entity =>
        {
            entity.ToTable("AppointmentStatusHistory");

            entity.Property(e => e.ChangeReason).HasMaxLength(500);
            entity.Property(e => e.ChangedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_AppointmentStatusHistory_ChangedAt");
            entity.Property(e => e.NewStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PreviousStatus)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Appointment).WithMany(p => p.AppointmentStatusHistories)
                .HasForeignKey(d => d.AppointmentId)
                .HasConstraintName("FK_AppointmentStatusHistory_Appointments");

            entity.HasOne(d => d.ChangedByUser).WithMany(p => p.AppointmentStatusHistories)
                .HasForeignKey(d => d.ChangedByUserId)
                .HasConstraintName("FK_AppointmentStatusHistory_Users");
        });

        modelBuilder.Entity<BlockedSchedule>(entity =>
        {
            entity.HasIndex(e => new { e.PhysiotherapistId, e.StartsAt, e.EndsAt }, "IX_BlockedSchedules_Physio_Range");

            entity.Property(e => e.BlockReason).HasMaxLength(250);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_BlockedSchedules_CreatedAt");
            entity.Property(e => e.EndsAt).HasPrecision(0);
            entity.Property(e => e.StartsAt).HasPrecision(0);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.BlockedSchedules)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlockedSchedules_Users");

            entity.HasOne(d => d.Physiotherapist).WithMany(p => p.BlockedSchedules)
                .HasForeignKey(d => d.PhysiotherapistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlockedSchedules_Physiotherapists");
        });

        modelBuilder.Entity<BusinessSetting>(entity =>
        {
            entity.HasKey(e => e.SettingKey);

            entity.Property(e => e.SettingKey)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.SettingValue).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_BusinessSettings_UpdatedAt");
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasIndex(e => e.PatientId, "UX_Carts_OneActivePerPatient")
                .IsUnique()
                .HasFilter("([CartStatus]='ACTIVE')");

            entity.Property(e => e.CartStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ACTIVE", "DF_Carts_Status");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Carts_CreatedAt");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Patient).WithOne(p => p.Cart)
                .HasForeignKey<Cart>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Carts_Patients");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasIndex(e => new { e.CartId, e.ServiceId }, "UQ_CartItems_Cart_Service").IsUnique();

            entity.Property(e => e.AddedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_CartItems_AddedAt");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Cart).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.CartId)
                .HasConstraintName("FK_CartItems_Carts");

            entity.HasOne(d => d.Service).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartItems_Services");

            entity.HasOne(d => d.TreatmentPlanSession).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.TreatmentPlanSessionId)
                .HasConstraintName("FK_CartItems_TreatmentPlanSessions");
        });

        modelBuilder.Entity<Evaluation>(entity =>
        {
            entity.HasIndex(e => e.AppointmentId, "UQ_Evaluations_Appointment").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Evaluations_CreatedAt");
            entity.Property(e => e.EvaluatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Evaluations_EvaluatedAt");
            entity.Property(e => e.Goals).HasMaxLength(1000);
            entity.Property(e => e.PatientReason).HasMaxLength(1000);
            entity.Property(e => e.Recommendations).HasMaxLength(2000);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Appointment).WithOne(p => p.Evaluation)
                .HasForeignKey<Evaluation>(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evaluations_Appointments");

            entity.HasOne(d => d.Patient).WithMany(p => p.Evaluations)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evaluations_Patients");

            entity.HasOne(d => d.Physiotherapist).WithMany(p => p.Evaluations)
                .HasForeignKey(d => d.PhysiotherapistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evaluations_Physiotherapists");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Patients_UserId").IsUnique();

            entity.HasIndex(e => new { e.DocumentType, e.DocumentNumber }, "UX_Patients_Document")
                .IsUnique()
                .HasFilter("([DocumentNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Patients_CreatedAt");
            entity.Property(e => e.DocumentNumber).HasMaxLength(25);
            entity.Property(e => e.DocumentType)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithOne(p => p.Patient)
                .HasForeignKey<Patient>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Patients_Users");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasIndex(e => new { e.AppointmentId, e.PaymentStatus, e.SubmittedAt }, "IX_Payments_Appointment_Status").IsDescending(false, false, true);

            entity.HasIndex(e => e.AppointmentId, "UX_Payments_OneApprovedPerAppointment")
                .IsUnique()
                .HasFilter("([PaymentStatus]='APPROVED')");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PaymentReference).HasMaxLength(120);
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("SUBMITTED", "DF_Payments_Status");
            entity.Property(e => e.ProofFilePath).HasMaxLength(500);
            entity.Property(e => e.RejectionReason).HasMaxLength(500);
            entity.Property(e => e.SubmittedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Payments_SubmittedAt");
            entity.Property(e => e.ValidatedAt).HasPrecision(0);

            entity.HasOne(d => d.Appointment).WithOne(p => p.Payment)
                .HasForeignKey<Payment>(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Appointments");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Methods");

            entity.HasOne(d => d.ValidatedByUser).WithMany(p => p.Payments)
                .HasForeignKey(d => d.ValidatedByUserId)
                .HasConstraintName("FK_Payments_ValidatedBy");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasIndex(e => e.MethodCode, "UQ_PaymentMethods_Code").IsUnique();

            entity.Property(e => e.PaymentMethodId).ValueGeneratedOnAdd();
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_PaymentMethods_IsActive");
            entity.Property(e => e.MethodCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MethodName).HasMaxLength(80);
        });

        modelBuilder.Entity<Physiotherapist>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Physiotherapists_UserId").IsUnique();

            entity.HasIndex(e => e.LicenseNumber, "UX_Physiotherapists_LicenseNumber")
                .IsUnique()
                .HasFilter("([LicenseNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Physiotherapists_CreatedAt");
            entity.Property(e => e.IsBookable).HasDefaultValue(true, "DF_Physiotherapists_IsBookable");
            entity.Property(e => e.LicenseNumber).HasMaxLength(50);
            entity.Property(e => e.ProfessionalBio).HasMaxLength(1000);

            entity.HasOne(d => d.User).WithOne(p => p.Physiotherapist)
                .HasForeignKey<Physiotherapist>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Physiotherapists_Users");
        });

        modelBuilder.Entity<PhysiotherapistSpecialty>(entity =>
        {
            entity.HasKey(e => new { e.PhysiotherapistId, e.SpecialtyId });

            entity.HasOne(d => d.Physiotherapist).WithMany(p => p.PhysiotherapistSpecialties)
                .HasForeignKey(d => d.PhysiotherapistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhysioSpecialties_Physiotherapists");

            entity.HasOne(d => d.Specialty).WithMany(p => p.PhysiotherapistSpecialties)
                .HasForeignKey(d => d.SpecialtyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhysioSpecialties_Specialties");
        });

        modelBuilder.Entity<RescheduleHistory>(entity =>
        {
            entity.ToTable("RescheduleHistory");

            entity.HasIndex(e => new { e.AppointmentId, e.ChangeNumber }, "UQ_RescheduleHistory_Appointment_Change").IsUnique();

            entity.Property(e => e.ChangeReason).HasMaxLength(500);
            entity.Property(e => e.ChangedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_RescheduleHistory_ChangedAt");
            entity.Property(e => e.NewEndsAt).HasPrecision(0);
            entity.Property(e => e.NewStartsAt).HasPrecision(0);
            entity.Property(e => e.OldEndsAt).HasPrecision(0);
            entity.Property(e => e.OldStartsAt).HasPrecision(0);

            entity.HasOne(d => d.Appointment).WithMany(p => p.RescheduleHistories)
                .HasForeignKey(d => d.AppointmentId)
                .HasConstraintName("FK_RescheduleHistory_Appointments");

            entity.HasOne(d => d.ChangedByUser).WithMany(p => p.RescheduleHistories)
                .HasForeignKey(d => d.ChangedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RescheduleHistory_Users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.RoleCode, "UQ_Roles_RoleCode").IsUnique();

            entity.Property(e => e.RoleId).ValueGeneratedOnAdd();
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Roles_IsActive");
            entity.Property(e => e.RoleCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RoleName).HasMaxLength(60);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasIndex(e => new { e.CategoryId, e.IsActive, e.IsPublished }, "IX_Services_Category_Active");

            entity.HasIndex(e => e.SpecialtyId, "IX_Services_Specialty");

            entity.HasIndex(e => e.ServiceName, "UQ_Services_ServiceName").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Services_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Services_IsActive");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.RequiresActivePlan).HasDefaultValue(true, "DF_Services_RequiresActivePlan");
            entity.Property(e => e.RequiresEvaluation).HasDefaultValue(true, "DF_Services_RequiresEvaluation");
            entity.Property(e => e.ServiceName).HasMaxLength(150);
            entity.Property(e => e.ServiceType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Category).WithMany(p => p.Services)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_Services_Categories");

            entity.HasOne(d => d.Specialty).WithMany(p => p.Services)
                .HasForeignKey(d => d.SpecialtyId)
                .HasConstraintName("FK_Services_Specialties");
        });

        modelBuilder.Entity<ServiceCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.HasIndex(e => e.CategoryName, "UQ_ServiceCategories_Name").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_ServiceCategories_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ServiceCategories_IsActive");
        });

        modelBuilder.Entity<Specialty>(entity =>
        {
            entity.HasIndex(e => e.SpecialtyName, "UQ_Specialties_Name").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Specialties_IsActive");
            entity.Property(e => e.SpecialtyName).HasMaxLength(100);
        });

        modelBuilder.Entity<TherapistSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId);

            entity.HasIndex(e => new { e.PhysiotherapistId, e.DayOfWeek, e.IsActive, e.EffectiveFrom, e.EffectiveTo }, "IX_TherapistSchedules_Lookup");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_TherapistSchedules_CreatedAt");
            entity.Property(e => e.EndTime).HasPrecision(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_TherapistSchedules_IsActive");
            entity.Property(e => e.StartTime).HasPrecision(0);

            entity.HasOne(d => d.Physiotherapist).WithMany(p => p.TherapistSchedules)
                .HasForeignKey(d => d.PhysiotherapistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TherapistSchedules_Physiotherapists");
        });

        modelBuilder.Entity<TreatmentPlan>(entity =>
        {
            entity.HasIndex(e => new { e.PatientId, e.PlanStatus, e.StartDate }, "IX_TreatmentPlans_Patient_Status").IsDescending(false, false, true);

            entity.Property(e => e.ActivatedAt).HasPrecision(0);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_TreatmentPlans_CreatedAt");
            entity.Property(e => e.GeneralNotes).HasMaxLength(2000);
            entity.Property(e => e.PlanStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("DRAFT", "DF_TreatmentPlans_Status");
            entity.Property(e => e.PlanTitle).HasMaxLength(150);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.CreatedByPhysio).WithMany(p => p.TreatmentPlans)
                .HasForeignKey(d => d.CreatedByPhysioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreatmentPlans_Physiotherapists");

            entity.HasOne(d => d.Evaluation).WithMany(p => p.TreatmentPlans)
                .HasForeignKey(d => d.EvaluationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreatmentPlans_Evaluations");

            entity.HasOne(d => d.Patient).WithMany(p => p.TreatmentPlans)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreatmentPlans_Patients");
        });

        modelBuilder.Entity<TreatmentPlanDetail>(entity =>
        {
            entity.HasIndex(e => new { e.TreatmentPlanId, e.ServiceId }, "UQ_TreatmentPlanDetails_Plan_Service").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_TreatmentPlanDetails_CreatedAt");
            entity.Property(e => e.FrequencyPerWeek).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_TreatmentPlanDetails_IsActive");
            entity.Property(e => e.ProfessionalInstructions).HasMaxLength(1000);

            entity.HasOne(d => d.Service).WithMany(p => p.TreatmentPlanDetails)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreatmentPlanDetails_Services");

            entity.HasOne(d => d.TreatmentPlan).WithMany(p => p.TreatmentPlanDetails)
                .HasForeignKey(d => d.TreatmentPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreatmentPlanDetails_Plans");
        });

        modelBuilder.Entity<TreatmentPlanSession>(entity =>
        {
            entity.HasIndex(e => new { e.SessionStatus, e.SuggestedDateFrom, e.SuggestedDateTo }, "IX_TreatmentPlanSessions_Status");

            entity.HasIndex(e => new { e.TreatmentPlanDetailId, e.SessionNumber }, "UQ_TreatmentPlanSessions_Detail_Number").IsUnique();

            entity.Property(e => e.CompletedAt).HasPrecision(0);
            entity.Property(e => e.CompletionNotes).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_TreatmentPlanSessions_CreatedAt");
            entity.Property(e => e.RecommendationNote).HasMaxLength(500);
            entity.Property(e => e.SessionStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("PENDING", "DF_TreatmentPlanSessions_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.TreatmentPlanDetail).WithMany(p => p.TreatmentPlanSessions)
                .HasForeignKey(d => d.TreatmentPlanDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreatmentPlanSessions_Details");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => new { e.RoleId, e.IsActive }, "IX_Users_RoleId_IsActive");

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Users_CreatedAt");
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Users_IsActive");
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(25);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
