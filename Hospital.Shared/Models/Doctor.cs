using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;


public class Doctor
{
    [Key]
    public int Id { get; set; }

    //==================================================
    // Staff Link
    //==================================================

    [ForeignKey(nameof(StaffMember))]
    public int? StaffId { get; set; }

    public virtual StaffMember? StaffMember { get; set; }

    public string? SignaturePath { get; set; }

    public string? StampPath { get; set; }

    //==================================================
    // Basic Information
    //==================================================

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [ForeignKey(nameof(Specialization))]
    [NotMapped]
    public int? SpecializationId { get; set; }
    [NotMapped]
    public virtual Specialization? Specialization { get; set; }

    [ForeignKey(nameof(Department))]
    public int? DepartmentId { get; set; }

    

    //==================================================
    // Contact
    //==================================================

    [StringLength(50)]
    public string? PhoneN { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [Required]
    [StringLength(10)]
    public string Gender { get; set; } = "";

    public int Age { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string? CNIC { get; set; }

    //==================================================
    // Professional
    //==================================================

    [StringLength(20)]
    public string? PMDCNo { get; set; }

    [StringLength(50)]
    public string? Qualification { get; set; }

    public int? ExperienceYears { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? ConsultationFee { get; set; }

    [StringLength(20)]
    public string? Shift { get; set; }

    [StringLength(10)]
    public string? RoomNo { get; set; }

    public bool? IsAvailable { get; set; }

    //==================================================
    // PMDC
    //==================================================

    public DateTime? PMDCVerificationDate { get; set; }

    public DateTime? PMDCRenewalDate { get; set; }

    public DateTime? PMDCExpiryDate { get; set; }

    [StringLength(200)]
    public string? PMDCStatus { get; set; }

    //==================================================
    // Audit
    //==================================================

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; } 

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    //==================================================
    // Navigation
    //==================================================
    public virtual Department? Department { get; set; }
    
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    public virtual ICollection<DoctorSpecialization> DoctorSpecializations { get; set; } = new List<DoctorSpecialization>();
}