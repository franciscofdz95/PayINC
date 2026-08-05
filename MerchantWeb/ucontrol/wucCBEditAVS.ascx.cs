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
using PaymentXP.BusinessObjects;
using System.Collections.Generic;
using PaymentXP.DataObjects;
using Infragistics.WebUI.WebDataInput;

public partial class ucontrol_wucCBEditAVS : wucBaseDataEntry
{
    public enum eButtonMode
    {
        ReadOnly = 1,
        Edit = 2
    }

    public CBRulesetAVS MyCBRulesetAVS
    {
        get
        {
            if (Session["MyCBRulesetAVS"] == null)
                return null;
            else
                return (CBRulesetAVS)Session["MyCBRulesetAVS"];
        }
        set { Session["MyCBRulesetAVS"] = value; }

    }


    // works off the UID
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            
        }

        //if (string.IsNullOrEmpty(this.UID))
        //{
        //    //this.Adding = true;
        //    this.EditMode = true;
        //    this.FormNew();
        //}
        //else
        //{
        //    this.MyCBRulesetAVS = DataCBRuleset.SelectCBRulesetAVS(UserSessions.CurrentMerchant.SettlePlatformMid, this.UID);

        //    //this.Adding = false;
        //    this.EditMode = false;

        //    if (!Page.IsPostBack)
        //    {
        //        this.FormShow(this.UID);
        //    }

        //}

        this.Adding = false;
        //this.EditMode = false;
    }

    

    public void InitControl(string UID)
    {
        this.UID = UID;
        this.MyCBRulesetAVS = DataCBRuleset.SelectCBRulesetAVS(UserSessions.CurrentMerchant.SettlePlatformMid, this.UID);
    }

    protected void tbrTools_ButtonClicked(object sender, Infragistics.WebUI.WebDataInput.ButtonEventArgs e)
    {
        WebImageButton btn = (WebImageButton)sender;

        string url = string.Empty;
        switch (btn.CommandName)
        {
            case "Add":
                Response.Redirect("~/SecureMerchantManagementForms/frmMerchantChargebackRulesetEditAVS.aspx?Adding=true");
                break;

            case "Save":
                if (this.FormSave())
                {
                    this.Adding = false;
                    this.EditMode = false;
                    this.FormShow(this.UID);
                    this.ToggleButtons2(eButtonMode.ReadOnly);
                    Response.Redirect(WebUtil.GetMyUrl());
                }
                break;

            case "SaveAdd":

                //if (this.FormSave())
                //{
                //    Response.Redirect(WebUtil.GetMyUrl());
                //}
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
                this.ToggleButtons2(eButtonMode.Edit);

                break;
        }
    }

    public override void FormShow(string ID)
    {
        if (!string.IsNullOrEmpty(ID))
        {
            if (this.MyCBRulesetAVS == null)
            {
                this.MyCBRulesetAVS = DataCBRuleset.SelectCBRulesetAVS(UserSessions.CurrentMerchant.SettlePlatformMid, ID);
            }

            if (this.MyCBRulesetAVS != null)
            {
                FormHandler.SetControlEditMode(pnlDetails, this.EditMode);

                //FormHandler.SetControlEditMode(WucCBRulesetGridAVS1, !this.EditMode);

                FormBinding.BindObjectToControls(this.MyCBRulesetAVS, pnlDetails);

                // get the text description for that particular AVS code.
                string myavs = AVSResponseCode.Text;
                Dictionary<string, string> diAVS = DataGridPaging.GetAVSResponseCodes();
                if (diAVS != null && diAVS.ContainsKey(myavs))
                {
                    AVSResponseCode.Text = diAVS[myavs];
                }

                //if (this.EditMode == true && this.Adding == false)
                //{
                //   // AVSResponseCode.Enabled = false;
                //}
            }
        }
    }

    public override void FormClear()
    {
        AVSMessage.Text = null;
        //AVSResponseCode.SelectedValue = null;
    }

    public override bool FormSave()
    {
        bool ret = false;

        int rowcount = 0;
        if (this.ValidateData() == true)
        {

            if (this.Adding)
            {
                //this.MyCBRulesetAVS = new CBRulesetAVS();
                //FormBinding.BindControlsToObject(this.MyCBRulesetAVS, pnlDetails);

                //rowcount = DataCBRuleset.InsertCBRulesetAVS(UserSessions.CurrentMerchantApp.SettlePlatformMid, this.MyCBRulesetAVS);

                //if (rowcount != 1)
                //{
                //    WucMessage1.AddMessageError("Error: Could not insert Ruleset");
                //}
                //else
                //{
                //    WucMessage1.AddMessageStatus("New Rule Successfully Added");
                //    this.UID = this.MyCBRulesetAVS.RecordUID;
                //    ret = true;
                //}
            }
            else
            {
                FormBinding.BindControlsToObject(this.MyCBRulesetAVS, pnlDetails);


                rowcount = DataCBRuleset.UpdateCBRulesetAVS(UserSessions.CurrentMerchant.SettlePlatformMid, this.MyCBRulesetAVS);

                if (rowcount != 1)
                {
                    
                    WucMessage1.AddMessageError("Error: Could not update Ruleset");
                }
                else
                {
                    // set this to null, so we can force an update.
                    this.MyCBRulesetAVS = null;
                    WucMessage1.AddMessageStatus("Updated Ruleset Successfully");
                    ret = true;
                }
            }
        }
        return ret;
    }

    public override void FormNew()
    {
        ToggleButtons2(eButtonMode.Edit);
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
            this.ToggleButtons2(eButtonMode.ReadOnly);
        }
        else
        {
            Response.Redirect("~/SecureMerchantManagementForms/frmMerchantChargebackRuleset.aspx");
        }
    }

    public override void ToggleButtons()
    {

    }

    public void ToggleButtons2(eButtonMode eBM)
    {
        if (eBM == eButtonMode.Edit)
        {
            btnEdit.Enabled = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            btnRefresh.Enabled = false;
            btnSaveAdd.Enabled = true;
            btnAdd.Enabled = false;

        }

        if (eBM == eButtonMode.ReadOnly)
        {
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            btnRefresh.Enabled = true;
            btnSaveAdd.Enabled = false;
            btnAdd.Enabled = true;
        }

    }


    protected IEnumerable<string> ValidateForm()
    {
        //if (string.IsNullOrEmpty(RulesetName.Text))
        //{
        //    yield return "Ruleset Name cannot be blank";
        //}

        //if (AVSResponseCode.SelectedValue == "")
        if (string.IsNullOrEmpty(AVSResponseCode.Text))
        {
            yield return "Please select an AVS Code";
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
