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
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using System.Collections.Generic;

public partial class wucCorporateSummary : wucBaseSearch
{
    decimal[] totals = new decimal[10];

    public int RecordCount
    {
        set { ViewState["RecordCount"] = value; }
        get { if (ViewState["RecordCount"] == null) return 0; else return Convert.ToInt32(ViewState["RecordCount"]); }
    }

    public string CardTypeID
    {
        get
        {
            if (ViewState["m_CardTypeID"] == null)
                return string.Empty;
            else
                return ViewState["m_CardTypeID"].ToString();
        }
        set { ViewState["m_CardTypeID"] = value; }
    }

    public string InvisibleColumns
    {
        get
        {
            if (ViewState["columns"] == null)
                return string.Empty;
            else
                return ViewState["columns"].ToString();
        }
        set { ViewState["columns"] = value; }
    }

    public Hashtable m_Prms
    {
        get
        {
            if (ViewState["m_Prms"] == null)
                return null;
            else
                return (Hashtable)ViewState["m_Prms"];
        }
        set { ViewState["m_Prms"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                for (int i = 0; i < 10; i++)
                    totals[i] = 0.0M;

                break;

            case DataControlRowType.DataRow:

                LinkButton lnkZID = (LinkButton)e.Row.FindControl("lnkZID");
                lnkZID.Text = DataBinder.Eval(e.Row.DataItem, "ID").ToString();
                lnkZID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();

                LinkButton lnkTransTotal = (LinkButton)e.Row.FindControl("lnkTransTotal");
                lnkTransTotal.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransactionTotal")).ToString("c");
                lnkTransTotal.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                totals[0] += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransactionTotal"));

                LinkButton lnkBatchTotal = (LinkButton)e.Row.FindControl("lnkBatchTotal");
                lnkBatchTotal.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "BatchSummary")).ToString("c");
                lnkBatchTotal.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                totals[1] += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "BatchSummary"));

                LinkButton lnkChargebacksTotal = (LinkButton)e.Row.FindControl("lnkChargebacksTotal");
                lnkChargebacksTotal.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ChargebacksTotal")).ToString("c");
                lnkChargebacksTotal.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                totals[2] += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ChargebacksTotal"));

                LinkButton lnkRetrievalTotal = (LinkButton)e.Row.FindControl("lnkRetrievalTotal");
                lnkRetrievalTotal.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "RetrievalTotal")).ToString("c");
                lnkRetrievalTotal.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                totals[3] += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "RetrievalTotal"));

                LinkButton lnkAdjustTotal = (LinkButton)e.Row.FindControl("lnkAdjustTotal");
                lnkAdjustTotal.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AdjustmentTotal")).ToString("c");
                lnkAdjustTotal.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                totals[4] += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AdjustmentTotal"));

                LinkButton lnkACHTotal = (LinkButton)e.Row.FindControl("lnkACHTotal");
                lnkACHTotal.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ACHTotal")).ToString("c");
                lnkACHTotal.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                totals[5] += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ACHTotal"));

                LinkButton lnkDepositTotal = (LinkButton)e.Row.FindControl("lnkDepositTotal");
                lnkDepositTotal.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "DepositTotal")).ToString("c");
                lnkDepositTotal.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                totals[6] += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "DepositTotal"));

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[1].Text = "Totals:";

                for (int j = 2; j < cnt; j++)
                {
                    e.Row.Cells[j].Text = totals[j - 2].ToString("c");
                }

                break;
        }
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        if (this.CardTypeID != string.Empty)
        {
            if (m_Prms.ContainsKey("@CardTypeID"))
                m_Prms["@CardTypeID"] = this.CardTypeID;
            else
                m_Prms.Add("@CardTypeID", this.CardTypeID);
        }
        else
            m_Prms.Remove("@CardTypeID");

        e.InputParameters[0] = this.m_Prms;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;
        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string merchantappuid = e.CommandArgument.ToString();

        MerchantFacade facade = new MerchantFacade();
        MerchantApp app = facade.GetMerchantApp(merchantappuid);
        UserSessions.CurrentMerchant = app;

        string card = this.CardTypeID;

        if (this.CardTypeID == string.Empty)
            card = "0";

        string txt = ((LinkButton)e.CommandSource).Text.Replace("$", "").Trim();
        if (txt == "0.00")
            return;

        switch (e.CommandName)
        {
            case "ZID":

                // pull merchant services.
                //DataMerchantServices dataMS = new DataMerchantServices();
                //Hashtable prms = new Hashtable();
                //prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);//prms.Add("@CategoryID", null);
                //UserSessions.CurrentMerchantServices = (List<MerchantServices>)dataMS.GetMerchantServices(prms);

                Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");

                break;

            case "Trans":

                if (txt != "0.00")
                    Response.Redirect("../../web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + card + "&dt=7&datetype=transDate&td=" + m_Prms["@EndDate"].ToString() + "&rd=" + m_Prms["@StartDate"].ToString());

                break;

            case "Batch":

                if (txt != "0.00")
                {
                    if (card == "0")
                        Response.Redirect("../../web/SecureReportForms/frmBatchSummary.aspx?dt=7&td=" + m_Prms["@EndDate"].ToString() + "&fd=" + m_Prms["@StartDate"].ToString());
                    else
                        Response.Redirect("../../web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + card + "&dt=7&datetype=reportDate&td=" + m_Prms["@EndDate"].ToString() + "&rd=" + m_Prms["@StartDate"].ToString());

                }

                break;

            case "ACH":

                if (txt != "0.00")
                    Response.Redirect("../../web/SecureReportForms/frmAchDetail.aspx?ct=0&dt=7&td=" + m_Prms["@EndDate"].ToString() + "&rd=" + m_Prms["@StartDate"].ToString());

                break;

            case "Deposit":

                if (txt != "0.00")
                    Response.Redirect("../../web/SecureReportForms/frmDeposits.aspx?ct=0&dt=7&td=" + m_Prms["@EndDate"].ToString() + "&rd=" + m_Prms["@StartDate"].ToString());

                break;

            case "Adjust":

                if (txt != "0.00")
                    Response.Redirect("../../web/SecureReportForms/frmAdjustmentDetail.aspx?ct=0&dt=7&td=" + m_Prms["@EndDate"].ToString() + "&rd=" + m_Prms["@StartDate"].ToString());

                break;

            case "Retrieval":

                if (txt != "0.00")
                    Response.Redirect("../../web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + card + "&dt=7&datetype=transDate&td=" + m_Prms["@EndDate"].ToString() + "&rd=" + m_Prms["@StartDate"].ToString());

                break;

            case "Chargeback":

                if (txt != "0.00")
                    Response.Redirect("../../web/SecureReportForms/frmChargebackDetail.aspx?ct=" + card + "&dt=7&datetype=transDate&td=" + m_Prms["@EndDate"].ToString() + "&rd=" + m_Prms["@StartDate"].ToString());

                break;
        }
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;

        if (this.SortOrder == e.SortExpression)
            this.SortDirectionSearch = (SortDirection)ConvertSortDirectionToSql(this.SortDirectionSearch);
        else
            this.SortDirectionSearch = SortDirection.Descending;

        this.SortOrder = e.SortExpression;
        this.BindGrid();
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

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        BindGrid();
    }

    private void BindGrid()
    {
        if (!m_Prms.ContainsKey("@PageSize"))
            m_Prms.Add("@PageSize", this.PageSize);
        else
            m_Prms["@PageSize"] = this.PageSize;

        if (!m_Prms.ContainsKey("@CurrentPage"))
            m_Prms.Add("@CurrentPage", this.CurrentPage);
        else
            m_Prms["@CurrentPage"] = this.CurrentPage;

        if (this.SortOrder == string.Empty)
            this.SortOrder = "BusinessDBAName";

        if (!m_Prms.ContainsKey("@SortOrder"))
            m_Prms.Add("@SortOrder", "BusinessDBAName");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.SortDirectionSearch == SortDirection.Descending ? "0" : "1";

        makeColumnsinVisible(this.InvisibleColumns);
        grd.PageIndex = this.CurrentPage - 1;
        grd.PageSize = this.PageSize;
        //DataTableTotals = DataGridPaging.GetCorporateSummaryTotals(m_Prms);

        grd.DataBind();
        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
        this.RecordCount = DataGridPaging.GetCorporateSummaryPagingRowCount(m_Prms, 0, 0);
        lblRecordCount.Text = RecordCount.ToString();

    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "0";
        grd.Columns.Clear();
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
        cboPageSize.SelectedIndex = 0;
        this.PageSize = 10;
    }

    public void SetDataSource(Hashtable prms)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        this.m_Prms = prms;
        BindGrid();
    }

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {
       

        if (rdExport.SelectedValue.Equals("1"))
        {
            if (CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
            {
                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
                return;
            }


            this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
            this.CurrentPage = 1;
        }
        else
        {
            this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
            this.CurrentPage = grd.PageIndex + 1;
        }

        BindGrid();
        FormHandler.Export2Excel("Corporate Summary.xls", grd);
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        BindGrid();
    }

    private void makeColumnsinVisible(string columns)
    {
        string[] str = new string[grd.Columns.Count];

        str = columns.Trim().Split(',');

        for (int k = 0; k < grd.Columns.Count; k++)
            grd.Columns[k].Visible = true;

        for (int i = 0; i < str.Length; i++)
        {
            int row = str[i] != string.Empty ? Convert.ToInt32(str[i]) : -1;
            if (row >= 0 && grd.Columns.Count > row)
                grd.Columns[row].Visible = false;
        }
    }
}
