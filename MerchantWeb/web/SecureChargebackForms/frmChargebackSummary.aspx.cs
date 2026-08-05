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
using PaymentXP.DataObjects;

public partial class web_SecureChargebackForms_frmChargebackSummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.always_init();

        if (!Page.IsPostBack)
        {
            this.initialize();
        }
    }

    protected void initialize()
    {
     //   this.LoadSummary();
    }

    protected void always_init()
    {

    }

    protected void LoadSummary()
    {
        Hashtable prms = new Hashtable();
        
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);

        if( wdcFromDate.Value.ToString() != null ) {
        prms.Add("@StartDate", wdcFromDate.Value.ToString());
        }

        if(  wdcToDate.Value.ToString() != null ) {
        prms.Add("@EndDate", wdcToDate.Value.ToString());
        }

        
        ObjectDataSource1.FilterParameters.Clear();
        foreach (string prm in prms.Keys)
        {
            if (prms[prm] == null)
                ObjectDataSource1.FilterParameters.Add(prm, null);
            else
                ObjectDataSource1.FilterParameters.Add(prm, prms[prm].ToString());
        }



        
        this.GridView1.DataSource = DataCBCase.SearchCBSummary(prms );
        this.GridView1.DataBind();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        this.LoadSummary();
    }
}
