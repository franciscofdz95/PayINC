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

public partial class frmAchReturns : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        grdACHSales.GridTitle = "ACH Returned Sales History";
        grdACHCredit.GridTitle = "ACH Returned Credits Return History";

        if (!this.IsPostBack)
        {
            lblMessage.Text = Request.QueryString["Desc"].ToString();
            this.Search(true);
        }
    }

    public override void Search(bool IsOnLoad)
    {
        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();

        prms.Add("@JournalID", Request.QueryString["JournalID"]);
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        //prms.Add("@BeginPostedDate", Request.QueryString["FromDate"]);
        //prms.Add("@EndPostedDate", Request.QueryString["ToDate"]);
        //if (prms.ContainsKey("@BeginPostedDate") && prms.ContainsKey("@EndPostedDate"))
        //    prms.Add("@AchId", UserSessions.CurrentMerchant.AchID);

        prms.Add("@TransTypeList", "26,36");

        this.LoadSales(prms);
        this.LoadCredits(prms);
    }

    private void LoadSales(Hashtable prms)
    {
        grdACHSales.SetDataSource(prms, Convert.ToInt32(10));

        //Hashtable prms2 = (Hashtable)prms.Clone();
        //prms2["@TransTypeList"] = "22,32";
        //grdACHCredit.SetDataSource(prms2, Convert.ToInt32(10));
    }

    private void LoadCredits(Hashtable prms)
    {
        Hashtable prms2 = (Hashtable)prms.Clone();
        prms2["@TransTypeList"] = "21,31";
        grdACHCredit.SetDataSource(prms2, Convert.ToInt32(10));
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    private void DoVoid(string tranid)
    {
        try
        {
            AchTransactionFacade facade = new AchTransactionFacade();
            facade.VoidTransaction(Convert.ToInt64(tranid));
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FormClear()
    {
        this.SearchParameters = null;
        grdACHSales.ClearGrid();
        grdACHCredit.ClearGrid();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        this.Back();
    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = "~/FormReports/frmStatement.aspx";
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmAchReturns_PostBackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmAchReturns_PostBackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString();
            }
        }

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }
}
