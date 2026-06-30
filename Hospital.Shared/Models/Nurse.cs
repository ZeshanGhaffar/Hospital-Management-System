using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.Models
{
    public class Nurse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? CNIC { get; set; }

        public string? Gender { get; set; }

        public string? PhoneNo { get; set; }

        public string? Email { get; set; }

        public int? Age { get; set; }

        public string? Address { get; set; }

        public string? Qualification { get; set; }   // e.g. BSN, Diploma

        public string? Department { get; set; }      // e.g. OPD, Emergency, ICU

        public string? ShiftTiming { get; set; }     // Morning, Evening, Night

        public DateTime? JoiningDate { get; set; }

        public bool IsActive { get; set; } = true;

        public string PNCRegistrationNo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }
    }

}
