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
    private readonly INotificationService _notificationService;
    private readonly IRadiologyService _radiologyService;

    public DoctorService(HospitalManagementSContext context, ISlotService slotService, IActivityLogService logService, INotificationService notificationService, IRadiologyService radiologyService)
    {
        _context = context;
        _slotService = slotService;
        _logService = logService;
        _notificationService = notificationService;
        _radiologyService = radiologyService;
    }


    // 1. Get Doctor For Edit (ViewModel Mapping in Service)
    public async Task<DoctorCreateEditVM?> GetForEditAsync(int id)
    {
        var doc = await _context.doctor.Include(d => d.DoctorSpecializations)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.IsDeleted == false);

        if (doc == null) return null;

        return new DoctorCreateEditVM
        {
            Id = doc.Id,
            StaffId = doc.StaffId,
            SpecializationIds = doc.DoctorSpecializations.Select(ds => ds.SpecializationId).ToList(),
            DepartmentId = doc.DepartmentId,
            PMDCNo = doc.PMDCNo,
            Qualification = doc.Qualification,
            ExperienceYears = doc.ExperienceYears,
            ConsultationFee = doc.ConsultationFee,
            Shift = doc.Shift,
            RoomNo = doc.RoomNo,
            IsAvailable = doc.IsAvailable,
            IsActive = doc.IsActive,
            PMDCVerificationDate = doc.PMDCVerificationDate,
            PMDCRenewalDate = doc.PMDCRenewalDate,
            PMDCExpiryDate = doc.PMDCExpiryDate,
            PMDCStatus = doc.PMDCStatus
        };
    }

    public async Task<int> CreateDoctorAsync(DoctorCreateEditVM vm)
    {
        if (vm == null) throw new Exception("Doctor data is required.");
        if (vm.StaffId == null || vm.StaffId <= 0) throw new Exception("Please select Doctor Staff.");

        // NAYI VALIDATION:
        if (vm.SpecializationIds == null || !vm.SpecializationIds.Any())
            throw new Exception("Please select at least one Specialization.");

        var staff = await _context.staffMember.AsNoTracking().FirstOrDefaultAsync(x => x.Id == vm.StaffId);
        if (staff == null) throw new Exception("Selected Staff Member does not exist.");
        if (!staff.IsActive) throw new Exception("Selected Staff Member is inactive.");
        if (!string.Equals(staff.Designation, "Doctor", StringComparison.OrdinalIgnoreCase))
            throw new Exception("Selected Staff Member is not designated as Doctor.");

        bool alreadyLinked = await _context.doctor.AnyAsync(x => x.StaffId == staff.Id && x.IsDeleted == false);
        if (alreadyLinked) throw new Exception("This Staff Member is already linked with another Doctor.");

        try
        {
            var doctor = new Doctor
            {
                StaffId = staff.Id,
                Name = staff.Name,
                Age = staff.Age ?? 0,
                Gender = string.IsNullOrWhiteSpace(staff.Gender) ? "Other" : staff.Gender,
                PhoneN = staff.PhoneNo,
                Email = staff.Email,
                Address = staff.Address,
                CNIC = staff.CNIC,
                DepartmentId = vm.DepartmentId ?? staff.DepartmentId,
                // SpecializationId = vm.SpecializationId, <--- ISKO DELETE KAR DIJIE
                PMDCNo = vm.PMDCNo,
                Qualification = vm.Qualification,
                ExperienceYears = vm.ExperienceYears,
                ConsultationFee = vm.ConsultationFee,
                Shift = vm.Shift,
                RoomNo = vm.RoomNo,
                IsAvailable = vm.IsAvailable ?? true,
                IsActive = vm.IsActive ?? true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = 1,
                UpdatedBy = 1
            };

            _context.doctor.Add(doctor);
            await _context.SaveChangesAsync(); // Ye line Doctor ko ID assign kar degi

            // NAYA CODE: Multi-Specializations Insert Karne Ke Liye
            foreach (var specId in vm.SpecializationIds)
            {
                _context.DoctorSpecializations.Add(new DoctorSpecialization
                {
                    DoctorId = doctor.Id,
                    SpecializationId = specId
                });
            }
            await _context.SaveChangesAsync();

            return doctor.Id;
        }
        catch (Exception ex)
        {
            var current = ex;
            while (current.InnerException != null) current = current.InnerException;
            throw new Exception(current.Message);
        }
    }
    //---------------------


    public async Task<Doctor?> UpdateDoctorAsync(int id, DoctorCreateEditVM vm)
    {
        var doctor = await _context.doctor
            .Include(d => d.DoctorSpecializations) // Existing specializations include karein
            .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == false);

        if (doctor == null) return null;

        if (vm.StaffId == null || vm.StaffId <= 0)
            throw new Exception("Please select Doctor Staff.");

        // FIX: List validation check karein
        if (vm.SpecializationIds == null || !vm.SpecializationIds.Any())
            throw new Exception("Please select at least one Specialization.");

        var staff = await _context.staffMember.FirstOrDefaultAsync(x => x.Id == vm.StaffId);
        if (staff == null)
            throw new Exception("Selected Staff Member not found.");

        if (!staff.IsActive)
            throw new Exception("Selected Staff Member is inactive.");

        if (!string.Equals(staff.Designation, "Doctor", StringComparison.OrdinalIgnoreCase))
            throw new Exception("Selected Staff Member is not a Doctor.");

        var duplicateDoctor = await _context.doctor
            .FirstOrDefaultAsync(x => x.StaffId == staff.Id && x.Id != doctor.Id && x.IsDeleted == false);

        if (duplicateDoctor != null)
            throw new Exception("This Staff Member is already linked with another Doctor.");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 🟢 BASIC STAFF INFO MAP
            doctor.StaffId = staff.Id;
            doctor.Name = staff.Name;
            doctor.Age = staff.Age ?? 0;
            doctor.Gender = staff.Gender ?? "Other";
            doctor.PhoneN = staff.PhoneNo;
            doctor.Email = staff.Email;
            doctor.Address = staff.Address;
            doctor.CNIC = staff.CNIC;

            // 🟢 DEPARTMENT FIX
            doctor.DepartmentId = (vm.DepartmentId.HasValue && vm.DepartmentId > 0)
                                  ? vm.DepartmentId
                                  : staff.DepartmentId;

            // 🟢 PROFESSIONAL FIELDS (doctor.SpecializationId LINE YAHAN SE DELETE HO GAYI HAI)
            doctor.PMDCNo = vm.PMDCNo;
            doctor.Qualification = vm.Qualification;
            doctor.ExperienceYears = vm.ExperienceYears;
            doctor.ConsultationFee = vm.ConsultationFee;
            doctor.Shift = vm.Shift;
            doctor.RoomNo = vm.RoomNo;
            doctor.IsAvailable = vm.IsAvailable ?? doctor.IsAvailable;
            doctor.IsActive = vm.IsActive ?? doctor.IsActive;

            // 🟢 PMDC DATES & STATUS
            doctor.PMDCVerificationDate = vm.PMDCVerificationDate;
            doctor.PMDCRenewalDate = vm.PMDCRenewalDate;
            doctor.PMDCExpiryDate = vm.PMDCExpiryDate;
            doctor.PMDCStatus = vm.PMDCStatus;

            // 🟢 AUDIT LOGS
            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedBy = 1;

            // 🟢 FIX: MANY-TO-MANY SPECIALIZATION UPDATE LOGIC
            // 1. Existing entries delete karein
            _context.DoctorSpecializations.RemoveRange(doctor.DoctorSpecializations);

            // 2. Nayi multi-select Specialization IDs add karein
            foreach (var specId in vm.SpecializationIds)
            {
                doctor.DoctorSpecializations.Add(new DoctorSpecialization
                {
                    DoctorId = doctor.Id,
                    SpecializationId = specId
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return doctor;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    public async Task<AppointmentResponseVM> CreateAppointmentAsync(CreateAppointmentRequest obj, int currentUserId)
    {
        // Transaction use karein taake Appointment aur ChargeCapture dono ek sath save ya rollback hon
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // ------------------------
            // 1. DOCTOR 
            // ------------------------
            var doctor = await _context.doctor
                .Include(d => d.DoctorSpecializations)
                    .ThenInclude(ds => ds.Specialization)
                .FirstOrDefaultAsync(d => d.Id == obj.DoctorId);

            // ------------------------
            // 2. PATIENT
            // ------------------------
            var patient = await _context.patient
                .FirstOrDefaultAsync(p => p.Id == obj.PatientId);

            if (doctor == null || patient == null)
                throw new Exception("Doctor ya Patient exist nahi karte.");

            // ------------------------
            // 3. SCHEDULE DETAIL 
            // ------------------------
            var scheduleDetail = await _context.scheduleDetail
                .FirstOrDefaultAsync(s => s.Id == obj.ScheduleDetailId && s.IsAvailable == true);

            if (scheduleDetail == null && obj.ScheduleDetailId > 0)
                throw new Exception("Selected Schedule detail available nahi hai.");

            // ------------------------
            // 4. DATE & TIME CALCULATIONS
            // ------------------------
            var appointmentDate = obj.AppointmentDate == default(DateTime)
                ? DateTime.Now
                : obj.AppointmentDate;

            DateTime nextStart = obj.SlotStartTime == default(DateTime) ? appointmentDate : obj.SlotStartTime;
            DateTime nextEnd = obj.SlotEndTime == default(DateTime) ? appointmentDate.AddMinutes(15) : obj.SlotEndTime;

            // ------------------------
            // 5. TOKEN GENERATION
            // ------------------------
            var token = $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Random.Shared.Next(100, 999)}";

            // ------------------------
            // 6. APPOINTMENT SAVE
            // ------------------------
            var appointment = new Appointment
            {
                DoctorId = doctor.Id,
                PatientId = patient.Id,
                ScheduleDetailId = scheduleDetail?.Id ?? 0,

                AppointmentDate = appointmentDate,

                Status = "Pending",
                TokenNumber = token,

                SlotStartTime = nextStart,
                SlotEndTime = nextEnd,

                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                CreatedBy = currentUserId, // 👈 Dynamic User ID
                UpdatedBy = currentUserId, // 👈 Dynamic User ID
                IsActive = true,
                IsDeleted = false
            };

            _context.appointment.Add(appointment);
            await _context.SaveChangesAsync(); // Appointment ID generate ho gayi

            // ------------------------
            // 6.1 AUTO CHARGE CAPTURE CREATION (STEP 2)
            // ------------------------
            decimal consultationFee = doctor.ConsultationFee ?? 0;

            if (consultationFee > 0)
            {
                var chargeCapture = new ChargeCapture
                {
                    PatientId = patient.Id,
                    AppointmentId = appointment.Id,
                    DoctorId = doctor.Id,
                    ServiceName = "OPD Consultation Fee",
                    Status = ChargeCaptureStatus.PendingBilling, // Step 8 Billing ke liye pending rahega
                    TotalAmount = consultationFee,
                    CreatedAt = DateTime.Now,
                    CreatedBy = currentUserId, // 👈 Dynamic User ID
                    IsDeleted = false,
                    Items = new List<ChargeCaptureItem>
                {
                    new ChargeCaptureItem
                    {
                        ItemType = "Consultation",
                        ItemName = $"OPD Consultation Fee - Dr. {doctor.Name}",
                        Quantity = 1,
                        UnitPrice = consultationFee,
                        TotalPrice = consultationFee,
                        IsDeleted = false
                    }
                }
                };

                _context.ChargeCaptures.Add(chargeCapture);
                await _context.SaveChangesAsync();
            }

            // Commit full transaction
            await transaction.CommitAsync();

            // ------------------------
            // 7. RESPONSE OUTPUT
            // ------------------------
            var specName = doctor.DoctorSpecializations
                .Select(ds => ds.Specialization?.Name)
                .FirstOrDefault() ?? "General";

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
                Specialization = specName,

                // 👈 Fee ko mapping main assign karein
                ConsultationFee = doctor.ConsultationFee ?? 0,

                AppointmentTime = $"{appointment.AppointmentDate:dd-MMM-yyyy} | {nextStart:hh:mm tt} - {nextEnd:hh:mm tt}",

                StartTime = scheduleDetail?.StartTime ?? nextStart,
                EndTime = scheduleDetail?.EndTime ?? nextEnd,
                MaxPatients = scheduleDetail?.MaxPatientsPerSlot ?? 0
            };
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    //---------------------
    //doctor availability
    public async Task<List<DoctorAvailabilityVM>> GetDoctorsBySpecialization(int specializationId)
    {
        var doctors = await _context.doctor
            .Include(d => d.Schedules)
                .ThenInclude(s => s.ScheduleDetails)
            .Include(d => d.DoctorSpecializations) // Include mapping table
                .ThenInclude(ds => ds.Specialization) // Include actual specializations
                                                      // NAYA WHERE CLAUSE:
            .Where(d => d.DoctorSpecializations.Any(ds => ds.SpecializationId == specializationId))
            .ToListAsync();

        var result = doctors
            .Select(d =>
            {
                var nearest = GetNearestSlot(d);
                if (nearest == null) return null;

                return new DoctorAvailabilityVM
                {
                    DoctorId = d.Id,
                    DoctorName = d.Name,

                    // NAYA CODE: Multiple specializations ko comma se jor kar dikhane ke liye
                    Specialization = string.Join(", ", d.DoctorSpecializations.Select(ds => ds.Specialization?.Name)),

                    IsAvailableToday = nearest.IsAvailableToday,
                    NextAvailableDate = nearest.ScheduleDate,
                    NearestSlot = nearest.Slot
                };
            })
            .Where(x => x != null)
            .OrderByDescending(x => x.IsAvailableToday)
            .ThenBy(x => x.NextAvailableDate)
            .ThenBy(x => x.NearestSlot.StartTime)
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

    
    public async Task<DoctorDetailsVM?> GetDoctorDetailsFullAsync(int id)
    {
        // 1. Doctor details load through junction table
        var doctor = await _context.doctor
            .Include(d => d.DoctorSpecializations)
                .ThenInclude(ds => ds.Specialization)
            .Include(d => d.StaffMember)
                .ThenInclude(s => s.Department)
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.Id == id && d.IsDeleted == false);

        if (doctor == null)
        {
            return null;
        }

        // 2. Direct DoctorId filter for appointments
        var today = DateTime.Today;

        var appointmentsQuery = _context.appointment
            .Where(a => a.DoctorId == id && a.IsActive == true);

        var totalAppointments = await appointmentsQuery.CountAsync();
        var todayAppointments = await appointmentsQuery.CountAsync(a => a.AppointmentDate.Date == today);
        var upcomingAppointments = await appointmentsQuery.CountAsync(a => a.AppointmentDate.Date > today);
        var cancelledAppointments = await appointmentsQuery.CountAsync(a => a.Status == "Cancelled");

        return new DoctorDetailsVM
        {
            Doctor = doctor,
            TotalSchedules = doctor.Schedules.Count,
            ActiveSchedules = doctor.Schedules.Count(d => d.IsActive),
            InactiveSchedules = doctor.Schedules.Count(d => !d.IsActive),
            TotalAppointments = totalAppointments,
            TodayAppointments = todayAppointments,
            UpcomingAppointments = upcomingAppointments,
            CancelledAppointments = cancelledAppointments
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
    public async Task<List<DoctorPatientVM>> GetMyAppointmentsAsync(int doctorId, int staffId)
    {
        // 🟢 1. Proper Doctor Resolution (Priority to StaffId)
        if (staffId > 0)
        {
            var doc = await _context.doctor.FirstOrDefaultAsync(d => d.StaffId == staffId && d.IsDeleted == false);


            if (doc != null)
            {
                doctorId = doc.Id; // Ensure Dr. Abdul Hafeez's Doctor Table ID matches 4 in DB
            }
        }
        else if (doctorId > 0)
        {
            var doc = await _context.doctor.FirstOrDefaultAsync(d => d.Id == doctorId && d.IsDeleted == false);


            if (doc == null) doctorId = 0;
        }

        if (doctorId <= 0)
        {
            return new List<DoctorPatientVM>();
        }

        //  2. Aaj aur Future, Dynamic Today's Date Filter
        var today = DateTime.Today; 

        //  3. Fetch Active Appointments (Today's Appointments)
       
        var appointments = await _context.appointment
            .Where(a => a.DoctorId == doctorId &&
                        a.Status != "Cancelled" &&
                        a.SlotStartTime.Date >= today) // ager just aj ki appointment watch karni ha then [a.SlotStartTime.Date == today]  👈 Real appointment slot date (3-Aug-2026)
            .Include(a => a.Patient)
            .OrderBy(a => a.SlotStartTime)
            .ToListAsync();

        if (!appointments.Any())
        {
            return new List<DoctorPatientVM>();
        }

        // 🟢 4. Batch Vitals & Prescription Checks
        var patientIds = appointments.Select(a => a.PatientId).Distinct().ToList();
        var appointmentIds = appointments.Select(a => a.Id).ToList();

        var todayVitalsPatientIds = await _context.vitals
            .Where(v => patientIds.Contains(v.PatientId) && v.CreatedAt >= today)
            .Select(v => v.PatientId)
            .ToListAsync();

        var existingPrescriptionAppIds = await _context.prescription
            .Where(p => appointmentIds.Contains(p.AppointmentId) && p.IsActive)
            .Select(p => p.AppointmentId)
            .ToListAsync();

        // 🟢 5. ViewModel Mapping
        var result = appointments.Select(a => new DoctorPatientVM
        {
            AppointmentId = a.Id,
            TokenNumber = string.IsNullOrEmpty(a.TokenNumber) ? $"T-{a.Id}" : a.TokenNumber,
            PatientId = a.PatientId,
            PatientName = a.Patient?.PName ?? "N/A",
            PatientMRN = a.Patient?.MRN ?? "N/A",
            Age = a.Patient?.Age,
            Gender = a.Patient?.Gender,
            AppointmentDate = a.SlotStartTime.Date, //new
            SlotTime = $"{a.SlotStartTime:hh:mm tt} - {a.SlotEndTime:hh:mm tt}",
            Status = a.Status ?? "Pending",
            VitalsEntered = todayVitalsPatientIds.Contains(a.PatientId),
            PrescriptionDone = existingPrescriptionAppIds.Contains(a.Id)
        }).ToList();

        return result;
    }
    public async Task<PatientDetailVM?> GetPatientDetailAsync(int appointmentId)
    {
        var today = DateTime.Today;

        var appointment = await _context.appointment
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null) return null;

        var vitals = await _context.vitals
            .Where(v => v.PatientId == appointment.PatientId &&
                        v.CreatedAt >= today &&
                        v.CreatedAt < today.AddDays(1))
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

    //public async Task<int> SavePrescriptionAsync(SavePrescriptionRequest request, int userId)
    //{
    //    using var transaction = await _context.Database.BeginTransactionAsync();

    //    try
    //    {
    //        // 1. Appointment Check
    //        var appointment = await _context.appointment.FindAsync(request.AppointmentId);
    //        if (appointment == null)
    //            throw new Exception("Appointment record not found.");

    //        if (appointment.Status == "Completed")
    //            throw new Exception("This prescription is already signed & completed. Editing locked.");

    //        // 2. Existing Draft Prescription Check (Overwriting Issue Avoidance)
    //        var prescription = await _context.prescription
    //            .FirstOrDefaultAsync(p => p.AppointmentId == request.AppointmentId && p.IsActive);

    //        bool isNew = false;
    //        if (prescription == null)
    //        {
    //            prescription = new Prescription
    //            {
    //                AppointmentId = request.AppointmentId,
    //                VisitId = request.VisitId,
    //                DoctorId = request.DoctorId,
    //                VitalId = request.VitalId,
    //                CreatedAt = DateTime.Now,
    //                CreatedBy = userId,
    //                IsActive = true
    //            };
    //            isNew = true;
    //        }

    //        prescription.UpdatedAt = DateTime.Now;
    //        prescription.UpdatedBy = userId;

    //        // 3. Status Transition Matrix (Draft vs Sign & Complete)
    //        if (request.IsFinalSign)
    //        {
    //            prescription.IsDraft = false;
    //            prescription.Status = "Signed";
    //            prescription.SignedAt = DateTime.Now;

    //            // Mark Appointment Completed
    //            appointment.Status = "Completed";
    //        }
    //        else
    //        {
    //            prescription.IsDraft = true;
    //            prescription.Status = "Draft";

    //            // Mark Appointment In-Consultation
    //            appointment.Status = "In-Consultation";
    //        }

    //        appointment.UpdatedAt = DateTime.Now;
    //        appointment.UpdatedBy = userId;

    //        if (isNew)
    //        {
    //            _context.prescription.Add(prescription);
    //        }

    //        await _context.SaveChangesAsync(); // Ensures Prescription.Id exists

    //        // 4. Old Child Items Clear (Re-save par duplicate entry roka)
    //        if (!isNew)
    //        {
    //            var oldMeds = _context.prescriptionDetail.Where(x => x.PrescriptionId == prescription.Id);
    //            _context.prescriptionDetail.RemoveRange(oldMeds);

    //            var oldInvs = _context.Investigation.Where(x => x.PrescriptionId == prescription.Id);
    //            _context.Investigation.RemoveRange(oldInvs);

    //            var oldAdv = _context.Advice.Where(x => x.PrescriptionId == prescription.Id);
    //            _context.Advice.RemoveRange(oldAdv);

    //            var oldFollow = _context.FollowUp.Where(x => x.PrescriptionId == prescription.Id);
    //            _context.FollowUp.RemoveRange(oldFollow);

    //            // Agar LabOrders pehle se exist karte hain toh unhein bhi clear ya handle kar sakte hain
    //            var oldLabOrders = _context.laborder.Where(x => x.PrescriptionId == prescription.Id);
    //            foreach (var lo in oldLabOrders)
    //            {
    //                var details = _context.LabOrderDetails.Where(d => d.LabOrderId == lo.Id);
    //                _context.LabOrderDetails.RemoveRange(details);
    //            }
    //            _context.laborder.RemoveRange(oldLabOrders);

    //            await _context.SaveChangesAsync();
    //        }

    //        // 5. Save Medicines (using MedicineVM)
    //        if (request.Medicines != null && request.Medicines.Any())
    //        {
    //            foreach (var med in request.Medicines)
    //            {
    //                _context.prescriptionDetail.Add(new PrescriptionDetail
    //                {
    //                    PrescriptionId = prescription.Id,
    //                    MedType = med.MedType,
    //                    MedicineName = med.MedicineName,
    //                    GenericName = med.GenericName,
    //                    Strength = med.Strength,
    //                    DosageForm = med.DosageForm,
    //                    Route = med.Route,
    //                    Frequency = med.Frequency,
    //                    Duration = med.Duration,
    //                    Instructions = med.Instructions,
    //                    CreatedAt = DateTime.Now,
    //                    UpdatedAt = DateTime.Now,
    //                    CreatedBy = userId,
    //                    UpdatedBy = userId,
    //                    IsActive = true
    //                });
    //            }
    //        }

    //        // 6. Save Investigations
    //        if (request.Investigations != null && request.Investigations.Any())
    //        {
    //            foreach (var item in request.Investigations)
    //            {
    //                _context.Investigation.Add(new Investigation
    //                {
    //                    PrescriptionId = prescription.Id,
    //                    InvestigationName = item.InvestigationName,
    //                    Notes = item.Notes,
    //                    CreatedAt = DateTime.Now,
    //                    UpdatedAt = DateTime.Now,
    //                    CreatedBy = userId,
    //                    UpdatedBy = userId,
    //                    IsActive = true
    //                });
    //            }
    //        }

    //        // 7. Save Advice
    //        if (request.Advice != null && request.Advice.Any())
    //        {
    //            foreach (var item in request.Advice)
    //            {
    //                _context.Advice.Add(new Advice
    //                {
    //                    PrescriptionId = prescription.Id,
    //                    AdviceText = item.AdviceText,
    //                    CreatedAt = DateTime.Now,
    //                    UpdatedAt = DateTime.Now,
    //                    CreatedBy = userId,
    //                    UpdatedBy = userId,
    //                    IsActive = true
    //                });
    //            }
    //        }

    //        // 8. Save Follow Up
    //        if (request.FollowUp != null)
    //        {
    //            _context.FollowUp.Add(new FollowUp
    //            {
    //                PrescriptionId = prescription.Id,
    //                FollowUpDate = request.FollowUp.FollowUpDate,
    //                Reason = request.FollowUp.FollowUpReason,
    //                MedicationAdvice = request.FollowUp.FollowUpMedicationAdvice,
    //                ActionItems = request.FollowUp.FollowUpActionItems,
    //                Notes = request.FollowUp.FollowUpNotes,
    //                CreatedAt = DateTime.Now,
    //                UpdatedAt = DateTime.Now,
    //                CreatedBy = userId,
    //                UpdatedBy = userId,
    //                IsActive = true
    //            });
    //        }

    //        await _context.SaveChangesAsync();

    //        // 🟢 STEP 8.3: PATHOLOGY LAB ORDERS GENERATION (Pathology Queue Integration)
    //        if (request.IsFinalSign && request.Investigations != null && request.Investigations.Any())
    //        {
    //            var labOrder = new LabOrder
    //            {
    //                PrescriptionId = prescription.Id,
    //                PatientId = appointment.PatientId,
    //                DoctorId = request.DoctorId,
    //                VisitId = request.VisitId,
    //                OrderDate = DateTime.Now,
    //                OrderStatus = "Pending", // Lab tech queue ke liye initial status
    //                IsActive = true,
    //                CreatedAt = DateTime.Now

    //            };
    //            _context.laborder.Add(labOrder);
    //            await _context.SaveChangesAsync(); // Generates LabOrder.Id

    //            foreach (var inv in request.Investigations)
    //            {
    //                _context.LabOrderDetails.Add(new LabOrderDetail
    //                {
    //                    LabOrderId = labOrder.Id,
    //                    TestName = inv.InvestigationName,
    //                    Status = "Pending",
    //                    IsActive = true,


    //                });
    //            }
    //            await _context.SaveChangesAsync();
    //        }

    //        // 🟢 STEP 8.5: AUTO CHARGE CAPTURE TRIGGER (Step 6 -> Step 7 Integration)
    //        if (request.IsFinalSign)
    //        {
    //            var chargeCapture = await _context.ChargeCaptures
    //                .Include(c => c.Items)
    //                .FirstOrDefaultAsync(c => c.VisitId == request.VisitId &&
    //                    (c.Status == ChargeCaptureStatus.PendingBilling));

    //            if (chargeCapture == null)
    //            {
    //                chargeCapture = new ChargeCapture
    //                {
    //                    VisitId = request.VisitId,
    //                    PatientId = appointment.PatientId,
    //                    DoctorId = request.DoctorId,
    //                    Status = ChargeCaptureStatus.PendingBilling,
    //                    CreatedAt = DateTime.Now,
    //                    CreatedBy = userId,
    //                    TotalAmount = 0
    //                };
    //                _context.ChargeCaptures.Add(chargeCapture);
    //                await _context.SaveChangesAsync(); // Generates ChargeCapture.Id
    //            }

    //            // 1. Add Investigations / Lab Tests to Charge Capture
    //            if (request.Investigations != null && request.Investigations.Any())
    //            {
    //                foreach (var inv in request.Investigations)
    //                {
    //                    bool exists = chargeCapture.Items.Any(i => i.ItemName == inv.InvestigationName);
    //                    if (!exists)
    //                    {
    //                        _context.ChargeCaptureItems.Add(new ChargeCaptureItem
    //                        {
    //                            ChargeCaptureId = chargeCapture.Id,
    //                            ItemType = "Investigation",
    //                            ItemName = inv.InvestigationName,
    //                            Quantity = 1,
    //                            UnitPrice = 1000,
    //                            TotalPrice = 1000
    //                        });
    //                    }
    //                }
    //            }

    //            // 2. ADD PHARMACY MEDICINES TO CHARGE CAPTURE (Syntax Fixed)
    //            if (request.Medicines != null && request.Medicines.Any())
    //            {
    //                foreach (var med in request.Medicines)
    //                {
    //                    bool exists = chargeCapture.Items.Any(i => i.ItemName == med.MedicineName);
    //                    if (!exists)
    //                    {
    //                        decimal unitPrice = 100;
    //                        decimal qty = 1;

    //                        _context.ChargeCaptureItems.Add(new ChargeCaptureItem
    //                        {
    //                            ChargeCaptureId = chargeCapture.Id,
    //                            ItemType = "Pharmacy",
    //                            ItemName = med.MedicineName,
    //                            Quantity = qty,
    //                            UnitPrice = unitPrice,
    //                            TotalPrice = unitPrice * qty // 🟢 Syntax Error Fixed Here
    //                        });
    //                    }
    //                }
    //            }

    //            // Recalculate Charge Total
    //            await _context.SaveChangesAsync();
    //            chargeCapture.TotalAmount = await _context.ChargeCaptureItems
    //                .Where(i => i.ChargeCaptureId == chargeCapture.Id)
    //                .SumAsync(i => i.TotalPrice);

    //            await _context.SaveChangesAsync();
    //        }

    //        await transaction.CommitAsync();

    //        string actionLog = request.IsFinalSign ? "Signed" : "Draft Saved";
    //        await _logService.LogAsync(userId, actionLog, "Prescription");

    //        return prescription.Id;
    //    }
    //    catch
    //    {
    //        await transaction.RollbackAsync();
    //        throw;
    //    }
    //}

    public async Task<int> SavePrescriptionAsync(SavePrescriptionRequest request, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Appointment Check
            var appointment = await _context.appointment.FindAsync(request.AppointmentId);
            if (appointment == null)
                throw new Exception("Appointment record not found.");

            if (appointment.Status == "Completed")
                throw new Exception("This prescription is already signed & completed. Editing locked.");

            // 2. Existing Draft Prescription Check (Overwriting Issue Avoidance)
            var prescription = await _context.prescription
                .FirstOrDefaultAsync(p => p.AppointmentId == request.AppointmentId && p.IsActive);

            bool isNew = false;
            if (prescription == null)
            {
                prescription = new Prescription
                {
                    AppointmentId = request.AppointmentId,
                    VisitId = request.VisitId,
                    DoctorId = request.DoctorId,
                    VitalId = request.VitalId,
                    CreatedAt = DateTime.Now,
                    CreatedBy = userId,
                    IsActive = true
                };
                isNew = true;
            }

            prescription.UpdatedAt = DateTime.Now;
            prescription.UpdatedBy = userId;

            // 3. Status Transition Matrix (Draft vs Sign & Complete)
            if (request.IsFinalSign)
            {
                prescription.IsDraft = false;
                prescription.Status = "Signed";
                prescription.SignedAt = DateTime.Now;

                // Mark Appointment Completed
                appointment.Status = "Completed";

                // 🟢 Send SMS Notification to Patient on Final Sign
                var patient = await _context.patient.FirstOrDefaultAsync(p => p.Id == appointment.PatientId);
                if (patient != null && !string.IsNullOrEmpty(patient.PhoneNo))
                {
                    string message = $"Dear {patient.PName}, your prescription and consultation have been completed successfully. Thank you for visiting!";

                    await _notificationService.SendSmsAsync(
                        phoneNumber: patient.PhoneNo,
                        message: message,
                        recipientName: patient.PName,
                        eventTrigger: "AppointmentConfirmation"
                    );
                }
            }
            else
            {
                prescription.IsDraft = true;
                prescription.Status = "Draft";

                // Mark Appointment In-Consultation
                appointment.Status = "In-Consultation";
            }

            appointment.UpdatedAt = DateTime.Now;
            appointment.UpdatedBy = userId;

            if (isNew)
            {
                _context.prescription.Add(prescription);
            }

            await _context.SaveChangesAsync(); // Ensures Prescription.Id exists

            // 4. Old Child Items Clear (Re-save par duplicate entry roka)
            if (!isNew)
            {
                var oldMeds = _context.prescriptionDetail.Where(x => x.PrescriptionId == prescription.Id);
                _context.prescriptionDetail.RemoveRange(oldMeds);

                var oldInvs = _context.Investigation.Where(x => x.PrescriptionId == prescription.Id);
                _context.Investigation.RemoveRange(oldInvs);

                var oldAdv = _context.Advice.Where(x => x.PrescriptionId == prescription.Id);
                _context.Advice.RemoveRange(oldAdv);

                var oldFollow = _context.FollowUp.Where(x => x.PrescriptionId == prescription.Id);
                _context.FollowUp.RemoveRange(oldFollow);

                var oldLabOrders = _context.laborder.Where(x => x.PrescriptionId == prescription.Id);
                foreach (var lo in oldLabOrders)
                {
                    var details = _context.LabOrderDetails.Where(d => d.LabOrderId == lo.Id);
                    _context.LabOrderDetails.RemoveRange(details);
                }
                _context.laborder.RemoveRange(oldLabOrders);

                await _context.SaveChangesAsync();
            }

            // 5. Save Medicines (using MedicineVM)
            if (request.Medicines != null && request.Medicines.Any())
            {
                foreach (var med in request.Medicines)
                {
                    _context.prescriptionDetail.Add(new PrescriptionDetail
                    {
                        PrescriptionId = prescription.Id,
                        MedType = med.MedType,
                        MedicineName = med.MedicineName,
                        GenericName = med.GenericName,
                        Strength = med.Strength,
                        DosageForm = med.DosageForm,
                        Route = med.Route,
                        Frequency = med.Frequency,
                        Duration = med.Duration,
                        Instructions = med.Instructions,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        CreatedBy = userId,
                        UpdatedBy = userId,
                        IsActive = true
                    });
                }
            }

            // 6. Save Investigations
            if (request.Investigations != null && request.Investigations.Any())
            {
                foreach (var item in request.Investigations)
                {
                    _context.Investigation.Add(new Investigation
                    {
                        PrescriptionId = prescription.Id,
                        InvestigationName = item.InvestigationName,
                        Notes = item.Notes,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        CreatedBy = userId,
                        UpdatedBy = userId,
                        IsActive = true
                    });
                }
            }

            // 7. Save Advice
            if (request.Advice != null && request.Advice.Any())
            {
                foreach (var item in request.Advice)
                {
                    _context.Advice.Add(new Advice
                    {
                        PrescriptionId = prescription.Id,
                        AdviceText = item.AdviceText,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        CreatedBy = userId,
                        UpdatedBy = userId,
                        IsActive = true
                    });
                }
            }

            // 8. Save Follow Up
            if (request.FollowUp != null)
            {
                _context.FollowUp.Add(new FollowUp
                {
                    PrescriptionId = prescription.Id,
                    FollowUpDate = request.FollowUp.FollowUpDate,
                    Reason = request.FollowUp.FollowUpReason,
                    MedicationAdvice = request.FollowUp.FollowUpMedicationAdvice,
                    ActionItems = request.FollowUp.FollowUpActionItems,
                    Notes = request.FollowUp.FollowUpNotes,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    CreatedBy = userId,
                    UpdatedBy = userId,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();

            // 🟢 STEP 8.3: PATHOLOGY LAB ORDERS GENERATION (Pathology Queue Integration)
            if (request.IsFinalSign && request.Investigations != null && request.Investigations.Any())
            {
                var labOrder = new LabOrder
                {
                    PrescriptionId = prescription.Id,
                    PatientId = appointment.PatientId,
                    DoctorId = request.DoctorId,
                    VisitId = request.VisitId,
                    OrderDate = DateTime.Now,
                    OrderStatus = "Pending",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                _context.laborder.Add(labOrder);
                await _context.SaveChangesAsync();

                foreach (var inv in request.Investigations)
                {
                    _context.LabOrderDetails.Add(new LabOrderDetail
                    {
                        LabOrderId = labOrder.Id,
                        TestName = inv.InvestigationName,
                        Status = "Pending",
                        IsActive = true
                    });
                }
                await _context.SaveChangesAsync();
            }

            // 🟢 STEP 8.4: RADIOLOGY / IMAGING ORDERS GENERATION (Radiology Queue Integration)
            if (request.IsFinalSign)
            {
                await _radiologyService.CreateRadiologyOrderFromPrescriptionAsync(prescription, appointment, request, userId);
            }

            // 🟢 STEP 8.5: AUTO CHARGE CAPTURE TRIGGER
            if (request.IsFinalSign)
            {
                var chargeCapture = await _context.ChargeCaptures
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.VisitId == request.VisitId &&
                        (c.Status == ChargeCaptureStatus.PendingBilling));

                if (chargeCapture == null)
                {
                    chargeCapture = new ChargeCapture
                    {
                        VisitId = request.VisitId,
                        PatientId = appointment.PatientId,
                        DoctorId = request.DoctorId,
                        Status = ChargeCaptureStatus.PendingBilling,
                        CreatedAt = DateTime.Now,
                        CreatedBy = userId,
                        TotalAmount = 0
                    };
                    _context.ChargeCaptures.Add(chargeCapture);
                    await _context.SaveChangesAsync();
                }

                if (request.Investigations != null && request.Investigations.Any())
                {
                    foreach (var inv in request.Investigations)
                    {
                        bool exists = chargeCapture.Items.Any(i => i.ItemName == inv.InvestigationName);
                        if (!exists)
                        {
                            _context.ChargeCaptureItems.Add(new ChargeCaptureItem
                            {
                                ChargeCaptureId = chargeCapture.Id,
                                ItemType = "Investigation",
                                ItemName = inv.InvestigationName,
                                Quantity = 1,
                                UnitPrice = 1000,
                                TotalPrice = 1000
                            });
                        }
                    }
                }

                if (request.Medicines != null && request.Medicines.Any())
                {
                    foreach (var med in request.Medicines)
                    {
                        bool exists = chargeCapture.Items.Add != null && chargeCapture.Items.Any(i => i.ItemName == med.MedicineName);
                        if (!exists)
                        {
                            decimal unitPrice = 100;
                            decimal qty = 1;

                            _context.ChargeCaptureItems.Add(new ChargeCaptureItem
                            {
                                ChargeCaptureId = chargeCapture.Id,
                                ItemType = "Pharmacy",
                                ItemName = med.MedicineName,
                                Quantity = qty,
                                UnitPrice = unitPrice,
                                TotalPrice = unitPrice * qty
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                chargeCapture.TotalAmount = await _context.ChargeCaptureItems
                    .Where(i => i.ChargeCaptureId == chargeCapture.Id)
                    .SumAsync(i => i.TotalPrice);

                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            string actionLog = request.IsFinalSign ? "Signed" : "Draft Saved";
            await _logService.LogAsync(userId, actionLog, "Prescription");

            return prescription.Id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
    //public async Task<PrescriptionPrintVM?> GetPrescriptionDetailsAsync(int prescriptionId)
    //{
    //    var prescription = await _context.prescription

    //        //================ Prescription ==================
    //        .Include(p => p.Doctor)
    //            .ThenInclude(d => d.Department)

    //        // FIXED: Real Mapped Navigation Property Path
    //        .Include(p => p.Doctor)
    //            .ThenInclude(d => d.DoctorSpecializations)
    //                .ThenInclude(ds => ds.Specialization)

    //        .Include(p => p.Vitals)
    //            .ThenInclude(v => v.Nurse)

    //        .Include(p => p.Visit)

    //        .Include(p => p.Appointment)
    //            .ThenInclude(a => a.Patient)

    //        .Include(p => p.Appointment)
    //            .ThenInclude(a => a.Diagnoses)

    //        .Include(p => p.PrescriptionDetails)

    //        .Include(p => p.Investigations)

    //        .Include(p => p.Advices)

    //        .Include(p => p.FollowUps)

    //        .AsNoTracking()

    //        .FirstOrDefaultAsync(p =>
    //            p.Id == prescriptionId &&
    //            p.IsActive);

    //    if (prescription == null)
    //        return null;

    //    //--------------------------------------------------------
    //    // Latest Diagnosis
    //    //--------------------------------------------------------

    //    var diagnosis = prescription.Appointment?
    //        .Diagnoses?
    //        .Where(x => x.IsActive)
    //        .OrderByDescending(x => x.CreatedAt)
    //        .FirstOrDefault();

    //    //--------------------------------------------------------
    //    // Latest Follow Up
    //    //--------------------------------------------------------

    //    var followUp = prescription.FollowUps?
    //        .Where(x => x.IsActive)
    //        .OrderByDescending(x => x.CreatedAt)
    //        .FirstOrDefault();

    //    //--------------------------------------------------------
    //    // Doctor Specialization Name
    //    //--------------------------------------------------------
    //    var doctorSpecialization = prescription.Doctor?
    //        .DoctorSpecializations?
    //        .FirstOrDefault()?
    //        .Specialization?.Name ?? "";

    //    //--------------------------------------------------------
    //    // Prepare ViewModel
    //    //--------------------------------------------------------

    //    var vm = new PrescriptionPrintVM
    //    {
    //        //==================================================
    //        // Prescription
    //        //==================================================

    //        PrescriptionId = prescription.Id,
    //        PrescriptionDate = prescription.CreatedAt,

    //        //==================================================
    //        // Patient
    //        //==================================================

    //        PatientId = prescription.Appointment?.Patient?.Id ?? 0,
    //        PatientName = prescription.Appointment?.Patient?.PName ?? "",
    //        MRN = prescription.Appointment?.Patient?.MRN,
    //        CNIC = prescription.Appointment?.Patient?.CNIC,
    //        Age = prescription.Appointment?.Patient?.Age,
    //        Gender = prescription.Appointment?.Patient?.Gender,
    //        PhoneNo = prescription.Appointment?.Patient?.PhoneNo,
    //        Address = prescription.Appointment?.Patient?.Address,

    //        //==================================================
    //        // Visit
    //        //==================================================

    //        VisitId = prescription.VisitId,
    //        TokenNumber = prescription.Appointment?.TokenNumber ?? "",
    //        VisitDate = prescription.Visit?.VisitDate ?? DateTime.MinValue,

    //        //==================================================
    //        // Doctor
    //        //==================================================

    //        DoctorId = prescription.DoctorId,
    //        DoctorName = prescription.Doctor?.Name ?? "",
    //        PMDCNo = prescription.Doctor?.PMDCNo,
    //        Qualification = prescription.Doctor?.Qualification,
    //        Department = prescription.Doctor?.Department?.Name,
    //        Specialization = doctorSpecialization, // Mapped From DoctorSpecializations
    //        RoomNo = prescription.Doctor?.RoomNo,
    //        Shift = prescription.Doctor?.Shift,
    //        SignaturePath = prescription.Doctor?.SignaturePath,
    //        StampPath = prescription.Doctor?.StampPath,

    //        //==================================================
    //        // Nurse
    //        //==================================================

    //        NurseName = prescription.Vitals?.Nurse?.Name,

    //        //==================================================
    //        // Vitals
    //        //==================================================

    //        Temperature = prescription.Vitals?.Temperature,
    //        SugarLevel = prescription.Vitals?.SugarLevel,
    //        SystolicBP = prescription.Vitals?.SystolicBP,
    //        DiastolicBP = prescription.Vitals?.DiastolicBP,
    //        Pulse = prescription.Vitals?.Pulse,
    //        Respiratory = prescription.Vitals?.Respiratory,
    //        Weight = prescription.Vitals?.Weight,
    //        SpecificVitals = prescription.Vitals?.SpecificVitals,
    //        OtherVitals = prescription.Vitals?.OtherDetails,

    //        //==================================================
    //        // Symptoms
    //        //==================================================

    //        Symptoms = prescription.Visit?.Symptoms,

    //        //==================================================
    //        // Diagnosis
    //        //==================================================

    //        DiagnosisReason = diagnosis?.Reason,
    //        DiagnosisType = diagnosis?.DiagnosisType,
    //        Severity = diagnosis?.Severity,
    //        DiagnosisDetails = diagnosis?.Details,

    //        //==================================================
    //        // Medicines
    //        //==================================================

    //        Medicines = prescription.PrescriptionDetails

    //            .Where(x => x.IsActive)

    //            .OrderBy(x => x.Id)

    //            .Select(x => new MedicinePrintVM
    //            {
    //                MedicineName = x.MedicineName,
    //                GenericName = x.GenericName,
    //                Strength = x.Strength,
    //                DosageForm = x.DosageForm,
    //                Route = x.Route,
    //                Frequency = x.Frequency,
    //                Duration = x.Duration,
    //                MedType = x.MedType,
    //                Instructions = x.Instructions
    //            })

    //            .ToList(),

    //        //==================================================
    //        // Investigations
    //        //==================================================

    //        Investigations = prescription.Investigations

    //            .Where(x => x.IsActive)

    //            .OrderBy(x => x.Id)

    //            .Select(x => new InvestigationPrintVM
    //            {
    //                Id = x.Id,
    //                InvestigationName = x.InvestigationName,
    //                Notes = x.Notes
    //            })

    //            .ToList(),

    //        //==================================================
    //        // Advice
    //        //==================================================

    //        Advice = prescription.Advices

    //            .Where(x => x.IsActive)

    //            .OrderBy(x => x.Id)

    //            .Select(x => new AdvicePrintVM
    //            {
    //                Id = x.Id,
    //                AdviceText = x.AdviceText
    //            })

    //            .ToList(),

    //        //==================================================
    //        // Follow Up
    //        //==================================================

    //        FollowUp = followUp == null
    //            ? null
    //            : new FollowUpPrintVM
    //            {
    //                FollowUpDate = followUp.FollowUpDate,
    //                Notes = followUp.Notes
    //            },

    //        //==================================================
    //        // Footer
    //        //==================================================

    //        PrintedOn = DateTime.Now,
    //        PrintedBy = "System",
    //        FooterMessage = "This prescription is confidential and intended only for the patient."
    //    };

    //    return vm;
    //}

    public async Task<List<PrescriptionPrintVM>> GetAllPrescriptionsAsync(int doctorId)
    {
        // Aapke paas already GetPrescriptionDetailsAsync mojood hai, 
        // hum saari prescriptions ki list ya summary fetch kar sakte hain:
        var list = await _context.prescription
            .AsNoTracking()
            .Where(p => p.IsActive && (doctorId == 0 || p.DoctorId == doctorId))
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PrescriptionPrintVM
            {
                PrescriptionId = p.Id,
                PrescriptionDate = p.CreatedAt,
                PatientName = p.Appointment != null && p.Appointment.Patient != null ? p.Appointment.Patient.PName : "N/A",
                DoctorName = p.Doctor != null ? p.Doctor.Name : "N/A",
                TokenNumber = p.Appointment != null ? p.Appointment.TokenNumber : ""
            })
            .ToListAsync();

        return list;
    }

    public async Task<PrescriptionPrintVM?> GetPrescriptionDetailsAsync(int prescriptionId)
    {
        var vm = await _context.prescription
            .AsNoTracking()
            .Where(p => p.Id == prescriptionId && p.IsActive)
            .Select(prescription => new PrescriptionPrintVM
            {
                //================ Prescription ==================
                PrescriptionId = prescription.Id,
                PrescriptionDate = prescription.CreatedAt,

                //================ Patient ==================
                PatientId = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.Id
                    : 0,
                PatientName = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.PName ?? ""
                    : "",
                MRN = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.MRN
                    : null,
                CNIC = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.CNIC
                    : null,
                Age = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.Age
                    : null,
                Gender = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.Gender
                    : null,
                PhoneNo = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.PhoneNo
                    : null,
                Address = prescription.Appointment != null && prescription.Appointment.Patient != null
                    ? prescription.Appointment.Patient.Address
                    : null,

                //================ Visit ==================
                VisitId = prescription.VisitId,
                TokenNumber = prescription.Appointment != null ? prescription.Appointment.TokenNumber ?? "" : "",
                VisitDate = prescription.Visit != null ? prescription.Visit.VisitDate : DateTime.MinValue,
                Symptoms = prescription.Visit != null ? prescription.Visit.Symptoms : null,

                //================ Doctor ==================
                DoctorId = prescription.DoctorId,
                DoctorName = prescription.Doctor != null ? prescription.Doctor.Name ?? "" : "",
                PMDCNo = prescription.Doctor != null ? prescription.Doctor.PMDCNo : null,
                Qualification = prescription.Doctor != null ? prescription.Doctor.Qualification : null,
                Department = prescription.Doctor != null && prescription.Doctor.Department != null
                    ? prescription.Doctor.Department.Name
                    : null,
                Specialization = prescription.Doctor != null && prescription.Doctor.DoctorSpecializations != null
                    ? prescription.Doctor.DoctorSpecializations
                        .Where(ds => ds.Specialization != null) // 🟢 Fixed here
                        .Select(ds => ds.Specialization!.Name)
                        .FirstOrDefault() ?? ""
                    : "",
                RoomNo = prescription.Doctor != null ? prescription.Doctor.RoomNo : null,
                Shift = prescription.Doctor != null ? prescription.Doctor.Shift : null,
                SignaturePath = prescription.Doctor != null ? prescription.Doctor.SignaturePath : null,
                StampPath = prescription.Doctor != null ? prescription.Doctor.StampPath : null,

                //================ Nurse & Vitals ==================
                NurseName = prescription.Vitals != null && prescription.Vitals.Nurse != null
                    ? prescription.Vitals.Nurse.Name
                    : null,

                Temperature = prescription.Vitals != null ? prescription.Vitals.Temperature : null,
                SugarLevel = prescription.Vitals != null ? prescription.Vitals.SugarLevel : null,
                SystolicBP = prescription.Vitals != null ? prescription.Vitals.SystolicBP : null,
                DiastolicBP = prescription.Vitals != null ? prescription.Vitals.DiastolicBP : null,
                Pulse = prescription.Vitals != null ? prescription.Vitals.Pulse : null,
                Respiratory = prescription.Vitals != null ? prescription.Vitals.Respiratory : null, // 🟢 Fixed here
                Weight = prescription.Vitals != null ? prescription.Vitals.Weight : null,
                SpecificVitals = prescription.Vitals != null ? prescription.Vitals.SpecificVitals : null,
                OtherVitals = prescription.Vitals != null ? prescription.Vitals.OtherDetails : null,

                //================ Diagnosis (Latest Active) ==================
                DiagnosisReason = prescription.Appointment != null && prescription.Appointment.Diagnoses != null
                    ? prescription.Appointment.Diagnoses.Where(d => d.IsActive).OrderByDescending(d => d.CreatedAt).Select(d => d.Reason).FirstOrDefault()
                    : null,
                DiagnosisType = prescription.Appointment != null && prescription.Appointment.Diagnoses != null
                    ? prescription.Appointment.Diagnoses.Where(d => d.IsActive).OrderByDescending(d => d.CreatedAt).Select(d => d.DiagnosisType).FirstOrDefault()
                    : null,
                Severity = prescription.Appointment != null && prescription.Appointment.Diagnoses != null
                    ? prescription.Appointment.Diagnoses.Where(d => d.IsActive).OrderByDescending(d => d.CreatedAt).Select(d => d.Severity).FirstOrDefault()
                    : null,
                DiagnosisDetails = prescription.Appointment != null && prescription.Appointment.Diagnoses != null
                    ? prescription.Appointment.Diagnoses.Where(d => d.IsActive).OrderByDescending(d => d.CreatedAt).Select(d => d.Details).FirstOrDefault()
                    : null,

                //================ Medicines ==================
                Medicines = prescription.PrescriptionDetails
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Id)
                    .Select(x => new MedicinePrintVM
                    {
                        MedicineName = x.MedicineName ?? "",
                        GenericName = x.GenericName,
                        Strength = x.Strength,
                        DosageForm = x.DosageForm,
                        Route = x.Route,
                        Frequency = x.Frequency,
                        Duration = x.Duration,
                        MedType = x.MedType,
                        Instructions = x.Instructions
                    })
                    .ToList(),

                //================ Investigations ==================
                Investigations = prescription.Investigations
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Id)
                    .Select(x => new InvestigationPrintVM
                    {
                        Id = x.Id,
                        InvestigationName = x.InvestigationName ?? "",
                        Notes = x.Notes
                    })
                    .ToList(),

                //================ Advice ==================
                Advice = prescription.Advices
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Id)
                    .Select(x => new AdvicePrintVM
                    {
                        Id = x.Id,
                        AdviceText = x.AdviceText ?? ""
                    })
                    .ToList(),

                //================ Follow Up (Latest Active) ==================
                FollowUp = prescription.FollowUps != null && prescription.FollowUps.Any(f => f.IsActive)
                    ? prescription.FollowUps
                        .Where(f => f.IsActive)
                        .OrderByDescending(f => f.CreatedAt)
                        .Select(f => new FollowUpPrintVM
                        {
                            FollowUpDate = f.FollowUpDate,
                            Notes = f.Notes
                        })
                        .FirstOrDefault()
                    : null,

                //================ Footer ==================
                PrintedOn = DateTime.Now,
                PrintedBy = "System",
                FooterMessage = "This prescription is confidential and intended only for the patient."
            })
            .FirstOrDefaultAsync();

        return vm;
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
            CreatedBy = userId,
            UpdatedBy = userId,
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


    public async Task<bool> SoftDeleteDoctorAsync(int id, int? deletedByUserId)
    {
        var doctor = await _context.doctor.FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null || doctor.IsDeleted)
        {
            return false;
        }

        // Soft delete properties update
        doctor.IsDeleted = true;
        doctor.IsActive = false;
        doctor.UpdatedAt = DateTime.UtcNow;
        doctor.UpdatedBy = deletedByUserId;

        _context.doctor.Update(doctor);
        await _context.SaveChangesAsync();

        return true;
    }
}


