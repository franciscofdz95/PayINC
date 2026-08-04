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
using System.Collections.Generic;
using PaymentXP.BusinessObjects.PayPal;

public partial class frmProfile : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetActiveMenu(WebEnums.eMenu.P_Profile);

        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
            this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);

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


        // hardcoded for agentid: 1956, Dennis Ideue of PaysafeMobile
        if (merchant.AgentUID.ToUpper() == "95A056DD-30FF-4B9D-82BA-95D44AA0E8C4")
        {
            pnlTransCred.Visible = true;
            MerchantID.Text = merchant.ID;
            MerchantPIN.Text = merchant.MerchantPIN;
        }
        else
        {
            pnlTransCred.Visible = false;
        }

        //// pull info from TransDB.MerchantApps
        Hashtable prms2 = new Hashtable();
        prms2.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        MerchantApp objMA = PaymentXP.DataObjects.DataMerchantApp.GetInstance().GetMerchantApp(prms2);

        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
    }

 
    public override void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetails);
    }

    public override bool FormSave()
    {
        if (!this.FormDataCheck())
            return false;

        try
        {
            this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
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
        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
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
        FormShow(this.RecordID);
        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
    }

  
}
