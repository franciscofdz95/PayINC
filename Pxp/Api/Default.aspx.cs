using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pxp.Api
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //this.Master.DefaultMenuVisible = false;
            //PXP-7686:Url changes by Sanidhya kumar
            this.meritusJS.NavigateUrl = ConfigurationManager.AppSettings["MeritusJsUrl"];
            this.paysafePXPjs.NavigateUrl = ConfigurationManager.AppSettings["PaysafePXPJsUrl"];
        }
    }
}