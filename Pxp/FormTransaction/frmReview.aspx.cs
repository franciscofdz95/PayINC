using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using System.Collections;
using PaymentXP.Facade;
using PaymentXP.DataObjects;


 public partial class frmReview : frmBaseSearch
 {

     protected void Page_Load(object sender, EventArgs e)
     {
         this.Master.SetActiveMenu(WebEnums.eMenu.FXP_Review);

         grdCCSales.GridTitle = "Credit Card Review Queue";
         grdCCSales.DataSourceSelectCountMethod = "GetCCTransactionsPagingRowCount";
         grdCCSales.DataSourceSelectMethod = "GetCCTransactionsPaging";

         grdACHSales.GridTitle = "ACH Review Queue";
         grdACHSales.DataSourceSelectCountMethod = "GetACHReviewTransactionsPagingRowCount";
         grdACHSales.DataSourceSelectMethod = "GetACHReviewTransactionsPaging";

         this.Form.DefaultButton = this.btnSearch.UniqueID;

         if (!this.IsPostBack)
         {
             //bind filter drop down list
             LookupHandler.LoadPaymentMethods(PaymentMethod);
             SearchParameter sp = null;

             // on initial load
             if (CommonUtility.Util.if_s(Request.QueryString["DR"]) != "")
             {
                 string date = Request.QueryString["DR"].ToString();
                 DateTime resultDate;

                 if (DateTime.TryParseExact(date, "yyyyMMdd", new CultureInfo("en-US"), DateTimeStyles.None, out resultDate))
                 {
                     sp = new SearchParameter();
                     sp.SearchBeginDate = resultDate.ToString("MM/dd/yyyy");
                     sp.SearchEndDate = resultDate.ToString("MM/dd/yyyy");
                 }
             }
             else if (CommonUtility.Util.if_s(Request.QueryString["TR"]) != "")
             {
                 string date = Request.QueryString["TR"].ToString();
                 DateTime resultDate;

                 if (DateTime.TryParseExact(date, "yyyyMMdd", new CultureInfo("en-US"), DateTimeStyles.None, out resultDate))
                 {
                     sp = new SearchParameter();
                     sp.SearchBeginDate = UserSessions.CurrentMerchant.DateCreated.ToShortDateString();
                     sp.SearchEndDate = resultDate.ToString("MM/dd/yyyy");
                 }
             }
             else
             {
                 sp = (SearchParameter)this.SearchParameters;

             }

             if (sp != null)
             {
                 // populate with saved search params
                 FormBinding.BindObjectToControls(sp, pnlSearch);
                 this.SearchParameters = sp;
                 
                 ListHandler.ListFindItem(PaymentMethod, sp.PaymentMethod);                 
             }
             else
             {
                 // otherwise default to our own
                 this.FormClear();
             }

            if (this.PaymentMethod.SelectedIndex != -1)
                 this.SetPanelPaymentType();

             this.Search(true);
         }
     }

     public override void Search(bool IsOnLoad)
     {
         SearchParameter sp;

         //Populate search fields
         if (IsOnLoad && this.SearchParameters != null)
         {
             sp = (SearchParameter)this.SearchParameters;
             FormBinding.BindObjectToControls(sp, pnlSearch);
         }

         //hash table is use to store parameters which will be passed to the stored procedure
         Hashtable prms = new Hashtable();

         if (this.SearchParameters != null)
         {

             // save new search params
             sp = new SearchParameter();
             FormBinding.BindControlsToObject(sp, pnlSearch);
             this.SearchParameters = sp;

             prms.Add("@BeginPostedDate", SearchBeginDate.Text);
             prms.Add("@EndPostedDate", SearchEndDate.Text);

             if (TransID.Text != string.Empty)
             {
                 if (TransID.Text == "0")
                     TransID.Text = string.Empty;
                 else
                     prms.Add("@TransID", Convert.ToInt64(TransID.Text));
             }
             
             
             if (CustomerID.Text.Trim() != string.Empty)
                 prms.Add("@CustomerID", CustomerID.Text);

             
             if (CustomerName.Text.Trim() != string.Empty)
                 prms.Add("@CustomerName", CustomerName.Text);


             if (Last4CC.Text != string.Empty)
                 prms.Add("@AccountNoLastFour", Last4CC.Text);


             if (AccountName.Text != string.Empty)
                 prms.Add("@AccountName", AccountName.Text);

             if (Amount.Text != string.Empty)
             {
                 if (Amount.Text == "0")
                     Amount.Text = string.Empty;
                 else
                     prms.Add("@Amount", Convert.ToDecimal(Amount.Text));
             }

             if (ReferenceNumber.Text != string.Empty)
                 prms.Add("@RefID", ReferenceNumber.Text);

             if (RecurID.Text != string.Empty)
                 prms.Add("@RecurringPaymentID", RecurID.Text);

             prms.Add("@StatusID", Constant.RESULT_REVIEW);
             prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
             prms.Add("@CurrentPage", 1);

             if (!this.ddlFilters.SelectedValue.Equals("0"))
                 prms.Add("@FilterID", this.ddlFilters.SelectedValue);


             switch (this.PaymentMethod.SelectedItem.Value)
             {
                 case "ACH":
                     
                     this.LoadACHSales(prms);

                     break;

                 case "CC":
                 case "PayPal":

                     prms.Add("@TransTypeList", "310,312"); // authorization, sale

                     if (ClerkID.Text != string.Empty)
                         prms.Add("@ClerkID", ClerkID.Text);
                     
                     this.LoadCCSales(prms);

                     break;

             }

         }
     }

     private void FormClear()
     {
         FormHandler.ClearAllControls(pnlSearch);
         this.SearchParameters = null;

         SearchBeginDate.Text = DateTime.Today.AddMonths(-2).ToString("MM/dd/yyyy");
         SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

         this.SearchParameters = new SearchParameter();

         ((SearchParameter)(this.SearchParameters)).SearchBeginDate = SearchBeginDate.Text;
         ((SearchParameter)(this.SearchParameters)).SearchEndDate = SearchEndDate.Text;
         
         grdACHSales.ClearGrid();
         grdCCSales.ClearGrid();

     }

     protected void btnSearch_Click(object sender, EventArgs e)
     {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.DateRangeValidator.IsValid = false;
            this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
            return;
        }

        this.SearchParameters = new SearchParameter();
        this.SetPanel();
        this.SetPanelPaymentType();
        this.Search(false);
     }

     protected void btnReset_Click(object sender, EventArgs e)
     {
         this.FormClear();
     }

     protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
     {
         this.Search(false);
     }

     protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
     {
         this.SetPanel();
         this.SetPanelPaymentType();
         this.Search(false);
     }

     private void SetPanel()
     {
         lblClerkID.Visible = PaymentMethod.SelectedItem.Value == "CC";
         ClerkID.Visible = PaymentMethod.SelectedItem.Value == "CC";

         switch (this.PaymentMethod.SelectedItem.Value)
         {
             case "CC":
                 MultiView1.SetActiveView(vwCC);
                 grdCCSales.GridTitle = "Credit Card Review Queue";
                 break;

             case "ACH":
                 MultiView1.SetActiveView(vwACH);
                 grdACHSales.GridTitle = "ACH Review Queue";
                 break;

         }
     }

     private void SetPanelPaymentType()
        {         

            switch (this.PaymentMethod.SelectedItem.Value)
            {
                case "CC":
                    LookupHandler.LoadFXPFilters(this.ddlFilters, (int)FraudXPPaymentType.CC);
                    break;

                case "ACH":
                    LookupHandler.LoadFXPFilters(this.ddlFilters, (int)FraudXPPaymentType.ACH);
                    break;

            }
        }

     private void LoadACHSales(Hashtable prms)
     {
         grdACHSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
     }

     private void LoadCCSales(Hashtable prms)
     {
         grdCCSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
     }


 }