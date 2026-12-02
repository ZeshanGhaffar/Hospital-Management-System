using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Department;

public class DepartmentEditVM
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    // 🟢 Generic Head ID (Jo Doctor.Id ya StaffMember.Id dono ho sakta hai)
    public int? DepartmentHeadStaffId { get; set; }

    public bool IsActive { get; set; }

    // 🟢 UI Logic Helper (Clinical = Head Doctor, Non-Clinical = Head Staff)
    public bool IsClinical { get; set; }
}