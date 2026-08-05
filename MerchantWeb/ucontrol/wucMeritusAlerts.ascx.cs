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

public partial class wucMeritusAlerts : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.LoadAlerts();

        }
    }

    public void LoadAlerts()
    {
        Hashtable prms = new Hashtable();

        prms.Add("@PortalUID", UserSessions.PortalUID);

        prms.Add("@PageSize", 3);
        prms.Add("@CurrentPage", 1);
        prms.Add("@SortOrder", null);
        prms.Add("@SortDirection", 1);
        prms.Add("@OnlyShowActive", true);

        if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
        {
            // we are using a private label
            prms.Add("@ExcludePrivateLabels", 1);
        }

        IList<MeritusAlert> list = DataMeritusAlerts.GetInstance().GetMeritusAlerts_Paging(prms);

        lstAlerts.Items.Clear();

        foreach (MeritusAlert item in list)
        {
            string url = "#";

            if (item.HTMLContent.Trim() != string.Empty)
                url = item.URL + "?AlertUID=" + item.UID;

            lstAlerts.Items.Add(new ListItem(item.Subject, url));
        }

        if (lstAlerts.Items.Count == 0)
            lblNoAlerts.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;No Alerts";
    }
}
