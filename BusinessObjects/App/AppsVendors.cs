using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AppsVendors
    {
        string uid;
        public string UID
        {
            get { return uid; }
            set { uid = value; }
        }

        int tradereferenceid;
        public int TradeReferenceID
        {
            get { return tradereferenceid; }
            set { tradereferenceid = value; }
        }

        string appsuid;
        public string AppsUID
        {
            get { return appsuid; }
            set { appsuid = value; }
        }

        string vendorname;
        public string VendorName
        {
            get { return vendorname; }
            set { vendorname = value; }
        }

        string contactname;
        public string ContactName
        {
            get { return contactname; }
            set { contactname = value; }
        }

        string address;
        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        string phonenumber;
        public string PhoneNumber
        {
            get { return phonenumber; }
            set { phonenumber = value; }
        }

        int position;
        public int Position
        {
            get { return position; }
            set { position = value; }
        }

        string usercreated;
        public string UserCreated
        {
            get { return usercreated; }
            set { usercreated = value; }
        }

        string userupdated;
        public string UserUpdated
        {
            get { return userupdated; }
            set { userupdated = value; }
        }

    }
}
