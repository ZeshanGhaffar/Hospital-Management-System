using Hospital.Shared.ViewModels.Specialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Department;

public class DepartmentDetailsVM
{
    public DepartmentListVM Department { get; set; } = new DepartmentListVM();
    public List<DoctorBasicVM> Doctors { get; set; } = new List<DoctorBasicVM>();

    // 🟢 Naya Add Karein: Other Staff List
    public List<StaffBasicVM> StaffMembers { get; set; } = new List<StaffBasicVM>();
}
public class StaffBasicVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty; // Nurse, Pharmacist, etc.
    public string PhoneNo { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}