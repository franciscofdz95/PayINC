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

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using System.Collections.Generic;
using PaymentXP.DataObjects;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater;

namespace pxp.FormTransaction
{
    public partial class frmPostAuth : frmBaseDataEntry
    {

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            pnlCC.GridRowCommand1 += pnlLevelData_GridRowCommand;
        }

        void pnlLevelData_GridRowCommand(object sender, GridViewCommandEventArgs e, decimal total, GridViewRow grdRow)
        {
            IDictionary<int, TransactionItem> itemsnew = new Dictionary<int, TransactionItem>();
            List<TransactionItem> items = new List<TransactionItem>();

            if (grdRow != null)
            {
                foreach (int cnt in transItems.Keys)
                {
                    TransactionItem item = new TransactionItem();

                    if (cnt > grdRow.RowIndex)
                    {
                        itemsnew.Add(cnt - 1, transItems[cnt]);
                    }
                    else if (cnt < grdRow.RowIndex)
                    {
                        itemsnew.Add(cnt, transItems[cnt]);
                    }
                }

                transItems.Clear();
                transItems = itemsnew;

            }

            pxp.FormPanels.wucAddEditLevelData pnlLevelData = (pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData");
            GridView grd = (GridView)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("grd");

            btnAdd.Enabled = true;
            btnAdd.CssClass = "button";
            btnSave.Attributes.Add("style", "display:none;");
            btnCancel.Attributes.Add("style", "display:none;");
            btnCalculate.Attributes.Add("style", "display:inline;");

            if (grd != null)
            {
                foreach (int k in transItems.Keys)
                    items.Add(transItems[k]);

                grd.DataSource = items;
                grd.DataBind();
            }

        }


        public IDictionary<int, TransactionItem> transItems
        {
            get { if (Session["transItems"] != null) return (IDictionary<int, TransactionItem>)Session["transItems"]; else return null; }
            set { Session["transItems"] = value; }

        }

        public string vsPayPalBillingID
        {
            get
            {
                if (ViewState["vsPayPalBillingID"] == null)
                {
                    return "";
                }
                else
                {
                    return (string)ViewState["vsPayPalBillingID"];
                }
            }
            set { ViewState["vsPayPalBillingID"] = value; }
        }

        protected string GetSubmitPostBack()
        {
            return Page.ClientScript.GetPostBackEventReference(btnSubmit, string.Empty);
        }

        public string vsPayPalEmail
        {
            get
            {
                if (ViewState["vsPayPalEmail"] == null)
                {
                    return "";
                }
                else
                {
                    return (string)ViewState["vsPayPalEmail"];
                }
            }
            set { ViewState["vsPayPalEmail"] = value; }
        }

        public string trans_panel_id
        {
            get
            {
                return pnlCC.TransPanelID;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            List<string> HasAccess = CommonUtility.Util.Explode(CommonUtility.Util.if_s(ConfigurationManager.AppSettings["ZID_LIST_AuthOnlyPage"]), new char[] { ',' });
            if (!HasAccess.Contains(UserSessions.CurrentMerchant.ID))
                HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");

            this.Master.SetActiveMenu(WebEnums.eMenu.VT_AuthOnly);
            ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";
            MasterPageTransactions m = (MasterPageTransactions)Master;

            m.ReaderFlag = UserSessions.CurrentMerchant.VTCardSwiper;

            TransTypeID CurrentTTID = TransTypeID.None;

            HiddenField hidIsPurchaseCard = (HiddenField)pnlCC.FindControl("hidIsPurchaseCard");
            ToggleLevelDataSection(hidIsPurchaseCard.Value == "true", null);

            if (btnAdd.Visible)
            {
                if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                {
                    LevelDataFields objLevelDataFields = UserSessions.CurrentMerchant.LevelDataSettings;
                    if (!objLevelDataFields.DisplayProductCode && !objLevelDataFields.DisplayTaxRate
                        && !objLevelDataFields.DisplayQuantity && !objLevelDataFields.DisplayDescription)
                        btnAdd.Visible = false;
                }
            }

            if (!this.IsPostBack)
            {
                if (Request["TransTypeID"] != null)
                {
                    CurrentTTID = (TransTypeID)Convert.ToInt32(Request["TransTypeID"]);

                    ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)CurrentTTID));
                    pnlCC.ShowPaymentFields();
                }

                btnSave.Attributes.Add("style", "display:none;");
                btnCancel.Attributes.Add("style", "display:none;");

                pxp.FormPanels.wucAddEditLevelData pnlLeveldata = (pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData");
                if (pnlLeveldata != null)
                {
                    pnlLeveldata.FormShow(new CreditCardTransaction());
                    pnlLeveldata.SetDefaultValues();
                    transItems = null;
                }


                if (Request["TransID"] != null && CurrentTTID != TransTypeID.None)  // a charge again, passes exactly these 2 parameters
                {
                    pnlCC.DisableCustomerLookup();

                    this.EditMode = true;
                    Hashtable prms = new Hashtable();

                    pnlLeveldata.TransOrderPanel.isChargeAgain = true;

                    if (CurrentTTID == TransTypeID.CCCharge
                        || CurrentTTID == TransTypeID.CCAuthorize
                        || CurrentTTID == TransTypeID.PayPalSale
                        || CurrentTTID == TransTypeID.PayPalAuth
                        || CurrentTTID == TransTypeID.CCCaptureOnly
                        )
                    {
                        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                        CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

                        if (trans != null)
                        {
                            this.CurrentObject = trans;
                            FormBinding.BindObjectToControls(trans, pnlCC);

                            this.vsPayPalBillingID = trans.PayPalBillingID;
                            this.vsPayPalEmail = trans.PayPalEmail;

                            if (CreditCardTransactionFacade.IsPayPalRebillEnabled(trans))
                            {

                                pnlCC.vsPayPalBillingID = trans.PayPalBillingID;
                                LookupHandler.LoadSaleTransTypeIDs(pnlCC.lstTransactionType, trans.PayPalBillingID);

                                if (CurrentTTID == TransTypeID.PayPalAuth)
                                {
                                    // if its a paypal auth, force it to be a sale on rebill.
                                    ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)TransTypeID.PayPalSale));
                                }
                                else
                                {
                                    ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)CurrentTTID));
                                }

                                pnlCC.ShowPaymentFields();

                                if (CreditCardTransactionFacade.IsPayPalTransType(CurrentTTID) && string.IsNullOrEmpty(UserSessions.CurrentMerchant.PayPalPermToken))
                                {
                                    WucMessage1.AddMessageError("You must have a valid PayPal Business account setup with PaymentXP to do that");
                                }

                            }

                            switch (CurrentTTID)
                            {
                                case TransTypeID.CCCharge:
                                case TransTypeID.CCAuthorize:
                                case TransTypeID.CCCaptureOnly:

                                    TextBox acct = (TextBox)pnlCC.FindControl("CardNumber");
                                    if (acct != null)
                                        acct.Text = trans.CardNumberMask;

                                    TextBox expdate = (TextBox)pnlCC.FindControl("CardExpDate");
                                    if (expdate != null)
                                        expdate.Text = trans.CardExpDateMMYY;

                                    // check for updated cardnumber and updated exp date
                                    if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                                    {
                                        CardAccountService cas = new CardAccountService(new CardAccountRepository());
                                        CardAccount updatedAccount = cas.GetUpdateCardAccount(trans.CardNumber);

                                        if (updatedAccount != null)
                                        {
                                            if (trans.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                                || trans.CardExpDateMMYY.Trim() != updatedAccount.UpdatedCardExp)
                                            {
                                                if (acct != null)
                                                    acct.Text = updatedAccount.UpdatedCardNumberMask;

                                                if (expdate != null)
                                                    expdate.Text = updatedAccount.UpdatedCardExp;
                                            }
                                        }
                                    }

                                    break;
                            }

                            TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                            amount.Text = trans.Amount.ToString("#,##0.00");

                            HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                            hfCI.Value = trans.CustomerID;

                            HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                            hfCN.Value = trans.CompanyName;

                            if (!string.IsNullOrEmpty(trans.FreightAmount))
                            {
                                TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                                shippingamount.Text = Convert.ToDecimal(trans.FreightAmount).ToString("#,##0.00");
                            }

                            if (!string.IsNullOrEmpty(trans.TaxAmount))
                            {
                                TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                                taxamount.Text = Convert.ToDecimal(trans.TaxAmount).ToString("#,##0.00");
                            }

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;

                            ToggleLevelDataSection(trans.L2L3Qualified, trans);
                        }
                    }
                    else
                    {
                        AchTransactionFacade facade = new AchTransactionFacade();
                        AchTransaction trans2 = facade.GetAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

                        if (trans2 != null)
                        {
                            this.CurrentObject = trans2;
                            FormBinding.BindObjectToControls(trans2, pnlCC);

                            TextBox acct = (TextBox)pnlCC.FindControl("AccountNumber");
                            acct.Text = trans2.MaskedAccountNumber;

                            TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                            amount.Text = trans2.Amount.ToString("#,##0.00");

                            HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                            hfCI.Value = trans2.CustomerID;

                            HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                            hfCN.Value = trans2.CompanyName;

                            if (!string.IsNullOrEmpty(trans2.FreightAmount))
                            {
                                TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                                shippingamount.Text = Convert.ToDecimal(trans2.FreightAmount).ToString("#,##0.00");
                            }

                            if (!string.IsNullOrEmpty(trans2.TaxAmount))
                            {
                                TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                                taxamount.Text = Convert.ToDecimal(trans2.TaxAmount).ToString("#,##0.00");
                            }

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans2.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;

                        }
                    }
                }
                else if (Request["RecurID"] != null && CurrentTTID != TransTypeID.None)
                {
                    pnlCC.DisableCustomerLookup();

                    this.EditMode = true;
                    Hashtable prms = new Hashtable();

                    pnlLeveldata.TransOrderPanel.isChargeAgain = true;

                    if (CurrentTTID == TransTypeID.CCCharge)
                    {
                        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                        CreditCardTransaction trans = facade.GetCCRecurringTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["RecurID"]));

                        if (trans != null)
                        {
                            this.CurrentObject = trans;
                            FormBinding.BindObjectToControls(trans, pnlCC);

                            this.vsPayPalBillingID = trans.PayPalBillingID;
                            this.vsPayPalEmail = trans.PayPalEmail;

                            if (CreditCardTransactionFacade.IsPayPalRebillEnabled(trans))
                            {

                                pnlCC.vsPayPalBillingID = trans.PayPalBillingID;
                                LookupHandler.LoadSaleTransTypeIDs(pnlCC.lstTransactionType, trans.PayPalBillingID);

                                if (CurrentTTID == TransTypeID.PayPalAuth)
                                {
                                    // if its a paypal auth, force it to be a sale on rebill.
                                    ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)TransTypeID.PayPalSale));
                                }
                                else
                                {
                                    ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)CurrentTTID));
                                }

                                pnlCC.ShowPaymentFields();

                                if (CreditCardTransactionFacade.IsPayPalTransType(CurrentTTID) && string.IsNullOrEmpty(UserSessions.CurrentMerchant.PayPalPermToken))
                                {
                                    WucMessage1.AddMessageError("You must have a valid PayPal Business account setup with PaymentXP to do that");
                                }

                            }

                            switch (CurrentTTID)
                            {
                                case TransTypeID.CCCharge:
                                case TransTypeID.CCAuthorize:
                                case TransTypeID.CCCaptureOnly:

                                    TextBox acct = (TextBox)pnlCC.FindControl("CardNumber");
                                    if (acct != null)
                                        acct.Text = trans.CardNumberMask;

                                    TextBox expdate = (TextBox)pnlCC.FindControl("CardExpDate");
                                    if (expdate != null)
                                        expdate.Text = trans.CardExpDateMMYY;

                                    // check for updated cardnumber and updated exp date
                                    if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                                    {
                                        CardAccountService cas = new CardAccountService(new CardAccountRepository());
                                        CardAccount updatedAccount = cas.GetUpdateCardAccount(trans.CardNumber);

                                        if (updatedAccount != null)
                                        {
                                            if (trans.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                                || trans.CardExpDateMMYY.Trim() != updatedAccount.UpdatedCardExp)
                                            {
                                                if (acct != null)
                                                    acct.Text = updatedAccount.UpdatedCardNumberMask;

                                                if (expdate != null)
                                                    expdate.Text = updatedAccount.UpdatedCardExp;
                                            }
                                        }
                                    }

                                    break;
                            }

                            TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                            amount.Text = trans.Amount.ToString("#,##0.00");

                            HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                            hfCI.Value = trans.CustomerID;

                            HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                            hfCN.Value = trans.CompanyName;

                            if (!string.IsNullOrEmpty(trans.FreightAmount))
                            {
                                TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                                shippingamount.Text = Convert.ToDecimal(trans.FreightAmount).ToString("#,##0.00");
                            }

                            if (!string.IsNullOrEmpty(trans.TaxAmount))
                            {
                                TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                                taxamount.Text = Convert.ToDecimal(trans.TaxAmount).ToString("#,##0.00");
                            }

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;

                            ToggleLevelDataSection(trans.L2L3Qualified, trans);
                        }
                    }
                    else
                    {
                        AchTransactionFacade facade = new AchTransactionFacade();
                        AchTransaction trans2 = facade.GetRecurringAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["RecurID"]));

                        if (trans2 != null)
                        {
                            this.CurrentObject = trans2;
                            FormBinding.BindObjectToControls(trans2, pnlCC);

                            TextBox acct = (TextBox)pnlCC.FindControl("AccountNumber");
                            acct.Text = trans2.MaskedAccountNumber;

                            TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                            amount.Text = trans2.Amount.ToString("#,##0.00");

                            HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                            hfCI.Value = trans2.CustomerID;

                            HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                            hfCN.Value = trans2.CompanyName;

                            if (!string.IsNullOrEmpty(trans2.FreightAmount))
                            {
                                TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                                shippingamount.Text = Convert.ToDecimal(trans2.FreightAmount).ToString("#,##0.00");
                            }

                            if (!string.IsNullOrEmpty(trans2.TaxAmount))
                            {
                                TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                                taxamount.Text = Convert.ToDecimal(trans2.TaxAmount).ToString("#,##0.00");
                            }

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans2.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;

                        }
                    }
                }

                if (!string.IsNullOrEmpty(CommonUtility.Util.if_s(Request.QueryString["CustomerID"])))
                {
                    pnlCC.SetCustomerLookUp(false, true, true);

                    MerchantFacade mf = new MerchantFacade();

                    Hashtable prms = new Hashtable();

                    prms.Add("@CustomerID", Request.QueryString["CustomerID"]);
                    prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

                    Customer c = mf.GetCustomer(prms);

                    if (c != null && !c.IsDeleted)
                    {
                        //statement below fixes a bug where credit card numbers get overwritten
                        //going from customer vault to post sale. this happens because a charge again
                        //transaction (CurrentObject) gets stored in session. setting the session
                        //for the charge again transaction to null ensures we do not overwrite
                        //a customer's credit card number coming from the customer vault
                        this.CurrentObject = null;

                        this.vsPayPalBillingID = c.PayPalBillingID;
                        this.vsPayPalEmail = c.PayPalEmail;

                        FormBinding.BindObjectToControls(c, pnlCC);

                        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                        if (CreditCardTransactionFacade.IsPayPalRebillEnabled(c))
                        {
                            pnlCC.vsPayPalBillingID = c.PayPalBillingID;

                            if (CurrentTTID == TransTypeID.None)
                            {
                                // transaction based on exiting customer id, (redirected from "Add Transaction" button from customer vault)
                                LookupHandler.LoadSaleTransTypeIDs(pnlCC.lstTransactionType, c.PayPalBillingID);
                            }
                            else if (CurrentTTID == TransTypeID.PayPalAuth)
                            {
                                // transtypeid was passed in
                                // if its a paypal auth, force it to be a sale on rebill.
                                ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)TransTypeID.PayPalSale));
                            }
                            else
                            {
                                // transtypeid was passed in
                                ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)CurrentTTID));
                            }

                            pnlCC.ShowPaymentFields();
                        }

                        ((HiddenField)pnlCC.FindControl("hidAccountNumber")).Value = c.AccountNumberMask;
                        ((HiddenField)pnlCC.FindControl("hidRoutingNumber")).Value = c.RoutingNumber;

                        ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value = c.CustomerID;
                        ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value = c.CustomerName;

                        ((TextBox)pnlCC.FindControl("AccountNumber")).Text = c.AccountNumberMask;
                        ((TextBox)pnlCC.FindControl("RoutingNumber")).Text = c.RoutingNumber;


                        if (((HiddenField)pnlCC.FindControl("hidCardNumber")) != null)
                            ((HiddenField)pnlCC.FindControl("hidCardNumber")).Value = c.CardNumberMask;

                        if (((HiddenField)pnlCC.FindControl("hidCardExpDate")) != null)
                            ((HiddenField)pnlCC.FindControl("hidCardExpDate")).Value = c.CardExpDate;

                        if (((TextBox)pnlCC.FindControl("CardNumber")) != null)
                            ((TextBox)pnlCC.FindControl("CardNumber")).Text = c.CardNumberMask;

                        if (((TextBox)pnlCC.FindControl("CardExpDate")) != null)
                            ((TextBox)pnlCC.FindControl("CardExpDate")).Text = c.CardExpDate;


                        // check for updated cardnumber and updated exp date
                        if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                        {
                            CardAccountService cas = new CardAccountService(new CardAccountRepository());
                            CardAccount updatedAccount = cas.GetUpdateCardAccount(c.CardNumber);

                            if (updatedAccount != null)
                            {
                                if (c.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                    || c.CardExpDate.Trim() != updatedAccount.UpdatedCardExp)
                                {
                                    if (((HiddenField)pnlCC.FindControl("hidCardNumber")) != null)
                                        ((HiddenField)pnlCC.FindControl("hidCardNumber")).Value = updatedAccount.UpdatedCardNumberMask;

                                    if (((HiddenField)pnlCC.FindControl("hidCardExpDate")) != null)
                                        ((HiddenField)pnlCC.FindControl("hidCardExpDate")).Value = updatedAccount.UpdatedCardExp;

                                    if (((TextBox)pnlCC.FindControl("CardNumber")) != null)
                                        ((TextBox)pnlCC.FindControl("CardNumber")).Text = updatedAccount.UpdatedCardNumberMask;

                                    if (((TextBox)pnlCC.FindControl("CardExpDate")) != null)
                                        ((TextBox)pnlCC.FindControl("CardExpDate")).Text = updatedAccount.UpdatedCardExp;

                                }
                            }
                        }


                        ToggleLevelDataSection(c.L2L3Qualified, null);

                        this.EditMode = true;

                    }
                }
            }
        }

        private void ToggleLevelDataSection(bool isTrue, CreditCardTransaction trans)
        {
            HtmlGenericControl dvLevelData = ((HtmlGenericControl)pnlCC.FindControl("dvLevelData"));
            pxp.FormPanels.wucAddEditLevelData pnlLeveldata = (pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData");

            if (dvLevelData != null)
            {
                if (isTrue)
                {
                    dvLevelData.Attributes.Add("style", "display:inline;");
                    btnAdd.Style["display"] = "inline";
                    btnCalculate.Style["display"] = "inline";
                    pnlCC.ToggleLevelDataSection(true);
                    if (trans != null)
                        pnlLeveldata.FormShow(trans);
                }
                else
                {
                    dvLevelData.Attributes.Add("style", "display:none;");
                    btnAdd.Style["display"] = "none";
                    btnCalculate.Style["display"] = "none";
                    pnlCC.ToggleLevelDataSection(false);
                    pnlLeveldata.FormShow(new CreditCardTransaction());
                }
            }

            pnlLeveldata.DisableAllValidations();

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
            bool perform = false;

            ValidatorCollection vc = Page.Validators;

            IEnumerator myenum = vc.GetEnumerator();

            while (myenum.MoveNext())
            {
                System.Diagnostics.Debug.WriteLine(myenum.Current.GetType());
            }

            if (Page.IsValid)
            {
                switch (pnlCC.lstTransactionType.SelectedItem.Value)
                {
                    case "27": //debit checking
                    case "37": //debit savings
                        perform = this.SaveACH();
                        break;

                    case "310": // auth only
                    case "312": // sale
                    case "331": // capture
                    case "412": // PayPalSale
                    case "410": // PayPalAuth

                        pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));
                        HtmlGenericControl dvLevelData = (HtmlGenericControl)pnlCC.FindControl("dvLevelData");

                        if (pnlLevelData != null && dvLevelData.Style["display"] != "none")
                        {
                            string error = pnlLevelData.ValidateFormData();

                            if (error.Trim() != string.Empty)
                            {
                                string[] errorlist = error.Split('|');

                                foreach (string item in errorlist)
                                    WucMessage1.AddMessageError(item);

                                return false;
                            }
                        }

                        perform = this.SaveCC();
                        break;
                }
            }

            return perform;
        }

        private bool SaveACH()
        {
            string redir_url = "";
            bool blnRet = false;

            try
            {
                AchTransaction trans = new AchTransaction();
                FormBinding.BindControlsToObject(trans, pnlCC);

                trans.CustomerID = ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value;
                trans.CustomerName = ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value;

                string inputted_customer_name = ((TextBox)pnlCC.FindControl("CustomerName")).Text;

                // basically, we override the stored customer name, in favor of what's passed in.
                if (!string.IsNullOrEmpty(inputted_customer_name) && inputted_customer_name.Trim() != trans.CustomerName.Trim())
                {
                    trans.CustomerName = inputted_customer_name.Trim();
                }

                AchTransactionFacade facade = new AchTransactionFacade();

                if (this.EditMode)
                {
                    if (this.CurrentObject is AchTransaction)
                    {
                        AchTransaction orig = (AchTransaction)this.CurrentObject;
                        HiddenField customerid = (HiddenField)pnlCC.FindControl("hidCustomerID");
                        TextBox cn = (TextBox)pnlCC.FindControl("AccountNumber");

                        //If customer ID is the same
                        if (customerid.Value.Trim() == trans.CustomerID.Trim() && cn.Text.LastIndexOf("*") != -1)
                        {
                            trans.AccountNumber = orig.AccountNumber;

                            // check to make sure the account/routing is even valid!
                        }
                    }
                }

                if (!string.IsNullOrEmpty(trans.TaxAmount) && Convert.ToDecimal(trans.TaxAmount) != 0)
                    trans.TaxIndicator = "1";
                else
                {
                    CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                    if (taxindicator.Checked)
                        trans.TaxIndicator = "2";
                    else
                        trans.TaxIndicator = "0";
                }

                trans.TransTypeID = (TransTypeID)Convert.ToInt32(pnlCC.lstTransactionType.SelectedItem.Value);
                trans.MerchantID = UserSessions.CurrentMerchant.ID;
                trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
                trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
                trans.UserCreated = UserSessions.CurrentUser.UserName;

                trans.UserName = UserSessions.CurrentUser.FirstLastName;
                trans.OriginID = 16;
                trans.AccountName = trans.CustomerName;

                //send email to user
                if (UserSessions.CurrentUser.EmailReceipt)
                {
                    if (!trans.BillingEmail.ToUpper().Contains(UserSessions.CurrentUser.Email.ToUpper()))
                        trans.SendUserEmail = UserSessions.CurrentUser.Email;
                }

                if (facade.AddTransaction(trans))
                {
                    Session["frmResponse_PostbackURL"] = "~/FormTransaction/frmPostSale.aspx";
                    redir_url = "~/FormTransaction/frmResponse.aspx?PostBackURL=~/FormTransaction/frmPostSale.aspx&Type=ACH&TransID=" + trans.TransID.ToString();
                    blnRet = true;
                }
                else
                {
                    lblError.Text = trans.TransactionResponse.Message;
                    blnRet = false;
                }
            }
            catch (Exception exc)
            {
                lblError.Text = exc.Message;
                blnRet = false;
            }

            if (blnRet == true && !string.IsNullOrEmpty(redir_url))
            {
                // this is written kinda weird. the return value is only used if 
                Response.Redirect(redir_url);
            }

            return blnRet;
        }

        private bool SaveCC()
        {
            CreditCardTransaction trans = new CreditCardTransaction();
            FormBinding.BindControlsToObject(trans, pnlCC);

            pxp.FormPanels.wucAddEditLevelData pnlLevelData = (pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData");
            HtmlGenericControl dvLevelData = (HtmlGenericControl)pnlCC.FindControl("dvLevelData");

            if (pnlLevelData != null && dvLevelData.Style["display"] != "none")
            {
                decimal total = CalculateTotal();
                // uncomment this after testing the live  transaction.
                if (trans.Amount < total)
                {
                    lblError.Text = "Error: Transaction amount should not be less than the L2/L3 data total.";
                    return false;
                }
            }

            trans.CustomerID = ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value;
            trans.CustomerName = ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value;

            string inputted_customer_name = ((TextBox)pnlCC.FindControl("CustomerName")).Text;

            // basically, we override the stored customer name, in favor of what's passed in.
            if (!string.IsNullOrEmpty(inputted_customer_name) && inputted_customer_name.Trim() != trans.CustomerName.Trim())
            {
                trans.CustomerName = inputted_customer_name.Trim();
            }

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            TextBox txt = (TextBox)pnlCC.FindControl("CardExpDate");

            if (this.EditMode)
            {
                if (this.CurrentObject is CreditCardTransaction)
                {
                    CreditCardTransaction orig = (CreditCardTransaction)this.CurrentObject;
                    HiddenField customerid = (HiddenField)pnlCC.FindControl("hidCustomerID");
                    TextBox cn = (TextBox)pnlCC.FindControl("CardNumber");

                    //If customer ID is the same
                    if (customerid.Value.Trim() == trans.CustomerID.Trim() && cn.Text.IndexOf("*") != -1)
                        trans.CardNumber = orig.CardNumber;
                }
            }

            if (!string.IsNullOrEmpty(trans.TaxAmount) && Convert.ToDecimal(trans.TaxAmount) != 0)
                trans.TaxIndicator = "1";
            else
            {
                CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                if (taxindicator.Checked)
                    trans.TaxIndicator = "2";
                else
                    trans.TaxIndicator = "0";
            }

            HiddenField HiddenTrackData = (HiddenField)pnlCC.FindControl("HiddenTrackData");
            if (HiddenTrackData != null && !string.IsNullOrEmpty(HiddenTrackData.Value))
            {
                // uses track data.

                TextBox tbBFN = (TextBox)pnlCC.FindControl("BillingFirstName");
                TextBox tbBLN = (TextBox)pnlCC.FindControl("BillingLastName");

                TextBox tbED = (TextBox)pnlCC.FindControl("CardExpDate");

                if (CommonUtility.Validation.IsValidCardTracks(trans.CardNumber, tbED.Text, inputted_customer_name, tbBFN.Text, tbBLN.Text, HiddenTrackData.Value.ToString()))
                {
                    trans.CardNumber = HiddenTrackData.Value;
                }

            }

            trans.CardExpDateMMYY = txt.Text;
            trans.TransTypeID = (TransTypeID)Convert.ToInt32(pnlCC.lstTransactionType.SelectedItem.Value);
            trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;

            trans.UserName = UserSessions.CurrentUser.FirstLastName;
            trans.UserUpdated = UserSessions.CurrentUser.UserName;
            trans.SourceApp = "VT";

            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);
            trans.MerchantIP = clientIp;


            //send email to user
            if (UserSessions.CurrentUser.EmailReceipt)
            {
                if (!trans.BillingEmail.ToUpper().Contains(UserSessions.CurrentUser.Email.ToUpper()))
                    trans.SendUserEmail = UserSessions.CurrentUser.Email;

            }

            string display_transtype = "CC"; // default

            switch (trans.TransTypeID)
            {
                case TransTypeID.PayPalSale:
                case TransTypeID.PayPalAuth:

                    trans.SourceApp = "RB";
                    trans.PayPalBillingID = this.vsPayPalBillingID;
                    display_transtype = "PayPal";
                    break;

                default:
                    break;

            }

            if (pnlLevelData != null && dvLevelData.Style["display"] == "none")
            {
                pnlLevelData.FormShow(new CreditCardTransaction());
            }

            ResponseCC response = facade.AddTransaction(trans);

            if (response.TransactionID == "" || response.TransactionID == "0")
            {
                lblError.Text = "ERROR: " + response.ResponseMessage;
            }
            else
            {

                if (pnlLevelData != null && dvLevelData.Style["display"] != "none")
                {
                    int transid = 0;
                    int.TryParse(response.TransactionID, out transid);
                    pnlLevelData.TransOrderPanel.isChargeAgain = false;
                    pnlLevelData.FormSave(transid);

                    GridView grd = (GridView)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("grd");

                    if (transItems != null)
                    {
                        TransactionItem item = new TransactionItem();
                        item = pnlLevelData.BindItemValues(item);

                        if (item != null && item.Quantity > 0 && transItems.ContainsKey(grd.Rows.Count) == false)
                            transItems.Add(grd.Rows.Count, item);

                        if (transItems != null && transItems.Count > 0)
                        {
                            DataCreditCardTransaction data = new DataCreditCardTransaction();

                            foreach (int cnt in transItems.Keys)
                            {
                                data.AddTransactionItem(transItems[cnt], transid);
                            }

                            transItems.Clear();
                        }
                    }

                }

                Session["frmResponse_PostbackURL"] = "~/FormTransaction/frmPostSale.aspx";
                Response.Redirect("~/FormTransaction/frmResponse.aspx?PostBackURL=~/FormTransaction/frmPostSale.aspx&Type=" + display_transtype + "&TransID=" + trans.TransID.ToString());
            }

            return true;
        }

        private bool SavePayPal()
        {
            CreditCardTransaction trans = new CreditCardTransaction();
            FormBinding.BindControlsToObject(trans, pnlCC);

            trans.CustomerID = ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value;
            trans.CustomerName = ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value;

            string inputted_customer_name = ((TextBox)pnlCC.FindControl("CustomerName")).Text;

            // basically, we override the stored customer name, in favor of what's passed in.
            if (!string.IsNullOrEmpty(inputted_customer_name) && inputted_customer_name.Trim() != trans.CustomerName.Trim())
            {
                trans.CustomerName = inputted_customer_name.Trim();
            }

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

            if (!string.IsNullOrEmpty(trans.TaxAmount) && Convert.ToDecimal(trans.TaxAmount) != 0)
                trans.TaxIndicator = "1";
            else
            {
                CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                if (taxindicator.Checked)
                    trans.TaxIndicator = "2";
                else
                    trans.TaxIndicator = "0";
            }

            trans.TransTypeID = TransTypeID.PayPalSale;
            trans.Merchant = UserSessions.CurrentMerchant;
            trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;

            trans.UserName = UserSessions.CurrentUser.FirstLastName;
            trans.UserUpdated = UserSessions.CurrentUser.UserName;

            // for paypal, the only time we initiate a sale if if its a rebill or recurring.
            trans.SourceApp = "RB";

            //send email to user
            if (UserSessions.CurrentUser.EmailReceipt)
            {
                if (!trans.BillingEmail.ToUpper().Contains(UserSessions.CurrentUser.Email.ToUpper()))
                    trans.SendUserEmail = UserSessions.CurrentUser.Email;

            }

            CreditCardTransaction cct = (CreditCardTransaction)this.CurrentObject;
            if (cct != null)
            {
                // a transaction id was passed in from the URL
                trans.PayPalBillingID = cct.PayPalBillingID;
                trans.TransID = cct.TransID;
            }
            else if (this.vsPayPalEmail != "" && this.vsPayPalBillingID != "")
            {

                // a brand new sale, based of an existing customer with valid paypal rebill
                if (!string.IsNullOrEmpty(this.vsPayPalBillingID)
                    && this.vsPayPalBillingID.Length > 5
                    && !string.IsNullOrEmpty(this.vsPayPalEmail))
                {
                    trans.PayPalBillingID = this.vsPayPalBillingID;
                }
            }

            ResponseCC response = facade.AddTransaction(trans);

            if (response.TransactionID == "" || response.TransactionID == "0")
            {
                lblError.Text = "ERROR: " + response.ResponseMessage;
            }
            else
            {
                Session["frmResponse_PostbackURL"] = "~/FormTransaction/frmPostSale.aspx";
                Response.Redirect("~/FormTransaction/frmResponse.aspx?PostBackURL=~/FormTransaction/frmPostSale.aspx&Type=CC&TransID=" + trans.TransID.ToString());
            }

            return true;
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
            string error = string.Empty;
            switch (pnlCC.lstTransactionType.SelectedItem.Value)
            {
                case "27":
                case "37":
                    error += pnlCC.ValidateDataACH();
                    break;

                case "310":
                case "312":
                case "331":
                    error += pnlCC.ValidateDataCC();
                    break;
            }

            if (error == string.Empty)
            {
                return true;
            }
            else
            {
                lblError.Text = error;
                return false;
            }
        }

        public override void FormCancel()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void ToggleButtons()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!this.FormDataCheck())
            {
                return;
            }

            this.FormSave();

            //int rows = 0;
            //if (WucConfirm.CheckDuplicatePayments)
            //{
            //    if (WucConfirm.m_Prms == null)
            //        WucConfirm.m_Prms = new Hashtable();
            //    WucConfirm.m_Prms.Clear();
            //    WucConfirm.transType = pnlCC.lstTransactionType.SelectedItem.Value;
            //    TextBox amt = (TextBox)pnlCC.FindControl("Amount");
            //    WucConfirm.m_Prms.Add("@Amount", amt.Text);
            //    WucConfirm.m_Prms.Add("@BeginPostedDate", DateTime.Today);
            //    switch (pnlCC.lstTransactionType.SelectedItem.Value)        //    {
            //        case "27":
            //        case "37":
            //            TextBox acn = (TextBox)pnlCC.FindControl("AccountNumber");
            //            WucConfirm.m_Prms.Add("@AccountNo", acn.Text);
            //            rows = WucConfirm.SetDataSource("GetACHTransactionsPaging");
            //            break;
            //        case "310":
            //        case "312":
            //            TextBox cn = (TextBox)pnlCC.FindControl("CardNumber");
            //            WucConfirm.m_Prms.Add("@AccountNo", cn.Text);
            //            rows = WucConfirm.SetDataSource("GetCCTransactionsPaging");
            //            break;
            //    }
            //}
            //if (rows > 0)
            //    WucConfirm.Show();
            //else
            //this.FormSave();

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            TransTypeID eTTID = pnlCC.GetTransactionType();

            FormHandler.ClearAllControls(pnlDetails);

            pnlCC.SetTransactionType(eTTID);

            pnlCC.SetProcessDate(DateTime.Now);

            pnlCC.ResetFields();

            btnAdd.Style["display"] = "none";
            btnSave.Style["display"] = "none";
            btnCancel.Style["display"] = "none";
            btnAdd.CssClass = "button";
            btnCalculate.Style["display"] = "none";

            transItems = null;
        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {

            if (transItems == null)
                transItems = new Dictionary<int, TransactionItem>();

            TransactionItem item = new TransactionItem();

            pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));
            GridView grd = (GridView)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("grd");

            if (pnlLevelData != null)
            {
                item = pnlLevelData.BindItemValues(item);

                if (item != null)
                    transItems.Add(grd.Rows.Count, item);
            }

            CalculateTotal();

            transItems.Remove(grd.Rows.Count);

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            pnlCC.FormNew();
            btnAdd.Enabled = false;
            btnAdd.CssClass = "buttondisabled";
            btnSave.Style["display"] = "inline";
            btnCancel.Style["display"] = "inline";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (transItems == null)
                transItems = new Dictionary<int, TransactionItem>();

            TransactionItem item = new TransactionItem();

            pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));
            GridView grd = (GridView)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("grd");

            if (pnlLevelData != null)
            {
                item = pnlLevelData.BindItemValues(item);

                string error = pnlLevelData.ValidateFormData();

                if (error.Trim() != string.Empty)
                {
                    string[] errorlist = error.Split('|');

                    foreach (string str in errorlist)
                        WucMessage1.AddMessageError(str);

                    return;
                }

                if (item != null && transItems.ContainsKey(grd.Rows.Count) == false)
                    transItems.Add(grd.Rows.Count, item);

                TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                if (amount != null)
                {
                    HtmlGenericControl pnlItems = ((HtmlGenericControl)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("pnlItems"));
                    //uncomment the code after testing is done.
                    if (CalculateTotal() > CommonUtility.Util.if_dec(amount.Text, 0.0M))
                    {
                        WucMessage1.AddMessageError("Invoice total is greater than transaction amount");
                        transItems.Remove(grd.Rows.Count);
                        pnlItems.Style["display"] = "inline";
                    }
                    else
                    {
                        btnAdd.Enabled = true;
                        btnAdd.CssClass = "button";
                        btnSave.Style["display"] = "none";
                        btnCancel.Style["display"] = "none";
                        pnlItems.Style["display"] = "none";
                        ((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FormClear();
                    }

                }

                List<TransactionItem> items = new List<TransactionItem>();
                foreach (int cnt in transItems.Keys)
                {
                    items.Add(transItems[cnt]);
                }

                grd.DataSource = items;
                grd.DataBind();

            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            btnSave.Style["display"] = "none";
            btnCancel.Style["display"] = "none";
            btnAdd.CssClass = "button";
            btnAdd.Enabled = true;

            pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));

            if (pnlLevelData != null)
            {
                HtmlGenericControl pnlItems = ((HtmlGenericControl)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("pnlItems"));

                if (pnlItems != null)
                {
                    btnAdd.Enabled = true;
                    btnAdd.CssClass = "button";
                    btnSave.Style["display"] = "none";
                    pnlItems.Style["display"] = "none";
                    ((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FormClear();
                }
            }

        }

        public decimal CalculateTotal()
        {
            decimal total = 0.0M;

            pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));
            HtmlGenericControl dvLevelData = (HtmlGenericControl)pnlCC.FindControl("dvLevelData");

            if (pnlLevelData != null && dvLevelData.Style["display"] != "none")
                total = pnlLevelData.calculateTransTotal(0);

            decimal itemtotal = pnlLevelData.calculateItemTotal(0);
            total = total - itemtotal;

            itemtotal = 0;

            if (transItems != null)
            {
                foreach (int k in transItems.Keys)
                {
                    TransactionItem item = transItems[k];
                    itemtotal += item.TotalAmount;
                }
            }

            total = total + itemtotal;

            TextBox txtinvoice = (TextBox)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("InvoiceAmount");
            txtinvoice.Text = itemtotal.ToString("0.00");

            TextBox txtinvoiceTotal = (TextBox)((pxp.FormPanels.wucTransOrderInfo)pnlLevelData.TransOrderPanel).FindControl("InvoiceTotal");
            txtinvoiceTotal.Text = total.ToString("0.00");

            return total;

        }

    }
}