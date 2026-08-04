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


public partial class frmRiskSettings : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            LookupHandler.LoadAVSResults(lstAVS);
            LookupHandler.LoadCVV2Results(lstCVV2);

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
        MerchantApp app = DataAccess.DataMerchantAppDao.GetMerchantApp(Convert.ToInt32(merchant.ID), string.Empty);
        FormBinding.BindObjectToControls(app, pnlSettings);

        //if (app.AVSDeclineCodes != string.Empty)
        //    this.SetSelectedListItems(lstAVS, app.AVSDeclineCodes);

        //if (app.CVVDeclineCodes != string.Empty)
        //    this.SetSelectedListItems(lstCVV2, app.CVVDeclineCodes);

        pnlAVS.Visible = app.OverrideAVS;
        pnlCVV2.Visible = app.OverrideCVV2;
        pnlDup.Visible = app.OverrideDuplicateCheck;

        if (pnlAVS.Visible || pnlCVV2.Visible || pnlDup.Visible)
        {
            pnlNoSettings.Visible = false;
            pnlTools.Visible = true;
        }
        else
        {
            pnlNoSettings.Visible = true;
            pnlTools.Visible = false;
        }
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
        btnCancel.Enabled = !btnCancel.Enabled;
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnReset.Enabled = !btnReset.Enabled;

        pnlSettings.Enabled = !pnlSettings.Enabled;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        this.EditMode = true;
        this.FormShow(this.RecordID);
        this.ToggleButtons();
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
        this.FormSave();
    }

    public bool UpdateMerchantAppTransDB()
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;
            string avs = this.GetSelectedListItems(lstAVS);
            string cvv2 = this.GetSelectedListItems(lstCVV2);

            Hashtable prms = new Hashtable();
            //prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
            //prms.Add("@AVSDeclineCodes", avs);
            //prms.Add("@CVVDeclineCodes", cvv2);
            //prms.Add("@DuplicateCheck", DuplicateCheck.Checked);
            //prms.Add("@DuplicateThreshold", DuplicateThreshold.Text);

            //data.UpdateMerchantAppTransDB(prms);
            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }
}
