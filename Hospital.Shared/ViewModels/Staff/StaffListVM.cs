using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Staff;

public class StaffListVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Designation { get; set; }
    public string? DepartmentName { get; set; }  
    public string? ShiftName { get; set; }      
    public string? PhoneNo { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}
