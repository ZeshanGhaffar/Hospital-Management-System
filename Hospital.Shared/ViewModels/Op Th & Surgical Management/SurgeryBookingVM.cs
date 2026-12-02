using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital.Shared.ViewModels.Op_Th___Surgical_Management;

public class SurgeryBookingVM
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? MRN { get; set; }

    public int DoctorId { get; set; }
    public string? SurgeonName { get; set; }

    public int? AnesthetistId { get; set; }

    public string OperationTheaterName { get; set; } = string.Empty;
    public string SurgeryName { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; } = DateTime.Now;
    public int EstimatedDurationMinutes { get; set; } = 60;
    public string Priority { get; set; } = "Elective";
    public string Status { get; set; } = "Scheduled";
    public string? PreOpNotes { get; set; }

    // Dropdown SelectLists for UI Binding
    public IEnumerable<SelectListItem>? PatientsList { get; set; }
    public IEnumerable<SelectListItem>? DoctorsList { get; set; }
    public IEnumerable<SelectListItem>? RoomsList { get; set; }
}

public class TheatreLogUpdateVM
{
    public int SurgeryBookingId { get; set; }
    public DateTime? ActualStartTime { get; set; }
    public DateTime? ActualEndTime { get; set; }
    public string? PostOpNotes { get; set; }
    public string? Complications { get; set; }
    public string? SurgicalOutcome { get; set; }
    public bool RecoveryRoomShifted { get; set; }
}