using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
// PAYPAL BREADCRUMB
//using com.paypal.sdk.util;

namespace PaymentXP.BusinessObjects
{
    public class ResponseCC : Response
    {

        private string m_TransID = string.Empty;
        private string m_RecurID = string.Empty;
        private string m_ScheduleDescription = string.Empty;
        private string m_ScheduleDate = string.Empty;
        private string m_ReferenceNumber = string.Empty;
        private Decimal m_Amount;
        private DateTime m_PostedDate = DateTime.Now;
        private DateTime m_TransactionDate = DateTime.Now;
        private string m_Message = string.Empty;

        private string m_MerchantDBAName;
        private string m_MerchantAddress;
        private string m_MerchantZipCode;
        private string m_MerchantCity;
        private string m_MerchantState;
        private string m_MerchantPhoneNumber;
        private string m_URLPostback = string.Empty;
        private string m_Table14Data = string.Empty;
        private string m_ProductId = string.Empty;

        private string m_CardNumber = string.Empty;
        private string m_CustomerName = string.Empty;
        private string m_CustomerID = string.Empty;
        private string m_BillingFirstName = string.Empty;
        private string m_BillingLastName = string.Empty;
        private string m_BillingAddress = string.Empty;
        private string m_BillingCity = string.Empty;
        private string m_BillingState = string.Empty;
        private string m_BillingZip = string.Empty;
        private string m_BillingCountry = string.Empty;
        private string m_BillingPhone = string.Empty;
        private string m_BillingFax = string.Empty;
        private string m_BillingEmail = string.Empty;
        private string m_ProductDesc = string.Empty;

        private string m_RedirectUrl = string.Empty;

        private int m_TransStatusID;
        private string m_TransStatus = string.Empty;
        private string m_TransType = string.Empty;
        private string m_SettleDate = string.Empty;
        private string m_VoidDate = string.Empty;
        private string m_RefundDate = string.Empty;


        /// <summary>
        /// PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI
        /// 03/01/2019 
        /// Fady Massoud 
        /// </summary>        
        private string m_ProcessorResponseCode = String.Empty;
        private string m_ProcessorResponseMessage = String.Empty;
        private string m_AuthPlatformUID = String.Empty;
        public string ProcessorResponseCode
        {
            get { return m_ProcessorResponseCode; }
            set { m_ProcessorResponseCode = value; }
        }
        public string ProcessorResponseMessage
        {
            get { return m_ProcessorResponseMessage; }
            set { m_ProcessorResponseMessage = value; }
        }
        public string AuthPlatformUID
        {
            get { return m_AuthPlatformUID; }
            set { m_AuthPlatformUID = value; }
        }

        private string m_ShippingAddress = String.Empty;

        public string ShippingAddress
        {
            get { return m_ShippingAddress; }
            set { m_ShippingAddress = value; }
        }

        private string m_ShippingAddress2 = String.Empty;

        public string ShippingAddress2
        {
            get { return m_ShippingAddress2; }
            set { m_ShippingAddress2 = value; }
        }

        private string m_ShippingCity = String.Empty;

        public string ShippingCity
        {
            get { return m_ShippingCity; }
            set { m_ShippingCity = value; }
        }

        private string m_ShippingState = String.Empty;

        public string ShippingState
        {
            get { return m_ShippingState; }
            set { m_ShippingState = value; }
        }

        private string m_ShippingZip = String.Empty;

        public string ShippingZip
        {
            get { return m_ShippingZip; }
            set { m_ShippingZip = value; }
        }

        private string m_ShippingCountry = String.Empty;

        public string ShippingCountry
        {
            get { return m_ShippingCountry; }
            set { m_ShippingCountry = value; }
        }

        private string m_CustomInfo1 = String.Empty;

        public string CustomInfo1
        {
            get { return m_CustomInfo1; }
           // set { m_CustomInfo1 = value; }     

           set {m_CustomInfo1 = string.IsNullOrEmpty(value) ? string.Empty : value;}
        }
        private string m_CustomInfo2 = String.Empty;

        public string CustomInfo2
        {
            get { return m_CustomInfo2; }
            set { m_CustomInfo2 = value; }
        }
        private string m_CustomInfo3 = String.Empty;

        public string CustomInfo3
        {
            get { return m_CustomInfo3; }
            set { m_CustomInfo3 = value; }
        }
        private string m_CustomInfo4 = String.Empty;

        public string CustomInfo4
        {
            get { return m_CustomInfo4; }
            set { m_CustomInfo4 = value; }
        }
        private string m_CustomInfo5 = String.Empty;

        public string CustomInfo5
        {
            get { return m_CustomInfo5; }
            set { m_CustomInfo5 = value; }
        }
        private string m_CustomInfo6 = String.Empty;

        public string CustomInfo6
        {
            get { return m_CustomInfo6; }
            set { m_CustomInfo6 = value; }
        }
        private string m_CustomInfo7 = String.Empty;

        public string CustomInfo7
        {
            get { return m_CustomInfo7; }
            set { m_CustomInfo7 = value; }
        }
        private string m_CustomInfo8 = String.Empty;

        public string CustomInfo8
        {
            get { return m_CustomInfo8; }
            set { m_CustomInfo8 = value; }
        }
        private string m_CustomInfo9 = String.Empty;

        public string CustomInfo9
        {
            get { return m_CustomInfo9; }
            set { m_CustomInfo9 = value; }
        }
        private string m_CustomInfo10 = String.Empty;

        public string CustomInfo10
        {
            get { return m_CustomInfo10; }
            set { m_CustomInfo10 = value; }
        }
        private string m_CustomInfo11 = String.Empty;

        public string CustomInfo11
        {
            get { return m_CustomInfo11; }
            set { m_CustomInfo11 = value; }
        }
        private string m_CustomInfo12 = String.Empty;

        public string CustomInfo12
        {
            get { return m_CustomInfo12; }
            set { m_CustomInfo12 = value; }
        }
        private string m_CustomInfo13 = String.Empty;

        public string CustomInfo13
        {
            get { return m_CustomInfo13; }
            set { m_CustomInfo13 = value; }
        }
        private string m_CustomInfo14 = String.Empty;

        public string CustomInfo14
        {
            get { return m_CustomInfo14; }
            set { m_CustomInfo14 = value; }
        }
        private string m_CustomInfo15 = String.Empty;

        public string CustomInfo15
        {
            get { return m_CustomInfo15; }
            set { m_CustomInfo15 = value; }
        }
        private string m_CustomInfo16 = String.Empty;

        public string CustomInfo16
        {
            get { return m_CustomInfo16; }
            set { m_CustomInfo16 = value; }
        }
        private string m_CustomInfo17 = String.Empty;

        public string CustomInfo17
        {
            get { return m_CustomInfo17; }
            set { m_CustomInfo17 = value; }
        }
        private string m_CustomInfo18 = String.Empty;

        public string CustomInfo18
        {
            get { return m_CustomInfo18; }
            set { m_CustomInfo18 = value; }
        }
        private string m_CustomInfo19 = String.Empty;

        public string CustomInfo19
        {
            get { return m_CustomInfo19; }
            set { m_CustomInfo19 = value; }
        }
        private string m_CustomInfo20 = String.Empty;

        public string CustomInfo20
        {
            get { return m_CustomInfo20; }
            set { m_CustomInfo20 = value; }
        }


        private TransTypeID m_TransTypeID = TransTypeID.None;

        public TransTypeID TransTypeID
        {
            get { return m_TransTypeID; }
            set { m_TransTypeID = value; }
        }

        /// <summary>
        /// the URL the merchant needs to manually redirect to upon success. (typical for PayPal)
        /// </summary>
        public string RedirectUrl
        {
            get { return m_RedirectUrl; }
            set { m_RedirectUrl = value; }
        }

        public string TransactionID
        {
            get { return m_TransID; }
            set { m_TransID = value; }
        }

        public string RecurID
        {
            get { return m_RecurID; }
            set { m_RecurID = value; }
        }

        public string ReferenceNumber
        {
            get { return m_ReferenceNumber; }
            set { m_ReferenceNumber = value; }
        }

        public DateTime PostedDate
        {
            get { return m_PostedDate; }
            set { m_PostedDate = value; }
        }
        public DateTime TransactionDate
        {
            get { return m_TransactionDate; }
            set { m_TransactionDate = value; }
        }

        public string Message
        {
            get { return m_Message; }
            set { m_Message = value; }
        }

        public Decimal TransactionAmount
        {
            get { return m_Amount; }
            set { m_Amount = value; }
        }

        public string ScheduleDescription
        {
            get { return m_ScheduleDescription; }
            set { m_ScheduleDescription = value; }
        }

        public string ScheduleDate
        {
            get { return m_ScheduleDate; }
            set { m_ScheduleDate = value; }
        }
        private int m_StatusID = Constants.RESULT_UNKNOWN;
        //private int m_MerchantID = 0;
        //private long m_TransID = 0;
        private string m_BalanceAmount = "0";
        private string m_AuthCode = "0";
        private string m_ResponseCode = "";
        private string m_ResponseMessage = "";
        private string m_CVV2ResponseCode = "";
        private string m_CVV2ResponseMsg = "";
        private string m_CAVVResponseCode = "";
        private string m_CAVVResponseMsg = "";
        private string m_AVSResponseCode = "";
        private string m_AVSResponseMsg = "";
        private string m_HostMessage = "";
        private string m_HostResponseTime = "";
        private string m_ResponseTransID = "";
        private string m_AuthCharID = "";
        private string m_ValidationCode = "";
        private string m_MarketSpecData = "";
        private string m_MerchantData = "";
        private string m_Action = "";

        //private TrxInfo m_input = null;
        //private TrxRecurringInfo m_recurring = null;



        public int StatusID
        {
            get { return m_StatusID; }
            set { if (value > -1) m_StatusID = value; }
        }
        //public int MerchantID
        //{
        //    get { return m_MerchantID; }
        //    set { if (value > 0) m_MerchantID = value; }
        //}
        //public long TransID
        //{
        //    get { return m_TransID; }
        //    set { if (value > 0) m_TransID = value; }
        //}
        public string BalanceAmount
        {
            get { return m_BalanceAmount; }
            set { if (value != null && value.Length > 0) m_BalanceAmount = value; }
        }
        public string AuthorizationCode
        {
            get { return m_AuthCode; }
            set { if (value != null) m_AuthCode = value; }
        }
        public string ResponseCode
        {
            get { return m_ResponseCode; }
            set { if (value != null && value.Length > 0) m_ResponseCode = value; }
        }
        public string ResponseMessage
        {
            get { return m_ResponseMessage; }
            set { if (value != null && value.Length > 0) m_ResponseMessage = value; }
        }
        public string CVV2ResponseCode
        {
            get { return m_CVV2ResponseCode; }
            set { if (value != null && value.Length > 0) m_CVV2ResponseCode = value; }
        }
        public string CVV2ResponseMessage
        {
            get { return m_CVV2ResponseMsg; }
            set { if (value != null && value.Length > 0) m_CVV2ResponseMsg = value; }
        }
        public string CAVVResponseCode
        {
            get { return m_CAVVResponseCode; }
            set { if (value != null && value.Length > 0) m_CAVVResponseCode = value; }
        }
        public string CAVVResponseMessage
        {
            get { return m_CAVVResponseMsg; }
            set { if (value != null && value.Length > 0) m_CAVVResponseMsg = value; }
        }
        public string AVSResponseCode
        {
            get { return m_AVSResponseCode; }
            set { if (value != null && value.Length > 0) m_AVSResponseCode = value; }
        }
        public string AVSResponseMessage
        {
            get { return m_AVSResponseMsg; }
            set { if (value != null && value.Length > 0) m_AVSResponseMsg = value; }
        }

        public string HostMessage
        {
            get { return m_HostMessage; }
            set { if (value != null && value.Length > 0) m_HostMessage = value; }
        }
        public string HostResponseTime
        {
            get { return m_HostResponseTime; }
            set { if (value != null && value.Length > 0) m_HostResponseTime = value; }
        }
        public string ResponseTransactionID
        {
            get { return m_ResponseTransID; }
            set { m_ResponseTransID = value; }
        }
        public string AuthorizationCharID
        {
            get { return m_AuthCharID; }
            set { if (value != null && value.Length > 0) m_AuthCharID = value; }
        }
        public string ValidationCode
        {
            get { return m_ValidationCode; }
            set { if (value != null && value.Length > 0) m_ValidationCode = value; }
        }
        public string MarketSpecData
        {
            get { return m_MarketSpecData; }
            set { if (value != null && value.Length > 0) m_MarketSpecData = value; }
        }

        public string MerchantData
        {
            get { return m_MerchantData; }
            set { if (value != null && value.Length > 0) m_MerchantData = value; }
        }

        public string Action
        {
            get { return m_Action; }
            set { m_Action = value; }
        }



        public string MerchantDBAName
        {
            get { return m_MerchantDBAName == null ? string.Empty : m_MerchantDBAName; }
            set { if (value != null && value.Length > 0) m_MerchantDBAName = value; }
        }

        public string MerchantAddress
        {
            get { return m_MerchantAddress == null ? string.Empty : m_MerchantAddress; }
            set { if (value != null && value.Length > 0) m_MerchantAddress = value; }
        }

        public string MerchantZipCode
        {
            get { return m_MerchantZipCode == null ? string.Empty : m_MerchantZipCode; }
            set { if (value != null && value.Length > 0) m_MerchantZipCode = value; }
        }

        public string MerchantCity
        {
            get { return m_MerchantCity == null ? string.Empty : m_MerchantCity; }
            set { if (value != null && value.Length > 0) m_MerchantCity = value; }
        }

        public string MerchantState
        {
            get { return m_MerchantState == null ? string.Empty : m_MerchantState; }
            set { if (value != null && value.Length > 0) m_MerchantState = value; }
        }

        public string MerchantPhoneNumber
        {
            get { return m_MerchantPhoneNumber == null ? string.Empty : m_MerchantPhoneNumber; }
            set { if (value != null && value.Length > 0) m_MerchantPhoneNumber = value; }
        }

        public string URLPostback
        {
            get { return this.m_URLPostback; }
            set { this.m_URLPostback = value; }
        }

        public string Table14Data
        {
            get { return this.m_Table14Data; }
            set { this.m_Table14Data = value; }
        }

        public string ProductId
        {
            get { return this.m_ProductId; }
            set { this.m_ProductId = value; }
        }

        public string CardNumber
        {
            get { return this.m_CardNumber; }
            set { this.m_CardNumber = value; }
        }

        public string CustomerName
        {
            get { return m_CustomerName; }
            set { m_CustomerName = value; }
        }


        public string CustomerID
        {
            get { return m_CustomerID; }
            set { m_CustomerID = value; }
        }

        public string BillingFirstName
        {
            get
            {
                return m_BillingFirstName;
            }
            set
            {
                m_BillingFirstName = value;
            }
        }

        public string BillingLastName
        {
            get
            {
                return m_BillingLastName;
            }
            set
            {
                m_BillingLastName = value;
            }
        }

        public string BillingAddress
        {
            get
            {
                return m_BillingAddress;
            }
            set
            {

                m_BillingAddress = value;
            }
        }

        public string BillingCity
        {
            get
            {
                return m_BillingCity;
            }
            set
            {
                m_BillingCity = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingState
        {
            get
            {
                return m_BillingState;
            }
            set
            {
                m_BillingState = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingZip
        {
            get
            {
                return m_BillingZip;
            }
            set
            {
                //m_BillingZip = m_FDRutil.MakeIntoNumeric(value);
                m_BillingZip = value;
            }
        }

        public string BillingCountry
        {
            get
            {
                return m_BillingCountry;
            }
            set
            {
                m_BillingCountry = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingPhone
        {
            get
            {
                return m_BillingPhone;
            }
            set
            {
                m_BillingPhone = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingFax
        {
            get
            {
                return m_BillingFax;
            }
            set
            {
                m_BillingFax = value;
            }
        }

        public string BillingEmail
        {
            get
            {
                return m_BillingEmail;
            }
            set
            {
                m_BillingEmail = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public bool EncodeResponse { get; set; }

        public string GetTransactionResponse()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this.ToString());
            sb.Append(string.Format("TransTypeID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(((int)this.m_TransTypeID).ToString()) : ((int)this.m_TransTypeID).ToString()));
            sb.Append(string.Format("SettleDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_SettleDate) : this.m_SettleDate));
            sb.Append(string.Format("VoidDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_VoidDate) : this.m_VoidDate));
            sb.Append(string.Format("RefundDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_RefundDate) : this.m_RefundDate));
            sb.Append(string.Format("TransactionStatusID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(((int)this.m_TransStatusID).ToString()) : ((int)this.m_TransStatusID).ToString()));
            sb.AppendFormat("TransactionDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_TransactionDate.ToString()) : this.m_TransactionDate.ToString());

            /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
            if (this.m_AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Nashville)
            {
                sb.AppendFormat("ProcessorResponseCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ProcessorResponseCode) : this.m_ProcessorResponseCode);
                sb.AppendFormat("ProcessorResponseMessage={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ProcessorResponseMessage) : this.m_ProcessorResponseMessage);
            }  

            return sb.ToString();
        }

        public override string ToString()
        {

            Dictionary<string, string> diRet = new Dictionary<string, string>();

            switch (this.TransTypeID)
            {
                case TransTypeID.PayPalGet:
                case TransTypeID.PayPalDo:


                    diRet.Add("PostedDate", this.m_PostedDate.ToString());
                    diRet.Add("StatusID", m_StatusID.ToString());
                    diRet.Add("TransactionID", this.m_TransID);
                    diRet.Add("ReferenceNumber", m_ReferenceNumber);
                    diRet.Add("ResponseCode", m_ResponseCode);
                    diRet.Add("ResponseMessage", m_ResponseMessage);

                    // PAYPAL BREADCRUMB
                    //diRet.Add("Token", (this.m_ResponseData["TOKEN"] != null) ? this.m_ResponseData["TOKEN"] : "");
                    //diRet.Add("PayPalTransactionID", (this.m_ResponseData["TransactionID"] != null) ? this.m_ResponseData["TransactionID"] : this.m_ResponseTransID);
                    //diRet.Add("CheckoutStatus", (this.m_ResponseData["CHECKOUTSTATUS"] != null) ? this.m_ResponseData["CHECKOUTSTATUS"] : "");
                    //diRet.Add("TimeStamp", (this.m_ResponseData["TIMESTAMP"] != null) ? this.m_ResponseData["TIMESTAMP"] : "");
                    //diRet.Add("Ack", (this.m_ResponseData["ACK"] != null) ? this.m_ResponseData["ACK"] : "");
                    //diRet.Add("PayPalEmail", (this.m_ResponseData["EMAIL"] != null) ? this.m_ResponseData["EMAIL"] : "");
                    //diRet.Add("PayerID", (this.m_ResponseData["PAYERID"] != null) ? this.m_ResponseData["PAYERID"] : "");
                    //diRet.Add("PayerStatus", (this.m_ResponseData["PAYERSTATUS"] != null) ? this.m_ResponseData["PAYERSTATUS"] : "");
                    //diRet.Add("FirstName", (this.m_ResponseData["FIRSTNAME"] != null) ? this.m_ResponseData["FIRSTNAME"] : "");
                    //diRet.Add("LastName", (this.m_ResponseData["LASTNAME"] != null) ? this.m_ResponseData["LASTNAME"] : "");
                    //diRet.Add("CountryCode", (this.m_ResponseData["COUNTRYCODE"] != null) ? this.m_ResponseData["COUNTRYCODE"] : "");
                    //diRet.Add("ShipToName", (this.m_ResponseData["SHIPTONAME"] != null) ? this.m_ResponseData["SHIPTONAME"] : "");
                    //diRet.Add("ShippingAddress", (this.m_ResponseData["SHIPTOSTREET"] != null) ? this.m_ResponseData["SHIPTOSTREET"] : "");
                    //diRet.Add("ShippingCity", (this.m_ResponseData["SHIPTOCITY"] != null) ? this.m_ResponseData["SHIPTOCITY"] : "");
                    //diRet.Add("ShippingState", (this.m_ResponseData["SHIPTOSTATE"] != null) ? this.m_ResponseData["SHIPTOSTATE"] : "");
                    //diRet.Add("ShippingZipCode", (this.m_ResponseData["SHIPTOZIP"] != null) ? this.m_ResponseData["SHIPTOZIP"] : "");
                    //diRet.Add("ShippingCountry", (this.m_ResponseData["SHIPTOCOUNTRYCODE"] != null) ? this.m_ResponseData["SHIPTOCOUNTRYCODE"] : "");
                    //diRet.Add("ShipToCountryName", (this.m_ResponseData["SHIPTOCOUNTRYNAME"] != null) ? this.m_ResponseData["SHIPTOCOUNTRYNAME"] : "");
                    //diRet.Add("AddressStatus", (this.m_ResponseData["ADDRESSSTATUS"] != null) ? this.m_ResponseData["ADDRESSSTATUS"] : "");
                    //diRet.Add("Currency", (this.m_ResponseData["CURRENCYCODE"] != null) ? this.m_ResponseData["CURRENCYCODE"] : "");
                    //diRet.Add("TransactionAmount", (this.m_ResponseData["AMT"] != null) ? this.m_ResponseData["AMT"] : "");
                    //diRet.Add("ItemAmount", (this.m_ResponseData["ITEMAMT"] != null) ? this.m_ResponseData["ITEMAMT"] : "");
                    //diRet.Add("ShippingAmt", (this.m_ResponseData["SHIPPINGAMT"] != null) ? this.m_ResponseData["SHIPPINGAMT"] : "");
                    //diRet.Add("HandlingAmount", (this.m_ResponseData["HANDLINGAMT"] != null) ? this.m_ResponseData["HANDLINGAMT"] : "");
                    //diRet.Add("TaxAmount", (this.m_ResponseData["TAXAMT"] != null) ? this.m_ResponseData["TAXAMT"] : "");
                    //diRet.Add("NotifyUrl", (this.m_ResponseData["NOTIFYURL"] != null) ? this.m_ResponseData["NOTIFYURL"] : "");
                    //diRet.Add("InsuranceAmount", (this.m_ResponseData["INSURANCEAMT"] != null) ? this.m_ResponseData["INSURANCEAMT"] : "");
                    //diRet.Add("ShippingDiscountAmount", (this.m_ResponseData["SHIPDISCAMT"] != null) ? this.m_ResponseData["SHIPDISCAMT"] : "");

                    //int item_counter = 0;
                    //string str_counter = "";

                    // PAYPAL BREADCRUMB
                    //if (this.m_ResponseData["L_NAME0"] != null)
                    //{
                    //    bool in_loop = true;

                    //    while (in_loop)
                    //    {
                    //        str_counter = item_counter.ToString();

                    //        diRet.Add("ItemName" + str_counter, (this.m_ResponseData["L_NAME" + str_counter] != null) ? this.m_ResponseData["L_NAME" + str_counter] : "");
                    //        diRet.Add("ItemNumber" + str_counter, (this.m_ResponseData["L_NUMBER" + str_counter] != null) ? this.m_ResponseData["L_NUMBER" + str_counter] : "");
                    //        diRet.Add("ItemQty" + str_counter, (this.m_ResponseData["L_QTY" + str_counter] != null) ? this.m_ResponseData["L_QTY" + str_counter] : "");
                    //        diRet.Add("ItemAmt" + str_counter, (this.m_ResponseData["L_AMT" + str_counter] != null) ? this.m_ResponseData["L_AMT" + str_counter] : "");
                    //        diRet.Add("ItemDesc" + str_counter, (this.m_ResponseData["L_DESC" + str_counter] != null) ? this.m_ResponseData["L_DESC" + str_counter] : "");

                    //        // peek ahead, if nothing fond, then break out of loop.
                    //        in_loop = (this.m_ResponseData["L_NAME" + ++item_counter] != null) ? true : false;
                    //    }
                    //}

                    //diRet.Add("InsuranceOptionOffered", (this.m_ResponseData["PAYMENTREQUEST_0_INSURANCEOPTIONOFFERED"] != null) ? this.m_ResponseData["PAYMENTREQUEST_0_INSURANCEOPTIONOFFERED"] : "");
                    //diRet.Add("ErrorCode", (this.m_ResponseData["PAYMENTREQUESTINFO_0_ERRORCODE"] != null) ? this.m_ResponseData["PAYMENTREQUESTINFO_0_ERRORCODE"] : "");

                    return CommonUtility.Util.DictToUrl(diRet);


                default:

                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat("PostedDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_PostedDate.ToString()) : this.m_PostedDate.ToString());
                    sb.AppendFormat("StatusID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_StatusID.ToString()) : this.m_StatusID.ToString());
                    sb.AppendFormat("TransactionID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_TransID) : this.m_TransID);
                    sb.AppendFormat("ReferenceNumber={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ReferenceNumber) : this.m_ReferenceNumber);
                    sb.AppendFormat("TransactionAmount={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_Amount.ToString("#0.00")) : this.m_Amount.ToString("#0.00"));
                    sb.AppendFormat("AuthorizationCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_AuthCode) : this.m_AuthCode);
                    /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                    if (this.m_AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Nashville)
                    {
                        sb.AppendFormat("ProcessorResponseCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ProcessorResponseCode) : this.m_ProcessorResponseCode);
                        sb.AppendFormat("ProcessorResponseMessage={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ProcessorResponseMessage) : this.m_ProcessorResponseMessage);
                        //Added by Chandra for PXP-9878
                        sb.AppendFormat("InitialTransactionID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_InitialTransactionID) : this.m_InitialTransactionID);
                    }
                    //PXP-11102 & PXP-11105 by Asheesh
                    if (this.m_AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass)
                    {
                        sb.AppendFormat("InitialTransactionID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_InitialTransactionID) : this.m_InitialTransactionID);
                    } 
                    sb.AppendFormat("ResponseCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ResponseCode) : this.m_ResponseCode);
                    sb.AppendFormat("ResponseMessage={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ResponseMessage) : this.m_ResponseMessage);
                    sb.AppendFormat("CVV2ResponseCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CVV2ResponseCode) : this.m_CVV2ResponseCode);
                    sb.AppendFormat("CVV2ResponseMessage={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CVV2ResponseMsg) : this.m_CVV2ResponseMsg);
                    sb.AppendFormat("AVSResponseCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_AVSResponseCode) : this.m_AVSResponseCode);
                    sb.AppendFormat("AVSResponseMessage={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_AVSResponseMsg) : this.m_AVSResponseMsg);
                    sb.AppendFormat("URLPostback={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_URLPostback) : this.m_URLPostback);
                    sb.AppendFormat("Table14Data={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_Table14Data) : this.m_Table14Data);
                    sb.AppendFormat("CardNumber={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CardNumber) : this.m_CardNumber);
                    sb.AppendFormat("CustomerName={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomerName) : this.m_CustomerName);
                    sb.AppendFormat("BillingNameFirst={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingFirstName) : this.m_BillingFirstName);
                    sb.AppendFormat("BillingNameLast={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingLastName) : this.m_BillingLastName);
                    sb.AppendFormat("BillingAddress={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingAddress) : this.m_BillingAddress);
                    sb.AppendFormat("BillingCity={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingCity) : this.m_BillingCity);
                    sb.AppendFormat("BillingState={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingState) : this.m_BillingState);
                    sb.AppendFormat("BillingZipCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingZip) : this.m_BillingZip);
                    sb.AppendFormat("BillingCountry={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingCountry) : this.m_BillingCountry);
                    sb.AppendFormat("BillingPhone={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingPhone) : this.m_BillingPhone);
                    sb.AppendFormat("BillingFax={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingFax) : this.m_BillingFax);
                    sb.AppendFormat("BillingEmail={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_BillingEmail) : this.m_BillingEmail);
                    sb.AppendFormat("CustomerID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomerID) : this.m_CustomerID);
                    sb.AppendFormat("ProductDescription={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ProductDesc) : this.m_ProductDesc);
                    sb.AppendFormat("Action={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_Action) : this.m_Action);
                    sb.AppendFormat("RedirectUrl={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_RedirectUrl) : this.m_RedirectUrl);
                    sb.AppendFormat("ShippingAddress1={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingAddress) : this.m_ShippingAddress);
                    sb.AppendFormat("ShippingAddress2={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingAddress2) : this.m_ShippingAddress2);
                    sb.AppendFormat("ShippingCity={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingCity) : this.m_ShippingCity);
                    sb.AppendFormat("ShippingState={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingState) : this.m_ShippingState);
                    sb.AppendFormat("ShippingZipCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingZip) : this.m_ShippingZip);
                    sb.AppendFormat("ShippingCountry={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingCountry) : this.m_ShippingCountry);
                    sb.AppendFormat("CustomInfo1={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo1) : this.m_CustomInfo1);
                    sb.AppendFormat("CustomInfo2={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo2) : this.m_CustomInfo2);
                    sb.AppendFormat("CustomInfo3={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo3) : this.m_CustomInfo3);
                    sb.AppendFormat("CustomInfo4={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo4) : this.m_CustomInfo4);
                    sb.AppendFormat("CustomInfo5={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo5) : this.m_CustomInfo5);
                    sb.AppendFormat("CustomInfo6={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo6) : this.m_CustomInfo6);
                    sb.AppendFormat("CustomInfo7={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo7) : this.m_CustomInfo7);
                    sb.AppendFormat("CustomInfo8={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo8) : this.m_CustomInfo8);
                    sb.AppendFormat("CustomInfo9={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo9) : this.m_CustomInfo9);
                    sb.AppendFormat("CustomInfo10={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo10) : this.m_CustomInfo10);
                    sb.AppendFormat("CustomInfo11={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo11) : this.m_CustomInfo11);
                    sb.AppendFormat("CustomInfo12={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo12) : this.m_CustomInfo12);
                    sb.AppendFormat("CustomInfo13={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo13) : this.m_CustomInfo13);
                    sb.AppendFormat("CustomInfo14={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo14) : this.m_CustomInfo14);
                    sb.AppendFormat("CustomInfo15={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo15) : this.m_CustomInfo15);
                    sb.AppendFormat("CustomInfo16={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo16) : this.m_CustomInfo16);
                    sb.AppendFormat("CustomInfo17={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo17) : this.m_CustomInfo17);
                    sb.AppendFormat("CustomInfo18={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo18) : this.m_CustomInfo18);
                    sb.AppendFormat("CustomInfo19={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo19) : this.m_CustomInfo19);
                    sb.AppendFormat("CustomInfo20={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CustomInfo20) : this.m_CustomInfo20);
                    
                    //Code added for PXP-14473
                    string CRMSubscriptionStartDate = string.Empty;
                    string CRMSubscriptionAmount = string.Empty;
                    string CRMSubscriptionSecondaryBillingDate = string.Empty;
                    string CRMSubscriptionUnitCost = string.Empty;
                    string CRMSubscriptionTrialStartDate = string.Empty;
                    string CRMSubscriptionTrialEndDate = string.Empty;

                    if (this.m_CRMSubscriptionStartDate != DateTime.MinValue)
                        CRMSubscriptionStartDate = this.m_CRMSubscriptionStartDate.ToString("yyyy-MM-dd");

                    if (this.m_CRMSubscriptionAmount != 0)
                        CRMSubscriptionAmount = this.m_CRMSubscriptionAmount.ToString("#0.00");

                    if (this.m_CRMSubscriptionSecondaryBillingDate != DateTime.MinValue)
                        CRMSubscriptionSecondaryBillingDate = this.m_CRMSubscriptionSecondaryBillingDate.ToString("yyyy-MM-dd");

                    if (this.m_CRMSubscriptionUnitCost != 0)
                        CRMSubscriptionUnitCost = this.m_CRMSubscriptionUnitCost.ToString("#0.00");

                    if (this.m_CRMSubscriptionTrialStartDate != DateTime.MinValue)
                        CRMSubscriptionTrialStartDate = this.m_CRMSubscriptionTrialStartDate.ToString("yyyy-MM-dd");

                    if (this.m_CRMSubscriptionTrialEndDate != DateTime.MinValue)
                        CRMSubscriptionTrialEndDate = this.m_CRMSubscriptionTrialEndDate.ToString("yyyy-MM-dd");

                    sb.AppendFormat("ShippingNameFirst={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingFirstName) : this.m_ShippingFirstName);
                    sb.AppendFormat("ShippingNameLast={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ShippingLastName) : this.m_ShippingLastName);
                    sb.AppendFormat("SubscriptionCancelUrl={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_SubscriptionCancelUrl) : this.m_SubscriptionCancelUrl);
                    sb.AppendFormat("GatewayTransID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_GatewayTransID) : this.m_GatewayTransID);
                    sb.AppendFormat("GatewayTrialTransID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_GatewayTrialTransID) : this.m_GatewayTrialTransID);
                    sb.AppendFormat("CRMSubscriptionId={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CRMSubscriptionId) : this.m_CRMSubscriptionId);
                    sb.AppendFormat("CRMOrderID={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CRMOrderID) : this.m_CRMOrderID);
                    sb.AppendFormat("CRMSubscriptionStartDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(CRMSubscriptionStartDate) : CRMSubscriptionStartDate);
                    sb.AppendFormat("CRMSubscriptionAmount={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(CRMSubscriptionAmount) : CRMSubscriptionAmount);
                    sb.AppendFormat("CRMSubscriptionSecondaryBillingDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(CRMSubscriptionSecondaryBillingDate) : CRMSubscriptionSecondaryBillingDate);
                    sb.AppendFormat("CRMSubscriptionUnitCost={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(CRMSubscriptionUnitCost) : CRMSubscriptionUnitCost);
                    sb.AppendFormat("CRMSubscriptionItemQuantity={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_CRMSubscriptionItemQuantity) : this.m_CRMSubscriptionItemQuantity);
                    sb.AppendFormat("CRMSubscriptionTrialStartDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(CRMSubscriptionTrialStartDate) : CRMSubscriptionTrialStartDate);
                    sb.AppendFormat("CRMSubscriptionTrialEndDate={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(CRMSubscriptionTrialEndDate) : CRMSubscriptionTrialEndDate);
                    sb.AppendFormat("ConsentId={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ConsentId) : this.m_ConsentId);
                    sb.AppendFormat("ConsentStatus={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ConsentStatus) : this.m_ConsentStatus);
                    sb.AppendFormat("ConsentStatusMessage={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.m_ConsentStatusMessage) : this.m_ConsentStatusMessage);
                    sb.AppendFormat("MerchantAdviceCode={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.MerchantAdviceCode) : this.MerchantAdviceCode);
                    sb.AppendFormat("MACRecommendation={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(this.MACRecommendation) : this.MACRecommendation);
                    //End Code added for PXP-14473
                    //Ani: DM-4385
                    sb.AppendFormat("IsStoredCredentialEnabled={0}&",  this.m_IsStoredCredentialEnabled);


                    if (!string.IsNullOrEmpty(this.PartialAuthAmount))
                    {
                        decimal tmpPartialAuthAmount;
                        if (decimal.TryParse(this.PartialAuthAmount, out tmpPartialAuthAmount))
                        {
                            string responsePartialAuthAmount = (tmpPartialAuthAmount / 100).ToString("#0.00");
                            sb.AppendFormat("PartiallyApprovedFor={0}&", (this.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(responsePartialAuthAmount) : responsePartialAuthAmount);
                        }
                    }                    

                    return sb.ToString();
            }
        }

        //public TrxInfo Input
        //{
        //    get { return m_input; }
        //    set { m_input = value; }
        //}
        //public TrxRecurringInfo Recurring
        //{
        //    get { return m_recurring; }
        //    set { m_recurring = value; }
        //}

        public string ProductDesc
        {
            get { return m_ProductDesc; }
            set { m_ProductDesc = value; }
        }

        // PAYPAL BREADCRUMB
        //#region PayPal

        //private NVPCodec m_ResponseData = null;

        //public NVPCodec ResponseData
        //{
        //    get { return m_ResponseData; }
        //    set { m_ResponseData = value; }
        //}


        //#endregion

        public int TransStatusID
        {
            set { m_TransStatusID = value; }
            get { return m_TransStatusID; }
        }

        public string TransStatus
        {
            get { return m_TransStatus; }
            set { m_TransStatus = value; }
        }

        public string TransType
        {
            get { return m_TransType; }
            set { m_TransType = value; }
        }

        public string SettleDate
        {
            get { return m_SettleDate; }
            set { m_SettleDate = value; }
        }

        public string VoidDate
        {
            get { return m_VoidDate; }
            set { m_VoidDate = value; }
        }

        public string RefundDate
        {
            get { return m_RefundDate; }
            set { m_RefundDate = value; }
        }



        private string _IsEnabled = "0";

        /// <summary>
        /// Is the CC Recurring Rule Enabled? 1 == yes, 0 == no
        /// </summary>
        public string IsEnabled
        {
            get { return _IsEnabled; }
            set { _IsEnabled = value; }
        }

        //Added by Chandra for PXP-9878
        private string m_InitialTransactionID;

        public string InitialTransactionID
        {
            get { return m_InitialTransactionID; }
            set { m_InitialTransactionID = value; }
        }


        /// <summary>
        /// New fields added for RapidConnect
        /// </summary>
        public string RCPOSData { get; set; }

        public string RCCardTransID { get; set; }

        public string RCBankNetData { get; set; }

        public string RCDiscNRID { get; set; }

        public string RCACIType { get; set; }

        public string RCOrigSTAN { get; set; }

        public string RCDiscProcCode { get; set; }

        public string RCDiscPOSEntry { get; set; }

        public string RCDiscRespCode { get; set; }

        public string RCDiscTransQualifier { get; set; }

        //Start code added for PXP-14473
        public string m_ShippingFirstName = string.Empty;

        public string ShippingFirstName
        {
            get
            {
                return this.m_ShippingFirstName;
            }
            set
            {
                this.m_ShippingFirstName = value;
            }

        }
        public string m_ShippingLastName = string.Empty;

        public string ShippingLastName
        {
            get
            {
                return this.m_ShippingLastName;
            }
            set
            {
                this.m_ShippingLastName = value;
            }

        }

        public string m_SubscriptionCancelUrl = string.Empty;

        public string SubscriptionCancelUrl
        {
            get
            {
                return this.m_SubscriptionCancelUrl;
            }
            set
            {
                this.m_SubscriptionCancelUrl = value;
            }

        }

        public string m_ConsentId = string.Empty;

        public string ConsentId
        {
            get
            {
                return this.m_ConsentId;
            }
            set
            {
                this.m_ConsentId = value;
            }

        }

        public string m_ConsentStatus = string.Empty;

        public string ConsentStatus
        {
            get
            {
                return this.m_ConsentStatus;
            }
            set
            {
                this.m_ConsentStatus = value;
            }

        }

        public string m_ConsentStatusMessage = string.Empty;

        public string ConsentStatusMessage
        {
            get
            {
                return this.m_ConsentStatusMessage;
            }
            set
            {
                this.m_ConsentStatusMessage = value;
            }

        }


        public string m_GatewayTransID = string.Empty;

        public string GatewayTransID
        {
            get
            {
                return this.m_GatewayTransID;
            }
            set
            {
                this.m_GatewayTransID = value;
            }

        }

        public string m_GatewayTrialTransID = string.Empty;

        public string GatewayTrialTransID
        {
            get
            {
                return this.m_GatewayTrialTransID;
            }
            set
            {
                this.m_GatewayTrialTransID = value;
            }

        }

        public string m_CRMSubscriptionId = string.Empty;

        public string CRMSubscriptionId
        {
            get
            {
                return this.m_CRMSubscriptionId;
            }
            set
            {
                this.m_CRMSubscriptionId = value;
            }

        }

        public string m_CRMOrderID = string.Empty;

        public string CRMOrderID
        {
            get
            {
                return this.m_CRMOrderID;
            }
            set
            {
                this.m_CRMOrderID = value;
            }

        }

        public DateTime m_CRMSubscriptionStartDate = DateTime.MinValue;

        public DateTime CRMSubscriptionStartDate
        {
            get
            {
                return this.m_CRMSubscriptionStartDate;
            }
            set
            {
                this.m_CRMSubscriptionStartDate = value;
            }

        }

        public decimal m_CRMSubscriptionAmount = 0;

        public decimal CRMSubscriptionAmount
        {
            get
            {
                return this.m_CRMSubscriptionAmount;
            }
            set
            {
                this.m_CRMSubscriptionAmount = value;
            }

        }

        public DateTime m_CRMSubscriptionSecondaryBillingDate = DateTime.MinValue;

        public DateTime CRMSubscriptionSecondaryBillingDate
        {
            get
            {
                return this.m_CRMSubscriptionSecondaryBillingDate;
            }
            set
            {
                this.m_CRMSubscriptionSecondaryBillingDate = value;
            }

        }

        public decimal m_CRMSubscriptionUnitCost = 0;

        public decimal CRMSubscriptionUnitCost
        {
            get
            {
                return this.m_CRMSubscriptionUnitCost;
            }
            set
            {
                this.m_CRMSubscriptionUnitCost = value;
            }

        }


        public string m_CRMSubscriptionItemQuantity = string.Empty;

        public string CRMSubscriptionItemQuantity
        {
            get
            {
                return this.m_CRMSubscriptionItemQuantity;
            }
            set
            {
                this.m_CRMSubscriptionItemQuantity = value;
            }

        }


        public DateTime m_CRMSubscriptionTrialStartDate = DateTime.MinValue;

        public DateTime CRMSubscriptionTrialStartDate
        {
            get
            {
                return this.m_CRMSubscriptionTrialStartDate;
            }
            set
            {
                this.m_CRMSubscriptionTrialStartDate = value;
            }

        }


        public DateTime m_CRMSubscriptionTrialEndDate = DateTime.MinValue;

        public DateTime CRMSubscriptionTrialEndDate
        {
            get
            {
                return this.m_CRMSubscriptionTrialEndDate;
            }
            set
            {
                this.m_CRMSubscriptionTrialEndDate = value;
            }

        }
        //End Code added for PXP-14473

        public string MerchantAdviceCode { get; set; }
        public string MACRecommendation { get; set; }
        
        public string PartialAuthAmount { get; set; }

        //Ani: DM-4385
        private bool m_IsStoredCredentialEnabled = false;
        public bool IsStoredCredentialEnabled
        {
            get
            {
                return this.m_IsStoredCredentialEnabled;
            }
            set
            {
                this.m_IsStoredCredentialEnabled = value;
            }
        }

    }
}

