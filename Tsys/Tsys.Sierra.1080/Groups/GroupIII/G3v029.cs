using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Extended AVS data (G3v029). For AMEX and Discover transactions only.
    /// This class will only implement the billing street and postal code.
    /// We can always add other fields if required but less is better in
    /// this scenario. see section 4.2.25
    /// </summary>
    public class G3v029 : G3
    {
        private string _PostalCode = "";
        private string _BillingAddress = "";

        public G3v029(string postalCode, string address)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.TwentyNine;
            this._VersionNumber = "029";
            this._PostalCode = postalCode.ToUpper().RemoveWhitespace().PadRight(9, ' ');
            this._BillingAddress = address.Substring(0, Math.Min(address.Length, 20)).RemoveSpecialCharacters();
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.25.
            //ONLY NEED TO VALIDATE POSTAL CODE AND BILLING ADDRESS, 
            //FORGET ALL OTHER FIELDS

            if (this._PostalCode.Length < 5 || (!this._PostalCode.IsValid(9, true, Validator.AlphaNumericWithSpaceOnly)))
            {
                throw new GroupException(string.Format("Invalid postal code in G3V029 : '{0}'", this._PostalCode));
            }

            if (!this._BillingAddress.IsValid(20, true, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new GroupException(string.Format("Invalid billing address in G3V029 : '{0}'", this._BillingAddress));
            }

        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);

            //Cardholder Billing Postal Code
            sb.Append(this._PostalCode);

            sb.Append(FS);

            //Cardholder Billing (Street) Address
            sb.Append(this._BillingAddress);

            sb.Append(FS);
            sb.Append(FS);
            sb.Append(FS);
            sb.Append(FS);

            //Cardholder Billing First Name

            sb.Append(FS);

            //Cardholder Billing Last Name

            sb.Append(FS);

            //Cardholder Billing Phone

            sb.Append(FS);

            //Ship-to Postal Code

            sb.Append(FS);

            //Ship-to Address

            sb.Append(FS);
            sb.Append(FS);
            sb.Append(FS);

            //Ship-to Country Code
            
            sb.Append(FS);

            //Ship-to First Name

            sb.Append(FS);

            //Ship-to Last Name

            sb.Append(FS);

            //Ship-to Phone Number

            sb.Append(FS);
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
