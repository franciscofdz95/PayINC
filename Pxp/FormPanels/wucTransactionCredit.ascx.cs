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
using System.Text.RegularExpressions;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using System.Collections.Generic;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater;

public partial class wucTransactionCredit : System.Web.UI.UserControl
{
    /* ajax code begin */
    public string MAPPING = "";
    public Dictionary<string, string> di = null;

    private void InitAjax()
    {
        this.di = new Dictionary<string, string>();

        this.FillControlMapping(pnlDetails);

        List<string> li = new List<string>();
        foreach (KeyValuePair<string, string> kvp in this.di)
        {
            li.Add(string.Format("\"{0}\":\"{1}\"", kvp.Key, kvp.Value));
        }

        if (li.Count > 0)
        {
            this.MAPPING = string.Format("<script type='text/javascript'> var objMapping = '{{ {0} }}'; </script>", CommonUtility.Util.implode(li, ", "));
        }
    }

    public TransTypeID GetTransactionType()
    {
        if (!string.IsNullOrEmpty(lstTransactionType.SelectedValue))
        {
            return (TransTypeID)Convert.ToInt32(lstTransactionType.SelectedValue);
        }
        else
        {
            return TransTypeID.None;
        }
    }

    public void ResetFields()
    {
        hidCardNumber.Value = string.Empty;
        hidCardExpDate.Value = string.Empty;
        hidRoutingNumber.Value = string.Empty;
        hidAccountNumber.Value = string.Empty;

        hidCustomerID.Value = string.Empty;
        hidCustomerName.Value = string.Empty;
        pnlC.Attributes.Add("visibility", "hidden");

        CardNumber.Text = string.Empty;
        CardExpDate.Text = string.Empty;
        RoutingNumber.Text = string.Empty;
        AccountNumber.Text = string.Empty;

    }

    public void SetTransactionType(PaymentXP.BusinessObjects.TransTypeID eTTID)
    {
        lstTransactionType.SelectedValue = Convert.ToString((int)eTTID);
        TransactionType_SelectedIndexChanged(null, null);
    }

    public void SetProcessDate(DateTime dt)
    {
        NextProcessDate.Text = dt.ToString("MM/dd/yyyy");
    }

    public Control FillControlMapping(Control container)
    {
        foreach (Control Ctrl in container.Controls)
        {
            if (Ctrl.ID != null && Ctrl.ClientID != null && !this.di.ContainsKey(Ctrl.ID))
            {
                if (Ctrl.GetType() == typeof(TextBox))
                {
                    this.di[Ctrl.ID] = Ctrl.ClientID;
                }
                //else if (Ctrl.GetType() == typeof(CheckBox))
                //{
                //    this.di[Ctrl.ID] = Ctrl.ClientID;
                //}
            }

            if (Ctrl.HasControls())
            {
                Control Ctrl2 = FillControlMapping(Ctrl);
                if (Ctrl2 != null)
                {
                    return Ctrl2;
                }

            }
        }

        return null;
    }

    public void DisableCustomerLookup()
    {
        btnLookupCustomer.Enabled = false;
        SearchBox.ReadOnly = true;
        SearchBox.BackColor = System.Drawing.Color.Gainsboro;
        lstTransactionType.Enabled = false;
    }

    /* ajax code end */

    override protected void OnInit(EventArgs e)
    {
        WucCustomers1.GridRowCommand += new wucCustomers.GridRowCommandHandler(GridRowCommand);
        base.OnInit(e);
    }

    private void GridRowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string uid = str[0];

        MerchantFacade facade = new MerchantFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        prms.Add("@UID", uid);

        Customer cust = facade.GetCustomer(prms);
        FormBinding.BindObjectToControls(cust, pnlDetails);

        hidAccountNumber.Value = cust.AccountNumberMask;
        hidRoutingNumber.Value = cust.RoutingNumber;
        hidCardNumber.Value = cust.CardNumberMask;
        hidCardExpDate.Value = cust.CardExpDate;

        CardNumber.Text = cust.CardNumberMask;
        AccountNumber.Text = cust.AccountNumberMask;

        hidCustomerID.Value = cust.CustomerID;
        hidCustomerName.Value = cust.CustomerName;

        if (UserSessions.CurrentMerchant.AccountUpdaterOn)
        {
            CardAccountService cas = new CardAccountService(new CardAccountRepository());
            CardAccount updatedAccount = cas.GetUpdateCardAccount(cust.CardNumber);

            if (updatedAccount != null)
            {
                if (cust.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                    || cust.CardExpDate.Trim() != updatedAccount.UpdatedCardExp)
                {
                    hidCardNumber.Value = updatedAccount.UpdatedCardNumberMask;
                    hidCardExpDate.Value = updatedAccount.UpdatedCardExp;
                    CardNumber.Text = updatedAccount.UpdatedCardNumberMask;                
                }
            }
        }
        
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    public void SetRequiredFields()
    {
        /* required */
        CardCVV2RequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredCVV;
        CardCVV2ReqImg.Visible = UserSessions.CurrentMerchant.RequiredCVV;

        //CustomerNameRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredName;
        //CustomerNameReqImg.Visible = UserSessions.CurrentMerchant.RequiredName;

        BillingAddressRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredAddress;
        BillingAddressReqImg.Visible = UserSessions.CurrentMerchant.RequiredAddress;

        BillingCityRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredCity;
        BillingCityReqImg.Visible = UserSessions.CurrentMerchant.RequiredCity;

        BillingStateRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredState;
        BillingStateReqImg.Visible = UserSessions.CurrentMerchant.RequiredState;

        BillingZipRequireVal.Enabled = UserSessions.CurrentMerchant.RequiredZipcode;
        BillingZipReqImg.Visible = UserSessions.CurrentMerchant.RequiredZipcode;

        BillingCountryRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredCountry;
        BillingCountryReqImg.Visible = UserSessions.CurrentMerchant.RequiredCountry;

        BillingPhoneRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredPhone;
        BillingPhoneReqImg.Visible = UserSessions.CurrentMerchant.RequiredPhone;

        BillingEmailRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredEmail;
        BillingEmailReqImg.Visible = UserSessions.CurrentMerchant.RequiredEmail;

        ReferenceNumberRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredReferenceNo;
        ReferenceNumberReqImg.Visible = UserSessions.CurrentMerchant.RequiredReferenceNo;

        ProductDescRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredOrderDesc;
        ProductDescReqImg.Visible = UserSessions.CurrentMerchant.RequiredOrderDesc;

        PurchaseCodeRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredPurchaseNo;
        PurchaseCodeReqImg.Visible = UserSessions.CurrentMerchant.RequiredPurchaseNo;

        FreightAmountRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredShippingAmt;
        FreightAmountReqImg.Visible = UserSessions.CurrentMerchant.RequiredShippingAmt;

        TaxAmountRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredTaxAmt;
        TaxAmountReqImg.Visible = UserSessions.CurrentMerchant.RequiredTaxAmt;



        /* display */
        //pnlCustomerName.Visible = UserSessions.CurrentMerchant.DisplayName;
        pnlBillingFirstName.Visible = UserSessions.CurrentMerchant.DisplayName;
        pnlBillingLastName.Visible = UserSessions.CurrentMerchant.DisplayName;
        pnlBillingAddress.Visible = UserSessions.CurrentMerchant.DisplayAddress;
        pnlBillingCity.Visible = UserSessions.CurrentMerchant.DisplayCity;
        pnlBillingState.Visible = UserSessions.CurrentMerchant.DisplayState;
        pnlBillingZip.Visible = UserSessions.CurrentMerchant.DisplayZipcode;
        pnlBillingPhone.Visible = UserSessions.CurrentMerchant.DisplayPhone;
        pnlBillingFax.Visible = UserSessions.CurrentMerchant.DisplayPhone;
        pnlBillingCountry.Visible = UserSessions.CurrentMerchant.DisplayCountry;
        pnlBillingEmail.Visible = UserSessions.CurrentMerchant.DisplayEmail;
        pnlSendEmail.Visible = UserSessions.CurrentMerchant.DisplayEmail;
        pnlReferenceNumber.Visible = UserSessions.CurrentMerchant.DisplayReferenceNo;
        pnlProductDesc.Visible = UserSessions.CurrentMerchant.DisplayOrderDesc;
        pnlPurchaseCode.Visible = UserSessions.CurrentMerchant.DisplayPurchaseNo;
        pnlFreightAmount.Visible = UserSessions.CurrentMerchant.DisplayShippingAmt;
        pnlTaxAmount.Visible = UserSessions.CurrentMerchant.DisplayTaxAmt;
        pnlchkTaxIndicator.Visible = UserSessions.CurrentMerchant.DisplayTaxAmt;
        pnlShipping.Visible = UserSessions.CurrentMerchant.DisplayShippingInfo;
        pnlCardCVV2.Visible = UserSessions.CurrentMerchant.DisplayCVV;

        if (UserSessions.CurrentReceiptConfiguration != null)
        {
            SendEmail.Checked = UserSessions.CurrentReceiptConfiguration.EnableCopyToCustomer;
        }   

        MerchantApp app = UserSessions.CurrentMerchant;
        Type objType = app.GetType();

        /* mdf */
        for (int i = 1; i < 21; i++)
        {
            System.Reflection.PropertyInfo req = objType.GetProperty("RequiredMDF" + i.ToString());
            bool breq = Convert.ToBoolean(req.GetValue(app, null));
            RequiredFieldValidator val = (RequiredFieldValidator)pnlDetails.FindControl("CustomInfo" + i.ToString() + "RequiredVal");
            val.Enabled = breq;


            Image img = (Image)pnlDetails.FindControl("CustomInfo" + i.ToString() + "ReqImg");
            img.Visible = breq;


            System.Reflection.PropertyInfo dsp = objType.GetProperty("DisplayMDF" + i.ToString());

            bool bdsp = Convert.ToBoolean(dsp.GetValue(app, null));
            HtmlTableRow pnl = (HtmlTableRow)pnlDetails.FindControl("pnlCustomInfo" + i.ToString());
            pnl.Visible = bdsp;

            System.Reflection.PropertyInfo prop = objType.GetProperty("NameMDF" + i.ToString());
            string str = (prop.GetValue(app, null) == null) ? string.Empty : prop.GetValue(app, null).ToString();

            if (!string.IsNullOrEmpty(str))
            {
                Label lbl = (Label)pnlDetails.FindControl("lblCustomInfo" + i.ToString());
                lbl.Text = str + ":";
                val.ErrorMessage = "Please enter " + str;
            }
        }







    }

    public RadioButtonList lstTransactionType
    {
        get
        {
            if (this.lstTransTypeID.Items.Count == 0)
                LookupHandler.LoadBlindCreditTransTypeIDs(lstTransTypeID);

            return this.lstTransTypeID;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.hidCustomerID.Value == null || this.hidCustomerID.Value == string.Empty)
            this.hidCustomerID.Value = Request[this.hidCustomerID.UniqueID];

        if (this.hidCustomerName.Value == null || this.hidCustomerName.Value == string.Empty)
            this.hidCustomerName.Value = Request[this.hidCustomerName.UniqueID];

        if (!this.IsPostBack)
        {
            if (this.lstTransTypeID.Items.Count == 0)
            {
                LookupHandler.LoadBlindCreditTransTypeIDs(lstTransTypeID);

                if (lstTransTypeID.Items.Count > 0)
                {
                    lstTransTypeID.SelectedIndex = 0;
                    this.ShowPaymentFields();
                }
            }
            this.SetRequiredFields();

            NextProcessDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            WucCustomers1.SetDataSource(new Hashtable(), 10);
        }

        this.InitAjax();


        Label lbS = (Label)pnlDetails.FindControl("lblSearch");

        if (lbS != null)
        {
            switch (UserSessions.CurrentMerchant.SearchField.ToLower())
            {
                case "customerid":
                    lbS.Text = "Search Customer ID:";
                    break;

                case "customername":
                    lbS.Text = "Search Customer Name:";
                    break;

                default:
                    // if nothing is specified, then we just quit.
                    return;
            }
        }
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {


        if (!string.IsNullOrEmpty(hidCustomerID.Value))
        {

            HtmlTableRow p = (HtmlTableRow)pnlDetails.FindControl("pnlC");
            p.Style.Add("visibility", "visible");
            Label lb = (Label)p.FindControl("lblDisplayCustomerID");
            lb.Text = hidCustomerID.Value;

        }
        else
        {
            HtmlTableRow p = (HtmlTableRow)pnlDetails.FindControl("pnlC");
            p.Style.Add("visibility", "hidden");
        }

    }

    public void ShowPaymentFields()
    {
        if (lstTransTypeID.SelectedIndex == -1)
            return;

        switch (lstTransTypeID.SelectedItem.Value)
        {
            case "326":
                pnlCC.Visible = true;
                pnlACH.Visible = false;

                if (CardNumber.Text.Contains("*"))
                {
                    CardNumber.Text = hidCardNumber.Value;
                }

                if (hidAjaxFlag.Value == "1")
                {
                    CardNumber.Text = hidCardNumber.Value;
                    CardExpDate.Text = hidCardExpDate.Value;
                    hidAjaxFlag.Value = "0";
                }

                break;
            case "22":
            case "32":
                pnlCC.Visible = false;
                pnlACH.Visible = true;

                if (AccountNumber.Text.Contains("*"))
                {
                    AccountNumber.Text = hidAccountNumber.Value;
                }

                if (hidAjaxFlag.Value == "1")
                {
                    RoutingNumber.Text = hidRoutingNumber.Value;
                    AccountNumber.Text = hidAccountNumber.Value;
                    hidAjaxFlag.Value = "0";
                }

                if (UserSessions.CurrentMerchant.AchID != 0)
                {
                    Description.Text = UserSessions.CurrentAchMerchant.AchDescrp;
                }

                break;
        }
    }

    protected void TransactionType_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.ShowPaymentFields();
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "showSaveMessage", "<script language='JavaScript'>if(document.getElementById('" + RoutingNumber.ClientID + "') != null) document.getElementById('" + RoutingNumber.ClientID + "').focus(); else document.getElementById('" + CardNumber.ClientID + "').focus();</script>", false);
    }

    public string ValidateDataCC()
    {
        string error = string.Empty;

        if (!string.IsNullOrEmpty(CardExpDate.Text.Trim()))
        {
            if (!CreditCardTransaction.ValidateCreditCardExpDate(CardExpDate.Text))
                error += "Card expiration date has expired or is invalid.<br>";
        }

        if (!string.IsNullOrEmpty(CardNumber.Text.Trim()))
        {
            if (CardNumber.Text.Substring(0, 1) == "3" && CardNumber.Text.Substring(0, 2) != "36") //AMEX Card
            {
                if (!string.IsNullOrEmpty(CardCVV2.Text) && CardCVV2.Text.Length != 4)
                    error += "CVV for AMEX is 4 digit. <br>";
            }
            else
            {
                if (!string.IsNullOrEmpty(CardCVV2.Text) && CardCVV2.Text.Length != 3)
                    error += "CVV for Visa/MasterCard/Discover is 3 digit. <br>";
            }

            if (CardNumber.Text.IndexOf("*") == -1)
            {
                if (!CreditCardTransaction.ValidateCreditCardNumber(CardNumber.Text))
                    error += "Credit card number is invalid. <br>";
            }
        }

        return error;
    }

    public string ValidateDataACH()
    {
        string error = string.Empty;

        if (NextProcessDate.Text != string.Empty)
        {
            if (valProcessDateReq.Enabled && Convert.ToDateTime(NextProcessDate.Text) < DateTime.Today)
                error += "Process Date must be a present date. <br>";
        }

        return error;
    }

    protected void SameAsBilling_CheckedChanged(object sender, EventArgs e)
    {
        pnlShippingInfo.Enabled = !SameAsBilling.Checked;

        if (SameAsBilling.Checked)
        {
            ShippingFirstName.Text = BillingFirstName.Text;
            ShippingLastName.Text = BillingLastName.Text;
            ShippingAddress.Text = BillingAddress.Text;
            ShippingCity.Text = BillingCity.Text;
            ShippingState.Text = BillingState.Text;
            ShippingZip.Text = BillingZip.Text;
            ShippingCountry.Text = BillingCountry.Text;
        }
    }

    protected void btnLookupCustomer_Click(object sender, EventArgs e)
    {
        WebDialogWindow1.Modal = true;
        WebDialogWindow1.InitialLocation = Infragistics.Web.UI.LayoutControls.DialogWindowPosition.Centered;
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    }

    protected void EmailValidation(object source, ServerValidateEventArgs args)
    {
        int invalid_count = 0;
        string last_invalid_email = "";

        string[] arrList = BillingEmail.Text.Trim().Split(new char[] { ',', ';' });

        foreach (string email in arrList)
        {
            string clean_email = email.Trim();
            if (clean_email != "")
            {
                if (!CommonUtility.Util.IsValidEmail(clean_email))
                {
                    last_invalid_email = clean_email;
                    ++invalid_count;
                }
            }
        }

        if (invalid_count == 0)
        {
            args.IsValid = true;
        }
        else
        {
            args.IsValid = false;
            CustomValidator cv = (CustomValidator)source;

            if (invalid_count == 1)
            {

                cv.ErrorMessage = string.Format("The email address {0} is invalid", last_invalid_email);
            }
            else if (invalid_count > 1)
            {
                cv.ErrorMessage = string.Format("One or multiple email address are invalid");
            }
            else
            {
                cv.ErrorMessage = "Unknown Error";
            }
        }
    }

    protected void lblRemove_Click(object sender, EventArgs e)
    {
        hidCustomerID.Value = "";
        pnlC.Style.Add("visibility", "hidden");
    }
}
