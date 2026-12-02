using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using HospMSmvc.DTO;
using HospMSmvc.Services.Interfaces;

namespace HospMSmvc.Services.Implementations;

public class AppointmentClientService : IAppointmentClientService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AppointmentClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Appointment/get");

        if (!response.IsSuccessStatusCode)
            return new();

        return await response.Content.ReadFromJsonAsync<List<Appointment>>() ?? new();
    }

    public async Task<AppointmentResponseVM?> CreateAsync(CreateAppointmentRequest request)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Appointment/create", request);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();

        return System.Text.Json.JsonSerializer.Deserialize<AppointmentResponseVM>(
            json,
            new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }


    public async Task<Doctor?> GetDoctorAsync(int doctorId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/details/{doctorId}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Doctor>();
    }

    public async Task<Patient?> GetPatientAsync(int patientId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Patient/details/{patientId}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Patient>();
    }

    public async Task<List<AvailableSlotVM>> GetAvailableSlotsAsync(int doctorId, int scheduleDetailId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/available-slots/{doctorId}/{scheduleDetailId}");
        if (!response.IsSuccessStatusCode) return new();
        return await response.Content.ReadFromJsonAsync<List<AvailableSlotVM>>() ?? new();
    }


    //public async Task<AppointmentVM> BuildCreateVMAsync(int doctorId, int patientId, int scheduleDetailId)
    //{
    //    var doctor = await GetDoctorAsync(doctorId);
    //    var patient = await GetPatientAsync(patientId);

    //    if (doctor == null || patient == null)
    //        throw new Exception("Doctor ya Patient nahi mila.");

    //    return new AppointmentVM
    //    {
    //        DoctorId = doctorId,
    //        PatientId = patientId,
    //        DoctorName = doctor.Name,
    //        PatientName = patient.PName,
    //        Specialization = doctor.Specialization?.Name,
    //        AppointmentTime = "Please Select Slot",
    //        TokenNumber = "Will Generate After Confirmation",
    //        MaxPatients = 1,
    //        AvailableSlots = await GetAvailableSlotsAsync(doctorId, scheduleDetailId)
    //    };
    //}


    public async Task<AppointmentVM> BuildCreateVMAsync(int doctorId, int patientId, int scheduleDetailId)
    {
        var doctor = await GetDoctorAsync(doctorId);
        var patient = await GetPatientAsync(patientId);

        if (doctor == null || patient == null)
            throw new Exception("Doctor ya Patient nahi mila.");

        string specName = doctor.Specialization?.Name;
        if (string.IsNullOrEmpty(specName) && doctor.DoctorSpecializations != null)
        {
            specName = doctor.DoctorSpecializations
                .Select(x => x.Specialization?.Name)
                .FirstOrDefault(x => !string.IsNullOrEmpty(x));
        }


        return new AppointmentVM
        {
            DoctorId = doctorId,
            PatientId = patientId,
            DoctorName = doctor.Name,
            PatientName = patient.PName,
            ConsultationFee = doctor.ConsultationFee ?? 0,
            //Specialization = doctor.Specialization?.Name,
            Specialization = !string.IsNullOrEmpty(specName) ? specName : "General Physician",
            AppointmentTime = "Please Select Slot",
            TokenNumber = "Will Generate After Confirmation",
            MaxPatients = 1,
            SelectedScheduleDetailId = scheduleDetailId,
            // Slots generate karne ka kaam direct is helper method se hoga
            AvailableSlots = await GetAvailableSlotsAsync(doctorId, scheduleDetailId)
        };
    }


    //public Task<CreateAppointmentRequest> BuildRequestAsync(AppointmentVM appointment)
    //{
    //    return Task.FromResult(new CreateAppointmentRequest
    //    {
    //        DoctorId = appointment.DoctorId,
    //        PatientId = appointment.PatientId,
    //        ScheduleDetailId = appointment.SelectedScheduleDetailId,
    //        AppointmentDate = appointment.AppointmentDate,
    //        SlotStartTime = appointment.SlotStartTime,
    //        SlotEndTime = appointment.SlotEndTime
    //    });
    //}
    public Task<CreateAppointmentRequest> BuildRequestAsync(AppointmentVM appointment)
    {
        return Task.FromResult(new CreateAppointmentRequest
        {
            DoctorId = appointment.DoctorId,
            PatientId = appointment.PatientId,

            // 🟢 FIX: int? ko int mein safely extract karein (agar null ho to 0)
            ScheduleDetailId = appointment.SelectedScheduleDetailId ?? 0,

            AppointmentDate = appointment.AppointmentDate,

            // 🟢 FIX: DateTime? ko DateTime mein safely extract karein (agar null ho to AppointmentDate)
            SlotStartTime = appointment.SlotStartTime ?? appointment.AppointmentDate,
            SlotEndTime = appointment.SlotEndTime ?? appointment.AppointmentDate.AddMinutes(15)
        });
    }


    public async Task<Appointment?> GetByIdAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Appointment/details/{id}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Appointment>();
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Appointment/update-status/{id}",

            new { Status = status });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"Appointment/delete/{id}");
        return response.IsSuccessStatusCode;
    }
}
