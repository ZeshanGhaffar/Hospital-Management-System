using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Specialization
{
    public class DoctorBasicVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}
