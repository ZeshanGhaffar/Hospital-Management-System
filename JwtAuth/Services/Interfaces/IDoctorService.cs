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
    Task<Doctor> CreateDoctorAsync(Doctor doct);
    Task<AppointmentResponseVM> CreateAppointmentAsync(CreateAppointmentRequest obj);

    //doctor availablity
    Task<List<DoctorAvailabilityVM>> GetDoctorsBySpecialization(int specializationId);

    //Update availablity
    Task<Doctor?> UpdateDoctorAsync(int id, Doctor doct);

    //Fetch Slots (new)
    Task<List<AvailableSlotVM>> GetAvailableSlotsAsync(int doctorId, int scheduleDetailId);


    // DoctorDetails

    Task<DoctorDetailsVM?> GetDoctorDetailsFullAsync(int id);

    // Doctor Appointments get
    Task<List<DoctorPatientVM>> GetMyAppointmentsAsync(int doctorId);

    // Doctor GetPatientDetail
    Task<PatientDetailVM?> GetPatientDetailAsync(int appointmentId);

    // Doctor avePrescription
    Task<int> SavePrescriptionAsync(SavePrescriptionRequest request, int userId);

    //GetPrescriptionDetailsAsync
    Task<PrescriptionPrintVM?> GetPrescriptionDetailsAsync(int prescriptionId);

    //SaveDiagnosisAsync
    Task<int> SaveDiagnosisAsync(SaveDiagnosisRequest request, int userId);
    Task<Diagnosis?> GetDiagnosisAsync(int appointmentId);
}
