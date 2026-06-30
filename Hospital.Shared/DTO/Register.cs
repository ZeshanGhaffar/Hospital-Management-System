using System.ComponentModel.DataAnnotations;

namespace HospMSmvc.DTO;

public class Register
{
    public int? StaffId { get; set; }
    public int? DoctorId { get; set; }

    public string UserLoginName { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public string Email { get; set; }
    public string? Role { get; set; }
}
