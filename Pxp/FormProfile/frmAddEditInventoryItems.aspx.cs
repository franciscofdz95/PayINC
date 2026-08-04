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

public partial class AddEditInventoryItems : frmBaseSearch
{
    override protected void OnInit(EventArgs e)
    {
        pnlInventory.ButtonClick += new wucAddEditInventoryItems.ButtonClickHandler(pnlInventory_ButtonClick);
        base.OnInit(e);
    }

    void pnlInventory_ButtonClick(object sender, EventArgs e)
    {
        pnlInventory1.SetDataSource(new Hashtable(), 10);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //((HyperLink)this.Master.FindControl("lnkInventory")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.IXP_ManageInvoice);
    }
}
