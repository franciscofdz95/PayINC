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

public partial class frmBatchTransactionCC : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        grdCCSales.DataSourceSelectCountMethod = "GetCCTransactionsPagingRowCount";
        grdCCSales.DataSourceSelectMethod = "GetCCTransactionsPaging";
        grdCCSales.AccessPostCredit = FormHandler.getPageAccess("~/frmPostCredit.aspx");
        grdCCSales.AccessPostsale = FormHandler.getPageAccess("~/frmPostSale.aspx");
        grdCCSales.VoidTransaction = FormHandler.getPageAccess("~/frmVoidTransaction.aspx");

        if (!this.IsPostBack)
        {
            string currentMerchant = Request.QueryString["MerchantID"].ToString();

            if (currentMerchant != null)
            {
                if (UserSessions.CurrentMerchant.ID.ToString().Equals(currentMerchant))
                {
                    this.Search(true);
                }
            }
        }
    }

    public override void Search(bool IsOnLoad)
    {
        Hashtable prms = new Hashtable();
        if (Request.QueryString["MerchantID"] != null)
            prms.Add("@MerchantID", Request.QueryString["MerchantID"]);

        if (CommonUtility.Util.if_s(Request.QueryString["PayPalDate"]) != "")
        {
            grdCCSales.GridTitle = "PayPal History";

            prms.Add("@BeginPostedDate", Request.QueryString["PayPalDate"]);
            prms.Add("@EndPostedDate", Request.QueryString["PayPalDate"]);
            prms.Add("@TransTypeList", "410,412,414");
            prms.Add("@StatusID", "0");
            prms.Add("@SettleDateTime", Request.QueryString["PayPalDate"]);

            this.LoadCCSales(prms);
        }
        else
        {
            grdCCSales.GridTitle = "Credit Card History";

            if (!string.IsNullOrEmpty(Request.QueryString["BatchID"]))
            {
                prms.Add("@BatchID", Request.QueryString["BatchID"]);
            }
            prms.Add("@TransTypeList", "310,312,314,326,331");
            this.LoadCCSales(prms);
        }

    }

    private void LoadCCSales(Hashtable prms)
    {
        grdCCSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }
    
    private void FormClear()
    {
        this.SearchParameters = null;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = string.Empty;
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmBatchTransactionCC_PostbackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmBatchTransactionCC_PostbackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString();
            }
        }

        if (!url.Equals(string.Empty))
        {
            Response.Redirect(url);
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        this.Back();
    }
}
