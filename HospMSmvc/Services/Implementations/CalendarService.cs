//using Hospital.Shared.Models;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.Services.Interfaces;
using HospMSmvc.ViewModels;
using System.Numerics;

namespace HospMSmvc.Services.Implementations;

public class CalendarService : ICalendarService
{


    public CalendarInfoVM GetMonthCalendarInfo(int? month, int? year)
    {
        var today = DateTime.Now;

        int selectedMonth = month ?? today.Month;
        int selectedYear = year ?? today.Year;

        var firstDay = new DateTime(selectedYear, selectedMonth, 1);

        int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

        int dayOfWeek = (int)firstDay.DayOfWeek;

        // Monday = 0
        int startOffset = (dayOfWeek + 6) % 7;

        return new CalendarInfoVM
        {
            StartOffset = startOffset,
            DaysInMonth = daysInMonth,
            MonthName = firstDay.ToString("MMMM yyyy")
        };
    }

    //Schedule ke andar jo ScheduleDetails hain unse month/year nikalna. Agar detail mile to uske CreatedAt.Month aur CreatedAt.Year return karna.

    public Task<(int? month, int? year)> ExtractMonthYearFromSchedule(Schedule schedule)
    {
        var monthlyDetail = schedule.ScheduleDetails
            .FirstOrDefault(x => x.DayOfMonth != null);

        if (monthlyDetail != null)
        {
            return Task.FromResult(((int?)monthlyDetail.CreatedAt.Month, (int?)monthlyDetail.CreatedAt.Year));
        }

        return Task.FromResult<(int?, int?)>((null, null));
    }




    // schedules Doctor wise grouping
    //Data merge/display
    public List<Schedule> GroupSchedules(List<Schedule> data)
    {
        return data
            .GroupBy(x => x.DoctorId)
            .Select(g => new Schedule
            {
                Id = g.First().Id,
                DoctorId = g.Key,
                Name = string.Join(", ", g.Select(x => x.Name).Distinct()),
                ScheduleType = g.First().ScheduleType,
                IsActive = g.First().IsActive,
                CreatedAt = g.First().CreatedAt,
                Doctor = g.First().Doctor,
                ScheduleDetails = g.SelectMany(x => x.ScheduleDetails).ToList()
            })
            .ToList();
    }



    //multiple schedules hain, to unko merge karke ek hi detail object return karega
    //ViewModel mapping
    public ScheduleDetailsVM BuildScheduleDetails(List<Schedule> schedules)
    {
        if (schedules == null || !schedules.Any())
            return null;

        var first = schedules.First();

        first.ScheduleDetails = schedules
            .SelectMany(x => x.ScheduleDetails)
            .ToList();

        var vm = new ScheduleDetailsVM
        {
            Id = first.Id,
            DoctorName = first.Doctor?.Name,
            ScheduleName = first.Name,

            ScheduleType = first.ScheduleType == 1
                ? "Weekly"
                : first.ScheduleType == 2
                ? "Arbitrary"
                : "Monthly",

            IsActive = first.IsActive,
            CreatedAt = first.CreatedAt,

            Shift = first.Doctor?.Shift,
            RoomNo = first.Doctor?.RoomNo,
            PhoneNo = first.Doctor?.PhoneN,
            Specialization = first.Doctor?.Specialization?.Name,
            ConsultationFee = first.Doctor?.ConsultationFee ?? 0m,

            TotalSlots = first.ScheduleDetails?.Count ?? 0,

            ScheduleDetails = first.ScheduleDetails?

    .Where(x =>
        (x.CustomDate == null || x.CustomDate.Value.Date >= DateTime.Today)
        &&
        (x.DayOfMonth == null || new DateTime(
            first.CreatedAt.Year,
            first.CreatedAt.Month,
            x.DayOfMonth.Value
        ) >= DateTime.Today)
    )

    .GroupBy(x => new
    {
        x.DayOfWeek,
        x.DayOfMonth,

        CustomDate = x.CustomDate.HasValue
            ? x.CustomDate.Value.Date
            : (DateTime?)null,

        StartTime = x.StartTime.HasValue
            ? x.StartTime.Value.TimeOfDay
            : (TimeSpan?)null,

        EndTime = x.EndTime.HasValue
            ? x.EndTime.Value.TimeOfDay
            : (TimeSpan?)null,

        x.SlotDurationMinutes,
        x.MaxPatientsPerSlot
    })

    .Select(g => new ScheduleDetailVM
    {
        Id = g.First().Id,

        ScheduleId = g.First().ScheduleId,

        DayOfWeek = g.First().DayOfWeek,

        DayOfMonth = g.First().DayOfMonth,

        CustomDate = g.First().CustomDate,

        StartTime = g.First().StartTime,

        EndTime = g.First().EndTime,

        SlotDurationMinutes = g.First().SlotDurationMinutes,

        MaxPatientsPerSlot = g.First().MaxPatientsPerSlot,

        IsAvailable = g.First().IsAvailable,

        ScheduleBreaks = g.First().ScheduleBreaks
        .Select(b => new BreakVM
        {
            Name = b.Name,
            Start = b.BreakStartTime.ToString("hh:mm tt"),
            End = b.BreakEndTime.ToString("hh:mm tt")
        })
        .ToList()
    })

    .ToList()

    ?? new List<ScheduleDetailVM>()
        };

        return vm;
    }


    //Schedule Edit karna Scheduleid ki base per  

    public DoctorScheduleVM MapToDoctorScheduleVM(Schedule schedule)
    {
        if (schedule == null)
            return null;

        var vm = new DoctorScheduleVM
        {
            Id = schedule.Id, // VERY IMPORTANT

            DoctorId = schedule.DoctorId,
            Name = schedule.Name,
            ScheduleType = schedule.ScheduleType,
            IsActive = schedule.IsActive,

            ScheduleDetails = schedule.ScheduleDetails.ToList(),

            StartTime = schedule.ScheduleDetails.FirstOrDefault()?.StartTime?.ToString(@"hh\:mm"), //ToString("HH:mm"),


            EndTime = schedule.ScheduleDetails.FirstOrDefault()?.EndTime?.ToString(@"hh\:mm"),


            SlotDurationMinutes = schedule.ScheduleDetails.FirstOrDefault()?.SlotDurationMinutes ?? 0,


            MaxPatientsPerSlot = schedule.ScheduleDetails.FirstOrDefault()?.MaxPatientsPerSlot ?? 0,


            SelectedDays = schedule.ScheduleDetails
                .Where(x => x.DayOfWeek != null)
                .Select(x => (int)x.DayOfWeek.Value)
                .ToList(),

            SelectedMonthDays = schedule.ScheduleDetails
                .Where(x => x.DayOfMonth != null)
                .Select(x => x.DayOfMonth.Value)
                .ToList(),

            CustomDate = schedule.ScheduleDetails
                .Where(x => x.CustomDate != null)
                .Select(x => x.CustomDate)
                .ToList()
        };

        return vm;
    }



    // Past History of Schedule

    public List<ScheduleDetailsVM> MapToScheduleDetailsVM(List<Schedule> schedules)
    {
        if (schedules == null || !schedules.Any())
            return new List<ScheduleDetailsVM>();

        var vmList = schedules.Select(s => new ScheduleDetailsVM
        {
            Id = s.Id,

            ScheduleName = s.Name,

            ScheduleType = s.ScheduleType == 1 ? "Weekly" :
                           s.ScheduleType == 2 ? "Arbitrary" :
                           s.ScheduleType == 3 ? "Monthly" :
                           "Unknown",

            IsActive = s.IsActive,

            CreatedAt = s.CreatedAt,

            // =========================
            // DOCTOR INFO
            // =========================

            DoctorName = s.Doctor?.Name,

            Specialization = s.Doctor?.Specialization?.Name,

            Shift = s.Doctor?.Shift,

            RoomNo = s.Doctor?.RoomNo,

            ConsultationFee = s.Doctor?.ConsultationFee ?? 0m,

            PhoneNo = s.Doctor?.PhoneN,

            // =========================
            // STATISTICS
            // =========================

            TotalSlots = s.ScheduleDetails?.Count ?? 0,

            BookedAppointments = 0,

            RemainingSlots = 0,

            CancelledAppointments = 0,

            // =========================
            // DETAILS
            // =========================

            ScheduleDetails = s.ScheduleDetails?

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

                    ScheduleBreaks = x.ScheduleBreaks
        .Select(b => new BreakVM
        {
            Name = b.Name,
            Start = b.BreakStartTime.ToString("hh:mm tt"),
            End = b.BreakEndTime.ToString("hh:mm tt")
        })
        .ToList(),

                    DisplayDate = x.CustomDate != null
        ? x.CustomDate.Value.ToString("dd-MMM-yyyy")
        : x.DayOfMonth != null
        ? new DateTime(
            s.CreatedAt.Year,
            s.CreatedAt.Month,
            x.DayOfMonth.Value
          ).ToString("dd-MMM-yyyy")
        : ""
                })

                .ToList()

                ?? new List<ScheduleDetailVM>()
        })

        .ToList();

        return vmList;
    }
}