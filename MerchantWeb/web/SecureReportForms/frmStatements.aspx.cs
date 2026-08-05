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
using System.Collections.Generic;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Globalization;
using MerchantWeb.Extensions;
using OfficeOpenXml;
using System.Drawing;
using System.Data.SqlTypes;
using CommonUtility;

public partial class web_SecureHomeForms_frmStatements : frmBaseSearch
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        ExportReserveByDba.OnExportFormatClick += new wucExportBar.OnExportFormatClickEventHandler(btnReserveByDbaExpExcel_Click);
        ExportBarReserveByMle.OnExportFormatClick += new wucExportBar.OnExportFormatClickEventHandler(btnReserveByMleExpExcel_Click);

        ExportAccountsDay.OnExportRangeFormatClick += new wucExportBar.OnExportRangeFormatClickEventHandler(btnExpExcel_Click);
        ExportAccountsDay.OnPageSizeChanged += new wucExportBar.OnPageSizeChangedEventHandler(OnSelectedIndexChanged);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Reports;
        this.Master.SetSideMenu = "Statements";

        if (!this.IsPostBack)
        {
            BillingDateFrom.MinValue = DateTime.Now.AddYears(-1).Date;
            BillingDateFrom.MaxValue = DateTime.Now.Date;
            BillingDateFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;

            BillingDateTo.MinValue = DateTime.Now.AddYears(-1).Date;
            BillingDateTo.MaxValue = DateTime.Now.Date;
            BillingDateTo.Value = DateTime.Now.Date;

            if (UserSessions.CurrentMerchant != null)
            {
                ctrlStatements.LoadStatements(UserSessions.CurrentMerchant.SettlePlatformMid, int.Parse(UserSessions.CurrentMerchant.ID), ConfigurationManager.AppSettings.Get("StatementsPath"), "../web/SecureReportForms/frmStatementsPreview.aspx", UserSessions.CurrentMerchant?.BusinessDBAName);
                this.LoadStatements();
                Hashtable prms = new Hashtable();
                prms.Add("@UserName", UserSessions.CurrentMerchant.ID);
                prms.Add("@HookTableKeyUID", UserSessions.CurrentMerchant.MerchantAppUID);
                IList<User> user1 = DataAccess.DataUserDao.GetUsers(prms);
                if (user1.Count > 0)
                    for (int i = 0; i < user1[0].UserPortals.Count; i++)
                    {
                        if (user1[0].UserPortals[i].PortalID.ToUpper() == "4A77C310-4264-45C6-96C1-F7EFE61C7D2E")
                            pnlStamt.Visible = user1[0].UserPortals[i].Enabled;
                    }
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }
        }
    }

    public void LoadStatements()
    {
        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        DataSet ds = data.GetMeritusStatements(int.Parse(UserSessions.CurrentMerchant.ID));

        grdStatements.DataSource = ds;
        grdStatements.DataBind();
        ConfigureStatementGridView();
        LoadRDRStatements(0);
    }

    public void LoadRDRStatements(int index)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@Page", index + 1);
        prms.Add("@Size", RDRStatementGrid.PageSize);
        prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);
        prms.Add("@DateFrom", BillingDateFrom.Date);
        prms.Add("@DateTo", BillingDateTo.Date);

        DataSet ds = DataCCBatchDeposits.GetRDRBillingStatement(prms);

        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            lblRecordCount.Text = ds.Tables[0].Rows[0]["Index"].ToString();
            DataTable dt = ds.Tables[0];
            RDRStatementGrid.SetDataSource(dt, index, "Index");
        }
        else
        {
            lblRecordCount.Text = "0";
            RDRStatementGrid.DataSource = null;
            RDRStatementGrid.DataBind();
        }
    }

    protected void grdStatements_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink link = (HyperLink)e.Row.Cells[2].Controls[0];

            if (link.Text.ToUpper() == "0")
            {
                e.Row.Visible = false;
            }
            else
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string runID = crypto.Encrypt(link.Text);
                runID = HttpUtility.UrlEncode(runID);

                link.NavigateUrl = String.Format("~/web/SecureReportForms/frmPaysafeStatement.aspx?RunID={0}", runID);
                link.Text = "View";
            }
        }
    }

    protected void OnSelectedIndexChanged(object sender, EventArgs e, int pageSize)
    {
        RDRStatementGrid.PageSize = pageSize;
        LoadRDRStatements(RDRStatementGrid.PageIndex);
    }

    protected void OnPageIndexChangingStatement(object sender, GridViewPageEventArgs e)
    {
        RDRStatementGrid.PageIndex = e.NewPageIndex;
        LoadRDRStatements(RDRStatementGrid.PageIndex);
    }

    protected void OnRowDataBoundStatement(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TableCell statusCell = e.Row.Cells[8];
            TableCell TotalCell = e.Row.Cells[7];

            TableCell Volume = e.Row.Cells[5];
            TableCell Rate = e.Row.Cells[6];

            if (Rate.Text == "$0.00")
            {
                Rate.Text = string.Empty;
            }
            if (Volume.Text == "0")
            {
                Volume.Text = string.Empty;
            }
            if (statusCell.Text == "Bank Debit")
            {
                statusCell.ToolTip = "Funds debited from the bank account on file";
            }
            if (statusCell.Text == "Reserve Debit")
            {
                statusCell.ToolTip = "Funds debited from your reserve account";
            }
            if (statusCell.Text == "AR Debit")
            {
                statusCell.ToolTip = "Added to outstanding balance due";
            }

            if (statusCell.Text == "Bank Credit")
            {
                statusCell.ToolTip = "Funds credited to the bank account on file";
                TotalCell.Text = "(" + TotalCell.Text + ")";
                TotalCell.Attributes.Add("style", "color: red");
            }
            if (statusCell.Text == "Reserve Credit")
            {
                statusCell.ToolTip = "Funds credited to your reserve account";
                TotalCell.Text = "(" + TotalCell.Text + ")";
                TotalCell.Attributes.Add("style", "color: red");
            }
            if (statusCell.Text == "AR Credit")
            {
                statusCell.ToolTip = "Funds credited towards outstanding balance due";
                TotalCell.Text = "(" + TotalCell.Text + ")";
                TotalCell.Attributes.Add("style", "color: red");
            }
        }
    }

    protected void btnExpExcel_Click(object sender, EventArgs e, int range, string format)
    {
        string file = string.Empty;
        file = "Statements " + DateTime.Now.ToString().Replace("/", "-");
        Hashtable prms = new Hashtable();
        if (range == 1)
        {
            prms.Add("@Page", 0);
            prms.Add("@Size", PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT);
        }
        else
        {
            prms.Add("@Page", RDRStatementGrid.PageIndex + 1);
            prms.Add("@Size", RDRStatementGrid.PageSize);
        }

        prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);
        prms.Add("@DateFrom", BillingDateFrom.Date);
        prms.Add("@DateTo", BillingDateTo.Date);
        //DataSet ds = DataCCBatchDeposits.GetRDRBillingStatement(prms);
        DataSet ds = DataCCBatchDeposits.GetRDRBillingStatement(prms);

        string[,] liHeaders = new string[9, 3] {
                        {"DateBillingAdjustment", "Date of Billing Adjusment", "Date"},
                        {"BillingPeriodFrom", "Billing Period Form", "Date"},
                        {"BillingDateTo", "Billing Date To", "Date"},
                        {"Product", "Product", "string"},
                        {"Description", "Description", "string"},
                        {"Volume", "Volume", "integer"},
                        {"Rate", "Rate", "currency"},
                        {"Total", "Total", "currency"},
                        {"BillingMethod", "Billing Method", "string"}
                    };

        DataTable dt = GridViewExportUtil.GetExportableDataTable(ds.Tables[0], liHeaders);

        if (format == "excel")
        {

            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            ///////////////////////
            using (ExcelPackage pck = new ExcelPackage())
            {
                //Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Statement");

                GridViewExportUtil.PrepareWorksheetFromDataTable(ws, dt, liHeaders);

                ws.Cells.LoadFromDataTable(dt, true);

                for (int i = 2; i < dt.Rows.Count + 2; i++) 
                {
                    var cell = ws.Cells[i, 8]; 

                    if (cell.Value != null && decimal.TryParse(cell.Value.ToString(), out decimal value))
                    {
                        cell.Style.Numberformat.Format = "$#,##0.00"; 
                        if (value > 0)
                        {
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.Green);
                        }
                        else if (value < 0)
                        {
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.Red);
                        }
                    }
                }

                ws.Cells[dt.Rows.Count + 3, 1].LoadFromText("* AR = Accounts Receivable");
                ws.Cells[dt.Rows.Count + 4, 1].LoadFromText("Billing events occurring on the same day may be grouped together on your bank statement");
                Response.Clear();   // necessary!!!
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;  filename=" + file + ".xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();     // necessary!!! without the clear/end pair, it will display it as corrupt!!
            }
        }
        else if (format == "csv")
        {
            dt.Rows.Add("");
            dt.Rows.Add("* AR = Accounts Receivable");
            dt.Rows.Add("Billing events occurring on the same day may be grouped together on your bank statement");
            FormHandler.Export2CSV(file + ".csv", dt, 0, dt.Columns.Count);
        }
        else if (format == "tab")
        {
            dt.Rows.Add("");
            dt.Rows.Add("* AR = Accounts Receivable");
            dt.Rows.Add("Billing events occurring on the same day may be grouped together on your bank statement");
            FormHandler.Export2Tab(file + ".txt", dt, 0, dt.Columns.Count);
        }
        else if (format == "pdf")
        {
            string[] comments = new string[]
            {
                "* AR = Accounts Receivable",
                "Billing events occurring on the same day may be grouped together on your bank statement"
            };
            FormHandler.ExportToPDF(dt, false, file, dt.Columns.Count, comments);
        }
    }


    ///  DM-5536 by Jorge
    protected void ExportReserveToExcel(string fileName, Hashtable parameters, string format)
    {
        fileName = fileName.MakeSafeFileName();
        DataSet ds = DataCCBatchDeposits.GetReserveLedger(parameters);
        string[,] liHeaders1 = new string[2, 3] {
        {"MID", "MID", "string"},
        {"Amount", "Sum of Amount", "currency"}
    };
        DataTable dt1 = GridViewExportUtil.GetExportableDataTable(ds.Tables[0], liHeaders1);

        string[,] liHeaders2 = new string[8, 3] {
        {"ReportDate", "Report Date", "Date"},
        {"MID", "Merchant ID", "string"},
        {"DBAName", "DBA Name", "string"},
        {"LegalName", "Legal Name", "string"},
        {"Bank", "Bank", "string"},
        {"RiskBank", "Risk Bank", "string"},
        {"AmountIndicator", "Amount Indicator", "string"},
        {"Amount", "Amount", "currency"}
    };
        DataTable dt2 = GridViewExportUtil.GetExportableDataTable(ds.Tables[1], liHeaders2);



        if (format == "excel")
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet ws1 = pck.Workbook.Worksheets.Add("Balance by MID");
                GridViewExportUtil.PrepareWorksheetFromDataTable(ws1, dt1, liHeaders1);
                ws1.Cells.LoadFromDataTable(dt1, true);

                for (int i = 2; i <= dt1.Rows.Count + 1; i++)
                {
                    var cell = ws1.Cells[i, 2];
                    if (cell.Value != null && decimal.TryParse(cell.Value.ToString(), out decimal value))
                    {
                        cell.Style.Numberformat.Format = "$#,##0.00";
                        if (value > 0)
                        {
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.Green);
                        }
                        else if (value < 0)
                        {
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.Red);
                        }
                    }
                }

                ExcelWorksheet ws2 = pck.Workbook.Worksheets.Add("Reserve Ledger");
                GridViewExportUtil.PrepareWorksheetFromDataTable(ws2, dt2, liHeaders2);
                ws2.Cells.LoadFromDataTable(dt2, true);

                ws2.Column(1).Style.Numberformat.Format =
                    CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
                for (int i = 2; i <= dt2.Rows.Count + 1; i++)
                {
                    var cell = ws2.Cells[i, 8];
                    if (cell.Value != null && decimal.TryParse(cell.Value.ToString(), out decimal value))
                    {
                        cell.Style.Numberformat.Format = "$#,##0.00";
                        if (value > 0)
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.Green);
                        else if (value < 0)
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.Red);
                    }
                }

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=" + fileName + ".xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }
        }
        else if (format == "csv")
        {
            FormHandler.Export2CSV(fileName + ".csv", new DataTable[] { dt1, dt2 });
        }
        else if (format == "tab")
        {
            FormHandler.Export2Tab(fileName + ".txt", new DataTable[] { dt1, dt2 });
        }
        else if (format == "pdf")
        {
            FormHandler.ExportToPDF(new DataTable[] { dt1, dt2 }, false, fileName);
        }
    }

    //btnReserveByDbaExpExcel_Click
    protected void btnReserveByDbaExpExcel_Click(object sender, EventArgs e, string format)
    {
        string file = string.Empty;
        //format name file: [DBA]_ReserveLedger
        string dbaName = UserSessions.CurrentMerchant?.BusinessDBAName ?? string.Empty;
        file = $"{dbaName?.Replace(" ", "")}_ReserveLedger_{DateTime.Now.ToString("MM-dd-yyyy")}";
        Hashtable prms = new Hashtable();
        prms.Add("@MID", UserSessions.CurrentMerchant?.SettlePlatformMid);
        prms.Add("@SearchBy", "DBA");

        ExportReserveToExcel(file, prms, format);
    }

    //btnReserveByMleExpExcel_Click
    protected void btnReserveByMleExpExcel_Click(object sender, EventArgs e, string format)
    {
        string file = string.Empty;
        string mle = UserSessions.CurrentMerchant?.BusinessLegalName ?? string.Empty;
        file = $"{mle?.Replace(" ", "")}_ReserveLedger_{DateTime.Now.ToString("MM-dd-yyyy")}";
        Hashtable prms = new Hashtable();
        prms.Add("@MID", UserSessions.CurrentMerchant?.SettlePlatformMid);
        prms.Add("@SearchBy", "MLE");

        ExportReserveToExcel(file, prms, format);
    }
    ///end DM-5536

    #region Billing
    protected void btnBillingSearch_Click(object sender, EventArgs e)
    {
        LoadRDRStatements(RDRStatementGrid.PageIndex);
    }

    protected void btnBillingReset_Click(object sender, EventArgs e)
    {
        BillingDateFrom.MinValue = DateTime.Now.AddYears(-1).Date;
        BillingDateFrom.MaxValue = DateTime.Now.Date;
        BillingDateFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;

        BillingDateTo.MinValue = DateTime.Now.AddYears(-1).Date;
        BillingDateTo.MaxValue = DateTime.Now.Date;
        BillingDateTo.Value = DateTime.Now.Date;

        LoadRDRStatements(RDRStatementGrid.PageIndex);
    }

    public void ConfigureStatementGridView()
    {
        this.RDRStatementGrid.DefaultWithPager(ExportAccountsDay.PageSizeValue);
    }
    #endregion
}
