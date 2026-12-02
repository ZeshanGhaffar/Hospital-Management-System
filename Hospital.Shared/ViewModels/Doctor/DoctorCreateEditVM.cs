using System.ComponentModel.DataAnnotations;

namespace Hospital.Shared.ViewModels.Doctor;

    public class DoctorCreateEditVM
{
    public int Id { get; set; }

    //==================================================
    // Staff
    //==================================================

    [Required(ErrorMessage = "Please select Doctor Staff.")]
    public int? StaffId { get; set; }

    public string? StaffName { get; set; }

    //==================================================
    // Basic
    //==================================================

   // [Required(ErrorMessage = "Please select Specialization.")]
    public int? SpecializationId { get; set; }

    public int? DepartmentId { get; set; }

    //==================================================
    // Professional
    //==================================================

    public string? PMDCNo { get; set; }

    public string? Qualification { get; set; }

    public int? ExperienceYears { get; set; }

    public decimal? ConsultationFee { get; set; }

    public string? Shift { get; set; }

    public string? RoomNo { get; set; }

    public bool? IsAvailable { get; set; }

    public bool? IsActive { get; set; }

    //==================================================
    // PMDC
    //==================================================

    public DateTime? PMDCVerificationDate { get; set; }

    public DateTime? PMDCRenewalDate { get; set; }

    public DateTime? PMDCExpiryDate { get; set; }

    public string? PMDCStatus { get; set; }

    // Multi-select list for post data
    [Required(ErrorMessage = "Please select at least one Specialization.")]
    public List<int> SpecializationIds { get; set; } = new List<int>();
}