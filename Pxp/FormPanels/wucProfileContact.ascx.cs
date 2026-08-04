using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels
{
    public partial class wucProfileContact : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                LoadMerchantContacts();

                this.ddlName.Enabled = true;
            }
        }

        protected void ddlName_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            this.ShowContact(ddl.SelectedValue);
        }

        private void LoadMerchantContacts()
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            List<Contact> contacts = this.GetVSContactFromDB(prms);

            if (contacts != null && contacts.Count > 0)
            {
                foreach (Contact c in contacts)
                {
                    if (c.IsActive)
                    {
                        if (c.IsPrimary)
                        {
                            ListItem li = new ListItem("Primary: " + c.GetFullName(), c.ContactID.ToString(), true);
                            ddlName.Items.Add(li);

                            this.PopulateContactInfo(c);
                        }
                        else
                        {
                            ddlName.Items.Add(new ListItem(c.GetFullName(), c.ContactID.ToString()));
                        }
                    }
                }
            }
        }

        private void ShowContact(string ID)
        {
            int contact_id;

            if (int.TryParse(ID, out contact_id))
            {
                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
                prms.Add("@ContactID", contact_id);

                List<Contact> contacts = this.GetVSContactFromDB(prms);

                if (contacts.Count == 1)
                    this.PopulateContactInfo(contacts[0]);
            }
        }



        private List<Contact> GetVSContactFromDB(Hashtable prms)
        {
            

            return DataContact.SearchContact(prms, eControlContactType.Merchant);
        }

        private void PopulateContactInfo(Contact contact)
        {
            if (contact != null)
            {
                this.ResetContactInfo();

                this.BusinessContactTitle.Text = CommonUtility.Util.GetEnumDescription(contact.ContactType);

                if (contact.EmailAddressList != null)
                {
                    string[] emails = new string[contact.EmailAddressList.Count];

                    for (int i = 0; i < contact.EmailAddressList.Count; i++)
                        emails[i] = contact.EmailAddressList[i].Address;

                    this.BusinessEmailAddress.Text = string.Join(";", emails);
                }

                if (contact.PhoneList != null)
                {
                    StringBuilder sb = new StringBuilder();

                    foreach (Phone phone in contact.PhoneList)
                    {
                        switch (phone.PhoneType)
                        {
                            case PhoneTypes.Fax:
                                this.BusinessFax.Text = phone.PhoneNumberFormatted;
                                break;

                            case PhoneTypes.Work:
                                sb.AppendFormat("Work: {0}", phone.PhoneNumberFormatted).AppendLine();
                                //this.BusinessPhone.Text = phone.PhoneNumberFormatted;
                                break;
                            case PhoneTypes.Home:
                                sb.AppendFormat("Home: {0}", phone.PhoneNumberFormatted).AppendLine();
                                break;

                            case PhoneTypes.Cell:
                                sb.AppendFormat("Cell: {0}", phone.PhoneNumberFormatted).AppendLine();
                                break;

                        }
                    }

                    this.BusinessPhone.Text = sb.ToString();
                }
            }
        }

        private void ResetContactInfo()
        {
            this.BusinessContactTitle.Text = "";
            this.BusinessEmailAddress.Text = "";
            this.BusinessPhone.Text = "";
            this.BusinessFax.Text = "";
        }
    }
}