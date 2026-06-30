using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class UserActivityLog
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string ActionType { get; set; } = string.Empty;   // "Created", "Updated", "Deleted", "Login"

    [Required]
    public DateTime Timestamp { get; set; }

    [StringLength(100)]
    public string? EntityName { get; set; }    // "Appointment", "Prescription", "Vitals" etc

    public DateTime CreatedAt { get; set; }

    // Navigation
    public User? User { get; set; }
}
