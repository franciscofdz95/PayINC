using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucVelocityRules : wucBaseDataEntry
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                this.FormShow("");
            }

            this.handleGlobalEnable();
        }
        //PXP-2694
        protected void handleGlobalEnable()
        {
            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("TransAmt"))
                {
                    pnlTransAmt.Visible = UserSessions.CurrentMerchant.FraudFilters["TransAmt"].GlobalEnabled;
                }

                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("DailyTransAmt"))
                {
                    pnlDailyTransAmt.Visible = UserSessions.CurrentMerchant.FraudFilters["DailyTransAmt"].GlobalEnabled;
                }

                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("DailyTransCnt"))
                {
                    pnlDailyTransCnt.Visible = UserSessions.CurrentMerchant.FraudFilters["DailyTransCnt"].GlobalEnabled;
                }

                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("WeeklyTransAmt"))
                {
                    pnlWeeklyTransAmt.Visible = UserSessions.CurrentMerchant.FraudFilters["WeeklyTransAmt"].GlobalEnabled;
                }

                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("WeeklyTransCnt"))
                {
                    pnlWeeklyTransCnt.Visible = UserSessions.CurrentMerchant.FraudFilters["WeeklyTransCnt"].GlobalEnabled;
                }
               
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("MonthlyTransAmt"))
                {
                    pnlMonthlyTransAmt.Visible = UserSessions.CurrentMerchant.FraudFilters["MonthlyTransAmt"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("DigitsOfCCMatch"))
                {
                    pnlDigitsOfCCMatch.Visible = UserSessions.CurrentMerchant.FraudFilters["DigitsOfCCMatch"].GlobalEnabled;
                }
                
                //if (UserSessions.CurrentMerchant.BasicFilters.ContainsKey("DuplicateCheck"))
                //{
                //    pnlDup.Visible = UserSessions.CurrentMerchant.BasicFilters["DuplicateCheck"].GlobalEnabled;
                //}
            }

            this.Visible = pnlTransAmt.Visible ||
                pnlDailyTransAmt.Visible ||
                pnlDailyTransCnt.Visible ||
                pnlWeeklyTransAmt.Visible ||
                pnlWeeklyTransCnt.Visible ||
                pnlMonthlyTransAmt.Visible ||
                pnlDigitsOfCCMatch.Visible;
        }
        //PXP-2694
        public override void FormShow(string ID)
        {
            this.FormClear();

            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["TransAmt"], this.ddlTransAmt, this.lbTransAmt, this.tbTransAmt, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["DailyTransAmt"], this.ddlDailyTransAmt, this.lbDailyTransAmt, this.tbDailyTransAmt, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["DailyTransCnt"], this.ddlDailyTransCnt, this.lbDailyTransCnt, this.tbDailyTransCnt, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["WeeklyTransAmt"], this.ddlWeeklyTransAmt, this.lbWeeklyTransAmt, this.tbWeeklyTransAmt, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["WeeklyTransCnt"], this.ddlWeeklyTransCnt, this.lbWeeklyTransCnt, this.tbWeeklyTransCnt, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["MonthlyTransAmt"], this.ddpMonthlyTransAmt, this.lbMonthlyTransAmt, this.tbMonthlyTransAmt, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["DigitsOfCCMatch"], this.ddpDigitsOfCCMatch, this.lbDigitsOfCCMatch, this.tbDigitsOfCCMatch, this.EditMode);
        }

        
        public override void FormClear()
        {

        }
        //PXP-2694
        public override bool FormSave()
        {
            bool ret = true;

            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.TransactionAmount, Operator.EqualToOrGreaterThan, tbTransAmt.Text, this.ddlTransAmt, CommonUtility.Util.if_b(lbTransAmt.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.DailyTransactionAmount, Operator.EqualToOrGreaterThan, tbDailyTransAmt.Text, this.ddlDailyTransAmt, CommonUtility.Util.if_b(lbDailyTransAmt.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.DailyTransactionCount, Operator.EqualToOrGreaterThan, tbDailyTransCnt.Text, this.ddlDailyTransCnt, CommonUtility.Util.if_b(lbDailyTransCnt.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.WeeklyTransactionAmount, Operator.EqualToOrGreaterThan, tbWeeklyTransAmt.Text, this.ddlWeeklyTransAmt, CommonUtility.Util.if_b(lbWeeklyTransAmt.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.WeeklyTransactionCount, Operator.EqualToOrGreaterThan, tbWeeklyTransCnt.Text, this.ddlWeeklyTransCnt, CommonUtility.Util.if_b(lbWeeklyTransCnt.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.MonthlyTransactionAmount, Operator.EqualToOrGreaterThan, tbMonthlyTransAmt.Text, this.ddpMonthlyTransAmt, CommonUtility.Util.if_b(lbMonthlyTransAmt.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.DigitsOfCCMatchAmount, Operator.EqualToOrGreaterThan, tbDigitsOfCCMatch.Text, this.ddpDigitsOfCCMatch, CommonUtility.Util.if_b(lbDigitsOfCCMatch.CommandArgument, false), UserSessions.CurrentUser.UserName);

            return ret;
        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }
        //pxp-2694
        protected IEnumerable<string> ValidateFormItems()
        {
            if (tbTransAmt.Text != "" && !CommonUtility.Util.IsValidDec(tbTransAmt.Text))
            {
                yield return "Invalid amount for maximum single purchase transaction amount";
            }

            if (tbDailyTransAmt.Text != "" && !CommonUtility.Util.IsValidDec(tbDailyTransAmt.Text))
            {
                yield return "Invalid amount for maximum daily transaction amount";
            }

            if (tbDailyTransCnt.Text != "" && !CommonUtility.Util.IsValidInt32(tbDailyTransCnt.Text))
            {
                yield return "Invalid number for maximum daily transaction count";
            }

            if (tbWeeklyTransAmt.Text != "" && !CommonUtility.Util.IsValidDec(tbWeeklyTransAmt.Text))
            {
                yield return "Invalid amount for maximum weekly transaction amount";
            }

            if (tbWeeklyTransCnt.Text != "" && !CommonUtility.Util.IsValidInt32(tbWeeklyTransCnt.Text))
            {
                yield return "Invalid count for maximum weekly transaction count";
            }

            if (tbMonthlyTransAmt.Text != "" && !CommonUtility.Util.IsValidInt32(tbMonthlyTransAmt.Text))
            {
                yield return "Invalid amount for maximum monthly transaction amount";
            }
           
            if (tbDigitsOfCCMatch.Text != "" && !CommonUtility.Util.IsValidInt32(tbDigitsOfCCMatch.Text))
            {
                yield return "Invalid amount for first 6 digits of CC match";
            }

            //if (DuplicateThreshold.Text != "" && !CommonUtility.Util.IsValidInt32(DuplicateThreshold.Text))
            //{
            //    yield return "Invalid seconds for duplicate threshold checking";
            //}
        }

        public override bool FormDataCheck()
        {
            int error_count = 0;

            foreach (string str in this.ValidateFormItems())
            {
                if (str != "")
                {
                    wucMessage1.AddMessageError(str);
                    error_count++;
                }
            }

            return (error_count > 0) ? false : true;
        }

        public override void FormCancel()
        {
            throw new NotImplementedException();
        }
        //PXP-2694
        public override void ToggleButtons()
        {
            lbTransAmt.Enabled = this.EditMode;
            lbDailyTransAmt.Enabled = this.EditMode;
            lbDailyTransCnt.Enabled = this.EditMode;
            lbWeeklyTransAmt.Enabled = this.EditMode;
            lbWeeklyTransCnt.Enabled = this.EditMode;
            lbMonthlyTransAmt.Enabled = this.EditMode;
            lbDigitsOfCCMatch.Enabled = this.EditMode;
            //lbDuplicateCheck.Enabled = this.EditMode;
        }

        //////////////////////////////////

        protected void lbtn_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            btn.CommandArgument = (!CommonUtility.Util.if_b(btn.CommandArgument, false)).ToString();
            btn.CssClass = (CommonUtility.Util.if_b(btn.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;

        }
        
    }
}