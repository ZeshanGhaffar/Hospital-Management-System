using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Nurse;

namespace JwtAuth.Services.Interfaces;

public interface INurseService
{//doctor ki today appointments 
    Task<List<NurseAppointmentVM>> GetTodayAppointmentsAsync(int nurseStaffId);

    // patient ke vitals save karna
    Task<Vitals> SaveVitalsAsync(Vitals vitals);

    // patient ka visit save karna
    Task<Visit> SaveVisitAsync(Visit visit);

    Task<List<Nurse>> GetAllAsync();
    Task<Nurse?> GetByIdAsync(int id);
    Task<Nurse> CreateAsync(Nurse nurse, int userId); // not used
    Task<Nurse?> UpdateAsync(int id, Nurse nurse, int userId);
    Task<bool> DeleteAsync(int id);
    Task<List<Visit>> GetActiveVisitsAsync();
}
