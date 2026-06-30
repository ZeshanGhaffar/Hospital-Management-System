using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.User;

public class UserListVM
{
    public int Id { get; set; }
    public string UserLoginName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? StaffId { get; set; }
    public int? DoctorId { get; set; }
    public DateTime CreatedAt { get; set; }
}
