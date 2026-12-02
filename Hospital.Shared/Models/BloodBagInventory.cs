using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("BloodBagInventory")]
public class BloodBagInventory
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string BagNumber { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string BloodGroup { get; set; } = "O+";

    [Required, StringLength(40)]
    public string ComponentType { get; set; } = "Whole Blood";

    public int VolumeMl { get; set; } = 450;

    public int? DonorId { get; set; }
    public DateTime CollectionDate { get; set; } = DateTime.Now;
    public DateTime ExpiryDate { get; set; } = DateTime.Now.AddDays(35);

    [Required, StringLength(30)]
    public string Status { get; set; } = "Available"; // Available, Reserved, Issued, Expired

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }

    [ValidateNever]
    public virtual BloodDonor? Donor { get; set; }
}
