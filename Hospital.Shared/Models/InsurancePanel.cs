using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("InsurancePanel")]
public class InsurancePanel
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string PanelCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string PanelName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string PanelType { get; set; } = "Insurance"; // Insurance, TPA, Corporate

    [StringLength(100)]
    public string? ContactPerson { get; set; }

    [StringLength(30)]
    public string? PhoneNo { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal DefaultCoveragePercent { get; set; } = 80m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal MaxClaimLimit { get; set; } = 500000m;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }
}
