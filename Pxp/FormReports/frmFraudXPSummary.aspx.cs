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

namespace pxp.FormReports
{
    public partial class frmFraudXPSummary : frmBaseSearch
    {
        private string _DisplayType = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            this.Master.SetActiveMenu(WebEnums.eMenu.R_FraudXPSummary);

            this.Form.DefaultButton = this.btnSearch.UniqueID;

            if (!this.IsPostBack)
            {
                SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

                this.Search(true);
            }
        }

        public override void Search(bool IsOnLoad)
        {
            SearchParameter sp;
            Hashtable prms = new Hashtable();

            //Populate search fields
            if (IsOnLoad && this.SearchParameters != null)
            {
                sp = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(sp, pnlSearch);
            }
            else
            {
                //hash table is use to store parameters which will be passed to the stored procedure
                prms["@SortOrder"] = this.SortOrder;
                prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

                sp = new SearchParameter();
                FormBinding.BindControlsToObject(sp, pnlSearch);
                this.SearchParameters = sp;
            }
            
            prms.Add("@BeginDate", SearchBeginDate.Text + " 00:00:00");
            prms.Add("@EndDate", SearchEndDate.Text + " 23:59:59");
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            DataSet ds = DataGridPaging.GetFraudXPSummary(prms);
            this.grdFXPFilters.DataSource = ds.Tables[0];
            this.grdFXPFilters.DataBind();
            
            pnlRecords.Visible = this.grdFXPFilters.Rows.Count > 0;
            pnlNoRecords.Visible = this.grdFXPFilters.Rows.Count == 0;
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
            this.Search(false);
        }

        private void FormClear()
        {
            FormHandler.ClearAllControls(pnlSearch);
            this.SearchParameters = null;
            ClearGrid();
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.FormClear();
        }

        protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Search(false);
        }

        public void ClearGrid()
        {
            this.grdFXPFilters.DataSource = null;
            pnlRecords.Visible = false;
            pnlNoRecords.Visible = true;
        }

        protected void grd_Sorting(object sender, GridViewSortEventArgs e)
        {
            
            this.CurrentPage = 1;

            if (e.SortExpression == this.SortOrder)
            {
                if (this.SortDirectionSearch == SortDirection.Ascending)
                    this.SortDirectionSearch = SortDirection.Descending;
                else
                    this.SortDirectionSearch = SortDirection.Ascending;
            }
            else
            {
                this.SortDirectionSearch = e.SortDirection;
            }

            this.SortOrder = e.SortExpression;
            
            
            this.Search(false);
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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            switch (this.ddlSelectExportFormat.SelectedValue.Trim().ToLower())
            {
                case "excel":

                    FormHandler.Export2Excel("Fraud XP Summary.xls", this.grdFXPFilters);
                    break;

                case "csv":

                    if (this._DisplayType.ToLower() != "admin")
                        FormHandler.Export2CSV("Fraud XP Summary.csv", this.grdFXPFilters, 0, 7);
                    else
                        FormHandler.Export2CSV("Fraud XP Summary.csv", this.grdFXPFilters);
                    
                    break;

                case "tab":

                    if (this._DisplayType.ToLower() != "admin")
                        FormHandler.Export2Tab("Fraud XP Summary.txt", this.grdFXPFilters, 0, 7);
                    else
                        FormHandler.Export2Tab("Fraud XP Summary.txt", this.grdFXPFilters);
                    
                    break;

                case "pdf":

                    FormHandler.ExportToPDF(this.grdFXPFilters, true, "Fraud XP Summary", 7);
                    break;
            }
        }
    }
}