using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("RadiologyOrderDetail")]
public class RadiologyOrderDetail
{
    [Key]
    public int Id { get; set; }
    public int RadiologyOrderId { get; set; }
    [Required, StringLength(200)]
    public string TestName { get; set; } = string.Empty;
    [StringLength(50)]
    public string? Modality { get; set; } // X-Ray, CT, MRI, etc.
    [StringLength(50)]
    public string Status { get; set; } = "Pending";
    [StringLength(500)]
    public string? ImagePath { get; set; }
    public string? RadiologistReport { get; set; }
    public DateTime? ReportedDate { get; set; }
    public int? ReportedBy { get; set; }
    public bool IsActive { get; set; } = true;

    [ValidateNever]
    public virtual RadiologyOrder? RadiologyOrder { get; set; }
}