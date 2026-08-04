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

public partial class frmCCReceipt : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction creditCardTransaction = null;
            
            long transactionID = 0;
            if (Request.QueryString["TransID"] != null)
            {
                transactionID = long.Parse(Request.QueryString["TransID"]);
            }

            if (transactionID > 0)
            {
                creditCardTransaction = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));
            }
            else
            {
                lblDescription.Text = "Email Template Preview";
                //Create a fake transaction to display as a demo. Used for Preview Email on Receipt Configuration page.
                creditCardTransaction = new CreditCardTransaction()
                {
                    TransID = transactionID,
                    TransTypeName = "Sale",
                    PostedDate = new DateTime(2000, 1, 1, 7, 0, 0),
                    CustomerName = "John Doe",
                    Amount = Convert.ToDecimal(10.0),
                    ReferenceNumber = "1000",
                    CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16,
                    CardNumber = "1111111111111111",
                    CardNumberMask = "****",
                    AuthCode = "123456",
                    StatusName = "Success",
                    PurchaseCode = "PO123",
                    BillingAddress = "123 Main St",
                    BillingCity = "Los Angeles",
                    BillingState = "CA",
                    BillingZip = "90001",
                    ShippingAddress = "123 Main St",
                    ShippingCity = "Los Angeles",
                    ShippingState = "CA",
                    ShippingZip = "90001"
                };
            }

            string html = facade.GetReceiptCustomerV2(UserSessions.CurrentMerchant, creditCardTransaction, UserSessions.CurrentReceiptConfiguration);
                        
            EmailContent.Text = html;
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
