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
using System.IO;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class frmRecurringCCReceipt : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction trans = facade.GetCCRecurringTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["RecurID"]));


            FormBinding.BindObjectToControls(trans, pnlDetails);
            FormBinding.BindObjectToControls(trans.Schedule, pnlDetails);
            Amount.Text = trans.Amount.ToString("c");
            AccountName2.Text = trans.CustomerName;
            CardNumberMask.Text = "********" + CommonFunctions.Right(trans.CardNumberMask, 4);

            string path = ConfigurationManager.AppSettings["LogoPath"] + trans.MerchantID.ToString() + ".JPG";

            if (File.Exists(path))
            {
                imgLogo.Visible = true;
                //imgLogo.ImageUrl = "~/logos/" + trans.MerchantID.ToString() + ".JPG"; 

                imgLogo.ImageUrl = "~/FormTransaction/frmLoadLogo.aspx?MerchantID=" + trans.MerchantID.ToString();
            }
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
}
