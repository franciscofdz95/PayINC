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

public partial class frmIPGeolocation : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FormHandler.FraudXPSubscriber();

        this.Master.SetActiveMenu(WebEnums.eMenu.FXP_IPGeolocation);

        wucBinIPBlock1.StatusID = 19;
        wucBinIPBlockReview.StatusID = 33;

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

        FormHandler.SetControlEditMode(wucIPGeolocation1, this.EditMode);
        FormHandler.SetControlEditMode(wucIPNegativeList1, this.EditMode);
        FormHandler.SetControlEditMode(wucBinIPBlock1, this.EditMode);
        FormHandler.SetControlEditMode(wucBinIPBlockReview, this.EditMode);

        this.wucIPNegativeList1.SetDataSource();
        //FormHandler.SetControlEditMode(wucDuplicateIPThreshold1, this.EditMode);
    }

    public override bool FormSave()
    {
        bool ret = false;

        if (wucIPGeolocation1.FormDataCheck()
                && wucIPNegativeList1.FormDataCheck()
                && wucBinIPBlock1.FormDataCheck()
                && wucBinIPBlockReview.FormDataCheck()
                //&& wucDuplicateIPThreshold1.FormDataCheck()
            )
        {
            wucIPGeolocation1.FormSave();
            wucIPNegativeList1.FormSave();
            wucBinIPBlock1.FormSave();
            wucBinIPBlockReview.FormSave();
            //wucDuplicateIPThreshold1.FormSave();

            this.EditMode = false;

            wucIPGeolocation1.EditMode = false;
            wucIPNegativeList1.EditMode = false;
            wucBinIPBlock1.EditMode = false;
            wucBinIPBlockReview.EditMode = false;
            //wucDuplicateIPThreshold1.EditMode = false;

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

        wucIPGeolocation1.EditMode = false;
        wucIPNegativeList1.EditMode = false;
        wucBinIPBlock1.EditMode = false;
        wucBinIPBlockReview.EditMode = false;
        //wucDuplicateIPThreshold1.EditMode = false;

        FormShow("");
        this.Adding = false;

        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        btnCancel.Enabled = !btnCancel.Enabled;
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;

        wucIPGeolocation1.ToggleButtons();
        wucIPNegativeList1.ToggleButtons();
        wucBinIPBlock1.ToggleButtons();
        wucBinIPBlockReview.ToggleButtons();
        //wucDuplicateIPThreshold1.ToggleButtons();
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

        wucIPGeolocation1.EditMode = true;
        wucIPNegativeList1.EditMode = true;
        wucBinIPBlock1.EditMode = true;
        wucBinIPBlockReview.EditMode = true;
        //wucDuplicateIPThreshold1.EditMode = true;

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
