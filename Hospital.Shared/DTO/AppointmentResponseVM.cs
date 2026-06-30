namespace HospMSmvc.DTO
{
    public class AppointmentResponseVM
    {
        public int AppointmentId { get; set; }

        public string TokenNumber { get; set; }

        public DateTime AppointmentDate { get; set; }
        public string? AppointmentTime { get; set; }
        
        public string? Status { get; set; }

        // =========================
        // PATIENT
        // =========================
        //public DateTime AppointmentTime { get; set; }
        public int PatientId { get; set; }

        public string PatientName { get; set; }

        public string MRN { get; set; }

        public string PhoneNo { get; set; }

        public string Gender { get; set; }

        public int? Age { get; set; }

        // =========================
        // DOCTOR
        // =========================

        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        public string Specialization { get; set; }

        public string ScheduleTime { get; set; }    

        // =========================
        // SCHEDULE
        // =========================

        public string DayOfWeek { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int MaxPatients { get; set; }


        // Audit Fields
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
