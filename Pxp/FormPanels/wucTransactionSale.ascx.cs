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
using PaymentXP.DataObjects;
using System.Collections.Generic;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater;

public partial class wucTransactionSale : System.Web.UI.UserControl
{

    private bool _AuthOnly = false;

    public bool AuthOnly
    {
        get { return _AuthOnly; }
        set { _AuthOnly = value; }
    }

    /// <summary>
    /// this flag allows the form that using this control to show/hide the descriptor row.
    /// </summary>
    public bool ShowDescriptor
    {
        get { return trDescriptor.Visible; }
        set { trDescriptor.Visible = value; }
    }

    //public delegate void GridRowCommandHandler2(object sender, GridViewCommandEventArgs e, bool L2L3Qualified);
    //public event GridRowCommandHandler2 GridRowCommand2;

    public delegate void GridRowCommandHandler1(object sender, GridViewCommandEventArgs e, decimal total, GridViewRow grdRow);
    public event GridRowCommandHandler1 GridRowCommand1;

    void pnlLevelData_GridRowCommand(object sender, GridViewCommandEventArgs e, decimal total, GridViewRow grdRow)
    {
        if (this.GridRowCommand1 != null)
        {
            this.GridRowCommand1(sender, e, total, grdRow);
        }
    }

    public bool setReadOnly
    {
        get { if (ViewState["ReadOnly"] != null) return (bool)ViewState["ReadOnly"]; else return false; }
        set { ViewState["ReadOnly"] = value; }

    }

    /* ajax code begin */
    public string MAPPING = "";
    public Dictionary<string, string> di = null;

    public string vsPayPalBillingID
    {
        get
        {
            if (ViewState["vsPayPalBillingID"] == null)
            {
                return null;
            }
            else
            {
                return (string)ViewState["vsPayPalBillingID"];
            }

        }
        set { ViewState["vsPayPalBillingID"] = value; }
    }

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

        CardDesc.Text = string.Empty;
        pnlLevelData.FormShow(new CreditCardTransaction());
        pnlLevelData.SetDefaultValues();
        pnlLevelData.DisableAllValidations();
        Desc.Attributes.Add("style", "display:none;");
        dvLevelData.Attributes.Add("style", "display:none;");
        hidIsPurchaseCard.Value = "";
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

    /* ajax code end */

    public string TransPanelID
    {
        get
        {
            return pnlDetails.ClientID;
        }
    }

    override protected void OnInit(EventArgs e)
    {

        pnlLevelData.GridRowCommand += pnlLevelData_GridRowCommand;

        WucCustomers1.GridRowCommand += new wucCustomers.GridRowCommandHandler(GridRowCommand);
        base.OnInit(e);

        if (UserSessions.CurrentMerchant == null)
        {
            if (UserSessions.CurrentUser != null && (UserSessions.CurrentUser.IsCorporateAccount || UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsInternal))
            {
                Response.Redirect("~/FormProfile/frmSelectMerchant.aspx");
            }
            else
            {
                Response.Redirect("~/frmlogin.aspx");
            }
        }


        if (lstTransactionType.Items.Count == 0)
        {

            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.GatewayAllowPayPal)
            {
                LookupHandler.LoadSaleTransTypeIDs(lstTransTypeID, this.vsPayPalBillingID);
            }
            else
            {
                LookupHandler.LoadSaleTransTypeIDs(lstTransTypeID, null);
            }

            if (lstTransTypeID.Items.Count > 0)
            {
                lstTransTypeID.SelectedIndex = 0;
                this.ShowPaymentFields();
            }
        }

        if (this.AuthOnly && lstTransactionType.Items.Count > 0 && lstTransactionType.Items.FindByValue("310") != null)
        {
            // if auth only, then we only display auth

            lstTransactionType.Items.Clear();
            lstTransactionType.Items.Add(new ListItem("Credit Card Authorization Only", "310"));
            lstTransactionType.SelectedValue = "310";


        }

    }

    public void DisableCustomerLookup()
    {
        SetCustomerLookUp(false, true, false);
    }

    public void SetCustomerLookUp(bool enableLookup, bool searchReadOnly, bool enableTransList)
    {
        btnLookupCustomer.Enabled = enableLookup;
        SearchBox.ReadOnly = searchReadOnly;
        SearchBox.BackColor = System.Drawing.Color.Gainsboro;
        lstTransactionType.Enabled = enableTransList;
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(hidCustomerID.Value))
        {

            HtmlTableRow p = (HtmlTableRow)pnlDetails.FindControl("pnlC");
            p.Style.Add("visibility", "visible");
            Label lb = (Label)p.FindControl("lblDisplayCustomerID");
            lb.Text = string.Format("{0}", hidCustomerID.Value);

        }
        else
        {
            HtmlTableRow p = (HtmlTableRow)pnlDetails.FindControl("pnlC");
            p.Style.Add("visibility", "hidden");
        }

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

        if (cust != null)
        {
            FormBinding.BindObjectToControls(cust, pnlDetails);

            switch (UserSessions.CurrentMerchant.SearchField.ToLower())
            {
                case "customerid":
                    SearchBox.Text = cust.CustomerID;
                    break;

                case "customername":
                    SearchBox.Text = cust.CustomerName;
                    break;
            }

            hidAccountNumber.Value = cust.AccountNumberMask;
            hidRoutingNumber.Value = cust.RoutingNumber;
            hidCardNumber.Value = cust.CardNumberMask;
            hidCardExpDate.Value = cust.CardExpDate;

            CardNumber.Text = cust.CardNumberMask;
            AccountNumber.Text = cust.AccountNumberMask;

            hidCustomerID.Value = cust.CustomerID;
            hidCustomerName.Value = cust.CustomerName;

            // check for updated cardnumber and updated exp date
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
        }

        /* use descriptor from profile*/
        if (UserSessions.CurrentMerchant.AchID != 0)
            Description.Text = UserSessions.CurrentAchMerchant.AchDescrp;

        pnlLevelData.SetDefaultValues();

        if (UserSessions.CurrentMerchant == null || UserSessions.CurrentMerchant.L2L3Data == false)
        {
            dvLevelData.Style.Add("display", "none");
        }

        pnlLevelData.DisableAllValidations();

        if (cust != null)
        {
            ToggleLevelDataSection(cust.L2L3Qualified);
        }

        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    public void ToggleLevelDataSection(bool istrue)
    {
        if (istrue)
        {
            CardDesc.Text = "Purchasing Card";
            Desc.Attributes.Add("style", "display:inline;");
            dvLevelData.Attributes.Add("style", "display:inline;");
            hidIsPurchaseCard.Value = "true";
            pnlLevelData.SetRequiredFields();
        }
        else
        {
            CardDesc.Text = "";
            Desc.Attributes.Add("style", "display:none;");
            dvLevelData.Attributes.Add("style", "display:none;");
            hidIsPurchaseCard.Value = "";
            pnlLevelData.DisableAllValidations();
        }

    }

    public void SetRequiredFields()
    {
        /* required */
        if (!setReadOnly) //for L2/L3 data when we open transaction in readonly mode we don't need this fields to be required.
        {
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
        }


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

        if (!(UserSessions.CurrentMerchant.DisplayReferenceNo || UserSessions.CurrentMerchant.DisplayOrderDesc ||
            UserSessions.CurrentMerchant.DisplayPurchaseNo || UserSessions.CurrentMerchant.DisplayShippingAmt ||
            UserSessions.CurrentMerchant.DisplayTaxAmt || UserSessions.CurrentMerchant.DisplayTaxAmt ||
        UserSessions.CurrentMerchant.DisplayShippingInfo))
        {
            pnlOrder.Visible = false;
        }

        if (UserSessions.CurrentReceiptConfiguration != null)
        {
            ReceiptConfiguration recConfigure = UserSessions.CurrentReceiptConfiguration;

            SendEmail.Checked = recConfigure.EnableCopyToCustomer || recConfigure.EnableCreditToCustomer || recConfigure.EnableVoidToCustomer || recConfigure.EnableDeclinedToCustomer;
            pnlSendEmail.Visible = recConfigure.EnableCopyToCustomer || recConfigure.EnableCreditToCustomer || recConfigure.EnableVoidToCustomer || recConfigure.EnableDeclinedToCustomer;
        }

        MerchantApp app = UserSessions.CurrentMerchant;
        Type objType = app.GetType();

        /* mdf */
        for (int i = 1; i < 21; i++)
        {
            System.Reflection.PropertyInfo req = objType.GetProperty("RequiredMDF" + i.ToString());
            bool breq = Convert.ToBoolean(req.GetValue(app, null));
            RequiredFieldValidator val = (RequiredFieldValidator)pnlDetails.FindControl("CustomInfo" + i.ToString() + "RequiredVal");

            if (!setReadOnly) //for L2/L3 data when we open transaction in readonly mode we don't need this fields to be required.        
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

        pnlLevelData.SetRequiredFields();

    }

    public RadioButtonList lstTransactionType
    {
        get
        {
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
            this.SetRequiredFields();
            pnlLevelData.ReadOnly = false;
            NextProcessDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

            LookupHandler.LoadAvailableCountries(BillingCountry, false);
            LookupHandler.LoadAvailableCountries(ShippingCountry, false);

            if (UserSessions.CurrentMerchant != null)
            {
                if (UserSessions.CurrentMerchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Borgun
                    || UserSessions.CurrentMerchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass)
                {
                    //TO DO: code needs to be able to assign a currency code to a transaction
                    DataAccess.DataRiskDao.LoadAvailableCurrencies(UserSessions.CurrentMerchant);
                    DataAccess.DataRiskDao.SetAvailableCardTypes(UserSessions.CurrentMerchant);

                    //this.BillingCountry.MaxLength = 2;
                    LookupHandler.LoadCurrencies(this.MerchantCurrency, UserSessions.CurrentMerchant);
                    this.pnlCurrency.Visible = true;
                }

                imgVisa.Visible = UserSessions.CurrentMerchant.Visa;
                imgMC.Visible = UserSessions.CurrentMerchant.MasterCard;

                //display amex logo if merchant can process amex or has amex one point enabled
                imgAmex.Visible = UserSessions.CurrentMerchant.AmericanExpress || UserSessions.CurrentMerchant.AmexOP || UserSessions.CurrentMerchant.AmexOB;
                imgDisc.Visible = UserSessions.CurrentMerchant.DiscoverNovus;
            }
        }


        Label lbS = (Label)pnlDetails.FindControl("lblSearch");
        this.InitAjax();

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

        pnlSwipeBtn.Visible = UserSessions.CurrentMerchant.VTCardSwiper;


        //// no transid, so therefore not a rebill, therefore don't show any paypal sale/auth
        //if (string.IsNullOrEmpty(Request["TransID"]))
        //{
        //    // if customerid does not exists, then remove these fields
        //    if (!string.IsNullOrEmpty(Request["CustomerID"]))
        //    {

        //        string customer_id = Request["CustomerID"];

        //        MerchantFacade mf = new MerchantFacade();

        //        Customer c = null;
        //        if (UserSessions.CurrentCustomer == null)
        //        {
        //            Hashtable prms = new Hashtable();
        //            prms.Add("@CustomerID", customer_id);
        //            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        //            c = mf.GetCustomer(prms);
        //            UserSessions.CurrentCustomer = c;
        //        }
        //        else
        //        {
        //            c = UserSessions.CurrentCustomer;
        //        }

        //        if (!(!string.IsNullOrEmpty(c.PayPalBillingID) && c.PayPalBillingID.Length > 5 && !string.IsNullOrEmpty(c.PayPalEmail)))
        //        {
        //            // dont NOT have valid paypal rebill capabilities
        //            RadioButtonList listTTID = (RadioButtonList)pnlCC.FindControl("lstTransTypeID");


        //            if (listTTID.Items.FindByValue(Convert.ToString((int)TransTypeID.PayPalSale)) != null)
        //            {
        //                listTTID.Items.Remove(listTTID.Items.FindByValue(Convert.ToString((int)TransTypeID.PayPalSale)));
        //            }
        //        }


        //    } 


        //}

        if (UserSessions.CurrentMerchant == null || UserSessions.CurrentMerchant.L2L3Data == false)
            dvLevelData.Style.Add("display", "none");

    }

    public void ShowPaymentFields()
    {
        if (lstTransTypeID.SelectedIndex == -1)
            return;

        switch (lstTransTypeID.SelectedItem.Value)
        {
            case "412": // paypal sale
            case "410": // paypal auth
                pnlCC.Visible = false;
                pnlACH.Visible = false;
                pnlPayPal.Visible = true;

                break;

            case "310":
            case "312":
            case "331":
                pnlCC.Visible = true;
                pnlACH.Visible = false;
                pnlPayPal.Visible = false;

                /*
                 * this logic handles the case where:
                 * 
                 * 1) ajax call to pull customer
                 * 2) switch radio buttons for transtype (observe that correct values from customer are pulled)
                 * 3) edit credit card number, putting in all numbers, no asterisks.
                 * 4) switch readio buttons for transtype (observe that the number you just inputted is kept, and not overwritten)
                 * */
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

                trAuthCode.Visible = lstTransTypeID.SelectedItem.Value == "331";


                break;

            case "27":
            case "37":
                pnlCC.Visible = false;
                pnlACH.Visible = true;
                pnlPayPal.Visible = false;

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
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "showSaveMessage", "<script language='JavaScript'>if(document.getElementById('" + RoutingNumber.ClientID + "') != null) document.getElementById('" + RoutingNumber.ClientID + "').focus(); else document.getElementById('" + CardNumber.ClientID + "').focus();</script>", false);

        string myscript = string.Format(@"
            <script language='JavaScript'> 
                if(document.getElementById('{0}') != null) 
                {{
                    document.getElementById('{0}').focus(); 
                }} 
                else if(document.getElementById('{1}') != null) 
                {{
                    document.getElementById('{1}').focus(); 
                }} 
                else if(document.getElementById('{2}') != null) 
                {{ 
                    document.getElementById('{2}').focus(); 
                }}
            </script>", RoutingNumber.ClientID
                      , AuthCode.ClientID
                      , CardNumber.ClientID);

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "showSaveMessage", myscript, false);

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
            //if (CardNumber.Text.Substring(0, 1) == "3" && CardNumber.Text.Substring(0, 2) != "36") //AMEX Card
            //{
            //    if (!string.IsNullOrEmpty(CardCVV2.Text) && CardCVV2.Text.Length != 4)
            //        error += "CVV for AMEX is 4 digit. <br>";
            //}
            //else
            //{
            //    if (!string.IsNullOrEmpty(CardCVV2.Text) && CardCVV2.Text.Length != 3)
            //        error += "CVV for Visa/MasterCard/Discover is 3 digit. <br>";

            //}

            if (CardNumber.Text.IndexOf("*") == -1)
            {
                if (!CreditCardTransaction.ValidateCreditCardNumber(CardNumber.Text))
                    error += "Credit card number is invalid. <br>";
            }
        }

        if (!string.IsNullOrEmpty(BillingEmail.Text))
        {
            BillingEmail.Text = BillingEmail.Text.Replace(",", ";");

            string[] emails = BillingEmail.Text.Split(new char[] { ';' });

            foreach (string email in emails)
            {
                string expresion = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
                if (!Regex.IsMatch(email, expresion))
                {
                    error += email + " is an invalid email address";
                    break;
                }
            }
        }

        // if we allow the merchant to override the descriptor, then we must at least
        // perform validtion on the format of the descriptor.
        if (UserSessions.CurrentMerchant.AllowDescriptorOverride)
        {
            if (!CreditCardTransactionFacade.IsValidDescriptor(Descriptor.Text, UserSessions.CurrentMerchant))
            {
                error += "Invalid Descriptor<br />";
            }
        }


        return error;
    }

    protected void cvAuthCode_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = true;
        if (AuthCode.Visible == true && this.lstTransTypeID.SelectedValue == Convert.ToString((int)TransTypeID.CCCaptureOnly))
        {
            if (!CommonUtility.Validation.IsAlphaNumeric(AuthCode.Text))
            {
                cvAuthCode.ErrorMessage = "Auth Code must only contain letters and/or numbers";
                args.IsValid = false;
            }
            else if (AuthCode.Text.Length != 6)
            {
                cvAuthCode.ErrorMessage = "Auth Code must be exactly 6 characters long.";
                args.IsValid = false;
            }
        }
    }

    public string ValidateDataACH()
    {
        string error = string.Empty;

        //by Chandra for the story PXP-10025
        if (UserSessions.CurrentAchMerchant != null)
        {
            string statusuid = UserSessions.CurrentAchMerchant.MerchantStatusUID.ToUpper();

            if (!((statusuid == Constants.QUEUESTATUS_MS_RECEIVED || statusuid == Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL || statusuid == Constants.QUEUESTATUS_MS_ACTIVE) &&
                (UserSessions.CurrentAchMerchant.Active)))
            {
                error += "Merchant ACH status is not active";
            }
        }

        if (NextProcessDate.Text != string.Empty)
        {
            if (valProcessDateReq.Enabled && Convert.ToDateTime(NextProcessDate.Text) < DateTime.Today)
                error += "Process Date must be a present date. <br>";
        }

        if (!string.IsNullOrEmpty(BillingEmail.Text))
        {
            BillingEmail.Text = BillingEmail.Text.Replace(",", ";");

            string[] emails = BillingEmail.Text.Split(new char[] { ';' });

            foreach (string email in emails)
            {
                string expresion = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
                if (!Regex.IsMatch(email, expresion))
                {
                    error += email + " is an invalid email address";
                    break;
                }
            }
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
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "showSaveMessage", "<script language='JavaScript'>document.getElementById('" + SameAsBilling.ClientID + "').focus();</script>", false);
    }

    protected void btnLookupCustomer_Click(object sender, EventArgs e)
    {
        WebDialogWindow1.Modal = true;
        WebDialogWindow1.InitialLocation = Infragistics.Web.UI.LayoutControls.DialogWindowPosition.Centered;
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        WucCustomers1.SetDataSource(new Hashtable(), 10);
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

    protected void Button1_Click(object sender, EventArgs e)
    {
        dwSwipe.Modal = true;
        dwSwipe.InitialLocation = Infragistics.Web.UI.LayoutControls.DialogWindowPosition.Centered;
        dwSwipe.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    }

    public void DisableAllValidations()
    {
        RegularExpressionValidator5.Enabled = false;
        RequiredFieldValidator1.Enabled = false;
        RegularExpressionValidator6.Enabled = false;
        RequiredFieldValidator4.Enabled = false;
        RequiredFieldValidator6.Enabled = false;
        valProcessDateValid.Enabled = false;
        valProcessDateReq.Enabled = false;
        RequiredFieldValidator7.Enabled = false;
        cvAuthCode.Enabled = false;
        RequiredFieldValidator2.Enabled = false;
        RequiredFieldValidator3.Enabled = false;
        RegularExpressionValidator3.Enabled = false;
        CardCVV2RequiredVal.Enabled = false;
        RangeValidator1.Enabled = false;
        RequiredFieldValidator5.Enabled = false;
        ReferenceNumberRequiredVal.Enabled = false;
        ProductDescRequiredVal.Enabled = false;
        PurchaseCodeRequiredVal.Enabled = false;
        RangeValidator2.Enabled = false;
        FreightAmountRequiredVal.Enabled = false;
        RangeValidator3.Enabled = false;
        CustomerNameRequiredVal.Enabled = false;
        TaxAmountRequiredVal.Enabled = false;
        BillingAddressRequiredVal.Enabled = false;
        BillingCityRequiredVal.Enabled = false;
        BillingStateRequiredVal.Enabled = false;
        RegularExpressionValidator4.Enabled = false;
        BillingZipRequireVal.Enabled = false;
        BillingCountryRequiredVal.Enabled = false;
        BillingPhoneRequiredVal.Enabled = false;
        cvBillingEmail.Enabled = false;
        BillingEmailRequiredVal.Enabled = false;
        CustomInfo1RequiredVal.Enabled = false;
        CustomInfo2RequiredVal.Enabled = false;
        CustomInfo3RequiredVal.Enabled = false;
        CustomInfo4RequiredVal.Enabled = false;
        CustomInfo5RequiredVal.Enabled = false;
        CustomInfo6RequiredVal.Enabled = false;
        CustomInfo7RequiredVal.Enabled = false;
        CustomInfo8RequiredVal.Enabled = false;
        CustomInfo9RequiredVal.Enabled = false;
        CustomInfo10RequiredVal.Enabled = false;
        CustomInfo11RequiredVal.Enabled = false;
        CustomInfo12RequiredVal.Enabled = false;
        CustomInfo13RequiredVal.Enabled = false;
        CustomInfo14RequiredVal.Enabled = false;
        CustomInfo15RequiredVal.Enabled = false;
        CustomInfo16RequiredVal.Enabled = false;
        CustomInfo17RequiredVal.Enabled = false;
        CustomInfo18RequiredVal.Enabled = false;
        CustomInfo19RequiredVal.Enabled = false;
        CustomInfo20RequiredVal.Enabled = false;
        RegularExpressionValidator1.Enabled = false;
        pnlOrder.Visible = false;
    }

    public void FormNew()
    {
        if (pnlLevelData != null && dvLevelData.Style["display"] != "none")
            pnlLevelData.FormNew();
    }


    public string DescriptorValue
    {
        get { return Descriptor.Text; }
        set { Descriptor.Text = value; }
    }
}

