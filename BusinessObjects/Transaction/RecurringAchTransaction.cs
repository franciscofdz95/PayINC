using System;
using System.Data;
using System.Configuration;

/// <summary>
/// Summary description for RecurringAchTransaction
/// </summary>
namespace PaymentXP.BusinessObjects
{
    public class RecurringAchTransaction : AchTransaction
    {

        //Schedule Ach recurring options
        private string m_StartDate;
        private string m_EndDate;
        private bool m_IsEndDate;
        private bool m_IsEnabled;
        private string m_ScheduleDate;
        private string m_ScheduleDescription;
        private OccurenceOptions m_OccurenceOption;
        private MontlyOptions m_MontlyOption;
        private WeekOptions m_WeekOption;
        private WeekdayOptions m_WeekdayOption;
        private DayOfMonthOptions m_DayOfMonthOption;
        private MonthOfYearOptions m_MonthOfYearOption;

        public RecurringAchTransaction()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public RecurringAchTransaction(string merchantID, string merchantkey, string referencenumber,
            Decimal amount, string routingnumber, string accountnumber, string accountname,
            BankAccountType bankaccounttype, TransactionType transtype, string startdate, string enddate,
            CheckType checktype, string description, OccurenceOptions OccurenceOption,
            MontlyOptions MontlyOption, WeekOptions WeekOption, WeekdayOptions WeekdayOption,
            MonthOfYearOptions MonthOfYearOption, DayOfMonthOptions DayOfMonthOption)
            : base(merchantID, merchantkey, referencenumber,
            amount, routingnumber, accountnumber,
            accountname, bankaccounttype, transtype, string.Empty,
            checktype, description, string.Empty)
        {
            m_StartDate = DataHandler.ParseMMDDYYDate(startdate);
            m_EndDate = DataHandler.ParseMMDDYYDate(enddate);

            if (EndDate == string.Empty)
                m_IsEndDate = false;

            m_OccurenceOption = OccurenceOption;
            m_MontlyOption = MontlyOption;
            m_WeekOption = WeekOption;
            m_WeekdayOption = WeekdayOption;
            m_DayOfMonthOption = DayOfMonthOption;
            m_MonthOfYearOption = MonthOfYearOption;

            //if (m_OccurenceOption == OccurenceOptions.Daily)
            //{
            //    m_ScheduleDescription = "Every " + Convert.ToInt16(DayOfMonthOption).ToString() + " day(s). ";
            //}
            //else
            //{
            //    if (MontlyOption == MontlyOptions.Day)
            //        m_ScheduleDescription = "Day " + Convert.ToInt16(DayOfMonthOption).ToString() + " of every " + Convert.ToInt16(MonthOfYearOption).ToString() + " month(s). ";
            //    else
            //        m_ScheduleDescription = "The " + ConvertWeekOption(WeekOption).ToString() + " " + WeekdayOption + " of every " + Convert.ToInt16(MonthOfYearOption).ToString() + " month(s). ";
            //}

            TransactionResponse.ScheduleDescription = m_ScheduleDescription;

        }


        public string StartDate
        {
            get { return m_StartDate; }
            set { m_StartDate = value; }
        }

        public string EndDate
        {
            get { return m_EndDate; }
            set { m_EndDate = value; }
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
                    m_ScheduleDescription = "Every " + Convert.ToInt16(DayOfMonthOption).ToString() + " day(s). ";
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

        public override bool Validate()
        {
            bool perform = false;
            perform = this.ValidateRequiredFields();

            if (perform)
                perform = this.ValidateRecurringFields();


            return perform;

        }

        protected bool ValidateRecurringFields()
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
                            strError += "Start date must be today's date or greater. ";
                    }

                }

                if (this.IsEndDate)
                {
                    if (!DataHandler.IsDate(this.EndDate))
                        strError += "Invalid End Date. ";
                    else
                    {
                        if (Convert.ToDateTime(this.EndDate) < DateTime.Today)
                            strError += "End date must be today's date or greater. ";
                    }
                }

                if (this.OccurenceOption == OccurenceOptions.Daily)
                {
                    if (this.DayOfMonthOption == DayOfMonthOptions.None)
                        strError += "DayOfMonthOption is required when OccurenceOptions is Daily(1). ";
                }

                if (this.OccurenceOption == OccurenceOptions.Monthly)
                {
                    if (this.MontlyOption == MontlyOptions.None)
                        strError += "MontlyOption is required when OccurenceOptions is Monthly(2). ";
                }

                if (this.OccurenceOption == OccurenceOptions.Monthly)
                {
                    if (this.MontlyOption == MontlyOptions.Day)
                    {
                        if (this.DayOfMonthOption == DayOfMonthOptions.None)
                            strError += "DayOfMonthOption is required when OccurenceOptions is Monthly(2) and MontlyOption is Day(1). ";
                    }
                }

                if (this.OccurenceOption == OccurenceOptions.Monthly)
                {
                    if (this.MontlyOption == MontlyOptions.Day)
                    {
                        if (this.MonthOfYearOption == MonthOfYearOptions.None)
                            strError += "MonthOfYearOption is required when OccurenceOptions is Monthly(2) and MontlyOption is Day(1). ";
                    }
                }

                if (this.OccurenceOption == OccurenceOptions.Monthly)
                {
                    if (this.MontlyOption == MontlyOptions.The)
                    {
                        if (this.WeekOption == WeekOptions.None)
                            strError += "WeekOption is required when OccurenceOptions is Monthly(2) and MontlyOption is THE(2). ";
                    }
                }

                if (this.OccurenceOption == OccurenceOptions.Monthly)
                {
                    if (this.MontlyOption == MontlyOptions.The)
                    {
                        if (this.WeekdayOption == WeekdayOptions.None)
                            strError += "WeekdayOption is required when OccurenceOptions is Monthly(2) and MontlyOption is THE(2). ";
                    }
                }

                if (this.OccurenceOption == OccurenceOptions.Monthly)
                {
                    if (this.MontlyOption == MontlyOptions.The)
                    {
                        if (this.MonthOfYearOption == MonthOfYearOptions.None)
                            strError += "MonthOfYearOption is required when OccurenceOptions is Monthly(2) and MontlyOption is THE(2). ";
                    }
                }


                if (strError != string.Empty)
                {
                    TransactionResponse.Success = 0;
                    TransactionResponse.Message = strError;
                    return false;
                }
                else
                    return true;
            }
            catch (Exception exc)
            {
                throw exc;
                return false;
            }
        }

    }
}