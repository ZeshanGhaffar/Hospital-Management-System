using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class FollowUpPrintVM
{
    public DateTime? FollowUpDate { get; set; }

    public string? Notes { get; set; }

    public string? FollowUpReason { get; set; }          
    public string? FollowUpMedicationAdvice { get; set; } 
    public string? FollowUpActionItems { get; set; }       
    public string? FollowUpNotes { get; set; }
}
