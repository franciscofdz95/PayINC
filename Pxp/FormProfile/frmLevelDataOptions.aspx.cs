using System;
using System.Data;
//using System.Drawing;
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
using PaymentXP.WebControls.Editor;
using System.IO;
using System.Collections.Generic;
using PaymentXP.BusinessObjects.PayPal;


public partial class frmLevelDataOptions : frmBaseDataEntry
{
   
    protected void Page_Load(object sender, EventArgs e)
    {

        this.Master.SetActiveMenu(WebEnums.eMenu.P_LevelOptions);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
            if (!UserSessions.CurrentMerchant.L2L3Data)
            {
                Response.Redirect("~/frmNoAccess.aspx");
                return;
            }

            this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
            UserSessions.CurrentMerchant.Clone();
            UserSessions.CurrentMerchant.CloneMerchantApp();
           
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

        MerchantApp app = UserSessions.CurrentMerchant;
        DefaultLevalData1.FormShow("");
    }

    public override void FormClear()
    {
       
    }

    public override bool FormSave()
    {
        bool ret = false;

        if (ret)
        {
            this.Adding = false;
            this.EditMode = false;
            this.ToggleButtons();
        }

        return ret;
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
        return false;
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
