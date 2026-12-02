using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

    //public int? DoctorId { get; set; }  
    public int? DepartmentId { get; set; }


    public string? EmploymentType { get; set; }

    public string? EmployeeCode { get; set; }

    public DateTime? ResignationDate { get; set; }

    public string? SalaryGrade { get; set; }

    public string? EmploymentStatus { get; set; }


    public int? ShiftId { get; set; }  

    // Navigation
    public Shift? Shift { get; set; }

    [ForeignKey(nameof(DepartmentId))]
    public virtual Department? Department { get; set; }

    //public Doctor? Doctor { get; set; }
}