using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("TheatreLog")]
public class TheatreLog
{
    [Key]
    public int Id { get; set; }
    public int SurgeryBookingId { get; set; }
    public DateTime? ActualStartTime { get; set; }
    public DateTime? ActualEndTime { get; set; }
    public string? PostOpNotes { get; set; }
    public string? Complications { get; set; }
    [StringLength(100)]
    public string? SurgicalOutcome { get; set; }
    public bool RecoveryRoomShifted { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ValidateNever]
    public virtual SurgeryBooking? SurgeryBooking { get; set; }
}