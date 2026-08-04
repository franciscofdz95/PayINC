using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AuthNetResponse
    {
        private string VERSION_NUM = "3.0";
        private string DELIM_DATA = "TRUE";
        private string DELIM_CHAR = ",";
        private string ENCAP_CHAR = "";

        private Transaction z_Request;
        private ResponseCC z_Response;
        private SortedList<int, string> z_AuthNetResponse;

        public AuthNetResponse(Transaction request)
        {
            this.z_Request = request;
            this.z_Response = null;
            this.z_AuthNetResponse = new SortedList<int, string>();
        }

        public ResponseCC Response
        {
            get { return this.z_Response; }
            set { this.z_Response = value; }
        }

        public string Version
        {
            get { return this.VERSION_NUM; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    if (value.Trim() == "3.0" || value.Trim() == "3.1")                    
                        this.VERSION_NUM = value.Trim();                    
                }
            }
        }

        public string DelimChar
        {
            get { return this.DELIM_CHAR; }
            set 
            { 
                if(!string.IsNullOrEmpty(value))
                {
                    if (value.Trim().Length > 0)
                        this.DELIM_CHAR = value.Trim()[0].ToString();                    
                }                            
            }
        }

        public string EncapChar
        {
            get { return this.ENCAP_CHAR; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    if (value.Trim().Length > 0)
                        this.ENCAP_CHAR = value.Trim()[0].ToString();
                }
            }
        }

        public string Parse()
        {
          //this.Set001ResponseCode(this.z_Response.StatusID);  this field is being set at: this.Set003ResponseReasonCode
            this.Set002ResponseSubCode(this.z_Response.StatusID);
            this.Set003ResponseReasonCode(this.z_Response.StatusID, this.z_Response.ResponseCode);
          //this.Set004ResponseReasonText(this.z_Response.StatusID); this field is being set at: this.Set003ResponseReasonCode
            this.Set005AuthorizationCode(this.z_Response.AuthorizationCode);
            this.Set006AVSResponse(this.z_Response.AVSResponseCode);
            this.Set007TransactionID(this.z_Response.TransactionID);
            this.Set008InvoiceNumber(this.z_Request.ReferenceNumber);
            this.Set009Description(this.z_Request.CustomInfo1);
            this.Set010Amount(this.z_Response.TransactionAmount);            
            this.Set011Method("CC");
            this.Set012TransactionType(this.z_Request.TransTypeID);
            this.Set013CustomerID(string.Empty);
            this.Set014FirstName(this.z_Request.BillingFirstName);
            this.Set015LastName(this.z_Request.BillingLastName);
            this.Set016Company(this.z_Request.CompanyName);
            this.Set017Address(this.z_Request.BillingAddress);
            this.Set018City(this.z_Request.BillingCity);
            this.Set019State(this.z_Request.BillingState);
            this.Set020ZipCode(this.z_Request.BillingZip);
            this.Set021County(string.Empty);
            this.Set022Phone(this.z_Request.BillingPhone);
            this.Set023Fax(this.z_Request.BillingFax);
            this.Set024EmailAddress(this.z_Request.Email);
            this.Set025ShipToFirstName(this.z_Request.ShippingFirstName);
            this.Set026ShipToLastName(this.z_Request.ShippingLastName);
            this.Set027ShipToCompany(string.Empty);
            this.Set028ShipToAddress(this.z_Request.ShippingAddress);
            this.Set029ShipToCity(this.z_Request.ShippingCity);
            this.Set030ShipToState(this.z_Request.ShippingState);
            this.Set031ShipToZip(this.z_Request.ShippingZip);
            this.Set032Country(this.z_Request.ShippingCountry);

            // level 2 data not supported
            this.Set033Tax(string.Empty);
            this.Set034Duty(string.Empty);
            this.Set035Frieght(string.Empty);
            this.Set036TaxExempt(string.Empty);
            this.Set037PurchaseOrderNumber(string.Empty);
            this.Set038MD5Hash(string.Empty);

            if (this.VERSION_NUM == "3.1")
            {
                this.Set039CardCodeResponse(this.z_Response.CVV2ResponseCode);
                this.Set040CAVV(this.z_Response.CAVVResponseCode);
            }

            return this.PrintResponse();
        }

        private string PrintResponse()
        {
            StringBuilder sb = new StringBuilder();

            foreach (KeyValuePair<int, string> kvp in this.z_AuthNetResponse)
            {
                sb.Append(this.EncapChar);
                sb.Append(kvp.Value);
                sb.Append(this.EncapChar);
                sb.Append(this.DELIM_CHAR);
            }

            string response = sb.ToString().Trim();

            if (string.IsNullOrEmpty(response))
                return string.Empty;
            else
                return response.Substring(0, response.Length-1);
        }

        private void Set001ResponseCode(int value)
        {
            string buffer = string.Empty;

            switch (value)
            {
                case 0:
                    buffer = "1";  // approved
                    break;

                case 5:
                case 86:
                case 99:
                    buffer = "3";  // error
                    break;
                    
                default:
                    buffer = "2";  // declined
                    break;
            }

            this.z_AuthNetResponse.Add(1, buffer);
        }

        private void Set002ResponseSubCode(int value)
        {
            this.z_AuthNetResponse.Add(2, value.ToString());
        }

        private void Set003ResponseReasonCode(int statusID, string responseCode)
        {
            string filePath = Util.GetConfigFilePath("AuthNetConfig");

            if (string.IsNullOrEmpty(filePath))
            {
                this.Set001ResponseCode(statusID);
                this.z_AuthNetResponse.Add(3, string.Empty);
                this.Set004ResponseReasonText(string.Empty);
            }
            else
            {
                string authPlatformUID = this.z_Request.Merchant == null ? string.Empty : this.z_Request.Merchant.AuthPlatformUID;
                string keyvalue = statusID.ToString();

                string meritusResponse = string.Empty;
                               
                // process declined code; look into responseCode for additional processor specific code
                switch (statusID)
                {
                    case 0:
                        // don't do anything
                        break;
                    case 19:
                        keyvalue = this.z_Request.Merchant.AuthPlatformUID.ToUpper() + "_" + responseCode.PadLeft(2, '0');
                        break;
                    default:
                        meritusResponse = " " + this.z_Response.ResponseMessage.Replace(',', ' ');
                        break;
                }

                keyvalue = Util.GetConfigValue(filePath, keyvalue);

                if (string.IsNullOrEmpty(keyvalue))
                {
                    this.Set001ResponseCode(statusID);
                    this.z_AuthNetResponse.Add(3, meritusResponse);
                    this.Set004ResponseReasonText(string.Empty);
                }
                else
                {
                    string[] reason = keyvalue.Split('|');
                    this.z_AuthNetResponse.Add(1, reason[0]);
                    this.z_AuthNetResponse.Add(3, reason[1]);
                    this.Set004ResponseReasonText(reason[2] + meritusResponse);
                }                
            }
        }

        private void Set004ResponseReasonText(string value)
        {
            this.z_AuthNetResponse.Add(4, value);
        }

        private void Set005AuthorizationCode(string value)
        {
            this.z_AuthNetResponse.Add(5, value);
        }

        private void Set006AVSResponse(string value)
        {
            this.z_AuthNetResponse.Add(6, value);
        }

        private void Set007TransactionID(string value)
        {
            this.z_AuthNetResponse.Add(7, value);
        }

        private void Set008InvoiceNumber(string value)
        {
            this.z_AuthNetResponse.Add(8, value);
        }

        private void Set009Description(string value)
        {
            this.z_AuthNetResponse.Add(9, value);
        }

        private void Set010Amount(decimal value)
        {
            this.z_AuthNetResponse.Add(10, string.Format("{0:f}", value));
        }

        private void Set011Method(string value)
        {
            this.z_AuthNetResponse.Add(11, value);
        }

        private void Set012TransactionType(TransTypeID value)
        {
            this.z_AuthNetResponse.Add(12, this.GetTransactionType(value));
        }

        private void Set013CustomerID(string value)
        {
            this.z_AuthNetResponse.Add(13, value);
        }

        private void Set014FirstName(string value)
        {
            this.z_AuthNetResponse.Add(14, value);
        }

        private void Set015LastName(string value)
        {
            this.z_AuthNetResponse.Add(15, value);
        }

        private void Set016Company(string value)
        {
            this.z_AuthNetResponse.Add(16, value);
        }

        private void Set017Address(string value)
        {
            this.z_AuthNetResponse.Add(17, value);
        }

        private void Set018City(string value)
        {
            this.z_AuthNetResponse.Add(18, value);
        }

        private void Set019State(string value)
        {
            this.z_AuthNetResponse.Add(19, value);
        }

        private void Set020ZipCode(string value)
        {
            this.z_AuthNetResponse.Add(20, value);
        }

        private void Set021County(string value)
        {
            this.z_AuthNetResponse.Add(21, value);
        }

        private void Set022Phone(string value)
        {
            this.z_AuthNetResponse.Add(22, this.FormatPhoneNumber(value));
        }

        private void Set023Fax(string value)
        {
            this.z_AuthNetResponse.Add(23, this.FormatPhoneNumber(value));
        }

        private void Set024EmailAddress(string value)
        {
            this.z_AuthNetResponse.Add(24, value);
        }

        private void Set025ShipToFirstName(string value)
        {
            this.z_AuthNetResponse.Add(25, value);
        }

        private void Set026ShipToLastName(string value)
        {
            this.z_AuthNetResponse.Add(26, value);
        }

        private void Set027ShipToCompany(string value)
        {
            this.z_AuthNetResponse.Add(27, value);
        }

        private void Set028ShipToAddress(string value)
        {
            this.z_AuthNetResponse.Add(28, value);
        }

        private void Set029ShipToCity(string value)
        {
            this.z_AuthNetResponse.Add(29, value);
        }

        private void Set030ShipToState(string value)
        {
            this.z_AuthNetResponse.Add(30, value);
        }

        private void Set031ShipToZip(string value)
        {
            this.z_AuthNetResponse.Add(31, value);
        }

        private void Set032Country(string value)
        {
            this.z_AuthNetResponse.Add(32, value);
        }

        private void Set033Tax(string value)
        {
            this.z_AuthNetResponse.Add(33, value);
        }

        private void Set034Duty(string value)
        {
            this.z_AuthNetResponse.Add(34, value);
        }

        private void Set035Frieght(string value)
        {
            this.z_AuthNetResponse.Add(35, value);
        }

        private void Set036TaxExempt(string value)
        {
            this.z_AuthNetResponse.Add(36, value);
        }

        private void Set037PurchaseOrderNumber(string value)
        {
            this.z_AuthNetResponse.Add(37, value);
        }

        private void Set038MD5Hash(string value)
        {
            this.z_AuthNetResponse.Add(38, value);
        }

        private void Set039CardCodeResponse(string value)
        {
            this.z_AuthNetResponse.Add(39, value);
        }

        private void Set040CAVV(string value)
        {
            this.z_AuthNetResponse.Add(40, value);
        }

        private string GetTransactionType(TransTypeID value)
        {
            switch (value)
            {
                case TransTypeID.CCCharge:
                    return "auth_capture";
                case TransTypeID.CCAuthorize:
                    return "auth_only";
                case TransTypeID.CCSettle:
                    return "capture_only";
                case TransTypeID.CCReturn:
                    return "credit";
                case TransTypeID.CCVoid:
                    return "void";
                default:
                    return "unknown";
            }
        }

        private string FormatPhoneNumber(string number)
        {
            string pNumber = string.Empty;

            if (!string.IsNullOrEmpty(number))
            {
                if (number.Trim().Length == 10)
                {
                    // (123)456-7890
                    // 0123456789012

                    number = number.Insert(0, "(");
                    number = number.Insert(4, ")");
                    number = number.Insert(8, "-");
                    pNumber = number;
                }
            }

            return pNumber;
        }
    }    
}
