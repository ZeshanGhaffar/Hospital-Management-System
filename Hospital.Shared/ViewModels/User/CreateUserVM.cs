using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.User;

public class CreateUserVM
{
    public string UserLoginName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;  // Admin, Doctor, Nurse
    public int? StaffId { get; set; }
    public int? DoctorId { get; set; }
}