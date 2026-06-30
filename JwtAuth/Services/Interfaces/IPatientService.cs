using Hospital.Shared.Models;
//using JwtAuth.Dtos;
using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IPatientService
{
    Task<Patient> CreatePatientAsync(Patient pat);

    //Task<AppointmentVM> SavePatientAppointmentAsync(AppointmentVM vm);
}
