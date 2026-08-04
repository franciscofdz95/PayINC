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

public partial class frmInventory : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //((HyperLink)this.Master.FindControl("lnkManageInventory")).CssClass = "active"; 

        MasterPageTransactions myMasterObj = (MasterPageTransactions)this.Master;
        myMasterObj.SetActiveMenu(WebEnums.eMenu.IXP_ManageInventory);
    }
}
