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

    public DbSet<Specialization> specialization { get; set; }

    public DbSet<Schedule> schedule { get; set; }

    public DbSet<ScheduleDetail> scheduleDetail { get; set; }

    public DbSet<ScheduleBreak> ScheduleBreak { get; set; }

    public DbSet<SlotLock> slotLocks { get; set; }

    public DbSet<Visit> visit { get; set; }

    public DbSet<Vitals> vitals { get; set; }

    public DbSet<Prescription> prescription { get; set; }
    public DbSet<PrescriptionDetail> prescriptionDetail { get; set; }
    public DbSet<StaffMember> staffMember { get; set; }
    public DbSet<Shift> shift { get; set; }
    public DbSet<Nurse> nurse { get; set; }
    public DbSet<Diagnosis> diagnosis { get; set; }
    public DbSet<UserActivityLog> userActivityLog { get; set; }
    public DbSet<Role> role { get; set; }
}
