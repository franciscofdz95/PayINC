using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucACHAccountValidation : wucBaseDataEntry
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                this.FormShow("");

            this.handleGlobalEnable();
        }

        protected void handleGlobalEnable()
        {
            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("ACHBalanceNegative"))
                    this.pnlACHBalanceNegative.Visible = UserSessions.CurrentMerchant.FraudFilters["ACHBalanceNegative"].GlobalEnabled;

                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("ACHBankStatus"))
                    this.pnlACHBankStatus.Visible = UserSessions.CurrentMerchant.FraudFilters["ACHBankStatus"].GlobalEnabled;

            }

            this.Visible = pnlACHBalanceNegative.Visible || this.pnlACHBankStatus.Visible;
        }

        public override void FormShow(string ID)
        {
            this.FormClear();

            if (UserSessions.CurrentMerchant.FraudFilters.Keys.Contains("ACHBalanceNegative"))
            {
                FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["ACHBalanceNegative"], this.ddlACHBalanceNegative, null, this.lnkACHBalanceNegative, this.EditMode);
            }

            if (UserSessions.CurrentMerchant.FraudFilters.Keys.Contains("ACHBankStatus"))
            {
                FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["ACHBankStatus"], this.ddlACHBankStatus, null, this.lnkACHBankStatus, this.EditMode);
            }
            
            
        }


        public override void FormClear()
        {

        }

        public override bool FormSave()
        {
            bool ret = true;

            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.ACHBalanceNegative, Operator.EqualToOrLessThan, "0", Convert.ToInt32(ddlACHBalanceNegative.SelectedValue), CommonUtility.Util.if_b(this.lnkACHBalanceNegative.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.ACHBankStatus, Operator.EqualToOrLessThan, "0", Convert.ToInt32(ddlACHBankStatus.SelectedValue), CommonUtility.Util.if_b(this.lnkACHBankStatus.CommandArgument, false), UserSessions.CurrentUser.UserName);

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

        //protected IEnumerable<string> ValidateFormItems()
        //{
        //    //int number;

        //    //if (tbDuplicateIPThreshold.Text != "" && !int.TryParse(tbDuplicateIPThreshold.Text, out number))
        //    //    yield return "Invalid Duplicate IP Address Threshold Number";

        //    //if (txtDuplicateEmail.Text != "" && !int.TryParse(txtDuplicateEmail.Text, out number))
        //    //    yield return "Invalid Duplicate Email Address Threshold Number";

        //    //if (txtDuplicateBilling.Text != "" && !int.TryParse(txtDuplicateBilling.Text, out number))
        //    //    yield return "Invalid Duplicate Billing Address Threshold Number";

        //    //if (txtDuplicateShipping.Text != "" && !int.TryParse(txtDuplicateShipping.Text, out number))
        //    //    yield return "Invalid Duplicate Shipping Address Threshold Number";

        //    //if (DuplicateThreshold.Text != "" && !int.TryParse(DuplicateThreshold.Text, out number))
        //    //    yield return "Invalid Duplicate Transaction Threshold Number";


        //}

        public override bool FormDataCheck()
        {
            int error_count = 0;

            //foreach (string str in this.ValidateFormItems())
            //{
            //    if (str != "")
            //    {
            //        wucMessage1.AddMessageError(str);
            //        error_count++;
            //    }
            //}

            return !(error_count > 0);
        }

        public override void FormCancel()
        {
            throw new NotImplementedException();
        }

        public override void ToggleButtons()
        {
            this.lnkACHBalanceNegative.Enabled = this.EditMode;
            this.lnkACHBankStatus.Enabled = this.EditMode;
        }

        protected void lnkBtnToggle_Click(object sender, EventArgs e)
        {
            LinkButton lnkBtn = (LinkButton)sender;
            lnkBtn.CommandArgument = (!CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)).ToString();
            lnkBtn.CssClass = (CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }


    }
}