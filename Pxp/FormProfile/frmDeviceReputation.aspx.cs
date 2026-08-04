using System;
using System.Data;
using System.Configuration;
using System.Collections;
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

public partial class frmDeviceReputation : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FormHandler.FraudXPSubscriber();
        //((HyperLink)this.Master.FindControl("lnkDeviceReputation")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.FXP_DeviceReputation);

        if (!this.IsPostBack)
        {

            bool perform = false;

            perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            if (perform == false)
                Response.Redirect("~/frmNoAccess.aspx");

            this.FormShow(UserSessions.CurrentMerchant.ID);

            Session["EnableDeviceBlocking"] = ((CheckBox)WucDeviceBlocking1.FindControl("EnableDeviceBlocking")).Checked;
            Session["EnableDuplicateDeviceThreshold"] = EnableDuplicateDeviceThreshold.Checked;
            Session["DuplicateDeviceThreshold"] = DuplicateDeviceThreshold.Text;

            string deviceResults = string.Empty;
            if (DeviceDeclineResult.Checked)
                deviceResults += "DR";
            Session["DeviceDeclineCodes"] = deviceResults;

        }
    }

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
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        MerchantApp app = DataAccess.DataMerchantAppDao.GetMerchantApp(prms);
        FormBinding.BindObjectToControls(app, pnlSettings);
        pnlDeviceBlocking1.Enabled = this.EditMode;

        DeviceDeclineResult.Checked = app.DeviceDeclineCodes.IndexOf("D") != -1;
        DeviceReviewResult.Checked = app.DeviceDeclineCodes.IndexOf("R") != -1;

        WucDeviceBlocking1.FormShow();

        FormHandler.SetControlEditMode(Panel1, this.EditMode);
        FormHandler.SetControlEditMode(Panel2, this.EditMode);

        CheckBox EnableDeviceBlocking = (CheckBox)WucDeviceBlocking1.FindControl("EnableDeviceBlocking");
        EnableDeviceBlocking.Enabled = this.EditMode;

        //MasterPageTransactions myMasterObj = (MasterPageTransactions)this.Master;
        //((Panel)myMasterObj.FindControl("pnlMenu")).Enabled = !this.EditMode;
    }

    public override void FormClear()
    {
    }

    public override bool FormSave()
    {
        if (!this.FormDataCheck())
            return false;

        try
        {
            this.UpdateMerchantAppTransDB();
            this.EditMode = false;
            this.ToggleButtons();

            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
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
        this.FormShow(UserSessions.CurrentMerchant.ID);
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
        btnCancel.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
        btnEdit.CssClass = btnEdit.Enabled ? "button" : "buttondisabled";
        btnSave.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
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

    public string GetSelectedListItems(ListControl lst)
    {
        string selected = string.Empty;
        foreach (ListItem item in lst.Items)
        {
            if (item.Selected)
                selected += item.Value;
        }
        return selected;
    }

    public string SetSelectedListItems(ListControl lst, string selected)
    {
        for (int i = 0; i < selected.Length; i++)
        {
            ListItem item = lst.Items.FindByValue(selected.Substring(i, 1));
            if (item != null)
                item.Selected = true;
        }
        return selected;
    }

    public bool UpdateMerchantAppTransDB()
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);

            string deviceResults = string.Empty;

            if (DeviceDeclineResult.Checked)
                deviceResults += "DR";

            //if (DeviceDeclineResult.Checked)
            //    deviceResults += "D";

            //if (DeviceReviewResult.Checked)
            //    deviceResults += "R";

            //prms.Add("@DeviceDeclineCodes", deviceResults);
            //prms.Add("@EnableDuplicateDeviceThreshold", EnableDuplicateDeviceThreshold.Checked);
            //prms.Add("@DuplicateDeviceThreshold", DuplicateDeviceThreshold.Text);

            //CheckBox EnableDeviceBlocking = (CheckBox)WucDeviceBlocking1.FindControl("EnableDeviceBlocking");
            //prms.Add("@EnableDeviceBlocking", EnableDeviceBlocking.Checked);
            //data.UpdateMerchantAppTransDB(prms);
            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public string GetChangedValues()
    {
        StringBuilder sb = new StringBuilder();

        CheckBox chk = new CheckBox();
        chk.Checked = (Boolean)Session["EnableDeviceBlocking"];

        if (chk != null)
            sb.Append(LogIfDifferent("Enable Device Blocking", chk.Checked.ToString(), ((CheckBox)WucDeviceBlocking1.FindControl("EnableDeviceBlocking")).Checked.ToString()));

        chk = new CheckBox();
        chk.Checked = (Boolean)Session["EnableDuplicateDeviceThreshold"];

        if (chk != null)
            sb.Append(LogIfDifferent("Enable Duplicate Device Threshold", chk.Checked.ToString(), EnableDuplicateDeviceThreshold.Checked.ToString()));
        
        TextBox txt = new TextBox();
        txt.Text = Session["DuplicateDeviceThreshold"].ToString();

        if (txt != null)
            sb.Append(LogIfDifferent("Duplicate Device Threshold", txt.Text, DuplicateDeviceThreshold.Text));

        string deviceResults = string.Empty;
        if (DeviceDeclineResult.Checked)
            deviceResults += "DR";

        sb.Append(LogIfDifferent("Device Decline Codes", Session["DeviceDeclineCodes"].ToString(), deviceResults));

        return sb.ToString();

    }

    public string LogIfDifferent(string PropertyName, string CloneValue, string OriginalValue)
    {
        if (CloneValue.Trim() != OriginalValue.Trim())
        {
            return (CommonUtility.Formatting.GetLogItemFormatted(PropertyName, CloneValue, OriginalValue));
        }
        else
        {
            return string.Empty;
        }
    }

}
