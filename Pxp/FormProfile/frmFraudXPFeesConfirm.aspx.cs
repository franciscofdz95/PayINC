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


public partial class frmFraudXPFeesConfirm : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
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

            data.UpdateMerchantAppTransDB(prms);
            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }
       
    protected void btnStart_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormProfile/frmAdvancedFilters.aspx");
    }
}
