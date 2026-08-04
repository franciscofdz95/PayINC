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
using PaymentXP.Facade;
using System.Collections.Generic;

public partial class wucAddEditInventoryItems : System.Web.UI.UserControl
{
    public delegate void ButtonClickHandler(object sender, EventArgs e);
    public event ButtonClickHandler ButtonClick;

    public string Item_ID
    {
        get
        {
            if (ViewState["ItemID"] == null)
                return string.Empty;
            else
                return ViewState["ItemID"].ToString();
        }
        set { ViewState["ItemID"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["x"] != null)
                Session["ItemUID"] = null;
            if (Session["ItemUID"] != null)
                BindValues(Session["ItemUID"].ToString());
            else
                Session["ItemID"] = null;
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        InvoiceItem item = new InvoiceItem();
        Hashtable prms = new Hashtable();
        DataMerchantApp data = new DataMerchantApp();

        bool save = false;
        if (Name.Text == string.Empty || UnitCost.Text == string.Empty)
            FormHandler.DisplayMessage(Page.ClientScript, "Please enter name and unit cost.");
        else
        {
            if (Session["ItemUID"] != null || Session["ItemID"] == null)
            {
                FormBinding.BindControlsToObject(item, pnlItems);

                if (Name.Text != string.Empty && UserSessions.CurrentMerchant != null)
                {
                    item.MerchantID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);
                    if (ItemID.Text.Trim() == string.Empty)
                    {
                        data.InsertInvoiceInventory(item);
                        ItemID.Text = item.ItemID.ToString();
                        if (item.ItemID != -1)
                            save = true;
                    }
                    else
                        if (data.UpdateInvoiceInventory(item))
                            save = true;
                }
                if (save)
                {
                    Item_ID = item.ItemID.ToString();
                    FormHandler.DisplayMessage(Page.ClientScript, "Your item has been saved to your inventory.");
                    if (this.ButtonClick != null)
                    {
                        this.ButtonClick(sender, e);
                    }

                }
                else
                    FormHandler.DisplayMessage(Page.ClientScript, "Failed to save the item.");
                Session["ItemUID"] = null; Session["ItemID"] = Item_ID;
            }
        }
        clearAll();
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        clearAll();
        BindValues("");
    }

    private void clearAll()
    {
        FormHandler.ClearAllControls(pnlItems);
        ItemID.Text = "";
    }

    private void BindValues(string ItemUID)
    {
        Hashtable prms = new Hashtable();
        DataMerchantApp data = new DataMerchantApp();
        InvoiceItem item = new InvoiceItem();

        if (ItemUID != string.Empty)
            prms.Add("@UID", ItemUID);
        else if (Item_ID != string.Empty)
            prms.Add("@ItemID", Item_ID);
        if (prms.Count > 0)
        {
            IList<InvoiceItem> items = data.GetInvoiceItems(prms);
            if (items.Count > 0)
                item = items[0];
            Item_ID = item.ItemID.ToString();
            Session["ItemID"] = Item_ID;
            FormBinding.BindObjectToControls(item, pnlItems);
        }
    }
}
