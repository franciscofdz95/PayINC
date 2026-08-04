using System;
using System.Collections.Generic;

namespace PaymentXP.BusinessObjects
{
    public class Constant
    {

        

        #region " Credit Card - Transaction Types "

        public const int TRANSTYPE_CREDIT_AUTHONLY = 310;			// Authorization
        public const int TRANSTYPE_CREDIT_SETTLE = 311;				// Settle
        public const int TRANSTYPE_CREDIT_CHARGE = 312;				// Charge
        public const int TRANSTYPE_CREDIT_VOID = 313;				// Void
        public const int TRANSTYPE_CREDIT_RETURN = 314;				// Credit
        public const int TRANSTYPE_CREDIT_COMMTEST = 315;			// CommTest
        public const int TRANSTYPE_CREDIT_TIMEOUTREVERSAL = 316;	// TimeOutReversal        

        #endregion

        #region " Terminal Types "
        //public const int TERMINAL_TYPE_UNKNOWN = 0;
        //public const int TERMINAL_TYPE_DASSAULT_2U = 1;
        //public const int TERMINAL_TYPE_DASSAULT_2UD = 2;
        //public const int TERMINAL_TYPE_NURIT_2060 = 3;
        //public const int TERMINAL_TYPE_NURIT_2080 = 4;
        //public const int TERMINAL_TYPE_NURIT_2080P = 5;
        //public const int TERMINAL_TYPE_NURIT_2085 = 6;
        //public const int TERMINAL_TYPE_NURIT_2085P = 7;
        //public const int TERMINAL_TYPE_DASSAULT_PIN_PAD = 8;
        //public const int TERMINAL_TYPE_OMNI_3300 = 9;
        //public const int TERMINAL_TYPE_TRANS_330 = 10;
        //public const int TERMINAL_TYPE_NURIT_3010 = 12;
        //public const int TERMINAL_TYPE_OMNI_3200 = 13;
        //public const int TERMINAL_TYPE_EXADIGM_MATE_PLUS = 14;
        //public const int TERMINAL_TYPE_NMC_VIRTUAL_TERMINAL = 15;
        //public const int TERMINAL_TYPE_OMNI_3750 = 18;
        #endregion

        #region " Terminal Status "

        public const int TERMINAL_STATUS_CREATED = 5;
        public const int TERMINAL_STATUS_BUILD_REQUESTED = 10;
        public const int TERMINAL_STATUS_PROFILE_BUILT = 20;
        public const int TERMINAL_STATUS_DOWNLOADED = 30;
        public const int TERMINAL_STATUS_ACTIVE = 40;
        public const int TERMINAL_STATUS_DISABLED = 50;

        #endregion

        #region " Account Status "
        //public const int ACCOUNT_STATUS_IDLE = 0;
        //public const int ACCOUNT_STATUS_ACTIVE = 1;
        //public const int ACCOUNT_STATUS_DISABLED = 2;
        #endregion

        #region " POS Entry Mode "

        public const int ENTRYMODE_MANUAL = 300;
        public const int ENTRYMODE_SWIPE = 301;
        public const int ENTRYMODE_VOICE = 302;
        #endregion

        #region " Transaction Results "
        //public const int TRANS_RESULT_SUCCESS = 300;
        //public const int TRANS_RESULT_SYSTEM_ERROR = 305;
        //public const int TRANS_RESULT_TERMINAL_DISABLED = 318;
        //public const int TRANS_RESULT_PROVIDER_DENIAL = 319;
        //public const int TRANS_RESULT_INPROCESS = 399;
        #endregion

        #region " Transaction Result Message "
        public const string TRANSMSG_RESULT_SUCCESS = "APPROVED";
        public const string TRANSMSG_RESULT_SYSTEM_ERROR = "SYSTEM_ERROR";
        public const string TRANSMSG_RESULT_TERMINAL_DISABLED = "TERMINAL_DISABLED";
        public const string TRANSMSG_RESULT_PROVIDER_DENIAL = "DECLINED";
        public const string TRANSMSG_RESULT_INPROCESS = "INPROCESS";
        #endregion

        #region " Processor Codes "

        public const int PROCESSOR_BUYPASS = 1;
        public const int PROCESSOR_CONCORD = 2;
        public const int PROCESSOR_VITAL = 3;
        public const int PROCESSOR_FDR = 4;
        public const int PROCESSOR_NASHVILLE = 5;
        public const int PROCESSOR_NORTH = 6;
        public const int PROCESSOR_SPI = 7;
        public const int PROCESSOR_CAIXA = 8;
        public const int PROCESSOR_EFSNET = 9;

        #endregion

        #region " Result ID "

        public const int RESULT_INPROCESS = 399;
        public const int RESULT_SUCCESS = 0;	//300;		
        public const int RESULT_SYSTEM_ERROR = 5;	//305;
        public const int RESULT_INVALID_TERMINAL = 6;	//306;
        public const int RESULT_INVALID_CLERK = 7;	//307;
        public const int RESULT_NOT_AUTHORIZED = 8;	//308;
        public const int RESULT_INVALID_ACCOUNT = 9;	//309;		
        public const int RESULT_INSUFFICIENT_FUNDS = 10;	//310;
        public const int RESULT_CARD_ALREADY_ACTIVE = 11;	//311;
        public const int RESULT_CARD_NOT_ACTIVE = 12;	//312;
        public const int RESULT_MAX_VALUE_EXCEEDED = 13;	//313;	
        public const int RESULT_DISABLED_ACCOUNT = 14;	//314;
        public const int RESULT_DISABLED_PRODUCT = 15;	//315;
        public const int RESULT_INVALID_TRANSACTION = 16;	//316;
        public const int RESULT_NOTHING_TO_REDEEM = 17;	//317;
        public const int RESULT_CANCELLED_TERMINAL = 18;	//318;
        public const int RESULT_PROVIDER_DENIAL = 19;	//319;
        public const int RESULT_TIMEOUT = 20;	//320;
        public const int RESULT_AVS_ZIPCODE_NO_MATCH = 21;	//321;
        public const int RESULT_AVS_ADDRESS_NO_MATCH = 22;	//322;
        public const int RESULT_AVS_ZIPCODE_ADDRESS_NO_MATCH = 23;	//323;
        public const int RESULT_AVS_INELIGIBLE_TRANSACTION = 24;	//324;
        public const int RESULT_AVS_SYSTEM_UNAVAILABLE = 25;	//325;		
        public const int RESULT_CVV_NO_MATCH = 26;	//326;
        public const int RESULT_CVV_NOT_PROCESSED = 27;	//327;
        public const int RESULT_CVV_ISSUER_NOT_REGISTERED = 28;	//328;
        public const int RESULT_LOYALTY_NOT_ENABLED = 29;	//329;
        public const int RESULT_LOYALTY_INVALID_VOID_REQUEST = 30;	//330;
        public const int RESULT_LOYALTY_INVALID_REDEEM_REQUEST = 31;	//331;

        public const int RESULT_REVIEW = 33;

        public const int RESULT_INVALID_INPUT_DATA = 86;	//386;
        public const int RESULT_MANDATORY_DATA = 87;	//387;
        public const int RESULT_INVALID_RESPONSE_DATA = 88;	//388;
        public const int RESULT_INVALID_MESSAGE_TYPE = 89;	//389;
        public const int RESULT_MISSING_CONFIGFILE = 90;	//390;
        public const int RESULT_REQUEST_TIMEOUT = 91;	//391;
        public const int RESULT_RESPONSE_TIMEOUT = 92;	//392;
        public const int RESULT_3DS_PENDING = 93;	//393;
        public const int RESULT_3DS_SUCCESS = 94;	//394;
        public const int RESULT_VELOCITY_CHECK_ERROR = 95;	//395;
        public const int RESULT_UNKNOWN = 99;	//999; 		
     
        #endregion

        #region " Result Message "

        public const string RESULTMSG_SUCCESS = "APPROVED";
        public const string RESULTMSG_SYSTEM_ERROR = "SYSTEM_ERROR";
        public const string RESULTMSG_INVALID_TERMINAL = "INVALID_TERMINAL";
        public const string RESULTMSG_INVALID_CLERK = "INVALID_CLERK";
        public const string RESULTMSG_NOT_AUTHORIZED = "NOT_AUTHORIZED";
        public const string RESULTMSG_INVALID_ACCOUNT = "INVALID_ACCOUNT";
        public const string RESULTMSG_INSUFFICIENT_FUNDS = "INSUFFICIENT_FUNDS";
        public const string RESULTMSG_CARD_ALREADY_ACTIVE = "CARD_ALREADY_ACTIVE";
        public const string RESULTMSG_CARD_NOT_ACTIVE = "CARD_NOT_ACTIVE";
        public const string RESULTMSG_MAX_VALUE_EXCEEDED = "MAX VALUE EXCEEDED";
        public const string RESULTMSG_DISABLED_ACCOUNT = "DISABLED_ACCOUNT";
        public const string RESULTMSG_DISABLED_PRODUCT = "DISABLED_PRODUCT";
        public const string RESULTMSG_INVALID_TRANSACTION = "INVALID_TRANSACTION";
        public const string RESULTMSG_NOTHING_TO_REDEEM = "NOTHING_TO_REDEEM";
        public const string RESULTMSG_CANCELLED_TERMINAL = "CANCELLED_TERMINAL";
        public const string RESULTMSG_PROVIDER_DENIAL = "DECLINED";
        public const string RESULTMSG_TIMEOUT = "TIMEOUT";
        public const string RESULTMSG_AVS_ZIPCODE_NO_MATCH = "AVS_ZIPCODE_NO_MATCH";
        public const string RESULTMSG_AVS_ADDRESS_NO_MATCH = "AVS_ADDRESS_NO_MATCH";
        public const string RESULTMSG_AVS_ZIPCODE_ADDRESS_NO_MATCH = "AVS_ZIPCODE_ADDRESS_NO_MATCH";
        public const string RESULTMSG_AVS_INELIGIBLE_TRANSACTION = "AVS_INELIGIBLE_TRANSACTION";
        public const string RESULTMSG_AVS_SYSTEM_UNAVAILABLE = "AVS_SYSTEM_UNAVAILABLE";
        public const string RESULTMSG_CVV_NO_MATCH = "CVV_NO_MATCH";
        public const string RESULTMSG_CVV_NOT_PROCESSED = "CVV_NOT_PROCESSED";
        public const string RESULTMSG_CVV_ISSUER_NOT_REGISTERED = "CVV_ISSUER_NOT_REGISTERED";
        public const string RESULTMSG_LOYALTY_NOT_ENABLED = "LOYALTY_NOT_ENABLED";
        public const string RESULTMSG_LOYALTY_INVALID_VOID_REQUEST = "LOYALTY_INVALID_VOID_REQUEST";
        public const string RESULTMSG_LOYALTY_INVALID_REDEEM_REQUEST = "LOYALTY_INVALID_REDEEM_REQUEST";
        public const string RESULTMSG_REBILL_DECLINED = "CANNOT REBILL TRANSACTION";

        public const string RESULTMSG_INVALID_INPUT_DATA = "INVALID_INPUT_DATA";
        public const string RESULTMSG_MANDATORY_DATA = "MANDATORY_DATA";
        public const string RESULTMSG_INVALID_RESPONSE_DATA = "INVALID_RESPONSE_DATA";
        public const string RESULTMSG_INVALID_MESSAGE_TYPE = "INVALID_MESSAGE_TYPE";
        public const string RESULTMSG_MISSING_CONFIGFILE = "MISSING_CONFIGFILE";
        public const string RESULTMSG_REQUEST_TIMEOUT = "REQUEST_TIMEOUT";
        public const string RESULTMSG_RESPONSE_TIMEOUT = "RESPONSE_TIMEOUT";
        public const string RESULTMSG_3DS_PENDING = "3DS_PENDING";
        public const string RESULTMSG_3DS_SUCCESS = "3DS_SUCCESS";
        public const string RESULTMSG_VELOCITY_CHECK_ERROR = "VELOCITY_CHECK_ERROR";
        public const string RESULTMSG_UNKNOWN = "UNKNOWN";

        #endregion


        #region - Response Code
        /// <summary>
        /// Fady Massoud 03-02-2021
        /// PXP-16276
        /// </summary>
        public const string ResponseCode_NOTALLOWED_AMOUNT = "957";      
        #endregion 
        #region - Response Msg
        /// <summary>
        /// Fady Massoud 03-02-2021
        /// PXP-16276
        /// </summary>
        public const string ResponseMsg_NOTALLOWED_AMOUNT = "Not Approved to Process Transaction";        	 
        #endregion

        #region " NMI API Condition Field Codes "

        public const string NMI_RESULT_CONDITION_PENDING= "pending";
        public const string NMI_RESULT_CONDITION_PENDINGSETTLEMENT = "pendingsettlement";
        public const string NMI_RESULT_CONDITION_FAILED = "failed";
        public const string NMI_RESULT_CONDITION_CANCELED = "canceled";
        public const string NMI_RESULT_CONDITION_COMPLETE = "complete";

        #endregion

        //For pxp-6736 - Added by abarua
        public const string BeneficialOwnerErrorMsg = "Please select at least one Equity";

        public const string AuthorizedSignatureErrorMsg = "Please select at least one Controller(Authorized Signature)";

        public static readonly string OWNERSHIP_SOLE_PROPRIETORSHIP = "820184DE-0254-442C-A8DF-11CFC1C7D98D";

        public static readonly string OWNERSHIP_PARTNERSHIP = "BA1DACE5-84EC-44E3-9E56-95DAE9BE304B";
        public static readonly string OWNERSHIP_PUBLIC_CORPORATION = "30AFADE6-8182-46A1-945B-4D6AE317E6DD";
        public static readonly string OWNERSHIP_PRIVATE_CORPORATION = "367A91D0-37F2-4A9A-9E8B-600AB70A6E42";
        public static readonly string OWNERSHIP_TAX_EXEMPT = "65CBC491-AE82-4CCC-ABE0-B187A6FA7EBF";
        public static readonly string OWNERSHIP_LIMITED_LIABILITY_COMPANY = "2F2B73B8-0F74-413A-BA97-DEBEC48A24FA";

        public const string BenefeciaryOwnerErrorMsg = "Please check at least one Beneficiary Owner or Actual Authorized Signature.";

        //added by koshlendra for PXP-4979 start
        public const string BenefeciaryOwnerErrorMsgForWoodForest = "Please check Beneficiary Owner and/or Controller for Owner";
        //added by koshlendra for PXP-4979 end

        //PXP-9750 Rohit Thakur >> Start
        public const string IssueMasterAccount = "Please de-register this merchant account from MC High Risk Registration. Please note this is a Master account, MC register fee has been removed from FDR.";
        public const string IssueChildAccount = "Please de-register this merchant account from MC High Risk Registration.";       
        //PXP-9750 Rohit Thakur >> End
        public const string IssueVisaAccount = "Please de-register this merchant account from V High Risk Registration. Please note this is a Master account, V register fee has been removed from FDR.";
        public const string IssueVisaChildAccount = "Please de-register this merchant account from V High Risk Registration.";

        public const string NewVerticalandVerticalMarketsChecked = "New Vertical checked but no Vertical Market selected for merchant";   //PXP-9051 RThakur
        public const string CrmTppInactive = "CRM TPP Registration is Inactive. Press OK if you want to move application to CU queue."; //PXP-9348 RThakur
        public const string CrmTppNA = "CRM TPP Registration is NA. Press OK if you want to move application to CU queue.";       //PXP-9348 RThakur

        #region "NMI Constants"
        //PXP-7899 Sanidhya start
        public const string ActiveCRMUID = "6BE34551-1C03-4727-82FF-41E554183819";
        public const string CRM_Type = "CRM";
        //PXP-7899 Sanidhya end
        public const string CrmUID = "5A80E58F-5433-4A01-9B45-D54B3EBF13BA"; //PXP-9348 RThakur
        #endregion

        public static readonly List<CardType> Discover_Dinners_JCB_CardTypes = new List<CardType> { CardType.CT_302_Discover_06_16, CardType.CT_310_Diners_03_14, CardType.CT_309_JCB_03_16 };
        public static readonly List<CardType> Mastercard_CardTypes = new List<CardType>() {
                        CardType.CT_305_MasterCard_05_16,
                        CardType.CT_305_MasterCard_15_16,
                        CardType.CT_305_MasterCard_36_16,
                        CardType.CT_315_MasterCard_07_16 };


        public static readonly int[] MaxVolumeIds = new int[] { 71, 72, 73, 74 };
    }

    /// <summary>
    /// Ani - 10/22/2024
    /// DM-6032, DM-6033
    /// </summary>
    public class ResponseErrors
    {
        public struct MonthlyTransactionVolume
        {
            public const int ResponseCode = 810;
            public const string ResponseMessage = "Exceeded approved monthly {0} sales volume";
        }
    }
}
