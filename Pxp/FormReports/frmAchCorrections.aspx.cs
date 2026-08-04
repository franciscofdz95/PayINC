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

public partial class frmAchCorrections : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.FormShow(Request.QueryString["ReturnID"]);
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
        AchTransactionFacade facade = new AchTransactionFacade();
        AchReturn trans = facade.GetAchReturn(UserSessions.CurrentMerchant.ID, Convert.ToInt64(ID));

        FormBinding.BindObjectToControls(trans, pnlDetails);

        Label lblReturnReason = (Label)FormBinding.FindFormControl(pnlDetails, "ReasonDesc");
        lblReturnReason.Text = trans.ReasonDesc;


        //Label lblDateProcessed = (Label)FormBinding.FindFormControl(pnlDetails, "DateProcessed");
        //lblDateProcessed.Text = trans.Processdate;

        Label lblPaymentType = (Label)FormBinding.FindFormControl(pnlDetails, "PaymentType");
        Label lblBankAccountType = (Label)FormBinding.FindFormControl(pnlDetails, "BankAccountType");

        if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(0, 1) == "2")
            lblBankAccountType.Text = "Checking";
        else
            lblBankAccountType.Text = "Savings";

        if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(1, 1) == "2")
            lblPaymentType.Text = "Credit";
        else
            lblPaymentType.Text = "Sale";

        this.CurrentObject = trans;
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        throw new Exception("The method or operation is not implemented.");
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
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = "~/FormReports/frmReturnList.aspx";
        else
            url = Request.QueryString["PostBackURL"].ToString();

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }
}
