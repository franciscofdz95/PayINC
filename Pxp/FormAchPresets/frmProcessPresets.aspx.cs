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
using PaymentXP.Facade;

public partial class frmProcessPresets : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetActiveMenu(WebEnums.eMenu.AP_ProcessPresets );

        if (!this.IsPostBack)
        {
            if (!UserSessions.CurrentMerchant.GatewayAllowACH)
                Response.Redirect("~/frmErrorNoAccess.aspx");

            this.LoadPayments();
        }
    }

    private void LoadPayments()
    {
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
    }

    protected void btnExportPDF_Click(object sender, EventArgs e)
    {
    }

    protected void btnProcess_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
        {
            if (this.FormSave())
            {
                Session["frmProcessPresetsConfirmation_PostBackURL"] = "~/FormAchPresets/frmProcessPresets.aspx";
                Response.Redirect("~/FormAchPresets/frmProcessPresetsConfirmation.aspx?PostBackURL=~/FormAchPresets/frmProcessPresets.aspx");
            }
        }
        else
        {
            lblError.Text = "Please enter preset amount";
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
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        AchPresetTransaction trans = new AchPresetTransaction();
        AchTransactionFacade facade = new AchTransactionFacade();

        trans.MerchantID = UserSessions.CurrentMerchant.ID;
        trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
        trans.AchID = UserSessions.CurrentMerchant.AchID;
        trans.UserUpdated = UserSessions.CurrentUser.UserName;

        try
        {
            foreach (GridViewRow row in grd.Rows)
            {
                trans.TransID = Convert.ToInt64(grd.DataKeys[row.RowIndex].Values["WalletID"].ToString());

                string amt = ((TextBox)row.Cells[5].FindControl("txtAmount")).Text;
                string dt = ((TextBox)row.Cells[5].FindControl("txtProcessDate")).Text;

                if (String.IsNullOrEmpty(amt))
                {
                    trans.Amount = Convert.ToDecimal(0);
                    trans.NextProcessDate = string.Empty;
                }
                else
                {
                    trans.Amount = Convert.ToDecimal(amt);
                    trans.NextProcessDate = dt;
                }


                facade.UpdatePresetAmount(trans);
            }
            return true;
        }
        catch (Exception exc)
        {
            return false;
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
        bool Dirty = false;

        foreach (GridViewRow row in grd.Rows)
        {

            string amt = ((TextBox)row.Cells[5].FindControl("txtAmount")).Text;

            if (!String.IsNullOrEmpty(amt))
            {
                Dirty = true;
                break;

            }

        }

        return Dirty;
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }
    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@IsEnabled", 1);

        e.InputParameters[0] = prms;
    }   

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:       
                TextBox txt = (TextBox)e.Row.FindControl("txtProcessDate");
                txt.Text = DateTime.Today.ToString("MM/dd/yyyy");
                break;

            default:
                break;
        }
    }
}
