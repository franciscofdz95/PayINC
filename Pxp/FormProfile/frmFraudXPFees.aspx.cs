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

public partial class frmFraudXPFees : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            FormShow(UserSessions.CurrentMerchant.ID);
        }

        if (UserSessions.CurrentPrivateLabel != null)
        {
            lblCompanyName.Text = UserSessions.CurrentPrivateLabel.PLCompanyName;
            lblEmail.Text = UserSessions.CurrentPrivateLabel.PLEmail;
            chkAgree.Text = " I hereby authorize " + UserSessions.CurrentPrivateLabel.PLCompanyName + " to withdraw incurred monthly fees from my account as specified above. I further authorize " + UserSessions.CurrentPrivateLabel.PLCompanyName + " to debit my account for such amount allowed by law in the event a debit entry is rejected by the bank. " + UserSessions.CurrentPrivateLabel.PLCompanyName + " reserves the right to terminate any and all products and services upon non-payment of any sum due to " + UserSessions.CurrentPrivateLabel.PLCompanyName + ".";
        }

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
        MerchantFacade facade = new MerchantFacade();
        MerchantApp merchant = facade.GetMerchantApp(UserSessions.CurrentMerchant.MerchantAppUID);
        FormBinding.BindObjectToControls(merchant, pnlDetails);
        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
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
        FormShow(UserSessions.CurrentMerchant.ID);
        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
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

    public bool UpdateMerchantAppTransDB()
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
            prms.Add("@FraudXPOn", 1);
            prms.Add("@FraudXPSubscribedBy", UserSessions.CurrentUser.UserName);
            prms.Add("@FraudXPSubscriberDate", DateTime.Now);

            data.UpdateMerchantAppTransFraudXPDB(prms);

            UserSessions.CurrentMerchant.FraudXPOn = true;
            UserSessions.CurrentMerchant.FraudXPSubscribedBy = UserSessions.CurrentUser.UserName;
            UserSessions.CurrentMerchant.FraudXPSubscriberDate = DateTime.Now;
            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    protected void chkAgree_CheckedChanged(object sender, EventArgs e)
    {
        btnAgree.Enabled = chkAgree.Checked;
    }

    protected void btnCancel_Click1(object sender, EventArgs e)
    {
        Response.Redirect("~/FormHome/frmDesktop.aspx");
    }

    protected void btnAgree_Click(object sender, EventArgs e)
    {
        if (this.UpdateMerchantAppTransDB())
            Response.Redirect("~/FormProfile/frmFraudXPFeesConfirm.aspx");
    }
}
