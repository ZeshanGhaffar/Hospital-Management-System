using Hospital.Shared.Models;

namespace HospMSmvc.DTO
{
    public class ConflictResponse
    {
        public string message { get; set; }
        public Patient patient { get; set; }
        public bool isExistingPatient { get; set; }
    }
}
