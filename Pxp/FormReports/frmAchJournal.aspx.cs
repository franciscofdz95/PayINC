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
using System.Globalization;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
public partial class frmAchJournal : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //((HyperLink)this.Master.FindControl("lnkACHJournal")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.R_ACHJournal );
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            LookupHandler.LoadRefcodes(RefCode, true);
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            this.Search(true);
        }
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp;

        //Populate search fields
        if (IsOnLoad && this.SearchParameters != null)
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);
        }

        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);

            if (Description.Text.Trim() != string.Empty)
                prms.Add("@Description", Description.Text);

            if (RefCode.SelectedIndex > 0)
                prms.Add("@RefCode", RefCode.SelectedItem.Value);

            if (Amount.Text.Trim() != string.Empty)
                prms.Add("@Amount", Amount.Text);

            AchTransactionFacade facade = new AchTransactionFacade();
            DataSet ds = facade.GetAchJournals(UserSessions.CurrentMerchant.AchID, prms);

            DataView dv = ds.Tables[0].DefaultView;
            dv.Sort = this.SortOrder;

            //Bind grid
            grd2.DataSource = dv;
            grd2.DataBind();

            //Select the fist row if row count is > 0
            if (grd2.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Record(s) Found: " + dv.Table.Rows.Count.ToString();
            }
            else
            {
                lblRecordCount.Text = "Total Record(s) Found: 0";
            }
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateForm())
        {
            this.SearchParameters = new SearchParameter();
            this.Search(false);
        }
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        grd2.DataSource = null;
        grd2.DataBind();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void grd2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string amount = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount")).ToString("###,###0.00");
            string journalid = DataBinder.Eval(e.Row.DataItem, "JournalID").ToString();
            string refid = DataBinder.Eval(e.Row.DataItem, "Ref ID").ToString();

            HyperLink lnk = (HyperLink)e.Row.FindControl("lnkAmount");
            lnk.Text = amount;

            string desc = string.Empty;
            string url = string.Empty;
            string refcode = DataBinder.Eval(e.Row.DataItem, "Ref code").ToString();

            switch (refcode)
            {
                case "R":
                    Session["frmAchReturns_PostbackURL"] = "~/FormReports/frmAchJournal.aspx";
                    desc = "Return Total: " + amount;
                    url = "frmAchReturns.aspx";
                    url += "?JournalID=" + journalid;
                    url += "&Desc=" + Server.UrlEncode(desc);
                    url += "&PostBackURL=~/FormReports/frmAchJournal.aspx";

                    lnk.NavigateUrl = url;
                    break;

                case "B":
                    Session["frmBatchTransaction_PostbackURL"] = "~/FormReports/frmAchJournal.aspx";
                    desc = "Batch Total: " + amount;
                    url = "frmBatchTransaction.aspx";
                    url += "?BatchID=" + refid;
                    url += "&Desc=" + Server.UrlEncode(desc);
                    url += "&PostBackURL=~/FormReports/frmAchJournal.aspx";

                    lnk.NavigateUrl = url;
                    break;

                case "X":
                    Session["frmBatchTransaction_PostbackURL"] = "~/FormReports/frmAchJournal.aspx";
                    desc = "Batch Total: " + amount;
                    url = "frmBatchTransaction.aspx";
                    url += "?JournalID=" + journalid;
                    url += "&Desc=" + Server.UrlEncode(desc);
                    url += "&PostBackURL=~/FormReports/frmAchJournal.aspx";

                    lnk.NavigateUrl = url;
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
        FormHandler.Export2Excel("ACH Journal.xls", grd2);
    }

    protected void btnExportPDF_Click(object sender, EventArgs e)
    {
        FormHandler.ExportToPDF(grd2, true, "ACH Journal");
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        grd2.PageSize = int.Parse(cboPageSize.SelectedItem.Value);
        this.Search(false);
    }

    protected void grd2_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd2.PageIndex = e.NewPageIndex;
        this.Search(false);
    }
    protected bool ValidateForm()
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.DateRangeValidator.IsValid = false;
            this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
            return false;
        }
        return true;
    }
}
