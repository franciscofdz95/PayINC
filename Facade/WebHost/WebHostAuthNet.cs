using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using CommonUtility;
using System.Globalization;

namespace PaymentXP.Facade
{
    public class WebHostAuthNet : WebHost
    {
        private string z_x_version;
        private string z_x_delim_char;
        private string z_x_encap_char;

        public WebHostAuthNet()
        {
            this.z_x_version = string.Empty;
            this.z_x_delim_char = string.Empty;
            this.z_x_encap_char = string.Empty;
        }

        public override object ParseRequest(HttpRequest request)
        {
            Transaction trx = new Transaction();
            CreditCardTransaction trxInfo = null;
            AchTransaction achInfo = null;

            try
            {
                if (request == null)
                {
                    // reject transaction here
                }
                else
                {
                    string x_method = DataLayer.Field2Str(request["x_method"]);

                    if (string.IsNullOrEmpty(x_method))  // by default method is CC -> credit card                    
                        x_method = "CC";

                    if (x_method == "ECHECK")
                    {
                        achInfo = new AchTransaction();

                        #region " Merchant Information "

                        achInfo.MerchantID = DataLayer.Field2Str(request["x_login"]);
                        achInfo.MerchantKey = DataLayer.Field2Str(request["x_tran_key"]);

                        #endregion

                        #region " Transaction Information "

                        achInfo.TransactionType = TransactionType.Sale;
                        achInfo.OriginID = 30;
                        achInfo.Amount = DataLayer.Field2DecSafe(request["x_amount"]);

                        achInfo.RoutingNumber = DataLayer.Field2Str(request["x_bank_aba_code"]);
                        achInfo.AccountNumber = DataLayer.Field2Str(request["x_bank_acct_num"]);
                        achInfo.BankAccountType = this.GetBankAccountType(DataLayer.Field2Str(request["x_bank_acct_type"]));

                        // Bank Name is not supported.
                        // DataLayer.Field2Str(request["x_bank_name"]);                        

                        achInfo.AccountName = DataLayer.Field2Str(request["x_bank_acct_name"]);
                        achInfo.CheckType = this.GetCheckType(DataLayer.Field2Str(request["x_echeck_type"]));

                        // Bank Check Number is not supported.
                        // required only when x_echeck_type = ARC or BOC
                        //achInfo.CheckNumber = DataLayer.Field2Str(request["x_bank_check_number"]);

                        // Recurring Billing is not supported.
                        // required only when x_check_type = WEB
                        // DataLayer.Field2Str(request["x_recurring_billing"]);

                        #endregion

                        return achInfo;
                    }
                    else
                    {
                        trxInfo = new CreditCardTransaction();

                        trxInfo.TransTypeID = this.GetTransactionType(request["x_type"]);

                        #region " Merchant Information "

                        trxInfo.MerchantID = DataLayer.Field2Str(request["x_login"]);
                        trxInfo.MerchantKey = DataLayer.Field2Str(request["x_tran_key"]);

                        #endregion

                        #region " Transaction Information "

                        this.z_x_version = DataLayer.Field2Str(request["x_version"]);
                        this.z_x_delim_char = DataLayer.Field2Str(request["x_delim_char"]);
                        this.z_x_encap_char = DataLayer.Field2Str(request["x_encap_char"]);

                        // request["x_type"]             -> field has been set: trxInfo.TransTypeID
                        // request["x_method"]           -> field not in use
                        // request["x_recurring_billing] -> field not in use

                        trxInfo.Amount = DataLayer.Field2DecSafe(request["x_amount"]);
                        trxInfo.CardNumber = DataLayer.Field2Str(request["x_card_num"]);
                        trxInfo.CardExpDateMMYY = WebHostAuthNet.GetCardExpirationMMYY(DataLayer.Field2Str(request["x_exp_date"]));
                        trxInfo.CardCVV2 = DataLayer.Field2Str(request["x_card_code"]);

                        //trxInfo.OriginalTransID = DataLayer.Field2IntSafe(request["x_trans_id"]);
                        trxInfo.TransID = DataLayer.Field2IntSafe(request["x_trans_id"]);
                        trxInfo.AuthCode = DataLayer.Field2Str(request["x_auth_code"]);

                        // request["x_test_request"]
                        // request["x_duplicate_window"]

                        #endregion

                        #region " Order Information "

                        trxInfo.ReferenceNumber = DataLayer.Field2Str(request["x_invoice_num"]);
                        trxInfo.CustomInfo1 = DataLayer.Field2Str(request["x_description"]);

                        #endregion

                        #region " Customer Information "

                        trxInfo.CustomerName = DataLayer.Field2Str(request["x_first_name"]) + " " + DataLayer.Field2Str(request["x_last_name"]);
                        trxInfo.CompanyName = DataLayer.Field2Str(request["x_company"]);
                        trxInfo.BillingAddress = DataLayer.Field2Str(request["x_address"]);
                        trxInfo.BillingCity = DataLayer.Field2Str(request["x_city"]);
                        trxInfo.BillingState = DataLayer.Field2Str(request["x_state"]);
                        trxInfo.BillingZip = DataLayer.Field2Str(request["x_zip"]);
                        trxInfo.BillingCountry = DataLayer.Field2Str(request["x_country"]);
                        trxInfo.BillingPhone = WebHostAuthNet.GetPhoneNumber(DataLayer.Field2Str(request["x_phone"]));
                        trxInfo.BillingFax = WebHostAuthNet.GetPhoneNumber(DataLayer.Field2Str(request["x_fax"]));
                        trxInfo.BillingEmail = DataLayer.Field2Str(request["x_email"]);
                        trxInfo.CustomerID = DataLayer.Field2Str(request["x_cust_id"]);
                        trxInfo.CustomerIP = DataLayer.Field2Str(request["x_customer_ip"]);

                        #endregion

                        #region " Shipping Information "

                        trxInfo.ShippingFirstName = DataLayer.Field2Str(request["x_ship_to_first_name"]);
                        trxInfo.ShippingLastName = DataLayer.Field2Str(request["x_ship_to_last_name"]);

                        // request["x_ship_to_company"]

                        trxInfo.ShippingAddress = DataLayer.Field2Str(request["x_ship_to_address"]);
                        trxInfo.ShippingCity = DataLayer.Field2Str(request["x_ship_to_city"]);
                        trxInfo.ShippingState = DataLayer.Field2Str(request["x_ship_to_state"]);
                        trxInfo.ShippingZip = DataLayer.Field2Str(request["x_ship_to_zip"]);

                        // request["x_ship_to_country"]

                        #endregion

                        #region " Additional Shipping Information (Level II) "


                        #endregion

                        return trxInfo;
                    }
                }
            }
            catch
            {
                if (trxInfo != null)
                {
                    trxInfo.StatusName = "86";
                    return trxInfo;
                }
                else if (achInfo != null)
                {
                    achInfo.StatusName = "86";
                    return achInfo;
                }
            }

            //trx.StatusName = "3";

            return null;
        }

        public override string ExecuteTransaction(Transaction request)
        {
            string responseStr = string.Empty;

            ResponseCC response = null;

            try
            {
                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

                CreditCardTransaction trxInfo = (CreditCardTransaction)request;
                trxInfo.SourceApp = "WH_AUTH_NET";

                AuthNetResponse authResponse = new AuthNetResponse(trxInfo);
                authResponse.Version = this.z_x_version;
                authResponse.DelimChar = this.z_x_delim_char;
                authResponse.EncapChar = this.z_x_encap_char;

                response = this.ValidateInitialParameters(trxInfo);

                if (response.StatusID == 0)
                    response = facade.AddTransaction(trxInfo);

                authResponse.Response = response;

                responseStr = authResponse.Parse();
            }
            catch (Exception ex)
            {
                response = new ResponseCC();
                responseStr = response.ToString();
            }

            return responseStr;
        }

        private ResponseCC ValidateInitialParameters(CreditCardTransaction trxInfo)
        {
            ResponseCC response = new ResponseCC();
            response.StatusID = 0;

            if (trxInfo.TransTypeID == TransTypeID.None)
            {
                response.StatusID = 19;
            }

            return response;
        }

        private string BuildResponse(Transaction request, ResponseCC response)
        {
            string responseStr = string.Empty;

            try
            {

                string[] container = this.CreateResponseArray(this.z_x_version);

                // first first 38 fields



                if (container.Length == 68)
                {

                }


            }
            catch (Exception ex)
            {

            }

            return responseStr;
        }

        private string[] CreateResponseArray(string version)
        {
            // AIM_guide.pdf pg 36

            int length = 38;

            if (version == "3.1")
                length = 68;

            string[] container = new string[length];

            for (int i = 0; i < container.Length; i++)
                container[i] = string.Empty;

            return container;
        }

        private TransTypeID GetTransactionType(string type)
        {
            if (string.IsNullOrEmpty(type))
            {
                return TransTypeID.CCCharge;  // default is: AUTH_CAPTURE (pg17)
            }
            else
            {
                switch (type.Trim().ToUpper())
                {
                    case "AUTH_CAPTURE":
                        return TransTypeID.CCCharge;
                    case "AUTH_ONLY":
                        return TransTypeID.CCAuthorize;
                    case "PRIOR_AUTH_CAPTURE":
                        return TransTypeID.CCSettle;
                    case "CREDIT":
                        return TransTypeID.CCReturn;
                    case "VOID":
                        return TransTypeID.CCVoid;
                    default:
                        return TransTypeID.None;
                }
            }
        }

        private BankAccountType GetBankAccountType(string type)
        {
            if (!string.IsNullOrEmpty(type))
            {
                switch (type.ToUpper())
                {
                    case "CHECKING":
                        return BankAccountType.Checking;
                    case "BUSINESSCHECKING":
                        return BankAccountType.Checking;
                    case "SAVINGS":
                        return BankAccountType.Saving;
                    default:

                        break;
                }
            }

            return BankAccountType.None;
        }

        private CheckType GetCheckType(string type)
        {
            if (!string.IsNullOrEmpty(type))
            {
                switch (type.ToUpper())
                {
                    case "PPD":
                        return CheckType.Personal;
                    case "CCD":
                        return CheckType.Business;
                    default:

                        break;
                }
            }

            return CheckType.None;
        }

        public static string GetPhoneNumber(string number)
        {
            string pNumber = string.Empty;

            if (!string.IsNullOrEmpty(number))
            {
                number = number.Replace("(", "");
                number = number.Replace(")", "");
                number = number.Replace("-", "");
                number = number.Replace(" ", "");
                pNumber = number;
            }

            return pNumber;
        }

        public static string GetCardExpirationMMYY(string date)
        {
            string expireDateMMYY = string.Empty;

            if (!string.IsNullOrEmpty(date))
            {

                string mydate = date.Trim();

                DateTime tempDate;

                CultureInfo culture = new CultureInfo("en-US");

                // NOTE: Myy and Myyyy are not supported!!!
                string[] s = new string[] { 
                      "MMyyyy"    , "MM/yyyy"   , "MM-yyyy"
                    ,               "M/yyyy"    , "M-yyyy"
                    , "MMyy"      , "MM/yy"     , "MM-yy"
                    ,               "M/yy"      , "M-yy"
                    };

                //see: http://msdn.microsoft.com/en-us/library/az4se3k1.aspx

                try
                {
                    tempDate = DateTime.ParseExact(mydate, s, culture, DateTimeStyles.None);
                    expireDateMMYY = tempDate.ToString("MMyy");
                }
                catch
                {
                    expireDateMMYY = "";
                }

            }

            return expireDateMMYY;
        }
    }
}
