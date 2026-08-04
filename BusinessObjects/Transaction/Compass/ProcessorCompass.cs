using System;
using System.Collections.Generic;
using System.Runtime.Remoting;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using CommonUtility;
using PaymentXP.BusinessObjects.Compass.Exceptions;
using PaymentXP.BusinessObjects.Logging;
using System.Net;
using System.Configuration;
using log4net;

namespace PaymentXP.BusinessObjects.Compass
{
    internal class ProcessorCompass : Processor, iProcessor
    {
        private IRemoteCompassService _RemCompassObject;
        private CreditCardTransaction _CreditCardTransaction;
        private const string _TPPId = "TMP515";
        private const int _FAILED_REQ_THRESHOLD = 3;
        private static List<string> _SupportedCurrencies = new List<string>();
        private static int _FailedRequests = 0;

        private IRemoteCompassService RemCompassObject
        {
            get
            {
                // START FOR TESTING SC COMPASSS PURPOSE
                //if (this._RemCompassObject == null)
                //    this._RemCompassObject = new RemoteCompassService();
                //return this._RemCompassObject;      
                // END FOR TESTING SC COMPASSS PURPOSE

                if (this._RemCompassObject == null)
                    this._RemCompassObject = this.GetRemoteObject();

                return this._RemCompassObject;
            }
        }

        static ProcessorCompass()
        {
            try
            {
                // Amit Patne 12/18/2017
                // PXP-2984 TLS1.2:  Bank Jobs
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;


                ProcessorCompass._SupportedCurrencies.Add("036");   //australian dollar
                ProcessorCompass._SupportedCurrencies.Add("978");   //euro
                ProcessorCompass._SupportedCurrencies.Add("124");   //canadian dollar
                ProcessorCompass._SupportedCurrencies.Add("208");   //danish krone
                ProcessorCompass._SupportedCurrencies.Add("344");   //hong kong dollar
                ProcessorCompass._SupportedCurrencies.Add("356");   //indian rupee
                ProcessorCompass._SupportedCurrencies.Add("392");   //yen
                ProcessorCompass._SupportedCurrencies.Add("756");   //swiss franc
                ProcessorCompass._SupportedCurrencies.Add("458");   //malaysian ringgit
                ProcessorCompass._SupportedCurrencies.Add("554");   //new zealand dollar
                ProcessorCompass._SupportedCurrencies.Add("578");   //norwegian krone
                ProcessorCompass._SupportedCurrencies.Add("643");   //russian ruble
                ProcessorCompass._SupportedCurrencies.Add("702");   //singapore dollar
                ProcessorCompass._SupportedCurrencies.Add("752");   //swedish krona
                ProcessorCompass._SupportedCurrencies.Add("764");   //thai baht
                ProcessorCompass._SupportedCurrencies.Add("784");   //UAE dirham
                ProcessorCompass._SupportedCurrencies.Add("826");   //UK GBP
                ProcessorCompass._SupportedCurrencies.Add("840");   //USD

            }
            catch (Exception ex)
            {

            }
        }

        public ProcessorCompass(CreditCardTransaction transaction)
            : base(transaction)
        {
            try
            {
                // Amit Patne 12/18/2017
                // PXP-2984 TLS1.2:  Bank Jobs
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                this._CreditCardTransaction = transaction;

            }
            catch (Exception ex)
            {

            }
        }

        public ProcessorCompass(CreditCardTransaction transaction, bool dummyAction)
            : base(transaction, dummyAction)
        {
            try
            {
                // Amit Patne 12/18/2017
                // PXP-2984 TLS1.2:  Bank Jobs
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                this._CreditCardTransaction = transaction;
                this.DummyAction = dummyAction;
            }
            catch (Exception ex)
            {

            }

        }

        public ResponseCC Order()
        {
            throw new NotImplementedException();
        }

        public ResponseCC AuthOnly()
        {
            return SendRequest("AU");
        }

        public ResponseCC AuthTicket()
        {
            return AuthOnly();
        }

        public ResponseCC AuthOrder()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Void()
        {
            try
            {
                SendRequest("AR");
            }
            catch
            {

            }

            //dummy void
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = "APPROVED";

            return response;
        }

        /// <summary>
        /// Fady Massoud
        // PXP-11103 VPR 10/29/2019 
        // Only for Visa & Discover Send ResponseDate & Auth. Code
        /// </summary>
        /// <returns></returns>
        public ResponseCC Credit()
        {
            //dummy credit
            ResponseCC response = new ResponseCC();

            if (this._CreditCardTransaction.IsOnlineRefundAuth)
            {
                switch (this._CreditCardTransaction.CardType)
                {

                    //case CardType.CT_306_VISA_04_16:
                    //case CardType.CT_302_Discover_06_16:
                    //    response = SendRequest("RA");
                    //    break;
                    default:

                    response.StatusID = Constant.RESULT_SUCCESS;
                    response.ResponseMessage = "APPROVED";
                        response.ResponseCode = "00";
                        break;
                }
            }
            else
            {
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
                response.ResponseCode = "00";
            }
            return response;
        }

        public ResponseCC Settle()
        {
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Rebill()
        {
            throw new NotImplementedException();
        }

        public ResponseCC BlindCredit()
        {
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            return response;
        }

        public ResponseCC GatewayCheck()
        {
            throw new NotImplementedException();
        }

        public ResponseCC TimeOutReversal()
        {
            throw new NotImplementedException();
        }

        public ResponseCC AuthReversal()
        {
            return SendRequest("AR");
        }

        /// <summary>
        /// Fady Massoud
        /// PXP-11227 VPR 10/30/2019 
        /// </summary>
        /// <returns></returns>
        public ResponseCC Credit_Reversal()
        {
            //dummy credit
            ResponseCC response = new ResponseCC();
            if (this._CreditCardTransaction.IsOnlineRefundAuth)
            {       
                switch (this._CreditCardTransaction.CardType)
                {
                    //case CardType.CT_306_VISA_04_16:
                    //case CardType.CT_302_Discover_06_16:

                    //    response = SendRequest("DR");

                    //    break;
                    default:                        
                        response.StatusID = Constant.RESULT_SUCCESS;
                        response.ResponseMessage = "APPROVED";
                        response.ResponseCode = "00";
                        break;
                }
            }
            else
            {                
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
                response.ResponseCode = "00";
            }
            return response;
        }

        public ResponseCC Debit_AuthOnly()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_AuthTicket()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_Void()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_Settle()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_Return()
        {
            throw new NotImplementedException();
        }

        public bool IsSettleCheck()
        {
            throw new NotImplementedException();
        }

        public ResponseCC VoidCreditCheck()
        {
            throw new NotImplementedException();
        }

        public ResponseCC GetInfo()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Finalize()
        {
            throw new NotImplementedException();
        }



        #region Private methods



        private ResponseCC SendRequest(string actionCode)
        {
            ResponseCC response = new ResponseCC();

            if (this.RemCompassObject == null)
            {
                ProcessorCompass._FailedRequests++;

                //TO DO: need to create a response to notify caller that we can't access the CompassClient remote object
                response.StatusID = Constant.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = "Internal system error";
                return response;
            }

            string orderNumber;

            try
            {
                //auth reversal will require the original transaction id
                if (actionCode == "AR")
                    orderNumber = GetMerchantOrderNumber(this._CreditCardTransaction.OriginalTransID, 22);
                else
                    orderNumber = GetMerchantOrderNumber(this._CreditCardTransaction.TransID, 22);

                byte[] req = this.GetRequestData(actionCode, orderNumber);

                XPLogger.CompassLog.InfoFormat(" COMPASS REQUEST {0}", System.Text.Encoding.UTF8.GetString(req));

                byte[] resp = this.RemCompassObject.SendRequest(this._CreditCardTransaction.TransID, orderNumber, req);

                XPLogger.CompassLog.InfoFormat(" COMPASS RESPONSE {0}", System.Text.Encoding.UTF8.GetString(resp));

                response = this.ParseResponse(resp, this._CreditCardTransaction.TransID);

                ProcessorCompass._FailedRequests = 0;
            }
            catch (CompassValidationException ex)
            {
                response.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
                response.ResponseMessage = ex.Message;
            }
            catch (CompassException ex)
            {
                //this only get's thrown if we have an invalida ction code
                response.StatusID = Constant.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = ex.Message;
            }
            catch (FaultException<CompassFault> ex)
            {
                //this exception gets thrown from the compass proxy service
                switch (ex.Detail.ErrorCode)
                {
                    case 11001:
                        response.StatusID = Constant.RESULT_REQUEST_TIMEOUT;
                        break;

                    case 11002:
                        response.StatusID = Constant.RESULT_RESPONSE_TIMEOUT;
                        break;

                    default:
                        response.StatusID = Constant.RESULT_SYSTEM_ERROR;
                        break;
                }

                ProcessorCompass._FailedRequests++;
                response.ResponseMessage = ex.Detail.Message;
            }
            catch (FaultException<CompassValidationFault> ex)
            {
                ProcessorCompass._FailedRequests++;

                //this exception gets thrown from the compass proxy service
                response.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
                response.ResponseMessage = ex.Detail.Message;
            }

            if (ProcessorCompass._FailedRequests == ProcessorCompass._FAILED_REQ_THRESHOLD)
            {
                //disable compass platform
                int result = this.SwitchPostAddress(this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID, false);

                if (result > 0)
                {
                    CommonUtility.Email.SendEmail("COMPASS SERVICE DISABLED", string.Format("Disabled Compass Service URL: {0}", this._CreditCardTransaction.Merchant.AuthPlatform.PostAddress), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                }
            }

            return response;
        }



        private byte[] GetRequestData(string actionCode, string merchantNumber)
        {

            byte[] p74v = GetDetailRequest(actionCode, merchantNumber);

            XPLogger.CompassLog.InfoFormat(" p74v {0}", System.Text.Encoding.UTF8.GetString(p74v));

            // (AU) Account updater can only be used for Recurring (Transaction Type=2), Installment (Transaction Type=3), and/or Credentials-on-file transactions (SC segment).
            if (actionCode == "AU")
            {
                // Additional Reuest Processing Segments
                //AB    139 Bytes   Bill-To Address
                byte[] avs = GetAVSRequest();
                //XPLogger.CompassLog.InfoFormat(" AVS {0}", System.Text.Encoding.UTF8.GetString(avs));

                //FR    7 Bytes     Fraud (Card Security Value CSV )
                byte[] cvv = GetCVVRequest();
                //XPLogger.CompassLog.InfoFormat(" CVV {0}", System.Text.Encoding.UTF8.GetString(cvv));

                //SM    139 Bytes   Soft Merchant Information
                byte[] softDesc = GetSoftMerchantRequest();
                //XPLogger.CompassLog.InfoFormat(" SOFTDESC {0}", System.Text.Encoding.UTF8.GetString(softDesc));

                //TP    8 Bytes     Third Part Procesor ID assigned by First Data (if applicable)
                byte[] tpp = GetTPIDRequest();
                //XPLogger.CompassLog.InfoFormat(" TPP {0}", System.Text.Encoding.UTF8.GetString(tpp));               

                // Fady Massoud  STORED CREDENTIAL
                // SC   5 bytes     Stored Credential Transaction Request
                // PXP-7188 OWN VAULT                 
                // byte[] SC = GetStoredCredentialRequest();
                // PXP-10618 3rd Party Request                  
                byte[] SC = _CreditCardTransaction.IsStoredCredentialEnabled ? GetSC_3rdPartyRequest() : new byte[0];
                XPLogger.CompassLog.InfoFormat(" SC {0}", System.Text.Encoding.UTF8.GetString(SC));

                //OR    3 Bytes     Original Transaction Data                
                // PXP-11102 & PXP-11105  Fady Massoud 01/09/2020
                byte[] OR = _CreditCardTransaction.IsStoredCredentialEnabled ? GetORRequest() : new byte[0];
                XPLogger.CompassLog.InfoFormat(" OR {0}", System.Text.Encoding.UTF8.GetString(OR));

                byte[] request = new byte[p74v.Length + avs.Length + cvv.Length + softDesc.Length + tpp.Length + SC.Length + OR.Length + 1];

                int offset = 0;
                Buffer.BlockCopy(p74v, 0, request, offset, p74v.Length);
                offset += p74v.Length;

                Buffer.BlockCopy(avs, 0, request, offset, avs.Length);
                offset += avs.Length;

                Buffer.BlockCopy(cvv, 0, request, offset, cvv.Length);
                offset += cvv.Length;

                Buffer.BlockCopy(softDesc, 0, request, offset, softDesc.Length);
                offset += softDesc.Length;

                Buffer.BlockCopy(tpp, 0, request, offset, tpp.Length);
                offset += tpp.Length;

                // STORED CREDENTIAL ADD
                // PXP-7188 Fady Massoud
                Buffer.BlockCopy(SC, 0, request, offset, SC.Length);
                offset += SC.Length;

                // PXP-11102 & PXP-11105  Fady Massoud 01/09/2020
                Buffer.BlockCopy(OR, 0, request, offset, OR.Length);
                offset += OR.Length;

                //last byte is for carriage return feed used to denote EOF
                request[offset] = 13;

                XPLogger.CompassLog.InfoFormat(" COMPASS REQUEST {0}", System.Text.Encoding.UTF8.GetString(request));

                return request;
            }
            // (AR) Customer Browser Segment
            else if (actionCode == "AR")
            {
                byte[] authRev = GetPriorAuthRequest();
                byte[] request = new byte[p74v.Length + authRev.Length + 1];

                Buffer.BlockCopy(p74v, 0, request, 0, p74v.Length);
                Buffer.BlockCopy(authRev, 0, request, p74v.Length, authRev.Length);

                //last byte is for carriage return feed used to denote EOF
                request[request.Length - 1] = 13;

                return request;
            }
            else
            {
                throw new CompassException(string.Format("Compass Action Code [{0}] not supported.", actionCode), 11005);
            }
        }

        private byte[] GetDetailRequest(string actionCode, string merchantNumber)
        {
            byte[] p74v = new byte[84];

            //bytes 0 - 83 contain the transaction info
            //bytes 0 - 3 constant request indicator
            p74v[0] = 80; //P
            p74v[1] = 55; //7
            p74v[2] = 52; //4
            p74v[3] = 86; //V

            //bytes 4 - 25 merchant order number
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(merchantNumber), 0, p74v, 4, 22);

            //bytes 26-27 method of payment
            switch (this._CreditCardTransaction.CardType)
            {
                case CardType.CT_302_Discover_06_16:
                    p74v[26] = 68; //D
                    p74v[27] = 73; //I
                    break;

                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                case CardType.CT_315_MasterCard_07_16:
                    p74v[26] = 77; //M
                    p74v[27] = 67; //C
                    break;

                case CardType.CT_306_VISA_04_16:
                    p74v[26] = 86; //V
                    p74v[27] = 73; //I
                    break;

                case CardType.CT_307_AMEX_03_15:
                    p74v[26] = 65; //A
                    p74v[27] = 88; //X
                    break;

                case CardType.CT_309_JCB_03_16:
                    p74v[26] = 74; //J
                    p74v[27] = 67; //C
                    break;

                case CardType.CT_310_Diners_03_14:
                    p74v[26] = 68; //D
                    p74v[27] = 67; //C
                    break;

                default:
                    //throw something???
                    break;
            }

            //bytes 28 - 46 card number/pan
            if (IsAlphaNumericSpace(this._CreditCardTransaction.CardNumber.Trim(), 19))
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.CardNumber.Trim().PadRight(19, ' ')), 0, p74v, 28, 19);
            else
                throw new CompassValidationException("Invalid card number.", 12000);

            //bytes 47 - 50 card exp date
            if (IsNumericSpace(this._CreditCardTransaction.CardExpDateMMYY.Trim(), 4))
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.CardExpDateMMYY.Trim()), 0, p74v, 47, 4);
            else
                throw new CompassValidationException(string.Format("Invalid card expiration [{0}].", this._CreditCardTransaction.CardExpDateMMYY.Trim()), 12001);

            //bytes 51 - 60 division number provided by first data
            if (IsNumericSpace(this._CreditCardTransaction.Merchant.DivisionNumber.Trim(), 10))
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.Merchant.DivisionNumber.PadLeft(10, '0')), 0, p74v, 51, 10);
            else
                throw new CompassValidationException(string.Format("Invalid Division Number [{0}].", this._CreditCardTransaction.Merchant.DivisionNumber.Trim()), 12002);

            //bytes 61 - 72 amount number
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(((int)(this._CreditCardTransaction.Amount * 100)).ToString().PadLeft(12, '0')), 0, p74v, 61, 12);

            //bytes 73 - 75 currency code, only process USD for now
            if (ProcessorCompass._SupportedCurrencies.Contains(this._CreditCardTransaction.Currency.Trim()))
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.Currency.Trim()), 0, p74v, 73, 3);
            else
                throw new CompassValidationException(string.Format("Invalid Currency Code [{0}].", this._CreditCardTransaction.Currency), 12003);

            //byte 76 - transaction type
            if (this._CreditCardTransaction.RecurID > 0 || _CreditCardTransaction.IsRecurring)  // or IsRecurring or isScheduled 
            {
                //recurring transaction
                p74v[76] = 50; //2 = Recurring Transaction
            }
            //Fady Massoud
            // Stored Credential 02/14/2019  
            // IF AMEX in E-Commerce/MOTO/Retail Trans. 
            // ONLY NOT Recurring, Merchant or Customer, Scheduled or Not Scheduled, USED ( SC Card on File)  then X instead of 7 
            else if (_CreditCardTransaction.CardType == CardType.CT_307_AMEX_03_15 && _CreditCardTransaction.IsStoredCredentialEnabled && _CreditCardTransaction.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_USED))
            {
                p74v[76] = 88; //X Special Case for AMEX ( Not Recurring & Subsequent) 
            }
            else if (this._CreditCardTransaction.Merchant.Classification == "00")
            {
                //retail
                p74v[76] = 82; //R = Retail Indicator
            }
            else if (this._CreditCardTransaction.Merchant.Classification == "08")
            {
                //moto
                p74v[76] = 49; //1 = MOTO Indicator - Single Transaction mail/telephone
            }
            else
            {
                //ecommerce otherwise
                p74v[76] = 55; //7 = ECI - Channel Encrypted Transaction
            }

            //bytes 77 - 79 account number descriptor - for TransArmor, not applicable - space fill
            p74v[77] = 32;
            p74v[78] = 32;
            p74v[79] = 32;

            //byte 80 bill payment indicator, not applicable - space fill
            p74v[80] = 32;

            //bytes 81 - 82 action code
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(actionCode), 0, p74v, 81, 2);

            //space fill
            p74v[83] = 32;

            return p74v;
        }

        private byte[] GetCVVRequest()
        {
            //if not cvv is present then don't do CVV checking
            // STORED CREDENTIAL ADD -- Remove FR Segment with CVV if transaction is recurring as per PCI compliance
            // PXP-7188 Fady Massoud               
            if (string.IsNullOrEmpty(this._CreditCardTransaction.CardCVV2.Trim()) || this._CreditCardTransaction.RecurID > 0 || _CreditCardTransaction.IsRecurring ||
                // PXP-11102 Paysafe Compass Add Feature-Online Refund
                // Added by Fady Massoud 01-21-2020 as per FDR Report analysis  ("FR segment must not be present for Amex subsequent")
               (this._CreditCardTransaction.CardType == CardType.CT_307_AMEX_03_15 && (this._CreditCardTransaction.IsCITSubsequent || this._CreditCardTransaction.IsMITSubsequent)))
                return new byte[0];

            //Fraud Format Indicator FR - for CVV checking
            byte[] cvv = new byte[7];

            cvv[0] = 70; //F
            cvv[1] = 82; //R

            //Card Security Presence
            if (this._CreditCardTransaction.CardType == CardType.CT_307_AMEX_03_15)
            {
                cvv[2] = 32; //space
            }
            else
            {
                cvv[2] = 49; //1
            }

            //card security value (CVV)
            if (IsAlphaNumericSpace(this._CreditCardTransaction.CardCVV2.Trim(), 4))
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.CardCVV2.Trim().PadRight(4, ' ')), 0, cvv, 3, 4);
            else
                throw new CompassValidationException("Invalid CVV code.", 12004);

            return cvv;
        }

        private byte[] GetAVSRequest()
        {
            string zipCode = this._CreditCardTransaction.BillingZip.StripSpecialCharacterTrim();
            string address = this._CreditCardTransaction.BillingAddress.StripSpecialCharacterTrim();

            if (string.IsNullOrEmpty(zipCode))
            {
                return new byte[0];
            }
            else if (!string.IsNullOrEmpty(zipCode) && !string.IsNullOrEmpty(address))
            {
                //only use bill to address format if we have both billing zip and address
                //zipCode = zipCode.Replace("-", "");
                //if (zipCode.Length > 5)
                //{
                //    zipCode = string.Format("{0}-{1}", zipCode.Substring(0, 5), zipCode.Substring(5));
                //}

                //Bill to Address Format Indicator - for AVS checking
                byte[] avs = new byte[139];

                avs[0] = 65; //A
                avs[1] = 66; //B

                //byte 97 Telephone type
                avs[2] = 32; //space

                //bytes 98 - 111 telephone number: fill with spaces
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadRight(14, ' ')), 0, avs, 3, 14);

                //bytes 112 - 141 card holder name: fill with spaces
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadRight(30, ' ')), 0, avs, 17, 30);

                //truncate address if it's greater than 30 characters
                if (address.Length > 30)
                    address = address.Substring(0, 30);

                //bytes 142 - 171 address line 1
                if (IsAlphaNumericSpace(address, 30))
                    Buffer.BlockCopy(Encoding.ASCII.GetBytes(address.ToUpper().PadRight(30, ' ')), 0, avs, 47, 30);
                else
                    throw new CompassValidationException(string.Format("Invalid Billing Address [{0}].", this._CreditCardTransaction.BillingAddress.Trim()), 12006);

                //bytes 172 - 199 address line 2: fill with spaces
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadRight(28, ' ')), 0, avs, 77, 28);

                //bytes 200 - 201 country code: us by default
                avs[105] = 85; //U
                avs[106] = 83; //S

                //bytes 202 - 221 city
                //Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.BillingCity.PadRight(20, ' ')), 0, avs, 107, 20);
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadRight(20, ' ')), 0, avs, 107, 20);

                //bytes 222 - 223 state BUG ALERT: state needs to be 2 letter state code or else request will fail!
                //Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.BillingState.PadLeft(2, ' ')), 0, avs, 127, 2);
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadRight(2, ' ')), 0, avs, 127, 2);

                //bytes 224 - 233 postal code
                if (IsAlphaNumericSpace(zipCode, 10))
                    Buffer.BlockCopy(Encoding.ASCII.GetBytes(zipCode.PadRight(10, ' ')), 0, avs, 129, 10);
                else
                    throw new CompassValidationException(string.Format("Invalid Billing Zip Code [{0}].", this._CreditCardTransaction.BillingZip.Trim()), 12007);

                return avs;
            }
            else
            {
                //we only have a zip code so we're going to use Postal Code Only Address format
                //zipCode = zipCode.Replace("-", "");
                //if (zipCode.Length > 5)
                //{
                //    zipCode = string.Format("{0}-{1}", zipCode.Substring(0, 5), zipCode.Substring(5));
                //}

                byte[] avs = new byte[14];

                avs[0] = 65; //A
                avs[1] = 90; //Z

                //bytes 224 - 233 postal code
                if (IsAlphaNumericSpace(zipCode, 10))
                    Buffer.BlockCopy(Encoding.ASCII.GetBytes(zipCode.PadRight(10, ' ')), 0, avs, 2, 10);
                else
                    throw new CompassValidationException(string.Format("Invalid Billing Zip Code [{0}].", this._CreditCardTransaction.BillingZip.Trim()), 12007);

                //country code spaced filled
                avs[12] = 32;
                avs[13] = 32;

                return avs;
            }
        }

        private byte[] GetSoftMerchantRequest()
        {
            if (string.IsNullOrEmpty(this._CreditCardTransaction.DynamicDescriptor.Trim()))
                return new byte[0];

            //SOFT MERCHANT DESCRIPTOR
            byte[] dba = new byte[139];

            //format indicator
            dba[0] = 83; //S
            dba[1] = 77; //M

            //DBA
            if (IsSoftMerchantString(this._CreditCardTransaction.DynamicDescriptor.ToUpper().Trim(), 38))
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.DynamicDescriptor.ToUpper().Trim().PadRight(38, ' ')), 0, dba, 2, 38);
            else
                throw new CompassValidationException(string.Format("Invalid Soft Merchant Descriptor [{0}].", this._CreditCardTransaction.DynamicDescriptor.Trim()), 12005);

            //space fill the rest of the fields since they are optional

            //street
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.Merchant.BusinessAddress.PadRight(38, ' ')), 0, dba, 40, 38);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(38, ' ')), 0, dba, 40, 38);

            //city
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.Merchant.BusinessCity.PadRight(21, ' ')), 0, dba, 78, 21);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(21, ' ')), 0, dba, 78, 21);

            //state/region
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(3, ' ')), 0, dba, 99, 3);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(3, ' ')), 0, dba, 99, 3);

            //postal
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.Merchant.BusinessZip.PadRight(15, ' ')), 0, dba, 102, 15);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(15, ' ')), 0, dba, 102, 15);

            //3 letter iso country code
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes("USA"), 0, dba, 117, 3);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(3, ' ')), 0, dba, 117, 3);

            //merchant location id
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(15, ' ')), 0, dba, 120, 15);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(15, ' ')), 0, dba, 120, 15);

            //merchant category code
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(4, ' ')), 0, dba, 135, 4);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(4, ' ')), 0, dba, 135, 4);

            return dba;
        }

        private byte[] GetDCCRequest()
        {
            //Dynamic Currency Conversion format data 'DCY'
            return new byte[3] { 68, 67, 89 };
        }

        private byte[] GetTrackDataRequest()
        {
            string track2Data = this._CreditCardTransaction.TrackData2.Trim();

            //remove start sentinel ('%', ';') and end sentinel ('?') from track 2 data if it exists
            track2Data.Replace("%", "");
            track2Data.Replace(";", "");
            track2Data.Replace("?", "");

            if (!string.IsNullOrEmpty(track2Data))
            {
                //byte track length is 8 (format indicator data) + track 2 length
                byte[] track = new byte[8 + track2Data.Length];

                //format indicator
                track[0] = 82; //R
                track[1] = 51; //3

                //POS Capability Code
                track[2] = 50; //2 - magnetic stripe reader

                //POS Entry Mode - 90 = Entire magnetic stripe read and transmitted
                track[3] = 57; //9
                track[4] = 48; //0

                //Track Indicator
                track[5] = 50; //2 - track 2 data

                //Length Indicator
                Buffer.BlockCopy(Encoding.ASCII.GetBytes((track2Data.Length).ToString().PadLeft(2, '0')), 0, track, 6, 2);

                //track 2 data 
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(track2Data), 0, track, 8, track2Data.Length);

                return track;
            }

            return new byte[0];
        }

        private byte[] GetPriorAuthRequest()
        {
            byte[] pa = new byte[22];

            //Prior Auth Format Indicator
            pa[0] = 80; //P
            pa[1] = 65; //A

            //original response date in yymmdd
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.OriginalPostedDate.ToString("yyMMdd")), 0, pa, 2, 6);

            //auth code
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.AuthCode), 0, pa, 8, 6);

            //debit trace number, not applicable - space fill
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(8, ' ')), 0, pa, 14, 8);

            return pa;
        }

        private byte[] GetTPIDRequest()
        {
            byte[] tp = new byte[8];

            tp[0] = 84; //T
            tp[1] = 80; //P

            Buffer.BlockCopy(Encoding.ASCII.GetBytes(_TPPId), 0, tp, 2, 6);

            return tp;
        }

        /// <summary>
        /// PXP-11105 Fady Massoud
        /// OR  3 bytes  (Original Transaction Data )        
        /// </summary>
        /// <returns></returns>
        private byte[] GetORRequest()
        {
            byte[] or = new byte[0];

            switch (_CreditCardTransaction.CardType)
            {
                case CardType.CT_306_VISA_04_16:
                case CardType.CT_302_Discover_06_16:
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                case CardType.CT_315_MasterCard_07_16:
                    //case CardType.CT_307_AMEX_03_15:
                    if (_CreditCardTransaction.IsCIT || _CreditCardTransaction.IsMIT)
                    {
                        or = new byte[3];
                        or[0] = 79; // SEGMENT Indicator (OR) for 'O'
                        or[1] = 82; // SEGMENT Indicator (OR) for 'R'
                        or[2] = 89; // SEGMENT Indicator (OR) for 'Y'
                        // 'Y' for  Original Data Requested
                        // 'N' for Not Requesting for original data 
                    }
                    else
                    { // In case of Subsequent Original Transaction Request Segment with Initial Transaction ID  Length is 17 Bytes              
                        if (!string.IsNullOrEmpty(_CreditCardTransaction.InitialTransactionID))
                        {
                            string orRequest = string.Empty;
                            switch (_CreditCardTransaction.CardType)
                            {
                                case CardType.CT_306_VISA_04_16:
                                    orRequest = "VO";
                                    break;
                                case CardType.CT_302_Discover_06_16:
                                    orRequest = "DO";
                                    break;
                                case CardType.CT_305_MasterCard_05_16:
                                case CardType.CT_305_MasterCard_36_16:
                                case CardType.CT_315_MasterCard_07_16:
                                    orRequest = "BN";
                                    break;
                                default:
                                    break;
                            }
                            orRequest += _CreditCardTransaction.InitialTransactionID;

                            or = Encoding.ASCII.GetBytes(orRequest);
                        }
                    }
                    break;
                case CardType.CT_307_AMEX_03_15: // Not Applicable for Amex
                    break;
                default:
                    break;
            }
            return or;
        }

        /// <summary>
        /// Checking if SC is required for certain seneraios 
        /// </summary>
        /// <returns></returns>
        private bool CheckSCRequired()
        {
            bool SCRequired = true;
            switch (_CreditCardTransaction.CardType)
            {
                case CardType.CT_302_Discover_06_16:
                    // SC Record Not Required When Card is Discover & Transaction is Recurring
                    // For Recurring or Installment Discover transaction COF segment is not required.
                    SCRequired = (_CreditCardTransaction.RecurID > 0 || _CreditCardTransaction.IsRecurring) ? false : true;
                    break;
                case CardType.CT_307_AMEX_03_15:
                    // For All Transaction Type 
                    SCRequired = false;
                    break;
                default: break;
            }
            return SCRequired;
        }


        #region OLD SC Code
        /*
        /// <summary>
        /// Stored Credential  ( 3rd Party Request)
        /// PXP-10618 Fady Massoud 
        /// Bytes Equivalent site
        /// https://web.stanford.edu/class/cs101/bits-bytes.html
        /// Call this method For Action Codes for AU (Authorize) & VF (Verification) ONLY only in case of below
        /// MASTERCARD & VISA Transactions ONLY
        /// 1) Not Present (Unscheduled)
        /// 2) Not Present (Recurring)
        /// 3) Not Present (Installment)
        /// </summary>
        /// <returns></returns>        
        
         * private byte[] GetStoredCredentialRequest()
        {
            if (!CheckSCRequired())
                return new byte[0];

            byte[] sc = new byte[5];
            try
            {
                //Transaction Types
                // 1 = MOTO Indicator - Single Transaction mail/telephone 
                // 2 = Recurring Transactions
                // 3 = Installment Payment
                // 4 = Deferred Transaction
                // 5 = ECI Indicator - Secure Electronic Commerce
                // 6 = ECI Indicator - Non-Authenticated Electronic Commerce
                // 7 = ECI Indicator - Channel Encrypted
                // 8 = ECI Indicator - Non-Secure Electronice Commerce Transaction
                // I = IVR - Interactive Voice Response (Pinless Debit or TC MPs only)
                // R = Retail (Card Present) Indicator
                // X = Reauthorize Transaction/Amex Credential on File ( AX MOP only)

                // PAYSAFE SUPPORT ONLY 1,2,7 & R (retail)
                bool IsScheduled = false;

                if (_CreditCardTransaction.RecurID > 0 || _CreditCardTransaction.IsRecurring)
                {
                    IsScheduled = true;

                    if (string.IsNullOrEmpty(GetFirstTransIDForRecurringPayment(_CreditCardTransaction)))
                        _CreditCardTransaction.IsMIT = true;
                    else
                        _CreditCardTransaction.IsMITSubsequent = true;
                }
                else
                {
                    IsScheduled = false;
                    if (string.IsNullOrEmpty(GetFirstTransIDForCustomer(_CreditCardTransaction)))
                        _CreditCardTransaction.IsCIT = true;
                    else
                        _CreditCardTransaction.IsCITSubsequent = true;
                }
                sc[0] = 83; // SEGMENT Indicator (SC) for 'S'
                sc[1] = 67; // SEGMENT Indicator (SC) for 'C'

                // INITIATION INDICATOR
                if (_CreditCardTransaction.IsMIT || _CreditCardTransaction.IsMITSubsequent)
                {
                    // STORED CREDENTIAL INDICATOR
                    switch (_CreditCardTransaction.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                         //   sc[2] = _CreditCardTransaction.IsMITSubsequent ? (byte)83 : (byte)49;   // VISA always check (First Time) '1' is 49   if Subsequent so 'S' is 83
                         //   break;
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                            sc[2] = 83; // MasterCard Always Subsequent so 'S' is 83
                            break;

                        default:
                            return null;
                    }
                    sc[3] = 77; // (MIT) Merchant Initiated 'M'
                }
                else if (_CreditCardTransaction.IsCIT || _CreditCardTransaction.IsCITSubsequent)
                {
                    // STORED CREDENTIAL INDICATOR
                    switch (_CreditCardTransaction.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                            sc[2] = _CreditCardTransaction.IsCITSubsequent ? (byte)83 : (byte)49;   // VISA always check (First Time) '1' is 49   if Subsequent so 'S' is 83
                            break;
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                            sc[2] = 83; // MasterCard Always Subsequent so 'S' is 83
                            break;
                        default:
                            return null;
                    }
                    sc[3] = 67; // (CIT) Cardholder Initiated 'C'
                }

                //SCHEDULER INDICATOR
                // Scheduler Indicator for Scheduled  'S' 83  & UnScheduled 'U' is 85 
                // Using existing Recurring member
                sc[4] = IsScheduled ? (byte)83 : (byte)85;

            }
            catch (Exception ex)
            {
                throw new Exception();
            }
            //throw new NotImplementedException();                                  

            return sc;
        }
        /// <summary>
        /// Stored Credential 
        /// PXP-7188 Fady Massoud 
        /// TO be removed after nashville shelveset checkin 
        /// Aniruddha Kharait - 10/23/2018 1:56:42 PM
        /// [PXP-7371]-WH-PaymentXP and [PXP-7372]-RecurringCC and PXP[6979]-Nashville -CIT - MIT - Pass credential
        /// </summary>
        /// <param name="trans"></param>
        /// <returns></returns>
          private string GetFirstTransIDForCustomer(CreditCardTransaction trans)
        {
            string firstTransID = string.Empty;
            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["MerchantDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["MerchantDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_GetFirstTransIDForCustomer";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@CustomerID", trans.CustomerID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", trans.MerchantID));

                // Execute SQL
                object value = cmd.ExecuteScalar();
                if (value != null)
                    firstTransID = value.ToString();
                else
                    firstTransID = string.Empty;
            }
            catch (System.Data.SqlClient.SqlException)
            {
                firstTransID = "Failed";
            }
            catch (Exception aEx)
            {

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }
            return firstTransID;
        }

        private string GetFirstTransIDForRecurringPayment(CreditCardTransaction trans)
        {
            string firstTransID = string.Empty;
            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_GetFirstTransIDForRecurringPayment";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Recur_ID", trans.RecurID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", trans.MerchantID));

                // Execute SQL
                object value = cmd.ExecuteScalar();
                if (value != null)
                    firstTransID = value.ToString();
                else
                    firstTransID = string.Empty;
            }
            catch (System.Data.SqlClient.SqlException)
            {
                firstTransID = "Failed";
            }
            catch (Exception aEx)
            {

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }
            return firstTransID;
        }         
        */

        #endregion

        private byte[] GetSC_3rdPartyRequest()
        {
            if (!CheckSCRequired())
                return new byte[0];

            byte[] sc = new byte[5];
            try
            {
                //Transaction Types
                // 1 = MOTO Indicator - Single Transaction mail/telephone 
                // 2 = Recurring Transactions
                // 3 = Installment Payment
                // 4 = Deferred Transaction
                // 5 = ECI Indicator - Secure Electronic Commerce
                // 6 = ECI Indicator - Non-Authenticated Electronic Commerce
                // 7 = ECI Indicator - Channel Encrypted
                // 8 = ECI Indicator - Non-Secure Electronice Commerce Transaction
                // I = IVR - Interactive Voice Response (Pinless Debit or TC MPs only)
                // R = Retail (Card Present) Indicator
                // X = Reauthorize Transaction/Amex Credential on File ( AX MOP only)
                // PAYSAFE SUPPORT ONLY 1,2,7 & R (retail)                                                

                sc[0] = 83; // SEGMENT Indicator (SC) for 'S'
                sc[1] = 67; // SEGMENT Indicator (SC) for 'C'

                // INITIATION INDICATOR
                if (_CreditCardTransaction.IsMIT || _CreditCardTransaction.IsMITSubsequent)
                {
                    // STORED CREDENTIAL INDICATOR
                    switch (_CreditCardTransaction.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                        //   sc[2] = _CreditCardTransaction.IsMITSubsequent ? (byte)83 : (byte)49;   // VISA always check (First Time) '1' is 49   if Subsequent so 'S' is 83
                        //   break;
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                            sc[2] = 83; // MasterCard Always Subsequent so 'S' is 83
                            break;

                        default:
                            return null;
                    }
                    sc[3] = 77; // (MIT) Merchant Initiated 'M'
                }
                else if (_CreditCardTransaction.IsCIT || _CreditCardTransaction.IsCITSubsequent)
                {
                    // STORED CREDENTIAL INDICATOR
                    switch (_CreditCardTransaction.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                            sc[2] = _CreditCardTransaction.IsCITSubsequent ? (byte)83 : (byte)49;   // VISA always check (First Time) '1' is 49   if Subsequent so 'S' is 83
                            break;
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                            sc[2] = 83; // MasterCard Always Subsequent so 'S' is 83
                            break;
                        default:
                            return null;
                    }
                    sc[3] = 67; // (CIT) Cardholder Initiated 'C'
                }

                //SCHEDULER INDICATOR
                // Scheduler Indicator for Scheduled  'S' 83  & UnScheduled 'U' is 85 
                // Using existing Recurring member
                sc[4] = _CreditCardTransaction.IsScheduled ? (byte)83 : (byte)85;

            }
            catch (Exception ex)
            {
                throw new Exception();
            }
            //throw new NotImplementedException();                                  

            return sc;
        }
        private ResponseCC ParseResponse(byte[] responseData, long transId)
        {
            ResponseCC ccResponse = new ResponseCC();

            //copy transaction id to response object
            ccResponse.TransactionID = transId.ToString();

            //the response bytes must be a length of 84 without the carriage return EOF char
            if (responseData.Length < 84)
            {
                //set response codes for invalid response length
                return ccResponse;
            }

            string responseStr = System.Text.Encoding.ASCII.GetString(responseData);

            if (!responseStr.Substring(0, 4).Equals("T74V"))
            {
                //set response codes for invalid response
                return ccResponse;
            }

            //bytes 4 - 25 get echoed transaction id 
            ccResponse.ResponseTransactionID = responseStr.Substring(4, 22).Trim();

            //bytes 26 - 28 get response reason code
            ccResponse.ResponseCode = responseStr.Substring(26, 3).Trim();

            if (ccResponse.ResponseCode == "100")
            {
                ccResponse.StatusID = Constant.RESULT_SUCCESS;
            }
            else
            {
                ccResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
            }

            //bytes 29 - 34 response date: do not store for now

            //bytes 35 - 40 auth code
            ccResponse.AuthorizationCode = responseStr.Substring(35, 6).Trim();

            //bytes 41 - 42 avs response code
            ccResponse.AVSResponseCode = responseStr.Substring(41, 2).Trim();

            //byte 43 csv response code
            ccResponse.CVV2ResponseCode = responseStr.Substring(43, 1);

            //bytes 44 - 62 card/account number
            ccResponse.CardNumber = responseStr.Substring(44, 19).Trim();

            //bytes 63 - 66 exp date: do not store for now

            //bytes 69 - 70 recurring payments advice code (mc/mc diners only): do not store for now

            //byte 71 CAVV Response code
            ccResponse.CAVVResponseCode = responseStr.Substring(71, 1);

            //bytes 72 - 83 amount: do not store for now
            ccResponse.TransactionAmount = decimal.Parse(responseStr.Substring(72, 12)) / 100;

            //TO DO:need to figure out statusid and what constitues a successful status
            //PXP-11102 & PXP-11105:By Fady Massoud
            if (responseData.Length > 84)
            {
                if (responseStr.Substring(84, 2) == "VO")
                {
                    // Compass_online_Specs_v3_19.pdf Page. 172
                    ccResponse.ResponseTransactionID = responseStr.Substring(84, 17);
                    ccResponse.InitialTransactionID = responseStr.Substring(86, 15);
                    XPLogger.CompassLog.InfoFormat("Response Transaction ID For Visa {0}", responseStr.Substring(84, 17));
                }
                else if (responseStr.Substring(84, 2) == "DO")
                {
                    // Compass_online_Specs_v3_19.pdf Page. 95
                    ccResponse.ResponseTransactionID = responseStr.Substring(84, 29);
                    ccResponse.InitialTransactionID = responseStr.Substring(86, 27);
                    XPLogger.CompassLog.InfoFormat("Response Transaction ID & amount For Discover {0}", responseStr.Substring(84, 29));
                }
                else if (responseStr.Substring(84, 2) == "BN")
                {
                    // PXP-11102 & PXP-11105 Fady Massoud 01-15-2020   
                    // Adding right space filled to match requirment for BankNet Reference is 9 Length but we recieving 6 Length 
                    // Compass_online_Specs_v3_19.pdf Page. 193
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append(responseStr.Substring(86, 7));
                    sb.Append(responseStr.Substring(93).Trim().PadRight(9, ' '));
                    ccResponse.ResponseTransactionID = responseStr.Substring(84, 18);
                    ccResponse.InitialTransactionID = sb.ToString();
                    XPLogger.CompassLog.InfoFormat("Response BankNet Reference Number For MasterCard {0}", responseStr.Substring(84, 18));
                }
                else
                {
                    ccResponse.InitialTransactionID = string.Empty;
                }
            }
            else
            {
                ccResponse.InitialTransactionID = string.Empty;
            }

            return ccResponse;
        }

        private IRemoteCompassService GetRemoteObject()
        {
            string CLIENT_URL = this._CreditCardTransaction.Merchant.AuthPlatform.PostAddress;

            //CLIENT_URL = "http://10.10.80.91/CompassProxy/CompassService.svc";
            //CLIENT_URL = "http://10.10.80.92/CompassProxy/CompassService.svc";
            IRemoteCompassService remServerObj = null;

            try
            {
                XPLogger.CompassLog.InfoFormat("Retrieving remote CompassClient object from {0}......", CLIENT_URL);

                ChannelFactory<IRemoteCompassService> factory = new ChannelFactory<IRemoteCompassService>(new BasicHttpBinding(), new EndpointAddress(CLIENT_URL));

                remServerObj = factory.CreateChannel();

                XPLogger.CompassLog.Info("Remote CompassClient object instantiated.");
            }
            catch (Exception ex)
            {
                XPLogger.CompassLog.ErrorFormat("An Exception has occurred while retrieving remote CompassClient object: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                XPLogger.CompassLog.InfoFormat("Disabling Compass Proxy Platform Post ID [{0}]......", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);

                int result = this.SwitchPostAddress(this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID, false);

                if (result <= 0)
                {
                    XPLogger.CompassLog.FatalFormat("Unable to disable Compass Proxy Platform Post ID [{0}].", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);
                }
                else
                {
                    XPLogger.CompassLog.InfoFormat("Compass Proxy Platform Post ID [{0}] successfully disabled.", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);
                    XPLogger.EmailInfoLog.InfoFormat("Compass Proxy Platform Post ID {0} successfully disabled.", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);
                }
            }

            return remServerObj;
        }

        private static string GetMerchantOrderNumber(long transId, int size)
        {
            return transId.ToString().PadRight(size, ' ');
        }

        private static bool IsAlphaNumericSpace(string input, int maxSize)
        {
            //alphanumeric with spaces are allowed
            Regex r = new Regex(@"[\w\s]+$");

            return r.IsMatch(input) && input.Length <= maxSize;
        }

        private static bool IsNumericSpace(string input, int maxSize)
        {
            //numeric with spaces are allowed
            Regex r = new Regex(@"[0-9\s]+$");

            return r.IsMatch(input) && input.Length <= maxSize;
        }

        private static bool IsSoftMerchantString(string input, int maxSize)
        {
            Regex r = new Regex(@"([\w\s]|[\.\<\(\+\&\!\$\*\)\;\-\'\%_\>\?\:\#\@\\\~\=\""\{\}\^\[\]])+$");

            return r.IsMatch(input) && input.Length <= maxSize;
        }


        #endregion

        public ResponseCC Credit_Auth(TransTypeID transTypeID)
        {
            throw new NotImplementedException();
        }
    }
}
