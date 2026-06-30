using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.ViewModels;
//using Hospital.Shared.Models;
//using JwtAuth.ViewModels;

namespace JwtAuth.Services.Interfaces;

public interface IScheduleService
{
    Task CreateScheduleAsync(DoctorScheduleVM model);
    Task<ScheduleDetailsVM> GetScheduleDetailsAsync(int id);

    //past schedules filter kiya aur raw Schedule return kiya.

    List<Schedule> GetPastSchedules(List<Schedule> schedules);


    //doctor ke schedules ke slots ko readable DisplayDate mein convert karta hai
    Task<List<Doctor>> GetDoctorsBySpecializationAsync(int specId);


    Task<Schedule> UpdateScheduleAsync(int id, DoctorScheduleVM model);
}
