using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.ViewModels;
using JwtAuth.Data;
//using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
//using JwtAuth.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace JwtAuth.Services.Implementations;

public class ScheduleService : IScheduleService
{
    private readonly HospitalManagementSContext _context;

    public ScheduleService(HospitalManagementSContext context)
    {
        _context = context;
    }



    //helper method

    private List<DateTime> GenerateSlots(ScheduleDetail detail)
    {
        var slots = new List<DateTime>();

        if (!detail.StartTime.HasValue || !detail.EndTime.HasValue)
            return slots;

        var current = detail.StartTime.Value;
        var endTime = detail.EndTime.Value;
        int slotDuration = detail.SlotDurationMinutes;

        while (current < endTime)
        {
            bool isBreakTime =
        detail.ScheduleBreaks.Any(br =>
            current >= br.BreakStartTime &&
            current < br.BreakEndTime);

            if (!isBreakTime)
            {
                slots.Add(current);
            }

            current = current.AddMinutes(slotDuration);
        }

        return slots;
    }

    //Schedule Create(MASTER)
    public async Task CreateScheduleAsync(DoctorScheduleVM model)
    {

        Console.WriteLine("ScheduleType = " + model.ScheduleType);
        Console.WriteLine("CustomDatesJson = " + model.CustomDatesJson);
        Console.WriteLine("BreaksJson = " + model.BreaksJson);

        //new
        var breaks = JsonSerializer.Deserialize<List<BreakVM>>
            (
               model.BreaksJson ?? "[]"
            ) ?? new List<BreakVM>();

        if (model.MaxPatientsPerSlot <= 0)
        {
            model.MaxPatientsPerSlot = 10; // ✅ Default set once
        }

        if (model.SlotDurationMinutes <= 0)
            throw new Exception("Slot duration must be greater than 0");


        // =========================
        // TIME CONVERTER (FIXED)
        // =========================

        DateTime ConvertToDateTime(string time)
        {
            if (string.IsNullOrWhiteSpace(time))
                throw new Exception("Time is required");

            var parts = time.Split(':');

            if (parts.Length < 2)
                throw new Exception("Invalid time format");

            int hour = int.Parse(parts[0]);
            int minute = int.Parse(parts[1]);

            if (hour < 0 || hour > 23)
                throw new Exception("Invalid hour");

            if (minute < 0 || minute > 59)
                throw new Exception("Invalid minute");

            // FIXED BASE DATE (no 1900/0001 issues)
            return DateTime.Today.AddHours(hour).AddMinutes(minute);
        }

        // =========================
        // BASE DETAIL HELPER
        // =========================
        ScheduleDetail CreateBaseDetail(int scheduleId, DoctorScheduleVM model)
        {
            return new ScheduleDetail
            {
                ScheduleId = scheduleId,
                SlotDurationMinutes = model.SlotDurationMinutes,
                MaxPatientsPerSlot = model.MaxPatientsPerSlot,
                IsAvailable = true,
                CreatedAt = DateTime.Now
            };
        }


        // =========================
        // WEEKLY JSON FIX
        // =========================
        Dictionary<int, TimeRangeVM> dayTimes = new();

        if (!string.IsNullOrWhiteSpace(model.CustomDayTimesJson))
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, TimeRangeVM>>(model.CustomDayTimesJson)
                      ?? new Dictionary<string, TimeRangeVM>();

            dayTimes = raw
                .Where(x => int.TryParse(x.Key, out _))
                .ToDictionary(x => int.Parse(x.Key), x => x.Value);
        }

        // =========================
        // VALIDATION
        // =========================
        if (model.MaxPatientsPerSlot <= 0)
            model.MaxPatientsPerSlot = 1;

        if (model.SlotDurationMinutes <= 0)
            throw new Exception("Slot duration must be greater than 0");

        // =========================
        // CREATE SCHEDULE
        // =========================
        var schedule = new Schedule
        {
            DoctorId = model.DoctorId,
            ScheduleType = model.ScheduleType,
            Name = model.Name,
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        _context.schedule.Add(schedule);
        await _context.SaveChangesAsync();

        // ======================================================
        // WEEKLY
        // ======================================================
        //if (model.ScheduleType == 1)
        //{
        //    foreach (var day in model.SelectedDays ?? new List<int>())
        //    {

        //        if (!dayTimes.TryGetValue(day, out var time))
        //            continue;

        //        if (string.IsNullOrWhiteSpace(time.Start) || string.IsNullOrWhiteSpace(time.End))
        //            continue;

        //        var start = ConvertToDateTime(time.Start);
        //        var end = ConvertToDateTime(time.End);

        //        var detail = CreateBaseDetail(schedule.Id, model);
        //        detail.DayOfWeek = day;
        //        detail.StartTime = start;
        //        detail.EndTime = end;

        //        _context.scheduleDetail.Add(detail);

        //        //new
        //        await _context.SaveChangesAsync();

        //        foreach (var br in breaks)
        //        {
        //            _context.ScheduleBreak.Add(
        //                new ScheduleBreak
        //                {
        //                    ScheduleDetailId = detail.Id,

        //                    Name = br.Name,

        //                    BreakStartTime =
        //                        ConvertToDateTime(br.Start),

        //                    BreakEndTime =
        //                        ConvertToDateTime(br.End)
        //                });
        //        }
        //    }
        //}
        // ======================================================
        // WEEKLY
        // ======================================================
        if (model.ScheduleType == 1)
        {
            foreach (var day in model.SelectedDays ?? new List<int>())
            {
                // Default Fallback Time
                string startStr = "09:00:00";
                string endStr = "17:00:00";

                // Agar user ne custom day-wise time diya ho to wo pick karein
                if (dayTimes.TryGetValue(day, out var customTime) &&
                    !string.IsNullOrWhiteSpace(customTime.Start) &&
                    !string.IsNullOrWhiteSpace(customTime.End))
                {
                    startStr = customTime.Start;
                    endStr = customTime.End;
                }

                var start = ConvertToDateTime(startStr);
                var end = ConvertToDateTime(endStr);

                var detail = CreateBaseDetail(schedule.Id, model);
                detail.DayOfWeek = day; // ✅ ScheduleDetail mein DayOfWeek set hoga
                detail.StartTime = start;
                detail.EndTime = end;

                _context.scheduleDetail.Add(detail);
                await _context.SaveChangesAsync();

                foreach (var br in breaks)
                {
                    _context.ScheduleBreak.Add(new ScheduleBreak
                    {
                        ScheduleDetailId = detail.Id,
                        Name = br.Name,
                        BreakStartTime = ConvertToDateTime(br.Start),
                        BreakEndTime = ConvertToDateTime(br.End)
                    });
                }
            }
        }


        // ======================================================
        // CUSTOM DATES
        // ======================================================
        else if (model.ScheduleType == 2)
        {
            var dates = JsonSerializer.Deserialize<List<ArbitraryDateVM>>(model.CustomDatesJson ?? "[]")
                        ?? new List<ArbitraryDateVM>();

            foreach (var item in dates)
            {
                if (item.Date == default)
                    continue;

                var detail = CreateBaseDetail(schedule.Id, model);
                detail.CustomDate = item.Date;
                detail.StartTime = ConvertToDateTime(item.Time.Start);
                detail.EndTime = ConvertToDateTime(item.Time.End);

                _context.scheduleDetail.Add(detail);


                await _context.SaveChangesAsync();

                foreach (var br in breaks)
                {
                    _context.ScheduleBreak.Add(
                        new ScheduleBreak
                        {
                            ScheduleDetailId = detail.Id,
                            Name = br.Name,
                            BreakStartTime = ConvertToDateTime(br.Start),
                            BreakEndTime = ConvertToDateTime(br.End)
                        });
                }
            }
        }

        // ======================================================
        // MONTHLY
        // ======================================================
        else if (model.ScheduleType == 3)
        {
            foreach (var monthDay in model.SelectedMonthDays ?? new List<int>())
            {
                if (monthDay <= 0 || monthDay > 31)
                    continue;

                var detail = CreateBaseDetail(schedule.Id, model);
                detail.DayOfMonth = monthDay;
                detail.StartTime = ConvertToDateTime(model.StartTime);
                detail.EndTime = ConvertToDateTime(model.EndTime);

                _context.scheduleDetail.Add(detail);

                await _context.SaveChangesAsync();

                foreach (var br in breaks)
                {
                    _context.ScheduleBreak.Add(
                        new ScheduleBreak
                        {
                            ScheduleDetailId = detail.Id,
                            Name = br.Name,
                            BreakStartTime = ConvertToDateTime(br.Start),
                            BreakEndTime = ConvertToDateTime(br.End)
                        });
                }
            }
        }

        await _context.SaveChangesAsync();
    }







    public async Task<ScheduleDetailsVM> GetScheduleDetailsAsync(int id)
    {
        var schedule = await _context.schedule

            .Include(s => s.Doctor)
            .ThenInclude(d => d.Department)
            .Include(s => s.Doctor)
                .ThenInclude(d => d.Specialization)

            .Include(s => s.ScheduleDetails)
             .ThenInclude(d => d.ScheduleBreaks)   // new

            .FirstOrDefaultAsync(s => s.Id == id);

        if (schedule == null)
        {
            return null;
        }

        ScheduleDetailsVM vm = new ScheduleDetailsVM();

        vm.Id = schedule.Id;

        vm.ScheduleName = schedule.Name;

        // Schedule Type

        vm.ScheduleType =
            schedule.ScheduleType == 1 ? "Weekly" :
            schedule.ScheduleType == 2 ? "Custom" :
            "Monthly";

        vm.IsActive = schedule.IsActive;

        vm.CreatedAt = schedule.CreatedAt;

        // Doctor Information

        vm.DoctorName = schedule.Doctor?.Name;
        vm.DepartmentName = schedule.Doctor?.Department?.Name ?? "N/A";

        vm.Specialization = schedule.Doctor?.Specialization?.Name;


        vm.Shift = schedule.Doctor?.Shift;


        vm.RoomNo = schedule.Doctor?.RoomNo;


        vm.ConsultationFee = schedule.Doctor?.ConsultationFee ?? 0;


        vm.PhoneNo = schedule.Doctor?.PhoneN;


        // Statistics

        vm.TotalSlots = schedule.ScheduleDetails.Count;


        vm.BookedAppointments = 10;

        vm.RemainingSlots = vm.TotalSlots - vm.BookedAppointments;


        vm.CancelledAppointments = 2;

        // Schedule Details Table

        vm.ScheduleDetails = schedule.ScheduleDetails

            .Select(x => new ScheduleDetailVM
            {
                Id = x.Id,

                ScheduleId = x.ScheduleId,

                DayOfWeek = x.DayOfWeek,

                DayOfMonth = x.DayOfMonth,

                CustomDate = x.CustomDate,

                StartTime = x.StartTime,

                EndTime = x.EndTime,

                SlotDurationMinutes = x.SlotDurationMinutes,

                MaxPatientsPerSlot = x.MaxPatientsPerSlot,

                IsAvailable = x.IsAvailable,

                ScheduleBreaks = x.ScheduleBreaks.Select(b => new BreakVM
                {
                    Name = b.Name,
                    Start = b.BreakStartTime.ToString("hh:mm tt"),
                    End = b.BreakEndTime.ToString("hh:mm tt")
                }).ToList()

            })
            .ToList();

        return vm;
    }
    //past schedules filter kiya aur raw Schedule return kiya.
    public List<Schedule> GetPastSchedules(List<Schedule> schedules)
    {
        if (schedules == null || !schedules.Any())
            return new List<Schedule>();

        var pastSchedules = schedules
            .Select(s => new Schedule
            {
                Id = s.Id,
                DoctorId = s.DoctorId,
                Name = s.Name,
                ScheduleType = s.ScheduleType,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                Doctor = s.Doctor,

                ScheduleDetails = s.ScheduleDetails
    .Where(d =>
        // Custom date — past ho
        (d.CustomDate != null &&
         d.CustomDate.Value.Date < DateTime.Today)
        ||
        // Monthly — past ho
        (d.DayOfMonth != null &&
         new DateTime(
             s.CreatedAt.Year,
             s.CreatedAt.Month,
             d.DayOfMonth.Value
         ) < DateTime.Today)
        ||
        // Weekly — hamesha past mein bhi hota hai
        (d.DayOfWeek != null)
    )
    .ToList()
            })
            .Where(s => s.ScheduleDetails.Any())
            .ToList();

        return pastSchedules;
    }

    // //doctor ke schedules ke slots ko readable DisplayDate mein convert karta hai
    public async Task<List<Doctor>> GetDoctorsBySpecializationAsync(int specId)
    {
        // Fix 1: Filter on Navigation Property if FK property name is different
        var doctors = await _context.doctor
            .Where(d => d.Specialization.Id == specId) // Agar SpecializationId entity par nahi hai, to navigation property (Specialization.Id) use karein
            .Include(d => d.Specialization)
            .Include(d => d.Schedules)
                .ThenInclude(s => s.ScheduleDetails)
                    .ThenInclude(sd => sd.ScheduleBreaks)
            .ToListAsync();

        foreach (var doctor in doctors)
        {
            foreach (var schedule in doctor.Schedules)
            {
                foreach (var detail in schedule.ScheduleDetails)
                {
                    DateOnly? baseDate = null;

                    // 1. CUSTOM DATE
                    if (detail.CustomDate.HasValue)
                    {
                        // Agar CustomDate model mein DateTime? hai:
                        baseDate = DateOnly.FromDateTime(detail.CustomDate.Value);

                        // NOTE: Agar CustomDate pehle se hi DateOnly? hai, to direct likhein:
                        // baseDate = detail.CustomDate.Value;
                    }

                    // 2. WEEKLY
                    else if (detail.DayOfWeek.HasValue)
                    {
                        var today = DateOnly.FromDateTime(DateTime.Today);

                        int diff = detail.DayOfWeek.Value - (int)today.DayOfWeek;
                        if (diff < 0)
                            diff += 7;

                        baseDate = today.AddDays(diff);
                    }

                    // 3. MONTHLY
                    else if (detail.DayOfMonth.HasValue)
                    {
                        try
                        {
                            var today = DateTime.Today;
                            // DateOnly constructor (Year, Month, Day) accept karta hai
                            baseDate = new DateOnly(today.Year, today.Month, detail.DayOfMonth.Value);
                        }
                        catch
                        {
                            baseDate = null;
                        }
                    }

                    // =========================
                    // DISPLAY DATE & TIMES
                    // =========================
                    detail.DisplayDate = baseDate.HasValue
                        ? baseDate.Value.ToString("dd MMM yyyy")
                        : "-";

                    // TimeOnly Handling (.ToString("hh:mm tt") is directly valid for TimeOnly)
                    detail.DisplayStartTime = detail.StartTime.HasValue
                        ? detail.StartTime.Value.ToString("hh:mm tt")
                        : "-";

                    detail.DisplayEndTime = detail.EndTime.HasValue
                        ? detail.EndTime.Value.ToString("hh:mm tt")
                        : "-";
                }
            }
        }

        return doctors;
    }


    //public async Task<Schedule> UpdateScheduleAsync(int id, DoctorScheduleVM model)
    //{
    //    var existing = await _context.schedule
    //        .Include(s => s.ScheduleDetails)
    //        .FirstOrDefaultAsync(s => s.Id == id);

    //    if (existing == null)
    //        throw new Exception("Schedule not found");

    //    // ✅ Basic property mapping
    //    existing.Name = model.Name;
    //    existing.ScheduleType = model.ScheduleType;
    //    existing.IsActive = model.IsActive;

    //    // ✅ Agar tumhe ScheduleDetails bhi update karne hain
    //    // Pehle purane details clear karo
    //    _context.scheduleDetail.RemoveRange(existing.ScheduleDetails);

    //    // Phir naye details add karo (agar model mein aaye hain)
    //    if (model.ScheduleDetails != null && model.ScheduleDetails.Any())
    //    {
    //        foreach (var detail in model.ScheduleDetails)
    //        {
    //            existing.ScheduleDetails.Add(new ScheduleDetail
    //            {
    //                ScheduleId = existing.Id,
    //                DayOfWeek = detail.DayOfWeek,
    //                DayOfMonth = detail.DayOfMonth,
    //                CustomDate = detail.CustomDate,
    //                StartTime = detail.StartTime,
    //                EndTime = detail.EndTime,
    //                SlotDurationMinutes = detail.SlotDurationMinutes,
    //                MaxPatientsPerSlot = detail.MaxPatientsPerSlot,
    //                IsAvailable = detail.IsAvailable,
    //                CreatedAt = DateTime.Now
    //            });
    //        }
    //    }

    //    await _context.SaveChangesAsync();

    //    // ✅ Return updated schedule
    //    return existing;
    //}

    //new

    public async Task<Schedule> UpdateScheduleAsync(int id, DoctorScheduleVM model)
    {
        var existing = await _context.schedule
            .Include(s => s.ScheduleDetails)
            .ThenInclude(d => d.ScheduleBreaks)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (existing == null)
            throw new Exception("Schedule not found");

        // =========================
        // BASIC UPDATE
        // =========================
        existing.Name = model.Name;
        existing.ScheduleType = model.ScheduleType;
        existing.IsActive = model.IsActive;

        // =========================
        // TIME CONVERTER
        // =========================
        DateTime ConvertToDateTime(string time)
        {
            if (string.IsNullOrWhiteSpace(time))
                throw new Exception("Time is required");

            var parts = time.Split(':');

            int hour = int.Parse(parts[0]);
            int minute = int.Parse(parts[1]);

            return DateTime.Today
                .AddHours(hour)
                .AddMinutes(minute);
        }

        // =========================
        // BREAKS
        // =========================
        var breaks = JsonSerializer.Deserialize<List<BreakVM>>
        (
            model.BreaksJson ?? "[]"
        ) ?? new List<BreakVM>();


        // debug

        Console.WriteLine("Break Count = " + breaks.Count);

        if (breaks.Count == 0)
        {
            throw new Exception("No Breaks Found");
        }

        foreach (var br in breaks)
        {
            Console.WriteLine($"Break = {br.Name} {br.Start} {br.End}");
        }


        // =========================
        // CLEAN OLD DATA
        // =========================

        var oldBreaks = existing.ScheduleDetails
            .SelectMany(x => x.ScheduleBreaks)
            .ToList();

        _context.ScheduleBreak.RemoveRange(oldBreaks);
        _context.scheduleDetail.RemoveRange(existing.ScheduleDetails);

        await _context.SaveChangesAsync();

        // =========================
        // WEEKLY JSON
        // =========================
        Dictionary<int, TimeRangeVM> dayTimes = new();

        if (!string.IsNullOrWhiteSpace(model.CustomDayTimesJson))
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, TimeRangeVM>>
            (
                model.CustomDayTimesJson
            ) ?? new Dictionary<string, TimeRangeVM>();

            dayTimes = raw
                .Where(x => int.TryParse(x.Key, out _))
                .ToDictionary(x => int.Parse(x.Key), x => x.Value);
        }

        // =========================
        // CREATE NEW DETAILS
        // =========================

        // ======================================================
        // WEEKLY
        // ======================================================
        if (model.ScheduleType == 1)
        {
            foreach (var day in model.SelectedDays ?? new List<int>())
            {
                if (!dayTimes.TryGetValue(day, out var time))
                    continue;

                var detail = new ScheduleDetail
                {
                    ScheduleId = existing.Id,
                    DayOfWeek = day,
                    StartTime = ConvertToDateTime(time.Start),
                    EndTime = ConvertToDateTime(time.End),
                    SlotDurationMinutes = model.SlotDurationMinutes,
                    MaxPatientsPerSlot = model.MaxPatientsPerSlot,
                    IsAvailable = true,
                    CreatedAt = DateTime.Now
                };

                _context.scheduleDetail.Add(detail);
                await _context.SaveChangesAsync();

                foreach (var br in breaks)
                {
                    _context.ScheduleBreak.Add(new ScheduleBreak
                    {
                        ScheduleDetailId = detail.Id,
                        Name = br.Name,
                        BreakStartTime = ConvertToDateTime(br.Start),
                        BreakEndTime = ConvertToDateTime(br.End)
                    });
                }
            }
        }

        // ======================================================
        // CUSTOM DATES
        // ======================================================
        else if (model.ScheduleType == 2)
        {
            var dates = JsonSerializer.Deserialize<List<ArbitraryDateVM>>
            (
                model.CustomDatesJson ?? "[]"
            ) ?? new List<ArbitraryDateVM>();

            foreach (var item in dates)
            {
                var detail = new ScheduleDetail
                {
                    ScheduleId = existing.Id,
                    CustomDate = item.Date,
                    StartTime = ConvertToDateTime(item.Time.Start),
                    EndTime = ConvertToDateTime(item.Time.End),
                    SlotDurationMinutes = model.SlotDurationMinutes,
                    MaxPatientsPerSlot = model.MaxPatientsPerSlot,
                    IsAvailable = true,
                    CreatedAt = DateTime.Now
                };

                _context.scheduleDetail.Add(detail);
                await _context.SaveChangesAsync();

                foreach (var br in breaks)
                {
                    _context.ScheduleBreak.Add(new ScheduleBreak
                    {
                        ScheduleDetailId = detail.Id,
                        Name = br.Name,
                        BreakStartTime = ConvertToDateTime(br.Start),
                        BreakEndTime = ConvertToDateTime(br.End)
                    });
                }
            }
        }

        // ======================================================
        // MONTHLY
        // ======================================================
        else if (model.ScheduleType == 3)
        {
            foreach (var monthDay in model.SelectedMonthDays ?? new List<int>())
            {
                var detail = new ScheduleDetail
                {
                    ScheduleId = existing.Id,
                    DayOfMonth = monthDay,
                    StartTime = ConvertToDateTime(model.StartTime),
                    EndTime = ConvertToDateTime(model.EndTime),
                    SlotDurationMinutes = model.SlotDurationMinutes,
                    MaxPatientsPerSlot = model.MaxPatientsPerSlot,
                    IsAvailable = true,
                    CreatedAt = DateTime.Now
                };

                _context.scheduleDetail.Add(detail);
                await _context.SaveChangesAsync();

                foreach (var br in breaks)
                {
                    _context.ScheduleBreak.Add(new ScheduleBreak
                    {
                        ScheduleDetailId = detail.Id,
                        Name = br.Name,
                        BreakStartTime = ConvertToDateTime(br.Start),
                        BreakEndTime = ConvertToDateTime(br.End)
                    });
                }
            }
        }

        await _context.SaveChangesAsync();

        return existing;
    }
}