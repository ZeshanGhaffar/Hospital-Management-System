using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.DTO;
//using JwtAuth.Dtos;
//using JwtAuth.ViewModels;
//using JwtAuth.ViewModels;

namespace JwtAuth.Services.Interfaces;

public interface IDoctorService
{
    Task<DoctorCreateEditVM?> GetForEditAsync(int id);
    Task<int> CreateDoctorAsync(DoctorCreateEditVM vm);

    //Task<AppointmentResponseVM> CreateAppointmentAsync(CreateAppointmentRequest obj);
    Task<AppointmentResponseVM> CreateAppointmentAsync(CreateAppointmentRequest obj, int currentUserId);
    //doctor availablity
    Task<List<DoctorAvailabilityVM>> GetDoctorsBySpecialization(int specializationId);

    //Update availablity
    //Task<Doctor?> UpdateDoctorAsync(int id, Doctor doct);
    Task<Doctor?> UpdateDoctorAsync(int id, DoctorCreateEditVM vm);


    //Fetch Slots (new)
    Task<List<AvailableSlotVM>> GetAvailableSlotsAsync(int doctorId, int scheduleDetailId);

    //Task<List<AvailableSlotVM>> GetAvailableSlotsAsync(int doctorId, DateTime targetDate);
    // DoctorDetails

    Task<DoctorDetailsVM?> GetDoctorDetailsFullAsync(int id);

    // Doctor Appointments get
    Task<List<DoctorPatientVM>> GetMyAppointmentsAsync(int doctorId, int staffId);

    // Doctor GetPatientDetail
    Task<PatientDetailVM?> GetPatientDetailAsync(int appointmentId);

    // Doctor avePrescription
    Task<int> SavePrescriptionAsync(SavePrescriptionRequest request, int userId);

    //GetPrescriptionDetailsAsync
    Task<List<PrescriptionPrintVM>> GetAllPrescriptionsAsync(int doctorId);
    Task<PrescriptionPrintVM?> GetPrescriptionDetailsAsync(int prescriptionId);

    //SaveDiagnosisAsync
    Task<int> SaveDiagnosisAsync(SaveDiagnosisRequest request, int userId);
    Task<Diagnosis?> GetDiagnosisAsync(int appointmentId);

    Task<bool> SoftDeleteDoctorAsync(int id, int? deletedByUserId);
}
