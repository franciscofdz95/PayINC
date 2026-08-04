using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using System.Collections;
using System.Text;

namespace pxp.FormPanels
{
    public partial class wucTransOrderInfo : System.Web.UI.UserControl
    {
        
        public int GridIndex
        {
            get { return grd.SelectedIndex; }
            set { grd.SelectedIndex = GridIndex; }
        }

        public delegate void GridRowCommandHandler(object sender, GridViewCommandEventArgs e, long TransID,GridViewRow grdRow);
        public event GridRowCommandHandler GridRowCommand;

        private decimal total = 0.00M;

        public decimal InvoiceAmt
        {
            get { if (InvoiceAmount.Text == string.Empty) return 0.00M; else return decimal.Parse(InvoiceAmount.Text); }
        }

        public Hashtable m_Prms
        {
            get
            {
                if (ViewState["m_Prms"] == null)
                    return null;
                else
                    return (Hashtable)ViewState["m_Prms"];
            }
            set { ViewState["m_Prms"] = value; }
        }

        public int CurrentPage
        {
            get
            {
                if (ViewState["CurrentPage"] == null)
                    return 1;
                else
                    return (int)ViewState["CurrentPage"];
            }
            set { ViewState["CurrentPage"] = value; }
        }

        public int PageSize
        {
            get
            {
                if (ViewState["PageSize"] == null)
                    return 10;
                else
                    return (int)ViewState["PageSize"];
            }
            set { ViewState["PageSize"] = value; }
        }

        public SortDirection SortDirectionSearch
        {
            get
            {
                if (ViewState["SortDirectionSearch"] == null)
                    return SortDirection.Descending;
                else
                    return (SortDirection)ViewState["SortDirectionSearch"];
            }
            set { ViewState["SortDirectionSearch"] = value; }
        }

        public string SortOrder
        {
            get
            {
                if (ViewState["SortOrder"] == null)
                    return string.Empty;
                else
                    return ViewState["SortOrder"].ToString();
            }
            set { ViewState["SortOrder"] = value; }
        }

        public bool Adding
        {
            get { if (ViewState["Adding"] != null) return (bool)ViewState["Adding"]; else return false; }
            set { ViewState["Adding"] = value; }
        }

        public long TransID
        {
            get { if (ViewState["transID"] != null) return (long)ViewState["transID"]; else return 0; }
            set { ViewState["transID"] = value; }
        }

        public bool ReadOnly
        {
            get { if (ViewState["ReadOnly"] != null) return (bool)ViewState["ReadOnly"]; else return false; }
            set { ViewState["ReadOnly"] = value; }
        }

        public bool isChargeAgain
        {
            get { if (ViewState["isChargeAgain"] != null) return (bool)ViewState["isChargeAgain"]; else return false; }
            set { ViewState["isChargeAgain"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
                
            if (!IsPostBack)
            {
                if (ReadOnly)
                    SetReadOnly();
            }
        }

        private void SetReadOnly()
        {
            pnlItems.Attributes.Add("style", "display:none;");
            DisableValidations();
            FreightAmount.ReadOnly = ReadOnly;
            DutyAmount.ReadOnly = ReadOnly;

            if (grd.Rows.Count > 0)
                grd.Columns[0].Visible = !ReadOnly;
        }

        public void FormShow(long transID)
        {

            if (transID > 0 && !isChargeAgain)
            {
                DataCreditCardTransaction data = new DataCreditCardTransaction();
                DataTable dt = data.GetTransactionItems(transID);
                grd.DataSource = dt;
                TransID = transID;
            }
            else
            {
                grd.DataSource = null;
            }

            grd.DataBind();

            if (grd.Rows.Count == 0)
            {
                this.Adding = true;
                InvoiceAmount.Text = "0.00";
            }
           
            SetReadOnly();
        }

        protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.CurrentPage = e.NewPageIndex + 1;
            FormShow(this.TransID);
        }

        protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            switch (e.Row.RowType)
            {
                case DataControlRowType.Header:

                    total = 0.00M;

                    break;

                case DataControlRowType.DataRow:

                    LinkButton lnk1 = ((LinkButton)e.Row.Cells[0].FindControl("lnkDelete"));
                    LinkButton lnk3 = ((LinkButton)e.Row.Cells[0].FindControl("lnkEdit"));

                    lnk1.CssClass = "boxEnabled";
                    lnk3.CssClass = "boxEnabled";

                    lnk1.Enabled = lnk3.Enabled = true;

                    lnk3.Visible = (TransID > 0 && !isChargeAgain);

                    if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                    {
                        LevelDataFields objLevelDataFields = UserSessions.CurrentMerchant.LevelDataSettings;

                        if (lnk3 != null && lnk3.Visible)
                        {
                            lnk3.Visible = (objLevelDataFields.DisplayProductCode || objLevelDataFields.DisplayTaxRate || objLevelDataFields.DisplayQuantity ||
                                objLevelDataFields.DisplayDescription);
                        }

                    }

                    decimal itemTotal = (DataLayer.Field2IntSafe(DataBinder.Eval(e.Row.DataItem, "Quantity")) *
                        DataLayer.Field2DecSafe(DataBinder.Eval(e.Row.DataItem, "UnitCost"))) +
                        DataLayer.Field2DecSafe(DataBinder.Eval(e.Row.DataItem, "TaxAmount"));

                    e.Row.Cells[grd.Columns.Count - 1].Text = itemTotal.ToString("N2");
                    total += itemTotal;

                    break;

                case DataControlRowType.Footer:
                    InvoiceAmount.Text = total.ToString("N2");
                    break;

            }
        }

        protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow grdRow = null;
            Hashtable prms = new Hashtable();
            DataCreditCardTransaction data = new DataCreditCardTransaction();
            TransactionItem item = null;
            int RecordID = 0;

            string display = CommonUtility.Util.if_s(pnlItems.Style["display"]);
            pnlItems.Attributes.Add("style", "display:none;");
            DisableValidations();
            clearLineItems();

            grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            RecordID = DataLayer.Field2IntSafe(grd.DataKeys[grdRow.RowIndex].Value);

            prms.Add("@ID", RecordID);
            prms.Add("transID", this.TransID);
            item = data.GetTransactionItem(prms);
            
            grd.SelectedIndex = grdRow.RowIndex;

            switch (e.CommandName)
            {
                case "EditItem":

                    if (item != null)
                    {
                        grd.SelectedIndex = grdRow.RowIndex;
                        BindValues(item);
                        pnlItems.Attributes.Add("style", "display:inline;");
                        SetRequiredFields(UserSessions.CurrentMerchant.LevelDataSettings);
                        this.Adding = false;
                    }

                    break;

                case "DeleteItem":

                    if (item != null)
                    {
                        if (this.TransID > 0 && !isChargeAgain)
                        {
                            prms.Clear();
                            prms.Add("@TransID", this.TransID);
                            prms.Add("@ID", RecordID);
                            data.DeleteTransactionItem(prms);
                        }


                        grd.SelectedIndex = -1;

                        FormShow(this.TransID);

                    }

                    if (this.GridRowCommand != null)
                    {
                        this.GridRowCommand(sender, e, TransID, grdRow);
                    }

                    if (display != string.Empty)
                    {
                        pnlItems.Style["display"] = display;
                    }

                    break;
              
            }

        }

        public void BindValues(TransactionItem item)
        {
            if (item != null)
            {
                FormBinding.BindObjectToControls(item, pnlItems);
                ID.Value = item.ID.ToString();
            }
        }

        protected void grd_Sorting(object sender, GridViewSortEventArgs e)
        {
            this.CurrentPage = 1;
            this.SortOrder = e.SortExpression;
            this.SortDirectionSearch = e.SortDirection;
            FormShow(this.TransID);
        }

        private int ConvertSortDirectionToSql(SortDirection direction)
        {
            int newSortDirection;

            switch (direction)
            {
                case SortDirection.Descending:
                    newSortDirection = 1;
                    this.SortDirectionSearch = SortDirection.Descending;
                    break;

                default:
                    newSortDirection = 0;
                    this.SortDirectionSearch = SortDirection.Ascending;
                    break;
            }

            return newSortDirection;
        }

        protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            grd.PageIndex = 0;
            this.CurrentPage = 1;
            grd.SelectedIndex = -1;
            FormShow(this.TransID);
        }

        private void clearLineItems()
        {
            if (UserSessions.CurrentMerchant != null)
            {
                LevelDataFields objLevelDataSettings = new LevelDataFields();

                if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                {                   
                    objLevelDataSettings = UserSessions.CurrentMerchant.LevelDataSettings;

                    TaxRate.Text = CommonUtility.Util.if_dec(objLevelDataSettings.DefaultTaxRate,0.00M).ToString("0.00");
                                                          
                    if(CommonUtility.Util.if_i(objLevelDataSettings.DefaultQuantity,1) <= 1)
                        Quantity.Text = "1";
                    else Quantity.Text = CommonUtility.Util.if_i(objLevelDataSettings.DefaultQuantity, 1).ToString();

                    if (CommonUtility.Util.if_s(objLevelDataSettings.DefaultProductCode).Trim() == string.Empty)
                        ProductCode.Text = UserSessions.CurrentMerchant.SicCode;
                    else
                        ProductCode.Text = objLevelDataSettings.DefaultProductCode.Trim();

                    if (CommonUtility.Util.if_s(objLevelDataSettings.DefaultDescription).Trim() == string.Empty)
                    {
                      Description.Text = "Goods and Services";
                    }
                    else
                        Description.Text = objLevelDataSettings.DefaultDescription.Trim();

                }
                else
                {
                    Quantity.Text = "1";
                    TaxRate.Text = "0.00";
                    ProductCode.Text = UserSessions.CurrentMerchant.SicCode;
                    Description.Text = "Goods and Services";
                }

                UnitCost.Text = "1.0"; 

                if (grd.Rows.Count == 0)
                {
                    if (pnlItems.Style["display"] == "none")
                    {
                        InvoiceAmount.Text = "0.00";
                    }
                    else
                        InvoiceAmount.Text = CommonUtility.Util.if_dec(1 * CommonUtility.Util.if_i(Quantity.Text, 1), 0.00M).ToString();
                }

            }
        }

        public bool FormSave()
        {
            bool perform = true;
            TransactionItem item = null;
            DataCreditCardTransaction data = new DataCreditCardTransaction();

            if (pnlItems.Style["display"] == "none" && grd.Rows.Count == 0)
            {
                 FormClear();
                 this.Adding = true;
                 item = new TransactionItem();

                 CreditCardTransaction trans = data.GetCCTransaction(UserSessions.CurrentMerchant.ID, TransID);
                 UnitCost.Text = trans.Amount.ToString("0.00");
                 Quantity.Text = "1";

            }
            else if (pnlItems.Style["display"] != "none")
            {
                item = new TransactionItem();
            }

            if (item != null)
            {
                item = BindFormValues(item);

                perform = false;

                if (this.Adding)
                {
                    perform = data.AddTransactionItem(item, this.TransID);
                }
                else
                {
                    perform = data.UpdateTransactionItem(item, this.TransID);
                }

                FormClear();
            }

            return perform;
        }
    
        public void FormClear()
        {
            clearLineItems();
        }

        public string FormDataCheck()
        {

            StringBuilder error = new StringBuilder();
            LevelDataFields objLevelDataFields = new LevelDataFields();

            if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                objLevelDataFields = UserSessions.CurrentMerchant.LevelDataSettings;

            if (pnlItems.Style["dislay"] == "inline")
            {
                if (objLevelDataFields.RequiredProductCode && ProductCode.Text == string.Empty)
                    error.Append("Please enter Product code.| ");

                if (objLevelDataFields.RequiredDescription && Description.Text == string.Empty)
                    error.Append("Please enter Description.| ");

                if (objLevelDataFields.RequiredQuantity && Quantity.Text == string.Empty)
                    error.Append("Please enter Quantity.| ");

                if (UnitCost.Text == string.Empty)
                    error.Append("Please enter Unit cost.| ");

                if (objLevelDataFields.RequiredTaxRate && TaxRate.Text == string.Empty)
                    error.Append("Please enter Tax rate.| ");
            }

            if (objLevelDataFields.RequiredFreightAmount && FreightAmount.Text == string.Empty)
                error.Append("Please enter Freight amount.| ");

            if (objLevelDataFields.RequiredDutyAmount && DutyAmount.Text == string.Empty)
                error.Append("Please enter Duty amount.| ");

            string err = ValidateFormData();
            error.Append(err);

            return error.ToString().Trim();
        }

        public string ValidateFormData()
        {
            StringBuilder error = new StringBuilder();
            LevelDataFields objLevelDataFields = new LevelDataFields();

            if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                objLevelDataFields = UserSessions.CurrentMerchant.LevelDataSettings;


            if (pnlItems.Style["display"] == "inline")
            {
                if (objLevelDataFields.DisplayProductCode && (!CommonUtility.Validation.IsAlphaNumericSpace(ProductCode.Text, null) || ProductCode.Text.Trim() == string.Empty || ProductCode.Text == "0"))
                    error.Append("Enter a valid Product Code.| ");

                if (objLevelDataFields.DisplayDescription && (!CommonUtility.Validation.IsAlphaNumericSpace(Description.Text, null) || Description.Text.Trim() == string.Empty || Description.Text == "0"))
                    error.Append("Enter a valid Description.| ");

                if (objLevelDataFields.DisplayQuantity && (!CommonUtility.Validation.IsNumeric(Quantity.Text, null) || Quantity.Text == string.Empty || CommonUtility.Util.if_i(Quantity.Text.Trim(), 0) <= 0))
                    error.Append("Enter a valid Quantity.| ");

                if ((!CommonUtility.Validation.IsCurrency(UnitCost.Text, null) && !CommonUtility.Validation.IsNumeric(UnitCost.Text, 12)) || UnitCost.Text == string.Empty)
                    error.Append("Enter a valid Unit Cost.| ");

                if (CommonUtility.Util.if_dec(UnitCost.Text, 0.00M) <= 0.00M)
                    error.Append("Unit Cost should be greater than 0.| ");

                if (objLevelDataFields.DisplayTaxRate && !CommonUtility.Validation.IsCurrency(TaxRate.Text, null) && !CommonUtility.Validation.IsNumeric(TaxRate.Text, 12))
                    error.Append("Enter a valid Tax Rate.| ");

                if (objLevelDataFields.DisplayTaxRate && (CommonUtility.Util.if_dec(TaxRate.Text, 0.00M) < 0.00M || CommonUtility.Util.if_dec(TaxRate.Text, 0.00M) > 100.00M))
                    error.Append("Tax Rate should be between 0 and 100.| ");
            }

            if (objLevelDataFields.DisplayFreightAmount && ((!CommonUtility.Validation.IsCurrency(FreightAmount.Text, null) && !CommonUtility.Validation.IsNumeric(FreightAmount.Text, 12)) || CommonUtility.Util.if_dec(FreightAmount.Text, 0.00M) < 0.00M))
                error.Append("Enter a valid Freight Amount.| ");

            if (objLevelDataFields.DisplayDutyAmount && ((!CommonUtility.Validation.IsCurrency(DutyAmount.Text, null) && !CommonUtility.Validation.IsNumeric(DutyAmount.Text, 12)) || CommonUtility.Util.if_dec(DutyAmount.Text, 0.00M) < 0.00M))
                error.Append("Enter a valid Duty Amount.| ");

            return error.ToString().Trim();
        }
       
        public void SetRequiredFields(LevelDataFields objLevelDataFields)
        {
            if (objLevelDataFields != null && pnlItems.Style["display"] == "inline")
            {
                /* required */

                //ProductRegular.Enabled = objLevelDataFields.RequiredProductCode;
                ProductRequired.Enabled = objLevelDataFields.RequiredProductCode;
                ProductImg.Visible = objLevelDataFields.RequiredProductCode;

                DescriptionRequired.Enabled = objLevelDataFields.RequiredDescription;
                //DescriptionRegular.Enabled = objLevelDataFields.RequiredDescription;
                DescriptionImg.Visible = objLevelDataFields.RequiredDescription;

                //QuantityRange.Enabled = objLevelDataFields.RequiredQuantity;
                QuantityImg.Visible = objLevelDataFields.RequiredQuantity;

                //CommodityImg.Visible = objLevelDataFields.RequiredItemCommodityCode;
                //CommodityRequired.Enabled = objLevelDataFields.RequiredItemCommodityCode;
                //CommodityRegular.Enabled = objLevelDataFields.RequiredItemCommodityCode;

                TaxRateRange.Enabled = objLevelDataFields.RequiredTaxRate;
                TaxRateImg.Visible = objLevelDataFields.RequiredTaxRate;

                FreightImg.Visible = objLevelDataFields.RequiredFreightAmount;
                FreightRequired.Enabled = objLevelDataFields.RequiredFreightAmount;
                //FreightRange.Enabled = objLevelDataFields.RequiredFreightAmount;

                DutyImg.Visible = objLevelDataFields.RequiredDutyAmount;
                DutyRequired.Enabled = objLevelDataFields.RequiredDutyAmount;
                //DutyRange.Enabled = objLevelDataFields.RequiredDutyAmount;

                //UnitofMeasure.Text = objLevelDataFields.DefaultUnitofMeasure;
                //UnitOfMeasureImg.Visible = objLevelDataFields.RequiredUnitofMeasure;
                //UnitofMeasureRequired.Enabled = objLevelDataFields.RequiredUnitofMeasure;

                DisplayFields(objLevelDataFields);
            }

        }

        public bool DisplayFields(LevelDataFields objLevelDataFields)
        {
            bool perform = false;
            grd.Visible = true;

            if (objLevelDataFields != null)
            {
                /* display */
                pnlProduct.Visible = objLevelDataFields.DisplayProductCode;
                pnlTaxRate.Visible = objLevelDataFields.DisplayTaxRate;
                pnlQuantity.Visible = objLevelDataFields.DisplayQuantity;
                pnlDescription.Visible = objLevelDataFields.DisplayDescription;
                pnlDuty.Visible = objLevelDataFields.DisplayDutyAmount;
                pnlFreight.Visible = objLevelDataFields.DisplayFreightAmount;

                perform = !(!objLevelDataFields.DisplayProductCode && !objLevelDataFields.DisplayTaxRate && !objLevelDataFields.DisplayQuantity &&
                    !objLevelDataFields.DisplayDescription && !objLevelDataFields.DisplayDutyAmount && !objLevelDataFields.DisplayFreightAmount);
            }

            if ((!objLevelDataFields.DisplayProductCode && !objLevelDataFields.DisplayTaxRate && !objLevelDataFields.DisplayQuantity &&
                    !objLevelDataFields.DisplayDescription) && grd.Rows.Count == 0)
                grd.Visible = false;


            //DescriptionRegular.Enabled = true;
            QuantityRange.Enabled = true;
            TaxRateRange.Enabled = true;
            FreightRange.Enabled = true;
            DutyRange.Enabled = true;
            UnitCostRange.Enabled = true;

            return perform || (grd.Rows.Count == 0);

        }
      
        public void SetDefaultValues()
        {
            if(UserSessions.CurrentMerchant !=null) 
            {
                LevelDataFields objLevelDataSettings = new LevelDataFields();

                if (UserSessions.CurrentMerchant.LevelDataSettings != null)
                {
                    objLevelDataSettings = UserSessions.CurrentMerchant.LevelDataSettings;
                    
                    FreightAmount.Text = CommonUtility.Util.if_dec(objLevelDataSettings.DefaultFreightAmount, 0.00M).ToString("0.00");
                    DutyAmount.Text = CommonUtility.Util.if_dec(objLevelDataSettings.DefaultDutyAmount, 0.00M).ToString("0.00");
                    InvoiceTotal.Text = (CommonUtility.Util.if_dec(objLevelDataSettings.DefaultFreightAmount, 0.00M) + CommonUtility.Util.if_dec(objLevelDataSettings.DefaultDutyAmount, 0.00M)).ToString("0.00");
                }
                else
                {
                    FreightAmount.Text = "0.00";
                    DutyAmount.Text = "0.00";
                    InvoiceTotal.Text = "0.00";
                }
                
                clearLineItems();
            }

        }
        
        public void DisableValidations()
        {
            ProductRegular.Enabled = false;
            ProductRequired.Enabled = false;
            DescriptionRequired.Enabled = false;
            //DescriptionRegular.Enabled = false;
            QuantityRange.Enabled = false;
            TaxRateRange.Enabled = false;
            FreightRequired.Enabled = false;
            FreightRange.Enabled = false;
            DutyRequired.Enabled = false;
            DutyRange.Enabled = false;
            TaxRateRange.Enabled = false;
            UnitCostRequired.Enabled = false;
            UnitCostRange.Enabled = false;
            //ProductImg.Visible = false;
            //DescriptionImg.Visible = false;
            //QuantityImg.Visible = false;
            //TaxRateImg.Visible = false;
            //FreightImg.Visible = false;
            //DutyImg.Visible = false;
            //UnitCostImg.Visible = false;            
        }

        public TransactionItem BindFormValues(TransactionItem item)
        {
            int value = 0;

            int.TryParse(ID.Value, out value);

            if (pnlItems.Style["display"] != "none" || (pnlItems.Style["display"] == "none" && grd.Rows.Count == 0))
            {
                item.ID = value;
                item.Description = Description.Text.Trim();
                item.ProductCode = ProductCode.Text.Trim();
                item.Quantity = CommonUtility.Util.if_i(Quantity.Text.Trim(), 1);
                item.TaxRate = CommonUtility.Util.if_dec(TaxRate.Text.Trim(), 0.00M);
                item.UnitCost = CommonUtility.Util.if_dec(UnitCost.Text.Trim(), 1.00M);
                item.TaxAmount = (item.TaxRate * item.UnitCost * item.Quantity) / 100;
                item.TotalAmount = (item.Quantity * item.UnitCost) + item.TaxAmount;
            }
            
            return item;

        }
    
    }
}