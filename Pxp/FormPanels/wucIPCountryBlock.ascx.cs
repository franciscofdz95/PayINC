using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class wucIPCountryBlock : System.Web.UI.UserControl
{

    public int StatusID
    {
        get
        {
            if (ViewState["StatusID"] == null)
                return 19; //statusid can be 19 or 33
            else
                return Convert.ToInt32(ViewState["StatusID"]);
        }
        set { ViewState["StatusID"] = value; }

    } 
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void FormShow()
    {
        this.LoadIPBlockCountries();
        this.LoadIPAvailableCountries();
    }

    private void LoadIPBlockCountries()
    {
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@EnabledIP", 1);
        SqlDataReader dr = DataAccess.DataRiskDao.GetMerchantCountryBlock(prms);

        lstCountryIPBlocked.Items.Clear();
        while (dr.Read())
        {
            ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
            lstCountryIPBlocked.Items.Add(item);
        }

        dr.Close();

    }
    private void LoadIPAvailableCountries()
    {
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@EnabledIP", 0);
        SqlDataReader dr = DataAccess.DataRiskDao.GetMerchantCountryBlock(prms);

        lstCountryIP.Items.Clear();
        while (dr.Read())
        {
            ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
            lstCountryIP.Items.Add(item);
        }

        dr.Close();

    }

    protected void lnkSelectAll_Click(object sender, EventArgs e)
    {
        foreach (ListItem item in lstCountryIP.Items)
        {
            item.Selected = true;
        }
    }
    protected void lnkUnselectAll_Click(object sender, EventArgs e)
    {

        foreach (ListItem item in lstCountryIP.Items)
        {
            item.Selected = false;
        }

    }

    public bool UpdateIPCountry(ListItem item, bool Enabled)
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;

            data.UpdateMerchantIPCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, Enabled, UserSessions.CurrentUser.UserName,this.StatusID);
            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public bool UpdateIPCountries()
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;

            foreach (ListItem item in lstCountryIP.Items)
            {
                data.UpdateMerchantIPCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, false, UserSessions.CurrentUser.UserName, this.StatusID);
            }

            foreach (ListItem item in lstCountryIPBlocked.Items)
            {
                data.UpdateMerchantIPCountries(Convert.ToInt32(UserSessions.CurrentMerchant.ID), item.Value, true, UserSessions.CurrentUser.UserName, this.StatusID);
            }
            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        int cnt = lstCountryIP.Items.Count - 1;
        for (int i = cnt; i >= 0; i--)
        {
            if (lstCountryIP.Items[i].Selected)
            {
                UpdateIPCountry(lstCountryIP.Items[i], true);
                lstCountryIPBlocked.Items.Add(lstCountryIP.Items[i]);
                lstCountryIP.Items.RemoveAt(i);
            }
        }


    }
    protected void btnAddAll_Click(object sender, EventArgs e)
    {
        int cnt = lstCountryIP.Items.Count - 1;
        for (int i = cnt; i >= 0; i--)
        {
            UpdateIPCountry(lstCountryIP.Items[i], true);
            lstCountryIPBlocked.Items.Add(lstCountryIP.Items[i]);
            lstCountryIP.Items.RemoveAt(i);
        }
    }

    protected void btnRemove_Click(object sender, EventArgs e)
    {
        int cnt = lstCountryIPBlocked.Items.Count - 1;
        for (int i = cnt; i >= 0; i--)
        {
            if (lstCountryIPBlocked.Items[i].Selected)
            {
                UpdateIPCountry(lstCountryIPBlocked.Items[i], false);
                lstCountryIP.Items.Add(lstCountryIPBlocked.Items[i]);
                lstCountryIPBlocked.Items.RemoveAt(i);
            }
        }
    }
    protected void btnRemoveAll_Click(object sender, EventArgs e)
    {
        int cnt = lstCountryIPBlocked.Items.Count - 1;
        for (int i = cnt; i >= 0; i--)
        {
            UpdateIPCountry(lstCountryIPBlocked.Items[i], false);
            lstCountryIP.Items.Add(lstCountryIPBlocked.Items[i]);
            lstCountryIPBlocked.Items.RemoveAt(i);
        }
    }
}
