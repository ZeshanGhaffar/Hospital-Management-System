using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Hospital.Shared.Models;

[Table("BloodDonor")]
public class BloodDonor
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string DonorCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(25)]
    public string? CNIC { get; set; }

    [Required, StringLength(30)]
    public string PhoneNo { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string BloodGroup { get; set; } = "O+";

    [Range(18, 65)]
    public int Age { get; set; }

    [Required, StringLength(15)]
    public string Gender { get; set; } = "Male";

    public DateTime? LastDonationDate { get; set; }
    public bool IsEligible { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }
}


