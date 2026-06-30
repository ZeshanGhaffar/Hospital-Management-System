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

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Required]
    [ForeignKey("Specialization")]
    public int SpecializationId { get; set; }


    [StringLength(50)]
    public string? PhoneN { get; set; }

    [StringLength(100)]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [StringLength(10)]
    public string Gender { get; set; } = null!;

    [Required]
    public int Age { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    [StringLength(50)]
    public string? CNIC { get; set; }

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

    // Navigation

    public Specialization? Specialization { get; set; }
    //[ValidateNever]
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

}
