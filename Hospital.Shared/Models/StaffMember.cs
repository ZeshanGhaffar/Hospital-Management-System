using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class StaffMember
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int? Age { get; set; }

    [StringLength(10)]
    public string? Gender { get; set; }

    [StringLength(20)]
    public string? PhoneNo { get; set; }

    [StringLength(20)]
    public string? CNIC { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? Qualification { get; set; }

    [StringLength(50)]
    public string? Designation { get; set; }  // Nurse, Doctor, Receptionist

    public DateTime? JoiningDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CreatedBy { get; set; }
    public int UpdatedBy { get; set; }
    public int IsDeleted { get; set; }

    public int? DoctorId { get; set; }  // ✅ ADD — agar Designation = Doctor

    public Doctor? Doctor { get; set; }  // Navigation

    public int? ShiftId { get; set; }   // ✅ ADD

    // Navigation
    public Shift? Shift { get; set; }   // ✅ ADD
}