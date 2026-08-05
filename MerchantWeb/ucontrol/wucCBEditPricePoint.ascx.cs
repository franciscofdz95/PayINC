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

public partial class ucontrol_wucCBEditPricePoint : wucBaseDataEntry
{
    public enum eButtonMode
    {
        ReadOnly = 1,
        Edit = 2
    }

    public CBRulesetPricePoint _MyCBRulesetPricePoint
    {
        get
        {
            if (Session["MyCBRulesetPricePoint"] == null)
                return null;
            else
                return (CBRulesetPricePoint)Session["MyCBRulesetPricePoint"];
        }
        set { Session["MyCBRulesetPricePoint"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        
        //if (CommonUtility.Util.if_s(Request.QueryString["UID"]) == "")
        //{
        //    this.Adding = true;
        //    this.EditMode = true;
        //    this.FormNew();
        //}
        //else
        //{
        //    this.UID = Request.QueryString["UID"].ToString();

        //    this._MyCBRulesetPricePoint = DataCBRuleset.SelectCBRulesetPricePoint(UserSessions.CurrentMerchant.SettlePlatformMid, this.UID);

        //    this.Adding = false;
        //    this.EditMode = false;

        //    if (!Page.IsPostBack)
        //    {
        //        this.FormShow(this.UID);
        //    }

        //}



        //if (!string.IsNullOrEmpty(this.UID))
        //{
        //        this._MyCBRulesetPricePoint = DataCBRuleset.SelectCBRulesetPricePoint(UserSessions.CurrentMerchant.SettlePlatformMid, this.UID);

        //        this.Adding = false;
        //        this.EditMode = false;

        //        if (!Page.IsPostBack)
        //        {
        //            this.FormShow(this.UID);
        //        }
        //}
    }

    protected void tbrTools_ButtonClicked(object sender, Infragistics.WebUI.WebDataInput.ButtonEventArgs e)
    {
        WebImageButton btn = (WebImageButton)sender;

        string url = string.Empty;
        switch (btn.CommandName)
        {
            //case "Add":
            //    Response.Redirect("~/web/SecureChargebackForms/frmChargebackRulesetEditPricePoint.aspx?Adding=true");
            //    break;

            case "Save":
                if (this.FormSave())
                {
                    this.Adding = false;
                    this.EditMode = false;
                    this.FormShow(this.UID);
                    this.ToggleButtons2(eButtonMode.ReadOnly);
                    Response.Redirect("~/web/SecureChargebackForms/frmChargebackRuleset.aspx");
                }
                break;

            //case "SaveAdd":

            //    if (this.FormSave())
            //    {
            //        Response.Redirect("~/web/SecureChargebackForms/frmChargebackRulesetEditPricePoint.aspx?Adding=true");
            //    }
            //    break;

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
        if (string.IsNullOrEmpty(ID))
        {
            this._MyCBRulesetPricePoint = null;
        }
        else
        {
            this._MyCBRulesetPricePoint = DataCBRuleset.SelectCBRulesetPricePoint(UserSessions.CurrentMerchant.SettlePlatformMid, ID);
        }

        if (this._MyCBRulesetPricePoint != null && ID != "")
        {

            FormHandler.SetControlEditMode(pnlDetails, this.EditMode);

            FormBinding.BindObjectToControls(this._MyCBRulesetPricePoint, pnlDetails);

            ddlPriceOperator.SelectedValue = GetIDByPPO(this._MyCBRulesetPricePoint.PriceOperator);


        }

    }

    public override void FormClear()
    {

        ddlPriceOperator.SelectedValue = null;
        PricePoint.Text = null;
        PricePointMessage.Text = null;
    }

    public CBRulesetPricePoint.ePriceOperator GetPPOByID(string id)
    {
        switch (id)
        {
            case "1":
                return CBRulesetPricePoint.ePriceOperator.LessThan;


            case "2":
                return CBRulesetPricePoint.ePriceOperator.LessThanOrEqualTo;


            case "3":
                return CBRulesetPricePoint.ePriceOperator.EqualTo;


            case "4":
                return CBRulesetPricePoint.ePriceOperator.GreaterThanOrEqualTo;


            case "5":
                return CBRulesetPricePoint.ePriceOperator.GreaterThan;

        }

        return CBRulesetPricePoint.ePriceOperator.NotSet;
    }

    public string GetIDByPPO(CBRulesetPricePoint.ePriceOperator ePO)
    {
        switch (ePO)
        {
            case CBRulesetPricePoint.ePriceOperator.LessThan:
                return "1";


            case CBRulesetPricePoint.ePriceOperator.LessThanOrEqualTo:
                return "2";


            case CBRulesetPricePoint.ePriceOperator.EqualTo:
                return "3";


            case CBRulesetPricePoint.ePriceOperator.GreaterThanOrEqualTo:
                return "4";


            case CBRulesetPricePoint.ePriceOperator.GreaterThan:
                return "5";

        }

        return "";
    }

    public override bool FormSave()
    {
        bool ret = false;

        int rowcount = 0;
        if (this.ValidateData() == true)
        {

            if (this.Adding)
            {
                this._MyCBRulesetPricePoint = new CBRulesetPricePoint();
                FormBinding.BindControlsToObject(this._MyCBRulesetPricePoint, pnlDetails);

                this._MyCBRulesetPricePoint.PriceOperator = GetPPOByID(ddlPriceOperator.SelectedValue);

                rowcount = DataCBRuleset.InsertCBRulesetPricePoint(UserSessions.CurrentMerchant.SettlePlatformMid, this._MyCBRulesetPricePoint);

                if (rowcount != 1)
                {
                    WucMessage1.AddMessageError("Error: Could not insert Ruleset");
                }
                else
                {
                    WucMessage1.AddMessageStatus("New Rule Successfully Added");
                    this.UID = this._MyCBRulesetPricePoint.RecordUID;
                    ret = true;
                }
            }
            else
            {
                FormBinding.BindControlsToObject(this._MyCBRulesetPricePoint, pnlDetails);
                this._MyCBRulesetPricePoint.PriceOperator = GetPPOByID(ddlPriceOperator.SelectedValue);

                rowcount = DataCBRuleset.UpdateCBRulesetPricePoint(UserSessions.CurrentMerchant.SettlePlatformMid, this._MyCBRulesetPricePoint);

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
            Response.Redirect("~/web/SecureChargebackForms/frmChargebackRuleset.aspx");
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
            //btnSaveAdd.Enabled = true;
            //btnAdd.Enabled = false;
        }

        if (eBM == eButtonMode.ReadOnly)
        {
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            btnRefresh.Enabled = true;
            //btnSaveAdd.Enabled = false;
            //btnAdd.Enabled = true;
        }

    }


    protected IEnumerable<string> ValidateForm()
    {
        //if (string.IsNullOrEmpty(RulesetName.Text))
        //{
        //    yield return "Ruleset Name cannot be blank";
        //}

        if (ddlPriceOperator.SelectedValue == "")
        {
            yield return "Please select a Price Operator";
        }

        if (PricePoint.Value == null)
        {
            yield return "Price required";
        }
        else if (Convert.ToDecimal(PricePoint.Value) <= 0m)
        {
            yield return "Invalid Price";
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

