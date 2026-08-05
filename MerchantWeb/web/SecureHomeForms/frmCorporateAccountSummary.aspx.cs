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
using System.Text;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.Facade;

using Infragistics.UltraChart.Resources.Appearance;
using Infragistics.UltraChart.Data.Series;
using Infragistics.UltraChart.Shared.Styles;
using Infragistics.UltraChart.Core.Layers;
using Infragistics.WebUI.UltraWebChart;

public partial class frmCorporateAccountSummary : frmBaseSearch
{
    decimal[] Total = new decimal[6];
    int m = 0;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        //TabControl.InstantiateTemplates();
        EnsureChildControls();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        rptTransAmount.ResetDeploymentScenario();
        rptTransAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptTransAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransAmount);

        rptTransCount.ResetDeploymentScenario();
        rptTransCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptTransCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransCount);

        rptCount.ResetDeploymentScenario();
        rptCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptCount);

        rptCardCount.ResetDeploymentScenario();
        rptCardCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptCardCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptCardCount);

        rptCardAmount.ResetDeploymentScenario();
        rptCardAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptCardAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptCardAmount);

        rptMTDAmount.ResetDeploymentScenario();
        rptMTDAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptMTDAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptMTDAmount);

        rptDayCount.ResetDeploymentScenario();
        rptDayCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptDayCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptDayCount);

        rptDayAmount.ResetDeploymentScenario();
        rptDayAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptDayAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptDayAmount);



        //((MasterPageSelect)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageSelect)this.Master).SetSideMenu = "Corporate Account Summary";

        if (!IsPostBack)
        {
            LoadDate();

            if (Request.QueryString["rd"] != null)
                this.ViewStateFromDate = Request.QueryString["rd"];

            if (Request.QueryString["fd"] != null)
                this.ViewStateToDate = Request.QueryString["td"];

            this.LoadAccountDetail(UserSessions.CurrentUser.HookTableKeyUID, this.ViewStateFromDate, this.ViewStateToDate);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DateTime dt = Convert.ToDateTime(wdcFromDate.Value);
        DateTime ft = Convert.ToDateTime(wdcToDate.Value);
        this.ViewStateFromDate = dt.ToShortDateString();
        this.ViewStateToDate = ft.ToShortDateString();

        LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateFromDate, this.ViewStateToDate);
    }

    private void LoadAccountDetail(string SettlePlatformMID, string fromDate, string toDate)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@Date", fromDate);
        prms.Add("@MerchantID", "510159390803294");//SettlePlatformMID);

        DataSet ds = DataCCBatchDeposits.GetAccountSummaryReport(prms);

        //Account summary by Transtype 

        if (ds.Tables[0].Rows.Count > 0)
        {
            Gridview1.DataSource = ds.Tables[0];
            Gridview1.DataBind();
        }

        if (ds.Tables[1].Rows.Count > 0)
        {
            Gridview4.DataSource = ds.Tables[1];
            Gridview4.DataBind();
        }

        //if (ds.Tables[3].Rows.Count > 0)
        //{
        //    rptTransCount.DataSource = ds.Tables[3];
        //    rptTransCount.DataBind();
        //}

        //if (ds.Tables[4].Rows.Count > 0)
        //{
        //    rptCount.DataSource = ds.Tables[4];
        //    rptCount.DataBind();
        //}

        //if (ds.Tables[6].Rows.Count > 0)
        //{
        //    rptTransAmount.DataSource = ds.Tables[6];
        //    rptTransAmount.DataBind();
        //}

        //Account summary by Cardtype 

        if (ds.Tables[2].Rows.Count > 0)
        {
            GridView2.DataSource = ds.Tables[2];
            GridView2.DataBind();

            //rptCardCount.DataSource = ds.Tables[2];
            //rptCardCount.DataBind();

            //for (int i = 0; i < ds.Tables[1].Columns.Count; i++)
            //{
            //    if (i != 2 && i != 4 && i != 6)
            //        rptCardCount.Data.IncludeColumn(i, false);
            //}

            //StringBuilder sb = new StringBuilder();

            //DataView dv = ds.Tables[1].DefaultView;
            //sb.Append(" CardType <> 'BankCard'");
            //dv.RowFilter = sb.ToString();

            //rptCardAmount.DataSource = dv;
            //rptCardAmount.PieChart.ColumnIndex = 1;
            //rptCardAmount.DataBind();

            //rptMTDAmount.DataSource = dv;
            //rptMTDAmount.PieChart.ColumnIndex = 3;
            //rptMTDAmount.DataBind();
        }

        if(ds.Tables[3].Rows.Count > 0)
        {
            Gridview5.DataSource = ds.Tables[3];
            Gridview5.DataBind();
        }

        //Account summary by Day 
        if (ds.Tables[4].Rows.Count > 0)
        {
            GridView3.DataSource = ds.Tables[4];
            GridView3.DataBind();
        }

        if (ds.Tables[5].Rows.Count > 0)
        {
            GridView6.DataSource = ds.Tables[5];
            GridView6.DataBind();
        }

        //if (ds.Tables.Count > 7 && ds.Tables[7].Rows.Count > 0)
        //{
        //    rptDayCount.DataSource = ds.Tables[7];
        //    rptDayCount.DataBind();
        //}

        //if (ds.Tables.Count > 8 && ds.Tables[8].Rows.Count > 0)
        //{
        //    rptDayAmount.DataSource = ds.Tables[8];
        //    rptDayAmount.DataBind();
        //}

        //LineAppearance item = new LineAppearance();
        //item.Thickness = 4;
        //item.IconAppearance.Icon = SymbolIcon.Square;
        //item.IconAppearance.IconSize = SymbolIconSize.Auto;
        //rptDayCount.LineChart.LineAppearances.Add(item);
        //rptDayAmount.LineChart.LineAppearances.Add(item);

        //Hashtable labelRenderers = new Hashtable();
        //labelRenderers.Add("CUSTOM", new LabelRenderer());

        //rptDayCount.LabelHash = labelRenderers;
        //rptDayCount.Legend.FormatString = "<CUSTOM>";

        //rptDayAmount.LabelHash = labelRenderers;
        //rptDayAmount.Legend.FormatString = "<CUSTOM>";

        pnlTransGraphs.Visible = pnlTransAccount.Visible = (Gridview1.Rows.Count > 0);
        pnlNoRecords1.Visible = (Gridview1.Rows.Count == 0);

        pnlCardGraphs.Visible = pnlCardAccount.Visible = (GridView2.Rows.Count > 0);
        pnlNoRecords2.Visible = (GridView2.Rows.Count == 0);

        pnlDayGraphs.Visible = pnlDayAccount.Visible = (GridView3.Rows.Count > 0);
        pnlNoRecords3.Visible = (GridView3.Rows.Count == 0);
    }

    // COMMENTED OUT BY TOL FOR NOW. please uncomment when ready
    //class LabelRenderer : Infragistics.UltraChart.Resources.IRenderLabel
    //{
    //    public string ToString(Hashtable Context)
    //    {
    //        string label = (string)(Context["ITEM_LABEL"]);

    //        if (label == "ROW #0")
    //            return "MTD";
    //        else if (label == "ROW #1")
    //            return "Prev Month";
    //        else
    //            return "YTD Average";
    //    }
    //}

    protected void Gridview1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                //for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                //{
                //    if (e.Row.Cells[0].Text.IndexOf('%') != -1)
                //    {
                //        e.Row.Cells[i].Text = Convert.ToDecimal(CommonUtility.Formatting.CleanExactDecimalString(e.Row.Cells[i].Text)).ToString("#0.00 %");
                //        e.Row.Cells[i].Text = (e.Row.Cells[i].Text == "0.00 %" || e.Row.Cells[i].Text.IndexOf('-') == -1) ? e.Row.Cells[i].Text : e.Row.Cells[i].Text.Replace("-", "");
                //    }
                //    else
                //    {
                //        if (i % 2 == 0)
                //            e.Row.Cells[i].Text = Convert.ToDecimal(CommonUtility.Formatting.CleanExactDecimalString(e.Row.Cells[i].Text)).ToString("c");
                //        else
                //            e.Row.Cells[i].Text = Convert.ToInt32(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[i].Text)).ToString("N0");
                //    }
                //}

                //for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                //{
                //    if (e.Row.Cells[i].Text.IndexOf('(') != -1 || e.Row.Cells[i].Text.IndexOf('-') != -1)
                //        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                //}

                break;

            case DataControlRowType.Footer:

                break;

            default:

                break;
        }
    }

    protected void Gridview2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //int cnt = ((GridView)sender).Columns.Count;
        //GridView grd = (GridView)sender;

        //switch (e.Row.RowType)
        //{
        //    case DataControlRowType.Header:

        //        for (m = 0; m < cnt - 1; m++)
        //        { Total[m] = 0.0M; }

        //        break;

        //    case DataControlRowType.DataRow:

        //        for (m = 1; m < cnt; m++)
        //        {
        //            if (e.Row.Cells[m].Text.IndexOf('(') != -1)
        //            {
        //                e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
        //            }

        //            if (e.Row.RowIndex > 0)
        //                Total[m - 1] += Decimal.Parse(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text));
        //        }

        //        break;

        //    case DataControlRowType.Footer:

        //        if (cnt > 0)
        //        {
        //            e.Row.Cells[0].Text = "Grand Totals:";

        //            for (int j = 1; j < cnt; j++)
        //            {
        //                if (j % 2 != 0)
        //                {
        //                    e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("N0");
        //                }
        //                else
        //                {
        //                    e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("c");
        //                }
        //            }
        //        }

        //        break;

        //    default:

        //        break;
        //}
    }

    protected void Gridview3_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //int cnt = ((GridView)sender).Columns.Count;
        //GridView grd = (GridView)sender;

        //switch (e.Row.RowType)
        //{
        //    case DataControlRowType.Header:

        //        for (m = 0; m < cnt - 1; m++)
        //        { Total[m] = 0.0M; }

        //        break;

        //    case DataControlRowType.DataRow:

        //        for (m = 1; m < cnt; m++)
        //        {
        //            if (e.Row.Cells[m].Text.IndexOf('(') != -1)
        //            {
        //                e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
        //            }

        //            Total[m - 1] += Decimal.Parse(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text));
        //        }

        //        break;

        //    case DataControlRowType.Footer:

        //        if (cnt > 0)
        //        {
        //            e.Row.Cells[0].Text = "Grand Totals:";

        //            for (int j = 1; j < cnt; j++)
        //            {
        //                if (j % 2 != 0 && j != cnt - 2)
        //                {
        //                    e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("N0");
        //                }
        //                else if (j == cnt - 2)
        //                    e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("#0.00");
        //                else
        //                {
        //                    e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("c");
        //                }
        //            }
        //        }

        //        break;
        //}
    }

    protected void Gridview1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        switch (e.CommandName)
        {
            case "Amount":
                if (Gridview1 != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    //lblDate.Text = grdRow.Cells[1].Text;
                    //lblPDate.Text = grdRow.Cells[2].Text;
                    //lblReqType.Text = grdRow.Cells[4].Text;
                    //lblCardType.Text = grdRow.Cells[5].Text;
                    //lblCardNumber.Text = Gridview1.DataKeys[grdRow.RowIndex].Values["CardNo"].ToString();
                    //lblAmount.Text = ((LinkButton)e.CommandSource).Text;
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

    private string ViewStateFromDate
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

    private string ViewStateToDate
    {
        get
        {
            if (ViewState["td"] != null)
                return ViewState["td"].ToString();
            else return string.Empty;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["td"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["td"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["td"] = value;
            }
        }
    }

    private string GetMonthString(int month)
    {
        switch (month)
        {
            case 1: return "Jan";
            case 2: return "Feb";
            case 3: return "Mar";
            case 4: return "Apr";
            case 5: return "May";
            case 6: return "Jun";
            case 7: return "Jul";
            case 8: return "Aug";
            case 9: return "Sep";
            case 10: return "Oct";
            case 11: return "Nov";
            case 12: return "Dec";
            default: return "Unknown";
        }
    }

    private void LoadDate()
    {
        wdcFromDate.Date = DateTime.Today.AddDays((DateTime.Today.Day * -1) + 1);
        wdcToDate.Date = DateTime.Today;
        ViewStateFromDate = wdcFromDate.Date.ToShortDateString();
        ViewStateToDate = wdcToDate.Date.ToShortDateString();
    }

    protected void btnExpExcelAccountsDay_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Account Summary by Transtype from " + ViewStateFromDate.Replace("/", "-") + " to " + ViewStateToDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
        FormHandler.Export2Excel(file, Gridview1);
    }

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Account Summary by Cardtype from " + ViewStateFromDate.Replace("/", "-") + " to " + ViewStateToDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
        FormHandler.Export2Excel(file, GridView2);
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "AccountSummary by Day from " + ViewStateFromDate.Replace("/", "-") + " to " + ViewStateToDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
        FormHandler.Export2Excel(file, GridView3);
    }

    protected void Gridview1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        //this.cbTTLAmount = 0.00M;
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
    }

    protected void Gridview1_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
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
        LoadDate();
        LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateFromDate, ViewStateToDate);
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
            oTableCell.Text = "MTD";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Amount
            oTableCell = new TableCell();
            oTableCell.Text = "Prev Month";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Percentage
            oTableCell = new TableCell();
            if (((GridView)sender).ID == "GridView3")
                oTableCell.Text = "YTD Average";
            else
                oTableCell.Text = "YTD";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }

}