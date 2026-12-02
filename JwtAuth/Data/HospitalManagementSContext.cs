using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Nurse;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Data;

public class HospitalManagementSContext : DbContext
{
    public HospitalManagementSContext(DbContextOptions<HospitalManagementSContext> options) : base(options)
    { }

    public DbSet<User> user { get; set; }
    public DbSet<Patient> patient { get; set; }
    public DbSet<Appointment> appointment { get; set; }
    public DbSet<Doctor> doctor { get; set; }
    public DbSet<Department> department { get; set; }
    public DbSet<Specialization> specialization { get; set; }

    public DbSet<Schedule> schedule { get; set; }
    public DbSet<ScheduleDetail> scheduleDetail { get; set; }
    public DbSet<ScheduleBreak> ScheduleBreak { get; set; }
    public DbSet<SlotLock> slotLocks { get; set; }

    public DbSet<Visit> visit { get; set; }
    public DbSet<Vitals> vitals { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<Prescription> prescription { get; set; }
    public DbSet<PrescriptionDetail> prescriptionDetail { get; set; }
    public DbSet<StaffMember> staffMember { get; set; }
    public DbSet<Shift> shift { get; set; }
    public DbSet<Nurse> nurse { get; set; }
    public DbSet<Diagnosis> diagnosis { get; set; }
    public DbSet<Designation> designation { get; set; }
    public DbSet<UserActivityLog> userActivityLog { get; set; }
    public DbSet<Role> role { get; set; }

    public DbSet<HospitalSetting> HospitalSetting { get; set; }
    public DbSet<Investigation> Investigation { get; set; }
    public DbSet<Advice> Advice { get; set; }
    public DbSet<FollowUp> FollowUp { get; set; }

    public DbSet<DoctorSpecialization> DoctorSpecializations { get; set; }
    public DbSet<QueueToken> QueueTokens { get; set; }
    public DbSet <Invoice> Invoice { get; set;}
    public DbSet<InvoiceDetail> InvoiceDetail { get; set; }
    public DbSet<ChargeCapture> ChargeCaptures { get; set; }
    public DbSet<ChargeCaptureItem> ChargeCaptureItems { get; set; }

    public DbSet<TariffPrice> TariffPrices { get; set; }
    public DbSet<MedicalPackage> MedicalPackages { get; set; }
    public DbSet<MedicalPackageItem> MedicalPackageItems { get; set; }
    public DbSet<PharmacyInventory> PharmacyInventories { get; set; }
    public DbSet<PharmacyDispense> PharmacyDispenses { get; set; }
    public DbSet<PharmacyDispenseItem> PharmacyDispenseItems { get; set; }
    public DbSet<LabOrder> laborder { get; set;}
    public DbSet<LabOrderDetail> LabOrderDetails { get; set; }
    public DbSet<DailyDoctorAnalytics> DailyDoctorAnalytics { get; set; }
    public DbSet<PatientWaitTimeLog> PatientWaitTimeLogs { get; set; }

    public DbSet<IPDAdmission> IPDAdmissions { get; set; }
    public DbSet<IPDChart> IPDCharts { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<InventoryBatch> InventoryBatches { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
    public DbSet<NotificationLog> NotificationLogs { get; set; }
    public DbSet<NotificationTemplate> NotificationTemplates { get; set; }
    public DbSet<DutyRoster> DutyRosters { get; set; }
    public DbSet<StaffAttendance> StaffAttendances { get; set; }
    public DbSet<StaffPayroll> StaffPayrolls { get; set; }
    public DbSet<RadiologyOrder> RadiologyOrders { get; set; }
    public DbSet<RadiologyOrderDetail> RadiologyOrderDetails { get; set; }
    public DbSet<SurgeryBooking> SurgeryBookings { get; set; }
    public DbSet<TheatreLog> TheatreLogs { get; set; }
    public DbSet<EmergencyTriage> EmergencyTriages { get; set; }
    public DbSet<BloodDonor> BloodDonors { get; set; }
    public DbSet<BloodBagInventory> BloodBagInventories { get; set; }
    public DbSet<BloodIssueRequest> BloodIssueRequests { get; set; }
    public DbSet<InsurancePanel> InsurancePanels { get; set; }
    public DbSet<PatientPolicy> PatientPolicies { get; set; }
    public DbSet<InsuranceClaim> InsuranceClaims { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //==========================================================
        // Department
        //==========================================================
        modelBuilder.Entity<Department>()
            .HasOne(d => d.DepartmentHeadStaff)
            .WithMany()
            .HasForeignKey(d => d.DepartmentHeadStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        //==========================================================
        // Doctor -> Staff
        //==========================================================
        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.StaffMember)
            .WithMany()
            .HasForeignKey(d => d.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        //==========================================================
        // Appointment
        //==========================================================
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany()
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany()
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.ScheduleDetail)
            .WithMany()
            .HasForeignKey(a => a.ScheduleDetailId)
            .OnDelete(DeleteBehavior.Restrict);

        //==========================================================
        // Doctor -> Department & Specialization
        //==========================================================
        // Doctor -> Department (One-to-Many)
        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.Department)
            .WithMany(dep => dep.Doctors)
            .HasForeignKey(d => d.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // DoctorSpecialization (Many-to-Many) - Purana Doctor->Specialization delete kar dein
        modelBuilder.Entity<DoctorSpecialization>()
            .HasKey(ds => new { ds.DoctorId, ds.SpecializationId });

        modelBuilder.Entity<DoctorSpecialization>()
            .HasOne(ds => ds.Doctor)
            .WithMany(d => d.DoctorSpecializations)
            .HasForeignKey(ds => ds.DoctorId);

        modelBuilder.Entity<DoctorSpecialization>()
            .HasOne(ds => ds.Specialization)
            .WithMany(s => s.DoctorSpecializations)
            .HasForeignKey(ds => ds.SpecializationId);

        // Global filter: Automatically ignore soft-deleted doctors in all queries
        modelBuilder.Entity<Doctor>().HasQueryFilter(d => !d.IsDeleted);

        //==========================================================
        // Visit -> Patient
        //==========================================================

        // 1. Visit -> Patient
        modelBuilder.Entity<Visit>()
            .HasOne(v => v.Patient)
            .WithMany()
            .HasForeignKey(v => v.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // 2. Visit -> ChargeCapture (Nullable FK)
        modelBuilder.Entity<Visit>()
            .HasOne(v => v.ChargeCapture)
            .WithMany()
            .HasForeignKey(v => v.ChargeCaptureId)
            .IsRequired(false) // 🟢 Nullable Foreign Key
            .OnDelete(DeleteBehavior.Restrict);

        // 3. Visit -> Vitals (Optional 1-to-1)
        modelBuilder.Entity<Vitals>()
            .HasOne(v => v.Visit)
            .WithOne(v => v.Vitals)
            .HasForeignKey<Vitals>(v => v.VisitId)
            .IsRequired(false) // 🟢 Optional
            .OnDelete(DeleteBehavior.Restrict);

        //==========================================================
        // Vitals
        //==========================================================
        modelBuilder.Entity<Vitals>()
            .HasOne(v => v.Patient)
            .WithMany()
            .HasForeignKey(v => v.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Vitals>()
            .HasOne(v => v.Visit)
            .WithOne(v => v.Vitals)
            .HasForeignKey<Vitals>(v => v.VisitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Vitals>()
            .HasOne(v => v.Nurse)
            .WithMany()
            .HasForeignKey(v => v.NurseId)
            .OnDelete(DeleteBehavior.Restrict);

        //==========================================================
        // Prescription (Updated Configuration)
        //==========================================================
        modelBuilder.Entity<Prescription>(entity =>
        {
            // 🟢 Appointment.Prescriptions collection ko explicitly map kar diya
            entity.HasOne(p => p.Appointment)
                  .WithMany(a => a.Prescriptions) // 👈 'a.Prescriptions' dene se AppointmentId1 wala bug khatam ho jayega
                  .HasForeignKey(p => p.AppointmentId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Visit)
                  .WithMany()
                  .HasForeignKey(p => p.VisitId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Doctor)
                  .WithMany()
                  .HasForeignKey(p => p.DoctorId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Vitals)
                  .WithMany()
                  .HasForeignKey(p => p.VitalId)
                  .IsRequired(false)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        //==========================================================
        // Prescription Details
        //==========================================================
        modelBuilder.Entity<PrescriptionDetail>()
            .HasOne(p => p.Prescription)
            .WithMany(p => p.PrescriptionDetails)
            .HasForeignKey(p => p.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        //==========================================================
        // Investigation
        //==========================================================
        modelBuilder.Entity<Investigation>()
            .HasOne(i => i.Prescription)
            .WithMany(p => p.Investigations)
            .HasForeignKey(i => i.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        //==========================================================
        // Advice
        //==========================================================
        modelBuilder.Entity<Advice>()
            .HasOne(a => a.Prescription)
            .WithMany(p => p.Advices)
            .HasForeignKey(a => a.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        //==========================================================
        // FollowUp
        //==========================================================
        modelBuilder.Entity<FollowUp>()
            .HasOne(f => f.Prescription)
            .WithMany(p => p.FollowUps)
            .HasForeignKey(f => f.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        //==========================================================
        // Diagnosis
        //==========================================================
        modelBuilder.Entity<Diagnosis>()
            .HasOne(d => d.Appointment)
            .WithMany(a => a.Diagnoses)
            .HasForeignKey(d => d.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}