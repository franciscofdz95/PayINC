using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum RecurringNotificationType
    {
        None = 0,
        Merchant = 1,
        Customer = 2,
        MerchantAndCustomer = 3,
    }

    [Serializable]
    public class Schedule: iSchedule
    {
        //Schedule recurring options
        private string m_StartDate;
        private string m_EndDate;
        private bool m_IsEndDate;
        private bool m_IsEnabled = true;
        private string m_ScheduleDate;
        private string m_ScheduleDescription;
        private OccurenceOptions m_OccurenceOption;
        private MontlyOptions m_MontlyOption;
        private WeekOptions m_WeekOption;
        private WeekdayOptions m_WeekdayOption;
        private DayOfMonthOptions m_DayOfMonthOption;
        private MonthOfYearOptions m_MonthOfYearOption;
        private int m_StatusID = Constants.RESULT_UNKNOWN;
        private string m_Message = string.Empty;
        private bool m_DoNotSetSchedule = false;

        private DailyOptions m_DailyOption = DailyOptions.None;
        private bool m_BillMonday = false;
        private bool m_BillTuesday = false;
        private bool m_BillWednesday = false;
        private bool m_BillThursday = false;
        private bool m_BillFriday = false;
        private bool m_BillSaturday = false;
        private bool m_BillSunday = false;

        private bool m_SubscriptionAmtFixed = false;

        private int m_NumberOfPayments = 0;

        private int m_NumOfInstallments = 0;

        public int NumOfInstallments
        {
            get { return m_NumOfInstallments; }
            set { m_NumOfInstallments = value; }
        }

        public int StatusID
        {
            get { return m_StatusID; }
            set { if (value > -1) m_StatusID = value; }
        }

        public string Message
        {
            get { return m_Message; }
            set { m_Message = value; }
        }

        public string StartDate
        {
            get { return m_StartDate; }
            set { m_StartDate = value; }
        }

        /// <summary>
        /// If EndDate is a valid date then IsEndDate is overridden and set to always be true.
        /// </summary>
        public string EndDate
        {
            get
            {
                if (!string.IsNullOrEmpty(m_EndDate))
                {
                    DateTime endDate = DateTime.Parse(m_EndDate);
                    DateTime endDateWithEndTime = new DateTime(endDate.Year, endDate.Month, endDate.Day, 23, 59, 59, 999);
                    m_EndDate = Convert.ToString(endDateWithEndTime);
                }

                return m_EndDate;
            }
            set 
            {
                this.m_EndDate = DateTime.MaxValue.ToString();
                
                if (DataHandler.IsDate(value))
                {
                    if (Convert.ToDateTime(value) > (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue && Convert.ToDateTime(value).ToString() != ((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue).ToString())
                    {
                        this.m_EndDate = value;
                        this.m_IsEndDate = true;
                    }
                }
            }
        }

        public bool IsEndDate
        {
            get { return m_IsEndDate; }
            set { m_IsEndDate = value; }
        }

        public bool IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }

        public string ScheduleDate
        {
            get { return m_ScheduleDate; }
            set { m_ScheduleDate = value; }
        }

        public string ScheduleDescription
        {
            get
            {

                if (m_OccurenceOption == OccurenceOptions.Daily)
                {
                    if (this.m_DailyOption == DailyOptions.WeekDays)
                    {
                        List<string> days = new List<string>();
 
                        if (this.m_BillMonday)
                            days.Add("MON");

                        if (this.m_BillTuesday)
                            days.Add("TUE");

                        if (this.m_BillWednesday)
                            days.Add("WED");

                        if (this.m_BillThursday)
                            days.Add("THU");

                        if (this.m_BillFriday)
                            days.Add("FRI");

                        if (this.m_BillSaturday)
                            days.Add("SAT");

                        if (this.m_BillSunday)
                            days.Add("SUN");

                        m_ScheduleDescription = "Every " + string.Join(", ", days);
                    }
                    else
                    {
                        m_ScheduleDescription = "Every " + Convert.ToInt16(DayOfMonthOption).ToString() + " day(s). ";
                    }
                }
                else
                {
                    if (MontlyOption == MontlyOptions.Day)
                        m_ScheduleDescription = "Day " + Convert.ToInt16(DayOfMonthOption).ToString() + " of every " + Convert.ToInt16(MonthOfYearOption).ToString() + " month(s). ";
                    else
                        m_ScheduleDescription = "The " + ConvertWeekOption(WeekOption).ToString() + " " + WeekdayOption + " of every " + Convert.ToInt16(MonthOfYearOption).ToString() + " month(s). ";
                }

                return m_ScheduleDescription;
            }
            set { m_ScheduleDescription = value; }
        }

        /// <summary>
        /// Default NumberOfPayments is 1. This property is only used when
        /// IsEndDate property is set to TRUE and must be set before the call 
        /// to function: SetSchedulePayment().
        /// </summary>
        public int NumberOfPayments
        {
            get { return this.m_NumberOfPayments; }
            set { this.m_NumberOfPayments =  value > 0 ? value : 1; }
        }

        public bool DoNotSetSchedule
        {
            get { return m_DoNotSetSchedule; }
            set { m_DoNotSetSchedule = value; }
        }

        public OccurenceOptions OccurenceOption
        {
            get { return m_OccurenceOption; }
            set { m_OccurenceOption = value; }
        }

        public MontlyOptions MontlyOption
        {
            get { return m_MontlyOption; }
            set { m_MontlyOption = value; }
        }
        public WeekOptions WeekOption
        {
            get { return m_WeekOption; }
            set { m_WeekOption = value; }
        }

        public WeekdayOptions WeekdayOption
        {
            get { return m_WeekdayOption; }
            set { m_WeekdayOption = value; }
        }
        public DayOfMonthOptions DayOfMonthOption
        {
            get { return m_DayOfMonthOption; }
            set { m_DayOfMonthOption = value; }
        }

        public MonthOfYearOptions MonthOfYearOption
        {
            get { return m_MonthOfYearOption; }
            set { m_MonthOfYearOption = value; }
        }

        public DailyOptions DailyOption
        {
            get
            {
                return this.m_DailyOption;
            }
            set
            {
                this.m_DailyOption = value;
            }
        }

        public bool BillMonday
        {
            get
            {
                return this.m_BillMonday;
            }
            set
            {
                this.m_BillMonday = value;
            }
        }

        public bool BillTuesday
        {
            get
            {
                return this.m_BillTuesday;
            }
            set
            {
                this.m_BillTuesday = value;
            }
        }

        public bool BillWednesday
        {
            get
            {
                return this.m_BillWednesday;
            }
            set
            {
                this.m_BillWednesday = value;
            }
        }

        public bool BillThursday
        {
            get
            {
                return this.m_BillThursday;
            }
            set
            {
                this.m_BillThursday = value;
            }
        }

        public bool BillFriday
        {
            get
            {
                return this.m_BillFriday;
            }
            set
            {
                this.m_BillFriday = value;
            }
        }

        public bool BillSaturday
        {
            get
            {
                return this.m_BillSaturday;
            }
            set
            {
                this.m_BillSaturday = value;
            }
        }

        public bool BillSunday
        {
            get
            {
                return this.m_BillSunday;
            }
            set
            {
                this.m_BillSunday = value;
            }
        }

        //DM-4100    
        public bool SubscriptionAmtFixed
        {
            get
            {
                return this.m_SubscriptionAmtFixed;
            }
            set
            {
                this.m_SubscriptionAmtFixed = value;
            }
        }

        public string ConvertWeekOption(WeekOptions WeekOption)
        {
            string option = string.Empty;

            switch (WeekOption)
            {
                case WeekOptions.First:
                    option = "1st";
                    break;
                case WeekOptions.Second:
                    option = "2nd";
                    break;
                case WeekOptions.Third:
                    option = "3rd";
                    break;
                case WeekOptions.Fourth:
                    option = "4th";
                    break;
                case WeekOptions.Last:
                    option = "last";
                    break;
            }

            return option;
        }
        
        public string ValidateRecurringFields()
        {
            string strError = string.Empty;

            try
            {
                if (this.StartDate != null)
                {
                    if (!DataHandler.IsDate(this.StartDate))
                        strError += "Invalid Start Date. ";
                    else
                    {
                        if (Convert.ToDateTime(this.StartDate) < DateTime.Today)
                            strError += "Start Date must be today's date (before cutoff time) or greater. ";
                    }
                }
                else
                {
                    strError += "Start Date is required. ";                
                }

                if (this.IsEndDate && this.m_NumberOfPayments <= 0)
                {
                    if (!DataHandler.IsDate(this.EndDate))
                        strError += "Invalid End Date. ";
                    else
                    {
                        if (Convert.ToDateTime(this.EndDate) < DateTime.Today)
                            //strError += "End Date must be today's date or greater. ";
                            strError += "End Date must be greater than today. ";
                    }
                }

                if (this.OccurenceOption == OccurenceOptions.None)
                {
                    strError += "OccurenceOption is required. ";
                }
                else
                {
                    if (this.OccurenceOption == OccurenceOptions.Daily)
                    {
                        if(this.DailyOption == DailyOptions.WeekDays)
                        {
                            if(!(this.BillSunday
                                || this.BillMonday
                                || this.BillTuesday
                                || this.BillWednesday
                                || this.BillThursday
                                || this.BillFriday
                                || this.BillSaturday))
                            {
                                strError += "At least on week day is required for Week Day billing. ";
                            }
                        }
                        else
                        {
                            if (this.DayOfMonthOption == DayOfMonthOptions.None)
                                strError += "DayOfMonthOption is required when OccurenceOption is Daily(1). ";
                        }
                    }

                    if (this.OccurenceOption == OccurenceOptions.Monthly)
                    {
                        if (this.MontlyOption == MontlyOptions.None)
                            strError += "MonthlyOption is required when OccurenceOption is Monthly(2). ";
                    }

                    if (this.OccurenceOption == OccurenceOptions.Monthly)
                    {
                        if (this.MontlyOption == MontlyOptions.Day)
                        {
                            if (this.DayOfMonthOption == DayOfMonthOptions.None)
                                strError += "DayOfMonthOption is required when OccurenceOption is Monthly(2) and MonthlyOption is Day(1). ";
                        }
                    }

                    if (this.OccurenceOption == OccurenceOptions.Monthly)
                    {
                        if (this.MontlyOption == MontlyOptions.Day)
                        {
                            if (this.MonthOfYearOption == MonthOfYearOptions.None)
                                strError += "MonthOfYearOption is required when OccurenceOption is Monthly(2) and MonthlyOption is Day(1). ";
                        }
                    }

                    if (this.OccurenceOption == OccurenceOptions.Monthly)
                    {
                        if (this.MontlyOption == MontlyOptions.The)
                        {
                            if (this.WeekOption == WeekOptions.None)
                                strError += "WeekOption is required when OccurenceOption is Monthly(2) and MonthlyOption is The(2). ";
                        }
                    }

                    if (this.OccurenceOption == OccurenceOptions.Monthly)
                    {
                        if (this.MontlyOption == MontlyOptions.The)
                        {
                            if (this.WeekdayOption == WeekdayOptions.None)
                                strError += "WeekdayOption is required when OccurenceOption is Monthly(2) and MonthlyOption is The(2). ";
                        }
                    }

                    if (this.OccurenceOption == OccurenceOptions.Monthly)
                    {
                        if (this.MontlyOption == MontlyOptions.The)
                        {
                            if (this.MonthOfYearOption == MonthOfYearOptions.None)
                                strError += "MonthOfYearOption is required when OccurenceOption is Monthly(2) and MonthlyOption is The(2). ";
                        }
                    }
                }                

                this.m_Message = strError;

                return strError;
                
            }
            catch (Exception exc)
            {
                return exc.Message;
            }
        }

        public TimeSpan CCRecurringCutoffTime
        {           
            get
            {                
                string[] ts = ConfigurationManager.AppSettings.Get("CCRecurringCutOffTime").Split(':');             
                return new TimeSpan(Int32.Parse(ts[0]), Int32.Parse(ts[1]), Int32.Parse(ts[2]));
            }
        }

        public bool SetSchedulePayment()
        {
            bool perform = false;

            if (m_DoNotSetSchedule) //Mark Nguyen *** Do Not Remove ***
                return true;

            // this field is only used when the overloaded function SetSchedulePayment(int x) is called
            this.m_NumberOfPayments = 0; 
            
            if (this.ValidateRecurringFields() == string.Empty)
            {
                DateTime StartDate = DateTime.Now;

                //DateTime transSchedule = DateTime.Now.Date.Add(Constants.SCHEDULERUNTIME);
                DateTime transSchedule = DateTime.Now.Date.Add(this.CCRecurringCutoffTime);

                switch (this.m_OccurenceOption)
                {
                    case OccurenceOptions.Daily:

                        if (this.DailyOption == DailyOptions.WeekDays)
                        {
                            StartDate = Convert.ToDateTime(this.m_StartDate);

                            BillingCycles cycle;

                            if (this.NumOfInstallments > 0)
                            {
                                cycle = BillingCycles.Fixed;
                            }
                            else
                            {
                                cycle = BillingCycles.EndDate;
                            }

                            DateTime endDate = DateTime.Parse(this.EndDate);
                            //get the next scheduled day
                            if (StartDate <= endDate)
                            this.m_ScheduleDate = this.FormatDate(Schedule.GetNextScheduledWeekDay(StartDate, this, cycle).Date.Add(transSchedule.TimeOfDay));

                            perform = true;
                        }
                        else
                        {
                            StartDate = Convert.ToDateTime(this.m_StartDate);

                            if (StartDate.Date == DateTime.Now.Date && DateTime.Now.TimeOfDay > transSchedule.TimeOfDay)
                            {
                                this.m_Message = "StartDate must be today's date (before cutoff time) or greater. ";
                                this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;
                            }
                            else
                            {

                                this.m_ScheduleDate = this.FormatDate(StartDate.Date.Add(transSchedule.TimeOfDay));
                                //this.m_StartDate = Convert.ToDateTime(this.m_StartDate).ToString();

                                perform = true;
                            }

                        }

                        break;

                    case OccurenceOptions.Monthly:

                        //1 - Option 1 (Day) or 2 - for option 2(The) 

                        #region " Monthly "

                        switch (this.m_MontlyOption)
                        {
                            case MontlyOptions.Day:

                                //// monthly: day - "Day XX of every YY month(s)."

                                DateTime sd = Convert.ToDateTime(this.m_StartDate);

                                try
                                {
                                    StartDate = new DateTime(sd.Year, sd.Month, (int)this.m_DayOfMonthOption);
                                }
                                catch (ArgumentOutOfRangeException aoe)
                                {
                                    // retrieve the last day of the scheduled month and set
                                    // that date as the scheduled date.
                                    DateTime d = new DateTime(sd.Year, sd.Month + 1, 1);
                                    StartDate = d.AddDays(-1);
                                }                          
      

                                if (StartDate.Date < DateTime.Now.Date)
                                {                                    
                                    this.m_Message = "StartDate must be greater than DayOfMonthOption. ";
                                    this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;                            
                                }
                                else if (sd.Date > StartDate.Date)
                                {
                                    this.m_Message = "StartDate must be before the ScheduleDate. ";
                                    this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;
                                }
                                else
                                {
                                    if (sd.Date == DateTime.Now.Date && DateTime.Now.TimeOfDay > transSchedule.TimeOfDay)
                                    {
                                        this.m_Message = "StartDate must be today's date (before cutoff time) or greater. ";
                                        this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;
                                    }
                                    else
                                    {
                                        this.m_ScheduleDate = this.FormatDate(StartDate.Date.Add(transSchedule.TimeOfDay));
                                        //this.m_StartDate = Convert.ToDateTime(this.m_StartDate).ToString();

                                        perform = true;
                                    }
                                }

                                break;

                            case MontlyOptions.The:

                                StartDate = this.SetMonthlyTheOption();

                                //// the problem with SetMonthlyTheOption() is that it can potentially return a date in the past.
                                //// the fix: execute it again with the next month.
                                //if (CommonUtility.Util.IsValidDateTime(this.m_StartDate))
                                //{
                                //    DateTime dtTemp = DateTime.Parse(this.m_StartDate);

                                //    // the calculated start date is earlier than the supplied start date.
                                //    if (StartDate < dtTemp)
                                //    {
                                //        dtTemp = dtTemp.AddMonths(1);
                                //        StartDate = this.SetMonthlyTheOption(dtTemp.ToShortDateString(), this.m_WeekdayOption, this.m_WeekOption);
                                //    }
                                //}

                                if (StartDate.Date == DateTime.Now.Date && DateTime.Now.TimeOfDay > transSchedule.TimeOfDay)
                                {
                                    this.m_Message = "StartDate must be today's date (before cutoff time) or greater. ";
                                    this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;
                                }
                                else
                                {                                    
                                    if (StartDate.Date < DateTime.Now.Date)
                                    {
                                        this.m_Message = "The StartDate has already passed. ";
                                        this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;
                                    }
                                    else
                                    {
                                        this.m_ScheduleDate = this.FormatDate(StartDate.Date.Add(transSchedule.TimeOfDay));
                                        //this.m_StartDate = Convert.ToDateTime(this.m_StartDate).ToString();
                                        
                                        perform = true;
                                    }
                                }                                                                

                                break;

                            default:

                                break;
                        }

                        #endregion
                        
                        break;

                    default:
                        this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;
                        break;
                }
            }
            else
            {
                this.m_StatusID = Constants.RESULT_INVALID_TRANSACTION;
                //this.m_Message = result;
            }
            
            return perform;
        }

        public bool SetSchedulePayment(int x)
        {
            if (m_DoNotSetSchedule) //Mark Nguyen *** Do Not Remove ***
                return true;

            this.m_NumberOfPayments = x;

            bool perform = this.SetSchedulePayment();

            if (perform && this.IsEndDate)
            {                
                // save the next schedule date because we
                // need the m_ScheduleDate variable to retrieve the enddate
                string nextScheduleDateClone = this.m_ScheduleDate;

                for (int i = 1; i < this.m_NumberOfPayments; i++)  // i = 1 because initial m_ScheduleDate counts as 1
                    this.m_ScheduleDate = this.GetNextSchedulePayment().ToString();

                this.m_EndDate = this.m_ScheduleDate;

                // need to set back the m_ScheduleDate to the original
                // schedule date because this m_ScheduleDate needs to be 
                // updated in the database.
                this.m_ScheduleDate = nextScheduleDateClone;
            }

            return perform;
        }

        #region " GetNextSchedulePayment() "

        public DateTime GetNextSchedulePayment()
        {
            // Set the next scheduled date for this recurring payment.

            DateTime ScheduleDate = DataHandler.IsDate(this.m_ScheduleDate) ? Convert.ToDateTime(this.m_ScheduleDate) : DateTime.MinValue;

            try
            {                
                string NewScheduleDate = string.Empty;

                if (ScheduleDate != DateTime.MinValue)
                {
                    switch (this.m_OccurenceOption)
                    {
                        case OccurenceOptions.Daily:

                            ScheduleDate = ScheduleDate.AddDays((int)this.m_DayOfMonthOption);

                            break;

                        case OccurenceOptions.Monthly:

                            // debug only!
                            //this.m_DayOfMonthOption = DayOfMonthOptions.ThirtyOne;
                            //this.m_MonthOfYearOption = MonthOfYearOptions.One;

                            switch (this.m_MontlyOption)
                            {
                                case MontlyOptions.Day:  // Day x of y months

                                    ScheduleDate = ScheduleDate.AddMonths((int)this.m_MonthOfYearOption);

                                    // this is for days like this: day 31 of every x months
                                    NewScheduleDate = ScheduleDate.Month.ToString() + "/" + (int)this.m_DayOfMonthOption + "/" + ScheduleDate.Year.ToString();

                                    if (DataHandler.IsDate(NewScheduleDate))
                                        ScheduleDate = Convert.ToDateTime(NewScheduleDate).Add(this.CCRecurringCutoffTime);
                                    else
                                    {
                                        NewScheduleDate = ScheduleDate.Month.ToString() + "/1/" + ScheduleDate.Year.ToString();
                                        ScheduleDate = Convert.ToDateTime(NewScheduleDate).AddMonths(1).AddDays(-1).Add(this.CCRecurringCutoffTime); // gets last day of month.                                
                                    }

                                    break;

                                case MontlyOptions.The: //The x week y weekday of every z month

                                    ScheduleDate = ScheduleDate.AddMonths((int)this.m_MonthOfYearOption);

                                    int month = ScheduleDate.Month;
                                    int year = ScheduleDate.Year;

                                    //Select 1 day of the next schedule month & year
                                    //ScheduleDate = new DateTime(ScheduleDate.Year, ScheduleDate.Month, 1);

                                    string startdate = this.m_StartDate;

                                    this.m_StartDate = new DateTime(ScheduleDate.Year, ScheduleDate.Month, 1).ToString();

                                    ScheduleDate = this.SetMonthlyTheOption().Add(this.CCRecurringCutoffTime);

                                    this.m_StartDate = startdate;

                                    break;
                            }

                            break;
                    }

                }
            }
            catch
            {
                ScheduleDate = DateTime.MinValue;
            }

            return ScheduleDate;
        }
        
        #endregion

        public DateTime SetMonthlyTheOption()
        {
            DateTime sdBuffer = Convert.ToDateTime(this.m_StartDate);

            DateTime StartDate = new DateTime(sdBuffer.Year, sdBuffer.Month, 1); // assumption

            DateTime currentDate = StartDate;

            for (int day = 0; day < 7; day++)
            {
                currentDate = StartDate.AddDays(day);

                if (currentDate.DayOfWeek.ToString().Equals(this.m_WeekdayOption.ToString()))
                {
                    for (int aday = 1; aday < (int)this.m_WeekOption; aday++)                    
                        currentDate = currentDate.AddDays(7);                    

                    if (currentDate.Month != StartDate.Month)
                        currentDate = currentDate.AddDays(-7);

                    break;
                }
            }

            //this.m_ScheduleDate = currentDate.Date.ToString();

            return currentDate;
        }

        public DateTime SetMonthlyTheOption(string startDate, WeekdayOptions weekdayOptions, WeekOptions weekOptions)
        {
            DateTime sdBuffer = Convert.ToDateTime(startDate);

            DateTime StartDate = new DateTime(sdBuffer.Year, sdBuffer.Month, 1); // assumption

            DateTime currentDate = StartDate;

            for (int day = 0; day < 7; day++)
            {
                currentDate = StartDate.AddDays(day);

                if (currentDate.DayOfWeek.ToString().Equals(weekdayOptions.ToString()))
                {
                    for (int aday = 1; aday < (int)weekOptions; aday++)                    
                        currentDate = currentDate.AddDays(7);                    

                    if (currentDate.Month != StartDate.Month)
                        currentDate = currentDate.AddDays(-7);

                    break;
                }
            }

            //this.m_ScheduleDate = currentDate.Date.ToString();

            return currentDate;
        }

        public static int IntSafe(string value, int min, int max)
        {
            try
            {
                int x = Int32.Parse(value);

                if (x >= min && x <= max)
                    return x;

                return 0;
            }
            catch
            {
                return 0;
            }
        }


        public static DateTime GetNextScheduledWeekDay(DateTime dtStart, Schedule s, BillingCycles cycle)
        {
            if (s.BillSunday
                || s.BillMonday
                || s.BillTuesday
                || s.BillWednesday
                || s.BillThursday
                || s.BillFriday
                || s.BillSaturday)
            {
                if (cycle == BillingCycles.Fixed)
                {
                    while (true)
                    {
                        switch (dtStart.DayOfWeek)
                        {
                            case DayOfWeek.Sunday:

                                if (s.BillSunday)
                                    return dtStart;
                                break;

                            case DayOfWeek.Monday:

                                if (s.BillMonday)
                                    return dtStart;
                                break;

                            case DayOfWeek.Tuesday:

                                if (s.BillTuesday)
                                    return dtStart;
                                break;

                            case DayOfWeek.Wednesday:

                                if (s.BillWednesday)
                                    return dtStart;
                                break;

                            case DayOfWeek.Thursday:

                                if (s.BillThursday)
                                    return dtStart;
                                break;

                            case DayOfWeek.Friday:

                                if (s.BillFriday)
                                    return dtStart;
                                break;

                            case DayOfWeek.Saturday:

                                if (s.BillSaturday)
                                    return dtStart;
                                break;
                        }

                        dtStart = dtStart.AddDays(1.0);
                    }
                }
                else
                {
                    //we need to strip out the time of the start and end date since time plays no role
                    //in determining the run of a recurring rule or scheduling of the next run. only
                    //the date matters
                    DateTime start = new DateTime(dtStart.Year, dtStart.Month, dtStart.Day);

                    //i know this looks strange but EndDate is a string and I can;t trust that the format of
                    //the end date string will be consistent so i'm leaving it up to DateTime.Parse to just handle
                    //all the different formats and parse the correct date for me. once I have that I'll set
                    //the year, month and day to get the end date thus effectively removing time from the date
                    DateTime end = DateTime.Parse(s.EndDate);
                    end = new DateTime(end.Year, end.Month, end.Day);

                    while (start.CompareTo(end) != 1)
                    {
                        switch (start.DayOfWeek)
                        {
                            case DayOfWeek.Sunday:

                                if (s.BillSunday)
                                    return start;
                                break;

                            case DayOfWeek.Monday:

                                if (s.BillMonday)
                                    return start;
                                break;

                            case DayOfWeek.Tuesday:

                                if (s.BillTuesday)
                                    return start;
                                break;

                            case DayOfWeek.Wednesday:

                                if (s.BillWednesday)
                                    return start;
                                break;

                            case DayOfWeek.Thursday:

                                if (s.BillThursday)
                                    return start;
                                break;

                            case DayOfWeek.Friday:

                                if (s.BillFriday)
                                    return start;
                                break;

                            case DayOfWeek.Saturday:

                                if (s.BillSaturday)
                                    return start;
                                break;
                        }

                        start = start.AddDays(1.0);
                    }

                    throw new Exception("Daily Day cannot exceed end date.");
                }
            }
            else
            {
                //throw an angry exception!
                throw new Exception("No Week Day selected.");
            }
        }

        private string FormatDate(DateTime date)
        {
            return date.ToString("MM/dd/yyyy HH:mm:ss");
        }

        
    }
}
