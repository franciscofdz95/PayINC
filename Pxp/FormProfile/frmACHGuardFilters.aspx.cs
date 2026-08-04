using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class frmACHGuardFilters : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetActiveMenu(WebEnums.eMenu.AG_ACHGuardFilters);

        if (!this.IsPostBack)
        {
            FormShow(UserSessions.CurrentMerchant.ID);
        }

    }

    public override void FormShow(string ID)
    {
        // for these pages, get all filter rules
        DataMerchantApp.GetInstance().FillAllFXPRules(UserSessions.CurrentMerchant);
        DataMerchantApp.GetInstance().FillMerchantAppFXPAll(UserSessions.CurrentMerchant, FraudXPPaymentType.ACH);

        FormHandler.SetControlEditMode(wucACHRiskLevel1, this.EditMode);
    }

    public override bool FormSave()
    {
        bool ret = false;

        if (wucACHRiskLevel1.FormDataCheck())
        {
            wucACHRiskLevel1.FormSave();

            this.EditMode = false;
            wucACHRiskLevel1.EditMode = false;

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

        wucACHRiskLevel1.EditMode = false;

        FormShow("");
        this.Adding = false;

        this.ToggleButtons();

    }

    public override void ToggleButtons()
    {
        btnCancel.Enabled = !btnCancel.Enabled;
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;

        wucACHRiskLevel1.ToggleButtons();

    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        btnCancel.CssClass = btnSave.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        btnEdit.CssClass = btnEdit.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        btnSave.CssClass = btnSave.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        this.EditMode = true;

        wucACHRiskLevel1.EditMode = true;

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