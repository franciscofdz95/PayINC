using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Reflection;

namespace pxp.FormPanels
{
    public partial class wucAddEditLevelData : System.Web.UI.UserControl
    {

        public wucTransOrderInfo TransOrderPanel
        {
            get { return (wucTransOrderInfo)pnlTransOrder; }
        }

        public GridView gridItems
        {
            get { return (GridView)pnlTransOrder.FindControl("grd"); }
        }

        public delegate void GridRowCommandHandler(object sender, GridViewCommandEventArgs e,decimal total,GridViewRow grdRow);
        public event GridRowCommandHandler GridRowCommand;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
          pnlTransOrder.GridRowCommand +=pnlTransOrder_GridRowCommand;

        }

        void pnlTransOrder_GridRowCommand(object sender, GridViewCommandEventArgs e, long TransID, GridViewRow grdRow)
        {
            decimal total = calculateTransTotal(TransID);

            if (this.GridRowCommand != null)
            {
                this.GridRowCommand(sender, e, total,grdRow);
            }
        }

        public decimal calculateTransTotal(long TransID)
        {

            decimal itemtotal = calculateItemTotal(TransID);

            decimal FAmount = 0.0M, DAmount = 0.0M;

            TextBox FreightAmount = ((TextBox)pnlTransOrder.FindControl("FreightAmount"));

            if (FreightAmount != null)
                decimal.TryParse(FreightAmount.Text.ToString(), out FAmount);

            TextBox DutyAmount = ((TextBox)pnlTransOrder.FindControl("DutyAmount"));

            if (DutyAmount != null)
                decimal.TryParse(DutyAmount.Text.ToString(), out DAmount);

            //calculating the InvoiceTotal ,which is total of the shipping, invoiceamount,duty amount and subtract the discount.
            decimal total = (DAmount + FAmount) + itemtotal;

            TextBox lblInvoice = ((TextBox)pnlTransOrder.FindControl("InvoiceAmount"));

            if (lblInvoice != null)
                lblInvoice.Text = itemtotal.ToString("N2");

            TextBox lblTotal = ((TextBox)pnlTransOrder.FindControl("InvoiceTotal"));

            if (lblTotal != null)
                lblTotal.Text = total.ToString("N2");

            return total;
        }
               
        public bool ReadOnly
        {
            get { if (ViewState["ReadOnly"] != null) return (bool)ViewState["ReadOnly"]; else return false; }
            set { ViewState["ReadOnly"] = value; }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            LookupHandler.LoadAvailableCountries(ShipToCountryCode, false);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);            

            if (!IsPostBack)
            {
                if (ReadOnly)
                    SetReadOnly();                
          
            }

            DisplayFields(UserSessions.CurrentMerchant.LevelDataSettings);
           
        }

        public string FormSave(long TransID)
        {
            try
            {
                bool perform = false;

                decimal itemtotal = calculateItemTotal(TransID);

                decimal FAmount = 0.0M, DAmount = 0.0M;

                TextBox FreightAmount = ((TextBox)pnlTransOrder.FindControl("FreightAmount"));

                if (FreightAmount != null)
                    decimal.TryParse(FreightAmount.Text.ToString(), out FAmount);

                TextBox DutyAmount = ((TextBox)pnlTransOrder.FindControl("DutyAmount"));

                if (DutyAmount != null)
                    decimal.TryParse(DutyAmount.Text.ToString(), out DAmount);

                //calculating the InvoiceTotal ,which is sum of the shipping, invoice and duty amount.
                decimal total = (DAmount + FAmount) + itemtotal;

                DataCreditCardTransaction data = new DataCreditCardTransaction();

                CreditCardTransaction trans = data.GetCCTransaction(UserSessions.CurrentMerchant.ID, TransID);

                // uncomment this after testing the live  transaction.
                if (total <= trans.Amount && total >= 0)
                {
                    pnlTransOrder.TransID = TransID;
                    perform = pnlTransOrder.FormSave();

                    if (perform)
                    {
                        trans = BindValues(trans);

                        trans.FreightAmount = FAmount.ToString();
                        trans.DutyAmount = DAmount.ToString();

                        if (ReferenceNumber1.Text.Trim() == string.Empty)
                            ReferenceNumber1.Text = trans.TransID.ToString();

                        trans.ReferenceNumber = ReferenceNumber1.Text;
                        trans.TaxAmount = TaxAmount1.Text;

                        if(ShipToCountryCode.SelectedValue == string.Empty || ShipToCountryCode.SelectedValue == "-1")
                           ListHandler.ListFindItem(ShipToCountryCode,"USA");

                        perform = data.UpdateTransactionLevelData(trans);

                        if (perform)
                        {
                            trans = data.GetCCTransaction(UserSessions.CurrentMerchant.ID, TransID);
                            FormShow(trans);
                        }
                    }
                }// uncomment this after testing the live  transaction.
                else if (total < 0)
                {
                    return "L3 Total cannot be less than 0.";
                }
                else
                {
                    return "L3 Total cannot exceed the amount of the transaction.";
                }

                if (perform)
                    return string.Empty;//successful
                else
                    return "Failed to save.";
            }
            catch (Exception exc)
            {
                throw exc;
            }

        }

        public string FormDataCheck()
        {
            StringBuilder error = new StringBuilder();
            LevelDataFields objLevelData = new LevelDataFields();

            if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                objLevelData = UserSessions.CurrentMerchant.LevelDataSettings;

            if (objLevelData.RequiredCustomerRefNumber && ReferenceNumber1.Text == string.Empty)
                error.Append("Please enter Reference Number. | ");

            if (objLevelData.RequiredSalesTaxAmount && TaxAmount1.Text == string.Empty)
                error.Append("Please enter Tax Amount.| ");

            if (objLevelData.RequiredDestinationZipCode && ShipToPostalCode.Text == string.Empty)
                error.Append("Please enter Destination Zip.| ");

            if (objLevelData.RequiredShipFromZip && ShipFromPostalCode.Text == string.Empty)
                error.Append("Please enter Ship From Zip.| ");

            if (objLevelData.RequiredDestinationCountryCode && ShipToCountryCode.SelectedIndex <= 0)
                error.Append("Please enter Destincation Country.| ");

            string err = ValidateFormData();
            error.Append(err);          

            return error.ToString().Trim();
        }

        public string ValidateFormData()
        {
            StringBuilder error = new StringBuilder();
            LevelDataFields objLevelData = new LevelDataFields();

            if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                objLevelData = UserSessions.CurrentMerchant.LevelDataSettings;

            if (objLevelData.DisplayShipFromZip && !CommonUtility.Validation.InternationalZip(ShipFromPostalCode.Text, 10))
                error.Append("Enter a valid Ship From Zip.| ");

            if (objLevelData.DisplayDestinationZipCode && !CommonUtility.Validation.InternationalZip(ShipToPostalCode.Text, 10))
                error.Append("Enter a valid Destination Zip.| ");

            if (objLevelData.DisplaySalesTaxAmount && !CommonUtility.Validation.IsCurrency(TaxAmount1.Text, 12) && !CommonUtility.Validation.IsNumeric(TaxAmount1.Text, 12))
                error.Append("Enter a valid Tax Amount.| ");

            if (objLevelData.DisplayCustomerRefNumber && !CommonUtility.Validation.IsAlphaNumericSpace(ReferenceNumber1.Text, 17))
                error.Append("Enter a valid Reference Number.| ");

            HtmlGenericControl pnlItems = (HtmlGenericControl)pnlTransOrder.FindControl("pnlItems");

            if (pnlItems != null && pnlItems.Style["display"] != "none")
               error.Append(pnlTransOrder.ValidateFormData());

            return error.ToString().Trim();
        
        }

        private void clearAll()
        {
            SetDefaultValues();
        }

        public void FormShow(CreditCardTransaction trans)
        {
            if (trans != null)
            {
                if (trans.ReferenceNumber != string.Empty)
                    ReferenceNumber1.Text = trans.ReferenceNumber;
                else
                    ReferenceNumber1.Text = trans.TransID.ToString();

                TaxAmount1.Text = trans.TaxAmount == string.Empty ? "0.00" : decimal.Parse(trans.TaxAmount).ToString("N2");
                ShipToPostalCode.Text = trans.ShipToPostalCode;
                ListHandler.ListFindItem(ShipToCountryCode, trans.ShipToCountryCode);
                ShipFromPostalCode.Text = trans.ShipFromPostalCode;
               
                pnlTransOrder.FormShow(trans.TransID); // Trans Item list

                //Set shipping amount which is on a different control
                TextBox FreightAmount = ((TextBox)pnlTransOrder.FindControl("FreightAmount"));

                if (FreightAmount != null)
                    FreightAmount.Text = CommonUtility.Util.if_dec(trans.FreightAmount,0.00M).ToString("N2");
                                
                //Set Duty amount which is on a different control
                TextBox DutyAmount = ((TextBox)pnlTransOrder.FindControl("DutyAmount"));

                if (DutyAmount != null)
                    DutyAmount.Text = CommonUtility.Util.if_dec(trans.DutyAmount,0.00M).ToString("N2");


                //calculating the InvoiceTotal ,which is the sum of the shipping, invoice and duty amount.
                decimal total = (CommonUtility.Util.if_dec(trans.DutyAmount, 0.00M) + CommonUtility.Util.if_dec(trans.FreightAmount, 0.00M)) + pnlTransOrder.InvoiceAmt;

                TextBox txt = ((TextBox)pnlTransOrder.FindControl("InvoiceTotal"));

                if (txt != null)
                    txt.Text = total.ToString("N2");
            }
        }

        public CreditCardTransaction BindValues(CreditCardTransaction trans)
        {
            if (trans == null)
                trans = new CreditCardTransaction();

            if (ReferenceNumber1.Text.Trim() == string.Empty && trans.TransID.ToString() != string.Empty && trans.TransID.ToString() != "0")
                ReferenceNumber1.Text = trans.TransID.ToString();

            trans.ReferenceNumber = ReferenceNumber1.Text;
            trans.TaxAmount = TaxAmount1.Text.ToString();
            trans.ShipToPostalCode = ShipToPostalCode.Text.ToString();
            trans.ShipToCountryCode = ShipToCountryCode.SelectedValue;
            trans.ShipFromPostalCode = ShipFromPostalCode.Text.ToString();

            return trans;
        }

        public void SetReadOnly()
        {
            if (ReadOnly)
            {
                ReferenceNumber1.ReadOnly = true;
                TaxAmount1.ReadOnly = true;
                ShipToPostalCode.ReadOnly = true;
                ShipToCountryCode.Enabled = false;
                ShipFromPostalCode.ReadOnly = true;
                pnlTransOrder.ReadOnly = true;
                DisableAllValidations();
            }

        }

        public void DisableAllValidations()
        {
            ReferenceNumberRequired.Enabled = false;
            RegularReferenceNumber.Enabled = false;
            TaxAmountRequired.Enabled = false;
            ShipToPostalCodeRequired.Enabled = false;
            RegularShipToPostalCode.Enabled = false;
            ShipFromPostalCodeRequired.Enabled = false;
            RegularShipFromPostalCode.Enabled = false;
            ShipToCountryCodeRequired.Enabled = false;
            //ReferenceNumberImg.Visible = false;
            TaxAmountImg.Visible = false;
            //ShipToPostalCodeImg.Visible = false;
            //ShipFromPostalCodeImg.Visible = false;
            //ShipToCountryCodeImg.Visible = false;
            pnlTransOrder.DisableValidations();

        }

        public void FormNew()
        {
            pnlTransOrder.GridIndex = -1;
            HtmlGenericControl pnl = ((HtmlGenericControl)pnlTransOrder.FindControl("pnlItems"));
            pnl.Style["display"] = "inline";
            pnlTransOrder.Adding = true;
            pnlTransOrder.FormClear();
        }

        public decimal calculateItemTotal(long TransID)
        {
            decimal total = 0.0M;
            List<TransactionItem> lstItems = new List<TransactionItem>();
            DataCreditCardTransaction data = new DataCreditCardTransaction();

            pxp.FormPanels.wucTransOrderInfo pnlTransOrder = (wucTransOrderInfo)this.FindControl("pnlTransOrder");
            HtmlGenericControl itemsPanel = (HtmlGenericControl)pnlTransOrder.FindControl("pnlItems");
            int quan = 0; decimal ucost = 0.0M, tax = 0.0M; int id = 0;decimal taxAmt = 0.0M;

            if (itemsPanel != null && itemsPanel.Style["display"] != "none")
            {
                if (pnlTransOrder.Adding)
                {
                    TextBox quantity = ((TextBox)pnlTransOrder.FindControl("Quantity"));

                    if (quantity != null)
                        int.TryParse(quantity.Text.Trim(), out quan);

                    TextBox UnitCost = ((TextBox)pnlTransOrder.FindControl("UnitCost"));

                    if (UnitCost != null)
                        decimal.TryParse(UnitCost.Text.ToString(), out ucost);

                    TextBox TaxRate = ((TextBox)pnlTransOrder.FindControl("TaxRate"));

                    if (TaxRate != null)
                    {
                        decimal.TryParse(TaxRate.Text.ToString(), out tax);
                        taxAmt = (tax * ucost) / 100.00M;
                    }

                    total += ((quan * ucost) + taxAmt);

                }
                else
                {
                    HiddenField hdnid = ((HiddenField)pnlTransOrder.FindControl("ID"));

                    if (hdnid != null)
                        int.TryParse(hdnid.Value, out id);

                    TextBox quantity = ((TextBox)pnlTransOrder.FindControl("Quantity"));

                    if (quantity != null)
                        int.TryParse(quantity.Text.Trim(), out quan);

                    TextBox UnitCost = ((TextBox)pnlTransOrder.FindControl("UnitCost"));

                    if (UnitCost != null)
                        decimal.TryParse(UnitCost.Text.ToString(), out ucost);

                    TextBox TaxRate = ((TextBox)pnlTransOrder.FindControl("TaxRate"));

                    if (TaxRate != null)
                    {
                        decimal.TryParse(TaxRate.Text.ToString(), out tax);
                        taxAmt = (tax * ucost) / 100.00M;
                    }

                    total += ((quan * ucost) + taxAmt);
                }
            }

            if (TransID > 0 && !pnlTransOrder.isChargeAgain)
            {
                lstItems = data.GetTransactionItemslist(TransID);

                if (lstItems.Count > 0)
                {
                    for (int i = 0; i < lstItems.Count; i++)
                    {
                        if (id != lstItems[i].ID)
                            total += ((lstItems[i].Quantity * lstItems[i].UnitCost) + lstItems[i].TaxAmount);
                    }
                }
            }

            return total;
        }

        public void SetRequiredFields()
        {
            LevelDataFields objLevelDataFields = new LevelDataFields();

            if (UserSessions.CurrentMerchant != null)
            {
                if (UserSessions.CurrentMerchant.LevelDataSettings == null)
                {
                    objLevelDataFields = DataAccess.DataMerchantAppDao.GetMerchantLevelSettings(UserSessions.CurrentMerchant.ID);
                    UserSessions.CurrentMerchant.LevelDataSettings = objLevelDataFields;
                }
                else
                    objLevelDataFields = UserSessions.CurrentMerchant.LevelDataSettings;

                if (objLevelDataFields != null)
                {
                    /* required Fields*/

                    ReferenceNumberRequired.Enabled = objLevelDataFields.RequiredCustomerRefNumber;
                    ReferenceNumberImg.Visible = objLevelDataFields.RequiredCustomerRefNumber;

                    TaxAmountRequired.Enabled = objLevelDataFields.RequiredSalesTaxAmount;
                    TaxAmountImg.Visible = objLevelDataFields.RequiredSalesTaxAmount;

                    ShipToPostalCodeImg.Visible = objLevelDataFields.RequiredDestinationZipCode;
                    ShipToPostalCodeRequired.Enabled = objLevelDataFields.RequiredDestinationZipCode;

                    ShipFromPostalCodeImg.Visible = objLevelDataFields.RequiredShipFromZip;
                    ShipFromPostalCodeRequired.Enabled = objLevelDataFields.RequiredShipFromZip;

                    ShipToCountryCodeRequired.Enabled = objLevelDataFields.RequiredDestinationCountryCode;
                    ShipToCountryCodeImg.Visible = objLevelDataFields.RequiredDestinationCountryCode;

                    RegularReferenceNumber.Enabled = true;                   
                    RegularShipToPostalCode.Enabled = true;
                    RegularShipFromPostalCode.Enabled = true;

                    DisplayFields(objLevelDataFields);

                    pnlTransOrder.SetRequiredFields(objLevelDataFields);
                }
                
            }

        }

        public void DisplayFields(LevelDataFields objLevelDataFields)
        {

            if (UserSessions.CurrentMerchant != null)
            {               
                if (objLevelDataFields != null)
                {
                    /* display */
                    pnlRefNumber.Visible = objLevelDataFields.DisplayCustomerRefNumber;
                    pnlTaxAmount.Visible = objLevelDataFields.DisplaySalesTaxAmount;

                    pnlDestZip.Visible = objLevelDataFields.DisplayDestinationZipCode;
                    pnlFromZip.Visible = objLevelDataFields.DisplayShipFromZip;
                    pnlCountry.Visible = objLevelDataFields.DisplayDestinationCountryCode;

                    divLevel2.Visible = !(!objLevelDataFields.DisplayCustomerRefNumber && !objLevelDataFields.DisplaySalesTaxAmount);
                    
                    bool isdisplayed = pnlTransOrder.DisplayFields(objLevelDataFields);

                    divLevel3.Visible = isdisplayed || !(!objLevelDataFields.DisplayAlternateTaxAmount && !objLevelDataFields.DisplayDestinationZipCode &&
                        !objLevelDataFields.DisplayShipFromZip && !objLevelDataFields.DisplayDestinationCountryCode);
                }

            }

        }

        public void SetDefaultValues()
        {
            if (UserSessions.CurrentMerchant != null)
            {
                LevelDataFields objLevelDataSettings = new LevelDataFields();
                LookupHandler.LoadAvailableCountries(ShipToCountryCode, false);

                if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                {
                    objLevelDataSettings = UserSessions.CurrentMerchant.LevelDataSettings;

                    if (!string.IsNullOrEmpty(objLevelDataSettings.DefaultCustomerRefNumber))
                        ReferenceNumber1.Text = objLevelDataSettings.DefaultCustomerRefNumber.Trim();

                    if (objLevelDataSettings.DefaultSalesTaxAmount == null || objLevelDataSettings.DefaultSalesTaxAmount.Trim() == string.Empty)
                        TaxAmount1.Text = "0.00";
                    else
                        TaxAmount1.Text = CommonUtility.Util.if_dec(objLevelDataSettings.DefaultSalesTaxAmount.Trim(),0.00M).ToString("0.00");

                    if (objLevelDataSettings.DefaultDestinationCountryCode == null || objLevelDataSettings.DefaultDestinationCountryCode.Replace("-1", "").Trim() == string.Empty)
                        ListHandler.ListFindItem(ShipToCountryCode, "USA");
                    else
                        ListHandler.ListFindItem(ShipToCountryCode, objLevelDataSettings.DefaultDestinationCountryCode.Trim());

                    if (objLevelDataSettings.DefaultShipFromZip == null || objLevelDataSettings.DefaultShipFromZip.Trim() == string.Empty)
                        ShipFromPostalCode.Text = UserSessions.CurrentMerchant.BusinessZip;
                    else
                        ShipFromPostalCode.Text = objLevelDataSettings.DefaultShipFromZip.Trim();

                    if (objLevelDataSettings.DefaultDestinationZipCode == null || objLevelDataSettings.DefaultDestinationZipCode.Trim() == string.Empty)
                        ShipToPostalCode.Text = UserSessions.CurrentMerchant.BusinessMailingZip;
                    else
                        ShipToPostalCode.Text = objLevelDataSettings.DefaultDestinationZipCode.Trim();
                }
                else
                {
                    ReferenceNumber1.Text = "0";
                    TaxAmount1.Text = "0.00";
                    ListHandler.ListFindItem(ShipToCountryCode, "USA");
                    ShipFromPostalCode.Text = UserSessions.CurrentMerchant.BusinessZip;
                    ShipToPostalCode.Text = UserSessions.CurrentMerchant.BusinessMailingZip;
                }
              
            }
                      
            pnlTransOrder.SetDefaultValues();

        }

        public TransactionItem BindItemValues(TransactionItem item)
        {
            return pnlTransOrder.BindFormValues(item);
        }

        public void FormClear()
        {
            SetDefaultValues();
        }

    }
}
