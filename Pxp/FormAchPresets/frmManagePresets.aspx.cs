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

public partial class frmManagePresets : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetActiveMenu(WebEnums.eMenu.AP_ManagePresets);

        if (!UserSessions.CurrentMerchant.GatewayAllowACH)
            Response.Redirect("~/frmErrorNoAccess.aspx");
        
        pnlTransaction.SetPresetPanel();
 
        if (!this.IsPostBack)
        {
            this.LoadPresets();
        }
    }

    private void LoadPresets()
    {
        grd.DataBind();
        grd.SelectedIndex = 0;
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
        AchTransactionFacade facade = new AchTransactionFacade();

        AchPresetTransaction trans = facade.GetAchPreset (UserSessions.CurrentMerchant.ID, Convert.ToInt64(ID));

        this.CurrentObject = trans;
        FormBinding.BindObjectToControls(trans, pnlDetails);
        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);

        Label txtCustomerID = (Label)pnlTransaction.FindControl("CustomerID");
        Label txtCustomerName = (Label)pnlTransaction.FindControl("CustomerName");
        TextBox txtAccountNumber = (TextBox)pnlTransaction.FindControl("AccountNumber");
        txtAccountNumber.Text = trans.MaskedAccountNumber;

        this.RecordID = trans.TransID.ToString();

        ListHandler.ListFindItem(lstTransTypeID, Convert.ToInt32(trans.TransTypeID).ToString());
   }

    public override void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetails);
    }

    public override bool FormSave()
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        AchPresetTransaction trans = null;

        if (this.Adding)
            trans = new AchPresetTransaction();
        else
            trans = (AchPresetTransaction)this.CurrentObject;

        string acctno = trans.AccountNumber;

        FormBinding.BindControlsToObject(trans, pnlDetails);

        TextBox txtAccountNumber = (TextBox)pnlTransaction.FindControl("AccountNumber");
        if (txtAccountNumber.Text.IndexOf("*") != -1)
            trans.AccountNumber = acctno;
        
        if (this.Adding)
        {
            Label custID = (Label)pnlTransaction.FindControl("CustomerID");
            if (custID.Text.Trim() != string.Empty)
            {
                MerchantFacade facade2 = new MerchantFacade();
                Hashtable prms = new Hashtable();
                prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
                prms.Add("@CustomerID", custID.Text.Trim());

                Customer cust = facade2.GetCustomer(prms);
                trans.AccountNumber = cust.AccountNumber;
            }
        }

        trans.TransTypeID = (TransTypeID)Convert.ToInt32(lstTransTypeID.SelectedItem.Value);
        trans.MerchantID = UserSessions.CurrentMerchant.ID;
        trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
        trans.AchID = UserSessions.CurrentMerchant.AchID;
        trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;

        bool perform = false;

        if (this.Adding)
        {
            perform = facade.AddPreset(trans);
        }
        else
        {
            perform = facade.UpdatePreset(trans);
        }

        if (perform)
        {
            this.EditMode = false;
            this.Adding = false;
            this.LoadPresets();
            this.RecordID = trans.TransID.ToString();
            this.ToggleButtons();
            this.FormShow(this.RecordID);
        }

        return perform;
    }

    public override void FormNew()
    {
        this.FormClear();
        this.Adding = true;
        this.EditMode = true;
        IsEnabled.Checked = true;
        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);

        Label txtCustomerID = (Label)pnlTransaction.FindControl("CustomerID");
        Label txtCustomerName = (Label)pnlTransaction.FindControl("CustomerName");

        this.ToggleButtons();
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        throw new Exception("The method or operation is not implemented.");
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
        btnNew.Enabled = !btnNew.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnReset.Enabled = !btnReset.Enabled;
        pnlGrid.Enabled = !pnlGrid.Enabled;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (grd.Rows.Count == 0)
            return;
       
        this.EditMode = true;
        this.FormShow(this.RecordID);
        this.ToggleButtons();
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (this.RecordID.Equals(string.Empty))
        {
            this.FormClear();
            this.ToggleButtons();
        }
        else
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

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();

        e.InputParameters[0] = prms;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string WalletID = str[0];
        grd.SelectedIndex = ((GridViewRow)lnk.NamingContainer).RowIndex;
        if (e.CommandName == "WalletID")
        {
            this.RecordID = WalletID;
            this.FormShow(this.RecordID);
        }
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkUID = (LinkButton)e.Row.FindControl("lnkWalletID");
            lnkUID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "WalletID").ToString();
        }
    }
}
