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

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class frmMeritusStatements : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {

            this.LoadStatements();
        }
    }

    public void LoadStatements()
    {

        DataMerchantApp data = DataAccess.DataMerchantAppDao;

        DataSet ds = null;

        Hashtable prms = new Hashtable();

        prms.Add("@ZID", UserSessions.CurrentMerchant.ID);

        ds = data.GetMeritusStatements(prms);

        grdStatements.DataSource = ds;
        grdStatements.DataBind();

    }

    protected void grdStatements_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink link = (HyperLink)e.Row.Cells[2].Controls[0];

            if (link.Text.ToUpper() == "0")
            {
                link.NavigateUrl = string.Empty;
                link.Text = "Not Available";
            }
            else
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string runID = crypto.Encrypt(grdStatements.DataKeys[e.Row.DataItemIndex].Values[0].ToString());
                runID = HttpUtility.UrlEncode(runID);
                //link.NavigateUrl = "~/web/SecureHomeForms/frmMeritusStatement.aspx?RunID=" + grdStatements.DataKeys[e.Row.DataItemIndex].Values[0].ToString();
                link.NavigateUrl = "~/web/SecureReportForms/frmPaysafeStatement.aspx?RunID=" + HttpUtility.UrlEncode(runID);
                link.Text = "View";
            }
        }
    }
    
    
}
