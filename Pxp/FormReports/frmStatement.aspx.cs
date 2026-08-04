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
using System.Data.SqlClient;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class frmStatement : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //((HyperLink)this.Master.FindControl("lnkACHStatement")).CssClass = "active";

        this.Master.SetActiveMenu(WebEnums.eMenu.R_ACHStatement );
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
            if (!UserSessions.CurrentMerchant.GatewayAllowACH)
                Response.Redirect("~/frmErrorNoAccess.aspx");

            LookupHandler.LoadStatementPeriod(Period, UserSessions.CurrentMerchant.AchID);
            this.LoadHolidays();

            if (Period.Items.Count > 0)
            {
                Period.SelectedIndex = 0;
                Search(true);
            }
        }
    }

    private void LoadHolidays()
    {
        DateTime period = Convert.ToDateTime(DateTime.Today.ToString("MM/01/yyyy"));
        AchMerchantFacade facade = new AchMerchantFacade();
        SqlDataReader dr = facade.GetMonthlyHolidays(period);

        while (dr.Read())
        {
            string text = Convert.ToDateTime(dr["Holiday"]).ToString("MM/dd/yy") + " - " + dr["Description"].ToString();
            lstHolidays.Items.Add(new ListItem(text, dr["HolidayID"].ToString()));
        }
        dr.Close();
    }

    public override void Search(bool IsOnLoad)
    {
        AchJournal journal;

        if (Period.Items.Count == 0)
            return;

        //Populate search fields
        if (IsOnLoad && this.SearchParameters != null)
        {
            journal = (AchJournal)this.SearchParameters;
            FormBinding.BindObjectToControls(journal, pnlSearch);
        }

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        journal = new AchJournal();
        FormBinding.BindControlsToObject(journal, pnlSearch);
        this.SearchParameters = journal;
        string[] str = Period.SelectedItem.Text.Split(new string[] { " - " }, StringSplitOptions.RemoveEmptyEntries);
        DateTime period = DateTime.Parse(str[1] + "/1/" + str[0]);
        AchMerchantFacade facade = new AchMerchantFacade();
        DataSet ds = facade.GetStatement(UserSessions.CurrentMerchant.AchID, period);
        
        //Here we are checking if the current merchant is migrated to Woodforest Bank from Wells or not. If merchant is migrated then get the
        //old ACH ID of the merchant along with other required merchant information using new ACH ID passed as parameter. Once old ACH ID is 
        //received then fetch all ACH statement records processed under both old and new ACH IDs of the merchant for the given time period. 
        //If merchant not migrated then continue to work with ACH statement records using the same ACH ID of Wells.

        MerchantFacade facade2 = new MerchantFacade();
        DataSet dsNew = null;
                
        Hashtable prmsNew = new Hashtable();
        prmsNew.Add("@NewACHId", UserSessions.CurrentMerchant.AchID);
        Hashtable htNewApp = facade2.GetMerchantAppNewZID(prmsNew);
        if (htNewApp != null)
        {
            dsNew = facade.GetStatement(Convert.ToInt32(htNewApp["NewZID"]), period); // Here key "NewZID" is returning the New ACH ID value of the merchant.
        }

        if (dsNew != null)
        {
            ds.Merge(dsNew, true);
        }

        DataView dv = ds.Tables[0].DefaultView;
        
        //Bind grid
        grd2.DataSource = dv;
        grd2.DataBind();

        //Select the fist row if row count is > 0
        if (grd2.Rows.Count > 0)
        {
            lblNoStatement.Visible = false;

        }
        else
        {
            lblNoStatement.Visible = true;
        }
    }

    protected void grd2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string amount = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount")).ToString("###,###0.00");
            string journalid = DataBinder.Eval(e.Row.DataItem, "JournalID").ToString();
            string refid = DataBinder.Eval(e.Row.DataItem, "RefID").ToString();
            string desc = string.Empty;
            string url = string.Empty;
            string refcode = DataBinder.Eval(e.Row.DataItem, "Refcode").ToString();

            HyperLink lnk = (HyperLink)e.Row.FindControl("lnkAmount");
            lnk.Text = amount;

            e.Row.Cells[3].Text = CommonUtility.Util.if_dec(DataBinder.Eval(e.Row.DataItem, "Available"),0).ToString("###,###0.00");
            e.Row.Cells[4].Text = CommonUtility.Util.if_dec(DataBinder.Eval(e.Row.DataItem, "Balance"),0).ToString("###,###0.00");

            if (e.Row.Cells[3].Text.IndexOf("-") == -1)
                e.Row.Cells[3].ForeColor = System.Drawing.Color.Green;
            else
                e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;

            if (e.Row.Cells[4].Text.IndexOf("-") == -1)
                e.Row.Cells[4].ForeColor = System.Drawing.Color.Green;
            else
                e.Row.Cells[4].ForeColor = System.Drawing.Color.Red;

            switch (refcode)
            {
                case "R":
                    Session["frmAchReturns_PostbackURL"] = "~/FormReports/frmStatement.aspx";
                    desc = "Return Total: " + amount;
                    url = "frmAchReturns.aspx";
                    url += "?JournalID=" + journalid;
                    url += "&Desc=" + Server.UrlEncode(desc);
                    url += "&PostBackURL=~/FormReports/frmStatement.aspx";

                    lnk.NavigateUrl = url;
                    lnk.Style.Add("color", "green");
                    lnk.Style.Add("border-bottom", "1px dotted green");
                    break;

                case "B":
                    Session["frmBatchTransaction_PostbackURL"] = "~/FormReports/frmStatement.aspx";
                    desc = "Batch Total: " + amount;
                    url = "frmBatchTransaction.aspx";
                    url += "?BatchID=" + refid;
                    url += "&Desc=" + Server.UrlEncode(desc);
                    url += "&PostBackURL=~/FormReports/frmStatement.aspx";

                    lnk.NavigateUrl = url;
                    lnk.Style.Add("color", "green");
                    lnk.Style.Add("border-bottom", "1px dotted green");
                    break;

                case "X":
                    Session["frmBatchTransaction_PostbackURL"] = "~/FormReports/frmStatement.aspx";
                    desc = "Batch Total: " + amount;
                    url = "frmBatchTransaction.aspx";
                    url += "?JournalID=" + journalid;
                    url += "&Desc=" + Server.UrlEncode(desc);
                    url += "&PostBackURL=~/FormReports/frmStatement.aspx";

                    lnk.NavigateUrl = url;
                    lnk.Style.Add("color", "green");
                    lnk.Style.Add("border-bottom", "1px dotted green");
                    break;

                case "1":
                case "9":
                    e.Row.Font.Bold = true;
                    lnk.ForeColor = System.Drawing.Color.Black;
                    lnk.NavigateUrl = string.Empty;

                    if (amount.IndexOf("-") == -1)
                        lnk.ForeColor = System.Drawing.Color.Green;
                    else
                        lnk.ForeColor = System.Drawing.Color.Red;

                    break;

                default:
                    if (amount.IndexOf("-") == -1)
                        lnk.ForeColor = System.Drawing.Color.Green;
                    else
                        lnk.ForeColor = System.Drawing.Color.Red;

                    lnk.NavigateUrl = string.Empty;
                    break;
            }
        }
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        FormHandler.Export2Excel("ACH Statement.xls", grd2);
    }

    protected void btnExportPDF_Click(object sender, EventArgs e)
    {
        FormHandler.ExportToPDF(grd2, true, "ACH Statement");
    }

    protected void Period_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Period.SelectedIndex != -1)
        {
            this.Search(false);
        }
    }














}
