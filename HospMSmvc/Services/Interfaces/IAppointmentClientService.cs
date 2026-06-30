using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using HospMSmvc.DTO;

namespace HospMSmvc.Services.Interfaces
{
    public interface IAppointmentClientService
    {
        Task<List<Appointment>> GetAllAsync();
        Task<AppointmentResponseVM?> CreateAsync(CreateAppointmentRequest request);

        Task<Doctor?> GetDoctorAsync(int doctorId);
        Task<Patient?> GetPatientAsync(int patientId);
        Task<List<AvailableSlotVM>> GetAvailableSlotsAsync(int doctorId, int scheduleDetailId);


        Task<AppointmentVM> BuildCreateVMAsync(int doctorId, int patientId, int scheduleDetailId);
        Task<CreateAppointmentRequest> BuildRequestAsync(AppointmentVM appointment);


        Task<Appointment?> GetByIdAsync(int id);
        Task<bool> UpdateStatusAsync(int id, string status);
        Task<bool> DeleteAsync(int id);
    }
}
