namespace HospMSmvc.DTO;

public class TokenResponse
{
    public int Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime Expiration { get; set; }
    public int? PatientId { get; set; }
    public int StaffId { get; set; }   // ✅
    public string Role { get; set; } = string.Empty;  // ✅
    public string Designation { get; set; } = string.Empty;  // ✅ Nurse/Doctor/Admin
    public int DoctorId { get; set; }
}
