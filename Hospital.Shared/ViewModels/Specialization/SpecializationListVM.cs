using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Specialization
{
    public class SpecializationListVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int DoctorCount { get; set; }
    }
}
