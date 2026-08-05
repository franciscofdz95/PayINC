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

public partial class web_SecureChargebackForms_frmCBReportCurrent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Hashtable prmsV = new Hashtable();
            prmsV.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
            prmsV.Add("@CardTypeID", 1); // 1 for visa
            WucCBCurrentVisa.SetDataSource(prmsV);

            Hashtable prmsM = new Hashtable();
            prmsM.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
            prmsM.Add("@CardTypeID", 2); // 2 for MC
            WucCBCurrentMC.SetDataSource(prmsM);

            Hashtable prmsD = new Hashtable();
            prmsD.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
            prmsD.Add("@CardTypeID", 4); // 4 for D
            WucCBCurrentDiscover.SetDataSource(prmsD);
        }
    }
}
