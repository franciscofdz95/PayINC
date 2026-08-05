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


public partial class frmAlerts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        this.Master.SetTopMenu = Enums.eTopMenu.Alerts;

        if (!this.IsPostBack)
        {
            IList<MeritusAlert> list = LoadAlerts();
            string UID = string.Empty;
            MeritusAlert alert = null;//new MeritusAlert();

            if (Request["AlertUID"] != null)
                UID = Request["AlertUID"].ToString();

            if (list.Count > 0)
            {
                if (UID.Equals(string.Empty))
                    alert = list[0];
                else
                    foreach (MeritusAlert ma in list)
                        if (ma.UID.Equals(UID))
                        {
                            alert = new MeritusAlert();
                            alert = ma;
                        }

                if (alert == null)
                    alert = list[0];

                lblHTML.Text = alert.HTMLContent;
                lblTitle.Text = alert.Subject;

                int index = lstAlerts.Items.IndexOf(lstAlerts.Items.FindByText(alert.Subject));
                if (index >= 0)
                    lstAlerts.Items[index].Attributes.Add("class", "active");
            }
        }
    }

    public IList<MeritusAlert> LoadAlerts()
    {
        Hashtable prms = new Hashtable();
        prms.Add("@PortalUID", UserSessions.PortalUID);

        if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
        {
            // we are using a private label
            prms.Add("@ExcludePrivateLabels", 1);
        }

        IList<MeritusAlert> list = DataCCBatchDeposits.GetAlerts(prms);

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

        return list;
    }

}
