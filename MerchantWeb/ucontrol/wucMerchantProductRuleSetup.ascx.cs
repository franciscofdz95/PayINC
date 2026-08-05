using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MerchantWeb.ucontrol
{
    public partial class wucMerchantProductRuleSetup : System.Web.UI.UserControl
    {
        public event EventHandler SendChangesRulesClick;
        protected void Page_Load(object sender, EventArgs e)
        {
            SendChangesRules.Visible = false;
        }

        protected void SendChangesRules_Click(object sender, EventArgs e)
        {
            if (SendChangesRulesClick != null)
            {
                SendChangesRulesClick(this, EventArgs.Empty);
            }
        }
    }
}