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

using PaymentXP.Facade;
using PaymentXP.BusinessObjects;

public partial class frmDesktop : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Request.Cookies: {0}", string.Join(";", Request.Cookies.AllKeys));
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        ((HyperLink)Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
            if (UserSessions.CurrentMerchant != null)
            {
                if (UserSessions.CurrentMerchant.GatewayAllowACH == false &&
                    UserSessions.CurrentMerchant.GatewayAllowCC == false &&
                    UserSessions.CurrentMerchant.GatewayAllowC21 == false &&
                    UserSessions.CurrentMerchant.GatewayAllowPayPal == false)
                {

                    if (UserSessions.CurrentPrivateLabel != null)
                    {
                        lblEmail.Text = UserSessions.CurrentPrivateLabel.PLEmail;
                        lblPhone.Text = UserSessions.CurrentPrivateLabel.PLPhone;
                    }

                    dlgMessage.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }

                if (UserSessions.CurrentMerchant.GatewayAllowACH)
                    this.LoadAchTransactionSummary();

                if (UserSessions.CurrentMerchant.GatewayAllowCC)
                    this.LoadCcTransactionSummary();
            }
        }        
    }

    public void LoadPayPalTransactionSummary()
    {
        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
        Hashtable prms = new Hashtable();

        prms.Add("@Date", DateTime.Today);
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        DataSet ds = facade.GetTransactionSummaryDS_PayPal(prms);
        grdPayPal.DataSource = ds.Tables[0];
        grdPayPal.DataBind();

        pnlPayPal.Visible = true;
    }

    public void LoadAchTransactionSummary()
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        Hashtable prms = new Hashtable();

        prms.Add("@Date", DateTime.Today);
        prms.Add("@AchID", UserSessions.CurrentMerchant.AchID);
        DataSet ds = facade.GetTransactionSummary2DS(prms);
        grdACH.DataSource = ds.Tables[0];
        grdACH.DataBind();

        pnlACH.Visible = true;
    }

    public void LoadCcTransactionSummary()
    {
        try
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            Hashtable prms = new Hashtable();

            prms.Add("@Date", DateTime.Today);
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
            DataSet ds = facade.GetTransactionSummaryDS(prms);
            grdCC.DataSource = ds.Tables[0];
            grdCC.DataBind();

            pnlCreditCard.Visible = true;
        }
        catch (Exception ex)
        {
 
        }
    }

    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override void FormShow(string ID)
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormNew()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string url = "~/FormReports/frmTransactionDetail.aspx?";
            string statusId = DataBinder.Eval(e.Row.DataItem, "StatusID").ToString();
            string prms = string.Empty;

            DateTime dt = DateTime.Today;

            string today = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TodayCount")).ToString("#,##0");
            HyperLink lnkToday = (HyperLink)e.Row.FindControl("lnkTodayCount");
            lnkToday.Text = today;
            prms = string.Format("Type=CC&StartDate={0}&EndDate={1}&StatusID={2}&Void=0", dt.ToString("MM/dd/yyyy"), dt.ToString("MM/dd/yyyy"), statusId);
            
            if (today != "0")
            {
                lnkToday.NavigateUrl = url + prms;
                lnkToday.Visible = true;
            }
            else
            {
                e.Row.Cells[1].Text = "0";
            }

            string yesterday = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YesterdayCount")).ToString("#,##0");
            HyperLink lnkYesterday = (HyperLink)e.Row.FindControl("lnkYesterdayCount");
            lnkYesterday.Text = yesterday;
            prms = string.Format("Type=CC&StartDate={0}&EndDate={1}&StatusID={2}&Void=0", dt.AddDays(-1).ToString("MM/dd/yyyy"), dt.AddDays(-1).ToString("MM/dd/yyyy"), statusId);
           
            if (yesterday != "0")
            {
                lnkYesterday.NavigateUrl = url + prms;
                lnkYesterday.Visible = true;
            }
            else
            {
                e.Row.Cells[3].Text = "0";
            }

            string mtd = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MTDCount")).ToString("#,##0"); DataBinder.Eval(e.Row.DataItem, "MTDCount").ToString();
            HyperLink lnkMTD = (HyperLink)e.Row.FindControl("lnkMTDCount");
            lnkMTD.Text = mtd;
            prms = string.Format("Type=CC&StartDate={0}&EndDate={1}&StatusID={2}&Void=0", dt.ToString("MM/1/yyyy"), dt.ToString("MM/dd/yyyy"), statusId);

            if (mtd != "0")
            {
                lnkMTD.NavigateUrl = url + prms;
                lnkMTD.Visible = true;
            }
            else
            {
                e.Row.Cells[5].Text = "0";
            }

            string ytd = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YTDCount")).ToString("#,##0");
            HyperLink lnkYTD = (HyperLink)e.Row.FindControl("lnkYTDCount");
            lnkYTD.Text = ytd;
            prms = string.Format("Type=CC&StartDate={0}&EndDate={1}&StatusID={2}&Void=0", dt.ToString("1/1/yyyy"), dt.ToString("MM/dd/yyyy"), statusId);
            
            if (ytd != "0")
            {
                lnkYTD.NavigateUrl = url + prms;
                lnkYTD.Visible = true;
            }
            else
            {
                e.Row.Cells[7].Text = "0";
            }

        }
    }

    protected void grdCC_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add Today
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Today
            oTableCell = new TableCell();
            oTableCell.Text = "Today";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Yesterday
            oTableCell = new TableCell();
            oTableCell.Text = "Yesterday";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add MTD
            oTableCell = new TableCell();
            oTableCell.Text = "MTD";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add YTD
            oTableCell = new TableCell();
            oTableCell.Text = "YTD";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }

    protected void grdACH_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string url = string.Empty;
            string prms = string.Empty;

            DateTime dt = DateTime.Today;
            string desc = DataBinder.Eval(e.Row.DataItem, "Description").ToString();

            if (desc == "Transactions")
                url = "~/FormReports/frmTransactionDetail.aspx?";
            else
                url = "~/FormReports/frmReturnList.aspx?";

            string today = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TodayCount")).ToString("#,##0");
            HyperLink lnkToday = (HyperLink)e.Row.FindControl("lnkTodayCount");
            lnkToday.Text = today;

            prms = "Type=ACH&StartDate=" + dt.ToString("MM/dd/yyyy") + "&EndDate=" + dt.ToString("MM/dd/yyyy");
            if (today != "0")
            {
                lnkToday.NavigateUrl = url + prms;
                lnkToday.Visible = true;
            }
            else
            {
                e.Row.Cells[1].Text = "0";
            }

            string yesterday = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YesterdayCount")).ToString("#,##0");
            HyperLink lnkYesterday = (HyperLink)e.Row.FindControl("lnkYesterdayCount");
            lnkYesterday.Text = yesterday;

            prms = "Type=ACH&StartDate=" + dt.AddDays(-1).ToString("MM/dd/yyyy") + "&EndDate=" + dt.AddDays(-1).ToString("MM/dd/yyyy");
            if (yesterday != "0")
            {
                lnkYesterday.NavigateUrl = url + prms;
                lnkYesterday.Visible = true;
            }
            else
            {
                e.Row.Cells[3].Text = "0";
            }

            string mtd = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MTDCount")).ToString("#,##0"); DataBinder.Eval(e.Row.DataItem, "MTDCount").ToString();
            HyperLink lnkMTD = (HyperLink)e.Row.FindControl("lnkMTDCount");
            lnkMTD.Text = mtd;

            prms = "Type=ACH&StartDate=" + dt.ToString("MM/1/yyyy") + "&EndDate=" + dt.ToString("MM/dd/yyyy");
            if (mtd != "0")
            {
                lnkMTD.NavigateUrl = url + prms;
                lnkMTD.Visible = true;
            }
            else
            {
                e.Row.Cells[5].Text = "0";
            }

            string ytd = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YTDCount")).ToString("#,##0");
            HyperLink lnkYTD = (HyperLink)e.Row.FindControl("lnkYTDCount");
            lnkYTD.Text = ytd;

            prms = "Type=ACH&StartDate=" + dt.ToString("1/1/yyyy") + "&EndDate=" + dt.ToString("MM/dd/yyyy");
            if (ytd != "0")
            {
                lnkYTD.NavigateUrl = url + prms;
                lnkYTD.Visible = true;
            }
            else
            {
                e.Row.Cells[7].Text = "0";
            }
        }
    }

    protected void grdACH_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add Today
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Today
            oTableCell = new TableCell();
            oTableCell.Text = "Today";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Yesterday
            oTableCell = new TableCell();
            oTableCell.Text = "Yesterday";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add MTD
            oTableCell = new TableCell();
            oTableCell.Text = "MTD";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add YTD
            oTableCell = new TableCell();
            oTableCell.Text = "YTD";
            oTableCell.Font.Bold = true;
			oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {
        if (UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount)
        {
            Response.Redirect("~/FormProfile/frmSelectMerchant.aspx");
        }
        else
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            FormsAuthentication.RedirectToLoginPage();
        }
    }

    
    //public void setLinks()
    //{
    //    Session["lnkMenu1"] = "EXPAND";
    //    for (int i = 2; i < 10; i++)
    //    {
    //        string lnkID = "lnkMenu" + i.ToString();
    //        Session[lnkID] = null;
    //    }
    //}
}
