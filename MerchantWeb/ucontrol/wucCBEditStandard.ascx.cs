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
using Infragistics.WebUI.WebDataInput;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class ucontrol_wucCBEditStandard : wucBaseDataEntry
{


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.Adding = false;
            this.EditMode = false;
        }
    }

    protected void tbrTools_ButtonClicked(object sender, Infragistics.WebUI.WebDataInput.ButtonEventArgs e)
    {
        WebImageButton btn = (WebImageButton)sender;

        string url = string.Empty;
        switch (btn.CommandName)
        {

            case "Add":
                //Response.Redirect("~/SecureMerchantManagementForms/frmMerchantChargebackRulesetEditStandard.aspx?Adding=true");
                break;

            case "Save":
                if (this.FormSave())
                {
                    this.Adding = false;
                    this.EditMode = false;
                    this.FormShow(this.UID);
                    this.ToggleButtons();
                    //Response.Redirect("~/SecureMerchantManagementForms/frmMerchantChargebackRulesetEditStandard.aspx?Adding=false&UID=" + this.UID);
                }
                break;

            case "SaveAdd":

                if (this.FormSave())
                {
                    //Response.Redirect("~/SecureMerchantManagementForms/frmMerchantChargebackRulesetEditStandard.aspx?Adding=true");
                }
                break;


            case "Refresh":
                if (!string.IsNullOrEmpty(this.UID))
                {
                    this.FormShow(this.UID);
                }
                break;

            case "Cancel":
                this.FormCancel();
                break;

            case "Edit":

                this.EditMode = true;
                if (!string.IsNullOrEmpty(this.UID))
                {
                    this.FormShow(this.UID);
                }
                this.ToggleButtons();

                break;
        }
    }

    public override void FormShow(string ID)
    {
        this.UID = ID;

        CBRulesetStandard obj = DataCBRuleset.SelectCBRulesetStandard(UserSessions.CurrentMerchant.SettlePlatformMid, this.UID);
        this.CurrentObject = obj;
        if (obj != null && ID != "")
        {
            FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
            
            FormBinding.BindObjectToControls(obj, pnlDetails);
            
            CBReasonCodes objCBR = LookupTableHandler.GetCBReasonCode(obj.CBReasonCodeID);

            litDetails.Text = objCBR.ChargebackDetails;
            litDispute.Text = objCBR.ChargebackInstructions;

            CBReasonCodeID.Text = String.Format("{0} - {1}", CBReasonCodeID.Text, objCBR.description);

            switch (CardTypeID.Text)
            {
                case "1":
                    CardTypeID.Text = "Visa";
                    break;

                case "2":
                    CardTypeID.Text = "MasterCard";
                    break;

                case "4":
                    CardTypeID.Text = "Discover";
                    break;
            }

           
        }
    }

    public override void FormClear()
    {
       
        StandardMessage.Text = null;
    }

    public override bool FormSave()
    {
        bool ret = false;

        int rowcount = 0;
        if (this.ValidateData() == true)
        {

            if (this.Adding)
            {
                //this._MyCBRulesetStandard = new CBRulesetStandard();
                //FormBinding.BindControlsToObject(this._MyCBRulesetStandard, pnlDetails);
                //rowcount = DataCBRuleset.InsertCBRulesetStandard(UserSessions.CurrentMerchantApp.SettlePlatformMid, this._MyCBRulesetStandard);

                //if (rowcount != 1)
                //{
                //    WucMessage1.AddMessageError("Error: Could not insert Ruleset");
                //}
                //else
                //{
                //    WucMessage1.AddMessageStatus("New Rule Successfully Added");
                //    this.UID = this._MyCBRulesetStandard.RecordUID;
                //    ret = true;
                //}
            }
            else
            {
                CBRulesetStandard obj = (CBRulesetStandard)this.CurrentObject;
                FormBinding.BindControlsToObject(obj, pnlDetails);
                rowcount = DataCBRuleset.UpdateCBRulesetStandard(UserSessions.CurrentMerchant.SettlePlatformMid, obj);

                if (rowcount != 1)
                {
                    WucMessage1.AddMessageError("Error: Could not update Ruleset");
                }
                else
                {
                    WucMessage1.AddMessageStatus("Updated Ruleset Successfully");
                    ret = true;
                }
            }
        }
        return ret;
    }

    public override void FormNew()
    {
        this.ToggleButtons();
        this.EditMode = true;
        this.Adding = true;
    }

    public override bool FormDelete()
    {
        bool ret = false;
        return ret;
    }

    public override bool FormDataCheck()
    {
        bool ret = false;
        return ret;
    }

    public override void FormCancel()
    {
        if (this.Adding == false)
        {
            this.EditMode = false;
            if (!string.IsNullOrEmpty(this.UID))
            {
                FormShow(this.UID);
            }
            this.Adding = false;
            this.ToggleButtons();
        }
        else
        {
            Response.Redirect("~/SecureMerchantManagementForms/frmMerchantChargebackRuleset.aspx");
        }
    }

    public override void ToggleButtons()
    {
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnCancel.Enabled = !btnCancel.Enabled;
        btnRefresh.Enabled = !btnRefresh.Enabled;
        btnSaveAdd.Enabled = !btnSaveAdd.Enabled;
        btnAdd.Enabled = !btnAdd.Enabled;
    }

    protected IEnumerable<string> ValidateForm()
    {
       if (string.IsNullOrEmpty(CardTypeID.Text))
        {
            yield return "Card Type Required";
        }
    }

    protected bool ValidateData()
    {
        int error_count = 0;

        foreach (string str in this.ValidateForm())
        {
            WucMessage1.AddMessageError(str);
            ++error_count;
        }

        return (error_count > 0) ? false : true;
    }
}
