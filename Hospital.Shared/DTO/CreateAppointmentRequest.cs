namespace HospMSmvc.DTO
{
    public class CreateAppointmentRequest
    {
        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public int ScheduleDetailId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public DateTime SlotStartTime { get; set; }  
        public DateTime SlotEndTime { get; set; }   
    }
}
