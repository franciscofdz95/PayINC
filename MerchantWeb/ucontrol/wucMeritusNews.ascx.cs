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

public partial class wucMeritusNews : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.LoadNews();

        }
    }

    public void LoadNews()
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

        IList<MeritusNews> list = DataMeritusNews.GetInstance().GetMeritusNews_Paging(prms);

        lstNews.Items.Clear();

        foreach (MeritusNews item in list)
        {
            string url = "#";

            if (item.HTMLContent.Trim() != string.Empty)
                url = item.URL + "?NewsUID=" + item.UID;

            lstNews.Items.Add(new ListItem(item.Subject, url));
        }

        if (lstNews.Items.Count == 0)
            lblNoNews.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;No News";
    }
}
