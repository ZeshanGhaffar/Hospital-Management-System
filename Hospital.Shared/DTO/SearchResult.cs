using Hospital.Shared.Models;
//using Hospital.Shared.Models;

namespace HospMSmvc.DTO;

public class SearchResult
{
    public List<Patient> Patients { get; set; }
    public List<string> Phones { get; set; }
}
