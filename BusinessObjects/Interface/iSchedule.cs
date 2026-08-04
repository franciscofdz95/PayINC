using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    interface iSchedule
    {

        string StartDate {get;set;}
        string EndDate {get;set;}
        bool IsEndDate {get;set;}
        bool IsEnabled {get;set;}
        string ScheduleDate { get;set;}
        string ScheduleDescription{get;set;}
        OccurenceOptions OccurenceOption {get;set;}
        MontlyOptions MontlyOption {get;set;}
        WeekOptions WeekOption {get;set;}
        WeekdayOptions WeekdayOption {get;set;}        
        DayOfMonthOptions DayOfMonthOption {get;set;}       
        MonthOfYearOptions MonthOfYearOption {get;set;}       
        string ConvertWeekOption(WeekOptions WeekOption);
        
        

        string ValidateRecurringFields();
        
    }
}
