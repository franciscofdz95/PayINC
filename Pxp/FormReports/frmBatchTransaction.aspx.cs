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

public partial class frmBatchTransaction : frmBaseSearch
{
    string currentZID = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        currentZID = UserSessions.CurrentMerchant.ID;
        grdACHSales.GridTitle = "ACH History";

        grdACHSales.DataSourceSelectCountMethod = "GetACHTransactionsPagingRowCount";
        grdACHSales.DataSourceSelectMethod = "GetACHTransactionsPaging";
        grdACHSales.AccessPostCredit = FormHandler.getPageAccess("~/frmPostCredit.aspx");
        grdACHSales.VoidTransaction = FormHandler.getPageAccess("~/frmVoidTransaction.aspx");
        grdACHSales.AccessPostsale = FormHandler.getPageAccess("~/frmPostSale.aspx");

        if (!this.IsPostBack)
        {
            this.Search(true);
        }
    }

    public override void Search(bool IsOnLoad)
    {
        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();

        if (Request.QueryString["BatchID"] != null)
            prms.Add("@BatchID", Request.QueryString["BatchID"]);

        if (Request.QueryString["JournalID"] != null)
            prms.Add("@JournalID", Request.QueryString["JournalID"]);

        prms.Add("@MerchantID", currentZID);
        prms.Add("@TransTypeList", "22,32,27,37,28,38");

        this.LoadSales(prms);
    }

    private void LoadSales(Hashtable prms)
    {
        grdACHSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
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

            if (Session["frmBatchTransaction_PostbackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmBatchTransaction_PostbackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString();
            }
        }

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        this.Back();
    }
}
