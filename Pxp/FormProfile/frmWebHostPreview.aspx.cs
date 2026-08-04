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
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class FormProfile_frmWebHostPreview : System.Web.UI.Page
{
	protected void Page_Load(object sender, EventArgs e)
	{
		phStyle.Controls.Add(new LiteralControl(Session["Styling"].ToString()));

        //get your preview logo here
        Hashtable prms = new Hashtable();
        prms.Add("@ForeignUID", UserSessions.CurrentMerchant.MerchantAppUID);

        MPSLogo merchantlogo = DataMPSLogo.Instance.GetLogo(prms);

        if (merchantlogo.ForeignID == -1)
        {
            //no logo, display default pxp logo
            this.imgLogo.ImageUrl = "~/images/logodarkblue.gif";
        }
        else
        {
            this.imgLogo.ImageUrl = "data:image/jpg;base64," + Convert.ToBase64String(merchantlogo.LogoContent);
        }
	}
}
