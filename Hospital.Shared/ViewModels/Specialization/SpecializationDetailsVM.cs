using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Specialization
{
    public class SpecializationDetailsVM
    {
        public SpecializationListVM Spec { get; set; } = new();
        public List<DoctorBasicVM> Doctors { get; set; } = new();
    }
}
