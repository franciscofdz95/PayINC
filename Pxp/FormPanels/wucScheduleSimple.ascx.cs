using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;

namespace pxp.FormPanels
{
    public partial class wucScheduleSimple : System.Web.UI.UserControl
    {
        private const string CSS_SLIDER_ON = "fxpslideron";
        private const string CSS_SLIDER_OFF = "fxpslideroff";

        public bool IsNew
        {
            get
            {
                if (ViewState["IsNew"] == null)
                    return false;
                else
                    return (bool)ViewState["IsNew"];
            }
            set { ViewState["IsNew"] = value; }
        }

        public void FormNew()
        {
            // forces the page to setup defaults based off an empty schedule.
            this.SetScheduleObj(null);
        }

        public Schedule ScheduleObj
        {
            get
            {

                if (ViewState["pxp.FormPanels.ScheduleObj"] == null)
                {
                    return null;
                }
                else
                {
                    return (Schedule)ViewState["pxp.FormPanels.ScheduleObj"];
                }


            }
            set { ViewState["pxp.FormPanels.ScheduleObj"] = value; }
        }

        public void SetScheduleObj(Schedule sch)
        {

            if (sch != null)
            {
                // used when we want to populate the web controls with values from our schedule object.

                if (sch.OccurenceOption == OccurenceOptions.Daily)
                {
                    rblOccuranceOption.SelectedValue = "Daily";
                    this.HandlePanelOccurance(OccurenceOptions.Daily);

                    if (sch.DailyOption == DailyOptions.WeekDays)
                    {
                        DailyDisplayAdvanced.Visible = true;
                        DailyDisplaySimple.Visible = false;
                        
                        rdoDaySelect.Checked = true;

                        this.chkDailyDaySelect.Items.FindByValue("MON").Selected = sch.BillMonday;
                        this.chkDailyDaySelect.Items.FindByValue("TUE").Selected = sch.BillTuesday;
                        this.chkDailyDaySelect.Items.FindByValue("WED").Selected = sch.BillWednesday;
                        this.chkDailyDaySelect.Items.FindByValue("THU").Selected = sch.BillThursday;
                        this.chkDailyDaySelect.Items.FindByValue("FRI").Selected = sch.BillFriday;
                        this.chkDailyDaySelect.Items.FindByValue("SAT").Selected = sch.BillSaturday;
                        this.chkDailyDaySelect.Items.FindByValue("SUN").Selected = sch.BillSunday;
                    }
                    else
                    {
                        ddlDaily_DaysBetween.SelectedValue = Convert.ToString((int)sch.DayOfMonthOption);
                    }
                }
                else
                {
                    rblOccuranceOption.SelectedValue = "Monthly";
                    this.HandlePanelOccurance(OccurenceOptions.Monthly);

                    if (sch.MontlyOption == MontlyOptions.Day)
                    {

                        if (sch.MonthOfYearOption == MonthOfYearOptions.One || sch.MonthOfYearOption == MonthOfYearOptions.None)
                        {
                            MonthlyDisplaySimple.Visible = true;
                            MonthlyDisplayAdvanced.Visible = false;

                        }
                        else
                        {
                            MonthlyDisplaySimple.Visible = false;
                            MonthlyDisplayAdvanced.Visible = true;

                            cboMontylyDay.SelectedValue = Convert.ToString((int)sch.DayOfMonthOption);
                            cboMontylyMonth.SelectedValue = Convert.ToString((int)sch.MonthOfYearOption);
                        }

                        rdOptMonthDay.Checked = true;
                        rdOptMonthlyWeekDay.Checked = false;

                        ddlMonthly_MonthsBetween.SelectedValue = Convert.ToString((int)sch.DayOfMonthOption);
                    }
                    else if (sch.MontlyOption == MontlyOptions.The)
                    {
                        MonthlyDisplaySimple.Visible = false;
                        MonthlyDisplayAdvanced.Visible = true;

                        rdOptMonthDay.Checked = false;
                        rdOptMonthlyWeekDay.Checked = true;

                        cboMonthlyWeekDay.SelectedValue = Convert.ToString((int)sch.WeekOption);
                        cboMonthlyWeek.SelectedValue = Convert.ToString((int)sch.WeekdayOption);
                        cboMontlyMonthDay.SelectedValue = Convert.ToString((int)sch.MonthOfYearOption);
                    }
                }


                DateTime dtTemp = DateTime.Parse(sch.StartDate);
                dtTemp = new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0); // force the time to zero's

                tbStartDate.Text = dtTemp.ToShortDateString();

                if (!string.IsNullOrWhiteSpace(sch.EndDate) && CommonUtility.Util.IsValidDateTime(sch.EndDate))
                {
                    if (CommonUtility.Util.if_i(sch.NumOfInstallments, 0) > 0)
                    {
                        rblBillingCycles.SelectedValue = "Fixed";
                        tbInstallments_Count.Text = sch.NumOfInstallments.ToString();
                        this.HandlePanelBillingCycles(BillingCycles.Fixed);
                    }
                    else
                    {
                        rblBillingCycles.SelectedValue = "EndDate";
                        this.HandlePanelBillingCycles(BillingCycles.EndDate);
                    }
                }
                else
                {
                    rblBillingCycles.SelectedValue = "Auto";
                    this.HandlePanelBillingCycles(BillingCycles.Auto);
                }

                DateTime dtTempEnd;
                if (DateTime.TryParse(sch.EndDate, out dtTempEnd))
                {
                    tbEndDate.Text = dtTempEnd.ToShortDateString();
                }
                else
                {
                    tbEndDate.Text = "";
                }

                SubscriptionAmtFixed.Checked = sch.SubscriptionAmtFixed;

                FormHandler.SetControlEditMode(pnlRPEnable, sch.IsEnabled);

                this.lnkBtnEnable.CommandArgument = sch.IsEnabled.ToString();
                this.lnkBtnEnable.CssClass = sch.IsEnabled ? CSS_SLIDER_ON : CSS_SLIDER_OFF;

            }
            else
            {
                // used when no object is passed in, and we want default settings to appear. typical on "New" rules.

                // set defaults:
                this.lnkBtnEnable.CssClass = CSS_SLIDER_ON;
                this.lnkBtnEnable.CommandArgument = "True";

                this.HandlePanelOccurance(OccurenceOptions.Monthly);

                tbStartDate.Text = DateTime.Now.AddDays(1).ToShortDateString();

                tbEndDate.Text = DateTime.Now.AddYears(5).ToShortDateString();

                rblBillingCycles.SelectedValue = "Auto";

                this.HandlePanelBillingCycles(BillingCycles.Auto);

                // make sure the start date is set correctly.
                this.ddlMonthly_MonthsBetween_SelectedIndexChanged(null, null);

                SubscriptionAmtFixed.Checked = false;

            }

            this.ScheduleObj = sch;
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void HandlePanelBillingCycles(BillingCycles bc)
        {
            pnlRPEndDate.Visible = false;
            pnlRPInstallments.Visible = false;

            rblBillingCycles.SelectedValue = bc.ToString();

            switch (bc)
            {
                case BillingCycles.Fixed:
                    pnlRPInstallments.Visible = true;

                    break;

                case BillingCycles.EndDate:
                    pnlRPEndDate.Visible = true;
                    break;

                case BillingCycles.Auto:

                    break;

                default:

                    break;
            }
        }

        private void HandlePanelOccurance(OccurenceOptions oo)
        {
            pnlRPMonthly.Visible = false;
            pnlRPDaily.Visible = false;

            rblOccuranceOption.SelectedValue = oo.ToString();

            switch (oo)
            {
                case OccurenceOptions.Daily:
                    pnlRPDaily.Visible = true;
                    rblOccuranceOption.SelectedValue = "Daily";
                    break;

                default: // monthly
                    pnlRPMonthly.Visible = true;
                    rblOccuranceOption.SelectedValue = "Monthly";
                    break;
            }

        }

        protected void rblEnable_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioButtonList rbl = (RadioButtonList)sender;
            //pnlRPEnable.Visible = CommonUtility.Util.if_b(rbl.SelectedValue, false);
            FormHandler.SetControlEditMode(pnlRPEnable, CommonUtility.Util.if_b(rbl.SelectedValue, false));

            pnlList.Visible = CommonUtility.Util.if_b(rbl.SelectedValue, false);
        }

        protected void lnkBtnEnable_Click(object sender, EventArgs e)
        {
            LinkButton lnkBtn = (LinkButton)sender;

            lnkBtn.CommandArgument = (!CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)).ToString();
            lnkBtn.CssClass = (CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)) ? CSS_SLIDER_ON : CSS_SLIDER_OFF;

            FormHandler.SetControlEditMode(pnlRPEnable, CommonUtility.Util.if_b(lnkBtn.CommandArgument, false));
            pnlList.Visible = CommonUtility.Util.if_b(lnkBtn.CommandArgument, false);
        }

        protected void rblBillingCycles_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioButtonList rbl = (RadioButtonList)sender;
            BillingCycles bc = (BillingCycles)Enum.Parse(typeof(BillingCycles), rbl.SelectedValue);
            this.HandlePanelBillingCycles(bc);
        }

        protected void rblOccuranceOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioButtonList rbl = (RadioButtonList)sender;
            pnlRPDaily.Visible = false;
            pnlRPMonthly.Visible = false;

            OccurenceOptions oo = (OccurenceOptions)Enum.Parse(typeof(OccurenceOptions), rbl.SelectedValue);

            switch (oo)
            {
                case OccurenceOptions.Daily:
                    pnlRPDaily.Visible = true;
                    break;

                case OccurenceOptions.Monthly:
                    pnlRPMonthly.Visible = true;
                    break;

                default:
                    break;
            }

        }

        protected void pnlRPPreRender(object sender, EventArgs e)
        {
            blList.Items.Clear();

            try
            {

                Schedule s = this.GetScheduleFromPage();

                //pnlList.Visible = CommonUtility.Util.if_b(rblEnable.SelectedValue, false);
                pnlList.Visible = CommonUtility.Util.if_b(this.lnkBtnEnable.CommandArgument, false);

                if (pnlList.Visible)
                {
                    List<string> li = this.GetRecurringBillingDates(s);

                    if (li != null && li.Count > 0)
                    {
                        foreach (string str in li)
                        {
                            blList.Items.Add(new ListItem(str));
                        }
                    }
                    else
                    {
                        pnlList.Visible = false;
                    }
                }

            }
            catch (Exception ex)
            {
                string s = ex.Message;
                pnlList.Visible = false;
            }
        }

        public Schedule GetScheduleFromPage()
        {
            // NOTE: DO SOME VALIDATION FIRST!!!!!!

            Schedule s = new Schedule();

            DateTime dtTemp;

            //s.IsEnabled = CommonUtility.Util.if_b(rblEnable.SelectedValue, false);
            s.IsEnabled = CommonUtility.Util.if_b(this.lnkBtnEnable.CommandArgument, false);

            OccurenceOptions oo = (OccurenceOptions)Enum.Parse(typeof(OccurenceOptions), rblOccuranceOption.SelectedValue);

            BillingCycles bc = (BillingCycles)Enum.Parse(typeof(BillingCycles), rblBillingCycles.SelectedValue);

            int daily_daysbetween = CommonUtility.Util.if_i(ddlDaily_DaysBetween.SelectedValue, 0);
            int monthly_monthsbetween = CommonUtility.Util.if_i(ddlMonthly_MonthsBetween.SelectedValue, 0);

            int installment_counts = CommonUtility.Util.if_i(tbInstallments_Count.Text, 0);

            s.StartDate = DateTime.Parse(tbStartDate.Text).ToShortDateString();


            switch (oo)
            {
                case OccurenceOptions.Daily:

                    s.OccurenceOption = OccurenceOptions.Daily;
                    
                      if (this.DailyDisplaySimple.Visible)
                    {
                        s.DailyOption = DailyOptions.DaysApart;
                        s.DayOfMonthOption = (DayOfMonthOptions)Convert.ToInt32(ddlDaily_DaysBetween.SelectedValue);
                    }
                    else
                    {
                        if(this.rdoDaysApart.Checked)
                        {
                            s.DailyOption = DailyOptions.DaysApart;
                            s.DayOfMonthOption = (DayOfMonthOptions)Convert.ToInt32(ddlDailyDaysApart.SelectedValue);
                        }
                        else
                        {
                            s.DailyOption = DailyOptions.WeekDays;
                            s.BillMonday = this.chkDailyDaySelect.Items.FindByValue("MON").Selected;
                            s.BillTuesday = this.chkDailyDaySelect.Items.FindByValue("TUE").Selected;
                            s.BillWednesday = this.chkDailyDaySelect.Items.FindByValue("WED").Selected;
                            s.BillThursday = this.chkDailyDaySelect.Items.FindByValue("THU").Selected;
                            s.BillFriday = this.chkDailyDaySelect.Items.FindByValue("FRI").Selected;
                            s.BillSaturday = this.chkDailyDaySelect.Items.FindByValue("SAT").Selected;
                            s.BillSunday = this.chkDailyDaySelect.Items.FindByValue("SUN").Selected;
                        }
                    }

                    break;

                case OccurenceOptions.Monthly:

                    s.OccurenceOption = OccurenceOptions.Monthly;

                    if (MonthlyDisplaySimple.Visible)
                    {
                        // simple option
                        s.MontlyOption = MontlyOptions.Day;
                        s.DayOfMonthOption = (DayOfMonthOptions)monthly_monthsbetween;
                        s.MonthOfYearOption = (MonthOfYearOptions)1;
                    }
                    else
                    {
                        // advanced option
                        if (rdOptMonthDay.Checked)
                        {
                            s.MontlyOption = MontlyOptions.Day;
                            s.DayOfMonthOption = (DayOfMonthOptions)Convert.ToInt32(cboMontylyDay.SelectedItem.Value);
                            s.MonthOfYearOption = (MonthOfYearOptions)Convert.ToInt32(cboMontylyMonth.SelectedItem.Value);

                        }
                        else
                        {
                            s.MontlyOption = MontlyOptions.The;
                            s.WeekOption = (WeekOptions)Convert.ToInt32(cboMonthlyWeekDay.SelectedItem.Value);
                            s.WeekdayOption = (WeekdayOptions)Convert.ToInt32(cboMonthlyWeek.SelectedItem.Value);
                            s.MonthOfYearOption = (MonthOfYearOptions)Convert.ToInt32(cboMontlyMonthDay.SelectedItem.Value);
                        }
                    }

                    break;

            }

            if (bc == BillingCycles.Auto)
            {
                s.IsEndDate = false;
                s.EndDate = "";
            }
            else if (bc == BillingCycles.EndDate)
            {
                s.IsEndDate = true;

                dtTemp = DateTime.Parse(tbEndDate.Text.Trim());
                dtTemp = new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0); // force the time to zero's

                s.EndDate = dtTemp.ToShortDateString();
            }
            else if (bc == BillingCycles.Fixed)
            {
                s.IsEndDate = true;

                s.NumOfInstallments = installment_counts;

                s.EndDate = this.CalculateEndDate(s).ToShortDateString();
            }

            s.SubscriptionAmtFixed = CommonUtility.Util.if_b(this.SubscriptionAmtFixed.Checked, false);

            return s;
        }

        private string GetNicePaymentLine(DateTime dt)
        {
            //return string.Format("{0} - ${1:F2}", dt.ToShortDateString(), this.RecurringAmount);
            return string.Format("{0}", dt.ToShortDateString());
        }

        /// <summary>
        /// returns a full list of all dates this payment will execute on.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="max_count"></param>
        /// <returns></returns>
        private List<DateTime> GetRecurringBillingDatesAll(Schedule s)
        {
            List<DateTime> li = new List<DateTime>();

            // hard stop at 10000 entries.
            int max_count = 10000;

            if (s.NumOfInstallments > 0)
            {
                max_count = s.NumOfInstallments;
            }


            int count = 1;

            DateTime dtTemp = DateTime.Parse(s.StartDate);
            DateTime dtS = new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0); // force the time to zero's

            // this is our date pointer.
            DateTime dtP = dtS;

            // if we don't have an end date, then we set the end date to the MaxValue;
            if (DateTime.TryParse(s.EndDate, out dtTemp))
            {
                dtTemp = DateTime.Parse(s.EndDate);
            }
            else
            {
                dtTemp = DateTime.MaxValue;
            }

            DateTime dtE = (s.IsEndDate) ? new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0) : DateTime.MaxValue; // force the time to zero's

            int every_x_months = (int)s.MonthOfYearOption;

            if (dtP > dtE)
            {
                // startdate after enddate, this can't happen
                return li;
            }

            try
            {
                do
                {
                    // get next date
                    if (s.OccurenceOption == OccurenceOptions.Daily)
                    {
                        if (s.DailyOption == DailyOptions.DaysApart)
                        {
                            // write to list first before caluclating next day.
                            li.Add(dtP);
                            dtP = dtP.AddDays(Convert.ToInt32(s.DayOfMonthOption));
                        }
                        else
                        {
                            BillingCycles bc = (BillingCycles)Enum.Parse(typeof(BillingCycles), rblBillingCycles.SelectedValue);
                            dtP = Schedule.GetNextScheduledWeekDay(dtP, s, bc);
                            li.Add(dtP);
                            dtP = dtP.AddDays(1.0);
                        }
                    }
                    else if (s.OccurenceOption == OccurenceOptions.Monthly)
                    {
                        if (s.MontlyOption == MontlyOptions.Day)
                        {
                            dtP = this.SetMonthlyDayOption(dtP, (int)s.DayOfMonthOption);
                        }
                        else if (s.MontlyOption == MontlyOptions.The)
                        {
                            DateTime orig_start = dtP;

                            dtP = this.SetMonthlyTheOption(dtP, (int)s.WeekdayOption, (int)s.WeekOption);

                            // this fixes a very specific problem where the function SetMonthlyTheOption() sets a start date in the past. 
                            // so the fix is just to add anohter month.

                            if (dtP < orig_start)
                            {
                                dtP = dtP.AddMonths(1);
                                dtP = this.SetMonthlyTheOption(dtP, (int)s.WeekdayOption, (int)s.WeekOption);
                            }

                        }

                        if (dtP > dtE)
                        {
                            // current date cannot be greater than end date
                            break;
                        }

                        // write to list after determining first day.
                        li.Add(dtP);

                        // advance to the next month.
                        dtP = new DateTime(dtP.AddMonths(every_x_months).Year, dtP.AddMonths(every_x_months).Month, 1);
                    }

                    // increment counter
                    ++count;

                } while (!(dtP > dtE) && count <= max_count);

            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }

            return li;
        }

        /// <summary>
        /// returns a list meant to be displayed.
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        private List<string> GetRecurringBillingDates(Schedule s)
        {
            List<string> li = new List<string>();

            try
            {
                // there are basically 3 display types:
                // 1) there is no end date, so the last line will display "until forever"
                // 2) there is a lot, but finite dates, so it will display "..." before the last date
                // 3) there is a finite (and small) list that can be displayed entirely only on screen.

                List<DateTime> liD = this.GetRecurringBillingDatesAll(s);

                int liDCount = liD.Count;

                // maximum number of items on screen.
                int display_max = 12;

                int count = 0;

                if (liDCount > display_max)
                {

                    if (s.IsEndDate)
                    {
                        //#2 there is a lot, but finite dates, so it will display "..." before the last date
                        foreach (DateTime dt in liD)
                        {
                            if (count <= display_max)
                            {
                                li.Add(GetNicePaymentLine(dt));
                                count++;
                            }
                            else
                            {
                                li.Add(". . .");
                                li.Add(GetNicePaymentLine(liD[liDCount - 1]));
                                break;
                            }

                        }

                        lblTotalPayments.Text = "Total Payments: " + liD.Count.ToString();
                    }
                    else
                    {
                        //#1 there is no end date, so the last line will display "until forever"
                        foreach (DateTime dt in liD)
                        {

                            if (count <= display_max)
                            {

                                li.Add(GetNicePaymentLine(dt));
                                count++;
                            }
                            else
                            {
                                li.Add(". . .");
                                li.Add("Until Forever");
                                break;
                            }

                        }

                        lblTotalPayments.Text = "";

                    }
                }
                else
                {
                    // #3 there is a finite (and small) list that can be displayed entirely only on screen.
                    foreach (DateTime dt in liD)
                    {
                        li.Add(GetNicePaymentLine(dt));
                        count++;

                    }

                    lblTotalPayments.Text = "Total Payments: " + liD.Count;
                }



            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }

            return li;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dtStart"></param>
        /// <param name="day_of_the_week">WeekdayOptions</param>
        /// <param name="week_of_the_month">WeekOptions</param>
        /// <returns></returns>
        private DateTime SetMonthlyTheOption(DateTime dtStart, int day_of_the_week, int week_of_the_month)
        {

            // the code after this line is what's in the SetScheule() function in the facade.

            DateTime sdBuffer = dtStart;
            DateTime StartDate = new DateTime(sdBuffer.Year, sdBuffer.Month, 1); // assumption

            DateTime currentDate = StartDate;

            for (int day = 0; day < 7; day++)
            {
                currentDate = StartDate.AddDays(day);

                if (currentDate.DayOfWeek.ToString().Equals(((WeekdayOptions)day_of_the_week).ToString()))
                {
                    for (int aday = 1; aday < week_of_the_month; aday++)
                        currentDate = currentDate.AddDays(7);

                    if (currentDate.Month != StartDate.Month)
                        currentDate = currentDate.AddDays(-7);

                    break;
                }
            }

            return currentDate;
        }

        private DateTime SetMonthlyDayOption(DateTime dtStart, int day_of_month)
        {

            int charge_on_day_of_month = day_of_month;

            int charge_on_this_day = charge_on_day_of_month;

            int last_day_of_month = DateTime.DaysInMonth(dtStart.Year, dtStart.Month);

            // make sure that our start interval date exists!
            if (charge_on_this_day > last_day_of_month)
            {
                charge_on_this_day = last_day_of_month;
            }

            DateTime dtP = new DateTime(dtStart.Year, dtStart.Month, charge_on_this_day);

            if (dtP < dtStart)
            {
                dtP = dtP.AddMonths(1);
            }

            return dtP;
        }

        protected void lbAdvancedOptions_Click(object sender, EventArgs e)
        {
            MonthlyDisplayAdvanced.Visible = true;
            MonthlyDisplaySimple.Visible = false;

            cboMontylyDay.SelectedValue = ddlMonthly_MonthsBetween.SelectedValue;
        }

        /// <summary>
        /// used specifically for fixed payments!
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public DateTime CalculateEndDate(Schedule s)
        {
            DateTime dt = DateTime.MaxValue;

            List<DateTime> li = GetRecurringBillingDatesAll(s);

            if (li != null)
            {
                // if we're doing installments, if it surpases our max, then we kick it down to waht we caluclated.
                // this prevents us from having a million records in this list
                if (s.NumOfInstallments > 0 && s.NumOfInstallments != li.Count)
                {
                    s.NumOfInstallments = li.Count;
                }

                dt = li[s.NumOfInstallments - 1];
            }

            return dt;
        }

        public DateTime CalculateStartDate(Schedule s)
        {
            DateTime dtS = DateTime.Today;

            // this is our date pointer.
            DateTime dtP = dtS;

            if (s.OccurenceOption == OccurenceOptions.Daily)
            {
                dtP = dtP.AddDays(Convert.ToInt32(s.DayOfMonthOption));
            }
            else if (s.OccurenceOption == OccurenceOptions.Monthly)
            {
                if (s.MontlyOption == MontlyOptions.Day)
                {
                    dtP = this.SetMonthlyDayOption(dtP, (int)s.DayOfMonthOption);
                }
                else if (s.MontlyOption == MontlyOptions.The)
                {
                    dtP = this.SetMonthlyTheOption(dtP, (int)s.WeekdayOption, (int)s.WeekOption);
                }
            }


            return dtP;
        }

        protected IEnumerable<string> ValidateControl()
        {
            DateTime dtStart;

            if (!DateTime.TryParse(tbStartDate.Text, out dtStart))
            {
                yield return "Invalid Start Date";
            }

            if (this.IsNew)
            {
                if (dtStart < DateTime.Today)
                {
                    yield return "When creating a new rule, start date must be at least today";
                }
            }

            DateTime dtEnd;


            switch (rblBillingCycles.SelectedValue)
            {
                case "Auto":

                    break;

                case "EndDate":


                    if (!DateTime.TryParse(tbEndDate.Text, out dtEnd))
                    {
                        yield return "Invalid End Date";
                    }
                    else if (dtEnd < dtStart)
                    {
                        yield return "Start Date must occur before End Date";
                    }

                    break;

                case "Fixed":

                    break;
            }


        }

        public string ValidateData()
        {
            string error = string.Empty;

            List<string> liErrors = new List<string>();

            foreach (string str in this.ValidateControl())
            {
                liErrors.Add(str);
            }

            return CommonUtility.Util.implode(liErrors, "<br />");

        }

        protected void ddlMonthly_MonthsBetween_SelectedIndexChanged(object sender, EventArgs e)
        {
            Schedule s = this.GetScheduleFromPage();
            DateTime dt = this.CalculateStartDate(s);

            // if the start date is today, and it's after 6pm PST then move the day 1 up.
            if (DateTime.Today.Date == dt.Date && DateTime.Now.TimeOfDay > new TimeSpan(18, 0, 0))
            {
                int next_index = ddlMonthly_MonthsBetween.SelectedIndex + 1;

                if (next_index == 31)
                {
                    // we hit the end, overflow, so we wrap back to beginning.
                    next_index = 0;
                }

                // modify code front values
                ddlMonthly_MonthsBetween.SelectedIndex = next_index;

                // pull schdule from page, calculate start date, set that start date in control.
                tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
            }
            else
            {
                tbStartDate.Text = dt.ToShortDateString();
            }

        }

        protected void cvStartDate_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = true;

            if (rblBillingCycles.SelectedValue == BillingCycles.EndDate.ToString())
            {
                try
                {
                    DateTime dt = DateTime.Parse(tbStartDate.Text);
                }
                catch
                {
                    args.IsValid = false;
                }
            }

        }

        protected void cvEndDate_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = true;

            if (rblBillingCycles.SelectedValue == BillingCycles.EndDate.ToString())
            {
                try
                {
                    DateTime dt = DateTime.Parse(tbEndDate.Text);

                }
                catch
                {
                    args.IsValid = false;
                }
            }

        }

        protected void cvInstallment_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = true;

            if (rblBillingCycles.SelectedValue == BillingCycles.Fixed.ToString())
            {
                args.IsValid = CommonUtility.Util.IsValidInt32(tbInstallments_Count.Text);
            }

        }

        protected void cboMontylyDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            Schedule s = this.GetScheduleFromPage();
            DateTime dt = this.CalculateStartDate(s);

            // if the start date is today, and it's after 6pm PST then move the day 1 up.
            if (DateTime.Today.Date == dt.Date && DateTime.Now.TimeOfDay > new TimeSpan(18, 0, 0))
            {
                int next_index = cboMontylyDay.SelectedIndex + 1;

                if (next_index == 31)
                {
                    // we hit the end, overflow, so we wrap back to beginning.
                    next_index = 0;
                }

                // modify code front values
                cboMontylyDay.SelectedIndex = next_index;

                // pull schdule from page, calculate start date, set that start date in control.
                tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
            }
            else
            {
                tbStartDate.Text = dt.ToShortDateString();
            }
        }

        protected void cboMonthlyWeekDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
        }

        protected void cboMonthlyWeek_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
        }

        protected void cboMontlyMonthDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
        }

        protected void cboMontylyMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
        }

        protected void rdOptMonthDay_CheckedChanged(object sender, EventArgs e)
        {
            tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
        }

        protected void rdOptMonthlyWeekDay_CheckedChanged(object sender, EventArgs e)
        {
            tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
        }

        /// <summary>
        /// Displays/hides weekly day option (Mon - Sun) controls based payment type. The weekly day option
        /// is only available for ACH Recurring for now to accomodate one merchant. We may change it to support
        /// CC Recurring in the future but for now we'll hide this option for CC Recurring
        /// </summary>
        /// <param name="isACHRecurring"></param>
        public void ToggleWeeklyDayOption(bool isACHRecurring)
        {
            if (!isACHRecurring)
            {
                //hide advanced daily display if the recurring rule is CC and the current selected option is Daily
                if(this.rblOccuranceOption.SelectedValue.Equals("Daily"))
                {
                    lbDayAdvancedOptions.Visible = false;
                    DailyDisplayAdvanced.Visible = false;
                    DailyDisplaySimple.Visible = true;
                }
            }
            else
            {
                lbDayAdvancedOptions.Visible = true;
            }
        }

        protected void lbDayAdvancedOptions_Click(object sender, EventArgs e)
        {
            //show advanced options for weekly day
            DailyDisplayAdvanced.Visible = true;
            DailyDisplaySimple.Visible = false;

            this.rdoDaysApart.Checked = true;
            this.chkDailyDaySelect.Enabled = this.rdoDaySelect.Checked;
        }

        protected void rdoDaysApart_CheckedChanged(object sender, EventArgs e)
        {
            this.chkDailyDaySelect.Enabled = this.rdoDaySelect.Checked;
        }


    }
}