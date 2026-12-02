using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.BloodBank;

public class BloodDonorVM
{
    public int Id { get; set; }
    public string DonorCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? CNIC { get; set; }
    public string PhoneNo { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = "O+";
    public int Age { get; set; } = 25;
    public string Gender { get; set; } = "Male";
    public DateTime? LastDonationDate { get; set; }
    public bool IsEligible { get; set; } = true;
}

public class BloodBagVM
{
    public int Id { get; set; }
    public string BagNumber { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = "O+";
    public string ComponentType { get; set; } = "Whole Blood";
    public int VolumeMl { get; set; } = 450;
    public int? DonorId { get; set; }
    public string? DonorName { get; set; }
    public DateTime CollectionDate { get; set; } = DateTime.Now;
    public DateTime ExpiryDate { get; set; } = DateTime.Now.AddDays(35);
    public string Status { get; set; } = "Available";

    public IEnumerable<SelectListItem>? DonorsList { get; set; }
}

public class BloodIssueRequestVM
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? MRN { get; set; }
    public int? RequestedByDoctorId { get; set; }
    public string? DoctorName { get; set; }
    public string RequiredBloodGroup { get; set; } = "O+";
    public string ComponentType { get; set; } = "Whole Blood";
    public int UnitsRequired { get; set; } = 1;
    public string Priority { get; set; } = "Routine";
    public string CrossMatchStatus { get; set; } = "Pending";
    public int? AssignedBagId { get; set; }
    public string? AssignedBagNumber { get; set; }
    public DateTime? IssuedAt { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }

    public IEnumerable<SelectListItem>? PatientsList { get; set; }
    public IEnumerable<SelectListItem>? DoctorsList { get; set; }
    public IEnumerable<SelectListItem>? AvailableBagsList { get; set; }
}

public class BloodBankDashboardVM
{
    public Dictionary<string, int> AvailableUnitsByGroup { get; set; } = new();
    public List<BloodBagVM> InventoryBags { get; set; } = new();
    public List<BloodIssueRequestVM> IssueRequests { get; set; } = new();
    public List<BloodDonorVM> Donors { get; set; } = new();
}