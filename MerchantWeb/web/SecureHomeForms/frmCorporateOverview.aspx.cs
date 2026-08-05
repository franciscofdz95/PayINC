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

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.Facade;

using Infragistics.UltraChart.Resources.Appearance;
using Infragistics.UltraChart.Data.Series;
using Infragistics.UltraChart.Shared.Styles;
using Infragistics.UltraChart.Core.Layers;
using Infragistics.WebUI.UltraWebChart;

public partial class frmCorporateOverview : frmBaseSearch
{
    decimal[] Total = new decimal[6];
    decimal TotalCnt = 0.00M;
    int m = 0;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        EnsureChildControls();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (rptTransAmount != null)
        {
            rptTransAmount.ResetDeploymentScenario();
            rptTransAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
            rptTransAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransAmount);
        }
        if (rptTransCount != null)
        {
            rptTransCount.ResetDeploymentScenario();
            rptTransCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
            rptTransCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransCount);
        }
        if (rptSales != null)
        {
            rptSales.ResetDeploymentScenario();
            rptSales.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
            rptSales.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptSales);
        }
        if (rptReturns != null)
        {
            rptReturns.ResetDeploymentScenario();
            rptReturns.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
            rptReturns.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptReturns);
        }
        if (rptChargebacks != null)
        {
            rptChargebacks.ResetDeploymentScenario();
            rptChargebacks.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
            rptChargebacks.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptChargebacks);
        }

        //((MasterPageSelect)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageSelect)this.Master).SetSideMenu = "Corporative Overview";

        if (!IsPostBack)
        {
            LoadDate();

            if (Request.QueryString["rd"] != null)
                this.ViewStateFromDate = Request.QueryString["rd"];

            if (Request.QueryString["td"] != null)
                this.ViewStateToDate = Request.QueryString["td"];

            this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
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

        prms.Add("@FromDate", fromDate);
        prms.Add("@ToDate", toDate);

        if (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsCorporateAccount && !string.IsNullOrEmpty(UserSessions.CurrentUser.HookTableKeyUID))
            prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);

        DataSet ds = DataCCBatchDeposits.GetCorporateOverviewReport(prms);

        //Corporative Overview for selected date

        if (ds.Tables[0].Rows.Count > 0)
        {
            Gridview1.DataSource = ds.Tables[0];
            Gridview1.DataBind();

            rptTransCount.DataSource = ds.Tables[0];
            rptTransCount.DataBind();

            rptTransAmount.DataSource = ds.Tables[0];
            rptTransAmount.DataBind();

            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
            {
                if (i != 2 && i != 4 && i != 8)
                    rptTransCount.Data.IncludeColumn(i, false);
            }

            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
            {
                if (i != 3 && i != 5 && i != 9)
                    rptTransAmount.Data.IncludeColumn(i, false);
            }
        }


        //Sales for last 12 months 

        if (ds.Tables[1].Rows.Count > 0)
        {
            GridView2.DataSource = ds.Tables[1];
            GridView2.DataBind();

            ChangeDatatableColumns(ds.Tables[1]);

            rptSales.DataSource = ds.Tables[1];
            rptSales.DataBind();

            for (int i = 0; i < ds.Tables[1].Columns.Count; i++)
            {
                if (i == 1)
                    rptSales.Data.IncludeColumn(i, false);
            }
        }

        //Returns for last 12 months 

        if (ds.Tables.Count > 2)
        {
            GridView3.DataSource = ds.Tables[2];
            GridView3.DataBind();

            ChangeDatatableColumns(ds.Tables[2]);

            rptReturns.DataSource = ds.Tables[2];
            rptReturns.DataBind();

            for (int i = 0; i < ds.Tables[1].Columns.Count; i++)
            {
                if (i == 1)
                    rptReturns.Data.IncludeColumn(i, false);
            }
        }

        //Chargebacks for last 12 months

        if (ds.Tables.Count > 3)
        {
            GridView4.DataSource = ds.Tables[3];
            GridView4.DataBind();

            ChangeDatatableColumns(ds.Tables[3]);

            rptChargebacks.DataSource = ds.Tables[3];
            rptChargebacks.DataBind();

            for (int i = 0; i < ds.Tables[1].Columns.Count; i++)
            {
                if (i == 1)
                    rptChargebacks.Data.IncludeColumn(i, false);
            }
        }


        LineAppearance item = new LineAppearance();
        item.Thickness = 4;
        item.IconAppearance.Icon = SymbolIcon.Plus;
        item.IconAppearance.IconSize = SymbolIconSize.Small;
        rptReturns.LineChart.LineAppearances.Add(item);
        rptSales.LineChart.LineAppearances.Add(item);
        rptChargebacks.LineChart.LineAppearances.Add(item);

        Hashtable labelRenderers = new Hashtable();
        labelRenderers.Add("CUSTOM", new LabelRenderer());

        rptTransCount.LabelHash = labelRenderers;
        rptTransCount.Legend.FormatString = "<CUSTOM>";

        rptTransAmount.LabelHash = labelRenderers;
        rptTransAmount.Legend.FormatString = "<CUSTOM>";


        pnlTransGraphs.Visible = (ds.Tables[0].Rows.Count > 0);
        pnlNoRecords1.Visible = (ds.Tables[0].Rows.Count == 0);

        pnlSalesGraph.Visible = pnlSales.Visible = (ds.Tables[1].Rows.Count > 0);
        pnlNoSales.Visible = (ds.Tables[1].Rows.Count == 0);

        pnlReturnGraph.Visible = pnlReturns.Visible = (ds.Tables[2].Rows.Count > 0);
        pnlNoReturns.Visible = (ds.Tables[2].Rows.Count == 0);

        pnlChargebacks.Visible = pnlCB.Visible = (ds.Tables[3].Rows.Count > 0);
        pnlNoCB.Visible = (ds.Tables[3].Rows.Count == 0);
    }

    private void ChangeDatatableColumns(DataTable dataTable)
    {
        for (int m = 2; m < dataTable.Columns.Count; m++)
            dataTable.Columns[m].ColumnName = DateTime.Today.AddMonths(m - 13).ToString("MMM-yy");
        //GetMonthString(DateTime.Today.AddMonths(m - 13).Month) + " - " + DateTime.Today.AddMonths(m - 13).Year.ToString().Substring(2, 2);
    }

    class LabelRenderer : Infragistics.UltraChart.Resources.IRenderLabel
    {
        public string ToString(Hashtable Context)
        {
            string label = (string)(Context["ITEM_LABEL"]);

            if (label.Contains("Sales"))
                return "Sales";
            else if (label.Contains("Return"))
                return "Returns";
            else
                return "Chargebacks";
        }
    }

    protected void Gridview1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                for (m = 1; m < e.Row.Cells.Count; m++)
                {
                    if (e.Row.Cells[m].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
                    }
                }

                Label lbMID = (Label)e.Row.FindControl("lblDBA");

                if (lbMID != null)
                {
                    string orig_mid = lbMID.Text;
                    string dbaname = DataBinder.Eval(e.Row.DataItem, "DBAName").ToString();

                    Literal mylit2 = new Literal();
                    mylit2.Text = orig_mid;
                    lbMID.Controls.Add(mylit2);

                    Label myl2 = new Label();
                    myl2.Text = dbaname;
                    lbMID.Controls.Add(myl2);
                }

                break;

            case DataControlRowType.Footer:

                break;

            default:

                break;
        }
    }

    protected void Gridview2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;
        GridView grd = (GridView)sender;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                TotalCnt = 0.0M;
                string text = string.Empty;

                for (m = 1; m < cnt - 1; m++)
                {
                    text = DateTime.Today.AddMonths(m - 12).ToString("MMM-yyyy");
                    e.Row.Cells[m].Text = text;
                }

                break;

            case DataControlRowType.DataRow:

                Label lbMID = (Label)e.Row.FindControl("lblDBA");

                if (lbMID != null)
                {
                    string orig_mid = lbMID.Text;
                    string dbaname = DataBinder.Eval(e.Row.DataItem, "DBAName").ToString();

                    Literal mylit2 = new Literal();
                    mylit2.Text = orig_mid;
                    lbMID.Controls.Add(mylit2);

                    Label myl2 = new Label();
                    myl2.Text = dbaname;
                    lbMID.Controls.Add(myl2);
                }

                TotalCnt = 0.0M;

                for (m = 1; m < cnt; m++)
                {
                    if (e.Row.Cells[m].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
                    }
                    e.Row.Cells[m].CssClass = ((System.Web.UI.WebControls.Style)(((System.Web.UI.WebControls.DataControlFieldCell)(e.Row.Cells[m])).ContainingField.ItemStyle)).CssClass;

                    if (e.Row.Cells[m].CssClass != "Total" && e.Row.Cells[m].CssClass != "TotalRate" && e.Row.Cells[m].CssClass != "AvgRate")
                        TotalCnt += Convert.ToDecimal(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text));


                    if (e.Row.Cells[m].CssClass == "Total")
                        e.Row.Cells[m].Text = TotalCnt.ToString("c");

                    decimal lastValue = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Col11"));
                    decimal firstValue = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Col1"));
                    int moncnt = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MonthCnt")) - 1;

                    if (e.Row.Cells[m].CssClass == "TotalRate")
                    {
                        if (firstValue != 0.0M)
                            e.Row.Cells[m].Text = Convert.ToDecimal((lastValue - firstValue) / firstValue).ToString("0.00%");
                        else
                            e.Row.Cells[m].Text = "0.00%";
                    }

                    if (e.Row.Cells[m].CssClass == "AvgRate")
                    {
                        double dec1 = (firstValue != 0.0M) ? Convert.ToDouble(lastValue / firstValue) : 0.0;
                        double dec2 = Convert.ToDouble(1.00 / moncnt);

                        double dec3 = Math.Pow(dec1, dec2);
                        e.Row.Cells[m].Text = Convert.ToDecimal(dec3 - 1).ToString("0.00%");
                    }
                }

                break;

            case DataControlRowType.Footer:

                break;

            default:

                break;
        }  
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

    protected void Gridview1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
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
        file = "Corporative Overview from " + ViewStateFromDate.Replace("/", "-") + " to " + ViewStateToDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
        FormHandler.Export2Excel(file, Gridview1);
    }

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Sales Corporative Overview from " + ViewStateFromDate.Replace("/", "-") + " to " + ViewStateToDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
        FormHandler.Export2Excel(file, GridView2);
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Returns Corporative Overview from " + ViewStateFromDate.Replace("/", "-") + " to " + ViewStateToDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
        FormHandler.Export2Excel(file, GridView3);
    }

    protected void btnExcel2_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Chargebacks Corporative Overview from " + ViewStateFromDate.Replace("/", "-") + " to " + ViewStateToDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate, this.ViewStateToDate);
        FormHandler.Export2Excel(file, GridView3);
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

            //Add Sales
            oTableCell = new TableCell();
            oTableCell.Text = "Sales";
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

            //Add Returns
            oTableCell = new TableCell();
            oTableCell.Text = "Returns";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 4;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Chargebacks
            oTableCell = new TableCell();
            oTableCell.Text = "Chargebacks";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 4;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Chargebacks
            oTableCell = new TableCell();
            oTableCell.Text = "";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 4;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }

}
