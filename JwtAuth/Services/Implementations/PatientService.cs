using Hospital.Shared.Models;
//using JwtAuth.Dtos;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using Hospital.Shared.ViewModels.Patient;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class PatientService : IPatientService
{
    private readonly HospitalManagementSContext _context;
    private readonly INotificationService _notificationService;
    public PatientService(HospitalManagementSContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    //public async Task<Patient> CreatePatientAsync(Patient dto)
    //{
    //    // ================================
    //    // NORMALIZE INPUT
    //    // ================================

    //    string name = dto.PName?.Trim().ToLower() ?? "";
    //    string phone = dto.PhoneNo?.Trim() ?? "";

    //    // ================================
    //    // DUPLICATE CHECK (MOVE FROM CONTROLLER)
    //    // ================================

    //    var existingPatient = await _context.patient.FirstOrDefaultAsync(p => p.PhoneNo.Trim() == phone && p.PName.ToLower().Trim() == name);

    //    if (existingPatient != null)
    //    {
    //        throw new PatientAlreadyExistsException(existingPatient);
    //    }

    //    // 1. Patient Entity mapping mein Email property map karein
    //    var patient = new Patient
    //    {
    //        PName = dto.PName,
    //        Email = dto.Email, //  Patient table mein form se aane wala email set kiya
    //        CNIC = dto.CNIC,
    //        Gender = dto.Gender,
    //        PhoneNo = dto.PhoneNo,
    //        Address = dto.Address,
    //        Age = dto.Age,

    //        MRN = await GenerateMRN(),
    //        CreatedAt = DateTime.Now,
    //        LastVisit = DateTime.Now,
    //        IsActive = true
    //    };

    //    _context.patient.Add(patient);
    //    await _context.SaveChangesAsync(); // 1. Patient Saved

    //    // 2. Create User Account for Patient Portal Login
    //    var passwordHasher = new PasswordHasher<User>();
    //    string tempPassword = "Patient@123"; // Default temporary password

    //    //  Target email setup: Pehle dto.Email, phir patient.Email, aakhir mein dummy fallback
    //    string targetEmail = !string.IsNullOrWhiteSpace(patient.Email)
    //        ? patient.Email
    //        : $"{patient.MRN.ToLower()}@hospital.com";

    //    var newUser = new User
    //    {
    //        UserLoginName = patient.PhoneNo, // Phone number as username
    //        Email = targetEmail, //  Patient ka real email yahan User table mein assign hua
    //        PasswordHash = passwordHasher.HashPassword(null, tempPassword),
    //        Role = "Patient",
    //        PatientId = patient.Id, //  PatientId FK Link
    //        IsActive = true,
    //        CreatedAt = DateTime.Now,
    //        UpdatedAt = DateTime.Now
    //    };

    //    _context.user.Add(newUser);
    //    await _context.SaveChangesAsync(); // 2. User Account Saved

    //    // 3.  Send Live Email using your INotificationService
    //    try
    //    {
    //        string subject = "Welcome to Hospital Portal - Your Login Credentials";
    //        string htmlMessage = $@"
    //        <h3>Hello {patient.PName},</h3>
    //        <p>Your patient account has been successfully created at our hospital portal.</p>
    //        <p><b>Your Login Details:</b></p>
    //        <ul>
    //            <li><b>Username (Phone No):</b> {patient.PhoneNo}</li>
    //            <li><b>Temporary Password:</b> {tempPassword}</li>
    //        </ul>
    //        <p>You can now log in to the Patient Portal to view your medical history, prescriptions, and lab reports.</p>
    //        <br/>
    //        <p>Best Regards,</p>
    //        <p><b>Hospital Management Team</b></p>";

    //        await _notificationService.SendEmailAsync(
    //            email: targetEmail, //  Registered Real Email par live email bhejein
    //            subject: subject,
    //            htmlMessage: htmlMessage,
    //            recipientName: patient.PName,
    //            eventTrigger: "Patient Registration"
    //        );
    //    }
    //    catch (Exception ex)
    //    {
    //        // Agar email mein koi issue ho toh log print kar lein taake patient creation fail na ho
    //        Console.WriteLine($"Failed to send registration email: {ex.Message}");
    //    }

    //    return patient;
    //}


    public async Task<Patient> CreatePatientAsync(Patient dto)
    {
        // ================================
        // NORMALIZE INPUT SAFELY
        // ================================
        string name = dto.PName?.Trim().ToLower() ?? "";
        string phone = dto.PhoneNo?.Trim() ?? "";

        // ================================
        // SAFE DUPLICATE CHECK (Null-Safe)
        // ================================
        var existingPatient = await _context.patient
            .Where(p => p.PhoneNo != null && p.PName != null)
            .FirstOrDefaultAsync(p => p.PhoneNo.Trim() == phone && p.PName.ToLower().Trim() == name);

        if (existingPatient != null)
        {
            throw new PatientAlreadyExistsException(existingPatient);
        }

        // ================================
        // PATIENT ENTITY MAPPING
        // ================================
        var patient = new Patient
        {
            PName = dto.PName,
            Email = dto.Email,
            CNIC = dto.CNIC,
            Gender = dto.Gender,
            PhoneNo = dto.PhoneNo,
            Address = dto.Address,
            Age = dto.Age,

            MRN = await GenerateMRN(),
            CreatedAt = DateTime.Now,
            LastVisit = DateTime.Now,
            IsActive = true
        };

        _context.patient.Add(patient);
        await _context.SaveChangesAsync(); // 1. Patient Saved

        // ================================
        // CREATE USER ACCOUNT FOR PORTAL
        // ================================
        var passwordHasher = new PasswordHasher<User>();
        string tempPassword = "Patient@123"; // Default temporary password

        string targetEmail = !string.IsNullOrWhiteSpace(patient.Email)
            ? patient.Email
            : $"{patient.MRN.ToLower()}@hospital.com";

        var newUser = new User
        {
            UserLoginName = patient.PhoneNo, // Phone number as username
            Email = targetEmail,
            PasswordHash = passwordHasher.HashPassword(null, tempPassword),
            Role = "Patient",
            PatientId = patient.Id, // PatientId FK Link
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.user.Add(newUser);
        await _context.SaveChangesAsync(); // 2. User Account Saved

        // ================================
        // SEND LIVE EMAIL (With Complete Template)
        // ================================
        try
        {
            string subject = "Welcome to Hospital Portal - Your Login Credentials";
            string htmlMessage = $@"
            <h3>Hello {patient.PName},</h3>
            <p>Your patient account has been successfully created at our hospital portal.</p>
            <p><b>Your Login Details:</b></p>
            <ul>
                <li><b>Username (Phone No):</b> {patient.PhoneNo}</li>
                <li><b>Temporary Password:</b> {tempPassword}</li>
            </ul>
            <p>You can now log in to the Patient Portal to view your medical history, prescriptions, and lab reports.</p>
            <br/>
            <p>Best Regards,</p>
            <p><b>Hospital Management Team</b></p>";

            await _notificationService.SendEmailAsync(
                email: targetEmail,
                subject: subject,
                htmlMessage: htmlMessage,
                recipientName: patient.PName,
                eventTrigger: "Patient Registration"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to send registration email: {ex.Message}");
        }

        return patient;
    }

    public class PatientAlreadyExistsException : Exception
    {
        public Patient ExistingPatient { get; }
        public PatientAlreadyExistsException(Patient patient)
            : base("Patient already exists")
        {
            ExistingPatient = patient;
        }
    }


    //--------------------

    public async Task<List<PatientHistoryVM>> GetPatientMedicalHistoryAsync(int patientId)
    {
        return await _context.prescription
            .Where(p => p.PatientId == patientId && p.IsActive)
            .Include(p => p.Doctor)
            .Include(p => p.Visit)
            .Include(p => p.PrescriptionDetails)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PatientHistoryVM
            {
                PrescriptionId = p.Id,
                VisitDate = p.CreatedAt,

                // Doctor.Name mapping fixed
                DoctorName = p.Doctor != null ? p.Doctor.Name : "N/A",

                //  Visit/Symptoms se Chief Complaint fetch ki
                ChiefComplaint = p.Visit != null ? p.Visit.Symptoms : "N/A",

                //  FollowUpReason ko as Diagnosis placeholder map kiya
                Diagnosis = p.FollowUpReason ?? "N/A",

                //  PrescriptionDetails mapping
                Medicines = p.PrescriptionDetails.Select(m => new MedicineHistoryVM
                {
                    MedicineName = m.MedicineName,
                    GenericName = m.GenericName,
                    DosageForm = m.DosageForm,
                    Strength = m.Strength,
                    Route = m.Route,
                    Frequency = m.Frequency,
                    Duration = m.Duration,
                    Instructions = m.Instructions
                }).ToList()
            })
            .ToListAsync();
    }


    public async Task<PatientPortalDashboardVM> GetPatientPortalDashboardAsync(int patientId)
    {
        var patient = await _context.patient.FindAsync(patientId);
        if (patient == null) throw new Exception("Patient not found.");

        var prescriptions = await GetPatientPrescriptionsAsync(patientId);
        var labReports = await GetPatientLabReportsAsync(patientId);
        var invoices = await GetPatientInvoicesAsync(patientId);

        return new PatientPortalDashboardVM
        {
            PatientId = patient.Id,
            PatientName = patient.PName,
            MRN = patient.MRN,
            PhoneNo = patient.PhoneNo,
            Gender = patient.Gender,
            Age = patient.Age,
            TotalPrescriptions = prescriptions.Count(),
            TotalLabReports = labReports.Count(),
            UnpaidInvoicesCount = invoices.Count(i => i.Status == ChargeCaptureStatus.PendingBilling),
            RecentPrescriptions = prescriptions.Take(5).ToList(),
            RecentLabReports = labReports.Take(5).ToList(),
            RecentInvoices = invoices.Take(5).ToList()
        };
    }

    public async Task<IEnumerable<PrescriptionPrintVM>> GetPatientPrescriptionsAsync(int patientId)
    {
        var prescriptions = await _context.prescription
            .Include(p => p.Doctor)
            .Include(p => p.Appointment)
            .Where(p => p.Appointment.PatientId == patientId && p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var result = new List<PrescriptionPrintVM>();
        foreach (var p in prescriptions)
        {
            result.Add(new PrescriptionPrintVM
            {
                PrescriptionId = p.Id,
                PrescriptionDate = p.CreatedAt,
                PatientId = patientId,
                PatientName = p.Appointment?.Patient?.PName ?? "",
                PhoneNo = p.Appointment?.Patient?.PhoneNo ?? "",
                DoctorId = p.DoctorId,
                DoctorName = p.Doctor?.Name ?? "Doctor",
                TokenNumber = p.Appointment?.TokenNumber ?? "",
                VisitDate = p.Appointment?.AppointmentDate ?? p.CreatedAt
            });
        }
        return result;
    }

    public async Task<IEnumerable<LabOrder>> GetPatientLabReportsAsync(int patientId)
    {
        return await _context.laborder
            .Include(l => l.Details)
            .Where(l => l.PatientId == patientId && l.IsActive)
            .OrderByDescending(l => l.OrderDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<ChargeCapture>> GetPatientInvoicesAsync(int patientId)
    {
        return await _context.ChargeCaptures
            .Include(c => c.Items)
            .Where(c => c.PatientId == patientId && !c.IsDeleted)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }


    // =========================================
    // GENERATE MRN
    // =========================================
    private async Task<string> GenerateMRN()
    {
        var lastPatient = await _context.patient
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (lastPatient != null && !string.IsNullOrEmpty(lastPatient.MRN))
        {
            string lastMrn = lastPatient.MRN.Replace("MRN-", "");
            if (int.TryParse(lastMrn, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return "MRN-" + nextNumber.ToString("D6");
    }


}