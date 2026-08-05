using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CBDef;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class frmAlertDetails : frmBaseSearch
{

    public SortDirection VSSortAlertID
    {
        get { return (SortDirection)(ViewState["VSSortAlertID"] ?? SortDirection.Ascending); }
        set { ViewState["VSSortAlertID"] = value; }
    }

    public SortDirection VSSortAlertDate
    {
        get { return (SortDirection)(ViewState["VSSortAlertDate"] ?? SortDirection.Ascending); }
        set { ViewState["VSSortAlertDate"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        Master.SetTopMenu = Enums.eTopMenu.Reports;
        Master.SetSideMenu = "Alerts Detail";

        if (!IsPostBack)
        {
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

            grdSummary.PageIndex = 0;
            grdSummary.PageSize = 10;
            this.m_Prms = new Hashtable();
            this.SearchParameters = null;

            this.FillListFromRefundOutcome(ddlOutcome);


        }

        if (this.SearchParameters != null && !this.Page.IsPostBack)
        {
            SearchParameter app = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(app, pnlSearch);

            this.Search(true);
        }
    }

    public void FillListFromRefundOutcome(ListControl myList)
    {
        myList.Items.Clear();

        Array itemValues = System.Enum.GetValues(typeof(CBDef.RefundOutcome));
        Array itemNames = System.Enum.GetNames(typeof(CBDef.RefundOutcome));

        for (int i = 0; i <= itemNames.Length - 1; i++)
        {

            ListItem item = new ListItem();
            item.Text = CommonUtility.Util.GetEnumDescription((CBDef.RefundOutcome)Convert.ToInt32((itemValues as int[])[i]));
            item.Value = Convert.ToInt32((itemValues as int[])[i]).ToString();

            if (item.Value == "0")
            {
                item.Text = "All";
            }

            myList.Items.Add(item);
        }
    }

    public override void Search(bool IsOnLoad)
    {
        if (IsOnLoad && this.SearchParameters != null)
        {
            SearchParameter app = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(app, pnlSearch);
        }

        this.BindGrid();
    }


    protected void grdSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            int refund_outcome_id = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "CBDefRefundOutcomeID"), 0);
            int source_id = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "CBDefSourceID"), 0);

            Panel p = (Panel)e.Row.FindControl("pnlActions");

            Label lbl = (Label)e.Row.FindControl("Label1");

            if (p != null)
            {
                LinkButton lb_NotFound = (LinkButton)p.FindControl("lbNotFound");
                lb_NotFound.CommandName = "NotFound_" + ((CBPlatform)source_id).ToString();

                LinkButton lb_Refunded = (LinkButton)p.FindControl("lbRefunded");
                lb_Refunded.CommandName = "Refunded_" + ((CBPlatform)source_id).ToString();

                p.Visible = ((int)RefundOutcome.NotInitialized == refund_outcome_id || (int)RefundOutcome.NoDecision == refund_outcome_id);

                // if the button panel is visible, then hide the outcome label
                lbl.Visible = !p.Visible;

                string css = "fakebutton boxenabled";

                if (UserSessions.CurrentMerchant.StatusUID.ToUpper() == PaymentXP.BusinessObjects.Constants.QUEUESTATUS_MS_PENDING_CANCELLATION)
                {
                    css = "fakebutton boxdisabled";
                    p.Enabled = false;
                    lb_NotFound.OnClientClick = "";
                    lb_Refunded.OnClientClick = "";

                }
                else
                    p.Enabled = true;

                lb_NotFound.Enabled = (css == "fakebutton boxdisabled") ? false : true;
                lb_Refunded.Enabled = (css == "fakebutton boxdisabled") ? false : true;
                lb_NotFound.CssClass = css;
                lb_Refunded.CssClass = css;

            }

        }
    }

    protected void grdSummary_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    public void ClearGrid()
    {

        pnlRecords.Visible = false;
        lblSummary.Text = "0";
    }

    protected void btnExp_Click(object sender, EventArgs e)
    {
        DropDownList ddl = ddlSelectExportFormat;

        int temp_pageindex = 0;
        int temp_pagesize = 10;

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2Excel("AlertDetails.xls", grdSummary);
                }
                else
                {
                    temp_pageindex = this.CurrentPage;
                    temp_pagesize = this.PageSize;

                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;

                    this.BindGrid();
                    FormHandler.Export2Excel("AlertDetails.xls", grdSummary);

                    this.CurrentPage = temp_pageindex;
                    this.PageSize = temp_pagesize;

                }

                this.IsExport = false;
                this.BindGrid();

                break;

            case "csv":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2CSV("AlertDetails.cvs", grdSummary);
                }
                else
                {
                    temp_pageindex = this.CurrentPage;
                    temp_pagesize = this.PageSize;

                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;

                    this.BindGrid();
                    FormHandler.Export2CSV("AlertDetails.cvs", grdSummary);

                    this.CurrentPage = temp_pageindex;
                    this.PageSize = temp_pagesize;

                }

                this.IsExport = false;
                this.BindGrid();

                break;

            case "tab":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2Tab("AlertDetails.txt", grdSummary);
                }
                else
                {
                    temp_pageindex = this.CurrentPage;
                    temp_pagesize = this.PageSize;

                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;

                    this.BindGrid();
                    FormHandler.Export2Tab("AlertDetails.txt", grdSummary);
                    
                    this.CurrentPage = temp_pageindex;
                    this.PageSize = temp_pagesize;
                }

                this.IsExport = false;
                this.BindGrid();

                break;

            case "pdf":

                this.IsExport = true;

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.ExportToPDF(grdSummary, true, "AlertDetails");
                }
                else
                {
                    temp_pageindex = this.CurrentPage;
                    temp_pagesize = this.PageSize;

                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;

                    this.BindGrid();
                    FormHandler.ExportToPDF(grdSummary, true, "AlertDetails"); 
                    
                    this.CurrentPage = temp_pageindex;
                    this.PageSize = temp_pagesize;
                }

                this.IsExport = false;
                this.BindGrid();

                break;
        }
    }

    protected void grd1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void cboSummary_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboSummary.SelectedValue);

        this.BindGrid();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        grdSummary.PageIndex = 0;

        this.pnlRecords.Visible = true;

        SearchParameter app = new SearchParameter();
        FormBinding.BindControlsToObject(app, pnlSearch);
        this.SearchParameters = app;

        this.BindGrid();
    }

    private void FormClear()
    {
        this.SearchParameters = null;
        FormHandler.ClearAllControls(pnlSearch);
        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        this.m_Prms = new Hashtable();
        this.BindGrid();
        this.pnlRecords.Visible = false;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void lbNotFound_Click(object sender, EventArgs e)
    {
        LinkButton lb = (LinkButton)sender;

        string case_id = Convert.ToString(lb.CommandArgument);

        bool is_updated_success = false;

        if (UserSessions.CurrentMerchant.StatusUID.ToUpper() != PaymentXP.BusinessObjects.Constants.QUEUESTATUS_MS_PENDING_CANCELLATION)
        {
            if (lb.CommandName == "NotFound_" + CBPlatform.Verifi.ToString())
            {
                ICase objVC = (ICase)CBDef.CaseFactory.GetCase(CBPlatform.Verifi, case_id);
                objVC.RefundStatus = CBDef.RefundOutcome.NotFound;
                objVC.UpdateCase();
                is_updated_success = true;
            }
            else if (lb.CommandName == "NotFound_" + CBPlatform.Ethoca.ToString())
            {
                ICase objEC = CBDef.CaseFactory.GetCase(CBPlatform.Ethoca, case_id);
                objEC.RefundStatus = CBDef.RefundOutcome.NotFound;
                objEC.UpdateCase();
                is_updated_success = true;
            }

            if (is_updated_success)
            {
                wucMessage1.AddMessageStatus("Case successfully marked as NOT FOUND");
                Response.Redirect(WebUtil.GetMyUrl(), true);
            }
        }

    }

    protected void lbRefunded_Click(object sender, EventArgs e)
    {
        LinkButton lb = (LinkButton)sender;

        string case_id = Convert.ToString(lb.CommandArgument);

        bool is_updated_success = false;

        if (UserSessions.CurrentMerchant.StatusUID.ToUpper() != PaymentXP.BusinessObjects.Constants.QUEUESTATUS_MS_PENDING_CANCELLATION)
        {
            if (lb.CommandName == "Refunded_" + CBPlatform.Verifi.ToString())
            {
                ICase objVC = CBDef.CaseFactory.GetCase(CBPlatform.Verifi, case_id);
                objVC.RefundStatus = CBDef.RefundOutcome.Refunded;
                objVC.UpdateCase();
                is_updated_success = true;
            }
            else if (lb.CommandName == "Refunded_" + CBPlatform.Ethoca.ToString())
            {
                ICase objEC = CBDef.CaseFactory.GetCase(CBPlatform.Ethoca, case_id);
                objEC.RefundStatus = CBDef.RefundOutcome.Refunded;
                objEC.UpdateCase();
                is_updated_success = true;
            }

            if (is_updated_success)
            {
                wucMessage1.AddMessageStatus("Case successfully marked as REFUNDED");
                Response.Redirect(WebUtil.GetMyUrl(), true);
            }
        }

    }

    protected void ods_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        if (this.m_Prms == null)
        {
            e.Cancel = true;
        }
        else
        {
            e.InputParameters[0] = this.m_Prms;
        }
    }


    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {

        this.SortOrder = e.SortExpression;
        
        if (e.SortExpression == "AlertID")
        {
            this.VSSortAlertID = (this.VSSortAlertID == SortDirection.Ascending) ? SortDirection.Descending : SortDirection.Ascending;
            e.SortDirection = this.VSSortAlertID;
            this.SortDirectionSearch = this.VSSortAlertID;
            this.BindGrid();
        }
        else if (e.SortExpression == "AlertDate")
        {
            this.VSSortAlertDate = (this.VSSortAlertDate == SortDirection.Ascending) ? SortDirection.Descending : SortDirection.Ascending;
            e.SortDirection = this.VSSortAlertDate;
            this.SortDirectionSearch = this.VSSortAlertDate;
            this.BindGrid();
        }
    }



    private void BindGrid()
    {
        if (this.m_Prms != null)
        {

            if (!m_Prms.ContainsKey("@PageSize"))
                m_Prms.Add("@PageSize", this.PageSize);
            else
                m_Prms["@PageSize"] = this.PageSize;

            if (!m_Prms.ContainsKey("@CurrentPage"))
                m_Prms.Add("@CurrentPage", this.CurrentPage);
            else
                m_Prms["@CurrentPage"] = this.CurrentPage;

            if (!m_Prms.ContainsKey("@SortOrder"))
                m_Prms.Add("@SortOrder", "CBDefCaseID");
            else
                m_Prms["@SortOrder"] = this.SortOrder;

            m_Prms["@SortDirection"] = SqlUtil.ConvertSortDirectionToSql(this.SortDirectionSearch);


            m_Prms["@StartDate"] = SearchBeginDate.Text;
            m_Prms["@EndDate"] = SearchEndDate.Text;
            m_Prms["@MerchantID"] = UserSessions.CurrentMerchant.ID;

            if (ddlOutcome.SelectedValue != "0")
            {
                m_Prms["@RefundOutcomeID"] = Convert.ToInt32(ddlOutcome.SelectedValue);
            }
            else if(m_Prms.ContainsKey("@RefundOutcomeID"))
                m_Prms.Remove("@RefundOutcomeID");

            int rowcount = DataGridPaging.GetAlertDetailsPagingCount(m_Prms, this.PageSize, this.CurrentPage);

            lblSummary.Text = rowcount.ToString();

            grdSummary.PageSize = this.PageSize;
            grdSummary.PageIndex = this.CurrentPage - 1;
            grdSummary.DataBind();
        }

    }

}
