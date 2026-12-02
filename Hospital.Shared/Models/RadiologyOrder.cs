using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("RadiologyOrder")]
public class RadiologyOrder
{
    [Key]
    public int Id { get; set; }
    public int? PrescriptionId { get; set; }
    [Required]
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public int? VisitId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    [StringLength(50)]
    public string OrderStatus { get; set; } = "Pending";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }

    [ValidateNever]
    public virtual Patient? Patient { get; set; }
    [ValidateNever]
    public virtual Doctor? Doctor { get; set; }
    [ValidateNever]
    public virtual ICollection<RadiologyOrderDetail> RadiologyOrderDetails { get; set; } = new List<RadiologyOrderDetail>();
}