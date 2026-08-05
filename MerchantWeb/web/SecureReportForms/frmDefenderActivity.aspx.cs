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

public partial class frmDefenderActivity : frmBaseSearch
{


    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        //WebTab1.InstantiateTemplates();
        //EnsureChildControls();
    }

    private decimal[] m_Amount = new decimal[5];
    private int[] m_Count = new int[5];

    public DataTable DataTableTotals
    {
        get
        {
            if (Session["DataTable"] != null)
                return (DataTable)Session["DataTable"];
            else
                return null;
        }
        set
        {
            Session["DataTable"] = value;
        }
    }
        
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        Master.SetTopMenu = Enums.eTopMenu.Reports;
        Master.SetSideMenu = "Alerts Summary";

        if (!IsPostBack)
        {
            grdSummary.PageIndex = 0;
            grdSummary.PageSize = 10;
        }
    }

    private void BindGrid()
    {
        DataSet ds = new DataSet();
        Hashtable prms = new Hashtable();

        prms.Add("@StartDate", SearchBeginDate.Value);
        prms.Add("@EndDate", SearchEndDate.Value);
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        ds = DataGridPaging.GetDefenderActivityReport(prms);

        if (ds != null && ds.Tables.Count > 0)
        {           

            if(ds.Tables.Count > 1)
                DataTableTotals = ds.Tables[1];

            grdSummary.DataSource = ds.Tables[0].DefaultView;
            grdSummary.DataBind();

            lblSummary.Text = "Total Records Found: " + ds.Tables[0].Rows.Count.ToString();
            
            if (ds.Tables.Count > 2)
            {
                grdSummary1.DataSource = ds.Tables[2].DefaultView;
                grdSummary1.DataBind();

                lblSummary1.Text = "Total Records Found: " + ds.Tables[2].Rows.Count.ToString();
            }

        }

        pnlRecords.Visible = (grdSummary.Rows.Count > 0);
        pnlNoRecords.Visible = !pnlRecords.Visible;

        pnlRecords1.Visible = (grdSummary1.Rows.Count > 0);
        pnlNoRecords1.Visible = !pnlRecords1.Visible;

    }
    
    public void ClearGrid()
    {
        pnlNoRecords.Visible = true;
        pnlRecords.Visible = false;

        pnlNoRecords1.Visible = true;
        pnlRecords1.Visible = false;
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetail);
        SearchBeginDate.Value = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Value = DateTime.Today.ToString("MM/dd/yyyy");
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int i = 0;

        if (e.Row.RowType == DataControlRowType.Header)
        {
            for (i = 0; i < 5; i++)
            {
                m_Amount[i] = 0.0M;
                m_Count[i] = 0;
            }

        }

        else if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Text = "Grand Totals:";

            DataTable dt = null;

            if (DataTableTotals != null)
            {
                    dt = DataTableTotals;
                    if (dt != null && dt.Rows.Count == 1)
                    {
                        for (i = 1; i < 5; i++)
                        {
                            if (i % 2 == 0)
                            {
                                e.Row.Cells[i].Text = DataLayer.Field2DecSafe(dt.Rows[0][i-1]).ToString("c");
                                e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Right;
                            }
                            else
                            {
                                e.Row.Cells[i].Text = DataLayer.Field2IntSafe(dt.Rows[0][i-1]).ToString("N0");
                                e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Right;
                            }
                        }
                    }
            }

        }
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        ((GridView)sender).PageIndex = e.NewPageIndex;
        this.BindGrid();
    }
    
    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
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

            //Add Alert
            oTableCell = new TableCell();
            oTableCell.Text = "Alert";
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

            //Add Refund
            oTableCell = new TableCell();
            oTableCell.Text = "Refund";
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
        }
    }
    
    protected void cboSummary_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdSummary.PageIndex = 0;
        grdSummary.PageSize = Convert.ToInt32(cboSummary.SelectedValue);
        this.BindGrid();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        grdSummary.PageIndex = 0;
        BindGrid();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }
    
    protected void btnExp_Click(object sender, EventArgs e)
    {
        DropDownList ddl = ddlSelectExportFormat;

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2Excel("DefenderActivityReport.xls", grdSummary);
                }
                else
                {
                    grdSummary.PageIndex = 0;
                    grdSummary.PageSize = 10000;
                    this.BindGrid();
                    FormHandler.Export2Excel("DefenderActivityReport.xls", grdSummary);
                    grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
                }

                this.IsExport = false;
                this.BindGrid();

                break;

            case "csv":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2CSV("DefenderActivityReport.cvs", grdSummary);
                }
                else
                {
                    grdSummary.PageIndex = 0;
                    grdSummary.PageSize = 10000;
                    this.BindGrid();
                    FormHandler.Export2CSV("DefenderActivityReport.cvs", grdSummary);
                    grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
                }

                this.IsExport = false;
                this.BindGrid();

                break;

            case "tab":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2Tab("DefenderActivityReport.txt", grdSummary);
                }
                else
                {
                    grdSummary.PageIndex = 0;
                    grdSummary.PageSize = 10000;
                    this.BindGrid();
                    FormHandler.Export2Tab("DefenderActivityReport.txt", grdSummary);
                    grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
                }

                this.IsExport = false;
                this.BindGrid();

                break;

            case "pdf":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.ExportToPDF(grdSummary, true, "DefenderActivityReport");
                }
                else
                {
                    grdSummary.PageIndex = 0;
                    grdSummary.PageSize = 10000;
                    this.BindGrid();
                    FormHandler.ExportToPDF(grdSummary, true, "DefenderActivityReport");
                    grdSummary.PageSize = DataLayer.Field2IntSafe(cboSummary.SelectedValue);
                }

                this.IsExport = false;
                this.BindGrid();

                break;
        }
    }

}
