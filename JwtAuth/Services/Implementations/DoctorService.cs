using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.DTO;
using HospMSmvc.ViewModels;
using JwtAuth.Data;
//using JwtAuth.Dtos;

using JwtAuth.Services.Interfaces;
//using JwtAuth.ViewModels;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;


namespace JwtAuth.Services.Implementations;

public class DoctorService : IDoctorService
{
    private readonly HospitalManagementSContext _context;
    private readonly ISlotService _slotService;
    private readonly IActivityLogService _logService;
    public DoctorService(HospitalManagementSContext context, ISlotService slotService, IActivityLogService logService)
    {
        _context = context;
        _slotService = slotService;
        _logService = logService;
    }

    public async Task<Doctor> CreateDoctorAsync(Doctor obj)
    {
        var doctor = new Doctor
        {
            Name = obj.Name,
            PhoneN = obj.PhoneN,
            Email = obj.Email,
            Gender = obj.Gender,
            Age = obj.Age,
            Address = obj.Address,
            SpecializationId = obj.SpecializationId,
            CNIC = obj.CNIC,
            PMDCNo = obj.PMDCNo,
            Qualification = obj.Qualification,
            ExperienceYears = obj.ExperienceYears,
            ConsultationFee = obj.ConsultationFee,
            Shift = obj.Shift,
            RoomNo = obj.RoomNo,
            IsAvailable = obj.IsAvailable,

            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            CreatedBy = 1,
            UpdatedBy = 1

        };
        _context.doctor.Add(doctor);
        await _context.SaveChangesAsync();

        return doctor;
    }


    //---------------------
    //Update doctor

    public async Task<Doctor?> UpdateDoctorAsync(int id, Doctor obj)
    {
        var doctor = await _context.doctor.FindAsync(id);

        if (doctor == null)
            return null;


        doctor.Name = obj.Name;
        doctor.CNIC = obj.CNIC;
        doctor.Gender = obj.Gender;
        doctor.Age = obj.Age;
        doctor.SpecializationId = obj.SpecializationId;
        doctor.PMDCNo = obj.PMDCNo;
        doctor.Qualification = obj.Qualification;
        doctor.ExperienceYears = obj.ExperienceYears;
        doctor.ConsultationFee = obj.ConsultationFee;
        doctor.Shift = obj.Shift;
        doctor.RoomNo = obj.RoomNo;
        doctor.PhoneN = obj.PhoneN;
        doctor.Email = obj.Email;
        doctor.Address = obj.Address;
        doctor.IsActive = obj.IsActive;
        doctor.IsAvailable = obj.IsAvailable;
        doctor.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return doctor;
    }


    //---------------------
    //appointmetn create new

    public async Task<AppointmentResponseVM> CreateAppointmentAsync(CreateAppointmentRequest obj)
    {
        // ------------------------
        // DOCTOR

        var doctor = await _context.doctor
            .Include(d => d.Specialization)
            .FirstOrDefaultAsync(d => d.Id == obj.DoctorId);

        // ------------------------
        // PATIENT

        var patient = await _context.patient
            .FirstOrDefaultAsync(p => p.Id == obj.PatientId);

        if (doctor == null || patient == null)
            throw new Exception("Doctor ya Patient exist nahi karte.");

        // ------------------------
        // SCHEDULE DETAIL

        var scheduleDetail = await _context.scheduleDetail
            .FirstOrDefaultAsync(s =>
                s.Id == obj.ScheduleDetailId &&
                s.IsAvailable == true);

        if (scheduleDetail == null)
            throw new Exception("Schedule available nahi.");

        // ------------------------
        // 🔥 REAL VALIDATIONS (HOSPITAL RULE)


        // 1. DATE CHECK
        var appointmentDate = obj.AppointmentDate == default(DateTime)
            ? DateTime.Now
            : obj.AppointmentDate;

        // 2. DAY CHECK (OPTIONAL IF YOU HAVE RULES)
        var day = appointmentDate.DayOfWeek;

        // ------------------------
        // LAST APPOINTMENT (PER DOCTOR + PER DAY)


        DateTime nextStart = obj.SlotStartTime;
        DateTime nextEnd = obj.SlotEndTime;

        // ------------------------
        // TOKEN GENERATION


        var token = $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Random.Shared.Next(100, 999)}";

        // ------------------------
        // APPOINTMENT SAVE


        var appointment = new Appointment
        {
            DoctorId = doctor.Id,
            PatientId = patient.Id,
            ScheduleDetailId = scheduleDetail.Id,

            AppointmentDate = appointmentDate,

            Status = "Pending",
            TokenNumber = token,

            SlotStartTime = nextStart,
            SlotEndTime = nextEnd,

            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            CreatedBy = 1,
            UpdatedBy = 1,
            IsActive = true
        };

        _context.appointment.Add(appointment);
        await _context.SaveChangesAsync();

        // ------------------------
        // RESPONSE (FINAL OUTPUT)


        return new AppointmentResponseVM
        {
            AppointmentId = appointment.Id,
            AppointmentDate = appointment.AppointmentDate,

            TokenNumber = appointment.TokenNumber,
            Status = appointment.Status,
            CreatedAt = appointment.CreatedAt,

            PatientId = patient.Id,
            PatientName = patient.PName,

            Age = patient.Age ?? 0,
            Gender = patient.Gender,

            DoctorId = doctor.Id,
            DoctorName = doctor.Name,
            Specialization = doctor.Specialization?.Name,

            // 🔥 FINAL REAL HOSPITAL FORMAT
            AppointmentTime =
                $"{appointment.AppointmentDate:dd-MMM-yyyy} | {nextStart:hh:mm tt} - {nextEnd:hh:mm tt}",

            StartTime = scheduleDetail.StartTime.Value,
            EndTime = scheduleDetail.EndTime.Value,
            MaxPatients = scheduleDetail.MaxPatientsPerSlot
        };
    }


    //---------------------
    //doctor availability
    public async Task<List<DoctorAvailabilityVM>> GetDoctorsBySpecialization(int specializationId)
    {
        var doctors = await _context.doctor
      .Include(d => d.Schedules)
          .ThenInclude(s => s.ScheduleDetails)
      .Include(d => d.Specialization)
      .Where(d => d.SpecializationId == specializationId)
      .ToListAsync();

        var result = doctors
            .Select(d =>
            {
                var nearest = GetNearestSlot(d);

                // doctor has no valid future slot
                if (nearest == null)
                    return null;

                return new DoctorAvailabilityVM
                {
                    DoctorId = d.Id,

                    DoctorName = d.Name,

                    Specialization = d.Specialization?.Name,

                    // today available or not
                    IsAvailableToday = nearest.IsAvailableToday,

                    // actual nearest available date
                    NextAvailableDate = nearest.ScheduleDate,

                    // nearest slot detail
                    NearestSlot = nearest.Slot
                };
            })

            // remove null doctors
            .Where(x => x != null)

            // =========================
            // PRIORITY 1:
            // TODAY AVAILABLE DOCTORS FIRST
            // =========================
            .OrderByDescending(x => x.IsAvailableToday)

            // =========================
            // PRIORITY 2:
            // NEAREST AVAILABLE DATE
            // =========================
            .ThenBy(x => x.NextAvailableDate)

            // =========================
            // PRIORITY 3:
            // NEAREST TIME SLOT
            // =========================
            .ThenBy(x => x.NearestSlot.StartTime)

            // =========================
            // ONLY 1 NEAREST DOCTOR
            // =========================
            .Take(1)

            .ToList();

        return result;
    }

    //---------------------
    public enum ScheduleTypeEnum
    {
        Custom = 1,
        Weekly = 2,
        Monthly = 3
    }

    private string GetScheduleTypeName(int type)
    {
        return Enum.IsDefined(typeof(ScheduleTypeEnum), type)
            ? ((ScheduleTypeEnum)type).ToString()
            : "Unknown";
    }
    //---------------------


    // 2 helper service
    private NearestSlotResultVM GetNearestSlot(Doctor doctor)
    {
        var now = DateTime.Now;
        var today = now.Date;

        var allSlots = doctor.Schedules
            .SelectMany(schedule => schedule.ScheduleDetails.Select(detail => new
            {
                Schedule = schedule,
                Detail = detail
            }))
            .Where(x => x.Detail.IsAvailable)
            .ToList();

        if (!allSlots.Any())
            return null;

        var calculatedSlots = new List<(Schedule schedule, ScheduleDetail detail, DateTime actualDate)>();

        // =====================================================
        // CALCULATE REAL DATES
        // =====================================================

        foreach (var item in allSlots)
        {
            DateTime? calculatedDate = null;

            // ================= WEEKLY =================
            if (item.Detail.DayOfWeek.HasValue)
            {
                int targetDay = item.Detail.DayOfWeek.Value;

                int daysToAdd =
                    ((targetDay - (int)today.DayOfWeek) + 7) % 7;

                calculatedDate = today.AddDays(daysToAdd);
            }

            // ================= MONTHLY =================
            else if (item.Detail.DayOfMonth.HasValue)
            {
                try
                {
                    var currentMonthDate = new DateTime(
                        today.Year,
                        today.Month,
                        item.Detail.DayOfMonth.Value);

                    calculatedDate =
                        currentMonthDate >= today
                        ? currentMonthDate
                        : currentMonthDate.AddMonths(1);
                }
                catch
                {
                    continue;
                }
            }

            // ================= CUSTOM =================
            else if (item.Detail.CustomDate.HasValue)
            {
                calculatedDate =
                    item.Detail.CustomDate.Value.Date;
            }

            // ================= INVALID =================
            if (!calculatedDate.HasValue)
                continue;

            // =========================
            // BUILD REAL SLOT DATETIME
            // =========================



            // =========================
            // BUILD REAL SLOT DATETIME
            // =========================

            DateTime slotStartDateTime = new DateTime(
                calculatedDate.Value.Year,
                calculatedDate.Value.Month,
                calculatedDate.Value.Day,
                item.Detail.StartTime.Value.Hour,
                item.Detail.StartTime.Value.Minute,
                0
            );

            DateTime slotEndDateTime = new DateTime(
                calculatedDate.Value.Year,
                calculatedDate.Value.Month,
                calculatedDate.Value.Day,
                item.Detail.EndTime.Value.Hour,
                item.Detail.EndTime.Value.Minute,
                0
            );

            // =========================
            // IGNORE OLD DATES
            // =========================

            if (calculatedDate.Value.Date < today)
                continue;

            // =========================
            // IGNORE EXPIRED TODAY SLOT
            // =========================

            if (calculatedDate.Value.Date == today &&
                slotEndDateTime <= now)
            {
                continue;
            }

            // =========================
            // VALID SLOT
            // =========================

            calculatedSlots.Add((
                item.Schedule,
                item.Detail,
                calculatedDate.Value
            ));
        }

        if (!calculatedSlots.Any())
            return null;

        // =====================================================
        // TODAY SLOT
        // =====================================================

        var todaySlot = calculatedSlots
     .Where(x => x.actualDate.Date == today)
     .OrderBy(x => x.detail.StartTime)
     .Cast<(Schedule schedule, ScheduleDetail detail, DateTime actualDate)?>()
     .FirstOrDefault();

        // =====================================================
        // NEXT SLOT
        // =====================================================

        var nearestSlot = todaySlot.HasValue
    ? todaySlot.Value
    : calculatedSlots
        .OrderBy(x => x.actualDate)
        .ThenBy(x => x.detail.StartTime)
        .First();

        // =====================================================
        // DEBUG
        // =====================================================



        var scheduleType = _context.schedule
    .Where(s => s.Id == nearestSlot.schedule.Id)
    .Select(s => s.ScheduleType)
    .FirstOrDefault();

        // =====================================================
        // RETURN RESULT
        // =====================================================

        return new NearestSlotResultVM
        {
            IsAvailableToday = nearestSlot.actualDate.Date == today,

            ScheduleDate = nearestSlot.actualDate,

            ScheduleType = GetScheduleTypeName(scheduleType),

            ScheduleName = nearestSlot.schedule.Name,

            Slot = new ScheduleDetailsVM
            {
                Id = nearestSlot.detail.Id,
                ScheduleId = nearestSlot.schedule.Id,
                ScheduleName = nearestSlot.schedule.Name,

                StartTime = nearestSlot.detail.StartTime,
                EndTime = nearestSlot.detail.EndTime,

                CustomDate = nearestSlot.actualDate,

                SlotDurationMinutes = nearestSlot.detail.SlotDurationMinutes,
                MaxPatientsPerSlot = nearestSlot.detail.MaxPatientsPerSlot,

                ScheduleType = GetScheduleTypeName(scheduleType),

                ScheduleDate = nearestSlot.actualDate,

                // 🔥 ADD THIS (MISSING PART)
                DisplayStartTime = nearestSlot.detail.StartTime.HasValue ? nearestSlot.detail.StartTime.Value.ToString("hh:mm tt") : "-",

                DisplayEndTime = nearestSlot.detail.EndTime.HasValue ? nearestSlot.detail.EndTime.Value.ToString("hh:mm tt") : "-",

                DisplayDate = nearestSlot.actualDate.ToString("dd MMM yyyy")
            }
        };
    }

    //Fetch Slots (new)

    public async Task<List<AvailableSlotVM>> GetAvailableSlotsAsync(int doctorId, int scheduleDetailId)
    {
        var doctor = await _context.doctor
    .Include(d => d.Schedules)
        .ThenInclude(s => s.ScheduleDetails)
            .ThenInclude(sd => sd.ScheduleBreaks)
    .FirstOrDefaultAsync(d => d.Id == doctorId);

        if (doctor == null)
            return new();

        var result = new List<AvailableSlotVM>();

        foreach (var detail in doctor.Schedules.SelectMany(x => x.ScheduleDetails).Where(x => x.IsAvailable && x.Id == scheduleDetailId))
        {

            var slotDate = GetActualScheduleDate(detail);

            if (!slotDate.HasValue)
                continue;

            if (!detail.StartTime.HasValue || !detail.EndTime.HasValue)
                continue;

            var current = detail.StartTime.Value;

            while (current < detail.EndTime.Value)
            {
                var next = current.AddMinutes(detail.SlotDurationMinutes);
                if (next > detail.EndTime.Value)
                    break;

                // ✅ Break time check
                bool isBreakTime =
         detail.ScheduleBreaks.Any(b =>
         current < b.BreakEndTime &&
         next > b.BreakStartTime);

                if (isBreakTime)
                {
                    current = next;
                    continue;
                }


                //----

                DateTime actualStart = new DateTime(slotDate.Value.Year, slotDate.Value.Month, slotDate.Value.Day, current.Hour, current.Minute, 0);

                DateTime actualEnd = new DateTime(slotDate.Value.Year, slotDate.Value.Month, slotDate.Value.Day, next.Hour, next.Minute, 0);

                if (actualEnd <= DateTime.Now)
                {
                    current = next;
                    continue;
                }
                // --

                // ✅ Booked slot check
                bool booked = await _context.appointment.AnyAsync(a => a.ScheduleDetailId == detail.Id && a.SlotStartTime == actualStart && a.SlotEndTime == actualEnd);

                if (!booked)
                {
                    result.Add(new AvailableSlotVM
                    {
                        ScheduleDetailId = detail.Id,

                        SlotStart = actualStart,
                        SlotEnd = actualEnd,

                        DisplayStartTime = actualStart.ToString("hh:mm tt"),
                        DisplayEndTime = actualEnd.ToString("hh:mm tt"),

                        SlotDate = slotDate.Value,
                        DisplayDate = slotDate.Value.ToString("dd MMM yyyy")
                    });
                }

                current = next;
            }
        }

        return result;
    }

    // DoctorDetails

    public async Task<DoctorDetailsVM?> GetDoctorDetailsFullAsync(int id)
    {
        var doctor = await _context.doctor
            .Include(x => x.Specialization)
            .Include(x => x.Schedules)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (doctor == null)
            return null;

        var appointments = await _context.appointment
            .Where(a => a.DoctorId == id)
            .ToListAsync();

        return new DoctorDetailsVM
        {
            Doctor = doctor,
            TotalSchedules = doctor.Schedules.Count,
            ActiveSchedules = doctor.Schedules.Count(x => x.IsActive),
            InactiveSchedules = doctor.Schedules.Count(x => !x.IsActive),
            TotalAppointments = appointments.Count,
            TodayAppointments = appointments.Count(x => x.AppointmentDate.Date == DateTime.Today),
            UpcomingAppointments = appointments.Count(x => x.AppointmentDate.Date > DateTime.Today),
            CancelledAppointments = appointments.Count(x => x.Status == "Cancelled")
        };
    }




    //helper method

    private DateTime? GetActualScheduleDate(ScheduleDetail detail)
    {
        var today = DateTime.Today;

        // CUSTOM
        if (detail.CustomDate.HasValue)
        {
            if (detail.CustomDate.Value.Date >= today)
                return detail.CustomDate.Value.Date;

            return null;
        }

        // WEEKLY
        if (detail.DayOfWeek.HasValue)
        {
            int diff = ((detail.DayOfWeek.Value - (int)today.DayOfWeek) + 7) % 7;


            var date = today.AddDays(diff);

            if (date == today &&
                detail.EndTime.HasValue && detail.EndTime.Value.TimeOfDay <= DateTime.Now.TimeOfDay)

            {
                date = date.AddDays(7);
            }

            return date;
        }



        // MONTHLY
        if (detail.DayOfMonth.HasValue)
        {
            try
            {
                var currentMonthDate = new DateTime(
                    today.Year,
                    today.Month,
                    detail.DayOfMonth.Value);

                if (currentMonthDate >= today)
                    return currentMonthDate;

                var nextMonth = today.AddMonths(1);

                int day = Math.Min(
                    detail.DayOfMonth.Value,
                    DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));

                return new DateTime(
                    nextMonth.Year,
                    nextMonth.Month,
                    day);
            }
            catch
            {
                return null;
            }
        }

        return null;
    }


    //Doctor current appointments
    public async Task<List<DoctorPatientVM>> GetMyAppointmentsAsync(int doctorId)
    {
        var today = DateTime.Today;

        var appointments = await _context.appointment
            .Where(a => a.IsActive &&
                        a.DoctorId == doctorId &&
                        a.SlotStartTime.Date == today &&
                        (a.Status == "Pending" || a.Status == "Confirmed"))
            .Include(a => a.Patient)
            .ToListAsync();

        var result = appointments.Select(a => new DoctorPatientVM
        {
            AppointmentId = a.Id,
            TokenNumber = a.TokenNumber ?? "",
            PatientId = a.PatientId,
            PatientName = a.Patient?.PName ?? "",
            PatientMRN = a.Patient?.MRN ?? "",
            Age = a.Patient?.Age,
            Gender = a.Patient?.Gender,
            SlotTime = $"{a.SlotStartTime:hh:mm tt} - {a.SlotEndTime:hh:mm tt}",
            Status = a.Status ?? "",
            VitalsEntered = _context.vitals
                .Any(v => v.PatientId == a.PatientId &&
                          v.CreatedAt.Date == today),
            PrescriptionDone = _context.prescription
                .Any(p => p.AppointmentId == a.Id && p.IsActive)
        }).ToList();

        return result;
    }


    // ✅ Patient detail + Vitals
    public async Task<PatientDetailVM?> GetPatientDetailAsync(int appointmentId)
    {
        var today = DateTime.Today;

        var appointment = await _context.appointment
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null) return null;

        var vitals = await _context.vitals
            .Where(v => v.PatientId == appointment.PatientId &&
                        v.CreatedAt.Date == today)
            .OrderByDescending(v => v.CreatedAt)
            .FirstOrDefaultAsync();

        var visit = await _context.visit
            .Where(v => v.PatientId == appointment.PatientId && v.VisitDate.Date == today)
            .OrderByDescending(v => v.CreatedAt)
            .FirstOrDefaultAsync();

        return new PatientDetailVM
        {
            AppointmentId = appointment.Id,
            // NEW
            DoctorId = appointment.DoctorId,
            TokenNumber = appointment.TokenNumber ?? "",
            SlotTime = $"{appointment.SlotStartTime:hh:mm tt} - {appointment.SlotEndTime:hh:mm tt}",

            PatientId = appointment.PatientId,
            PatientName = appointment.Patient?.PName ?? "",
            MRN = appointment.Patient?.MRN,
            Age = appointment.Patient?.Age,
            Gender = appointment.Patient?.Gender,
            Phone = appointment.Patient?.PhoneNo,

            Temperature = vitals?.Temperature,
            Pulse = vitals?.Pulse,
            SystolicBP = vitals?.SystolicBP,
            DiastolicBP = vitals?.DiastolicBP,
            Respiratory = vitals?.Respiratory,
            SugarLevel = vitals?.SugarLevel,
            Weight = vitals?.Weight,
            OtherDetails = vitals?.OtherDetails,
            VitalId = vitals?.Id,

            VisitId = visit?.Id,
            Symptoms = visit?.Symptoms
        };
    }

    // ✅ Prescription save
    public async Task<int> SavePrescriptionAsync(SavePrescriptionRequest request, int userId)
    {
        var prescription = new Prescription
        {
            VisitId = request.VisitId,
            AppointmentId = request.AppointmentId,
            DoctorId = request.DoctorId,
            VitalId = request.VitalId,
            IsActive = true,
            CreatedBy = 1,
            UpdatedBy = 1,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.prescription.Add(prescription);
        await _context.SaveChangesAsync();

        foreach (var med in request.Medicines)
        {
            var detail = new PrescriptionDetail
            {
                PrescriptionId = prescription.Id,
                MedType = med.MedType,
                MedicineName = med.MedicineName,
                Instructions = med.Instructions,
                IsActive = true,
                CreatedBy = 1,
                UpdatedBy = 1,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            _context.prescriptionDetail.Add(detail);
        }

        await _context.SaveChangesAsync();
        await _logService.LogAsync(userId, "Created", "Prescription");
        return prescription.Id;
    }


    //GetPrescriptionDetailsAsync

    public async Task<PrescriptionPrintVM?> GetPrescriptionDetailsAsync(int prescriptionId)
    {
        var prescription = await _context.prescription
            .Include(p => p.Doctor)
                .ThenInclude(d => d.Specialization)
            .FirstOrDefaultAsync(p => p.Id == prescriptionId);

        if (prescription == null)
            return null;

        var visit = await _context.visit
            .FindAsync(prescription.VisitId);

        var appointment = await _context.appointment
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == prescription.AppointmentId);

        var diagnosis = await _context.diagnosis
        .Where(d => d.AppointmentId == prescription.AppointmentId && d.IsActive)
        .OrderByDescending(d => d.CreatedAt)
        .FirstOrDefaultAsync();

        var medicines = await _context.prescriptionDetail
            .Where(pd => pd.PrescriptionId == prescriptionId)
            .ToListAsync();

        return new PrescriptionPrintVM
        {
            PrescriptionId = prescription.Id,

            TokenNumber = appointment?.TokenNumber ?? "",

            PatientName = appointment?.Patient?.PName ?? "",
            MRN = appointment?.Patient?.MRN, //new

            Age = appointment?.Patient?.Age,

            Gender = appointment?.Patient?.Gender,

            DoctorName = prescription.Doctor?.Name ?? "",
            PMDCNo = prescription.Doctor?.PMDCNo, //new

            Specialization = prescription.Doctor?.Specialization?.Name ?? "",

            Symptoms = visit?.Symptoms,

            Date = prescription.CreatedAt,

            DiagnosisReason = diagnosis?.Reason,
            DiagnosisType = diagnosis?.DiagnosisType,
            Severity = diagnosis?.Severity,
            DiagnosisDetails = diagnosis?.Details,

            Medicines = medicines.Select(m => new MedicineVM
            {
                MedType = m.MedType,
                MedicineName = m.MedicineName,
                Instructions = m.Instructions

            }).ToList()
        };
    }

    public async Task<int> SaveDiagnosisAsync(SaveDiagnosisRequest request, int userId)
    {
        var diagnosis = new Diagnosis
        {
            AppointmentId = request.AppointmentId,
            Reason = request.Reason,
            DiagnosisType = request.DiagnosisType,
            Severity = request.Severity,
            Details = request.Details,
            IsActive = true,
            CreatedBy = 1,
            UpdatedBy = 1,
            CreatedAt = DateTime.Now,
            UpdateAt = DateTime.Now
        };

        _context.diagnosis.Add(diagnosis);
        await _context.SaveChangesAsync();
        await _logService.LogAsync(userId, "Created", "Diagnosis");

        return diagnosis.Id;
    }

    public async Task<Diagnosis?> GetDiagnosisAsync(int appointmentId)
    {
        return await _context.diagnosis
            .Where(d => d.AppointmentId == appointmentId && d.IsActive)
            .OrderByDescending(d => d.CreatedAt)
            .FirstOrDefaultAsync();
    }
}


