using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.Facade;

public partial class frmDeclineSummary : frmBaseSearch
{

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        TabControl.InstantiateTemplates();
        EnsureChildControls();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)this.Master).SetSideMenu = "Decline Summary";

        rptTransCount.ResetDeploymentScenario();
        rptTransCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptTransCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransCount);

        UltraChart1.ResetDeploymentScenario();
        UltraChart1.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart1.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart1);
        
        if (!IsPostBack)
        {
            LoadDate();
            if (Request.QueryString["rd"] != null)
                this.ViewStateReportDate = Request.QueryString["rd"];

            this.LoadDeclineDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewStateReportDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
        this.LoadDeclineDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    private void LoadDeclineDetail(string SettlePlatformMID, string rd)
    {
        DateTime reportDate = DataLayer.Field2Date(rd);
        Hashtable prms = new Hashtable();

        prms.Add("@Date", rd); //"10/2/2009");
        prms.Add("@MerchantID", SettlePlatformMID);

        DataSet ds = DataCCBatchDeposits.GetDeclineSummaryReport(prms);
        grdCCDeclineDetail.DataSource = ds.Tables[0];
        this.grdCCDeclineDetail.DataBind();

        GridView1.DataSource = ds.Tables[1];
        GridView1.DataBind();

        GridView6.DataSource = ds.Tables[2];
        GridView6.DataBind();

        UltraChart1.DataSource = ds.Tables[3];
        UltraChart1.DataBind();

        rptTransCount.DataSource = ds.Tables[4];
        rptTransCount.DataBind();

        //rptTransAmount.DataSource = ds.Tables[5];
        //rptTransAmount.DataBind();

        pnlGraphs.Visible = pnlDeclineDay.Visible = (grdCCDeclineDetail.Rows.Count > 0);
        pnlNoRecords.Visible = (grdCCDeclineDetail.Rows.Count == 0);

        pnlAVS.Visible = (GridView1.Rows.Count > 0);
        Panel1.Visible = (GridView1.Rows.Count == 0);

        pnlTrans.Visible = (GridView6.Rows.Count > 0);
        Panel2.Visible = (GridView6.Rows.Count == 0);
    }

    protected void grdCCDeclineDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                for (int i = 2; i < e.Row.Cells.Count; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                Label hy2 = (Label)e.Row.FindControl("lblAvsResultID");
                if (hy2 != null)
                {
                    string cbrc2 = DataBinder.Eval(e.Row.DataItem, "AvsResult").ToString();
                    string cbrc1 = DataBinder.Eval(e.Row.DataItem, "AvsResultID").ToString();

                    Literal mylit2 = new Literal();
                    mylit2.Text = cbrc1;
                    hy2.Controls.Add(mylit2);

                    Label myl2 = new Label();
                    myl2.Text = (cbrc2.Length > 3) ? cbrc2.Substring(3) : cbrc1;
                    hy2.Controls.Add(myl2);
                }

                break;
        }
    }

    protected void grdCCDeclineDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        switch (e.CommandName)
        {
            case "Amount":
                if (grdCCDeclineDetail != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                }
                break;
            default:
                break;
        }
    }

    private string ViewStateMerchant
    {
        get
        {
            if (Session[this.Page.ToString() + "_merchant"] != null)
                return Session[this.Page.ToString() + "_merchant"].ToString();
            else
                return UserSessions.CurrentMerchant.SettlePlatformMid;
        }
    }

    private string ViewStateReportDate
    {
        get
        {
            if (ViewState["rd"] != null)
                return ViewState["rd"].ToString();
            else return string.Empty;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["rd"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["rd"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["rd"] = value;
            }
        }
    }

    private void LoadDate()
    {
        DateTime dt = DateTime.Today.AddDays(-1);

        int i = 1;
        ddpRun.Items.Clear();

        while (i < 13)
        {
            string month = dt.Month.ToString("00");
            string year = dt.Year.ToString();
            ddpRun.Items.Add(new ListItem(month + "/" + year, month + "/" + year));
            dt = dt.AddMonths(-1);
            i++;
        }

        if (!(string.IsNullOrEmpty(ViewStateReportDate)))
        {
            dt = Convert.ToDateTime(ViewStateReportDate);
            ListHandler.ListFindItem(ddpRun, dt.Month.ToString("00") + "/" + dt.Year.ToString());
        }
        else
            ddpRun.SelectedIndex = 0;

        ViewStateReportDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
    }

    private string GetMonthString(int month)
    {
        switch (month)
        {
            case 1: return "January";
            case 2: return "February";
            case 3: return "March";
            case 4: return "April";
            case 5: return "May";
            case 6: return "June";
            case 7: return "July";
            case 8: return "August";
            case 9: return "September";
            case 10: return "October";
            case 11: return "November";
            case 12: return "December";
            default: return "Unknown";
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    protected void btnExpExcelDeclinesDay_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "DeclineSummary from " + this.ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadDeclineDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, grdCCDeclineDetail);
    }

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "DeclineSummary from " + this.ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadDeclineDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView1);
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "DeclineSummary from " + this.ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadDeclineDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView6);
    }

    protected void grdCCDeclineDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadDeclineDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    protected void grdCCDeclineDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadDeclineDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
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

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ViewStateReportDate = DateTime.Now.Date.ToShortDateString();
        ddpRun.SelectedIndex = 0;
        pnlGraphs.Visible = pnlDeclineDay.Visible = false;
        pnlNoRecords.Visible = true;
    }

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Count
            oTableCell = new TableCell();
            oTableCell.Text = "Count";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 6;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Amount
            oTableCell = new TableCell();
            oTableCell.Text = "Amount";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 6;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Percentage
            oTableCell = new TableCell();
            oTableCell.Text = "Percentage";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 6;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }
}