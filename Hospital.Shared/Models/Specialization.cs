using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

public class Specialization
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Column("Specialization")]
    public string Name { get; set; } = ""; //new

    [StringLength(200)]
    public string? Description { get; set; } //new

    [Required]
    public bool IsActive { get; set; }

    [Required]
    public int CreatedBy { get; set; }

    [Required]
    public int UpdatedBy { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public int? DepartmentId { get; set; }

     
    public ICollection<DoctorSpecialization> DoctorSpecializations { get; set; } = new List<DoctorSpecialization>();
}
