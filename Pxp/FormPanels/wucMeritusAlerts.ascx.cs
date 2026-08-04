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
    private int _OnlyShowLast = 9999;

    public int OnlyShowLast
    {
        get { return this._OnlyShowLast; }
        set { this._OnlyShowLast = value; }
    }


    public string CssClass
    {
        get { return lstAlerts.CssClass; }
        set { lstAlerts.CssClass = value; }
    }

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
        prms.Add("@PageSize", this._OnlyShowLast);
        prms.Add("@SortOrder", "AlertDate");
        prms.Add("@CurrentPage", 1);
        prms.Add("@SortDirection", 1);
        prms.Add("@OnlyShowActive", 1);


        IList<MeritusAlert> list = DataMeritusAlerts.GetInstance().GetMeritusAlerts_Paging(prms);

        lstAlerts.Items.Clear();
        lstAlerts.Visible = false;
        lblNoAlerts.Visible = false;

        if (list != null && list.Count > 0)
        {
            lstAlerts.Visible = true;

            foreach (MeritusAlert item in list)
            {
                string url = "#";

                if (item.HTMLContent.Trim() != string.Empty)
                    url = "~/FormHome/frmAlerts.aspx?AlertUID=" + item.UID;

                lstAlerts.Items.Add(new ListItem(item.Subject, url));
            }
        }
        else
        {
            lblNoAlerts.Visible = true;
        }
    }
}
