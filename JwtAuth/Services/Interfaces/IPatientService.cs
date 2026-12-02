using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using Hospital.Shared.ViewModels.Patient;

namespace JwtAuth.Services.Interfaces;

public interface IPatientService
{
    Task<Patient> CreatePatientAsync(Patient pat);
    Task<List<PatientHistoryVM>> GetPatientMedicalHistoryAsync(int patientId);

    Task<PatientPortalDashboardVM> GetPatientPortalDashboardAsync(int patientId);
    Task<IEnumerable<PrescriptionPrintVM>> GetPatientPrescriptionsAsync(int patientId);
    Task<IEnumerable<LabOrder>> GetPatientLabReportsAsync(int patientId);
    Task<IEnumerable<ChargeCapture>> GetPatientInvoicesAsync(int patientId);


    //Task<AppointmentVM> SavePatientAppointmentAsync(AppointmentVM vm);
}
