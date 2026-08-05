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
using System.Collections.Generic;
using System.Text.RegularExpressions;

using Infragistics.WebUI.WebDataInput;

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using System.Text;

public partial class frmMerchantAlerts : frmBaseDataEntry
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            // Fady Massoud 10-20-2017
            // PXP-2958 Pentest ( Application ) - Finding #4 :The Insight web application allowed a non-administrative user to add a new user to the account and to view the Merchant Alerts page.
            bool peform = false;

            peform = UserSessions.CurrentUser.IsInternal;

            if (peform == false)
                peform = UserSessions.CurrentUser.IsSuperUser;

            if (peform == false)
                Response.Redirect("~/frmNoAccess.aspx");

            this.EditMode = false;
            this.FormShow("");
        }
    }

    protected void ddlAgents_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
    }

    public override void FormShow(string ID)
    {
        wucAlerts1.MerchantAppUID = UserSessions.CurrentMerchant.MerchantAppUID;
        wucAlerts1.LoadGrid(this.EditMode);
        FormHandler.SetControlEditMode(wucAlerts1, this.EditMode);
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        if (!this.FormDataCheck())
            return false;

        try
        {
            wucAlerts1.FormSave();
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
        throw new Exception("The method or operation is not implemented.");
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
        FormShow(this.UID);
        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnCancel.Enabled = !btnCancel.Enabled;
    }

    protected void tbrTools_ButtonClicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;

        string url = string.Empty;
        switch (btn.Text)
        {
            case "Add":
                this.FormNew();
                break;

            case "Save":
                if (this.FormSave())
                {
                    this.FormShow(this.UID);
                }
                break;

            case "Refresh":
                this.FormShow(this.UID);
                break;

            case "Cancel":
                this.FormCancel();
                break;

            case "Close":
                break;

            case "Delete":
                break;

            case "Edit":
                this.EditMode = true;
                this.FormShow(this.UID);
                this.ToggleButtons();
                break;

            case "Send":
               // this.SendAlert();
                break;
        }
    }

  }
