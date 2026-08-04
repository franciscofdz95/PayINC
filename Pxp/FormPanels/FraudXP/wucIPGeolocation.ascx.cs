using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucIPGeolocation : wucBaseDataEntry
    {
        private const double KM_TO_MI_CONVERSION_RATE = .62137;
        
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
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("HighRiskCountry"))
                {
                    pnlHighRiskCountry.Visible = UserSessions.CurrentMerchant.FraudFilters["HighRiskCountry"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("CountryNoMatch"))
                {
                    pnlCountryNoMatch.Visible = UserSessions.CurrentMerchant.FraudFilters["CountryNoMatch"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("FreeEmail"))
                {
                    pnlFreeEmail.Visible = UserSessions.CurrentMerchant.FraudFilters["FreeEmail"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("HighRiskUserName"))
                {
                    pnlHighRiskUserName.Visible = UserSessions.CurrentMerchant.FraudFilters["HighRiskUserName"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("AnonymousProxy"))
                {
                    pnlAnonymousProxy.Visible = UserSessions.CurrentMerchant.FraudFilters["AnonymousProxy"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("ProxyScore"))
                {
                    pnlProxyScore.Visible = UserSessions.CurrentMerchant.FraudFilters["ProxyScore"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IPDistance"))
                {
                    pnlIPDistance.Visible = UserSessions.CurrentMerchant.FraudFilters["IPDistance"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("BillingShippingNoMatch"))
                {
                    pnlBillingShippingNoMatch.Visible = UserSessions.CurrentMerchant.FraudFilters["BillingShippingNoMatch"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("CityPostalNoMatch"))
                {
                    pnlCityPostalMatch.Visible = UserSessions.CurrentMerchant.FraudFilters["CityPostalNoMatch"].GlobalEnabled;
                }
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("ShipCityPostalNoMatch"))
                {
                    pnlShipCityPostalMatch.Visible = UserSessions.CurrentMerchant.FraudFilters["ShipCityPostalNoMatch"].GlobalEnabled;
                }
            }

            this.Visible = pnlHighRiskCountry.Visible ||
                 pnlCountryNoMatch.Visible ||
                 pnlFreeEmail.Visible ||
                 pnlHighRiskUserName.Visible ||
                 pnlAnonymousProxy.Visible ||
                 pnlProxyScore.Visible ||
                 pnlIPDistance.Visible ||
                 pnlBillingShippingNoMatch.Visible ||
                 pnlCityPostalMatch.Visible ||
                 pnlShipCityPostalMatch.Visible;
        }

        public override void FormShow(string ID)
        {
            this.FormClear();

            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["HighRiskCountry"], this.ddlHighRiskCountry, this.lbHighRiskCountry, null, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["CountryNoMatch"], this.ddlCountryNoMatch, this.lbCountryNoMatch, null, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["FreeEmail"], this.ddlFreeEmail, this.lbFreeEmail, null, this.EditMode);
            //FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["HighRiskUserName"], this.ddlHighRiskUserName, this.lbHighRiskUserName, null, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["AnonymousProxy"], this.ddlAnonymousProxy, this.lbAnonymousProxy, null, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["ProxyScore"], this.ddlProxyScore, this.ddlProxyScoreVal, this.lbProxyScore, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["BillingShippingNoMatch"], this.ddlBillingShippingNoMatch, this.lbBillingShippingNoMatch, null, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["CityPostalNoMatch"], this.ddlCityPostalMatch, this.lbCityPostalMatch, null, this.EditMode);
            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["ShipCityPostalNoMatch"], this.ddlShipCityPostalMatch, this.lbShipCityPostalMatch, null, this.EditMode);

            FXPMerchantFilter filter = UserSessions.CurrentMerchant.FraudFilters["IPDistance"];
            FXPRuleSet rs = FXPConfiguration.GetRuleSetByFilter(UserSessions.CurrentMerchant, FilterType.IPDistance);

            if (rs != null)
            {
                lbIPDistance.CommandArgument = rs.Enabled.ToString();
                lbIPDistance.CssClass = (rs.Enabled) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;

                if (!rs.Action.ToString().Equals("0"))
                    ddlIPDistance.SelectedValue = rs.Action.ToString();

                //convert km to miles for display
                double km;

                if (double.TryParse(rs.FXPRules[0].Threshold.ToString(), out km))
                    tbMiles.Text = Math.Round(km * KM_TO_MI_CONVERSION_RATE).ToString();
                else
                    tbMiles.Text = "0";
            }
            else if (filter != null && filter.GlobalEnabled)
            {
                lbIPDistance.CommandArgument = "False";
                lbIPDistance.CssClass = FXPConfiguration.CSS_SLIDER_OFF;
                ddlIPDistance.SelectedValue = "19";

                tbMiles.Text = "0";
            }
            else
            {
                //need to check to see if filter is enabled
                lbIPDistance.CommandArgument = "False";
                lbIPDistance.CssClass = FXPConfiguration.CSS_SLIDER_OFF;
            }

            lbIPDistance.Enabled = this.EditMode;
        }

      
        public override void FormClear()
        {

        }

        public override bool FormSave()
        {
            bool ret = true;

            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.HighRiskCountry, Operator.Equal, "1", this.ddlHighRiskCountry, CommonUtility.Util.if_b(lbHighRiskCountry.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.CountryNoMatch, Operator.Equal, "0", this.ddlCountryNoMatch, CommonUtility.Util.if_b(lbCountryNoMatch.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.FreeEmail, Operator.Equal, "1", this.ddlFreeEmail, CommonUtility.Util.if_b(lbFreeEmail.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.HighRiskUserName, Operator.Equal, "1", this.ddlHighRiskUserName, CommonUtility.Util.if_b(lbHighRiskUserName.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.AnonymousProxy, Operator.Equal, "1", this.ddlAnonymousProxy, CommonUtility.Util.if_b(lbAnonymousProxy.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.ProxyScore, Operator.EqualToOrGreaterThan, ddlProxyScoreVal.SelectedValue.ToString(), this.ddlProxyScore, CommonUtility.Util.if_b(lbProxyScore.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.BillingShippingNoMatch, Operator.Equal, "True", this.ddlBillingShippingNoMatch, CommonUtility.Util.if_b(lbBillingShippingNoMatch.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.CityPostalNoMatch, Operator.Equal, "0", this.ddlCityPostalMatch, CommonUtility.Util.if_b(lbCityPostalMatch.CommandArgument, false), UserSessions.CurrentUser.UserName);
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.ShipCityPostalNoMatch, Operator.Equal, "0", this.ddlShipCityPostalMatch, CommonUtility.Util.if_b(lbShipCityPostalMatch.CommandArgument, false), UserSessions.CurrentUser.UserName);

            string distance = (CommonUtility.Util.if_i(tbMiles.Text, 0) / KM_TO_MI_CONVERSION_RATE).ToString();
            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.IPDistance, Operator.EqualToOrGreaterThan, distance, this.ddlIPDistance, CommonUtility.Util.if_b(lbIPDistance.CommandArgument, false), UserSessions.CurrentUser.UserName);

            return ret;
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
            lbHighRiskCountry.Enabled = this.EditMode;
            lbCountryNoMatch.Enabled = this.EditMode;
            lbFreeEmail.Enabled = this.EditMode;
            lbHighRiskUserName.Enabled = this.EditMode;
            lbAnonymousProxy.Enabled = this.EditMode;
            lbProxyScore.Enabled = this.EditMode;
            lbIPDistance.Enabled = this.EditMode;
            lbBillingShippingNoMatch.Enabled = this.EditMode;
            lbCityPostalMatch.Enabled = this.EditMode;
            lbShipCityPostalMatch.Enabled = this.EditMode;
        }

        protected void lnkBtn_Click(object sender, EventArgs e)
        {
            LinkButton lnkBtn = (LinkButton)sender;
            lnkBtn.CommandArgument = (!CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)).ToString();
            lnkBtn.CssClass = (CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }
        
    }
}