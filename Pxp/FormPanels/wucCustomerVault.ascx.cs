using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using System.Net;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater;

public partial class wucCustomerVault : wucBaseDataEntry
{


    public string UrlTransID
    {
        get
        {
            if (ViewState["UrlTransID"] == null)
                return string.Empty;
            else
                return ViewState["UrlTransID"].ToString();
        }
        set { ViewState["UrlTransID"] = value; }
    }

    public string UrlRecurID
    {
        get
        {
            if (ViewState["UrlRecurID"] == null)
                return string.Empty;
            else
                return ViewState["UrlRecurID"].ToString();
        }
        set { ViewState["UrlRecurID"] = value; }
    }

    public string UrlCCACH
    {
        get
        {
            if (ViewState["UrlCCACH"] == null)
                return string.Empty;
            else
                return ViewState["UrlCCACH"].ToString();
        }
        set { ViewState["UrlCCACH"] = value; }
    }


    public bool ShowButtonRow
    {
        get { return pnlButtonRow.Visible; }
        set { pnlButtonRow.Visible = value; }
    }

    public delegate void EventEditMode(bool IsEditing);
    public event EventEditMode event_editmode;

    public delegate void EventFormSave(bool SaveResult, string customer_id);
    public event EventFormSave event_formsave;

    public delegate void EventCustomerDeleted(bool DeleteResult, string customer_id);
    public event EventCustomerDeleted event_customerdeleted;

    //public long CardTokenID
    //{
    //    get { return Convert.ToInt64(ViewState["CardTokenID"] ?? 0); }
    //    set { ViewState["CardTokenID"] = value; }
    //}

    public int MerchantID
    {
        get { return (UserSessions.CurrentMerchant != null) ? Convert.ToInt32(UserSessions.CurrentMerchant.ID) : 0; }

    }


    //public string CustomersID
    //{
    //    get { return Convert.ToString(ViewState["CustomerID"]); }
    //    set { ViewState["CustomerID"] = Convert.ToString(value); }
    //}

    public List<string> errorlist
    {
        get { return (List<string>)ViewState["errorlist"]; }
        set { ViewState["errorlist"] = (List<string>)value; }
    }

    public Button ButtonAddTrans
    {
        get { return btnAddTrans; }
        set { btnAddTrans = value; }
    }

    public Button ButtonDelete
    {
        get { return btnDelete; }
        set { btnDelete = value; }
    }

    public Button ButtonReActivate
    {
        get { return btnReActivate; }
        set { btnReActivate = value; }
    }

    public string RawAccountNumber
    {
        get
        {
            if (ViewState["RawAccountNumber"] == null)
                return string.Empty;
            else
                return ViewState["RawAccountNumber"].ToString();
        }
        set { ViewState["RawAccountNumber"] = value; }

    }

    public string RawCCNumber
    {
        get
        {
            if (ViewState["RawCCNumber"] == null)
                return string.Empty;
            else
                return ViewState["RawCCNumber"].ToString();
        }
        set { ViewState["RawCCNumber"] = value; }

    }

    public Customer _CurrCust
    {
        get { return (Customer)this.CurrentObject; }
        set { this.CurrentObject = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.PreRender += wucCustomerVault_PreRender;

        if (UserSessions.CurrentMerchant != null)
        {
            phCardHistory.Visible = UserSessions.CurrentMerchant.AccountUpdaterOn;
        }
    }

    public override void FormShow(string ID)
    {

        Customer cust = null;

        if (!string.IsNullOrWhiteSpace(ID) && CommonUtility.Util.IsValidGuid(ID))
        {
            MerchantFacade facade = new MerchantFacade();
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
            prms.Add("@UID", ID);

            cust = this.GetCustomerWrapper(prms);
            //this.MerchantID = cust.MerchantID;
            //this.CardTokenID1 = cust.CardTokenID;
            CardTokenID.Value = cust.PaymentTokenID.ToString();
        }
        //else if (this.CurrentObject != null && this.CurrentObject is Customer)
        //{
        //    cust = (Customer)this.CurrentObject;
        //    this.MerchantID = cust.MerchantID;
        //    this.CardTokenID = cust.CardTokenID;
        //}
        

        if (cust != null)
        {
            FormBinding.BindObjectToControls(cust, pnlDetails);
            FormHandler.SetControlEditMode(pnlDetails, this.EditMode);

            CustomerID.ReadOnly = true;
            CustomerID.BackColor = System.Drawing.SystemColors.Control;

            AccountNumber.Text = cust.AccountNumberMask;
            CardNumber.Text = cust.CardNumberMask;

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
                        CardNumber.Text = updatedAccount.UpdatedCardNumberMask;
                    }
                }
            }

            //Show Reactive Button only when the customer is a deleted customer
            this.btnReActivate.Visible = cust.IsDeleted;
            this.btnDelete.Visible = !cust.IsDeleted;
            this.btnEdit.Visible = !cust.IsDeleted;
            this.btnAddTrans.Visible = !cust.IsDeleted;
            this.btnNew.Visible = !cust.IsDeleted;

            this.RecordID = cust.UID;
        }

    }

    public override bool FormDataCheck()
    {
        errorlist = new List<string>();

        if (this.RoutingNumber.Text != string.Empty)
        {
            if (this.RoutingNumber.Text.Length != 9)
                errorlist.Add("RoutingNumber has to be 9 characters. ");
            else
            {
                if (!DataHandler.IsNumeric(this.RoutingNumber.Text))
                    errorlist.Add("Routing Number is a numeric field. ");
                else
                {
                    AchTransaction trans = new AchTransaction();
                    if (!AchTransaction.ValidateCheckDigit(this.RoutingNumber.Text))
                        errorlist.Add("Invalid Routing Number (Check Digit Error). ");
                }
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
                    errorlist.Add(email + " is an invalid email address");
                    break;
                }
            }
        }

        if (this.Adding)
        {
            MerchantFacade facade = new MerchantFacade();
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
            prms.Add("@CustomerID", CustomerID.Text.Trim());

            Customer cust = this.GetCustomerWrapper(prms);

            if (cust != null && !cust.IsDeleted)
            {
                errorlist.Add("Customer ID already exists in the system. Please enter a new Customer ID.");
            }
        }

        return errorlist.Count == 0;

    }

    public override void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetails);
    }

    public override bool FormSave()
    {
        MerchantFacade facade = new MerchantFacade();
        Customer cust = null;
        errorlist = new List<string>();

        if (this.Adding)
            cust = new Customer();
        else
            cust = (Customer)this.CurrentObject;

        if (cust != null)
            cust.CloneCustomer();

        if (CardNumber.Text.Contains("*"))
            CardNumber.Text = cust.CardNumber;

        if (AccountNumber.Text.Contains("*"))
            AccountNumber.Text = cust.AccountNumber;

        FormBinding.BindControlsToObject(cust, pnlDetails);

        
        cust.MerchantID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);
        cust.MerchantAppUID = UserSessions.CurrentMerchant.MerchantAppUID;

        // default to true
        bool perform = true;

        Dictionary<string, string> di = new Dictionary<string, string>();

        string old_customer_uid = this.IsDeletedCustomer(cust.CustomerID);
        if (!string.IsNullOrEmpty(old_customer_uid))
        {
            // if we determine that the customer id already exists and was deleted in the past,
            // then we just overwrite it with this new one.
            cust.UID = old_customer_uid;
            this.Adding = false;
        }

        bool pulled_from_transid = false;

        if (this.Adding
            && CommonUtility.Util.if_s(Request.QueryString["x"]) == "0"
            && (
                   CommonUtility.Util.if_s(Request.QueryString["transid"]) != ""
                   ||
                   CommonUtility.Util.if_s(Request.QueryString["recurid"]) != ""
              )
           )
        {
            // if it passes these conditions, then we are creating a new customer based off an existing
            // transaction id.

            if (!string.IsNullOrEmpty(this.RawAccountNumber))
            {
                cust.AccountNumber = this.RawAccountNumber;
                pulled_from_transid = true;
            }
            else if (!string.IsNullOrEmpty(this.RawCCNumber))
            {
                cust.CardNumber = this.RawCCNumber;
                pulled_from_transid = true;
            }
        }

        // exclusive-or
        if (!pulled_from_transid && perform && (RoutingNumber.Text == "" ^ CommonUtility.Util.GetNumbersFromString(AccountNumber.Text) == ""))
        {
            if (RoutingNumber.Text == "")
            {
                errorlist.Add("If an account number was entered, then a routing number is required");
            }
            else
            {
                errorlist.Add("If a routing number was entered, then an account number is required");
            }
            perform = false;
        }

        if (!pulled_from_transid && perform && (CommonUtility.Util.GetNumbersFromString(CardNumber.Text) == "" ^ CardExpDate.Text == ""))
        {
            if (CardNumber.Text == "")
            {
                errorlist.Add("If a card expiration date was entered, then a card number must be inputted");
            }
            else
            {
                errorlist.Add("If a card number was entered, then an expiration date must be entered");
            }

            perform = false;

        }


        if (CardExpDate.Text.Trim() != string.Empty)
        {
            if (CommonUtility.Validation.IsValidCardExpDateMMYY(CardExpDate.Text.Trim()) == false)
            {
                errorlist.Add("If you enter a Card Expiration Date, please make sure it's valid!");
                perform = false;
            }
        }

        if (perform)
        {
            if (this.Adding)
            {
                cust.UserCreated = UserSessions.CurrentUser.UserName;
                perform = facade.InsertCustomer(cust);
                
                if (perform)
                {
                    this._CurrCust = cust;
                    errorlist.Add(string.Format("New Customer '{0}' Added ", cust.CustomerID));
                }

                // tie, our new customer back to the original transid.

                if (!string.IsNullOrEmpty(this.UrlTransID))
                {
                    if (this.UrlCCACH == "ach")
                    {
                        DataAchTransaction.GetInstance().UpdateTransactionCustomerID(
                            Convert.ToInt32(UserSessions.CurrentMerchant.ID),
                            Convert.ToInt64(this.UrlTransID),
                            cust.CustomerID
                            );
                    }
                    else if (this.UrlCCACH == "cc")
                    {
                        DataCreditCardTransaction.GetInstance().UpdateTransactionCustomerID(
                            Convert.ToInt32(UserSessions.CurrentMerchant.ID),
                            Convert.ToInt64(this.UrlTransID),
                            cust.CustomerID
                            );
                    }
                }

            }
            else
            {
                cust.UserUpdated = UserSessions.CurrentUser.UserName;
                perform = facade.UpdateCustomer(cust);

                if (perform)
                {
                    this._CurrCust = cust;

                    string changes = cust.GetChangedValues();
                    User user = UserSessions.CurrentUser;

                    if (!string.IsNullOrEmpty(changes))
                    {
                        if (UserSessions.CurrentMerchant != null)
                            DataUser.GetInstance().InsertChangeLog(
                               UserSessions.CurrentMerchant.BusinessDBAName
                                , UserSessions.CurrentUser.UserName
                                , cust.UID
                                , cust.CustomerID
                                , "Customers"
                                , changes, PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP);
                    }

                    errorlist.Add(string.Format("Record Successfully Updated for Customer '{0}'", cust.CustomerID));
                }
            }
        }

        if (perform)
        {

            this.event_formsave(true, cust.CustomerID);

            this.EditMode = false;
            this.event_editmode(this.EditMode);

            this.Adding = false;
            this.RecordID = cust.UID;

            di.Add("x", "1");
            di.Add("CustomerID", Server.UrlEncode(cust.CustomerID));

            Response.Redirect(WebUtil.GetMyUrl(di, true));
        }
        else
        {
            CardNumber.Text = cust.CardNumberMask;
            AccountNumber.Text = cust.AccountNumberMask;
            errorlist.Add("Record failed to save.");
        }

        if (perform == false)
        {
            this.event_formsave(perform, cust.CustomerID);
        }

        return perform;
    }

    private string IsDeletedCustomer(string customer_id)
    {
        string OldUID = "";
        Hashtable prms = new Hashtable();
        prms.Add("@CustomerID", customer_id);
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        MerchantFacade mf = new MerchantFacade();

        Customer c = mf.GetCustomer(prms);

        if (c != null
            && c.CustomerID.Trim() == customer_id.Trim()
            && c.IsDeleted == true)
        {

            OldUID = c.UID;
        }

        return OldUID;
    }


    public override void FormNew()
    {
        this.FormClear();
        
        this.Adding = true;
        
        this.EditMode = true;
        this.event_editmode(this.EditMode);

        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
        this.ToggleButtons();
        CustomerID.ReadOnly = false;
        CustomerID.BackColor = System.Drawing.Color.White;
        
    }

    protected void wucCustomerVault_PreRender(object sender, EventArgs e)
    {
        btnCancel.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
        btnEdit.CssClass = btnEdit.Enabled ? "button" : "buttondisabled";
        btnNew.CssClass = btnNew.Enabled ? "button" : "buttondisabled";
        btnSave.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
        btnDelete.CssClass = btnDelete.Enabled ? "button" : "buttondisabled";

        if (phCardHistory.Visible == true && this.Adding == true)
        {
            // we don't want to show the history when adding a new card.
            phCardHistory.Visible = false;
        }
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public Customer GetCustomerWrapper(Hashtable prms)
    {
        Customer c = null;

        if (prms != null
                && prms.Count > 0
                && prms.ContainsKey("@UID")
                && this._CurrCust != null
                && !string.IsNullOrEmpty(this._CurrCust.UID)
                && prms["@UID"].ToString() == this._CurrCust.UID
                )
        {
            c = this._CurrCust;
        }
        else
        {
            MerchantFacade mf = new MerchantFacade();
            c = mf.GetCustomer(prms);
            this._CurrCust = c;
        }

        return c;
    }

    public override void FormCancel()
    {
        this.EditMode = false;
        this.event_editmode(this.EditMode);
        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
        this.Adding = false;

        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {

        btnCancel.Enabled = !btnCancel.Enabled;
        btnEdit.Enabled = !btnEdit.Enabled;
        btnNew.Enabled = !btnNew.Enabled;
        btnSave.Enabled = !btnSave.Enabled;

    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        

        this.EditMode = true;
        this.event_editmode(this.EditMode);
        this.FormShow(this.RecordID);
        this.ToggleButtons();

        // if we're editing, we should never be able to add a transaction.
        btnAddTrans.Enabled = false;

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (this.RecordID.Equals(string.Empty))
        {
            this.EditMode = false;
            this.event_editmode(this.EditMode);
            this.FormClear();
            this.ToggleButtons();
            FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
        }
        else
        {
            this.FormCancel();
        }
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        this.FormNew();
        this.event_editmode(true);
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
        {
            this.FormSave();
        }
        else if(errorlist != null && errorlist.Count > 0)
        {
            this.event_formsave(false, CustomerID.Text);
        }
    }


    protected void chkCopyBillingAddress_CheckedChanged(object sender, EventArgs e)
    {
        if (chkCopyBillingAddress.Checked)
        {
            ShippingAddress.Text = BillingAddress.Text;
            ShippingCity.Text = BillingCity.Text;
            ShippingState.Text = BillingState.Text;
            ShippingZip.Text = BillingZip.Text;
            ShippingCountry.Text = BillingCountry.Text;
        }
        else
        {
            ShippingAddress.Text = string.Empty;
            ShippingCity.Text = string.Empty;
            ShippingState.Text = string.Empty;
            ShippingZip.Text = string.Empty;
            ShippingCountry.Text = string.Empty;
        }

    }

    protected void btnAddTrans_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormTransaction/frmPostSale.aspx?CustomerID=" + Server.UrlEncode(this._CurrCust.CustomerID));
    }

    protected void btnDelete_Click1(object sender, EventArgs e)
    {
        //if (grd.Rows.Count == 0)
        //    return;

        Button lb = (Button)sender;

        if (lb.CommandName == "DeleteCustomer" && CommonUtility.Util.if_s(lb.CommandArgument) != "")
        {
            string CustomerUID = CommonUtility.Util.if_s(lb.CommandArgument);


            MerchantFacade facade = new MerchantFacade();
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
            prms.Add("@UID", CustomerUID);

            Customer cust = this.GetCustomerWrapper(prms);
            cust.IsDeleted = true;
            cust.UserUpdated = UserSessions.CurrentUser.UserName;
            facade.UpdateCustomer(cust);

            this._CurrCust = null;

            Response.Redirect(WebUtil.GetMyUrl());
        }
    }

    protected void btnReActivate_Click(object sender, EventArgs e)
    {
        Button lb = (Button)sender;

        if (lb.CommandName == "ReActivateCustomer" && CommonUtility.Util.if_s(lb.CommandArgument) != "")
        {
            string CustomerUID = CommonUtility.Util.if_s(lb.CommandArgument);


            MerchantFacade facade = new MerchantFacade();
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
            prms.Add("@UID", CustomerUID);

            Customer cust = this.GetCustomerWrapper(prms);
            cust.IsDeleted = false;
            cust.UserUpdated = UserSessions.CurrentUser.UserName;
            facade.UpdateCustomer(cust);

            this._CurrCust = null;
            Response.Redirect(WebUtil.GetMyUrl());
        }
    }
}
