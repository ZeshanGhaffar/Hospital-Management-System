using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

public class Department
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }


    public int? DepartmentHeadStaffId { get; set; }

   

    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CreatedBy { get; set; }
    public int UpdatedBy { get; set; }

    // Navigation
    [ForeignKey(nameof(DepartmentHeadStaffId))]
    public StaffMember? DepartmentHeadStaff { get; set; }

    public virtual ICollection<StaffMember> StaffMembers { get; set; } = new List<StaffMember>();


    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

}