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
using System.Net.Mail;
using System.Collections.Generic;
using PaymentXP.DataObjects;

public partial class wucEmail : System.Web.UI.UserControl
{
    public long TransID
    {
        get
        {
            if (ViewState["TransID"] == null)
                return -1;
            else
                return (long)ViewState["TransID"];
        }
        set { ViewState["TransID"] = value; }
    }

    public decimal Amount
    {
        get
        {
            if (ViewState["Amount"] == null)
                return 0;
            else
                return (decimal)ViewState["Amount"];
        }
        set { ViewState["Amount"] = value; }
    }

    public string ReferenceNumber
    {
        get
        {
            if (ViewState["ReferenceNumber"] == null)
                return "";
            else
                return ViewState["ReferenceNumber"].ToString();
        }
        set { ViewState["ReferenceNumber"] = value; }
    }

    public string CardType
    {
        get
        {
            if (ViewState["CardType"] == null)
                return "";
            else
                return ViewState["CardType"].ToString();
        }
        set { ViewState["CardType"] = value; }
    }

    public string Description
    {
        get
        {
            if (ViewState["Description"] == null)
                return "";
            else
                return ViewState["Description"].ToString();
        }
        set { ViewState["Description"] = value; }
    }

    public event EventHandler EmailSucceeded;

    protected void Page_Load(object sender, EventArgs e)
    {
        this.always_init();

        if (!Page.IsPostBack)
        {
            //this.initialize();
        }
    }

    private void always_init()
    {
        //txtEmailAddress.Text = "";
        //lblStatus.Text = "";
    }

    public void initialize()
    {
        //txtEmailAddress.Text = "";
        lblStatus.Text = "";
    }

    protected void btnSendEmail_Click(object sender, EventArgs e)
    {
        SendEmail(txtEmailAddress.Text);
    }

    public void SendEmail(string EmailAddress)
    {

        lblStatus.Text = "";

        if (CommonUtility.Util.IsValidEmail(EmailAddress) == true)
        {
            string from = ConfigurationManager.AppSettings["EmailFrom"];

            if (UserSessions.CurrentPrivateLabel != null)
            {
                from = UserSessions.CurrentPrivateLabel.PLEmail;
            }

            if (this.CardType == "ACH")
            {
                AchTransactionFacade facade = new AchTransactionFacade();
                AchTransaction tran = facade.GetAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(this.TransID));

                string html = facade.GetReceipt(UserSessions.CurrentMerchant, tran);
                string subject = "Payment Receipt #" + this.TransID.ToString();
                MerchantFacade.SendEmail(subject, "", html, from, EmailAddress, "", "", new Hashtable(), UserSessions.CurrentMerchant.MerchantAppUID, UserSessions.CurrentUser.UserName);

                if (EmailSucceeded != null)
                    EmailSucceeded(this, EventArgs.Empty);
                else
                {
                    txtEmailAddress.Text = string.Empty;
                    lblStatus.Text = "Receipt sent sucessfully!";
                }
            }
            else
            {
                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                CreditCardTransaction tran = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(this.TransID));

                //custom receipt configuration
                ReceiptConfiguration receiptConfiguration = DataReceiptConfiguration.GetActiveReceiptConfiguration(int.Parse(UserSessions.CurrentMerchant.ID));


                if (receiptConfiguration == null)
                {
                    //save new ReceiptConfiguration
                    ReceiptConfiguration form_receiptConfiguration = new ReceiptConfiguration();

                    int zid = int.Parse(UserSessions.CurrentMerchant.ID);

                    DataReceiptConfiguration.InsertReceiptConfiguration
                                                                    (
                                                                        zid,
                                                                        true, //form_receiptConfiguration.EnableCopyToCustomer,
                                                                        true, //form_receiptConfiguration.EnableCopyToMerchant,
                                                                        form_receiptConfiguration.EnableVoidToCustomer,
                                                                        form_receiptConfiguration.EnableVoidToMerchant,
                                                                        form_receiptConfiguration.EnableCreditToCustomer,
                                                                        form_receiptConfiguration.EnableCreditToMerchant,
                                                                        form_receiptConfiguration.EnableDeclinedToCustomer,
                                                                        form_receiptConfiguration.EnableDeclinedToMerchant,
                                                                        true, //form_receiptConfiguration.IncludeSignatureLine,
                                                                        int.Parse(UserSessions.CurrentUser.UserID),
                                                                        form_receiptConfiguration.EmailHeader,
                                                                        form_receiptConfiguration.EmailFooter,
                                                                        form_receiptConfiguration.MerchantEmailCsvTo,
                                                                        form_receiptConfiguration.MerchantEmailCsvCc,
                                                                        form_receiptConfiguration.MerchantEmailCsvBcc,
                                                                        false
                                                                    );

                    // read again.
                    receiptConfiguration = PaymentXP.DataObjects.DataReceiptConfiguration.GetActiveReceiptConfiguration(zid);
                }

                //string html = facade.GetReceiptCustomer(UserSessions.CurrentMerchant, tran, receiptConfiguration);
                string html = facade.GetReceiptCustomerV2(UserSessions.CurrentMerchant, tran, receiptConfiguration, CreditCardTransactionFacade.eReceiptMedium.Email);

                string subject = "Payment Receipt #" + this.TransID.ToString();
                MerchantFacade.SendEmail(subject, "", html, from, EmailAddress, "", "", new Hashtable(), UserSessions.CurrentMerchant.MerchantAppUID, UserSessions.CurrentUser.UserName);

                if (EmailSucceeded != null)
                    EmailSucceeded(this, EventArgs.Empty);
                else
                {
                    txtEmailAddress.Text = string.Empty;
                    lblStatus.Text = "Receipt sent sucessfully!";
                }

            }
        }
        else
        {
            txtEmailAddress.Text = string.Empty;
            lblStatus.Text = "Invalid Email. Email Not Sent.";
        }
    }

}
