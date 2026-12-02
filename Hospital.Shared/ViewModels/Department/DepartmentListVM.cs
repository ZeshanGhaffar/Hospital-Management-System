using Hospital.Shared.ViewModels.Specialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Department;

public class DepartmentListVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? HeadDoctorName { get; set; }
    public int DoctorCount { get; set; }
    public bool IsActive { get; set; }
}
