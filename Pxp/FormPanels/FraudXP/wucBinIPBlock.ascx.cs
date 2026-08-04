using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections;
using System.Data.SqlClient;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucBinIPBlock : wucBaseDataEntry
    {
        public int StatusID
        {
            get
            {
                if (ViewState["StatusID"] == null)
                    return 19; //statusid can be 19 or 33
                else
                    return Convert.ToInt32(ViewState["StatusID"]);
            }
            set { ViewState["StatusID"] = value; }

        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.StatusID == 19)
            {

                lblTitle.Text = "IP Country Blocking - Decline";
                lblFXPDesc.Text = "IP Country Blocking option allows you to block transactions originating from selected countries. The country of origin is determined by the IP address of the user. ";
                lblBlockText.Text = "Decline Countries";
            }
            else
            {
                lblTitle.Text = "IP Country Blocking - Review";
                lblFXPDesc.Text = "IP Country Blocking option allows you to block transactions originating from selected countries. The country of origin is determined by the IP address of the user. ";
                lblBlockText.Text = "Review Countries";
            }

            if (!Page.IsPostBack)
            {
                this.FormShow("");
            }

            if (!Page.IsPostBack)
            {
                this.FormShow("");
            }

            this.handleGlobalEnable();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            SetButtonStyles(this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE);
        }

        protected void handleGlobalEnable()
        {
            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IsCountryIPBlocked"))
                {
                    pnlIsCountryIPBlocked.Visible = UserSessions.CurrentMerchant.FraudFilters["IsCountryIPBlocked"].GlobalEnabled;
                }
            }

            this.Visible = pnlIsCountryIPBlocked.Visible;
        }

        public override void FormShow(string ID)
        {
            this.FormClear();

            //this.LoadIPBlockCountries();
            //this.LoadIPAvailableCountries();
            this.PopulateIPBlockConfiguration();

            if (this.StatusID == 19)
            {
                FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["IsCountryIPBlocked"], this.ddlAction, this.lbIsCountryIPBlocked, null, this.EditMode);
            }
            else
            {
                FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["IsCountryIPBlockedR"], this.ddlAction, this.lbIsCountryIPBlocked, null, this.EditMode);
            }

            //if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IsCountryIPBlocked"))
            //{
            //    FXPMerchantFilter fxp = UserSessions.CurrentMerchant.FraudFilters["IsCountryIPBlocked"];

            //    lbIsCountryIPBlocked.CommandArgument = (fxp.Enabled) ? "True" : "False";
            //    lbIsCountryIPBlocked.CssClass = (fxp.Enabled) ? "fxpslideron" : "fxpslideroff";

            //    ddlAction.SelectedValue = fxp.Action.ToString();
            //}
            //else
            //{
            //    lbIsCountryIPBlocked.CommandArgument = "False";
            //    lbIsCountryIPBlocked.CssClass = "fxpslideroff";
            //}

        }

        public override void FormClear()
        {

        }

        public override bool FormSave()
        {
            bool ret = false;

            if (this.StatusID == 19)
            {
                ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.IsCountryIPBlocked, Operator.Equal, "1", 19, CommonUtility.Util.if_b(lbIsCountryIPBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);
            }
            else
            {
                ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.ReviewCountryIPBlocked, Operator.Equal, "1", 33, CommonUtility.Util.if_b(lbIsCountryIPBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);
            }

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
            lbIsCountryIPBlocked.Enabled = this.EditMode;

            btnAdd.Enabled = this.EditMode;
            btnAddAll.Enabled = this.EditMode;
            btnRemoveAll.Enabled = this.EditMode;
            btnRemove.Enabled = this.EditMode;

            SetButtonStyles(this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE);
        }

        private void SetButtonStyles(string css)
        {
            this.btnAdd.CssClass = css;
            this.btnAddAll.CssClass = css;
            this.btnRemoveAll.CssClass = css;
            this.btnRemove.CssClass = css;
        }

        //////////////////////////////////

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            int cnt = lstCountryIP.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                if (lstCountryIP.Items[i].Selected)
                {
                    UpdateIPCountry(lstCountryIP.Items[i], true);

                    //commenting following 2 lines of code out and repopulating configuration
                    //so that the countries get country list gets sorted by order
                    //lstCountryIPBlocked.Items.Add(lstCountryIP.Items[i]);
                    //lstCountryIP.Items.RemoveAt(i);
                }
            }

            this.PopulateIPBlockConfiguration();
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            int cnt = lstCountryIP.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                UpdateIPCountry(lstCountryIP.Items[i], true);
                //lstCountryIPBlocked.Items.Add(lstCountryIP.Items[i]);
                //lstCountryIP.Items.RemoveAt(i);
            }

            this.PopulateIPBlockConfiguration();
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            int cnt = lstCountryIPBlocked.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                if (lstCountryIPBlocked.Items[i].Selected)
                {
                    UpdateIPCountry(lstCountryIPBlocked.Items[i], false);
                    //lstCountryIP.Items.Add(lstCountryIPBlocked.Items[i]);
                    //lstCountryIPBlocked.Items.RemoveAt(i);
                }
            }

            this.PopulateIPBlockConfiguration();
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            int cnt = lstCountryIPBlocked.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                UpdateIPCountry(lstCountryIPBlocked.Items[i], false);
                //lstCountryIP.Items.Add(lstCountryIPBlocked.Items[i]);
                //lstCountryIPBlocked.Items.RemoveAt(i);
            }

            this.PopulateIPBlockConfiguration();
        }

        //private void LoadIPBlockCountries()
        //{
        //    SqlDataReader dr = DataAccess.DataRiskDao.GetCountryBlockIP(Convert.ToInt32(UserSessions.CurrentMerchant.ID),this.StatusID);
        //    lstCountryIPBlocked.Items.Clear();

        //    while (dr.Read())
        //    {
        //        ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
        //        ListItem item2 = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
        //        lstCountryIPBlocked.Items.Add(item);
        //    }

        //    dr.Close();

        //}

        //private void LoadIPAvailableCountries()
        //{
        //    SqlDataReader dr = DataRisk.GetInstance().GetAvailableCountries(new Hashtable());
        //    lstCountryIP.Items.Clear();

        //    while (dr.Read())
        //    {
        //        ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
        //        lstCountryIP.Items.Add(item);
        //    }

        //    dr.Close();

        //}

        private void PopulateIPBlockConfiguration()
        {
            //load the blocked list first so that we can do a compare against it when we're
            //populating the list of available countries
            SqlDataReader dr = DataAccess.DataRiskDao.GetCountryBlockIP(Convert.ToInt32(UserSessions.CurrentMerchant.ID), this.StatusID);
            lstCountryIPBlocked.Items.Clear();

            while (dr.Read())
            {
                ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
                ListItem item2 = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
                lstCountryIPBlocked.Items.Add(item);
            }

            dr.Close();

            dr = DataRisk.GetInstance().GetAvailableCountries(new Hashtable());
            lstCountryIP.Items.Clear();

            while (dr.Read())
            {
                ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());

                //only add the country to the available list if it does not exist in the
                //list of blocked countries
                if(!this.lstCountryIPBlocked.Items.Contains(item))
                    this.lstCountryIP.Items.Add(item);
            }

            dr.Close();
        }

        protected void lnkSelectAll_Click(object sender, EventArgs e)
        {
            foreach (ListItem item in lstCountryIP.Items)
            {
                item.Selected = true;
            }
        }

        protected void lnkUnselectAll_Click(object sender, EventArgs e)
        {
            foreach (ListItem item in lstCountryIP.Items)
            {
                item.Selected = false;
            }

        }

        public bool UpdateIPCountry(ListItem item, bool Enabled)
        {
            try
            {
                DataRisk data = DataAccess.DataRiskDao;

                data.UpdateMerchantIPCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, Enabled, UserSessions.CurrentUser.UserName, this.StatusID);

                return true;
            }
            catch (Exception exc)
            {
                throw exc;
            }
        }

        public bool UpdateIPCountries()
        {
            try
            {
                DataRisk data = DataAccess.DataRiskDao;

                foreach (ListItem item in lstCountryIP.Items)
                {
                    data.UpdateMerchantIPCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, false, UserSessions.CurrentUser.UserName,this.StatusID);
                }

                foreach (ListItem item in lstCountryIPBlocked.Items)
                {
                    data.UpdateMerchantIPCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, true, UserSessions.CurrentUser.UserName, this.StatusID);
                }

                return true;
            }
            catch (Exception exc)
            {
                throw exc;
            }
        }

        protected void lbIsCountryIPBlocked_Click(object sender, EventArgs e)
        {
            lbIsCountryIPBlocked.CommandArgument = (!CommonUtility.Util.if_b(lbIsCountryIPBlocked.CommandArgument, false)).ToString();
            lbIsCountryIPBlocked.CssClass = (CommonUtility.Util.if_b(lbIsCountryIPBlocked.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }


    }
}