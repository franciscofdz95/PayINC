using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucPrepaidCard : wucBaseDataEntry
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                this.FormShow("");
            }

            this.handleGlobalEnable();
        }

        protected void handleGlobalEnable()
        {
            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IsPrepaidCard"))
                {
                    pnlIsPrepaidCard.Visible = UserSessions.CurrentMerchant.FraudFilters["IsPrepaidCard"].GlobalEnabled;
                }
            }

            this.Visible = pnlIsPrepaidCard.Visible;
        }

        public override void FormShow(string ID)
        {
            this.FormClear();

            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["IsPrepaidCard"], this.ddlIsPrepaidCard, this.lbIsPrepaidCard, null, this.EditMode);

            //FXPMerchantFilter fxp = null;

            //if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IsPrepaidCard"))
            //{
            //    fxp = UserSessions.CurrentMerchant.FraudFilters["IsPrepaidCard"];
            //    lbIsPrepaidCard.CommandArgument = (fxp.Enabled) ? "True" : "False";
            //    lbIsPrepaidCard.CssClass = (fxp.Enabled) ? "fxpslideron" : "fxpslideroff";

            //    ddlIsPrepaidCard.SelectedValue = fxp.Action.ToString();

            //}
            //else
            //{
            //    lbIsPrepaidCard.CommandArgument = "False";
            //    lbIsPrepaidCard.CssClass = "fxpslideroff";
            //}

        }

        public override void FormClear()
        {

        }

        public override bool FormSave()
        {
            //bool ret = true;

            //if (ret && UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IsPrepaidCard"))
            //{
            //    FXPMerchantFilter fxp = UserSessions.CurrentMerchant.FraudFilters["IsPrepaidCard"];
            //    fxp.Clone();

            //    fxp.Action = Convert.ToInt32(ddlIsPrepaidCard.SelectedValue);
            //    fxp.Enabled = CommonUtility.Util.if_b(lbIsPrepaidCard.CommandArgument, false);
            //    fxp.Threshold = "True";

            //    string DifferenceLog = fxp.GetDifferences();
            //    ret = (DataMerchantApp.GetInstance().UpdateMerchantAppFXP(fxp) > 0) ? true : false;

            //    if (ret)
            //    {
            //        this.SaveLog(DifferenceLog);
            //    }
            //}

            return FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.IsPrepaidCard, Operator.Equal, "True", this.ddlIsPrepaidCard, CommonUtility.Util.if_b(lbIsPrepaidCard.CommandArgument, false), UserSessions.CurrentUser.UserName);
        }

        private void SaveLog(string DifferenceLog)
        {
            if (!string.IsNullOrEmpty(DifferenceLog))
            {
                DataUser.GetInstance().InsertChangeLog(UserSessions.CurrentMerchant.BusinessDBAName
                    , UserSessions.CurrentUser.UserName
                    , UserSessions.CurrentMerchant.MerchantAppUID
                    , Convert.ToInt32(UserSessions.CurrentMerchant.ID)
                    , "FraudXP"
                    , DifferenceLog
                    , UserSessions.PortalUID
                    );
            }
        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }

        protected IEnumerable<string> ValidateFormItems()
        {
            yield return "";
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

        public override void ToggleButtons()
        {
            lbIsPrepaidCard.Enabled = this.EditMode;

        }

        //////////////////////////////////

        protected void lbIsPrepaidCard_Click(object sender, EventArgs e)
        {
            lbIsPrepaidCard.CommandArgument = (!CommonUtility.Util.if_b(lbIsPrepaidCard.CommandArgument, false)).ToString();
            lbIsPrepaidCard.CssClass = (CommonUtility.Util.if_b(lbIsPrepaidCard.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }


    }
}