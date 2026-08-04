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

public partial class frmDeclineSummary : frmBaseSearch
{
    private string _DisplayType = "";

    public string PostBackURL
    {
        get
        {
            if (ViewState["PostBackURL"] == null)
                return string.Empty;
            else
                return ViewState["PostBackURL"].ToString();
        }
        set { ViewState["PostBackURL"] = value; }

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetActiveMenu(WebEnums.eMenu.R_DeclineSummary);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        lblGridTitle.Text = "Search Results";
        this.PostBackURL = "~/FormReports/frmDeclineSummary.aspx";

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
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;
        }

        prms.Add("@BeginPostedDate", SearchBeginDate.Text);
        prms.Add("@EndPostedDate", SearchEndDate.Text);
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);


        DataSet ds = DataGridPaging.GetDeclineSummary(prms);
        grd.DataSource = ds.Tables[0];
        grd.DataBind();

        grd1.DataSource = ds.Tables[1];
        grd1.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;

        Panel1.Visible = grd1.Rows.Count > 0;
        Panel2.Visible = grd1.Rows.Count == 0;

        //lblRecordCount.Text = "Total Records Found: " + grd.Rows.Count.ToString();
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
        //lblRecordCount.Text = "Total Record(s) Found: 0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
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
        DropDownList ddl = ddlSelectExportFormat;
        GridView gridview = new GridView();

        if (((LinkButton)sender).CommandName == "grd")
            gridview = grd;
        else
            gridview = grd1;

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                FormHandler.Export2Excel("Decline Summary.xls", gridview);
                break;

            case "csv":

                if (this._DisplayType.ToLower() != "admin")
                {
                    FormHandler.Export2CSV("Decline Summary.csv", gridview, 0, 7);
                }
                else
                {
                    FormHandler.Export2CSV("Decline Summary.csv", gridview);
                }

                break;

            case "tab":

                if (this._DisplayType.ToLower() != "admin")
                {
                    FormHandler.Export2Tab("DeclineSummary.txt", gridview, 0, 7);
                }
                else
                {
                    FormHandler.Export2Tab("Decline Summary.txt", gridview);
                }

                break;

            case "pdf":

                FormHandler.ExportToPDF(gridview, true, "Decline Summary", 7);
                break;
        }
    }
}
