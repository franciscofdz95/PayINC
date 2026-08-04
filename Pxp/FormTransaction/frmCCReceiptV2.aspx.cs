using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

namespace pxp.FormTransaction
{
    public partial class frmCCReceiptV2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!this.IsPostBack)
            {
                if (UserSessions.CurrentMerchant == null)
                {
                    Response.Redirect("~/frmLogin.aspx");
                }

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
                    //lblDescription.Text = "Email Template Preview";
                    //Create a fake transaction to display as a demo. Used for Preview Email on Receipt Configuration page.
                    creditCardTransaction = new CreditCardTransaction()
                    {
                        TransID = transactionID,
                        TransTypeName = "Sale",
                        TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCCharge,
                        PostedDate = DateTime.Now,
                        CustomerName = "John Doe",
                        Amount = Convert.ToDecimal(10.0),
                        ReferenceNumber = "1000",
                        CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16,
                        CardNumber = "4111111111111111",
                        CardNumberMask = "4111111********1111",
                        AuthCode = "123456",
                        StatusName = "Success",
                        BillingAddress = "123 Main St",
                        BillingCity = "Los Angeles",
                        BillingState = "CA",
                        BillingZip = "90001",
                        ShippingAddress = "456 This a way",
                        ShippingCity = "New York",
                        ShippingState = "NY",
                        ShippingZip = "10026",
                        BillingEmail = "JohnDoe@Paysafe.com"
                    };
                }

                PaymentXP.Facade.CreditCardTransactionFacade.eReceiptMedium eRM = CreditCardTransactionFacade.eReceiptMedium.StandardPaper;

                if (CommonUtility.Util.if_b(Request.QueryString["Thermal"], false) == true)
                {
                    eRM = PaymentXP.Facade.CreditCardTransactionFacade.eReceiptMedium.ThermalPaper;
                }

                this.litEntire.Text = facade.GetReceiptCustomerV2(UserSessions.CurrentMerchant, creditCardTransaction, UserSessions.CurrentReceiptConfiguration, eRM);

            }
        }


    }
}