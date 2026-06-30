using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models
{
    public class Vitals
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int VisitId { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Temperature { get; set; }      // °F

        [Column(TypeName = "decimal(5,2)")]
        public decimal? SugarLevel { get; set; }       // mg/dL

        [Column(TypeName = "decimal(5,2)")]
        public decimal? SystolicBP { get; set; }       // mmHg

        [Column(TypeName = "decimal(5,2)")]
        public decimal? DiastolicBP { get; set; }      // mmHg

        public int? Respiratory { get; set; }          // breaths/min

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Pulse { get; set; }            // beats/min

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Weight { get; set; }           // kg

        [Column(TypeName = "decimal(5,2)")]
        public decimal? SpecificVitals { get; set; }

        [StringLength(500)]
        public string? OtherDetails { get; set; }

        public int NurseId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
        public Visit? Visit { get; set; }
        public StaffMember? Nurse { get; set; }
    }
}
