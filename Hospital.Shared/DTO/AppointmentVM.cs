using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using HospMSmvc.ViewModels;
//using Hospital.Shared.Models;

namespace HospMSmvc.DTO;

public class AppointmentVM
{
    public int AppointmentId { get; set; }

    public string? MRN { get; set; }

    public int PatientId { get; set; }
    public string? PatientName { get; set; }

    public string? CNIC { get; set; }

    public string? Gender { get; set; }

    public string? PhoneNo { get; set; }

    public string? Address { get; set; }

    public int? Age { get; set; }
    public string? Status { get; set; }
    public string? TokenNumber { get; set; }
    public int DoctorId { get; set; }
    public string? DoctorName { get; set; }   // ADD THIS
    public string? Specialization { get; set; }
    public DateTime AppointmentDate { get; set; } // ADD THIS
    public string? AppointmentTime { get; set; }

    // ✅ Optional: Doctor Schedule Info
    public string? DayOfWeek { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int MaxPatients { get; set; }
    public decimal ConsultationFee { get; set; }
    //public int ScheduleDetailId { get; set; } old

    public DateTime? SlotStartTime { get; set; } 
    public DateTime? SlotEndTime { get; set; }    

    //----
    // new
    public List<AvailableSlotVM> AvailableSlots { get; set; } = new();
    public int? SelectedScheduleDetailId { get; set; }

    //----



    // Audit Fields
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CreatedBy { get; set; }
    public int UpdatedBy { get; set; }

    // Active Flag
    public bool IsActive { get; set; }

    // Navigation Properties (optional, if you want EF relationships)
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }

    public string? ScheduleTime { get; set; }
}
