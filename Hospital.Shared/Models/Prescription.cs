using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models
{
    public class Prescription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VisitId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        public int VitalId { get; set; }

        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation
        public Visit? Visit { get; set; }
        public Doctor? Doctor { get; set; }
        public ICollection<PrescriptionDetail>? PrescriptionDetails { get; set; }
    }
}
