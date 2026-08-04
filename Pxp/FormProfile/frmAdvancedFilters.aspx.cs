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

public partial class frmAdvancedFilters : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FormHandler.FraudXPSubscriber();

        this.Master.SetActiveMenu(WebEnums.eMenu.FXP_AdvancedFilters);

        wucCardNumberBlockingWhiteList.IsWhiteList = true;
        wucCardNumberBlockingBlackList.IsWhiteList = false;

        wucBinCountryBlock1.StatusID = 19;
        wucBinCountryBlockReview.StatusID = 33;

        if (!this.IsPostBack)
        {

            ///added the page to Control permissions on ManageUser page and so this is not required anymore
            //bool perform = false;

            //perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            //if (perform == false)
            //    Response.Redirect("~/frmNoAccess.aspx");

            this.FormShow("");
        }
    }

    public override void FormShow(string ID)
    {
        // for these pages, get all filter rules
        DataMerchantApp.GetInstance().FillAllFXPRules(UserSessions.CurrentMerchant);
        DataMerchantApp.GetInstance().FillMerchantAppFXPAll(UserSessions.CurrentMerchant);

        FormHandler.SetControlEditMode(wucCardNumberBlockingWhiteList, this.EditMode);
        FormHandler.SetControlEditMode(wucCardNumberBlockingBlackList, this.EditMode);
        FormHandler.SetControlEditMode(wucBinCountryBlock1, this.EditMode);
        FormHandler.SetControlEditMode(wucBinCountryBlockReview, this.EditMode);

        FormHandler.SetControlEditMode(wucVelocityRules1, this.EditMode);
        FormHandler.SetControlEditMode(wucPrepaidCard1, this.EditMode);
        FormHandler.SetControlEditMode(wucDuplicateIPThreshold1, this.EditMode);
        FormHandler.SetControlEditMode(wucChargeback, this.EditMode);
        FormHandler.SetControlEditMode(wucBinBlock1, this.EditMode);

        this.wucCardNumberBlockingBlackList.SetDataSource();
        this.wucCardNumberBlockingWhiteList.SetDataSource();
        this.wucBinBlock1.SetDataSource();
    }

    public override bool FormSave()
    {
        bool ret = false;

        if (wucCardNumberBlockingBlackList.FormDataCheck() && wucCardNumberBlockingWhiteList.FormDataCheck() 
            && wucBinCountryBlock1.FormDataCheck() && wucBinCountryBlockReview.FormDataCheck() 
            && wucVelocityRules1.FormDataCheck() && wucPrepaidCard1.FormDataCheck()
            && wucDuplicateIPThreshold1.FormDataCheck())
        {
            wucCardNumberBlockingWhiteList.FormSave();
            wucCardNumberBlockingBlackList.FormSave();
            wucBinCountryBlock1.FormSave();
            wucBinCountryBlockReview.FormSave();
            wucVelocityRules1.FormSave();
            wucPrepaidCard1.FormSave();
            wucDuplicateIPThreshold1.FormSave();
            wucChargeback.FormSave();
            wucBinBlock1.FormSave();

            this.EditMode = false;

            wucCardNumberBlockingBlackList.EditMode = false;
            wucCardNumberBlockingWhiteList.EditMode = false;
            wucBinCountryBlock1.EditMode = false;
            wucBinCountryBlockReview.EditMode = false;
            wucVelocityRules1.EditMode = false;
            wucPrepaidCard1.EditMode = false;
            wucDuplicateIPThreshold1.EditMode = false;
            wucChargeback.EditMode = false;
            wucBinBlock1.EditMode = false; 

            this.ToggleButtons();
            ret = true;

            wucMessage1.AddMessageStatus("Rules Successfully Saved");
        }

        return ret;
    }

    public override bool FormDataCheck()
    {
        return true;
    }

    public override void FormCancel()
    {
        this.EditMode = false;

        wucCardNumberBlockingBlackList.EditMode = false;
        wucCardNumberBlockingWhiteList.EditMode = false;
        wucBinCountryBlock1.EditMode = false;
        wucBinCountryBlockReview.EditMode = false;
        wucVelocityRules1.EditMode = false;
        wucPrepaidCard1.EditMode = false;
        wucDuplicateIPThreshold1.EditMode = false;
        wucChargeback.EditMode = false;
        wucBinBlock1.EditMode = false;

        FormShow("");
        this.Adding = false;

        this.ToggleButtons();

    }

    public override void ToggleButtons()
    {
        btnCancel.Enabled = !btnCancel.Enabled;
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;

        wucCardNumberBlockingBlackList.ToggleButtons();
        wucCardNumberBlockingWhiteList.ToggleButtons();
        wucBinCountryBlock1.ToggleButtons();
        wucBinCountryBlockReview.ToggleButtons();
        wucVelocityRules1.ToggleButtons();
        wucPrepaidCard1.ToggleButtons();
        wucDuplicateIPThreshold1.ToggleButtons();
        wucChargeback.ToggleButtons();
        wucBinBlock1.ToggleButtons();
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

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        this.EditMode = true;

        wucCardNumberBlockingBlackList.EditMode = true;
        wucCardNumberBlockingWhiteList.EditMode = true;
        wucBinCountryBlock1.EditMode = true;
        wucBinCountryBlockReview.EditMode = true;
        wucVelocityRules1.EditMode = true;
        wucPrepaidCard1.EditMode = true;
        wucDuplicateIPThreshold1.EditMode = true;
        wucChargeback.EditMode = true;
        wucBinBlock1.EditMode = true;

        this.ToggleButtons();
        this.FormShow("");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        this.FormCancel();

        Response.Redirect(WebUtil.GetMyUrl());
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.FormSave())
        {

            this.FormShow("");
        }

        // make sure you update the changelog too!
    }

    public override Label ErrorDisplay
    {
        get { throw new NotImplementedException(); }
    }

    public override Label RecordDisplay
    {
        get { throw new NotImplementedException(); }
    }

    public override Panel DetailPanel
    {
        get { throw new NotImplementedException(); }
    }

    public override Panel NavigationPanel
    {
        get { throw new NotImplementedException(); }
    }

    public override void FormClear()
    {
        throw new NotImplementedException();
    }

    public override void FormNew()
    {
        throw new NotImplementedException();
    }

    public override bool FormDelete()
    {
        throw new NotImplementedException();
    }
}
