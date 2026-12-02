using Hospital.Shared.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class Patient
{
    public int Id { get; set; }                // PK
    [Display(Name = "MRN *")]
    public string? MRN { get; set; }    // NVARCHAR(50), NOT NULL, UNIQUE

    [Display(Name = "Patient Name *")]
    public string? PName { get; set; }

    public string? CNIC { get; set; }           // NVARCHAR(50), NULL
    [Display(Name = "Gender *")]
    public string? Gender { get; set; }         // NVARCHAR(50), NOT NULL

    [Display(Name = "Phone Number *")]
    public string? PhoneNo { get; set; }        // NVARCHAR(20), NOT NULL

    [Display(Name = "Email Address")]
    public string? Email { get; set; }
    public string? Address { get; set; }        // NVARCHAR(100), NULL

    public DateTime CreatedAt { get; set; }    // datetime2(7), NOT NULL

    public bool IsActive { get; set; }         // bit, NOT NULL

    public int? Age { get; set; }              // int, NULL

    public DateTime? LastVisit { get; set; }   // datetime2(7), NULL

}
