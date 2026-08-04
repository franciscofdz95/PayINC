using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Collections.Generic;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucBinCountryBlock : wucBaseDataEntry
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

                lblTitle.Text = "Country BIN Blocking - Decline";
                lblFXPDesc.Text = "BIN Blocking allows you to block credit card numbers issued from specific countries.";
                lblBlockText.Text = "Decline Countries";
            }
            else
            {
                lblTitle.Text = "Country BIN Blocking - Review";
                lblFXPDesc.Text = "BIN Blocking allows you to block credit card numbers issued from specific countries.";
                lblBlockText.Text = "Review Countries";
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
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IsCountryBINBlocked"))
                {
                    pnlIsCountryBINBlocked.Visible = UserSessions.CurrentMerchant.FraudFilters["IsCountryBINBlocked"].GlobalEnabled;
                }
            }

            this.Visible = pnlIsCountryBINBlocked.Visible;
        }

        public override void FormShow(string ID)
        {
            this.FormClear();

            //this.LoadBINBlockCountries();
            //this.LoadBINAvailableCountries();
            this.PopulateBinBlockConfiguration();

            if (this.StatusID == 19)
            {
                FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["IsCountryBINBlocked"], this.ddlAction, this.lbIsCountryBINBlocked, null, this.EditMode);
            }
            else
            {
                FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["IsCountryBINBlockedR"], this.ddlAction, this.lbIsCountryBINBlocked, null, this.EditMode);
            }
        }

        public override void FormClear()
        {

        }

        public override bool FormSave()
        {
            bool ret = true;

            if (this.StatusID == 19)
            {
                ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.IsCountryBINBlocked, Operator.Equal, "1", 19, CommonUtility.Util.if_b(lbIsCountryBINBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);
            }
            else
            {
                ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.ReviewCountryBINBlocked, Operator.Equal, "1", 33, CommonUtility.Util.if_b(lbIsCountryBINBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);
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
            lbIsCountryBINBlocked.Enabled = this.EditMode;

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
            int cnt = lstCountryBIN.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                if (lstCountryBIN.Items[i].Selected)
                {
                    UpdateBINCountry(lstCountryBIN.Items[i], true);
                    //lstCountryBINBlocked.Items.Add(lstCountryBIN.Items[i]);
                    //lstCountryBIN.Items.RemoveAt(i);
                }
            }

            this.PopulateBinBlockConfiguration();
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            int cnt = lstCountryBIN.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                UpdateBINCountry(lstCountryBIN.Items[i], true);
                //lstCountryBINBlocked.Items.Add(lstCountryBIN.Items[i]);
                //lstCountryBIN.Items.RemoveAt(i);
            }

            this.PopulateBinBlockConfiguration();
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            int cnt = lstCountryBINBlocked.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                if (lstCountryBINBlocked.Items[i].Selected)
                {
                    UpdateBINCountry(lstCountryBINBlocked.Items[i], false);
                    //lstCountryBIN.Items.Add(lstCountryBINBlocked.Items[i]);
                    //lstCountryBINBlocked.Items.RemoveAt(i);
                }
            }

            this.PopulateBinBlockConfiguration();
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            int cnt = lstCountryBINBlocked.Items.Count - 1;

            for (int i = cnt; i >= 0; i--)
            {
                UpdateBINCountry(lstCountryBINBlocked.Items[i], false);
                //lstCountryBIN.Items.Add(lstCountryBINBlocked.Items[i]);
                //lstCountryBINBlocked.Items.RemoveAt(i);
            }

            this.PopulateBinBlockConfiguration();
        }

        private void PopulateBinBlockConfiguration()
        {
            SqlDataReader dr = DataAccess.DataRiskDao.GetCountryBlockBin(Convert.ToInt32(UserSessions.CurrentMerchant.ID), this.StatusID);
            lstCountryBINBlocked.Items.Clear();

            while (dr.Read())
            {
                ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
                ListItem item2 = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
                lstCountryBINBlocked.Items.Add(item);
            }

            dr.Close();

            dr = DataRisk.GetInstance().GetAvailableCountries(new Hashtable());
            lstCountryBIN.Items.Clear();

            while (dr.Read())
            {
                ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());

                if (!this.lstCountryBINBlocked.Items.Contains(item))
                    lstCountryBIN.Items.Add(item);
            }

            dr.Close();
        }

        protected void lnkSelectAll_Click(object sender, EventArgs e)
        {
            foreach (ListItem item in lstCountryBIN.Items)
            {
                item.Selected = true;
            }
        }

        protected void lnkUnselectAll_Click(object sender, EventArgs e)
        {
            foreach (ListItem item in lstCountryBIN.Items)
            {
                item.Selected = false;
            }

        }

        public bool UpdateBINCountry(ListItem item, bool Enabled)
        {
            try
            {
                DataRisk data = DataAccess.DataRiskDao;

                data.UpdateMerchantBINCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, Enabled, UserSessions.CurrentUser.UserName,this.StatusID);

                return true;
            }
            catch (Exception exc)
            {
                throw exc;
            }
        }

        public bool UpdateBINCountries()
        {
            try
            {
                DataRisk data = DataAccess.DataRiskDao;

                foreach (ListItem item in lstCountryBIN.Items)
                {
                    data.UpdateMerchantBINCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, false, UserSessions.CurrentUser.UserName, this.StatusID);
                }

                foreach (ListItem item in lstCountryBINBlocked.Items)
                {
                    data.UpdateMerchantBINCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, true, UserSessions.CurrentUser.UserName, this.StatusID);
                }

                return true;
            }
            catch (Exception exc)
            {
                throw exc;
            }
        }

        protected void lbIsCountryBINBlocked_Click(object sender, EventArgs e)
        {
            lbIsCountryBINBlocked.CommandArgument = (!CommonUtility.Util.if_b(lbIsCountryBINBlocked.CommandArgument, false)).ToString();
            lbIsCountryBINBlocked.CssClass = (CommonUtility.Util.if_b(lbIsCountryBINBlocked.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }

    }
}