using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;

//using Hospital.Shared.Models;
using HospMSmvc.ViewModels;
using Microsoft.AspNetCore.Http.HttpResults;
using static System.Net.WebRequestMethods;

namespace HospMSmvc.Services.Interfaces
{
    public interface ICalendarService
    {

        //Agar month/year diye gaye hain to unke basis pe calendar info calculate karna (days in month, start offset, month name).
        CalendarInfoVM GetMonthCalendarInfo(int? month, int? year);



        //Schedule ke andar jo ScheduleDetails hain unse month/year nikalna. Agar detail mile to uske CreatedAt.Month aur CreatedAt.Year return karna.

        Task<(int? month, int? year) > ExtractMonthYearFromSchedule(Schedule schedule);



        //Schedule ko index per group kar ke watch karwana 
        List<Schedule> GroupSchedules(List<Schedule> data);

        //particular scheduler ki details show karwana doctorId ke base per
        ScheduleDetailsVM BuildScheduleDetails(List<Schedule> schedules);

        //Schedule Edit karna Scheduleid ki base per  
        DoctorScheduleVM MapToDoctorScheduleVM(Schedule schedule);

        // Past History of Schedule

        List<ScheduleDetailsVM> MapToScheduleDetailsVM(List<Schedule> schedules);
       
    }
}
