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

public partial class frmDeposits : frmBaseSearch
{
    
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        this.dt = CommonUtility.Util.if_s(Request.QueryString["dt"], "0");
        this.rd = CommonUtility.Util.if_s(Request.QueryString["rd"], "");
        this.td = CommonUtility.Util.if_s(Request.QueryString["td"], "");

        ExportAdjustmentDay.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelAdjustmentDay_Click);
    }

    private string _dt = "";
    public string dt
    {
        set { this._dt = value; }
        get { return this._dt; }
    }

    private string _rd = "";
    public string rd
    {
        set { this._rd = value; }
        get { return this._rd; }
    }

    private string _td = "";
    public string td
    {
        set { this._td = value; }
        get { return this._td; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Reports;
        this.Master.SetSideMenu = "Batch Deposits";

        if (!this.IsPostBack)
        {
            if (dt == "7")
            {
                wdcFromDate.Value = rd;
                wdcToDate.Value = td;
                LoadAchDeposit(UserSessions.CurrentMerchant.SettlePlatformMid, rd, td);
            }
        }

        divNote.Visible = !UserSessions.CurrentMerchant.AmexOP;

    }

    private void LoadAchDeposit(string merchantID, string fromDate, string toDate)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@FromDate", fromDate);
        prms.Add("@ToDate", toDate);
        prms.Add("@MID", merchantID);

        DataTable dt = DataACHReports.GetACHDeposits(prms);

        pnlAchDeposit.Visible = (dt.Rows.Count > 0);
        pnlNoRecords.Visible = !(dt.Rows.Count > 0);
        if (dt.Rows.Count > 0)
        {
            this.lblRecordCount.Text = "Total Records Found: " + dt.Rows.Count.ToString();
            this.grdAchDeposit.DataSource = dt;
            this.grdAchDeposit.DataBind();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.LoadAchDeposit(UserSessions.CurrentMerchant.SettlePlatformMid, this.wdcFromDate.Text, this.wdcToDate.Text);
    }

    protected void btnExpExcelAdjustmentDay_Click(object sender, EventArgs e)
    {
        string file = "ACHDeposit " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");
        ExportAdjustmentDay.BasicExportData(file, grdAchDeposit);
    }

    protected void grdAchDeposit_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:
                if (e.Row.Cells[2].Text.IndexOf('(') != -1)
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Green;
                }
                break;
            case DataControlRowType.Footer:
                break;
            default:
                break;
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wdcToDate.Value = DateTime.Now.Date;
        this.wdcFromDate.Value = DateTime.Now.Date;
        pnlNoRecords.Visible = true;
        pnlAchDeposit.Visible = false;
    }

}
