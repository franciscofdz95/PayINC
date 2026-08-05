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

using PaymentXP.DataObjects;

public partial class frmTransSearch : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.wdcFromDate.Value = DateTime.Now.AddDays(-1).Date;
            this.wdcToDate.Value = DateTime.Now.AddDays(-1).Date;

        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {       
        Hashtable prms = new Hashtable();

        prms.Add("@MerchantID", UserSessions.CurrentMerchant.AuthPlatformMid);
        prms.Add("@AuthCode", string.IsNullOrEmpty(this.wteAuthCode.Text.Trim()) ? null : this.wteAuthCode.Text.Trim());
        prms.Add("@CardNoLastFour", string.IsNullOrEmpty(this.tbxLastFour.Text.Trim()) ? null : this.tbxLastFour.Text.Trim());
        prms.Add("@TransAmount", string.IsNullOrEmpty(this.wceTransAmount.Text.Trim()) ? null : this.wceTransAmount.Text.Trim());
        prms.Add("@CardTypeList", this.ddlCardType.SelectedValue);
        prms.Add("@TransTypeList", this.ddlTransType.SelectedValue);
        prms.Add("@FromDate", this.wdcFromDate.Value.ToString());
        prms.Add("@ToDate", this.wdcToDate.Value.ToString());

        this.grdSearchResult.DataSource = DataRawDataTransactions.GetTransactions(prms);
        this.grdSearchResult.DataBind();

        if (this.grdSearchResult.Rows.Count > 0)
        {
            this.lblReportType.Text = "Transactions That Match Your Search: " + this.grdSearchResult.Rows.Count + " Record(s)";
        }
        else
        {
            this.lblReportType.Text = "Transactions That Match Your Search: No Record(s) Found";
        }

        pnlResults.Visible = grdSearchResult.Rows.Count > 0;
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

   
    protected void btnExportTrans_Click(object sender, EventArgs e)
    {
        FormHandler.Export2Excel("Transactions from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-") + ".xls",grdSearchResult);
    }
}

