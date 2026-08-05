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
using System.Collections.Generic;
using System.Text.RegularExpressions;

using Infragistics.WebUI.WebDataInput;

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class frmProfile : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Admin;
        this.Master.SetSideMenu = "Merchant Profile";

        if (!this.IsPostBack)
        {
            bool peform = false;

            peform = UserSessions.CurrentUser.IsInternal;

            if (peform == false)
                peform = UserSessions.CurrentUser.IsSuperUser;

            if (peform == false)
                Response.Redirect("~/frmNoAccess.aspx");

            this.LoadMerchant();
            this.CurrentObject = null;
        }
    }

    public void LoadMerchant()
    {
        MerchantApp app = new MerchantApp();
        app = DataAccess.DataMerchantAppDao.GetMerchantApp(UserSessions.CurrentMerchant.MerchantAppUID);

        ListHandler.FillListFromContactType(ddlTitle);

        FormBinding.BindObjectToControls(app, pnlDetails);

        app.ContactList = DataContact.SearchContact(Convert.ToInt32(app.ID), eControlContactType.Merchant);

        Contact c = app.GetPrimaryContact();

        if (c != null)
        {
            ddlTitle.SelectedValue = Convert.ToString((int)c.ContactType);

            if (c.PhoneList != null)
            {
                foreach (Phone p in c.PhoneList)
                {
                    if (p.PhoneType == PhoneTypes.Fax)
                    {
                        tbFax.Text = p.PhoneNumberFormatted;
                        break;
                    }
                }
            }

            Phone pTemp = null;

            pTemp = c.GetFirstPhone(PhoneTypes.Fax);
            if (pTemp != null)
            {
                tbFax.Text = pTemp.PhoneNumberFormatted;
            }

            // attemp to put a non fax phone for the business. work, cell, home... in that priority.
            pTemp = c.GetFirstPhone(PhoneTypes.Work);
            if (pTemp != null)
            {
                BusinessPhone.Text = pTemp.PhoneNumberFormatted;
            }
            else
            {
                pTemp = c.GetFirstPhone(PhoneTypes.Cell);

                if (pTemp != null)
                {
                    BusinessPhone.Text = pTemp.PhoneNumberFormatted;
                }
                else
                {
                    pTemp = c.GetFirstPhone(PhoneTypes.Home);

                    if (pTemp != null)
                    {
                        BusinessPhone.Text = pTemp.PhoneNumberFormatted;
                    }
                }
            }



        }

    }

    public override void FormShow(string ID)
    {
    }

    public override void FormClear()
    {
    }

    public override bool FormSave()
    {
        return true;
    }

    public override bool FormDataCheck()
    {
        return Page.IsValid;
    }

    public override bool FormDelete()
    {
        return true;
    }

    public override void ToggleButtons()
    {

    }

    public override void FormNew()
    {

    }

    public override void FormCancel()
    {
    }

}
