using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data.SqlClient;

public partial class frmPxpDailyBatchSummary : frmBaseSearch
{

    private decimal[] m_Amount = new decimal[12];
    private int[] m_Count = new int[12];

    public DataSet DataTableTotals
    {
        get
        {
            if (Session["DataTable"] != null)
                return (DataSet)Session["DataTable"];
            else
                return null;
        }
        set
        {
            Session["DataTable"] = value;
        }
    }

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        WebTab1.InstantiateTemplates();
        EnsureChildControls();

        Export1.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExp_Click);
        Export2.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExport1_Click);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        Master.SetTopMenu = Enums.eTopMenu.Reports;
        Master.SetSideMenu = "Gateway Summary";

        if (!IsPostBack)
        {
            grdSummary.PageIndex = 0;
            grdSummary1.PageIndex = 0;

            grdSummary.PageSize = 10;
            grdSummary1.PageSize = 10;
        }
    }

    private void BindGrid()
    {
        DataSet ds = new DataSet();
        Hashtable prms = new Hashtable();

        prms.Add("@BeginPostedDate", SearchBeginDate.Value);
        prms.Add("@EndPostedDate", SearchEndDate.Value);
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        ds = DataCCBatchDeposits.GetPxpDailySummary(prms);
        DataTableTotals = DataCCBatchDeposits.GetPxpDailySummaryTotal(prms);

        grdSummary.DataSource = ds.Tables[0].DefaultView;
        grdSummary.DataBind();

        grdSummary1.DataSource = ds.Tables[1].DefaultView;
        grdSummary1.DataBind();

        lblSummary.Text = "Total Records Found: " + ds.Tables[0].Rows.Count.ToString();
        lblSummary1.Text = "Total Records Found: " + ds.Tables[1].Rows.Count.ToString();

        pnlRecords.Visible = (grdSummary.Rows.Count > 0 && grdSummary1.Rows.Count > 0);
        pnlNorecords.Visible = !pnlRecords.Visible;
    }

    public void ClearGrid()
    {
        pnlNorecords.Visible = true;
        pnlRecords.Visible = false;
        lblSummary.Text = "Total Record(s) Found: 0";
        lblSummary1.Text = "Total Record(s) Found: 0";
    }

    protected void grd1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int i = 0;

        if (e.Row.RowType == DataControlRowType.Header)
        {
            for (i = 0; i < 12; i++)
            {
                m_Amount[i] = 0.0M;
                m_Count[i] = 0;
            }

        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //if (((GridView)sender).ID == "grdSummary")
            //{
            //    for (i = 1; i < 13; i++)
            //        m_Amount[i - 1] += Convert.ToDecimal(e.Row.Cells[i].Text.Replace("$", ""));
            //}
            //else
            //{
            //    for (i = 1; i < 13; i++)
            //        m_Count[i - 1] += Convert.ToInt32(e.Row.Cells[i].Text.Replace(",", ""));
            //}

            string posteddate = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "Date")).ToString("MM/dd/yyy");
            LinkButton lnkPostedDate = (LinkButton)e.Row.FindControl("lnkPostedDate");
            lnkPostedDate.Text = posteddate;
            lnkPostedDate.CommandArgument = string.Format("{0},{1}",
                    DataBinder.Eval(e.Row.DataItem, "BatchID").ToString(),
                    posteddate);
        }


        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Text = "Grand Totals:";

            DataTable dt = null;

            if (DataTableTotals != null)
            {
                if (((GridView)sender).ID == "grdSummary")
                {
                    dt = DataTableTotals.Tables[0];
                    if (dt != null && dt.Rows.Count == 1)
                    {
                        for (i = 1; i < 19; i++)
                        {
                            e.Row.Cells[i].Text = DataLayer.Field2DecSafe(dt.Rows[0][i]).ToString("c");
                            e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Right;
                        }
                    }
                }
                else
                {
                    dt = DataTableTotals.Tables[1];

                    if (dt != null && dt.Rows.Count == 1)
                    {
                        for (i = 1; i < 19; i++)
                        {
                            e.Row.Cells[i].Text = DataLayer.Field2DecSafe(dt.Rows[0][i]).ToString("n0");
                            e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Right;
                        }
                    }
                }
            }

        }
    }

    protected void grd1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Visa
            oTableCell = new TableCell();
            oTableCell.Text = "Visa";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 3;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;

            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add MasterCard
            oTableCell = new TableCell();
            oTableCell.Text = "MasterCard";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Amex
            oTableCell = new TableCell();
            oTableCell.Text = "Amex";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add Discover
            oTableCell = new TableCell();
            oTableCell.Text = "Discover";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add Other
            oTableCell = new TableCell();
            oTableCell.Text = "Other";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);


            ////Add Total
            oTableCell = new TableCell();
            oTableCell.Text = "Total";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }

    protected void btnExp_Click(object sender, EventArgs e, int range)
    {
        if (range == 1)
        {
            grdSummary.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
            grdSummary.PageIndex = 0;
        }
        else
        {
            grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
        }

        this.BindGrid();
        Export1.BasicExportData("PxpDailySummary", grdSummary, true);
        grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);

        //DropDownList ddl = ddlSelectExportFormat;

        //switch (ddl.SelectedValue.Trim().ToLower())
        //{
        //    case "excel":

        //        this.IsExport = true;

        //        if (ddlRange.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary);
        //        }
        //        else
        //        {
        //            grdSummary.PageIndex = 0;
        //            grdSummary.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary);
        //            grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;

        //    case "csv":

        //        this.IsExport = true;

        //        if (ddlRange.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary);
        //        }
        //        else
        //        {
        //            grdSummary.PageIndex = 0;
        //            grdSummary.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary);
        //            grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;

        //    case "tab":

        //        this.IsExport = true;

        //        if (ddlRange.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary);
        //        }
        //        else
        //        {
        //            grdSummary.PageIndex = 0;
        //            grdSummary.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary);
        //            grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;

        //    case "pdf":

        //        this.IsExport = true;

        //        if (ddlRange.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.ExportToPDF(grdSummary, true, "PxpDailySummary");
        //        }
        //        else
        //        {
        //            grdSummary.PageIndex = 0;
        //            grdSummary.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.ExportToPDF(grdSummary, true, "PxpDailySummary");
        //            grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;
        //}
    }

    protected void btnExport1_Click(object sender, EventArgs e, int range)
    {
        if (range == 1)
        {
            grdSummary1.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
            grdSummary1.PageIndex = 0;
        }
        else
        {
            grdSummary1.PageSize = DataLayer.Field2IntSafe(cboSummary1.SelectedValue);
        }

        this.BindGrid();
        Export2.BasicExportData("PxpDailySummary", grdSummary1, true);
        grdSummary1.PageSize = DataLayer.Field2IntSafe(cboSummary1.SelectedValue);

        //DropDownList ddl = ddlSelectExportFormat1;

        //switch (ddl.SelectedValue.Trim().ToLower())
        //{
        //    case "excel":

        //        this.IsExport = true;

        //        if (ddlRange1.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary1);
        //        }
        //        else
        //        {
        //            grdSummary1.PageIndex = 0;
        //            grdSummary1.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary1);
        //            grdSummary1.PageSize = DataLayer.Field2IntSafe(cboSummary1.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;

        //    case "csv":

        //        this.IsExport = true;

        //        if (ddlRange1.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary1);
        //        }
        //        else
        //        {
        //            grdSummary1.PageIndex = 0;
        //            grdSummary1.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary1);
        //            grdSummary1.PageSize = DataLayer.Field2IntSafe(cboSummary1.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;

        //    case "tab":

        //        this.IsExport = true;

        //        if (ddlRange1.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary1);
        //        }
        //        else
        //        {
        //            grdSummary1.PageIndex = 0;
        //            grdSummary1.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary1);
        //            grdSummary1.PageSize = DataLayer.Field2IntSafe(cboSummary1.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;

        //    case "pdf":

        //        this.IsExport = true;

        //        if (ddlRange1.SelectedIndex == 0)
        //        {
        //            this.BindGrid();
        //            FormHandler.ExportToPDF(grdSummary1, true, "PxpDailySummary");
        //        }
        //        else
        //        {
        //            grdSummary1.PageIndex = 0;
        //            grdSummary1.PageSize = 10000;
        //            this.BindGrid();
        //            FormHandler.ExportToPDF(grdSummary1, true, "PxpDailySummary");
        //            grdSummary1.PageSize = DataLayer.Field2IntSafe(cboSummary1.SelectedValue);
        //        }

        //        this.IsExport = false;
        //        this.BindGrid();

        //        break;
        //}
    }

    protected void grd1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        ((GridView)sender).PageIndex = e.NewPageIndex;
        this.BindGrid();
    }

    protected void cboSummary_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdSummary.PageIndex = 0;
        grdSummary.PageSize = Convert.ToInt32(cboSummary.SelectedValue);
        this.BindGrid();
    }

    protected void cboSummary1_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdSummary1.PageIndex = 0;
        grdSummary1.PageSize = Convert.ToInt32(cboSummary1.SelectedValue);
        this.BindGrid();
    }

    protected void grd1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string batchid = str[0];
        string batchdate = str[1];

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        grdSummary.PageIndex = 0;
        grdSummary1.PageIndex = 0;

        BindGrid();
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetail);
        SearchBeginDate.Value = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Value = DateTime.Today.ToString("MM/dd/yyyy");
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }


}