using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucACHRiskLevel : wucBaseDataEntry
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
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("ACHRiskLevel"))
                    this.pnlACHRiskLevel.Visible = UserSessions.CurrentMerchant.FraudFilters["ACHRiskLevel"].GlobalEnabled;



            }

            this.Visible = pnlACHRiskLevel.Visible;
        }

        public override void FormShow(string ID)
        {
            this.FormClear();

            if (UserSessions.CurrentMerchant.FraudFilters.Keys.Contains("ACHRiskLevel"))
            {
                FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["ACHRiskLevel"], this.ddlACHRiskLevel, null, this.lnkACHRiskLevel, this.EditMode);
            }
        }


        public override void FormClear()
        {

        }

        public override bool FormSave()
        {
            bool ret = FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.ACHRiskLevel, Operator.Equal, "1", this.ddlACHRiskLevel, CommonUtility.Util.if_b(lnkACHRiskLevel.CommandArgument, false), UserSessions.CurrentUser.UserName);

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
            this.lnkACHRiskLevel.Enabled = this.EditMode;
        }

        protected void lnkBtnToggle_Click(object sender, EventArgs e)
        {
            LinkButton lnkBtn = (LinkButton)sender;
            lnkBtn.CommandArgument = (!CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)).ToString();
            lnkBtn.CssClass = (CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }


    }
}