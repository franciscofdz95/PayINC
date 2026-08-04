using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Chargebacks;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucChargeback : wucBaseDataEntry
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //load chargeback reasons
                LoadChargebackReasons();
            }

            handleGlobalEnable();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            SetButtonStyles(this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE);
        }

        protected void handleGlobalEnable()
        {

            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("Chargeback"))
                {
                    pnlChargeback.Visible = UserSessions.CurrentMerchant.FraudFilters["Chargeback"].GlobalEnabled;
                }
            }

            this.Visible = pnlChargeback.Visible;
        }

        public override void FormShow(string ID)
        {
            this.FormClear();
        }

        public override void FormClear()
        {

        }

        public override bool FormSave()
        {
            //figure out which filters we need to remove and update the rest first get current rule sets with chargeback filters. 
            //keep in mind we're using the basic version of FXP. this means one rule set can have only on rule. this is significant
            //because if we're not using basic FXP then we'd have to modify the logic in which we save rule sets
            List<int> reasonCodes = GetCurrentMerchantCBReasonCodes();

            //get current selected chargeback reasons
            List<int> selectedCodes = (from t in this.lstSelectedChargeback.Items.Cast<ListItem>()
                                       select int.Parse(t.Value)).ToList<int>();

            //figure out which cb codes we can delete by filtering out
            //the existing cb codes with the selected cb codes. 
            List<int> deleteCodes = reasonCodes.Except(selectedCodes).ToList<int>();

            int actionCode = int.Parse(this.ddlAction.SelectedValue);
            bool enabled = CommonUtility.Util.if_b(lbChargeback.CommandArgument, false);

            //loop through and delete
            foreach (int cbReasonCode in deleteCodes)
            {
                FXPRuleSet rs = FXPConfiguration.GetRuleSetByFilterAndThreshold(UserSessions.CurrentMerchant, FilterType.Chargeback, cbReasonCode.ToString());
                FXPConfiguration.DeleteBasicFXPRule(rs, UserSessions.CurrentUser.UserName);
            }

            //loop through and update 
            foreach (int cbReasonCode in selectedCodes)
            {
                FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.Chargeback, Operator.Equal, cbReasonCode.ToString(), actionCode, enabled, UserSessions.CurrentUser.UserName, true);
            }

            //save all rule sets with chargeback filter types
            return true;
        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }

        public override void FormCancel()
        {
            throw new NotImplementedException();
        }

        public override bool FormDataCheck()
        {
            throw new NotImplementedException();
        }

        public override void ToggleButtons()
        {
            lbChargeback.Enabled = this.EditMode;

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

        private void LoadChargebackReasons()
        {
            List<int> reasonCodes = GetCurrentMerchantCBReasonCodes();

            IEnumerable<ICBUniversalReasonCode> cbType1 = from code in DataCBUniversalCode.UniversalReasonCodes
                                                          where code.Type == ChargebackType.FirstChargeback
                                                          select code;

            //populate merchant selected chargeback reason codes
            IEnumerable<ICBUniversalReasonCode> selectedCodes = from code in cbType1
                                                                where reasonCodes.Contains(code.ReasonID)
                                                                select code;

            this.lstSelectedChargeback.DataSource = selectedCodes;
            this.lstSelectedChargeback.DataTextField = "Name";
            this.lstSelectedChargeback.DataValueField = "ReasonID";
            this.lstSelectedChargeback.DataBind();

            this.lstChargebackReasons.DataSource = cbType1.Except(selectedCodes);
            this.lstChargebackReasons.DataTextField = "Name";
            this.lstChargebackReasons.DataValueField = "ReasonID";
            this.lstChargebackReasons.DataBind();

            //set enable/disable and action configuration. since this is a basic rule (one rule per rule set)
            //it's implied that all rule sets with the chargeback filter will have the sam config for
            //enable/disable and action. knowing this i can grab the first rule set to populate the configuration.
            FXPRuleSet rs = UserSessions.CurrentMerchant.FXPRuleSets.FirstOrDefault(b => b.FXPRules.Count(c => c.Filter == FilterType.Chargeback) > 0);
            
            if (rs != null)
            {
                FXPConfiguration.ShowBasicFXPRule(rs, this.ddlAction, this.lbChargeback, null, this.EditMode);
            }
        }

        private List<int> GetCurrentMerchantCBReasonCodes()
        {
            //get ruleset that has chargeback filters
            IEnumerable<FXPRuleSet> selected = UserSessions.CurrentMerchant.FXPRuleSets.Where(b => b.FXPRules.Count(c => c.Filter == FilterType.Chargeback) > 0);

            List<int> reasonCodes = new List<int>();

            //loop through each rule set to get reason codes associated with the chargeback filter
            foreach (FXPRuleSet rs in selected)
            {
                IEnumerable<int> t = from rule in rs.FXPRules
                                     where rule.Filter == FilterType.Chargeback
                                     select int.Parse(rule.Threshold.ToString());

                reasonCodes.AddRange(t);
            }

            return reasonCodes;
        }

        protected void lbChargeback_Click(object sender, EventArgs e)
        {
            this.lbChargeback.CommandArgument = (!CommonUtility.Util.if_b(this.lbChargeback.CommandArgument, false)).ToString();
            this.lbChargeback.CssClass = (CommonUtility.Util.if_b(this.lbChargeback.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            //get selected chargeback reasons
            IEnumerable<ListItem> addSelected = from t in lstChargebackReasons.Items.Cast<ListItem>() 
                                                where t.Selected 
                                                select t;

            //get chrageback reasons that were not selected
            IEnumerable<ListItem> available = from t in lstChargebackReasons.Items.Cast<ListItem>()
                                              where !t.Selected
                                              select t;

            //union the selected chargeback reasons with existing merchant selected chargeback reasons
            //and create a new instance of the union
            List<ListItem> selected = lstSelectedChargeback.Items.Cast<ListItem>().Union(addSelected).OrderBy(p => p.Text).ToList<ListItem>();

            this.lstSelectedChargeback.DataSource = selected;
            this.lstSelectedChargeback.DataTextField = "Text";
            this.lstSelectedChargeback.DataValueField = "Value";
            this.lstSelectedChargeback.DataBind();

            this.lstChargebackReasons.DataSource = available.ToList<ListItem>();
            this.lstChargebackReasons.DataTextField = "Text";
            this.lstChargebackReasons.DataValueField = "Value";
            this.lstChargebackReasons.DataBind();
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            //union available chargeback and merchant selected chargeback reason codes and create a new instance of the list
            //so that correctly bind the queried result to the merchant selected chargeback reasons listbox
            List<ListItem> selected = lstSelectedChargeback.Items.Cast<ListItem>().Union(lstChargebackReasons.Items.Cast<ListItem>()).OrderBy(p => p.Text).ToList<ListItem>();

            this.lstSelectedChargeback.DataSource = selected;
            this.lstSelectedChargeback.DataTextField = "Text";
            this.lstSelectedChargeback.DataValueField = "Value";
            this.lstSelectedChargeback.DataBind();

            this.lstChargebackReasons.Items.Clear();
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            //union available chargeback and merchant selected chargeback reason codes and create a new instance of the list
            //so that correctly bind the queried result to the available chargeback reasons listbox
            List<ListItem> availList = lstChargebackReasons.Items.Cast<ListItem>().Union(lstSelectedChargeback.Items.Cast<ListItem>()).OrderBy(p => p.Text).ToList<ListItem>();

            this.lstChargebackReasons.DataSource = availList;
            this.lstChargebackReasons.DataTextField = "Text";
            this.lstChargebackReasons.DataValueField = "Value";
            this.lstChargebackReasons.DataBind();

            this.lstSelectedChargeback.Items.Clear();
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            //get chargeback reasons that were removed from merchant's list
            IEnumerable<ListItem> removeSelected = from t in lstSelectedChargeback.Items.Cast<ListItem>() 
                                                   where t.Selected 
                                                   select t;

            //get chargeback reasons that were not removed from merchant's list
            IEnumerable<ListItem> selected = from t in lstSelectedChargeback.Items.Cast<ListItem>() 
                                             where !t.Selected 
                                             select t;

            //create a new instance of chargeback reasons that were not removed by the merchant
            List<ListItem> selectedList = selected.ToList<ListItem>();

            //union the removed chargeback reasons with available chargeback reasons
            //you do the hokie pokie and you create a new instance of the union
            //and thats what it all about
            List<ListItem> availList = lstChargebackReasons.Items.Cast<ListItem>().Union(removeSelected).OrderBy(p => p.Text).ToList<ListItem>();

            this.lstSelectedChargeback.DataSource = selectedList;
            this.lstSelectedChargeback.DataTextField = "Text";
            this.lstSelectedChargeback.DataValueField = "Value";
            this.lstSelectedChargeback.DataBind();

            this.lstChargebackReasons.DataSource = availList;
            this.lstChargebackReasons.DataTextField = "Text";
            this.lstChargebackReasons.DataValueField = "Value";
            this.lstChargebackReasons.DataBind();
        }

    }
}