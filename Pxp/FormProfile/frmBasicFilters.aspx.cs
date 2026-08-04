using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using System.Text;


public partial class frmBasicFilters : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetActiveMenu(WebEnums.eMenu.FXP_BasicFilters);

        if (!this.IsPostBack)
        {
            bool perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            if (!perform)
                Response.Redirect("~/frmNoAccess.aspx");

            AddReviewOption();
            
            FormShow(UserSessions.CurrentMerchant.ID);
        }

        //this.PreRender += new EventHandler(frmBasicFilters_PreRender);
    }

    private void AddReviewOption()
    {
        //only add Review status if merchant has FraudXP enabled
        if (UserSessions.CurrentMerchant.FraudXPOn)
        {
            this.ddlCVV2N.Items.Add(new ListItem("Review", "33"));
            this.ddlCVV2P.Items.Add(new ListItem("Review", "33"));
            this.ddlCVV2S.Items.Add(new ListItem("Review", "33"));
            this.ddlCVV2U.Items.Add(new ListItem("Review", "33"));

            this.ddlAVSA.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSW.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSZ.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSN.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSU.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSR.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSE.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSS.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSD.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSB.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSP.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSC.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSI.Items.Add(new ListItem("Review", "33"));
            this.ddlAVSG.Items.Add(new ListItem("Review", "33"));

            this.ddlDuplicateCheck.Items.Add(new ListItem("Review", "33"));
        }
    }

    //commented out to fix issue with non-internal users (merchants, agents, etc.) not being
    //able to modify action status per fxp rule
    //protected void frmBasicFilters_PreRender(object sender, EventArgs e)
    //{
    //    if (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsInternal == false)
    //    {
    //        string declineVal = Constants.RESULT_PROVIDER_DENIAL.ToString();

    //        this.ddlCVV2N.SelectedValue = declineVal;
    //        this.ddlCVV2P.SelectedValue = declineVal;
    //        this.ddlCVV2S.SelectedValue = declineVal;
    //        this.ddlCVV2U.SelectedValue = declineVal;

    //        this.ddlAVSA.SelectedValue = declineVal;
    //        this.ddlAVSW.SelectedValue = declineVal;
    //        this.ddlAVSZ.SelectedValue = declineVal;
    //        this.ddlAVSN.SelectedValue = declineVal;
    //        this.ddlAVSU.SelectedValue = declineVal;
    //        this.ddlAVSR.SelectedValue = declineVal;
    //        this.ddlAVSE.SelectedValue = declineVal;
    //        this.ddlAVSS.SelectedValue = declineVal;
    //        this.ddlAVSD.SelectedValue = declineVal;
    //        this.ddlAVSB.SelectedValue = declineVal;
    //        this.ddlAVSP.SelectedValue = declineVal;
    //        this.ddlAVSC.SelectedValue = declineVal;
    //        this.ddlAVSI.SelectedValue = declineVal;
    //        this.ddlAVSG.SelectedValue = declineVal;

    //        //this.ddlDuplicateCheck.SelectedValue = declineVal;

    //        this.ddlCVV2N.Enabled = false;
    //        this.ddlCVV2P.Enabled = false;
    //        this.ddlCVV2S.Enabled = false;
    //        this.ddlCVV2U.Enabled = false;

    //        this.ddlAVSA.Enabled = false;
    //        this.ddlAVSW.Enabled = false;
    //        this.ddlAVSZ.Enabled = false;
    //        this.ddlAVSN.Enabled = false;
    //        this.ddlAVSU.Enabled = false;
    //        this.ddlAVSR.Enabled = false;
    //        this.ddlAVSE.Enabled = false;
    //        this.ddlAVSS.Enabled = false;
    //        this.ddlAVSD.Enabled = false;
    //        this.ddlAVSB.Enabled = false;
    //        this.ddlAVSP.Enabled = false;
    //        this.ddlAVSC.Enabled = false;
    //        this.ddlAVSI.Enabled = false;
    //        this.ddlAVSG.Enabled = false;

    //        //this.ddlDuplicateCheck.Enabled = false;
    //    }
    //}

    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override void FormShow(string ID)
    {
        DataMerchantApp.GetInstance().FillAllFXPRules(UserSessions.CurrentMerchant);
        DataMerchantApp.GetInstance().FillMerchantAppFXPBasic(UserSessions.CurrentMerchant);

        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["CVVDecline"], "N", this.ddlCVV2N, this.lbCVV2N, this.pnlCVV2N);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["CVVDecline"], "P", this.ddlCVV2P, this.lbCVV2P, this.pnlCVV2P);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["CVVDecline"], "S", this.ddlCVV2S, this.lbCVV2S, this.pnlCVV2S);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["CVVDecline"], "U", this.ddlCVV2U, this.lbCVV2U, this.pnlCVV2U);

        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "A", this.ddlAVSA, this.lblAVSA, this.pnlAVSA);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "W", this.ddlAVSW, this.lblAVSW, this.pnlAVSW);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "Z", this.ddlAVSZ, this.lblAVSZ, this.pnlAVSZ);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "N", this.ddlAVSN, this.lblAVSN, this.pnlAVSN);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "U", this.ddlAVSU, this.lblAVSU, this.pnlAVSU);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "R", this.ddlAVSR, this.lblAVSR, this.pnlAVSR);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "E", this.ddlAVSE, this.lblAVSE, this.pnlAVSE);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "S", this.ddlAVSS, this.lblAVSS, this.pnlAVSS);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "D", this.ddlAVSD, this.lblAVSD, this.pnlAVSD);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "B", this.ddlAVSB, this.lblAVSB, this.pnlAVSB);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "P", this.ddlAVSP, this.lblAVSP, this.pnlAVSP);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "C", this.ddlAVSC, this.lblAVSC, this.pnlAVSC);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "I", this.ddlAVSI, this.lblAVSI, this.pnlAVSI);
        this.ShowBasicFilter(UserSessions.CurrentMerchant.FraudFilters["AVSDecline"], "G", this.ddlAVSG, this.lblAVSG, this.pnlAVSG);

        FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["DuplicateCheck"], this.ddlDuplicateCheck, this.lbDuplicateCheck, this.DuplicateThreshold, this.EditMode);

        FormHandler.SetControlEditMode(pnlAVS, this.EditMode);
        FormHandler.SetControlEditMode(pnlCVV2, this.EditMode);
        FormHandler.SetControlEditMode(pnlDup, this.EditMode);
    }

    private void ShowBasicFilter(FXPMerchantFilter filter, string threshold, DropDownList ddList, LinkButton lnkBtn, Panel pnl)
    {
        //FXPMerchantFilter fxp = null;
        FXPRuleSet rs = FXPConfiguration.GetRuleSetByFilterAndThreshold(UserSessions.CurrentMerchant, filter.Filter, threshold);
        
        if (rs != null)
        {
            pnl.Visible = true;

            lnkBtn.CommandArgument = rs.Enabled.ToString();
            lnkBtn.CssClass = (rs.Enabled) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;

            if (!rs.Action.ToString().Equals("0"))
                ddList.SelectedValue = rs.Action.ToString();
        }
        else if (filter != null && filter.GlobalEnabled)
        {
            pnl.Visible = true;
            lnkBtn.CommandArgument = "False";
            lnkBtn.CssClass = FXPConfiguration.CSS_SLIDER_OFF;
            ddList.SelectedValue = "19";
        }
        else
        {
            //need to check to see if filter is enabled
            pnl.Visible = false;

            lnkBtn.CommandArgument = "False";
            lnkBtn.CssClass = FXPConfiguration.CSS_SLIDER_OFF;
        }

        lnkBtn.Enabled = this.EditMode;
    }

    public override void FormClear()
    {
    }

    public override bool FormSave()
    {
        if (!this.FormDataCheck())
            return false;

        this.UpdateMerchantAppTransDB();
        this.EditMode = false;
        this.ToggleButtons();

        return true;
    }

    public override void FormNew()
    {
        this.FormClear();
        this.Adding = true;
        this.EditMode = true;
        this.ToggleButtons();
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        return true;
    }

    public override void FormCancel()
    {
        this.EditMode = false;

        FormShow(UserSessions.CurrentMerchant.ID);

        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        btnCancel.Enabled = !btnCancel.Enabled;
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        btnCancel.CssClass = btnSave.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        btnEdit.CssClass = btnEdit.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        btnSave.CssClass = btnSave.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;

        if (UserSessions.CurrentMerchant != null)
        {

            if (Convert.ToInt32(UserSessions.CurrentMerchant.ID.Trim().ToString()) == Convert.ToInt32(ConfigurationManager.AppSettings["DemoAccount"].Trim().ToString()))
            {
                FormHandler.DisableRequiredControlsDemo(pnlTools, false);

            }
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        this.EditMode = true;
        this.ToggleButtons();
        this.FormShow(UserSessions.CurrentMerchant.ID);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        this.FormCancel();
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        this.FormNew();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.FormSave())
            this.FormShow(UserSessions.CurrentMerchant.ID);
    }

    private void UpdateMerchantAppTransDB()
    {
        SaveBasicFilter(FilterType.CVVDecline, Operator.Equal, "N", this.ddlCVV2N, CommonUtility.Util.if_b(this.lbCVV2N.CommandArgument, false));
        SaveBasicFilter(FilterType.CVVDecline, Operator.Equal, "P", this.ddlCVV2P, CommonUtility.Util.if_b(this.lbCVV2P.CommandArgument, false));
        SaveBasicFilter(FilterType.CVVDecline, Operator.Equal, "S", this.ddlCVV2S, CommonUtility.Util.if_b(this.lbCVV2S.CommandArgument, false));
        SaveBasicFilter(FilterType.CVVDecline, Operator.Equal, "U", this.ddlCVV2U, CommonUtility.Util.if_b(this.lbCVV2U.CommandArgument, false));

        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "A", this.ddlAVSA, CommonUtility.Util.if_b(this.lblAVSA.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "W", this.ddlAVSW, CommonUtility.Util.if_b(this.lblAVSW.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "Z", this.ddlAVSZ, CommonUtility.Util.if_b(this.lblAVSZ.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "N", this.ddlAVSN, CommonUtility.Util.if_b(this.lblAVSN.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "U", this.ddlAVSU, CommonUtility.Util.if_b(this.lblAVSU.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "R", this.ddlAVSR, CommonUtility.Util.if_b(this.lblAVSR.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "E", this.ddlAVSE, CommonUtility.Util.if_b(this.lblAVSE.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "S", this.ddlAVSS, CommonUtility.Util.if_b(this.lblAVSS.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "D", this.ddlAVSD, CommonUtility.Util.if_b(this.lblAVSD.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "B", this.ddlAVSB, CommonUtility.Util.if_b(this.lblAVSB.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "P", this.ddlAVSP, CommonUtility.Util.if_b(this.lblAVSP.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "C", this.ddlAVSC, CommonUtility.Util.if_b(this.lblAVSC.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "I", this.ddlAVSI, CommonUtility.Util.if_b(this.lblAVSI.CommandArgument, false));
        SaveBasicFilter(FilterType.AVSDecline, Operator.Equal, "G", this.ddlAVSG, CommonUtility.Util.if_b(this.lblAVSG.CommandArgument, false));

        FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.DuplicateCheck, Operator.EqualToOrLessThan, this.DuplicateThreshold.Text, this.ddlDuplicateCheck, CommonUtility.Util.if_b(this.lbDuplicateCheck.CommandArgument, false), UserSessions.CurrentUser.UserName);
    }

    private void SaveBasicFilter(FilterType fType, Operator op, string threshold, DropDownList ddl, bool enabled)
    {
        bool saved = false;

        FXPRuleSet rs = FXPConfiguration.GetRuleSetByFilterAndThreshold(UserSessions.CurrentMerchant, fType, threshold);
        
        if (rs != null)
        {
            //update fxp rule set
            rs.Clone();

            rs.Action = Convert.ToInt32(ddl.SelectedValue);
            rs.Enabled = enabled;

            foreach (FXPRule rule in rs.FXPRules)
            {
                rule.Clone();

                if (rule.Filter == fType)
                    rule.Threshold = threshold;
            }
        }
        else
        {
            //insert fxp rule set
            rs = new FXPRuleSet();
            rs.Clone();

            rs.MerchantID = int.Parse(UserSessions.CurrentMerchant.ID);
            rs.Action = Convert.ToInt32(ddl.SelectedValue);
            rs.Enabled = enabled;
            rs.Sequence = 0;

            FXPRule rule = new FXPRule();
            rule.Clone();

            rule.FilterID = (int)fType;
            rule.Threshold = threshold;
            rule.Operator = (byte)op;

            rs.FXPRules.Add(rule);
        }

        saved = DataMerchantApp.GetInstance().SaveMerchantAppFXPRuleSet(rs, UserSessions.CurrentUser.UserName) > 0;

        if (saved)
        {
            this.SaveLog(rs.GetDifferences());

            foreach (FXPRule rule in rs.FXPRules)
            {
                this.SaveLog(rule.GetDifferences());
            }
        }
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

    protected void lnkBtn_Click(object sender, EventArgs e)
    {
        LinkButton lnkBtn = (LinkButton)sender;
        lnkBtn.CommandArgument = (!CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)).ToString();
        lnkBtn.CssClass = (CommonUtility.Util.if_b(lnkBtn.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
    }
    
}
