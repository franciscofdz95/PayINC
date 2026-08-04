using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using PaymentXP.BusinessObjects.FDR;

using System.Globalization;
using PaymentXP.BusinessObjects.Logging;
//using com.paypal.sdk.profiles;
//using com.paypal.sdk.util;


namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class CreditCardTransaction : Transaction, iCreditCard
    {
        CreditCardTransaction CardTransactionClone = null;

        public string NMIPaysafeContinuitySecretKey = string.Empty;

        private FDRUtil m_FDRutil = new FDRUtil();

        public bool L2L3Qualified
        {
            get;
            set;
        }

        CardType m_CardType;
        //TransTypeID m_TransTypeID;
        TransTypeID m_OriginalTransTypeID;

        string m_TransTypeName = string.Empty;
        string m_CardNumber = string.Empty;
        string m_CardNumberMask = string.Empty;
        string m_CardExpDateMMYY = string.Empty;
        string m_CardAddress = string.Empty;
        string m_CardZipcode = string.Empty;
        string m_CardCVV2 = string.Empty;
        string m_TerminalID = string.Empty;
        string m_TerminalKey = string.Empty;
        string m_TermNo = string.Empty;
        string m_TrackData1 = string.Empty;
        string m_TrackData2 = string.Empty;
        int m_EntryMode;
        int m_EntryModeOriginal;
        ResponseCC m_TransactionResponse = new ResponseCC();

        string m_CustomerID = string.Empty;
        //int m_RecurID;
        string m_InstallmentTotalAmount = "0";
        string m_Currency = "840";
        string m_ClerkID = string.Empty;
        string m_SourceApp = string.Empty;
        string m_HostMsg = string.Empty;

        //string m_ApprovedURL = string.Empty;
        //string m_DeclinedURL = string.Empty;
        //string m_CallbackURL = string.Empty;
        string m_AuthPlatformUID = string.Empty;
        string m_PaymentMemo = string.Empty;
        string m_AuthCode = string.Empty;
        string m_ResponseCode = string.Empty;
        string m_RefundDate = string.Empty;
        string m_SettleDate = string.Empty;
        string m_SettleRequestDate = string.Empty;
        string m_POSEntryMode = string.Empty;
        string m_POSConditionCode = string.Empty;
        string m_MCTxnInitiatedIndicator = string.Empty;
        string m_AssocResponseCode = string.Empty;
        string m_POSConditionCodeDebit = string.Empty;
        string m_SicCode = string.Empty;

        //added for PXP-12931
        string m_VisaSicCode = string.Empty;

        //string m_ProductDesc = string.Empty;
        //string m_PurchaseCode = string.Empty;
        //string m_FreightAmount = "0";
        //string m_TaxAmount = "0";
        //string m_TaxIndicator = string.Empty;

        string m_ShipToCountryCode = "840";
        string m_ShipToPostalCode = string.Empty;
        string m_ShipFromPostalCode = string.Empty;
        string m_XID = string.Empty;
        string m_CAVV = string.Empty;
        string m_CashBack_Amount = "0";
        string m_Pin_Data = string.Empty;
        string m_Key_Serial_Number = string.Empty;
        string m_StoreID = string.Empty;
        string m_StoreKey = string.Empty;
        string m_ResponseTransID = string.Empty;
        string filePath = string.Empty;
        long m_OriginalTransID = 0;
        int m_OriginalTransStatusID;
        string m_OriginalSettleDateTime = string.Empty;

        int m_StatusID = 0;
        string m_DutyAmount = "0";
        string m_DiscountAmount = "0";
        string m_AlternateTaxAmount = "0";
        int m_LineItemCount = 0;
        string[] m_PurchaseLineItems;

        string m_ResponseAVSCode = string.Empty;
        string m_ResponseMsg = string.Empty;
        string m_ResponseCVV2Msg = string.Empty;
        string m_ResponseCAVVMsg = string.Empty;
        int m_UploadID = 0;

        string m_ResponseAVSDesc = string.Empty;
        string m_ResponseCVV2Desc = string.Empty;

        //byte[] m_Signature = null;
        string m_Signature = null;

        string m_HostIPAddress = string.Empty;

        string m_Table14Response = string.Empty;
        string m_TableMCResponse = string.Empty; //DM-3762 Emanuel
        string m_MarketSpecData = string.Empty;
        //string m_MerchantData = string.Empty;

        string m_BinCountryCode = string.Empty;
        bool m_IsPrepaidCard = false;

        string m_ValidationCode = string.Empty;
        string m_AuthCharID = string.Empty;

        string m_TableVIProductId = string.Empty;


        private string m_DynamicDescriptor = string.Empty;


        string m_VendorID = string.Empty;
        int? m_CRMID = null;
        string m_ProviderName = string.Empty;
        string m_SecretKeyMatch = "N";
        string m_SecretKey = string.Empty;

        string m_TransDate = string.Empty;
        public string TransDate
        {
            get { return m_TransDate; }
            set { m_TransDate = value; }
        }

        //Code added by Jesus Godinez for DM-2054
        DateTime m_TransmissionDate = DateTime.MinValue;

        public DateTime TransmissionDate
        {
            get { return m_TransmissionDate; }
            set { m_TransmissionDate = value; }
        }
        //End added by Jesus Godinez for DM-2054

        //PXP-9303 anuj
        string m_BillingMethod = string.Empty;
        public string BillingMethod
        {
            get { return m_BillingMethod.ToUpper(); }//code changes for PXP-14763 by koshlendra
            set { m_BillingMethod = value.ToUpper(); }//code changes for PXP-14763 by Koshlendra
        }

        //START: PXP-8888 By Ali Khan
        string m_CrmName = string.Empty;
        public string CrmName
        {
            get { return m_CrmName; }
            set { m_CrmName = value; }
        }

        string m_IsSecretKeyUsed = string.Empty;
        public string IsSecretKeyUsed
        {
            get { return m_IsSecretKeyUsed; }
            set { m_IsSecretKeyUsed = value; }
        }

        string m_InterlinkTransactionIdStr = string.Empty;
        public string InterlinkTransactionIdStr
        {
            get { return m_InterlinkTransactionIdStr; }
            set { m_InterlinkTransactionIdStr = value; }
        }

        string m_IsTokenUsedStr = string.Empty;
        public string IsTokenUsedStr
        {
            get { return m_IsTokenUsedStr; }
            set { m_IsTokenUsedStr = value; }
        }

        string m_PlatformID = string.Empty;
        public string PlatformID
        {
            get { return m_PlatformID; }
            set { m_PlatformID = value; }
        }

        bool m_IsNutraMerchant;
        public bool IsNutraMerchant
        {
            get { return m_IsNutraMerchant; }
            set { m_IsNutraMerchant = value; }
        }

        bool m_IsDataAvailableFromGateway;
        public bool IsDataAvailableFromGateway
        {
            get { return m_IsDataAvailableFromGateway; }
            set { m_IsDataAvailableFromGateway = value; }
        }
        //END: PXP-8888 By Ali Khan

        public string VendorID
        {
            get { return m_VendorID; }
            set { m_VendorID = value; }
        }

        //Code added by Jesus for DM-2402
        public int? CRMID
        {
            get { return m_CRMID; }
            set { m_CRMID = value; }
        }
        //End code added by Jesus for DM-2402

        public string ProviderName
        {
            get { return m_ProviderName; }
            set { m_ProviderName = value; }
        }

        public string SecretKeyMatch
        {
            get { return m_SecretKeyMatch; }
            set { m_SecretKeyMatch = value; }
        }

        public string SecretKey
        {
            get { return m_SecretKey; }
            set { m_SecretKey = value; }
        }

        // Added by Chandra for PXP-8428
        bool m_IsTokenUsed = false;

        public bool IsTokenUsed
        {
            get { return m_IsTokenUsed; }
            set { m_IsTokenUsed = value; }
        }

        public string DynamicDescriptor
        {
            get { return m_DynamicDescriptor; }
            set { m_DynamicDescriptor = value; }
        }

        string m_DeviceID = string.Empty;

        public string DeviceID
        {
            get { return m_DeviceID; }
            set { m_DeviceID = value; }
        }

        private bool m_PerformAuth = false;

        /// <summary>
        /// use primarily with AddCustomerCCCharge. if this is true, then it will peform an "authorization" instead of a charge.
        /// </summary>
        public bool PerformAuth
        {
            get { return m_PerformAuth; }
            set { m_PerformAuth = value; }
        }

        #region PayPal

        string m_PayPalPaymentAction = string.Empty;

        public string PayPalPaymentAction
        {
            get { return m_PayPalPaymentAction; }
            set { m_PayPalPaymentAction = value; }
        }

        string m_PayPalPayerID = string.Empty;

        public string PayPalPayerID
        {
            get { return m_PayPalPayerID; }
            set { m_PayPalPayerID = value; }
        }

        string m_ReviewUrl = string.Empty;

        /// <summary>
        /// This the the url that will process paypal Get/Do functions
        /// </summary>
        public string ReviewUrl
        {
            get { return m_ReviewUrl; }
            set { m_ReviewUrl = value; }
        }

        /// <summary>
        /// When in paypal login, clicking on cancel takes you here
        /// </summary>
        string m_CancelUrl = string.Empty;

        public string CancelUrl
        {
            get { return m_CancelUrl; }
            set { m_CancelUrl = value; }
        }


        string m_ReturnUrl = string.Empty;

        /// <summary>
        /// On the EnterPayment_Response page, this is the hyperlink that gets displayed near the top
        /// </summary>
        public string ReturnUrl
        {
            get { return m_ReturnUrl; }
            set { m_ReturnUrl = value; }
        }


        string m_PayPalToken = string.Empty;

        public string PayPalToken
        {
            get { return m_PayPalToken; }
            set { m_PayPalToken = value; }
        }

        string m_ErrorResult = string.Empty;

        public string ErrorResult
        {
            get { return m_ErrorResult; }
            set { m_ErrorResult = value; }
        }

        // PAYPAL BREADCRUMB
        //private NVPCodec m_encoder = null;

        //public NVPCodec Encoder
        //{
        //    get { return m_encoder; }
        //    set { m_encoder = value; }
        //}

        //private NVPCodec m_decoder = null;

        //public NVPCodec Decoder
        //{
        //    get { return m_decoder; }
        //    set { m_decoder = value; }
        //}

        private string m_HeaderImage = null;

        public string HeaderImage
        {
            get { return m_HeaderImage; }
            set { m_HeaderImage = value; }
        }

        private string m_LogoImage = null;

        public string LogoImage
        {
            get { return m_LogoImage; }
            set { m_LogoImage = value; }
        }

        private string m_CartBorderColor = null;

        public string CartBorderColor
        {
            get { return m_CartBorderColor; }
            set { m_CartBorderColor = value; }
        }

        private string m_PageStyle = null;

        public string PageStyle
        {
            get { return m_PageStyle; }
            set { m_PageStyle = value; }
        }


        private string m_AddrOverride = "";

        public string AddrOverride
        {
            get { return m_AddrOverride; }
            set { m_AddrOverride = value; }
        }

        private string m_NoShipping = "";

        public string NoShipping
        {
            get { return m_NoShipping; }
            set { m_NoShipping = value; }
        }


        private decimal m_HandlingAmount = 0;

        public decimal HandlingAmount
        {
            get { return m_HandlingAmount; }
            set { m_HandlingAmount = value; }
        }

        private decimal m_ItemAmount = 0;

        public decimal ItemAmount
        {
            get { return m_ItemAmount; }
            set { m_ItemAmount = value; }
        }
        private decimal m_InsuranceAmount = 0;

        public decimal InsuranceAmount
        {
            get { return m_InsuranceAmount; }
            set { m_InsuranceAmount = value; }
        }
        private decimal m_ShippingDiscountAmount = 0;

        public decimal ShippingDiscountAmount
        {
            get { return m_ShippingDiscountAmount; }
            set { m_ShippingDiscountAmount = value; }
        }
        private bool m_AllowNote = false;

        public bool AllowNote
        {
            get { return m_AllowNote; }
            set { m_AllowNote = value; }
        }
        private bool m_ForceAddress = false;

        public bool ForceAddress
        {
            get { return m_ForceAddress; }
            set { m_ForceAddress = value; }
        }


        #endregion

        private long m_PaymentTokenID = 0;

        public long PaymentTokenID
        {
            get { return m_PaymentTokenID; }
            set { m_PaymentTokenID = value; }
        }

        public CreditCardTransaction()
        {

        }

        public string Cardprod { get; set; }

        public string ValidationCode
        {
            get
            {
                return m_ValidationCode;
            }
            set
            {
                m_ValidationCode = value;
            }
        }

        public string AuthCharID
        {
            get
            {
                return m_AuthCharID;
            }
            set
            {
                m_AuthCharID = value;
            }
        }

        /* Getters and Setters*/
        public string Signature
        {
            get
            {
                return m_Signature;
            }
            set
            {
                m_Signature = value;
            }
        }

        public string TransTypeName
        {
            get
            {
                return m_TransTypeName;
            }
            set
            {
                m_TransTypeName = value;
            }
        }

        public string CardNumber
        {
            get
            {
                return m_CardNumber;
            }
            set
            {
                //check for track data;
                //
                //if (!string.IsNullOrEmpty(value))
                //{
                //    int indexcarot = value.IndexOf('^'
                //}

                m_CardNumber = value;
                m_CardType = Util.GetCardType2(m_CardNumber);
            }
        }

        public string CardNumberMask
        {
            get
            {
                return m_CardNumberMask;
            }
            set
            {
                m_CardNumberMask = value;
            }
        }

        public string CardExpDateMMYY
        {
            get
            {
                return m_CardExpDateMMYY;
            }
            set
            {
                // 2009-07-08 Per Marks request strip out other characters except numeric                
                m_CardExpDateMMYY = m_FDRutil.MakeIntoNumeric(value);
            }
        }

        public string TableVIProductId
        {
            get
            {
                return m_TableVIProductId;
            }
            set
            {
                m_TableVIProductId = value;
            }
        }

        /// <summary>
        /// Modified By: eluxa 02/26/2013
        /// CardExpDateYYMM is used primarily for international gateways like Borgun that require card expiration in YYMM format
        /// </summary>
        public string CardExpDateYYMM
        {
            get
            {
                //we're assuming that m_CardExpDateMMYY has a length of 4, if it doesn't then
                //we'll return an emtpy string
                if (this.m_CardExpDateMMYY.Length == 4)
                    return this.m_CardExpDateMMYY.Substring(2) + this.m_CardExpDateMMYY.Substring(0, 2);

                return "";
            }
        }

        private DateTime _OriginalPostedDate = DateTime.MinValue;

        /// <summary>
        /// Modified By: eluxa 02/27/2013
        /// Used primarily for Borgun gateway since borgun uses the original posted date to search original transactions
        /// </summary>
        public DateTime OriginalPostedDate
        {
            get { return this._OriginalPostedDate; }
            set { this._OriginalPostedDate = value; }
        }

        public string CardAddress
        {
            get
            {
                return m_CardAddress;
            }
            set
            {
                m_CardAddress = value;
            }
        }

        public string CardZipcode
        {
            get
            {
                return m_CardZipcode;
            }
            set
            {
                m_CardZipcode = value;
            }
        }

        public string CardCVV2
        {
            get
            {
                return m_CardCVV2;
            }
            set
            {
                m_CardCVV2 = m_FDRutil.MakeIntoNumeric(value);
            }
        }

        public CardType CardType
        {
            get
            {
                return m_CardType;
            }
            set
            {
                m_CardType = value;
            }
        }
        //public TransTypeID TransTypeID
        //{
        //    get
        //    {
        //        return m_TransTypeID;
        //    }
        //    set
        //    {
        //        m_TransTypeID = value;
        //    }
        //}

        public TransTypeID OriginalTransTypeID
        {
            get
            {
                return m_OriginalTransTypeID;
            }
            set
            {
                m_OriginalTransTypeID = value;
            }
        }

        public string TerminalID
        {
            get
            {
                return m_TerminalID;
            }
            set
            {
                m_TerminalID = value;
            }
        }

        public string TerminalKey
        {
            get
            {
                return m_TerminalKey;
            }
            set
            {
                m_TerminalKey = value;
            }
        }

        public string TermNo
        {
            get
            {
                return m_TermNo;
            }
            set
            {
                m_TermNo = value;
            }
        }

        public string TrackData1
        {
            get
            {
                return m_TrackData1;
            }
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    //m_TrackData2 = string.Empty;
                    m_TrackData1 = value;
                }
            }
        }

        public string TrackData2
        {
            get
            {
                return m_TrackData2;
            }
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    //m_TrackData1 = string.Empty;
                    m_TrackData2 = value;
                }

            }
        }

        public int EntryMode
        {
            get
            {
                return m_EntryMode;
            }
            set
            {
                m_EntryMode = value;
            }
        }

        public int EntryModeOriginal
        {
            get
            {
                return m_EntryModeOriginal;
            }
            set
            {
                m_EntryModeOriginal = value;
            }
        }

        public ResponseCC TransactionResponse
        {
            get { return m_TransactionResponse; }
            set { m_TransactionResponse = value; }
        }

        public string CustomerID
        {
            get { return m_CustomerID; }
            set { if (value != null) m_CustomerID = value; }
        }

        public string InstallmentTotalAmount
        {
            get { return m_InstallmentTotalAmount; }
            set { if (value != null && value.Length > 0) m_InstallmentTotalAmount = value; }
        }

        public string Currency
        {
            get { return m_Currency; }
            set { if (value != null) m_Currency = value; }
        }

        public string ClerkID
        {
            get { return m_ClerkID; }
            set { if (value != null) m_ClerkID = value; }
        }

        public string HostMsg { get { return m_HostMsg; } set { m_HostMsg = value; } }

        public string SourceApp
        {
            get { return m_SourceApp; }
            set { if (value != null) m_SourceApp = value; }
        }

        //public string ApprovedURL
        //{
        //    get { return m_ApprovedURL; }
        //    set
        //    {
        //        if (value != null && value.Length > 0)
        //            m_ApprovedURL = value;
        //        else
        //            if (filePath != "")
        //                m_ApprovedURL = Util.GetConfigValue(filePath, "ApprovedURL");
        //            else
        //                m_ApprovedURL = string.Empty;
        //    }
        //}
        //public string DeclinedURL
        //{
        //    get { return m_DeclinedURL; }
        //    set
        //    {
        //        if (value != null && value.Length > 0)
        //            m_DeclinedURL = value;
        //        else
        //            if (filePath != "")
        //                m_DeclinedURL = Util.GetConfigValue(filePath, "DeclinedURL");
        //            else
        //                m_DeclinedURL = string.Empty;
        //    }
        //}
        //public string CallbackURL
        //{
        //    get { return m_CallbackURL; }
        //    set
        //    {
        //        if (value != null && value.Length > 0)
        //            m_CallbackURL = value;
        //        else
        //            if (filePath != "")
        //                m_CallbackURL = Util.GetConfigValue(filePath, "CallbackURL");
        //            else
        //                m_DeclinedURL = string.Empty;
        //    }
        //}


        public string AuthPlatformUID { get { return m_AuthPlatformUID; } set { m_AuthPlatformUID = value; } }

        public string PaymentMemo
        {
            get { return m_PaymentMemo; }
            set { if (value != null) m_PaymentMemo = value; }
        }

        public string AuthCode
        {
            get { return m_AuthCode; }
            set { if (value != null) m_AuthCode = value; }
        }

        public string ResponseCode
        {
            get { return m_ResponseCode; }
            set { if (value != null) m_ResponseCode = value; }
        }

        public string RefundDate
        {
            get { return m_RefundDate; }
            set { if (value != null) m_RefundDate = value; }
        }

        public string SettleDate
        {
            get { return m_SettleDate; }
            set { if (value != null) m_SettleDate = value; }
        }

        public string SettleRequestDate
        {
            get { return m_SettleRequestDate; }
            set { if (value != null) m_SettleRequestDate = value; }
        }

        //DM-3240
        public string POSEntryMode
        {
            get { return m_POSEntryMode; }
            set { if (value != null) m_POSEntryMode = value; }
        }
        
        public string POSConditionCode
        {
            get { return m_POSConditionCode; }
            set { if (value != null) m_POSConditionCode = value; }
        }

        public string MCTxnInitiatedIndicator
        {
            get { return m_MCTxnInitiatedIndicator; }
            set { if (value != null) m_MCTxnInitiatedIndicator = value; }
        }

        public string AssocResponseCode
        {
            get { return m_AssocResponseCode; }
            set { if (value != null) m_AssocResponseCode = value; }
        }

        public string POSConditionCodeDebit
        {
            get { return m_POSConditionCodeDebit; }
            set { if (value != null) m_POSConditionCodeDebit = value; }
        }

        public string SicCode
        {
            get { return m_SicCode; }
            set { if (value != null) m_SicCode = value; }
        }

        //added for PXP-12931
        public string VisaSicCode
        {
            get { return m_VisaSicCode; }
            set { if (value != null) m_VisaSicCode = value; }
        }

        //public string PurchaseCode
        //{
        //    get { return m_PurchaseCode; }
        //    set { if (value != null) m_PurchaseCode = value; }
        //}
        public string ShipToCountryCode
        {
            get { return m_ShipToCountryCode; }
            set { if (value != null) m_ShipToCountryCode = value; }
        }

        public string ShipToPostalCode
        {
            get { return m_ShipToPostalCode; }
            set { if (value != null) m_ShipToPostalCode = value; }
        }

        public string ShipFromPostalCode
        {
            get { return m_ShipFromPostalCode; }
            set { if (value != null) m_ShipFromPostalCode = value; }
        }

        //public string TaxAmount
        //{
        //    get { return m_TaxAmount; }
        //    set { if (value != null && value.Length > 0) m_TaxAmount = value; }
        //}
        //public string TaxIndicator
        //{
        //    get { return m_TaxIndicator; }
        //    set { if (value != null) m_TaxIndicator = value; }
        //}
        public string XID
        {
            get { return m_XID; }
            set { if (value != null) m_XID = value; }
        }

        public string CAVV
        {
            get { return m_CAVV; }
            set { if (value != null) m_CAVV = value; }
        }

        public string CashBackAmount
        {
            get { return m_CashBack_Amount; }
            set { if (value != null && value.Length > 0) m_CashBack_Amount = value; }
        }

        public string PinData
        {
            get { return m_Pin_Data; }
            set { if (value != null) m_Pin_Data = value; }
        }

        public string KeySerialNumber
        {
            get { return m_Key_Serial_Number; }
            set { if (value != null) m_Key_Serial_Number = value; }
        }

        public string StoreID
        {
            get { return m_StoreID; }
            set { if (value != null) m_StoreID = value; }
        }

        public string StoreKey
        {
            get { return m_StoreKey; }
            set { if (value != null) m_StoreKey = value; }
        }

        public string ResponseTransID
        {
            get { return m_ResponseTransID; }
            set { if (value != null) m_ResponseTransID = value; }
        }

        public long OriginalTransID
        {
            get { return m_OriginalTransID; }
            set { if (value > 0) m_OriginalTransID = value; }
        }

        public int OriginalTransStatusID
        {
            get { return m_OriginalTransStatusID; }
            set { if (value > 0) m_OriginalTransStatusID = value; }
        }

        public string OriginalSettleDateTime
        {
            get { return this.m_OriginalSettleDateTime; }
            set { this.m_OriginalSettleDateTime = value; }
        }

        public int StatusID
        {
            get { return m_StatusID; }
            set { if (value > 0) m_StatusID = value; }
        }

        public string DutyAmount
        {
            get { return m_DutyAmount; }
            set { if (value != null && value.Length > 0) m_DutyAmount = value; }
        }

        public string DiscountAmount
        {
            get { return m_DiscountAmount; }
            set { if (value != null && value.Length > 0) m_DiscountAmount = value; }
        }

        //public string FreightAmount
        //{
        //    get { return m_FreightAmount; }
        //    set { if (value != null && value.Length > 0) m_FreightAmount = value; }
        //}
        public string AlternateTaxAmount
        {
            get { return m_AlternateTaxAmount; }
            set { if (value != null && value.Length > 0) m_AlternateTaxAmount = value; }
        }

        public int LineItemCount
        {
            get { return m_LineItemCount; }
            set { if (value > 0) m_LineItemCount = value; }
        }

        public string[] PurchaseLineItems
        {
            get { return m_PurchaseLineItems; }
            set { if (value != null) m_PurchaseLineItems = value; }
        }

        public string ResponseAVSDesc { get { return m_ResponseAVSDesc; } set { m_ResponseAVSDesc = value; } }
        public string ResponseCVV2Desc { get { return m_ResponseCVV2Desc; } set { m_ResponseCVV2Desc = value; } }
        public string ResponseAVSCode { get { return m_ResponseAVSCode; } set { m_ResponseAVSCode = value; } }
        public string ResponseMsg { get { return m_ResponseMsg; } set { m_ResponseMsg = value; } }


        public string ResponseCVV2Msg { get { return m_ResponseCVV2Msg; } set { m_ResponseCVV2Msg = value; } }
        public string ResponseCAVVMsg { get { return m_ResponseCAVVMsg; } set { m_ResponseCAVVMsg = value; } }
        public int UploadID { get { return m_UploadID; } set { m_UploadID = value; } }
        //public string ProductDesc { get { return m_ProductDesc; } set { m_ProductDesc = value; } }



        public string HostIPAddress
        {
            get { return this.m_HostIPAddress; }
            set { this.m_HostIPAddress = value; }
        }

        public string Table14Response
        {
            get { return this.m_Table14Response; }
            set { this.m_Table14Response = value; }
        }

        /// <summary>
        /// DM-3762 Emanuel
        /// </summary>
        public string TableMCResponse
        {
            get { return this.m_TableMCResponse; }
            set { this.m_TableMCResponse = value; }
        }

        public string MarketSpecData
        {
            get { return this.m_MarketSpecData; }
            set { this.m_MarketSpecData = value; }
        }

        //public string MerchantData
        //{
        //    get { return this.m_MerchantData; }
        //    set { this.m_MerchantData = value; }
        //}

        public string BinCountryCode
        {
            get { return this.m_BinCountryCode; }
            set { this.m_BinCountryCode = value; }
        }

        public bool IsPrepaidCard
        {
            get { return this.m_IsPrepaidCard; }
            set { this.m_IsPrepaidCard = value; }
        }

        /// <summary>
        /// holds response values for FXP filters
        /// </summary>
        private IDictionary<string, object> _FXPResponse = new Dictionary<string, object>();
        public IDictionary<string, object> FXPResponse
        {
            get { return this._FXPResponse; }
        }

        private bool _CardWhiteListed = false;

        /// <summary>
        /// Used for Card White List feature. If a credit card number is white listed the transaction will bypass
        /// Fraud XP rules with the exception of an incorrect CVV
        /// </summary>
        public bool CardWhiteListed
        {
            get { return this._CardWhiteListed; }
            set { this._CardWhiteListed = value; }
        }

        public string MerchantAdviceCode { get; set; }
        public string MACRecommendation { get; set; }

        /* Methods*/

        public void GetNamesFromTrack1(string track_1)
        {
            if (!string.IsNullOrEmpty(track_1)
                    && string.IsNullOrEmpty(this.BillingFirstName)
                    && string.IsNullOrEmpty(this.BillingLastName)
                    && string.IsNullOrEmpty(this.CustomerName)
                    )
            {
                string[] arr = track_1.Split(new char[] { '^' });

                if (arr.Length >= 2)
                {
                    string[] arrNames = arr[1].Split(new char[] { '/' });

                    if (arrNames.Length == 1)
                    {
                        this.BillingLastName = arrNames[0].Trim();
                        this.CustomerName = arrNames[0].Trim();
                    }
                    else if (arrNames.Length >= 2)
                    {
                        if (arrNames[1].Trim() == "")
                        {
                            this.BillingLastName = arrNames[0].Trim();
                            this.BillingFirstName = arrNames[0].Trim();
                        }
                        else
                        {
                            this.BillingFirstName = arrNames[1].Trim();
                            this.BillingLastName = arrNames[0].Trim();
                            this.CustomerName = this.BillingFirstName + " " + this.BillingLastName;
                        }
                    }
                }
            }
        }

        public bool ParseCardInfo(string account)
        {
            string orig_account = account;

            switch (this.TransTypeID)
            {
                case TransTypeID.CCCommTest:
                case TransTypeID.PayPalSale:
                case TransTypeID.PayPalAuth:
                case TransTypeID.PayPalCapture:
                case TransTypeID.PayPalVoid:
                case TransTypeID.PayPalCredit:
                    return true;

            }

            bool perform = true;

            account = account.Trim();

            string[] track1data;
            string[] track2data;

            // given the raw string off the card, parse it and figure out which track to use.
            try
            {
                string[] arrRawdata = account.Split(new char[] { '?' });

                if (arrRawdata.Length >= 2)
                {
                    string track_1 = "";
                    string track_2 = "";

                    for (int i = 0; i < arrRawdata.Length; i++)
                    {
                        if (arrRawdata[i].Contains("^"))
                        {
                            track_1 = arrRawdata[i];
                        }
                        else if (arrRawdata[i].Contains("="))
                        {
                            track_2 = arrRawdata[i];
                        }

                        if (track_1 != "" && track_2 != "")
                        {
                            // we want to only get the first occurrence of each. whatever happens down the line we dont care.
                            break;
                        }
                    }

                    // try and use track 2 data first, as this is preferred.
                    if (!string.IsNullOrEmpty(track_2))
                    {
                        account = track_2;
                    }
                    else if (!string.IsNullOrEmpty(track_1))
                    {
                        account = track_1;
                    }

                    // if track 1 data exists, then lets pull out the first/last name if we dont have one set.
                    // handle input name into system if using track 1. 
                    this.GetNamesFromTrack1(track_1);
                }
            }
            catch (Exception ex)
            {
                XPLogger.CCTrackLog.Info("ParseCardInfo() exception: " + ex.Message);
                XPLogger.CCTrackLog.Info("ParseCardInfo() account: " + account);
                XPLogger.CCTrackLog.Info("ParseCardInfo() orig_account: " + orig_account);
                XPLogger.CCTrackLog.Info("ParseCardInfo() stacktrace: " + ex.StackTrace);

                perform = false;
            }


            if (account.IndexOf("^") > 0)		// Check if track1
            {
                try
                {
                    account = account.Replace("%", "");
                    account = account.Replace("?", "");

                    track1data = account.Split('^');
                    this.CardNumber = track1data[0].Substring(1, track1data[0].Length - 1);

                    // get names from track 1 if no names are passed in.
                    this.GetNamesFromTrack1(account);

                    this.CardExpDateMMYY = track1data[2].Substring(2, 2) + track1data[2].Substring(0, 2);

                    this.TrackData1 = account;
                    this.EntryMode = Constants.ENTRYMODE_SWIPE;
                }
                catch (Exception ex)
                {
                    XPLogger.CCTrackLog.Info("ParseCardInfo() exception: " + ex.Message);
                    XPLogger.CCTrackLog.Info("ParseCardInfo() account: " + account);
                    XPLogger.CCTrackLog.Info("ParseCardInfo() orig_account: " + orig_account);
                    XPLogger.CCTrackLog.Info("ParseCardInfo() stacktrace: " + ex.StackTrace);

                    perform = false;

                }
            }
            else if (account.IndexOf("=") > 0)	// Check if track2
            {
                //;5500000000000004=10091010000067400000?

                try
                {
                    account = account.Replace(";", "");
                    //account = account.Replace("?", "");

                    // splits on the '?' char, always returning the first set.
                    account = account.Split(new char[] { '?' })[0];

                    track2data = account.Split('=');

                    this.CardNumber = track2data[0].ToString();
                    this.TrackData2 = account;

                    this.CardExpDateMMYY = track2data[1].Substring(2, 2) + track2data[1].Substring(0, 2);
                    this.EntryMode = Constants.ENTRYMODE_SWIPE;
                }
                catch (Exception ex)
                {
                    XPLogger.CCTrackLog.Info("ParseCardInfo() exception: " + ex.Message);
                    XPLogger.CCTrackLog.Info("ParseCardInfo() account: " + account);
                    XPLogger.CCTrackLog.Info("ParseCardInfo() orig_account: " + orig_account);
                    XPLogger.CCTrackLog.Info("ParseCardInfo() stacktrace: " + ex.StackTrace);

                    perform = false;
                }
            }
            else if (account.Length > 0)
            {
                this.EntryMode = Constants.ENTRYMODE_MANUAL;
                this.CardNumber = account;
            }

            if (perform)
            {
                //this.CardNumber = m_FDRutil.MakeIntoNumeric(this.CardNumber);
                //perform = this.ValidateCardNumber(this.CardNumber);

                perform = this.ValidateCardNumber(m_FDRutil.MakeIntoNumeric(this.CardNumber));
                if (!perform)
                {
                    this.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    this.TransactionResponse.ResponseCode = "503";

                }

                if (perform)
                {
                    perform = CommonUtility.Validation.IsValidCardExpDateMMYY(this.CardExpDateMMYY);
                    if (!perform)
                    {
                        this.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                        this.TransactionResponse.ResponseCode = "504";

                    }
                }

            }
            return perform;
        }

        public bool ValidateCardNumber(string CardNumber)
        {
            //Replace any character other than 0-9 with ""
            CardNumber = Regex.Replace(CardNumber, @"[^0-9]", "");
            int CardSize = CardNumber.Length;
            //Creditcard number length must be between 13 and 16
            if (CardSize >= 13 && CardSize <= 16)
            {
                int odd = 0;
                int even = 0;

                // Added the validation based on card length as also is failing for 14 digit card. 
                string cardFirstChar = CardNumber.Substring(0, 1);
                if (!((cardFirstChar == "4" && CardSize == 16)
                    || (cardFirstChar == "5" && CardSize == 16)
                    || (cardFirstChar == "2" && CardSize == 16)
                    || (CardNumber.Substring(0, 2) == "36" && CardSize == 16)
                    || (cardFirstChar == "3" && CardSize == 14)
                    || (cardFirstChar == "3" && CardSize == 15)
                    || (cardFirstChar == "3" && CardSize == 16)
                    || (cardFirstChar == "6" && CardSize == 16)
                    || (cardFirstChar == "4" && CardSize == 13))
                   )
                    return false;

                char[] CardNumberArray = new char[CardSize];
                //Read the creditcard number into an array
                CardNumberArray = CardNumber.ToCharArray();
                //Reverse the array
                Array.Reverse(CardNumberArray, 0, CardSize);
                //Multiply every second number by two and get the sum. Get the sum of the rest of the numbers.
                for (int i = 0; i < CardSize; i++)
                {
                    if (i % 2 == 0)
                    {
                        odd += (Convert.ToInt32(CardNumberArray.GetValue(i)) - 48);
                    }
                    else
                    {
                        int temp = (Convert.ToInt32(CardNumberArray[i]) - 48) * 2;
                        //if the value is greater than 9, substract 9 from the value
                        if (temp > 9)
                        {
                            temp = temp - 9;
                        }
                        even += temp;
                    }
                }
                if ((odd + even) % 10 == 0)
                {
                    this.CardNumber = CardNumber;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                this.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                this.TransactionResponse.ResponseCode = "503";

                return false;
            }
        }

        public override bool Validate()
        {
            bool perform = true;

            //perform = this.ValidateRequiredFields();

            perform = this.IsValidTransaction();

            if (perform)
            {


                if (this.Amount < 0)
                {
                    this.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    this.TransactionResponse.ResponseCode = "13";  //INVALID AMOUNT
                    perform = false;
                }

                if (this.Amount >= 100000)
                {
                    this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                    this.TransactionResponse.ResponseCode = "13";  //INVALID AMOUNT
                    perform = false;
                }


                switch (this.TransTypeID)
                {
                    //case TransTypeID.PayPalAuth:
                    //case TransTypeID.PayPalSale:

                    //    string clean_ppbid = CommonUtility.Util.if_s(this.PayPalBillingID);


                    //    switch (clean_ppbid)
                    //    {
                    //        case "":
                    //        case "1":
                    //        case "0":
                    //            break;
                    //        default:
                    //            this.TransactionResponse.ReferenceNumber = this.ReferenceNumber;
                    //            this.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                    //            this.TransactionResponse.ResponseMessage = "EnableBillingAgreement must either be 1 or 0 or empty.";
                    //            perform = false;
                    //            break;
                    //    }



                    //    break;

                    case TransTypeID.CCReturn:
                    case TransTypeID.CCReturnBlind:
                        if (!this.Merchant.AllowCredits)
                        {
                            this.TransactionResponse.ReferenceNumber = this.ReferenceNumber;
                            this.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            this.TransactionResponse.ResponseCode = "509";
                            perform = false;
                        }
                        break;
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCSettle:
                    case TransTypeID.CCCharge:
                    case TransTypeID.CCVoid:
                        if (!this.Merchant.AllowSales)
                        {
                            this.TransactionResponse.ReferenceNumber = this.ReferenceNumber;
                            this.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            this.TransactionResponse.ResponseCode = "514";
                            perform = false;
                        }
                        break;

                }

                /// <summary>
                /// Fady Massoud 03-02-2021
                /// PXP-16276
                /// </summary>
                switch (this.TransTypeID)
                {
                    case TransTypeID.CCCharge:
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCSettle: //CreditCardCapture
                    case TransTypeID.CCCaptureOnly:
                    case TransTypeID.CCRebill:
                    case TransTypeID.AddCustomerCCCharge:
                        if (this.Merchant.AllowSales && this.Merchant.AllowAmount && this.Amount < this.Merchant.MinAllowedAmount && String.Equals(this.VendorID.ToUpper(), Constants.CRM_Konnektive))
                        {
                            this.TransactionResponse.ReferenceNumber = this.ReferenceNumber;
                            this.TransactionResponse.StatusID = Constant.RESULT_SYSTEM_ERROR;
                            this.TransactionResponse.ResponseCode = Constant.ResponseCode_NOTALLOWED_AMOUNT;
                            this.TransactionResponse.ResponseMessage = Constant.ResponseMsg_NOTALLOWED_AMOUNT;
                            perform = false;
                        }
                        break;
                }
            }
            return perform;
        }

        //Chandra: PXP-15890
        public bool IsValidCardType()
        {
            bool perform = true;

            //for credit and credit reversal we do not validate this.
            switch (this.TransTypeID)
            {
                case TransTypeID.CCReturn:
                case TransTypeID.CCCreditReversal:
                case TransTypeID.CCReturnBlind:
                    return perform;
            }

            switch (this.CardType)
            {
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_15_16:
                case CardType.CT_305_MasterCard_36_16:

                    if (!this.Merchant.MasterCard)
                    {
                        this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                        this.TransactionResponse.ResponseCode = "503";
                        this.TransactionResponse.ResponseMessage = "INVALID CARD NUMBER";
                        this.IsCardTypeDisabled = true;
                        perform = false;
                    }

                    break;
                case CardType.CT_306_VISA_04_16:

                    if (!this.Merchant.Visa)
                    {
                        this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                        this.TransactionResponse.ResponseCode = "503";
                        this.TransactionResponse.ResponseMessage = "INVALID CARD NUMBER";
                        this.IsCardTypeDisabled = true;
                        perform = false;
                    }

                    break;
                case CardType.CT_302_Discover_06_16:

                    if (!this.Merchant.DiscoverNovus)
                    {
                        this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                        this.TransactionResponse.ResponseCode = "503";
                        this.TransactionResponse.ResponseMessage = "INVALID CARD NUMBER";
                        this.IsCardTypeDisabled = true;
                        perform = false;
                    }

                    break;
                case CardType.CT_307_AMEX_03_15:

                    if (!this.Merchant.AmexOP && !this.Merchant.AmericanExpress && !this.Merchant.AmexOB)
                    {
                        this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                        this.TransactionResponse.ResponseCode = "503";
                        this.TransactionResponse.ResponseMessage = "INVALID CARD NUMBER";
                        this.IsCardTypeDisabled = true;
                        perform = false;
                    }

                    break;
                default:

                    break;
            }

            return perform;
        }

        public bool IsValidTransaction()
        {
            string strError = string.Empty;
            bool bReturn = false;

            try
            {
                switch (this.TransTypeID)
                {
                    case TransTypeID.CCReturn:

                        if (this.Action.Contains("C"))
                        {
                            if (this.Action.Length > 3)
                            {
                                strError = "TRANSACTION HAS NOT SETTLED";
                                bReturn = false;
                            }
                            else
                                bReturn = true;
                        }
                        else
                        {
                            strError = "TRANSACTION HAS NOT SETTLED";
                            bReturn = false;
                        }


                        ////if (String.IsNullOrEmpty(this.VoidDate) && String.IsNullOrEmpty(this.RefundDate) && this.StatusID == 0)
                        ////{
                        ////    if ((this.OriginalTransTypeID == TransTypeID.CCSettle || this.OriginalTransTypeID == TransTypeID.CCCharge)) //&& this.SettleDate != "")
                        ////        bReturn = true;
                        ////}

                        break;
                    case TransTypeID.CCVoid:

                        if (this.Action.Contains("V") && this.Action.Length < 5)
                            bReturn = true;
                        else
                        {
                            strError = "CANNOT VOID TRANSACTION";
                            bReturn = false;
                        }
                        //if (String.IsNullOrEmpty(this.RefundDate) && String.IsNullOrEmpty(this.VoidDate) && String.IsNullOrEmpty(this.SettleDate) && String.IsNullOrEmpty(this.SettleRequestDate) && !String.IsNullOrEmpty(this.AuthCode) && this.AuthCode != "0" && this.StatusID == 0)
                        //{
                        //    if (this.OriginalTransTypeID == TransTypeID.CCCharge || this.OriginalTransTypeID == TransTypeID.CCAuthorize)
                        //        bReturn = true;
                        //    else
                        //        bReturn = false;
                        //}

                        break;

                    case TransTypeID.CCRebill:

                        if (String.IsNullOrEmpty(this.RefundDate) && String.IsNullOrEmpty(this.VoidDate) && this.OriginalTransTypeID == TransTypeID.CCCharge && this.StatusID == 0)
                        {
                            strError = "CANNOT REBILL TRANSACTION";
                            bReturn = true;
                        }

                        break;

                    case TransTypeID.CCSettle:
                        if (this.Action.Contains("S"))
                            bReturn = true;
                        else
                        {
                            strError = "CANNOT SETTLE TRANSACTION";
                            bReturn = false;
                        }

                        //if (String.IsNullOrEmpty(this.RefundDate) && String.IsNullOrEmpty(this.VoidDate) && String.IsNullOrEmpty(this.SettleDate) && string.IsNullOrEmpty(this.SettleRequestDate) && this.StatusID == 0)
                        //{
                        //    if ((this.OriginalTransTypeID == TransTypeID.CCAuthorize || this.OriginalTransTypeID == TransTypeID.DCAuthorize) && !String.IsNullOrEmpty(this.AuthCode) && this.AuthCode != "0")
                        //        bReturn = true;
                        //    else
                        //        bReturn = false;
                        //}

                        break;

                    case TransTypeID.CCReturnBlind:

                        if (this.Amount <= 0.00M)
                        {
                            strError = "REFUND AMOUNT MUST BE GREATER THAN TRANSACTION AMOUNT";
                            bReturn = false;
                        }
                        else
                            bReturn = true;

                        break;

                    case TransTypeID.CCCharge:

                        if (this.SourceApp == "RB") // for rebill
                        {
                            // check to see if we can perform rebill here!
                            bReturn = true;
                        }
                        else
                        {
                            bReturn = true;
                        }

                        break;

                    case TransTypeID.CCCaptureOnly:

                        if (AuthCode.Length != 6)
                        {
                            bReturn = false;
                            strError = "AUTHCODE MUST BE 6 CHARACTERS LONG";
                        }
                        else if (!CommonUtility.Validation.IsAlphaNumeric(AuthCode))
                        {
                            bReturn = false;
                            strError = "AUTHCODE MUST BE ALPAHNUMERIC";
                        }
                        else
                        {
                            bReturn = true;
                        }
                        break;

                    case TransTypeID.CCCreditReversal:
                        if (this.OriginalTransTypeID.Equals(TransTypeID.CCReturn) && this.OriginalTransStatusID == 0 && string.IsNullOrEmpty(this.OriginalSettleDateTime))
                        {
                            bReturn = true;
                        }
                        else
                        {
                            strError = "CREDIT REVERSAL IS NOT POSSIBLE.";
                            bReturn = false;
                        }
                        break;
                    default:

                        bReturn = true;

                        break;
                }

                if (!bReturn)
                {
                    this.m_TransactionResponse.ReferenceNumber = this.ReferenceNumber;
                    this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    this.m_TransactionResponse.ResponseCode = "511";
                    this.m_TransactionResponse.ResponseMessage = strError;
                }
            }
            catch (Exception exc)
            {
                bReturn = false;
            }

            return bReturn;
        }

        public override bool ValidateRequiredFields()
        {
            string strError = string.Empty;

            try
            {
                if (String.IsNullOrEmpty(this.MerchantID))
                    strError += " MERCHANT ID IS REQUIRED;";

                if (String.IsNullOrEmpty(this.Merchant.MerchantKey))
                    strError += " MERCHANT KEY IS REQUIRED;";

                if (String.IsNullOrEmpty(this.Merchant.AuthPlatformUID))
                    strError += " AUTHORIZATION PLATFORM IS REQUIRED;";

                //CommonUtility.Crypto crypto2 = new CommonUtility.Crypto();
                //string test = crypto.Encrypt("379D97C7-CD1D-4BA8-8A14-3FDF9A2BC889");
                //string test = crypto2.Decrypt("85neokzlXEDpCqAFEz5rxA==");


                //If the merchant is a NutraMerchant and also the flag is True.
                //if (this.Merchant.IsNutraMerchant && this.SourceApp != "HP" && this.SourceApp != "MHP" && (ConfigurationManager.AppSettings["EnableNMIPaysafeContinuity"].ToString().Equals("TRUE")))
                //{
                //    CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                //    NMIPaysafeContinuitySecretKey = crypto.Decrypt(ConfigurationManager.AppSettings["NMIPaysafeContinuitySecretKey"].ToString());

                //    //Check if Secret Key is present.
                //    if (String.IsNullOrEmpty(this.SecretKey))
                //    {
                //        this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                //        this.m_TransactionResponse.ResponseCode = "901";
                //        this.m_TransactionResponse.ResponseMessage = "GatewayKey is Required.";
                //        return false;
                //    }

                //    //Check if VendorID is present.
                //    if (String.IsNullOrEmpty(this.VendorID))
                //    {
                //        this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                //        this.m_TransactionResponse.ResponseCode = "902";
                //        this.m_TransactionResponse.ResponseMessage = "VendorID is Required.";
                //        return false;
                //    }

                //    //379D97C7-CD1D-4BA8-8A14-3FDF9A2BC889
                //    //Check if the Secret Key Matches.
                //    if (!String.Equals(NMIPaysafeContinuitySecretKey.ToUpper(), this.SecretKey.ToUpper()))
                //    {
                //        this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                //        this.m_TransactionResponse.ResponseCode = "903";
                //        this.m_TransactionResponse.ResponseMessage = "GatewayKey Authentication Failed.";
                //        return false;
                //    }

                //    //Check if the ProviderName is present.
                //    //Check if VendorID is present.
                //    if (!String.Equals(this.Merchant.NMIVendorUID.ToUpper(), this.VendorID.ToUpper()))
                //    {
                //        this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                //        this.m_TransactionResponse.ResponseCode = "904";
                //        this.m_TransactionResponse.ResponseMessage = "VendorID does not match.";
                //        return false;
                //    }
                //}

                //if (this.Merchant.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_CANCELLATION || this.Merchant.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_PENDING_CANCELLATION) // Cancelled Status                
                //    strError += " MERCHANT IS NOT ACTIVE;";
                if (this.Merchant.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_CANCELLATION) // Cancelled Status                
                    strError += " MERCHANT IS NOT ACTIVE;";

                if (this.TransTypeID == TransTypeID.None)
                    strError += " TRANSACTION TYPE IS REQUIRED;";

                // TransID is a must for CC Refund 
                // Fady Massoud 11/06/2017
                // PXP-3402 REQ0075461: PXP API allows $0 refunds
                // VPR Credit Reversal
                if ((this.TransID == 0) && ((this.TransTypeID == TransTypeID.CCRefund) || (this.TransTypeID == TransTypeID.CCReturn) || (this.TransTypeID == TransTypeID.CCCreditReversal)))
                    strError += " TRANSACTION ID IS REQUIRED;";


                if (!this.Merchant.GatewayAllowCC && !this.Merchant.GatewayAllowPayPal)
                {
                    this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    this.m_TransactionResponse.ResponseCode = "515";
                    return false;
                }

                if (this.TransTypeID == TransTypeID.CCReturnBlind && !this.Merchant.AllowBlindCredits)
                {
                    this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    this.m_TransactionResponse.ResponseCode = "507";
                    return false;
                }


                if (strError != string.Empty)
                {
                    this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    this.m_TransactionResponse.ResponseCode = "511";
                    this.m_TransactionResponse.ResponseMessage = strError;
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception exc)
            {
                throw exc;
            }
        }

        public bool IsSettleCheck()
        {
            iProcessor processor = ProcessorFactory.GetProcessor(this);
            return processor.IsSettleCheck();
        }

        public bool VoidCreditCheck()
        {
            iProcessor processor = ProcessorFactory.GetProcessor(this);
            this.TransactionResponse = processor.VoidCreditCheck();
            return true;
        }

        public bool Process()
        {
            bool perform = true;

            iProcessor processor = ProcessorFactory.GetProcessor(this);

            if (processor != null)
            {
                switch (this.TransTypeID)
                {


                    case TransTypeID.PayPalOrder:
                        this.TransactionResponse = processor.Order();
                        break;


                    case TransTypeID.CCAuthorize:
                    case TransTypeID.PayPalAuth:

                        if (this.SourceApp == "order")
                        {
                            this.TransactionResponse = processor.AuthOrder();
                        }
                        else
                        {
                            this.TransactionResponse = processor.AuthOnly();
                        }

                        break;

                    case TransTypeID.CCSettle:
                    case TransTypeID.PayPalCapture:
                    case TransTypeID.CCCaptureOnly:
                        this.TransactionResponse = processor.Settle();
                        break;

                    case TransTypeID.CCCharge:
                        this.TransactionResponse = processor.AuthTicket();
                        break;

                    case TransTypeID.AddCustomerCCCharge:
                        if (this.PerformAuth)
                        {
                            this.TransactionResponse = processor.AuthOnly();
                        }
                        else
                        {
                            this.TransactionResponse = processor.AuthTicket();
                        }

                        break;

                    case TransTypeID.PayPalSale:

                        // note: a valid paypalbillingid is like a 19 char value. we also use the
                        // paypalbillingid in the webhost to store the value of EnableBillingAgreement

                        if (this.SourceApp == "RB")
                        {
                            if (!string.IsNullOrEmpty(this.PayPalBillingID) && this.PayPalBillingID.Length > 5)
                            {
                                // perform charge  based on rebill
                                this.TransactionResponse = processor.Rebill();
                            }
                            else
                            {
                                ResponseCC response = new ResponseCC();
                                response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                response.ResponseCode = "505";
                                this.TransactionResponse = response;
                            }
                        }
                        else
                        {
                            this.TransactionResponse = processor.AuthTicket();

                        }


                        break;

                    case TransTypeID.PayPalGet:
                        this.TransactionResponse = processor.GetInfo();
                        break;

                    case TransTypeID.PayPalDo:
                        this.TransactionResponse = processor.Finalize();
                        break;


                    case TransTypeID.CCVoid:
                    case TransTypeID.PayPalVoid:
                        this.TransactionResponse = processor.Void();
                        break;

                    case TransTypeID.CCReturn:
                    case TransTypeID.PayPalCredit: // aka Refund
                        if (this.IsOnlineRefundAuth && processor.GetType().Name.ToUpper().Equals(Constants.PROCESSOR_NASHVILLE))
                        {
                            this.TransactionResponse = processor.Credit_Auth(this.TransTypeID);
                        }
                        else
                        {
                            this.TransactionResponse = processor.Credit();
                        }
                        break;
                    case TransTypeID.CCCreditReversal:
                        this.TransactionResponse = processor.Credit_Reversal();
                        break;
                    //case TransTypeID.CCRefund:
                    //    this.TransactionResponse = processor.Debit_Settle();
                    //    break;

                    case TransTypeID.CCReturnBlind:
                        if ((this.IsOnlineRefundAuth) && processor.GetType().Name.ToUpper().Equals(Constants.PROCESSOR_NASHVILLE))
                        {
                            this.TransactionResponse = processor.Credit_Auth(this.TransTypeID);
                        }
                        else
                        {
                            this.TransactionResponse = processor.BlindCredit();
                        }
                        break;

                    case TransTypeID.CCCommTest:
                        this.TransactionResponse = processor.GatewayCheck();
                        break;

                    default:
                        {
                            ResponseCC response = new ResponseCC();
                            response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            response.ResponseCode = "505";
                            this.TransactionResponse = response;
                        }
                        break;
                }
            }
            else
            {
                perform = false;  // processor was not initialized!
            }

            this.TransactionResponse.TransactionID = this.TransID.ToString();   // update ResponseCC object to return
            this.TransactionResponse.TransactionAmount = this.Amount;
            this.TransactionResponse.ReferenceNumber = this.ReferenceNumber;


            return perform;
        }

        public bool ProcessTestMode()
        {
            ResponseCC response = new ResponseCC();

            bool perform = true;

            switch (this.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:
                    //PostedDate
                    //StatusID
                    //TransactionID
                    //ReferenceNumber
                    //TransactionAmount
                    //AuthorizationCode
                    //ResponseCode
                    //ResponseMessage
                    //CVV2ResponseCode
                    //CVV2ResponseMessage
                    //AVSResponseCode
                    //AVSResponseMessage

                    #region " cvv check "
                    if (this.m_CardCVV2 == "001")
                    {
                        response.CVV2ResponseCode = "M";
                        response.CVV2ResponseMessage = "CVV MATCH";
                    }
                    else if (this.m_CardCVV2.Length == 0)
                    {
                        response.CVV2ResponseCode = "P";
                        response.CVV2ResponseMessage = "CVV NOT PROCESSED";
                    }
                    else
                    {
                        response.CVV2ResponseCode = "N";
                        response.CVV2ResponseMessage = "CVV NO MATCH";
                    }
                    #endregion

                    #region " avs check "
                    switch (this.BillingAddress)
                    {
                        case "888 Meritus Court":
                            // case "2600 Michelson Dr #1600":
                            switch (this.BillingZip)
                            {
                                case "92612":
                                    response.AVSResponseCode = "Y";
                                    response.AVSResponseMessage = "ADDRESS AND ZIP MATCH";
                                    break;
                                default:
                                    response.AVSResponseCode = "A";
                                    response.AVSResponseMessage = "ADDRESS MATCH ONLY";
                                    break;
                            }
                            break;
                        default:
                            switch (this.BillingZip)
                            {
                                case "92612":
                                    response.AVSResponseCode = "Z";
                                    response.AVSResponseMessage = "ZIP MATCH ONLY";
                                    break;
                                default:
                                    response.AVSResponseCode = "N";
                                    response.AVSResponseMessage = "NEITHER ADDRESS OR ZIP MATCHES";
                                    break;
                            }
                            break;
                    }
                    // Commented by Fady Massoud 02/13/2018
                    //if (this.BillingAddress == "888 Meritus Court" && this.BillingZip == "92705")
                    //{
                    //    response.AVSResponseCode = "Y";
                    //    response.AVSResponseMessage = "ADDRESS AND ZIP MATCH";
                    //}

                    //else if (this.BillingAddress == "888 Meritus Court" && this.BillingZip != "92705")
                    //{
                    //    response.AVSResponseCode = "A";
                    //    response.AVSResponseMessage = "ADDRESS MATCH ONLY";
                    //}
                    //else if (this.BillingAddress != "888 Meritus Court" && this.BillingZip == "92705")
                    //{
                    //    response.AVSResponseCode = "Z";
                    //    response.AVSResponseMessage = "ZIP MATCH ONLY";
                    //}
                    //else
                    //{
                    //    response.AVSResponseCode = "N";
                    //    response.AVSResponseMessage = "NEITHER ADDRESS OR ZIP MATCHES";
                    //}
                    #endregion

                    if (this.Amount < 1.00m)
                    {
                        perform = false;
                    }

                    if (perform)
                    {
                        Random random = new Random();
                        response.AuthorizationCode = random.Next(0, 999999).ToString().PadLeft(6, '0');
                        response.ResponseMessage = "APPROVED";
                        response.StatusID = 0;
                        response.ResponseCode = "00";

                        response.AVSResponseCode = "Y";
                        response.AVSResponseMessage = "ADDRESS AND ZIP MATCH";

                        response.CVV2ResponseCode = "M";
                        response.CVV2ResponseMessage = "CVV MATCH";
                    }
                    else
                    {
                        response.ResponseMessage = "DECLINED";
                        response.StatusID = 19;  // processor declined
                        response.ResponseCode = "05";

                        //response.ResponseMessage = "INVALID_TRANSACTION (MISSING REQUIRED FIELD(S): BILLINGCITY, BILLINGSTATE, BILLINGZIP)";
                        //response.StatusID = 16;                        
                    }

                    this.TransactionResponse = response;

                    break;
                case TransTypeID.CCSettle:
                case TransTypeID.CCVoid:
                case TransTypeID.CCReturn:
                case TransTypeID.CCReturnBlind:
                case TransTypeID.CCCaptureOnly:
                    //PostedDate
                    //StatusID
                    //TransactionID
                    //ReferenceNumber
                    //ResponseCode
                    //ResponseMessage

                    response.StatusID = 0;
                    response.ResponseMessage = "APPROVED";
                    response.ResponseCode = "00";

                    this.TransactionResponse = response;
                    break;
                case TransTypeID.CCCommTest:
                    this.TransactionResponse = response;
                    break;
                default:
                    response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    response.ResponseCode = "505";
                    this.TransactionResponse = response;
                    break;
            }

            this.TransactionResponse.TransactionID = this.TransID.ToString();   // update ResponseCC object to return
            this.TransactionResponse.TransactionAmount = this.Amount;
            this.TransactionResponse.ReferenceNumber = this.ReferenceNumber;

            return perform;
        }

        public bool ValidateTransRequiredFieldCheck()
        {
            bool perform = true;

            string error = string.Empty;

            switch (this.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:
                case TransTypeID.CCReturnBlind:

                    if (perform && this.EntryMode == 301) // if swipe does not require avs data   
                        return true;

                    if (perform && this.SourceApp == "RC") // recurring transaction   
                        return true;

                    if (perform && this.SourceApp == "RB") // rebill transaction
                        return true;

                    if (perform)
                    {
                        if (this.CardNumber.Trim().Length == 0)
                            error += "CARD NUMBER, ";

                        if (this.CardExpDateMMYY.Trim().Length == 0)
                            error += "CARD EXPIRATION, ";

                        if (this.Merchant.RequiredName)
                        {
                            if (string.IsNullOrEmpty(this.CustomerName) && (string.IsNullOrEmpty(this.BillingFirstName) || string.IsNullOrEmpty(this.BillingLastName)))
                                error += "BILLINGFIRSTNAME AND BILLINGLASTNAME OR CUSTOMERNAME, ";
                        }

                        if (this.Merchant.RequiredAddress && this.BillingAddress.Trim().Length == 0)
                            error += "BILLINGADDRESS, ";

                        if (this.Merchant.RequiredCity && this.BillingCity.Trim().Length == 0)
                            error += "BILLINGCITY, ";

                        if (this.Merchant.RequiredState && this.BillingState.Trim().Length == 0)
                            error += "BILLINGSTATE, ";

                        if (this.Merchant.RequiredZipcode && this.BillingZip.Trim().Length == 0)
                            error += "BILLINGZIP, ";

                        if (this.Merchant.RequiredCountry && this.BillingCountry.Trim().Length == 0)
                            error += "BILLINGCOUNTRY, ";

                        if (this.Merchant.RequiredPhone && this.BillingPhone.Trim().Length == 0)
                            error += "BILLINGPHONE, ";

                        if (this.Merchant.RequiredEmail && this.BillingEmail.Trim().Length == 0)
                            error += "BILLINGEMAIL, ";

                        //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions start
                        if (this.Merchant.RequiredShippingAddress && this.ShippingAddress.Trim().Length == 0)
                            error += "ShippingAddress, ";
                        if (this.Merchant.RequiredShippingCity && this.ShippingCity.Trim().Length == 0)
                            error += "ShippingCity, ";
                        if (this.Merchant.RequiredShippingState && this.ShippingState.Trim().Length == 0)
                            error += "ShippingState, ";
                        if (this.Merchant.RequiredShippingZip && this.ShippingZip.Trim().Length == 0)
                            error += "ShippingZip, ";
                        if (this.Merchant.RequiredShippingCountry && this.ShippingCountry.Trim().Length == 0)
                            error += "ShippingCountry, ";
                        //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions end
                        if (this.Merchant.RequiredCVV && this.CardCVV2.Trim().Length == 0)
                        {
                            /*
                             * Do this check only for Tsys and CC Charge fornow, we can do the recurring transaction for othe processors later.
                             * 
                             */
                            if (this.SourceApp.Equals("WH")
                                                && Merchant.AuthPlatformUID.ToUpper().Equals(AuthorizationPlatforms.TSys.ToUpper())
                                                && this.IsRecurring)
                            {
                                break;
                            }

                            else
                            {
                                switch (this.SourceApp)
                                {
                                    case "WH_MA_NOCVV":
                                    case "WH_ADDCUSTOMERCCCHARGE":
                                    case "BATCH":
                                        // basically, we want to relax the CVV check if they're using AddCustomerCCCharge().
                                        break;
                                    default:
                                        error += "CVV2, ";
                                        break;
                                }
                            }
                        }

                        if (this.Merchant.RequiredIP && this.CustomerIP.Trim().Length == 0 && this.SourceApp.ToUpper() != "VT")
                            error += "CUSTOMERIP, ";

                        if (this.Merchant.RequiredReferenceNo && this.ReferenceNumber.Trim().Length == 0)
                            error += "REFERENCENUMBER, ";

                        if (this.Merchant.RequiredOrderDesc && this.ProductDesc.Trim().Length == 0)
                            error += "PRODUCTDESC, ";

                        if (this.Merchant.RequiredPurchaseNo && this.PurchaseCode.Trim().Length == 0)
                            error += "PURCHASECODE, ";

                        if (this.Merchant.RequiredShippingAmt && this.FreightAmount.Trim().Length == 0)
                            error += "FREIGHTAMOUNT, ";

                        if (this.Merchant.RequiredTaxAmt && this.TaxAmount.Trim().Length == 0)
                            error += "TAXAMOUNT, ";

                        if (this.Merchant.RequiredMDF1 && this.CustomInfo1.Trim().Length == 0)
                            error += "CUSTOMINFO1, ";
                        if (this.Merchant.RequiredMDF2 && this.CustomInfo2.Trim().Length == 0)
                            error += "CUSTOMINFO2, ";
                        if (this.Merchant.RequiredMDF3 && this.CustomInfo3.Trim().Length == 0)
                            error += "CUSTOMINFO3, ";
                        if (this.Merchant.RequiredMDF4 && this.CustomInfo4.Trim().Length == 0)
                            error += "CUSTOMINFO4, ";
                        if (this.Merchant.RequiredMDF5 && this.CustomInfo5.Trim().Length == 0)
                            error += "CUSTOMINFO5, ";
                        if (this.Merchant.RequiredMDF6 && this.CustomInfo6.Trim().Length == 0)
                            error += "CUSTOMINFO6, ";
                        if (this.Merchant.RequiredMDF7 && this.CustomInfo7.Trim().Length == 0)
                            error += "CUSTOMINFO7, ";
                        if (this.Merchant.RequiredMDF8 && this.CustomInfo8.Trim().Length == 0)
                            error += "CUSTOMINFO8, ";
                        if (this.Merchant.RequiredMDF9 && this.CustomInfo9.Trim().Length == 0)
                            error += "CUSTOMINFO9, ";
                        if (this.Merchant.RequiredMDF10 && this.CustomInfo10.Trim().Length == 0)
                            error += "CUSTOMINFO10, ";
                        if (this.Merchant.RequiredMDF11 && this.CustomInfo11.Trim().Length == 0)
                            error += "CUSTOMINFO11, ";
                        if (this.Merchant.RequiredMDF12 && this.CustomInfo12.Trim().Length == 0)
                            error += "CUSTOMINFO12, ";
                        if (this.Merchant.RequiredMDF13 && this.CustomInfo13.Trim().Length == 0)
                            error += "CUSTOMINFO13, ";
                        if (this.Merchant.RequiredMDF14 && this.CustomInfo14.Trim().Length == 0)
                            error += "CUSTOMINFO14, ";
                        if (this.Merchant.RequiredMDF15 && this.CustomInfo15.Trim().Length == 0)
                            error += "CUSTOMINFO15, ";
                        if (this.Merchant.RequiredMDF16 && this.CustomInfo16.Trim().Length == 0)
                            error += "CUSTOMINFO16, ";
                        if (this.Merchant.RequiredMDF17 && this.CustomInfo17.Trim().Length == 0)
                            error += "CUSTOMINFO17, ";
                        if (this.Merchant.RequiredMDF18 && this.CustomInfo18.Trim().Length == 0)
                            error += "CUSTOMINFO18, ";
                        if (this.Merchant.RequiredMDF19 && this.CustomInfo19.Trim().Length == 0)
                            error += "CUSTOMINFO19, ";
                        if (this.Merchant.RequiredMDF20 && this.CustomInfo20.Trim().Length == 0)
                            error += "CUSTOMINFO20, ";

                    }

                    break;
            }

            //RequiredFieldsError:

            if (error != string.Empty)
            {
                perform = false;
                error = "MISSING REQUIRED FIELD(S): " + error.Substring(0, error.Length - 2);

                this.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                this.TransactionResponse.ResponseCode = "511";
                this.TransactionResponse.ResponseMessage = "(" + error + ")";
            }

            return perform;
        }

        public bool URLReferrerValidateCheck()
        {
            bool perform = true;

            //if (this.URLReferrer.ToLower() != this.Merchant.URLReferrer.ToLower())

            WebsiteURL web = null;

            string url = Transaction.GetURLNoQuery(this.URLReferrer);

            if (!this.Merchant.WebsiteURL.TryGetValue(url.ToUpper(), out web))
            {
                this.m_TransactionResponse.ReferenceNumber = this.ReferenceNumber;
                this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                this.m_TransactionResponse.ResponseCode = "510";

                perform = false;
            }

            return perform;
        }

        private bool HostIPAddressValidateCheck()
        {
            bool perform = true;

            if (this.Merchant.HostIPAddressValidate)
            {
                if (this.m_HostIPAddress.ToLower() != this.Merchant.HostIPAddress.ToLower())
                {
                    this.m_TransactionResponse.ReferenceNumber = this.ReferenceNumber;
                    this.m_TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    this.m_TransactionResponse.ResponseCode = "508";

                    perform = false;
                }
            }

            return perform;
        }

        //public bool PostAuthCheck()
        //{
        //    //return true;
        //    bool perform = true;

        //    string error = string.Empty;

        //    switch (this.TransTypeID)
        //    {
        //        case TransTypeID.CCAuthorize:
        //        case TransTypeID.CCCharge:

        //            if (!string.IsNullOrEmpty(this.Merchant.AVSDeclineCodes))
        //            {
        //                // 2009-08-31: AVSPermitCodes definition: if AVSResponseCode is 
        //                // in AVSDeclineCodes then fail transaction otherwise Success.
        //                if (this.Merchant.AVSDeclineCodes.IndexOf(this.TransactionResponse.AVSResponseCode) >= 0)
        //                {
        //                    // AVS response code is not included in the AVS valid values.

        //                    perform = false;

        //                    this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
        //                    this.TransactionResponse.ResponseCode = "600";

        //                }
        //            }

        //            switch (this.SourceApp)
        //            {
        //                case "BATCH":
        //                case "RB":
        //                case "RC":
        //                case "WH_ADDCUSTOMERCCCHARGE":
        //                case "WH_MA_NOCVV":
        //                    break;
        //                default:
        //                    if (!string.IsNullOrEmpty(this.Merchant.CVVDeclineCodes) && perform)
        //                    {
        //                        error = string.Empty;

        //                        // 2009-08-31: CVVDeclineCodes definition: if CVV2ResponseCode is 
        //                        // in CVVDeclineCodes then fail transaction otherwise Success.
        //                        if (this.Merchant.CVVDeclineCodes.IndexOf(this.TransactionResponse.CVV2ResponseCode) >= 0)
        //                        {
        //                            // CVV response code is not included in the CVV valid values.

        //                            perform = false;

        //                            this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
        //                            this.TransactionResponse.ResponseCode = "601";

        //                            //this.TransactionResponse.AuthorizationCode = String.Empty;                        
        //                        }
        //                    }
        //                    break;

        //            }


        //            // IMPLEMENT NEW LOGIC HERE
        //            // regardless if merchant has AVS and CVV codes setup
        //            // this will override

        //            //1 - AVS == N && CVV2 == (P | S | "")
        //            //2 - AVS == "" && CVV2 == N
        //            //3 - AVS == N && CVV2 == N

        //            //RESPONSE MESSAGE == AVS/CVV2 NO MATCH (1)

        //            // start debug
        //            //this.Merchant.MeritusDeclineRule = true;
        //            //this.TransactionResponse.AVSResponseCode = "N";
        //            //this.TransactionResponse.CVV2ResponseCode = "S";
        //            // end debug

        //            if (this.Merchant.MeritusDeclineRule && this.EntryMode != 301 && this.SourceApp != "WH_MA_NOCVV")
        //            {
        //                if (perform)
        //                {
        //                    string cvvValues = "PS ";
        //                    //if(this.TransactionResponse.AVSResponseCode.Trim().ToUpper() == "N" && (string.IsNullOrEmpty(this.TransactionResponse.CVV2ResponseCode) || this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper() == "P" || this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper() == "S"))
        //                    if (this.TransactionResponse.AVSResponseCode.Trim().ToUpper() == "N" && cvvValues.IndexOf(this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper()) >= 0)
        //                    {
        //                        perform = false;

        //                        this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
        //                        this.TransactionResponse.ResponseCode = "602";

        //                    }
        //                }

        //                if (perform)
        //                {
        //                    if (this.TransactionResponse.AVSResponseCode.Trim().Length == 0 && this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper() == "N")
        //                    {
        //                        perform = false;

        //                        this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
        //                        this.TransactionResponse.ResponseCode = "603";

        //                    }
        //                }

        //                if (perform)
        //                {
        //                    if (this.TransactionResponse.AVSResponseCode.Trim().ToUpper() == "N" && this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper() == "N")
        //                    {
        //                        perform = false;

        //                        this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
        //                        this.TransactionResponse.ResponseCode = "604";

        //                    }
        //                }

        //            }




        //            break;
        //    }

        //    return perform;
        //}

        public bool PostAuthCheck()
        {
            bool perform = true;

            switch (this.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    perform = !this.AVSCheck();

                    //if (this.Merchant.BasicFilters.TryGetValue("AVSDecline", out basicFilter) 
                    //    && basicFilter.Enabled
                    //    && !string.IsNullOrEmpty(this.TransactionResponse.AVSResponseCode)
                    //    && !string.IsNullOrEmpty(basicFilter.Threshold.ToString()))
                    //{
                    //    // 2009-08-31: AVSPermitCodes definition: if AVSResponseCode is 
                    //    // in AVSDeclineCodes then fail transaction otherwise Success.
                    //    if (basicFilter.Threshold.ToString().Contains(this.TransactionResponse.AVSResponseCode))
                    //    {
                    //        this.SetFXPResponseStatus("AVSDecline", basicFilter);
                    //        perform = false;
                    //    }
                    //}

                    switch (this.SourceApp)
                    {
                        case "BATCH":
                        case "RB":
                        case "RC":
                        case "WH_ADDCUSTOMERCCCHARGE":
                        case "WH_MA_NOCVV":
                            break;

                        default:

                            if (perform)
                                perform = !this.CVVCheck();

                            //if (this.Merchant.BasicFilters.TryGetValue("CVVDecline", out basicFilter) 
                            //    && basicFilter.Enabled 
                            //    && !string.IsNullOrEmpty(basicFilter.Threshold.ToString()) 
                            //    && !string.IsNullOrEmpty(this.TransactionResponse.CVV2ResponseCode)
                            //    && perform)
                            //{
                            //    // 2009-08-31: CVVDeclineCodes definition: if CVV2ResponseCode is 
                            //    // in CVVDeclineCodes then fail transaction otherwise Success.
                            //    if (basicFilter.Threshold.ToString().Contains(this.TransactionResponse.CVV2ResponseCode))
                            //    {
                            //        this.SetFXPResponseStatus("CVVDecline", basicFilter);
                            //        perform = false;                    
                            //    }
                            //}

                            break;

                    }

                    // IMPLEMENT NEW LOGIC HERE
                    // regardless if merchant has AVS and CVV codes setup
                    // this will override

                    //1 - AVS == N && CVV2 == (P | S | "")
                    //2 - AVS == "" && CVV2 == N
                    //3 - AVS == N && CVV2 == N

                    //RESPONSE MESSAGE == AVS/CVV2 NO MATCH (1)

                    // start debug
                    //this.Merchant.MeritusDeclineRule = true;
                    //this.TransactionResponse.AVSResponseCode = "N";
                    //this.TransactionResponse.CVV2ResponseCode = "S";
                    // end debug

                    if (this.Merchant.MeritusDeclineRule && this.EntryMode != 301 && this.SourceApp != "WH_MA_NOCVV")
                    {
                        if (perform)
                        {
                            string cvvValues = "PS ";

                            if (this.TransactionResponse.AVSResponseCode.Trim().ToUpper() == "N" && cvvValues.IndexOf(this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper()) >= 0)
                            {
                                perform = false;

                                this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                this.TransactionResponse.ResponseCode = "602";

                            }
                        }

                        if (perform)
                        {
                            if (this.TransactionResponse.AVSResponseCode.Trim().Length == 0 && this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper() == "N")
                            {
                                perform = false;

                                this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                this.TransactionResponse.ResponseCode = "603";

                            }
                        }

                        if (perform)
                        {
                            if (this.TransactionResponse.AVSResponseCode.Trim().ToUpper() == "N" && this.TransactionResponse.CVV2ResponseCode.Trim().ToUpper() == "N")
                            {
                                perform = false;

                                this.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                this.TransactionResponse.ResponseCode = "604";

                            }
                        }
                    }

                    break;
            }

            return perform;
        }

        /// <summary>
        /// Checks AVS Response and returns a bool indicating whether or not the AVS Response
        /// matches any of our AVS Filters configured by the merchant. Returns true if we have 
        /// a hit on our AVS Filter. The AVS Check will only occur if the transaction is of
        /// type CCAuthorize or CCCharge and we have an AVS response code received from the
        /// processing gateway
        /// </summary>
        /// <returns>bool: true if we have an AVS filter hit</returns>
        private bool AVSCheck()
        {
            bool avsHit = false;

            this.SetFXPResponse("AVSDecline", this.TransactionResponse.AVSResponseCode);

            if (!string.IsNullOrEmpty(this.TransactionResponse.AVSResponseCode)
                && (this.TransTypeID == TransTypeID.CCAuthorize || this.TransTypeID == TransTypeID.CCCharge))
            {
                //loop through all rule sets
                foreach (FXPRuleSet fxpRuleSet in this.Merchant.FXPRuleSets)
                {
                    //for avs filter, we can only have one rule per rule set if we have multiple 
                    //rules in the current rule set then we can't do an avs check
                    if (fxpRuleSet.Enabled //rule set must be enabled
                        && fxpRuleSet.FXPRules.Count == 1 //white list cannot be combined with other rules
                        && fxpRuleSet.FXPRules[0].Filter == FilterType.AVSDecline //rule must be avs
                        && fxpRuleSet.FXPRules[0].GlobalEnabled //avs must be global enabled
                        && this.TransactionResponse.AVSResponseCode.Contains(fxpRuleSet.FXPRules[0].Threshold.ToString())) //compare avs response code against AVS rule threshold
                    {
                        this.SetFXPResponseStatus(fxpRuleSet.Action, fxpRuleSet.FXPRules[0].ResponseCode);

                        fxpRuleSet.FXPRules[0].FilterHit = true;
                        avsHit = true;
                    }
                }
            }

            return avsHit;
        }

        /// <summary>
        /// Checks CVV Response and returns a bool indicating whether or not the CVV Response
        /// matches any of our CVV Filters configured by the merchant. Returns true if we have 
        /// a hit on our CVV Filter. The CVV Check will only occur if the transaction is of
        /// type CCAuthorize or CCCharge and we have an CVV response code received from the
        /// processing gateway
        /// </summary>
        /// <returns></returns>
        private bool CVVCheck()
        {
            bool cvvHit = false;

            this.SetFXPResponse("CVVDecline", this.TransactionResponse.CVV2ResponseCode);

            if (!string.IsNullOrEmpty(this.TransactionResponse.CVV2ResponseCode)
                && (this.TransTypeID == TransTypeID.CCAuthorize || this.TransTypeID == TransTypeID.CCCharge))
            {

                //loop through all rule sets
                foreach (FXPRuleSet fxpRuleSet in this.Merchant.FXPRuleSets)
                {
                    //for cvv filter, we can only have one rule per rule set if we 
                    //have multiple rules in the current rule set then we can't do an
                    //cvv check
                    if (fxpRuleSet.Enabled //rule set must be enabled
                        && fxpRuleSet.FXPRules.Count == 1 //white list cannot be combined with other rules
                        && fxpRuleSet.FXPRules[0].Filter == FilterType.CVVDecline //rule must be cvv
                        && fxpRuleSet.FXPRules[0].GlobalEnabled //cvv must be global enabled
                        && this.TransactionResponse.CVV2ResponseCode.Contains(fxpRuleSet.FXPRules[0].Threshold.ToString()))
                    {
                        this.SetFXPResponseStatus(fxpRuleSet.Action, fxpRuleSet.FXPRules[0].ResponseCode);

                        fxpRuleSet.FXPRules[0].FilterHit = true;
                        cvvHit = true;
                    }
                }
            }

            return cvvHit;
        }

        public static bool ValidateCreditCardExpDate(string date)
        {
            if (!(date.Trim().Length == 4))
            {
                return false;
            }

            bool perform = true;
            try
            {

                string month_part = date.Substring(0, 2);

                // full 4 digit year.
                string year_part = DateTime.Today.Year.ToString().Substring(0, 2) + date.Substring(2, 2);

                DateTime expdate = DateTime.Parse(string.Format("{0}/1/{1}", month_part, year_part)).AddMonths(1);

                //DateTime expdate = DateTime.Parse(date.Substring(0, 2) + "/1/" + date.Substring(2, 2)).AddMonths(1);
                if (DateTime.Today > expdate)
                    perform = false;
            }
            catch (Exception exc)
            {
                perform = false;
            }

            return perform;
        }

        public static bool ValidateCreditCardNumber(string creditCardNumber)
        {
            //Replace any character other than 0-9 with ""
            creditCardNumber = Regex.Replace(creditCardNumber, @"[^0-9]", "");

            int cardSize = creditCardNumber.Length;

            //Creditcard number length must be between 13 and 16
            if (cardSize >= 13 && cardSize <= 16)
            {
                int odd = 0;
                int even = 0;

                // Added the validation based on card length as also is failing for 14 digit card. 
                string cardFirstChar = creditCardNumber.Substring(0, 1);


                if (!((cardFirstChar == "4" && cardSize == 16)
                    || (cardFirstChar == "5" && cardSize == 16)
                    || (cardFirstChar == "2" && cardSize == 16)
                    || (creditCardNumber.Substring(0, 2) == "36" && cardSize == 16)
                    || (cardFirstChar == "3" && cardSize == 14)
                    || (cardFirstChar == "3" && cardSize == 15)
                    || (cardFirstChar == "3" && cardSize == 16)
                    || (cardFirstChar == "6" && cardSize == 16)
                    || (cardFirstChar == "4" && cardSize == 13))
                   )
                    return false;


                char[] cardNumberArray = new char[cardSize];

                //Read the creditcard number into an array
                cardNumberArray = creditCardNumber.ToCharArray();

                //Reverse the array
                Array.Reverse(cardNumberArray, 0, cardSize);

                //Multiply every second number by two and get the sum. 
                //Get the sum of the rest of the numbers.
                for (int i = 0; i < cardSize; i++)
                {
                    if (i % 2 == 0)
                    {
                        odd += (Convert.ToInt32(cardNumberArray.GetValue(i)) - 48);
                    }
                    else
                    {
                        int temp = (Convert.ToInt32(cardNumberArray[i]) - 48) * 2;
                        //if the value is greater than 9, substract 9 from the value
                        if (temp > 9)
                        {
                            temp = temp - 9;
                        }
                        even += temp;
                    }
                }
                if ((odd + even) % 10 == 0)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }

        public bool RequireDeviceCheck()
        {
            bool perform = false;

            switch (this.Merchant.DeviceCheckOptions)
            {
                case "Y": //Check all transactions
                    perform = true;
                    break;
                case "H": //Check high ticket transactions
                    if (this.Amount < this.Merchant.HighTicketDeviceThreshold)
                        perform = true;

                    break;
            }

            //No swipe transactions
            if (perform && this.EntryMode == Constants.ENTRYMODE_SWIPE)
                perform = false;

            //Exclude vt and recurring
            if (perform)
            {
                switch (this.SourceApp)
                {
                    case "VT": //Virtual Terminal
                    case "RC": //Recurring
                    case "BATCH": //Recurring
                        perform = false;
                        break;
                }
            }

            //Perform check on sale and auth only
            if (perform)
            {
                switch (this.TransTypeID)
                {
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:
                        break;
                    default:
                        perform = false;
                        break;
                }
            }

            return perform;
        }

        public bool RequireIPGeoCheck()
        {
            bool perform = false;

            //Check is IP check is required
            switch (this.Merchant.IPGeoCheckOptions)
            {
                case "Y": //Check all transactions
                    perform = true;
                    break;
                case "H": //Check high ticket transactions
                    if (this.Amount < this.Merchant.HighTicketIPGeoThreshold)
                        perform = true;

                    break;
            }


            //No swipe transactions
            if (perform && this.EntryMode == Constants.ENTRYMODE_SWIPE)
                perform = false;

            //Exclude vt and recurring
            if (perform)
            {
                switch (this.SourceApp)
                {
                    case "VT": //Virtual Terminal
                    case "RC": //Recurring
                        perform = false;
                        break;
                }
            }

            //Perform check on sale and auth only
            if (perform)
            {
                switch (this.TransTypeID)
                {
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:
                        break;
                    default:
                        perform = false;
                        break;
                }
            }

            return perform;
        }

        public void SetClone(CreditCardTransaction myclone)
        {
            this.CardTransactionClone = (CreditCardTransaction)myclone.MemberwiseClone();
        }

        public void CloneTransaction()
        {
            this.CardTransactionClone = (CreditCardTransaction)this.MemberwiseClone();
        }

        public string GetChangedValues()
        {
            if (this.CardTransactionClone == null)
            {
                return string.Empty;
            }


            StringBuilder sb = new StringBuilder();


            sb.Append(this.LogIfDifferent("CustomerID", this.CardTransactionClone.CustomerID, this.CustomerID));

            sb.Append(this.LogIfDifferent("TransTypeID", Convert.ToInt32(this.CardTransactionClone.TransTypeID).ToString(), Convert.ToInt32(this.TransTypeID).ToString()));

            //sb.Append(this.LogIfDifferent("CardNumber", this.CardTransactionClone.CardNumber, this.CardNumber));
            if (!string.IsNullOrEmpty(this.LogIfDifferent("CardNumber", this.CardTransactionClone.CardNumber, this.CardNumber)))
            {
                // there are some cases where the card number is updated, but the mask is not updated. really, the mask should always derive from the card number.
                // this we should put that logic in the get() for CardNumberMask.
                if (string.IsNullOrWhiteSpace(this.CardNumberMask))
                {
                    this.CardNumberMask = CommonUtility.Util.GetMaskedCreditCard(this.CardNumber);
                }

                sb.Append(CommonUtility.Formatting.GetLogItemFormatted("CardNumber", this.CardTransactionClone.CardNumberMask, this.CardNumberMask));
            }

            sb.Append(this.LogIfDifferent("CardExpDateMMYY", this.CardTransactionClone.CardExpDateMMYY, this.CardExpDateMMYY));


            sb.Append(this.LogIfDifferent("Amount", CommonUtility.Formatting.FormatCurrency(this.CardTransactionClone.Amount), CommonUtility.Formatting.FormatCurrency(this.Amount)));

            sb.Append(this.LogIfDifferent("ReferenceNumber", this.CardTransactionClone.ReferenceNumber, this.ReferenceNumber));
            sb.Append(this.LogIfDifferent("ReferenceNumber", this.CardTransactionClone.ReferenceNumber, this.ReferenceNumber));
            sb.Append(this.LogIfDifferent("ProductDesc", this.CardTransactionClone.ProductDesc, this.ProductDesc));
            sb.Append(this.LogIfDifferent("PurchaseCode", this.CardTransactionClone.PurchaseCode, this.PurchaseCode));
            sb.Append(this.LogIfDifferent("FreightAmount", CommonUtility.Formatting.FormatCurrency(this.CardTransactionClone.FreightAmount), CommonUtility.Formatting.FormatCurrency(this.FreightAmount)));
            sb.Append(this.LogIfDifferent("TaxAmount", CommonUtility.Formatting.FormatCurrency(this.CardTransactionClone.TaxAmount), CommonUtility.Formatting.FormatCurrency(this.TaxAmount)));

            sb.Append(this.LogIfDifferent("BillingFirstName", this.CardTransactionClone.BillingFirstName, this.BillingFirstName));
            sb.Append(this.LogIfDifferent("BillingLastName", this.CardTransactionClone.BillingLastName, this.BillingLastName));
            sb.Append(this.LogIfDifferent("BillingAddress", this.CardTransactionClone.BillingAddress, this.BillingAddress));
            sb.Append(this.LogIfDifferent("BillingCity", this.CardTransactionClone.BillingCity, this.BillingCity));
            sb.Append(this.LogIfDifferent("BillingZip", this.CardTransactionClone.BillingZip, this.BillingZip));
            sb.Append(this.LogIfDifferent("BillingCountry", this.CardTransactionClone.BillingCountry, this.BillingCountry));
            sb.Append(this.LogIfDifferent("BillingPhone", this.CardTransactionClone.BillingPhone, this.BillingPhone));
            sb.Append(this.LogIfDifferent("BillingFax", this.CardTransactionClone.BillingFax, this.BillingFax));
            sb.Append(this.LogIfDifferent("BillingEmail", this.CardTransactionClone.BillingEmail, this.BillingEmail));
            sb.Append(this.LogIfDifferent("ShippingFirstName", this.CardTransactionClone.ShippingFirstName, this.ShippingFirstName));
            sb.Append(this.LogIfDifferent("ShippingLastName", this.CardTransactionClone.ShippingLastName, this.ShippingLastName));
            sb.Append(this.LogIfDifferent("ShippingAddress", this.CardTransactionClone.ShippingAddress, this.ShippingAddress));
            sb.Append(this.LogIfDifferent("ShippingCity", this.CardTransactionClone.ShippingCity, this.ShippingCity));
            sb.Append(this.LogIfDifferent("ShippingState", this.CardTransactionClone.ShippingState, this.ShippingState));
            sb.Append(this.LogIfDifferent("ShippingZip", this.CardTransactionClone.ShippingZip, this.ShippingZip));
            sb.Append(this.LogIfDifferent("ShippingCountry", this.CardTransactionClone.ShippingCountry, this.ShippingCountry));

            //schedule
            sb.Append(this.LogIfDifferent("OccurenceOption", this.CardTransactionClone.Schedule.OccurenceOption.ToString(), this.Schedule.OccurenceOption.ToString()));
            sb.Append(this.LogIfDifferent("MontlyOption", this.CardTransactionClone.Schedule.MontlyOption.ToString(), this.Schedule.MontlyOption.ToString()));
            sb.Append(this.LogIfDifferent("DayOfMonthOption", this.CardTransactionClone.Schedule.DayOfMonthOption.ToString(), this.Schedule.DayOfMonthOption.ToString()));
            sb.Append(this.LogIfDifferent("MonthOfYearOption", this.CardTransactionClone.Schedule.MonthOfYearOption.ToString(), this.Schedule.MonthOfYearOption.ToString()));
            sb.Append(this.LogIfDifferent("WeekdayOption", this.CardTransactionClone.Schedule.WeekdayOption.ToString(), this.Schedule.WeekdayOption.ToString()));
            sb.Append(this.LogIfDifferent("WeekOption", this.CardTransactionClone.Schedule.WeekOption.ToString(), this.Schedule.WeekOption.ToString()));
            sb.Append(this.LogIfDifferent("StartDate", CommonUtility.Formatting.FormatDate(this.CardTransactionClone.Schedule.StartDate), CommonUtility.Formatting.FormatDate(this.Schedule.StartDate)));
            sb.Append(this.LogIfDifferent("EndDate", CommonUtility.Formatting.FormatDate(this.CardTransactionClone.Schedule.EndDate), CommonUtility.Formatting.FormatDate(this.Schedule.EndDate)));
            sb.Append(this.LogIfDifferent("IsEndDate", this.CardTransactionClone.Schedule.IsEndDate.ToString(), this.Schedule.IsEndDate.ToString()));
            sb.Append(this.LogIfDifferent("ScheduleDate", CommonUtility.Formatting.FormatDate(this.CardTransactionClone.Schedule.ScheduleDate), CommonUtility.Formatting.FormatDate(this.Schedule.ScheduleDate)));
            sb.Append(this.LogIfDifferent("IsEnabled", this.CardTransactionClone.Schedule.IsEnabled.ToString(), this.Schedule.IsEnabled.ToString()));
            sb.Append(this.LogIfDifferent("ScheduleDescription", this.CardTransactionClone.Schedule.ScheduleDescription, this.Schedule.ScheduleDescription));

            sb.Append(this.LogIfDifferent("CustomInfo1", this.CardTransactionClone.CustomInfo1, this.CustomInfo1));
            sb.Append(this.LogIfDifferent("CustomInfo2", this.CardTransactionClone.CustomInfo2, this.CustomInfo2));
            sb.Append(this.LogIfDifferent("CustomInfo3", this.CardTransactionClone.CustomInfo3, this.CustomInfo3));
            sb.Append(this.LogIfDifferent("CustomInfo4", this.CardTransactionClone.CustomInfo4, this.CustomInfo4));
            sb.Append(this.LogIfDifferent("CustomInfo5", this.CardTransactionClone.CustomInfo5, this.CustomInfo5));
            sb.Append(this.LogIfDifferent("CustomInfo6", this.CardTransactionClone.CustomInfo6, this.CustomInfo6));
            sb.Append(this.LogIfDifferent("CustomInfo7", this.CardTransactionClone.CustomInfo7, this.CustomInfo7));
            sb.Append(this.LogIfDifferent("CustomInfo8", this.CardTransactionClone.CustomInfo8, this.CustomInfo8));
            sb.Append(this.LogIfDifferent("CustomInfo9", this.CardTransactionClone.CustomInfo9, this.CustomInfo9));
            sb.Append(this.LogIfDifferent("CustomInfo10", this.CardTransactionClone.CustomInfo10, this.CustomInfo10));
            sb.Append(this.LogIfDifferent("CustomInfo11", this.CardTransactionClone.CustomInfo11, this.CustomInfo11));
            sb.Append(this.LogIfDifferent("CustomInfo12", this.CardTransactionClone.CustomInfo12, this.CustomInfo12));
            sb.Append(this.LogIfDifferent("CustomInfo13", this.CardTransactionClone.CustomInfo13, this.CustomInfo13));
            sb.Append(this.LogIfDifferent("CustomInfo14", this.CardTransactionClone.CustomInfo14, this.CustomInfo14));
            sb.Append(this.LogIfDifferent("CustomInfo15", this.CardTransactionClone.CustomInfo15, this.CustomInfo15));
            sb.Append(this.LogIfDifferent("CustomInfo16", this.CardTransactionClone.CustomInfo16, this.CustomInfo16));
            sb.Append(this.LogIfDifferent("CustomInfo17", this.CardTransactionClone.CustomInfo17, this.CustomInfo17));
            sb.Append(this.LogIfDifferent("CustomInfo18", this.CardTransactionClone.CustomInfo18, this.CustomInfo18));
            sb.Append(this.LogIfDifferent("CustomInfo19", this.CardTransactionClone.CustomInfo19, this.CustomInfo19));
            sb.Append(this.LogIfDifferent("CustomInfo20", this.CardTransactionClone.CustomInfo20, this.CustomInfo20));




            return sb.ToString();
        }

        // PAYPAL BREADCRUMB
        //public static string GetPayPalErrors(NVPCodec nvp)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    for (int i = 0; i < nvp.Count; i++)
        //    {
        //        if (nvp.Keys[i].ToString().StartsWith("L_LONGMESSAGE"))
        //        {
        //            sb.Append(nvp.GetValues(i)[0] + ", ");
        //        }
        //    }

        //    return sb.ToString();
        //}

        /// <summary>
        /// Used to compare fxp response value against fxp rule threshold. Returns -1 if
        /// response value is less than merchant fxp threshold, 0 if response value is equal
        /// to merchant fxp threshold, 1 if response value is greater than merchant fxp threshold.
        /// defaultResult parameter echoes the return result if no comparison can be performed
        /// due to invalid response values or merchant fxp threshold values. defaultResult is also
        /// used in the event that a developer calls Compare before getting a response value
        /// for the fxp rule used to do the compare 
        /// </summary>
        /// <param name="rule">fxp rule</param>
        /// <param name="response">filter response</param>
        /// <param name="defaultResult">default result to return in event to comparison can be performed</param>
        /// <returns>int: -1 = less than threshold, 0 = equal to threshold, 1 = greater than threshold</returns>
        private int Compare(FXPRule rule, object response, int defaultResult)
        {
            object threshold = rule.Threshold;

            DataType dataType = rule.ThresholdType;

            //return the defaultResult
            if (response == null || threshold == null)
                return defaultResult;

            switch (dataType)
            {
                case DataType.String:
                    return string.Compare(response.ToString(), threshold.ToString());

                case DataType.Boolean:

                    bool bResponse;
                    bool bThreshold;

                    if (bool.TryParse(response.ToString(), out bResponse) && bool.TryParse(threshold.ToString(), out bThreshold))
                    {
                        if (bResponse == bThreshold) return 0;
                        return bResponse.GetHashCode() > bThreshold.GetHashCode() ? 1 : -1;
                    }

                    return defaultResult;

                case DataType.Decimal:

                    decimal dResponse;
                    decimal dThreshold;

                    if (decimal.TryParse(response.ToString(), out dResponse) && decimal.TryParse(threshold.ToString(), out dThreshold))
                        return decimal.Compare(dResponse, dThreshold);

                    return defaultResult;

                case DataType.Number:

                    int iResponse;
                    int iThreshold;

                    if (int.TryParse(response.ToString(), out iResponse) && int.TryParse(threshold.ToString(), out iThreshold))
                    {
                        if (iResponse == iThreshold) return 0;
                        return iResponse > iThreshold ? 1 : -1;
                    }

                    return defaultResult;

                case DataType.ByteArray:

                    //this can through an exception whencasting an invalid object to byte
                    byte[] aThreshold = (byte[])threshold;
                    byte[] aResponse = (byte[])response;

                    //if byte array is the same return 0
                    if (CommonUtility.Util.CompareByteArray(aThreshold, aResponse))
                        return 0;

                    //i have no case for comparing whether or not one array is bigger
                    //than another so i'll just return 1 for now to signify that the
                    //byte arrays are different
                    return 1;

                default:
                    return defaultResult;

            }
        }

        public bool Compare(FXPRule rule)
        {
            if (this._FXPResponse.ContainsKey(rule.FilterKey))
                return this.Compare(rule, this._FXPResponse[rule.FilterKey]);

            return false;
        }

        public bool Compare(FXPRule rule, object response)
        {
            switch (rule.RuleOperator)
            {
                case Operator.Equal:
                    return this.Compare(rule, response, -1) == 0;

                case Operator.EqualToOrGreaterThan:
                    return this.Compare(rule, response, -1) > -1;

                case Operator.EqualToOrLessThan:
                    return this.Compare(rule, response, 1) < 1;

                case Operator.GreaterThan:
                    return this.Compare(rule, response, -1) == 1;

                case Operator.LessThan:
                    return this.Compare(rule, response, 1) == -1;

                default:
                    return false;
            }


        }

        public bool IPGeoCheck()
        {
            bool success = false;

            try
            {
                MaxMindService client = new MaxMindService(ConfigurationManager.AppSettings["maxmind_url"]);

                MaxMindRequest request = new MaxMindRequest();
                MaxMindResponse response = new MaxMindResponse();

                string missingfields = string.Empty;

                if (string.IsNullOrEmpty(this.CustomerIP))
                    missingfields += "Missing IP. ";

                if (string.IsNullOrEmpty(this.BillingCity))
                    missingfields += "Missing City. ";

                if (string.IsNullOrEmpty(this.BillingState))
                    missingfields += "Missing State. ";

                if (string.IsNullOrEmpty(this.BillingZip))
                    missingfields += "Missing Zip. ";

                if (string.IsNullOrEmpty(this.BillingCountry))
                    missingfields += "Missing Country. ";


                if (string.IsNullOrEmpty(missingfields))
                {
                    request.i = this.CustomerIP; // "24.24.24.24";
                    //request.forwardedIP = "76.191.100.11";

                    request.city = this.BillingCity; //"Santa Ana";
                    request.region = this.BillingState; //"CA";
                    request.postal = this.BillingZip; //"92705";
                    request.country = this.BillingCountry; //"US";

                    if (!string.IsNullOrEmpty(this.BillingEmail))
                    {
                        string domain = MaxMindRequest.ExtractDomainFromEmail(this.BillingEmail);

                        if (!string.IsNullOrEmpty(domain))
                            request.domain = domain;

                        request.emailMD5 = MaxMindRequest.GetMD5Hash(this.BillingEmail.ToLower());
                    }

                    if (!string.IsNullOrEmpty(this.BillingPhone))
                        request.custPhone = this.BillingPhone;

                    if (!string.IsNullOrEmpty(this.ShippingAddress))
                        request.shipAddr = this.ShippingAddress;

                    if (!string.IsNullOrEmpty(this.ShippingCity))
                        request.shipCity = this.ShippingCity;

                    if (!string.IsNullOrEmpty(this.ShippingState))
                        request.shipRegion = this.ShippingState;

                    if (!string.IsNullOrEmpty(this.ShippingZip))
                        request.shipPostal = this.ShippingZip;

                    if (!string.IsNullOrEmpty(this.ShippingCountry))
                        request.shipCountry = this.ShippingCountry;

                    //Response codes
                    //-1	B	Blank
                    //0	N	No
                    //1	Y	Yes
                    //2	F	NotFound
                    //3	A	NA

                    response = client.CheckTransaction(request);
                    success = true;

                    this.SetMaxMindResponse(response);
                }
                else
                {
                    response.err = missingfields;
                }

                this.MaxMindResponse = response;
            }
            catch (Exception exc)
            {
                FDREmail.SendEmail("MaxMind Error", string.Format("MaxMind Error: {0}, Trace: {1}", exc.Message, exc.StackTrace), Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
            }

            return success;
        }

        private void SetMaxMindResponse(MaxMindResponse response)
        {
            SetFXPResponse("IPDistance", response.distance);
            SetFXPResponse("CarderEmail", response.carderEmail);
            SetFXPResponse("FreeEmail", response.freeMail);
            SetFXPResponse("AnonymousProxy", response.anonymousProxy);
            SetFXPResponse("HighRiskCountry", response.highRiskCountry);
            SetFXPResponse("CountryNoMatch", response.countryMatch);
            SetFXPResponse("ProxyScore", response.proxyScore);
            //SetFXPResponse("HighRiskUserName", response.highRiskUsername);
            //SetFXPResponse("HighRiskPassword", response.highRiskPassword);
            SetFXPResponse("CityPostalNoMatch", response.cityPostalMatch);
            SetFXPResponse("ShipCityPostalNoMatch", response.shipCityPostalMatch);
            SetFXPResponse("CustPhoneInBillingLocOptions", response.custPhoneInBillingLoc.ToString());
            SetFXPResponse("ShipForwardOptions", response.shipForward.ToString());
            SetFXPResponse("IsCountryIPBlocked", response.countryCode);
            SetFXPResponse("IsCountryIPBlockedR", response.countryCode);
        }

        public void SetFXPResponse(string key, object objValue)
        {
            if (this.FXPResponse.ContainsKey(key))
                this.FXPResponse[key] = objValue;
            else
                this.FXPResponse.Add(key, objValue);
        }

        /// <summary>
        /// checks to see if the billing and shipping zip codes and address numbers match.
        /// This rule if used for Fraud XP BillingShippingNoMatch rule
        /// </summary>
        /// <returns>true, if billing and shipping matches</returns>
        public bool BillShipAddressMatch()
        {
            //the billing address or zip code cannot be blank for the check
            if (string.IsNullOrEmpty(this.BillingAddress.Trim()) || string.IsNullOrEmpty(this.BillingZip.Trim()))
                return true;

            //if shipping
            if (string.IsNullOrEmpty(this.ShippingAddress.Trim()) || string.IsNullOrEmpty(this.ShippingZip.Trim()))
                return true;

            string billAddr = this.BillingAddress.Trim().Split(' ')[0];
            string shipAddr = this.ShippingAddress.Trim().Split(' ')[0];

            return (this.BillingZip.Trim().ToUpper().Equals(this.ShippingZip.Trim().ToUpper()) && billAddr.Trim().ToUpper().Equals(shipAddr.Trim().ToUpper()));
        }

        /// <summary>
        /// this method should ONLY be called in the case that a Fraud XP filter hits.
        /// </summary>
        /// <param name="action">the status ID to put the transaction in</param>
        /// <param name="responseCode">response code to assign to transaction</param>
        public void SetFXPResponseStatus(int action, string responseCode)
        {
            this.SuspendedDate = DateTime.Now;

            //if a credit transaction is already set to decline because of Fraud XP, do not override the status
            if (this.TransactionResponse.StatusID != 19)
            {
                this.TransactionResponse.StatusID = action;
                this.TransactionResponse.ResponseCode = responseCode;
            }

        }

        /// <summary>
        /// used to update card number and expiration if an updated card account is provided
        /// </summary>
        /// <param name="updatedCardNumber">updated card number</param>
        /// <param name="updatedCardMMYY">updated card exp</param>
        public void UpdateXPCardInfo(string updatedCardNumber, string updatedCardMMYY)
        {
            if (string.IsNullOrWhiteSpace(updatedCardNumber) || string.IsNullOrWhiteSpace(updatedCardMMYY))
                return;

            if (this.CardNumber != updatedCardNumber || this.CardExpDateMMYY != updatedCardMMYY)
            {
                this.CardNumber = updatedCardNumber;
                this.CardExpDateMMYY = updatedCardMMYY;

                this.m_UpdatedCardUsed = true;
            }
        }

        private bool m_AllowAccountUpdater = false;

        public bool AllowAccountUpdater
        {
            get
            {
                return this.m_AllowAccountUpdater;
            }
            set
            {
                this.m_AllowAccountUpdater = value;
            }
        }

        private bool m_UpdatedCardUsed = false;

        /// <summary>
        /// true if an updated card account is used for transaction
        /// </summary>
        public bool UpdatedCardUsed
        {
            get
            {
                return this.m_UpdatedCardUsed;
            }
        }

        private bool m_IsRecurring = false;
        //Sravan:Start:SC
        /// <summary>
        /// used to flag a credit card charge as a recurring transaction so that we can send
        /// the correct recurring/rebill flags to FDR. this flag is only applicable for
        /// Nashville front-end users
        /// </summary>
        public bool IsRecurring
        {
            get
            {
                return this.m_IsRecurring;
            }
            set
            {
                this.m_IsRecurring = value;
            }
        }

        private bool m_IsOrgRecurring = false;

        /// <summary>
        /// used to flag a CreditCardVoid as a recurring transaction when original transaction is recurring
        /// DM-4167 alamadrid
        /// </summary>
        public bool IsOrgRecurring
        {
            get
            {
                return this.m_IsOrgRecurring;
            }
            set
            {
                this.m_IsOrgRecurring = value;
            }
        }

        private bool m_IsOrgMITSubsequent = false;

        public bool IsOrgMITSubsequent
        {
            get
            {
                return this.m_IsOrgMITSubsequent;
            }
            set
            {
                this.m_IsOrgMITSubsequent = value;
            }
        }

        private bool m_IsCIT = false;

        /// <summary>
        /// used to flag a credit card charge as a Customer Initiated Transaction so that we can send
        /// the correct CIT/MIT field to FDR. this flag is only applicable for
        /// Nashville front-end users
        /// </summary>
        public bool IsCIT
        {
            get
            {
                return this.m_IsCIT;
            }
            set
            {
                this.m_IsCIT = value;
            }
        }

        private bool m_IsCITSubsequent = false;

        public bool IsCITSubsequent
        {
            get
            {
                return this.m_IsCITSubsequent;
            }
            set
            {
                this.m_IsCITSubsequent = value;
            }
        }

        private bool m_IsMIT = false;

        /// <summary>
        /// used to flag a credit card charge as a Customer Initiated Transaction or Merchant Initiated so that we can send
        /// the correct CIT/MIT field to FDR. this flag is only applicable for
        /// Nashville front-end users
        /// </summary>
        public bool IsMIT
        {
            get
            {
                return this.m_IsMIT;
            }
            set
            {
                this.m_IsMIT = value;
            }
        }

        private bool m_IsMITSubsequent = false;

        public bool IsMITSubsequent
        {
            get
            {
                return this.m_IsMITSubsequent;
            }
            set
            {
                this.m_IsMITSubsequent = value;
            }
        }
        //Sravan:End:SC

        //Fady:Start:SC
        private bool m_Isscheduled = false;

        public bool IsScheduled
        {
            get
            {
                return this.m_Isscheduled;
            }
            set
            {
                this.m_Isscheduled = value;
            }
        }
        //Fady:End:SC

        //Ani:Start:SC
        private bool m_IsUnscheduled = false;

        public bool IsUnscheduled
        {
            get
            {
                return this.m_IsUnscheduled;
            }
            set
            {
                this.m_IsUnscheduled = value;
            }
        }

        private bool m_IsUnscheduledSubsequent = false;

        public bool IsUnscheduledSubsequent
        {
            get
            {
                return this.m_IsUnscheduledSubsequent;
            }
            set
            {
                this.m_IsUnscheduledSubsequent = value;
            }
        }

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

        //Ani:End:SC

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

        public string RCNetworkAccessInd { get; set; }


        //Code added for PXP-10619
        private string m_InitialTransactionID = string.Empty;

        public string InitialTransactionID
        {
            get
            {
                return this.m_InitialTransactionID;
            }
            set
            {
                this.m_InitialTransactionID = value;
            }
        }

        public string m_InitiatedBy = string.Empty;

        public string InitiatedBy
        {
            get
            {
                return this.m_InitiatedBy;
            }
            set
            {
                this.m_InitiatedBy = value;
            }
        }

        public string m_StoredCredentialsIndicator = string.Empty;

        public string StoredCredentialsIndicator
        {
            get
            {
                return this.m_StoredCredentialsIndicator;
            }
            set
            {
                this.m_StoredCredentialsIndicator = value;
            }

        }

        public string m_ScheduleIndicator = string.Empty;

        public string ScheduleIndicator
        {
            get
            {
                return this.m_ScheduleIndicator;
            }
            set
            {
                this.m_ScheduleIndicator = value;
            }

        }

        public string m_MarketSegment = string.Empty;

        public string MarketSegment
        {
            get
            {
                return this.m_MarketSegment;
            }
            set
            {
                this.m_MarketSegment = value;
            }

        }


        private bool m_validateStoredCredential = false;

        public bool ValidateStoredCredential
        {
            get
            {
                return this.m_validateStoredCredential;
            }
            set
            {
                this.m_validateStoredCredential = value;
            }
        }

        //Ani:Start:VPR
        private bool m_IsOnlineRefundAuth = false;

        public bool IsOnlineRefundAuth
        {
            get
            {
                return this.m_IsOnlineRefundAuth;
            }
            set
            {
                this.m_IsOnlineRefundAuth = value;
            }
        }

        //Ani:End:VPR
        //Start code added for PXP-14473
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

        //PXP-15135 - Ani

        public string m_CRMBillingModel = string.Empty;

        public string CRMBillingModel
        {
            get
            {
                return this.m_CRMBillingModel;
            }
            set
            {
                this.m_CRMBillingModel = value;
            }

        }

        //End PXP-15135 - Ani


        //Start PXP-16274
        // Fady Massoud 02-18-2021
        public string m_CRMSubscriptionProductDesc = string.Empty;
        public string CRMSubscriptionProductDesc
        {
            get
            {
                return this.m_CRMSubscriptionProductDesc;
            }
            set
            {
                this.m_CRMSubscriptionProductDesc = value;
            }
        }
        //End PXP-16274

        //PCCSConsents table primary ID
        public int PCCSConsentID { get; set; }

        //DM-4102
        private bool m_SubscriptionAmtFixed = false;
        public bool SubscriptionAmtFixed
        {
            get
            {
                return this.m_SubscriptionAmtFixed;
            }
            set
            {
                this.m_SubscriptionAmtFixed = value;
            }
        }
    }
}
