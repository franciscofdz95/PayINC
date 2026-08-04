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

public partial class frmAchReceipt : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!this.IsPostBack)
        //{
        //    AchTransactionFacade facade = new AchTransactionFacade();
        //    AchTransaction trans = facade.GetAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));


        //    FormBinding.BindObjectToControls(trans, pnlDetails);
        //    AccountName2.Text = trans.AccountName;
        //    Amount.Text = trans.Amount.ToString("c");
        //    MaskedAccountNumber.Text = "********" + CommonFunctions.Right(trans.MaskedAccountNumber, 4);
        //    TransTypeDesc.Text = trans.GetShortTransTypeDesc();

        //    string path = ConfigurationManager.AppSettings["LogoPath"] + trans.MerchantID.ToString() + ".JPG";

        //    if (File.Exists(path))
        //    {
        //        imgLogo.Visible = true;
        //        //imgLogo.ImageUrl = "~/logos/" + trans.MerchantID.ToString() + ".JPG"; 

        //        imgLogo.ImageUrl = "~/FormTransaction/frmLoadLogo.aspx?MerchantID=" + trans.MerchantID.ToString();
        //    }
        //}

        if (!this.IsPostBack)
        {
            if (UserSessions.CurrentMerchant == null)
            {
                Response.Redirect("~/frmLogin.aspx");
            }

            AchTransactionFacade facade = new AchTransactionFacade();
            AchTransaction trans = null;

            long transactionID = 0;
            if (Request.QueryString["TransID"] != null)
            {
                transactionID = long.Parse(Request.QueryString["TransID"]);
            }

            if (transactionID > 0)
            {
                trans = facade.GetAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));
            }
            else
            {
                trans = new AchTransaction()
                {
                    TransID = transactionID,
                    PostedDate = DateTime.Now,
                    CustomerName = "John Doe",
                    TransactionType = PaymentXP.BusinessObjects.TransactionType.Sale,
                    TransTypeID = PaymentXP.BusinessObjects.TransTypeID.ACHCheckingCredit,
                    Amount = Convert.ToDecimal(10.0),
                    ReferenceNumber = "1000",
                    MaskedAccountNumber = "4111********1111",
                    StatusName = "Approved",
                    BillingAddress = "123 Main St",
                    BillingCity = "Los Angeles",
                    BillingState = "CA",
                    BillingZip = "90001",
                    ShippingAddress = "456 This a way",
                    ShippingCity = "New York",
                    ShippingState = "NY",
                    ShippingZip = "10026",
                    NextProcessDate = DateTime.Now.ToString(),
                    BankAccountType = BankAccountType.Checking,
                    RoutingNumber = "021200025",
                    AccountName = "John Doe",
                    PurchaseCode = "002"
                };
            }
            
            this.litEntire.Text = facade.GetReceipt(UserSessions.CurrentMerchant, trans);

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
