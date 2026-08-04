using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;


using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class FormHome_frmAlerts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((HyperLink)Master.FindControl("lnkAlerts")).CssClass = "active";

        if (!this.IsPostBack)
        {
            MeritusAlert alert = null;

            if (Request["AlertUID"] != null)
            {
                Hashtable prms = new Hashtable();
                prms.Add("@UID", Request["AlertUID"].ToString());
                prms.Add("@PortalUID", UserSessions.PortalUID);
                if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
                {
                    prms.Add("@ExcludePrivateLabels", 1);
                }
                IList<MeritusAlert> list = DataCCBatchDeposits.GetAlerts(prms);

                if (list.Count > 0)
                    alert = list[0];
            }
            else
            {
                if (UserSessions.MeritusAlerts != null && UserSessions.MeritusAlerts.Count > 0)
                {
                    alert = UserSessions.MeritusAlerts[0];
                }
            }

            if (alert != null)
            {
                lblHTML.Text = alert.HTMLContent;
                lblTitle.Text = alert.Subject;
            }

            if (Request["Redirect"] != null)
                btnContinue.Visible = true;
        }
    }
    
    protected void btnContinue_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormHome/frmDesktop.aspx");
    }
}
