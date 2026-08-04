using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// Sync this with PrimusPayments.PhoneType
    /// </summary>
    public enum PhoneTypes
    {
        Home = 1,
        Cell = 2,
        Work = 3,
        Fax = 4
    }

    [Serializable]
    public class Phone : Base
    {

        

        private int phoneID = int.MinValue;
        public int PhoneID
        {
            get
            {
                return phoneID;
            }
            set
            {
                phoneID = value;
            }
        }

        private PhoneTypes phoneType = PhoneTypes.Work;
        public PhoneTypes PhoneType
        {
            get
            {
                return phoneType;
            }
            set
            {
                phoneType = value;
            }
        }

        /// <summary>
        /// returns raw string phone value from the database.
        /// </summary>
        private string phoneNumber = string.Empty;
        public string PhoneNumber
        {
            get
            {
                return phoneNumber;
            }
            set
            {
                phoneNumber = value;
            }
        }

        //Added for phone Country Code and Extention 
        private string phoneCountryCode = string.Empty;
        public string PhoneCountryCode
        {
            get
            {
                return phoneCountryCode;
            }
            set
            {
                phoneCountryCode = value;
            }
        }

        //Added for phone Country Code and Extention 
        private string phoneExt = string.Empty;
        public string PhoneExt
        {
            get
            {
                return phoneExt;
            }
            set
            {
                phoneExt = value;
            }
        }


        /// <summary>
        /// returns proper phone number with type
        /// </summary>
        public string PhoneNumberWithType
        {
            get
            {
                return string.Format("{0} ({1})", this.phoneNumber, this.phoneType.ToString());
                //return string.Format("{0} ({1})", CommonUtility.Formatting.phone_format_with_ext(CommonUtility.Formatting.ePhoneFormat.proper, this.phoneNumber), this.phoneType.ToString());
            }
        }

        /// <summary>
        /// returns only numeric values for the number.
        /// </summary>
        public string PhoneNumberStripped
        {
            get
            {
                return CommonUtility.Util.GetNumbersFromString(this.PhoneNumber);
            }
        }

        /// <summary>
        /// returns phone number formatted in proper (american) format.
        /// </summary>
        public string PhoneNumberFormatted
        {
            get
            {
                return this.phoneNumber;
               // return CommonUtility.Formatting.phone_format_with_ext(CommonUtility.Formatting.ePhoneFormat.proper, this.phoneNumber);
            }
        }

        public override string ToString()
        {
            return PhoneNumberWithType;
        }
    }
}
