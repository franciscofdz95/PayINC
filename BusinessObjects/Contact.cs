using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace PaymentXP.BusinessObjects
{
    public enum eControlContactType : int
    {
        Merchant = 1,
        Agent = 2,
        Lead = 3
    }


    public enum ContactType : int
    {
        [Description("Owner")]
        Owner = 1,
        [Description("President")]
        President = 2,
        [Description("V. President")]
        V_President = 3,
        [Description("Principal")]
        Principal = 4,
        [Description("CEO")]
        CEO = 5,
        [Description("CFO")]
        CFO = 6,
        [Description("Controller")]
        Controller = 7,
        [Description("Treasurer")]
        Treasurer = 8,
        [Description("Partner")]
        Partner = 9,
        [Description("Manager")]
        Manager = 10,
        [Description("Member")]
        Member = 11,
        [Description("Other")]
        Other = 12,
        [Description("Sales Partner")]
        Sales_Partner = 13,
        [Description("Technical Contact")] //added Technical Contact on 2/4/2013 
        Technical_Contact = 14,
        [Description("Customer Service")] //added Customer Service on 10/3/2013 
        Customer_Service = 15,
        [Description("Chargeback Analyst")]
        Chargeback_Analyst = 16,
        [Description("Director")]
        Director = 17,
        [Description("Shareholder")]
        Shareholder = 18,

    }

    //PXP-2867 Rohit Thakur
    //PXP-6658 Bug Fix
    //PXP-4987 default change 0 to -1
    public enum ContactAccessLevel : int
    {
        [Description("")]
        Default = -1,
        [Description("All Access")]
        All_Access = 1,
        [Description("Information Only Access")]
        Information_Only_Access = 2
    }

    [Serializable]
    public class Contact : Base, ICloneable
    {

        public Contact() { }

        private int contactID = int.MinValue;
        public int ContactID
        {
            get
            {
                return contactID;
            }
            set
            {
                contactID = value;
            }
        }

        private ContactType contactType;

        public ContactType ContactType
        {
            get
            {
                return contactType;
            }
            set
            {
                contactType = value;
            }
        }

        private bool isPrimary = false;
        public bool IsPrimary
        {
            get
            {
                return isPrimary;
            }
            set
            {
                isPrimary = value;
            }
        }

        private bool isActive = true;
        public bool IsActive
        {
            get
            {
                return isActive;
            }
            set
            {
                isActive = value;
            }
        }

        private string firstName = string.Empty;
        public string FirstName
        {
            get
            {
                return firstName;
            }
            set
            {
                firstName = value;
            }
        }

        private string middleName = string.Empty;
        public string MiddleName
        {
            get
            {
                return middleName;
            }
            set
            {
                middleName = value;
            }
        }

        private string lastName = string.Empty;
        public string LastName
        {
            get
            {
                return lastName;
            }
            set
            {
                lastName = value;
            }
        }

        private List<EmailAddress> emailAddressList = null;
        public List<EmailAddress> EmailAddressList
        {
            get
            {
                return emailAddressList;
            }
            set
            {
                emailAddressList = value;
            }
        }

        private List<Phone> phoneList = null;
        public List<Phone> PhoneList
        {
            get
            {
                return phoneList;
            }
            set
            {
                phoneList = value;
            }
        }

        #region Facade Properties
        /// <summary>
        /// Facade Property - get is used to access the internal list's first email, set adds an email to the list
        /// </summary>
        public string EmailAddress
        {
            get
            {
                EmailAddress ea = GetFirstEmail();
                if (ea != null)
                {
                    return ea.Address;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if (this.emailAddressList == null) { this.emailAddressList = new List<EmailAddress>(); }
                this.emailAddressList.Add(new EmailAddress()
                {
                    Address = value,
                    Type = EmailAddressTypes.To //default
                });
            }
        }
        #endregion

        #region Helper Methods

        public string GetFullName()
        {
            string raw = string.Format("{0} {1} {2}", this.FirstName, this.MiddleName, this.LastName);

            // collapses all extra white space into 1 white space
            return Regex.Replace(raw, @"\s+", " ");
        }

        public string GetEmailList()
        {
            StringBuilder sb = new StringBuilder();

            if (this.EmailAddressList != null && this.EmailAddressList.Count > 0)
            {
                int max_count = this.EmailAddressList.Count;

                for (int i = 0; i < max_count; i++)
                {
                    sb.Append(this.emailAddressList[i].Address);

                    if (i < max_count - 1)
                    {
                        sb.Append(", ");
                    }
                }
            }
            return sb.ToString();
        }

        public string GetPhoneList()
        {
            StringBuilder sb = new StringBuilder();

            if (this.PhoneList != null && this.PhoneList.Count > 0)
            {
                int max_count = this.PhoneList.Count;

                for (int i = 0; i < max_count; i++)
                {
                    sb.Append(String.Format("{0} ({1}) {2} {3}", this.PhoneList[i].PhoneNumberFormatted, this.PhoneList[i].PhoneType.ToString(), this.PhoneList[i].PhoneCountryCode.ToString(), this.PhoneList[i].PhoneExt.ToString()));

                    if (i < max_count - 1)
                    {
                        sb.Append(", ");
                    }
                }
            }
            return sb.ToString();
        }

        #endregion

        #region ICloneable Members

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Contact Clone()
        {
            this.ContactClone = (Contact)this.MemberwiseClone();
            return this.ContactClone;
        }

        public Contact ContactClone = null;


        #endregion

        public string GetDifferences()
        {

            if (this.ContactClone == null)
            {
                // quit if not cloned.
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();

            sb.Append(CommonUtility.Util.LogIfDifferent("FirstName", this.ContactClone.FirstName, this.FirstName));
            sb.Append(CommonUtility.Util.LogIfDifferent("LastName", this.ContactClone.LastName, this.LastName));
            sb.Append(CommonUtility.Util.LogIfDifferent("MiddleName", this.ContactClone.MiddleName, this.MiddleName));
            sb.Append(CommonUtility.Util.LogIfDifferent("IsActive", this.ContactClone.IsActive.ToString(), this.IsActive.ToString()));
            sb.Append(CommonUtility.Util.LogIfDifferent("IsPrimary", this.ContactClone.IsPrimary.ToString(), this.IsPrimary.ToString()));
            sb.Append(CommonUtility.Util.LogIfDifferent("ContactTypeID", this.ContactClone.ContactType.ToString(), this.ContactType.ToString()));
            sb.Append(CommonUtility.Util.LogIfDifferent("EmailAddressList", this.ContactClone.GetEmailList(), this.GetEmailList()));
            sb.Append(CommonUtility.Util.LogIfDifferent("PhoneList", this.ContactClone.GetPhoneList(), this.GetPhoneList()));

            return sb.ToString();
        }

        public override string ToString()
        {
            return this.GetFullName();
        }

        /// <summary>
        /// Is our valid data for saving?
        /// </summary>
        /// <returns>returns true if all is good.</returns>
        public bool IsValid()
        {
            bool ret = true;

            // for now, we only have 1 check. add more as we need.
            if (string.IsNullOrEmpty(this.FirstName))
            {
                ret = false;
            }

            return ret;
        }

        public EmailAddress GetFirstEmail()
        {
            EmailAddress ea = null;

            if (this.EmailAddressList != null && this.emailAddressList.Count > 0)
            {
                ea = this.emailAddressList[0];
            }

            return ea;
        }

        public EmailAddress GetFirstEmail(EmailAddressTypes eAT)
        {
            EmailAddress ea = null;

            if (this.EmailAddressList != null && this.emailAddressList.Count > 0)
            {
                foreach (EmailAddress e in this.EmailAddressList)
                {
                    if (e.Type == eAT)
                    {
                        ea = e;
                        break;
                    }
                }

            }

            return ea;
        }

        public Phone GetFirstPhone()
        {
            Phone ea = null;

            if (this.PhoneList != null && this.PhoneList.Count > 0)
            {
                ea = this.PhoneList[0];
            }

            return ea;
        }

        public Phone GetFirstPhone(PhoneTypes ePT)
        {
            Phone ea = null;

            if (this.PhoneList != null && this.PhoneList.Count > 0)
            {
                foreach (Phone p in this.phoneList)
                {
                    if (p.PhoneType == ePT)
                    {
                        ea = p;
                        break;
                    }

                }

            }

            return ea;
        }

        //PXP-2867 Rohit Thakur
        private ContactAccessLevel accessLevel;
        public ContactAccessLevel AccessLevel   
        {
            get
            {
                return accessLevel;
            }
            set
            {
                accessLevel = value;
            }
        }

    }
}
