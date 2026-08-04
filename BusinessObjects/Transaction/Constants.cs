using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Configuration;
using System.Web.UI.DataVisualization.Charting;

namespace PaymentXP.BusinessObjects
{
    public class Constants
    {
        //constant"

        //Provide querystring parameter name consistancy
        public const String QUERYSTRING_USERUID = "UserUID";
        public const String QUERYSTRING_TOKEN = "Token";
        public const String QUERYSTRING_TOKENID = "TokenId";
        public const String QUERYSTRING_MERCHANTAPPUID = "MerchantAppUID";
        public const String QUERYSTRING_SINGLE_SIGN_ON = "TRX";

        //Status for ETF
        public const String ETF_OPEN = "D3B579B8-2F7A-4694-9C88-7ED48ECEA84C";
        public const String ETF_CLOSED = "B021BFC2-3FDF-4663-995E-025497AA6CB7";
        public const String ETF_EXECUTIVE_APPROVED = "A2B6211A-4F6E-4E5B-8A0E-143E4CB4686D";
        public const String ETF_RETURNED = "01D89CFC-ADAC-45C8-9FD1-1ED9D3601529";
        public const String ETF_ETF_WAIVED = "4DF33BF2-25F5-4C67-B67E-267DE51DD3DB";
        public const String ETF_PENDING = "F167C298-BE71-4A6F-A7E1-6F3B5AEC4C1D";
        public const String ETF_MANAGER_APPROVED = "2835981F-E18D-4844-BC3F-DEA4B60F4081";
        public const String ETF_SUBMIT_ACH = "A434851D-4628-44A0-8C74-F5C22F9FA5C0";
        public const String ETF_PENDING_APPROVAL = "688404D0-5ADC-43B6-88A8-A89E846A3682";

        //Status for the Lead
        //public const String N_A = "58F2CAD1-63F1-46CA-A31C-028844CD1081";
        public const String LEADSTATUS_APPLICATIONRECEIVED = "A0D71501-D989-4C2E-A00E-040E9D64E8DD";
        //public const String SET_UPCALL = "805187B7-BFC3-4B4B-906F-1268E0690E26";
        public const String LEADSTATUS_FOLLOWUP = "8046F066-0EB0-4C0B-BBDE-13912F2DBD71";
        public const String LEADSTATUS_FILEINREVIEW = "71371612-989D-4E88-B8F8-2EDEB1511CEB";
        public const String LEADSTATUS_DECLINED = "E65B84F9-A5C2-4D98-9B1B-57CF7660E9DE";
        public const String LEADSTATUS_WRONGCONTACTINFO = "1EACB54E-B6FF-426E-A651-8EA41D2FEE22";
        public const String LEADSTATUS_APPLICATIONSENT = "0DD5DE53-7BBF-4520-90DA-9F0134C366B6";
        public const String LEADSTATUS_INCOMMUNICATION = "14CC41A5-5047-420E-AF45-A56DF6BC796B";
        public const String LEADSTATUS_STATEMENTSRECEIVED = "465F6A57-AC67-4340-9A6B-AF25A61F3C6E";
        public const String LEADSTATUS_NEW = "410AC5DC-2721-459A-B346-BFB51662E231";
        public const String LEADSTATUS_ASSIGNED = "CA64EB30-8BCC-41E5-B36E-C7948BF6A4D9";
        //public const String CLOSINGCALL = "56370AE0-1341-462D-A154-CF6258524759";
        //public const String MISSINGPHONE = "99994657-A5E3-47C7-BCF4-D0F8227B57C9";
        public const String LEADSTATUS_NOANSWER = "BF197914-47A6-4533-BD25-D793A0890E69";
        public const String LEADSTATUS_NOTINTERESTED = "6ED2AA9D-BCB0-4F04-9080-E3731628D585";
        public const String LEADSTATUS_WITHDRAWN = "8F6AF7B8-C425-492B-B224-E8E6253A827B";
        //public const String APPLICATIONCREATED = "359A038C-B86F-47C2-8990-EC5DFC800211";
        public const String LEADSTATUS_APPROVED = "D7939122-0886-4F91-8AA5-F7CE02EFBD05";

        //Followup Status for the Lead
        public const String GENERAL = "C111CF77-BA7B-4393-B208-3B7393C42E92";
        public const String HOT = "6861B73B-901A-4024-833C-943089355D0B";

        //for retention pending cancelation
        //public const String RETENTION_PENDING_CANCELLATION = "E02C5A97-86D9-434B-BB32-EEDD5C56D1F0";
        public const String RETENTION_PENDING_CANCELLATION = "DF56BE69-1C2D-4465-BCDB-BD2CE97566C4";
        //RegularExpressions
        public const String EmailRegex = @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"; //Expression to validate Email.

        //Alerts - alert constants deprecated, please use enum for alerts in PaymentXP.BusinessObjects.Alerts
        //public const string ALERT_HIGHSALESDAY = "f14b803c-049b-4099-91fb-18a916238644";
        //public const string ALERT_ACCOUNTPENDINGREMINDER = "a1b31cbb-1b6e-4b38-87ad-5d16544bfd64";
        //public const string ALERT_APPROVEDVOLUMEWARNING = "40b49e9c-3ed4-45a3-b653-5213bae66322";
        //public const string ALERT_NEWSPROMOTIONALALERT = "20bc5016-49a4-43ae-b5ac-7cb64b2790a7";
        //public const string ALERT_ACTIVEMERCHANT = "155370cd-9fd0-46e5-a651-833b2a48744f";
        //public const string ALERT_LOWACTIVITY = "5de836d1-41d4-485f-be38-ada50988c0a7";
        //public const string ALERT_FINANCIALALERT = "f07f3053-b700-4adb-9fc1-d2e114c906a8";
        //public const string ALERT_NOACTIVITY = "69707c04-7204-412a-8533-fbe1fe06d78d";

        //public const string ALERT_CLIENTSERVICEUPDATE = "0d57827c-c71d-4963-85f1-2f970c052aa7";
        //public const string ALERT_STATUSNOTIFICATION = "95139323-aeb4-4cc4-92ef-4b7a450ffadd";
        //public const string ALERT_ACCOUNTPENDING = "0a78483b-fce1-42c3-910b-66853b3ad9d9";
        //public const string ALERT_CLOSEDACCOUNT = "e6ed9e8a-0a63-4c0c-8153-8f2a0c0c7b6e";
        //public const string ALERT_COLLECTIONS = "6d13d31f-9380-4f3a-b68a-8feb5b769850";
        //public const string ALERT_RISKUPDATE = "b52fe119-b3b3-4d73-ad5d-ae7176e53ad1";
        //public const string ALERT_MERCHANTTICKETS = "9efe527e-70ba-4eec-8048-1673d59f30c1";

        //// DataTypes
        //public const int INTEGER = 1;
        //public const int PERCENT = 2;
        //public const int MONEY = 3;
        //public const int TINYINT = 4;
        //public const int BIT = 5;

        // recurring
        public static TimeSpan SCHEDULERUNTIME = new TimeSpan(18, 00, 00);
        public const int MAXWEEKDAY = 7;
        public const int FIRSTDAY = 1;
        public const int MAXFEBDAY = 28;
        public const int MAXMONTHDAYS = 30;
        public const int LASTWEEK = 5;          //assumption

        //constant (int) - storedvalue - Trans Type
        public const int TRANSTYPE_STOREDVALUE_ACTIVATE = 300;				// Activate
        public const int TRANSTYPE_STOREDVALUE_DEBIT = 301;				// Sale
        public const int TRANSTYPE_STOREDVALUE_RETURN = 302;				// Return
        public const int TRANSTYPE_STOREDVALUE_RECHARGE = 303;				// Recharge
        public const int TRANSTYPE_STOREDVALUE_BALANCE_INQ = 304;				// Balance Inq
        public const int TRANSTYPE_STOREDVALUE_DEACTIVATE = 305;				// Deactivate
        public const int TRANSTYPE_STOREDVALUE_TIMEOUTREVERSAL = 306;				// TimeOutReversal
        public const int TRANSTYPE_STOREDVALUE_VOIDTRANS = 307;				// VoidTransaction
        //	public const int TRANSTYPE_STOREDVALUE_ONLINERECHARGE	= 308;
        public const int TRANSTYPE_STOREDVALUE_SALES_RPT = 309;				// Online sales report

        //constant (int) - Loyalty - Trans Type
        public const int TRANSTYPE_LOYALTY_ACTIVATE = 330;	//Loyalty activate
        public const int TRANSTYPE_LOYALTY_SALE = 331;  //Loyalty sale
        public const int TRANSTYPE_LOYALTY_REDEMPTION = 332;	//Loyalty redemption        
        public const int TRANSTYPE_LOYALTY_BALANCE_INQ = 334;	//Loyalty Balance Inq
        public const int TRANSTYPE_LOYALTY_DEACTIVATE = 335;  //Loyalty deactivate
        public const int TRANSTYPE_LOYALTY_VOID = 337;	//Loyalty void        

        //constant (int) - Loyalty - Product Type
        public const int PRODUCTTYPE_LOYALTY_INSTANT_REWARDS = 1;    //instant rewards
        public const int PRODUCTTYPE_LOYALTY_COLLECTED_POINTS = 2;    //collected points
        public const int PRODUCTTYPE_LOYALTY_VISIT_REWARDS = 3;	//visit rewards        
        public const int PRODUCTTYPE_LOYALTY_TIERED_PRIZES = 4;	//tiered prizes             

        //constant (int) - Terminal type
        public const int TERMINAL_TYPE_UNKNOWN = 0;
        public const int TERMINAL_TYPE_DASSAULT_2U = 1;
        public const int TERMINAL_TYPE_DASSAULT_2UD = 2;
        public const int TERMINAL_TYPE_NURIT_2060 = 3;
        public const int TERMINAL_TYPE_NURIT_2080 = 4;
        public const int TERMINAL_TYPE_NURIT_2080P = 5;
        public const int TERMINAL_TYPE_NURIT_2085 = 6;
        public const int TERMINAL_TYPE_NURIT_2085P = 7;
        public const int TERMINAL_TYPE_DASSAULT_PIN_PAD = 8;
        public const int TERMINAL_TYPE_OMNI_3300 = 9;
        public const int TERMINAL_TYPE_TRANS_330 = 10;
        public const int TERMINAL_TYPE_NURIT_3010 = 12;
        public const int TERMINAL_TYPE_OMNI_3200 = 13;
        public const int TERMINAL_TYPE_EXADIGM_MATE_PLUS = 14;
        public const int TERMINAL_TYPE_NMC_VIRTUAL_TERMINAL = 15;
        public const int TERMINAL_TYPE_OMNI_3750 = 18;

        //constant (int) - Terminal Status
        public const int TERMINAL_STATUS_CREATED = 5;
        public const int TERMINAL_STATUS_BUILD_REQUESTED = 10;
        public const int TERMINAL_STATUS_PROFILE_BUILT = 20;
        public const int TERMINAL_STATUS_DOWNLOADED = 30;
        public const int TERMINAL_STATUS_ACTIVE = 40;
        public const int TERMINAL_STATUS_DISABLED = 50;

        //constant (int) - Account Status
        public const int ACCOUNT_STATUS_IDLE = 0;
        public const int ACCOUNT_STATUS_ACTIVE = 1;
        public const int ACCOUNT_STATUS_DISABLED = 2;

        //constant (int) - Entry Mode
        public const int ENTRYMODE_MANUAL = 300;
        public const int ENTRYMODE_SWIPE = 301;
        public const int ENTRYMODE_VOICE = 302;

        //constant (int) - Trans Result
        public const int TRANS_RESULT_SUCCESS = 300;
        public const int TRANS_RESULT_SYSTEM_ERROR = 305;
        public const int TRANS_RESULT_TERMINAL_DISABLED = 318;
        public const int TRANS_RESULT_PROVIDER_DENIAL = 319;
        public const int TRANS_RESULT_INPROCESS = 399;

        //constant (string) - Trans Result Message
        public const string TRANSMSG_RESULT_SUCCESS = "APPROVED";
        public const string TRANSMSG_RESULT_SYSTEM_ERROR = "SYSTEM_ERROR";
        public const string TRANSMSG_RESULT_TERMINAL_DISABLED = "TERMINAL_DISABLED";
        public const string TRANSMSG_RESULT_PROVIDER_DENIAL = "DECLINED";
        public const string TRANSMSG_RESULT_INPROCESS = "INPROCESS";

        //constant (int) - creditcard - processor
        public const int CCPROCESSOR_BUYPASS = 1;
        public const int CCPROCESSOR_CONCORD = 2;
        public const int CCPROCESSOR_VITAL = 3;
        public const int CCPROCESSOR_FDR = 4;
        public const int CCPROCESSOR_NASHVILLE = 5;
        public const int CCPROCESSOR_NORTH = 6;
        public const int CCPROCESSOR_SPI = 7;
        public const int CCPROCESSOR_CAIXA = 8;
        public const int CCPROCESSOR_EFSNET = 9;

        //constant (int) - storedvalue - report
        public const int TRANS_TYPE = 0;
        public const int TRANS_TYPE_ID = 1;
        public const int TRANS_COUNT = 2;
        public const int TRANS_AMOUNT = 3;

        //constant (int) - storedvalue
        public const int STOREDVALUE_BASEINDEX = 300;
        public const int STOREDVALUE_CARDTYPE = 300;

        //constant (string) - storedvalue - function
        public const string ACTIVATE = "Activations";
        public const string SALE = "Redemptions";	//Sales"
        public const string RETURN = "Returns";
        public const string RECHARGE = "Recharges";
        public const string BALINQ = "Balance Inq.";

        //constant (int) - membership - attempts
        public const int CGI_SCRIPT_ADD_ATTEMPTS = 3;

        //constant (string) - membership - CGI - Script
        public const string CGI_SCRIPT_SUCCESS = "done";

        //constant (int) - Result ID
        public const int RESULT_SUCCESS = 0;	//300;		
        public const int RESULT_SYSTEM_ERROR = 5;	//305;
        //public const int RESULT_INVALID_TERMINAL = 6;	//306;
        //public const int RESULT_INVALID_CLERK_ID = 7;	//307;
        //public const int RESULT_NOT_AUTHORIZED = 8;	//308;
        //public const int RESULT_INVALID_CARD_NUMBER = 9;	//309;		
        public const int RESULT_INSUFFICIENT_FUNDS = 10;	//310;
        //public const int RESULT_CARD_ALREADY_ACTIVE = 11;	//311;
        //public const int RESULT_CARD_NOT_ACTIVE = 12;	//312;
        //public const int RESULT_MAX_VALUE_EXCEEDED = 13;	//313;	
        //public const int RESULT_DISABLED_CARD = 14;	//314;
        //public const int RESULT_DISABLED_BIN = 15;	//315;
        public const int RESULT_INVALID_TRANSACTION = 16;	//316;
        //public const int RESULT_INVALID_MERCHANT_PROFILE = 17;	//317;
        //public const int RESULT_MERCHANT_OR_TERMINAL_DISABLED = 18;	//318;
        public const int RESULT_PROVIDER_DENIAL = 19;	//319;
        //public const int RESULT_TIMEOUT = 20;	//320;
        //public const int RESULT_AVS_ZIPCODE_NO_MATCH = 21;	//321;
        //public const int RESULT_AVS_PERMIT_ERROR = 21;	//321;
        //public const int RESULT_AVS_ADDRESS_NO_MATCH = 22;	//322;
        //public const int RESULT_AVS_ZIPCODE_ADDRESS_NO_MATCH = 23;	//323;
        //public const int RESULT_AVS_INELIGIBLE_TRANSACTION = 24;	//324;
        //public const int RESULT_AVS_SYSTEM_UNAVAILABLE = 25;	//325;		
        //public const int RESULT_CVV_NO_MATCH = 26;	//326;
        //public const int RESULT_CVV_PERMIT_ERROR = 26;	//326;
        //public const int RESULT_CVV_NOT_PROCESSED = 27;	//327;
        //public const int RESULT_CVV_ISSUER_NOT_REGISTERED = 28;	//328;
        //public const int RESULT_LOYALTY_NOT_ENABLED = 29;	//329;
        //public const int RESULT_LOYALTY_INVALID_VOID_REQUEST = 30;	//330;
        //public const int RESULT_LOYALTY_INVALID_REDEEM_REQUEST = 31;	//331;
        //public const int RESULT_MERCHANT_CC_NOT_ALLOWED = 32;	//332;

        //public const int RESULT_INVALID_INPUT_DATA = 86;	//386;
        //public const int RESULT_MANDATORY_DATA = 87;	//387;
        public const int RESULT_INVALID_RESPONSE_DATA = 88;	//388;
        public const int RESULT_INVALID_MESSAGE_TYPE = 89;	//389;
        //public const int RESULT_MISSING_CONFIGFILE = 90;	//390;
        //public const int RESULT_REQUEST_TIMEOUT = 91;	//391;
        //public const int RESULT_RESPONSE_TIMEOUT = 92;	//392;
        //public const int RESULT_DUPLICATE_TRANSACTION = 93;	//393;
        //public const int RESULT_3DS_SUCCESS = 94;	//394;
        //public const int RESULT_VELOCITY_CHECK_ERROR = 95;	//395;
        //public const int RESULT_IS_PREPAID_CARD = 96;	//396;
        public const int RESULT_UNKNOWN = 99;	//999; 		
        public const int RESULT_PENDINGPAYMENT = 101; //paypal
        public const int RESULT_INPROCESS = 399;//paypal

        //constant (int) - Result Message
        public const string RESULTMSG_SUCCESS = "APPROVED";
        public const string RESULTMSG_SYSTEM_ERROR = "SYSTEM_ERROR";
        //public const string RESULTMSG_INVALID_TERMINAL = "INVALID_TERMINAL";
        //public const string RESULTMSG_INVALID_CLERK_ID = "INVALID_CLERK ID";
        //public const string RESULTMSG_NOT_AUTHORIZED = "NOT_AUTHORIZED";
        //public const string RESULTMSG_INVALID_CARD_NUMBER = "INVALID CARD NUMBER";

        public const string RESULTMSG_INSUFFICIENT_FUNDS = "INSUFFICIENT_FUNDS";
        //public const string RESULTMSG_CARD_ALREADY_ACTIVE = "CARD_ALREADY_ACTIVE";
        //public const string RESULTMSG_CARD_NOT_ACTIVE = "CARD_NOT_ACTIVE";
        //public const string RESULTMSG_MAX_VALUE_EXCEEDED = "MAX_VALUE_EXCEEDED";
        //public const string RESULTMSG_DISABLED_CARD = "DISABLED_CARD";
        //public const string RESULTMSG_DISABLED_BIN = "DISABLED_BIN";
        public const string RESULTMSG_INVALID_TRANSACTION = "INVALID_TRANSACTION";
        public const string RESULTMSG_INVALID_PENDING_SETTLEMENT = "PENDING_SETTLEMENT";
        //public const string RESULTMSG_INVALID_MERCHANT_PROFILE = "INVALID_MERCHANT_PROFILE";

        //public const string RESULTMSG_MERCHANT_OR_TERMINAL_DISABLED = "MERCHANT_OR_TERMINAL_DISABLED";
        public const string RESULTMSG_PROVIDER_DENIAL = "DECLINED";
        //public const string RESULTMSG_TIMEOUT = "TIMEOUT";
        //public const string RESULTMSG_AVS_ZIPCODE_NO_MATCH = "AVS_ZIPCODE_NO_MATCH";
        //public const string RESULTMSG_AVS_ZIPCODE_PERMIT_ERROR = "AVS ERROR";
        //public const string RESULTMSG_AVS_ADDRESS_NO_MATCH = "AVS_ADDRESS_NO_MATCH";
        //public const string RESULTMSG_AVS_ZIPCODE_ADDRESS_NO_MATCH = "AVS_ZIPCODE_ADDRESS_NO_MATCH";
        //public const string RESULTMSG_AVS_INELIGIBLE_TRANSACTION = "AVS_INELIGIBLE_TRANSACTION";
        //public const string RESULTMSG_AVS_SYSTEM_UNAVAILABLE = "AVS_SYSTEM_UNAVAILABLE";
        //public const string RESULTMSG_CVV_NO_MATCH = "CVV_NO_MATCH";
        //public const string RESULTMSG_CVV_PERMIT_ERROR = "CVV ERROR";
        //public const string RESULTMSG_CVV_NOT_PROCESSED = "CVV_NOT_PROCESSED";
        //public const string RESULTMSG_CVV_ISSUER_NOT_REGISTERED = "CVV_ISSUER_NOT_REGISTERED";
        //public const string RESULTMSG_LOYALTY_NOT_ENABLED = "LOYALTY_NOT_ENABLED";
        //public const string RESULTMSG_LOYALTY_INVALID_VOID_REQUEST = "LOYALTY_INVALID_VOID_REQUEST";
        //public const string RESULTMSG_LOYALTY_INVALID_REDEEM_REQUEST = "LOYALTY_INVALID_REDEEM_REQUEST";
        //public const string RESULTMSG_MERCHANT_CC_NOT_ALLOWED = "CREDIT CARD PROCESSING DISABLED FOR MERCHANT";
        //public const string RESULTMSG_MERCHANT_CC_NOT_ALLOWED_BLIND_CREDIT = "BLIND CREDIT DISABLED FOR MERCHANT";
        //public const int RESULT_MERCHANT_CC_NOT_ALLOWED = 32;	//332;
        //public const string RESULTMSG_INVALID_INPUT_DATA = "INVALID_INPUT_DATA";
        //public const string RESULTMSG_MANDATORY_DATA = "MANDATORY_DATA";
        public const string RESULTMSG_INVALID_RESPONSE_DATA = "INVALID_RESPONSE_DATA";
        public const string RESULTMSG_INVALID_MESSAGE_TYPE = "INVALID_MESSAGE_TYPE";
        //public const string RESULTMSG_MISSING_CONFIGFILE = "MISSING_CONFIGFILE";
        //public const string RESULTMSG_REQUEST_TIMEOUT = "REQUEST_TIMEOUT";
        //public const string RESULTMSG_RESPONSE_TIMEOUT = "RESPONSE_TIMEOUT";
        //public const string RESULTMSG_3DS_PENDING = "3DS_PENDING";
        //public const string RESULTMSG_3DS_SUCCESS = "3DS_SUCCESS";
        //public const string RESULTMSG_VELOCITY_CHECK_ERROR = "VELOCITY_CHECK_ERROR";
        public const string RESULTMSG_UNKNOWN = "UNKNOWN";
        //public const string RESULTMSG_DUPLICATE_TRANSACTION = "DUPLICATE TRANSACTION";
        //public const string RESULTMSG_IS_PREPAID_CARD = "PREPAID CARD NOT ACCCEPTED";
        //public const string RESULTMSG_DUPLICATE_DEVICE = "DUPLICATE DEVICE";
        //public const string RESULTMSG_DUPLICATE_IP = "DUPLICATE IP";
        //Ani: DM-5793
        public const string RESULTMSG_CUSTOMER_DOES_NOT_EXIST = "CUSTOMER_DOES_NOT_EXIST";

        //Merchant Application Constants
        // public const string QueueAP = "Application Processing";
        public const string QueueSS = "Sales Support";//"Relationship Management";
        public const string QueueCU = "Credit Underwriting";
        public const string QueueOP = "Operations";//"Application Boarding";
        public const string QueueRK = "Risk";
        public const string QueueDP = "Deployment";
        public const string QueueMS = "Merchant Support";//"Client Services";
        public const string QueueOA = "Online Apps";

        //public const string QUEUESTATUS_AW_PENDING = "BF168EDA-B741-40FC-9213-7FD83D35491E";
        //public const string QUEUESTATUS_AP_RECEIVED = "D96EC87C-CCB0-4C88-B9B8-2B497BA6E409";
        //public const string QUEUESTATUS_AP_PENDING = "F5FAF4FE-A132-45F6-A854-8CCFB07AA8D9";
        //public const string QUEUESTATUS_AP_WITHDRAWN = "50EF0729-906F-4CFE-96D8-01129DAFEC08";
        //public const string QUEUESTATUS_AP_SENT_UNDERWRITING = "EFCB31E9-C314-4A59-9CC9-4A471EF524D5";
        //public const string QUEUESTATUS_CU_RECEIVED = "87F2DFAE-B0EC-4208-83FC-C9488393AA61";
        //public const string QUEUESTATUS_CU_IN_REVIEW = "9A7C21B5-1FCA-4E58-ACB4-057A10D5A974";
        //public const string QUEUESTATUS_CU_PENDING = "4358B3A7-9936-448B-BEE5-FC8DB48FB9FF";
        //public const string QUEUESTATUS_CU_APPROVED = "2FDDA5E4-E80A-4155-8CB2-D5200992FA81";
        //public const string QUEUESTATUS_CU_DECLINED = "330B9533-CFCF-439E-A135-CE10C633611C";
        //public const string QUEUESTATUS_CU_WITHDRAWN = "FC8140C2-8789-4763-89E9-A86FF9153641";
        //public const string QUEUESTATUS_CU_SENT_TO_APPLICATION_BOARDING = "06AD1C86-D5FC-4919-8B87-89C8931FB640";
        //public const string QUEUESTATUS_AB_RECEIVED = "73FC4B27-98D4-40EA-B9FC-1370C564CB12";
        //public const string QUEUESTATUS_AB_FILE_BUILT = "EB1DFF71-2A3F-489E-AE7B-C1A12F54CBAF";
        //public const string QUEUESTATUS_AB_SENT_TO_DEPLOYMENT = "35C0E149-D8E2-4B59-A223-EEE410E80821";
        //public const string QUEUESTATUS_RK_RECEIVED = "B3C5096E-36D0-4DB8-82C7-8C4EC401FBE0";
        //public const string QUEUESTATUS_RK_IN_REVIEW = "85CC2592-74E0-461D-B089-DC96F59F7589";
        //public const string QUEUESTATUS_RK_SENT_TO_DEPLOYMENT = "04EB3C35-2274-48A9-8752-C471A41ABB39";
        //public const string QUEUESTATUS_DP_RECEIVED_ST = "158F32CA-4447-48CE-9CD4-ED45514E24D8";
        //public const string QUEUESTATUS_DP_RECEIVED_GS = "158F32CA-4447-48CE-9CD4-ED45514E24D9"; //New status Added 
        //public const string QUEUESTATUS_DP_BUILD_TERMINAL_FILE_GATEWAY = "D0554A82-EE05-44A4-9D2B-F874C5D1EA10";
        //public const string QUEUESTATUS_DP_SCHEDULE_DOWNLOAD_TRAINING_ST = "501FA519-AFB4-4935-8149-1929D35B8593";
        //public const string QUEUESTATUS_DP_SCHEDULE_DOWNLOAD_TRAINING_GS = "501FA519-AFB4-4935-8149-1929D35B8594";//New status Added 
        //public const string QUEUESTATUS_DP_MERCHANT_ACTIVE = "0B38A68C-D1E9-45D9-8AE0-E098BF621BC1";
        //public const string QUEUESTATUS_DP_SENT_TO_CLIENT_SERVICES = "72917208-AE07-42BE-A47C-C0C75A9F86A2";
        //public const string QUEUESTATUS_CS_RECEIVED = "A4CA9897-5719-4938-95F7-FA3D7A4BFF5B";
        //public const string QUEUESTATUS_CS_SCHEDULED_WELCOME_CALL = "F5F18138-D977-40BA-AB8C-415ABB4A0760";
        //public const string QUEUESTATUS_CS_CONDUCTED_WELCOME_CALL = "7C4F0BB4-3E7F-4644-8734-263256BE5AC1";
        //public const string QUEUESTATUS_CS_CANCELLATION = "1DB379A0-8F4C-4B9D-ACFC-092E6711DB88";
        //public const string QUEUESTATUS_CS_INACTIVE = "FC2F32C1-4359-4547-A3A9-528ADFFF6928";
        //public const string QUEUESTATUS_CS_ACTIVE = "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8";

        public const string QUEUESTATUS_SS_QA = "4C315DAA-B1B3-47F0-89F3-EF09A5522BE6";//status added for PXP-10574 by koshlendra
        public const string QUEUESTATUS_SS_DRAFT = "BF168EDA-B741-40FC-9213-7FD83D35491E";
        public const string QUEUESTATUS_SS_RECEIVED = "D96EC87C-CCB0-4C88-B9B8-2B497BA6E409";
        public const string QUEUESTATUS_SS_APP_INCOMPLETE = "F5FAF4FE-A132-45F6-A854-8CCFB07AA8D9"; //changed QUEUESTATUS_AP_PENDING to RM_incomplete
        public const string QUEUESTATUS_SS_WITHDRAWN = "50EF0729-906F-4CFE-96D8-01129DAFEC08";
        public const string QUEUESTATUS_CU_RECEIVED = "87F2DFAE-B0EC-4208-83FC-C9488393AA61";
        public const string QUEUESTATUS_CU_RECEIVED_PD = "1AA190B1-C964-4636-A01E-3177E546836E";
        public const string QUEUESTATUS_CU_PENDING = "4358B3A7-9936-448B-BEE5-FC8DB48FB9FF";
        public const string QUEUESTATUS_CU_PRECHECK = "FBF6526B-3173-4826-8D6F-4189586F15ED";
        public const string QUEUESTATUS_CU_SUBMITTED_TO_BANK = "4358B3A7-9936-448B-BEE5-FC8DB48FB9EE";
        public const string QUEUESTATUS_CU_BANK_REQUESTED = "B0535662-2335-4220-A67F-A729C3617159";
        public const string QUEUESTATUS_CU_IN_REVIEW = "9A7C21B5-1FCA-4E58-ACB4-057A10D5A974";
        public const string QUEUESTATUS_CU_APPROVED = "2FDDA5E4-E80A-4155-8CB2-D5200992FA81";
        public const string QUEUESTATUS_CU_DECLINED = "330B9533-CFCF-439E-A135-CE10C633611C";
        public const string QUEUESTATUS_CU_WITHDRAWN = "FC8140C2-8789-4763-89E9-A86FF9153641";
        public const string QUEUESTATUS_OP_RECEIVED = "73FC4B27-98D4-40EA-B9FC-1370C564CB12";
        public const string QUEUESTATUS_OP_REVIEW = "CA5E077F-7C05-497C-8F10-B0D444B122B0";
        public const string QUEUESTATUS_OP_QA = "257366A4-F6B2-4A51-8D17-EC4C2C2843D0";
        public const string QUEUESTATUS_DP_RECEIVED_HARDWARE = "158F32CA-4447-48CE-9CD4-ED45514E24D8";
        public const string QUEUESTATUS_DP_RECEIVED_SOFTWARE = "158F32CA-4447-48CE-9CD4-ED45514E24D9";
        //public const string QUEUESTATUS_DP_SCHEDULE_DOWNLOAD_TRAINING_HARDWARE = "501FA519-AFB4-4935-8149-1929D35B8593";
        //DM-507 - Chandra
        public const string QUEUESTATUS_DP_REVIEW = "501FA519-AFB4-4935-8149-1929D35B8593";
        public const string QUEUESTATUS_DP_SCHEDULE_DOWNLOAD_TRAINING_SOFTWARE = "501FA519-AFB4-4935-8149-1929D35B8594";
        public const string QUEUESTATUS_MS_RECEIVED = "A4CA9897-5719-4938-95F7-FA3D7A4BFF5B";
        public const string QUEUESTATUS_MS_SCHEDULED_WELCOME_CALL = "F5F18138-D977-40BA-AB8C-415ABB4A0760";
        public const string QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL = "7C4F0BB4-3E7F-4644-8734-263256BE5AC1";
        public const string QUEUESTATUS_MS_PENDING_CANCELLATION = "DF56BE69-1C2D-4465-BCDB-BD2CE97566C4";
        public const string QUEUESTATUS_MS_CANCELLATION = "1DB379A0-8F4C-4B9D-ACFC-092E6711DB88";
        public const string QUEUESTATUS_MS_INACTIVE = "FC2F32C1-4359-4547-A3A9-528ADFFF6928";
        public const string QUEUESTATUS_MS_ACTIVE = "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8";
        public const string QUEUESTATUS_CU_3DEDECISION = "908C113F-287F-4510-80AC-2D23FC5FA5E3";

        //Added by asheesh for PXP-8412
        public const string QUEUESTATUS_CRM_NA = "77A237D2-9E64-4931-8614-9F9FDB705737";

        //Agents Status
        public const string QUEUESTATUS_AGENT_ACTIVATED = "997AB401-1075-4193-8B16-09475F680B2A";
        public const string QUEUESTATUS_AGENT_ENTERED = "5EF3C0E3-2D70-4042-A692-1C44566B562A";

        //Added by asheesh for PXP-8896
        public const string CRM_LimeLight = "AD99465C-28E6-443A-BFF7-D1E63412B22E";
        public const string CRM_Konnektive = "E622361F-CDA8-4B12-BE2F-1685315CF205";


        //Roles//PXP-5444 //PXP-7674 abarua
        public const string ROLE_COMPLIANCE = "D050A856-7897-4FDF-882D-A6B05197B8D1";
        public const string ROLE_COLLECTIONS = "85D4F8A5-7D70-40AE-9242-FE0B0737DE2C";
        public const string ROLE_BANK = "8662169A-186E-4001-BC40-173C1DEC8578";
        public const string ROLE_CREDIT_UNDERWRITING = "AF339F12-A1D4-43BD-8E5F-238D4B20F580";
        public const string ROLE_AGENT = "640BE7F9-1DF9-4510-AE98-29A9B3814D6A";
        public const string ROLE_APPLICATION_BOARDING = "6197AEC4-DAB3-4F98-9744-29FB7FA182E1";
        public const string ROLE_APPLICATION_PROCESSING = "F8A171AB-A609-4125-BCB3-3362213B0366";
        public const string ROLE_ADMIN = "0C3E6ADC-418C-4A00-90F2-4C559D378E63";
        public const string ROLE_DEPLOYMENT = "65E97A5D-634E-4BC0-A4D1-5B8080A46EEF";
        public const string ROLE_HOME = "ED59830D-EE57-4649-9DE1-7DFE64E181FA";
        public const string ROLE_ACCOUNTING = "8AA21143-7A97-461C-AAA3-99482DB75876";
        public const string ROLE_IT = "8D21FC11-583E-41F8-B73F-AC805CF21193";
        public const string ROLE_MERCHANT = "A6A9EB47-6312-4E5A-8342-ACAF457D8322";
        public const string ROLE_CLIENT_SERVICES = "EB91AAA2-6885-4E00-ACDD-BFF203BCBD36";
        public const string ROLE_AGENT_RELATIONS = "EBAAA779-DD46-486C-BA2E-CB5B8A9A477A";
        public const string ROLE_RISK = "40B9E618-3BCB-4258-A367-CFB81F6F9B10";
        public const string ROLE_FIRSTTEAM = "A094E9C6-E5BF-4536-B534-532DAE90F687";
        public const string ROLE_SPECIALACCESS = "BADEB1A4-0A8F-4C9A-866D-F99A9BE7C029";
        public const string ROLE_SALES_SUPPORT = "EBAAA779-DD46-486C-BA2E-CB5B8A9A477A";
        public const string ROLE_BANK_ACCOUNT = "EC488A19-68D4-481B-9F5C-AF55EB98BF45";
        //Niranjan :- PXP-4795 Restrict users to be able to update Agent Memo field 
        public const string ROLE_AGENT_SUPER_ACCESS = "1A00CC9D-DC5E-4F01-BBE5-615797AEC0E4";
        //Code added by koshlendra for PXP-9251[Allow OP user to add/update Owner information after application is approved] start          
        public const string ROLE_OPERATIONS = "6197AEC4-DAB3-4F98-9744-29FB7FA182E1";
        //Code added by koshlendra for PXP-9251[Allow OP user to add/update Owner information after application is approved] end
        //Ani: PXP-17275 - Zeus - Add Tab & Page in Zeus for Quality-- AgentAllocation
        public const string ROLE_QUALITY = "959A413E-F686-4403-B052-11345FD8E125";


        //AccessLevel
        public const string ACCESS_LEVEL_GLOBAL = "7DFB3B4E-67AB-4549-B37C-5932CD9E9E91";
        public const string ACCESS_LEVEL_MANAGER = "FDF7C9BE-9248-4D75-B27D-1AF6E914D88D";
        public const string ACCESS_LEVEL_LOCAL = "7B824322-B5A6-4ABF-8810-A29FF271D8B6";

        //For Portals
        public const string PORTAL_ZEUS = "e263d06c-a6f1-4c27-9103-231d8fee85c5";
        public const string PORTAL_MERCHANT = "76411203-7f8e-4fc1-9cdc-9cf0c8084611";
        public const string PORTAL_AGENT = "8d37e9f5-4094-4d92-987f-c3e642e6b092";
        public const string PORTAL_PAYMENTXP = "4a77c310-4264-45c6-96c1-f7efe61c7d2e";
        public const string PORTAL_APPLICATIONXP = "1dc2127d-ce42-432e-892d-bdeb2a62e054";

        public const int ZEUS_PORTAL = 1;
        public const int MERCHANT_PORTAL = 2;
        public const int AGENT_PORTAL = 3;
        public const int PAYMENTXP_PORTAL = 4;
        public const int APPLICATIONXP_PORTAL = 5;

        // Compliance Answer Statuses: QSComplianceQuestionTypeID = 1
        public const string COMPLIANCE_ANSWER_COMPLIANT = "E8E2F559-4917-4658-94E6-3BBD084D0B7D";
        public const string COMPLIANCE_ANSWER_NONCOMPLIANT = "0852617D-F212-48C7-8573-37F06422FCE0";
        public const string COMPLIANCE_ANSWER_UNCLEAR = "56851A0C-4D23-470D-8220-47E99DBDBD39";
        public const string COMPLIANCE_ANSWER_NA = "3E142454-A6D1-4E50-8D18-D32F86441E1B";

        // Compliance Answer Statuses: QSComplianceQuestionTypeID = 2
        public const string COMPLIANCE_ANSWER_YES = "F63B6E2D-91C8-44B1-826E-1589A6BE3789";
        public const string COMPLIANCE_ANSWER_NO = "49EEF0ED-4870-49D4-9C65-0421EAFE627B";

        // Compliance Answer Statuses: QSComplianceQuestionTypeID = 5
        public const string COMPLIANCE_ANSWER_PNP_PASS = "FAA4DCBD-8123-4E73-BEA9-A7258A4DE6E7";
        public const string COMPLIANCE_ANSWER_PNP_NOPASS = "3F803319-618A-4927-8F71-7A37A5A83B60";
        public const string COMPLIANCE_ANSWER_PNP_NA = "F0FF90EB-2392-461C-A5E8-3D7D163DF0FC";

        // Compliance Answer Statuses: QSComplianceQuestionTypeID = 6
        public const string COMPLIANCE_ANSWER_ACCEPT_ACCEPTABLE = "4E5B5C5B-35DD-4CF1-A4F1-A3DCBD704888";
        public const string COMPLIANCE_ANSWER_ACCEPT_NEEDSWORK = "9C7D3A75-230F-420D-B3FA-89BFC32AC736";
        public const string COMPLIANCE_ANSWER_ACCEPT_UNACCEPTABLE = "842ACFAE-D8C0-4EB8-BBEC-1C6AE2A54B83";
        public const string COMPLIANCE_ANSWER_ACCEPT_NA = "8E0B947F-E49C-4260-AF49-837B93DA218A";

        // pending conditions for compliance
        public const string COMPLIANCE_PENDING_ID = "54";
        public const string COMPLIANCE_PENIDNG_NAME = "Website Not Compliant";

        // Compliance Statuses
        public const string COMPLIANCE_COMPLIANT = "9454F37D-4294-42F3-B47E-023DDBC2F3CF";
        public const string COMPLIANCE_NONCOMPLIANT = "86C12C5F-DD17-48B2-B4F5-9048AD86DF01";
        public const string COMPLIANCE_TBD = "8E76997D-8125-456D-844F-5AA8701F1C1D";
        public const string COMPLIANCE_WEBSITEINACTIVE = "5978DC15-4208-4236-8352-E2619E41DD5B";
        public const string COMPLIANCE_CANCELLED = "9C918398-156C-41BE-8162-BB952DF51DC1";
        public const string COMPLIANCE_NOECOMMERCE = "652FEC30-3788-4B88-B7C4-F893AD5F4BAD";
        public const string COMPLIANCE_REVIEWCOMPLETE = "CAAA7371-9037-4AC4-8220-661F9A7B3C14";

        public const string EMAIL_LOGO_VARIABLE = "[$Logo$]";
        public const string EMAIL_HEADER_VARIABLE = "[$Header$]";
        public const string EMAIL_FOOTER_VARIABLE = "[$Footer$]";
        public const string EMAIL_SIGNATURE_VARIABLE = "[$Signature$]";
        public const string EMAIL_BILLING_ADDRESS_VARIABLE = "[$BillingAddress$]";
        public const string EMAIL_SHIPPING_ADDRESS_VARIABLE = "[$ShippingAddress$]";

        public static string GLOBAL_EMAIL_FROM_ADDRESS = string.IsNullOrEmpty(ConfigurationManager.AppSettings["GLOBAL_EMAIL_FROM_ADDRESS"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["GLOBAL_EMAIL_FROM_ADDRESS"].ToString();

        public const string GATEWAY_MODE_TEST = "28956535-8AA8-41BC-A4C6-E5442FCAA63A";
        public const string GATEWAY_MODE_LIVE = "9FD27A0D-BD24-43B0-99C1-D1DA04756C17";
        public const string GATEWAY_MODE_HOLD = "834FF582-BF50-4AD1-B927-B11A0A368497";

        //Objects
        public const string PNL_BANK_FIELDS_MERCHANT_PROFILE = "1E9E0D48-41FB-464A-B70E-35847A3E16C3";
        public const string PNL_BANK_FIELDS_MERCHANT_ACH = "3F0CFF18-CB30-48B7-A34E-521452B605B8";

        /// <summary>
        /// the universal row limit on export
        /// </summary>
        public const int MAX_EXPORT_ROW_LIMIT = 10000;

        /// <summary>
        /// no of days to  check for a transaction to override.
        /// </summary>
        public const int OVERRIDE_RETURN_DAYS = 21;

        //department emails
        public static string CLIENT_SERVICE_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["CLIENT_SERVICE_EMAIL"]) == true ? "merchantsupport@kortpayments.com" : ConfigurationManager.AppSettings["CLIENT_SERVICE_EMAIL"].ToString();
        public static string RELATIONSHIP_MANAGEMENT_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RELATIONSHIP_MANAGEMENT_EMAIL"]) == true ? "agentsupport@kortpayments.com" : ConfigurationManager.AppSettings["RELATIONSHIP_MANAGEMENT_EMAIL"].ToString();
        public static string RELATIONSHIP_MANAGEMENT_ST_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RELATIONSHIP_MANAGEMENT_ST_EMAIL"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["RELATIONSHIP_MANAGEMENT_ST_EMAIL"].ToString();
        public static string CREDIT_UNDERWRITING_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["CREDIT_UNDERWRITING_EMAIL"]) == true ? "creditunderwriting@kortpayments.com" : ConfigurationManager.AppSettings["CREDIT_UNDERWRITING_EMAIL"].ToString();
        public static string RISK_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RISK_EMAIL"]) == true ? "us.risk@kortpayments.com" : ConfigurationManager.AppSettings["RISK_EMAIL"].ToString();
        public static string RISK_EMAIL_OPTIMAL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RISK_EMAIL_OPTIMAL"]) == true ? "us.risk@kortpayments.com" : ConfigurationManager.AppSettings["RISK_EMAIL_OPTIMAL"].ToString();
        public static string MARKETING_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["MARKETING_EMAIL"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["MARKETING_EMAIL"].ToString();
        public static string APPLICATION_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["APPLICATION_EMAIL"]) == true ? "salessupport@kortpayments.com" : ConfigurationManager.AppSettings["APPLICATION_EMAIL"].ToString();
        public static string DEVELOPERS_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["DEVELOPERS_EMAIL"]) == true ? "dev-tesla@kortpayments.com" : ConfigurationManager.AppSettings["DEVELOPERS_EMAIL"].ToString();
        public static string COMPLIANCE_PP_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["COMPLIANCE_PP_EMAIL"]) == true ? "compliance@kortpayments.com" : ConfigurationManager.AppSettings["COMPLIANCE_PP_EMAIL"].ToString();
        public static string APPLICATIONXP_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["APPLICATIONXP_EMAIL"]) == true ? "salessupport@kortpayments.com" : ConfigurationManager.AppSettings["APPLICATIONXP_EMAIL"].ToString();
        public static string RISK_EMAIL_GMA = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RISK_EMAIL_GMA"]) == true ? "riskmanagement@kortpayments.com" : ConfigurationManager.AppSettings["RISK_EMAIL_GMA"].ToString();
        public static string DO_NOT_REPLY_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["DO_NOT_REPLY_EMAIL"]) == true ? "noreply@kortpayments.com" : ConfigurationManager.AppSettings["DO_NOT_REPLY_EMAIL"].ToString();//code added for PXP-14666
        public static string ACH_REPLY_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["ACH_REPLY_EMAIL"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["ACH_REPLY_EMAIL"].ToString();//code added for PXP-14666
        public static string IRVINE_GW = string.IsNullOrEmpty(ConfigurationManager.AppSettings["IRVINE_GW"]) == true ? "us.gw@kortpayments.com" : ConfigurationManager.AppSettings["IRVINE_GW"].ToString();
        public static string IRVINE_SFTP = string.IsNullOrEmpty(ConfigurationManager.AppSettings["IRVINE_SFTP"]) == true ? "irvine.sftp@kortpayments.com" : ConfigurationManager.AppSettings["IRVINE_SFTP"].ToString();

        public static string IRVINE_INFO = string.IsNullOrEmpty(ConfigurationManager.AppSettings["IRVINE_INFO"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["IRVINE_INFO"].ToString();
        public static string RM_PAYSAFE_COM = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RM_PAYSAFE_COM"]) == true ? "salessupport@kortpayments.com" : ConfigurationManager.AppSettings["RM_PAYSAFE_COM"].ToString();
        public static string UNDERWRITING_PAYSAFE = string.IsNullOrEmpty(ConfigurationManager.AppSettings["UNDERWRITING_PAYSAFE"]) == true ? "creditunderwriting@kortpayments.com" : ConfigurationManager.AppSettings["UNDERWRITING_PAYSAFE"].ToString();
        public static string IRVINE_NO_REPLY = string.IsNullOrEmpty(ConfigurationManager.AppSettings["IRVINE_NO_REPLY"]) == true ? "noreply@kortpayments.com" : ConfigurationManager.AppSettings["IRVINE_NO_REPLY"].ToString();
        public static string MNGUYEN_MERITUSPAYMENT = string.IsNullOrEmpty(ConfigurationManager.AppSettings["MNGUYEN_MERITUSPAYMENT"]) == true ? "fady.massoud@kortpayments.com" : ConfigurationManager.AppSettings["MNGUYEN_MERITUSPAYMENT"].ToString();
        public static string ADMIN_PAYMENTXP = string.IsNullOrEmpty(ConfigurationManager.AppSettings["ADMIN_PAYMENTXP"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["ADMIN_PAYMENTXP"].ToString();
        public static string NO_REPLY_MERITUSPAYMENT = string.IsNullOrEmpty(ConfigurationManager.AppSettings["NO_REPLY_MERITUSPAYMENT"]) == true ? "noreply@kortpayments.com" : ConfigurationManager.AppSettings["NO_REPLY_MERITUSPAYMENT"].ToString();
        public static string DONOT_REPLYMERITUS_PAYMENT = string.IsNullOrEmpty(ConfigurationManager.AppSettings["DONOT_REPLYMERITUS_PAYMENT"]) == true ? "noreply@kortpayments.com" : ConfigurationManager.AppSettings["DONOT_REPLYMERITUS_PAYMENT"].ToString();
        public static string IRVINE_COMPASS_PAYSAFE = string.IsNullOrEmpty(ConfigurationManager.AppSettings["IRVINE_COMPASS_PAYSAFE"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["IRVINE_COMPASS_PAYSAFE"].ToString();
        public static string ADMIN_MERITUSPAYMENT = string.IsNullOrEmpty(ConfigurationManager.AppSettings["ADMIN_MERITUSPAYMENT"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["ADMIN_MERITUSPAYMENT"].ToString();

        //PXP-13437 - collections email
        public static string COLLECTIONS_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["COLLECTIONS_EMAIL"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["COLLECTIONS_EMAIL"].ToString();

        public static string VERIFI_ENROLLMENT_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["VERIFI_ENROLLMENT_EMAIL"]) == true ? "applicationboarding@kortpayments.com" : ConfigurationManager.AppSettings["VERIFI_ENROLLMENT_EMAIL"].ToString();
        public static string VERIFI_SUPPORT_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["VERIFI_SUPPORT_EMAIL"]) == true ? "merchantsupport@kortpayments.com" : ConfigurationManager.AppSettings["VERIFI_SUPPORT_EMAIL"].ToString();
        public static string DISABLE_RDRVERIFI_USERS = string.IsNullOrEmpty(ConfigurationManager.AppSettings["DisableRDRVerifiUsers"]) == true ? string.Empty : ConfigurationManager.AppSettings["DisableRDRVerifiUsers"].ToString();

        public static string AGENT_SUPPORT_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["AGENT_SUPPORT_EMAIL"]) == true ? string.Empty : ConfigurationManager.AppSettings["AGENT_SUPPORT_EMAIL"].ToString();

        public static string CHARGE_BACKS_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["CHARGE_BACKS_EMAIL"]) == true ? string.Empty : ConfigurationManager.AppSettings["CHARGE_BACKS_EMAIL"].ToString();

        public static readonly char[] Delimters = { ',', ':', ';', '|' };
        #region Merchant Banks
        public const string VAN = "4134AEA8-3D58-4EB8-831F-03F4AD5C6D03";
        public const string PPE_G = "F7AA5141-817B-4EE9-B282-080866435821";
        public const string PET = "CE5B08CF-D394-4A6F-A1CE-0B98E05D2BA2";
        public const string LCP = "667C8B43-F7D3-4E6A-9A95-0D2B76B348EB";
        public const string TBI = "788F48D3-B86A-45A6-BF45-110F022C8892";
        public const string BAR = "6F94F40E-F904-46A3-8DE3-D934C8B0E9CF";
        public const string CORPORATE = "CABA4669-7C78-484E-988B-DBCEAA5FC026";
        public const string BANK_ACH_ONLY = "DADC71E7-A732-4FCA-8C86-DE3E7253209C";
        public const string BANK_WELLS_MERITUS = "0AF5CDBA-D720-4040-80D8-F1C68CC236D8";
        public const string BANK_WOODFOREST = "5AE0C790-F81B-4612-BC69-BB2DF753BC0F";
        public const string BANK_PNM = "2BD798ED-8CBA-4F75-BF1B-F8AE50DB7CF6";
        public const string BANK_PAV = "08DCC3D7-C8C3-4456-8AA2-FA871981DA97";
        public const string BANK_MER = "548BC37D-CBE2-4F4C-8183-FD53E1FEB6A9";
        public const string BANK_BMO_HARRIS = "CBF11D8C-FFDB-4CDF-9E32-DFB1AF8DBEC2";
        public const string BANK_WELLS_FARGO = "0AEAF9CA-952A-4370-8BF2-7E4ECADDF736";
        // Bank added to implement DM-6282 by Pavel A start.
        public const string BANK_NEWPNC = "FEF119D7-AAA7-45E3-88CF-CD22780D4494";
        // Bank added to implement DM-6282 by Pavel A end.
        // Bank added to implement PXP-8073 by koshlendra start
        public const string BANK_HEADQUARTER = "E9F75A79-8404-40A2-A052-8AFE245909D6";
        // Bank added to implement PXP-8073 by koshlendra end
        //START-PXP-10068 Bank Added By ali Khan 
        public const string BANK_BBVACOMPASS = "3CAF93C7-D583-4401-99ED-46484A212C34";
        // Start DM-867
        public const string BANK_CITIZENS = "5779AFDF-CBED-40EE-B1C0-C0BF6B41B6F3";
        // End DM-867
        // Start DM-6655
        public const string BANK_CHESAPEAKE = "AD12E030-C2A7-4180-9A46-12B75E0269F4";
        // End DM-6655
        // Start DM-7002, DM-7003
        public const string BANK_WOODFOREST_SB = "25644779-4067-4495-A90B-AA2EDB138EAC";
        // End DM-7002, DM-7003
        //END-PXP-10068 Bank Added By ali Khan 
        //PXP-11424 RThakur
        public static string NMIlockdown_defaultEmail = string.IsNullOrEmpty(ConfigurationManager.AppSettings["NMIlockdown_defaultEmail"]) == true ? "us.admin@kortpayments.com" : ConfigurationManager.AppSettings["NMIlockdown_defaultEmail"].ToString();

        #endregion

        #region BankFiles        
        public const int BANKFILE_WELLSMERITUS = 1;	//1022	
        public const int BANKFILE_ACHONLY = 2;	//1021	
        public const int BANKFILE_WOODFOREST = 3;	//1028	
        public const int BANKFILE_WOODFOREST_EXPRESS = 4;	//1028	
        public const int BANKFILE_WOODFOREST_PROPMGMT = 5;	//1028	
        public const int BANKFILE_WELLS_CAPO = 6;	//1022	
        public const int BANKFILE_BMO_HARRIS = 7;	//1113	
        public const int BANKFILE_PNC = 8;	//1120	
        public const int BANKFILE_CITIZENS = 9;	//1121	
        public const int BANKFILE_GOLDMANSACHS = 10;	//1122	
        public const int BANKFILE_CHESAPEAKE = 11; //1123
        public const int BANKFILE_WOODFORESTSB = 12; //1124
        #endregion

        public const string AGENTNOTECODE_TICKET = "C24163FC-EEB4-4A7D-AEA9-6ABCADDD9BCE";

        //Merchant Application Status Name Constants
        public const string QueueSS_Status = "SS";//"Relationship Management";
        public const string QueueCU_Status = "CU";
        //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants Start                
        public const string QueueMS_Status = "MS";
        public const string NaMCC = "NA"; //not applicable mcc while status is in MS queue 
        public const string DefaultMCC = "0";
        //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants End
        //public const string QueueOP = "Operations";//"Application Boarding";
        //public const string QueueRK = "Risk";
        //public const string QueueDP = "Deployment";
        //public const string QueueMS = "Merchant Support";//"Client Services";
        //public const string QueueOA = "Online Apps";

        //Products PXP-3169
        public const int PRODUCT_CBMS = 3;
        public const int PRODUCT_CBMSPLUS = 12;

        //ITEMS PXP-3014
        public const String ITEMS_HANDPOINT = "E922AAFF-6C47-4C6B-8853-24E31DF435A4";

        //RegEx Patterns

        //PXP-7424:code changes done by koshlendra on 22/10/2018 start

        public const string OwnerAddressZipPattern = "^[0-9]{5}$";
        public const string OwnerAddressStatePattern = "^[A-Z]{2}$";
        public const string OwnerHomePhonePattern = "^[2-9]{1}[0-9]{9}$";

        //PXP-7424:code changes done by koshlendra on 22/10/2018 end

        // This expression will not allow a Tax Reg. # that :
        //Contains all matching values (ie 000000000, 111111111, 222222222, etc.)
        //Contains all incrementing/decrementing values (ie 123456789, 987654321)
        //Option dash(-) is allwoed after 2 digits only.
        public const string BusinessTaxIDPattern = @"^(?!\b(\d)\1+\b)(?!123456789|987654321)\d{9}?$";

        //http://regexlib.com/Search.aspx?k=Routing+Transit+number&c=-1&m=-1&ps=20
        public const string BankRoutingNumberPattern = "^((0[0-9])|(1[0-2])|(2[1-9])|(3[0-2])|(6[1-9])|(7[0-2])|80)([0-9]{7})$";

        //Customise Error codes
        public const string DefautddlValue = "Select";
        public enum ErrorCodes : int
        {
            [Description("Success")]
            Success = 0,

            // 100 Profile
            [Description("Please enter valid Dstn Bank Routing # ")]
            Profile_BankRoutingNumber = 101,
            [Description("Please enter valid Dstn Bank Account # ")]
            Profile_BankAccountNumber = 102,
            [Description("Please enter a valid Tax Reg. # for Business Information.")]
            Profile_BusinessTaxID = 103,
            [Description("Please enter valid website for Additional Information.")]
            Profile_WebSite = 104,
            [Description("Please enter valid MLE for Business Information.")]
            Profile_BusinessLegalName = 105,

            //Error code added for PXp-7424 by koshlendra start
            [Description("Please enter a valid Business Address.")]
            Profile_BusinessAddress = 106,
            [Description("Please enter a valid Business City.")]
            Profile_BusinessCity = 107,
            [Description("Please enter a valid Business State.")]
            Profile_BusinessState = 108,
            [Description("Please enter a valid Business Zip Code.")]
            Profile_BusinessZipCode = 109,
            [Description("Please enter a valid Merchant AppTypeUID. ")]
            Profile_MerchantAppTypeUID = 110,
            [Description("Please enter a valid DBA Phone number.")]
            Profile_BusinessDBAPhone = 111,
            [Description("Please select a Bank with valid acquirerId.")]
            Profile_AcquirerID = 112,
            //Error code added for PXp-7424 by koshlendra end

            // 200 Fees
            [Description("Please enter a valid NDX Days for Risk Evaluation.")]
            Fees_NDXDays = 201,
            [Description("Total Transaction Type Percentage should be 100% for Transaction Information.")]
            Fees_TotalTransactionTypePercentage = 202,
            [Description("Total Transaction Completed (CNP and CP) Percentage should = 100% for Transaction Information.")]
            Fees_TotalTransactionCompletedPercentage = 203,
            [Description("Please enter a valid sales monthly volume.")]
            Fees_MonthlyVolume = 204,
            [Description("Please enter a valid sales average ticket.")]
            Fees_AverageTicket = 205,
            [Description("Please enter a valid sales high ticket.")]
            Fees_HighTicket = 206,

            // 300 Owners
            [Description("Please enter the Owner details.")]
            Owner_Info = 301,
            [Description("Please enter First Name for owner: ")]
            Owner_FirstName = 302,
            [Description("Please enter Last Name for owner: ")]
            Owner_LastName = 303,
            [Description("Please enter a valid Phone number for owner: ")]
            Owner_BusPhone = 304,
            [Description("Please enter a valid City for owner: ")]
            Owner_City = 305,
            [Description("Please enter a valid State for owner: ")]
            Owner_State = 306,
            [Description("Please enter a valid Postal Code for owner: ")]
            Owner_ZipCode = 307,
            [Description("Please enter Owner in sequential order")]
            Owner_SequentialOrder = 308,
            // Code addedfor PXP-7424 by koshlendra Start

            [Description("Please enter a valid DOB for owner:")]
            Owner_DOB = 309,

            [Description("Please enter a valid DrivingLicence State for  owner:")]
            Owner_DrivingLicenseState = 310,
            [Description("Please enter a valid Address1 for owner:")]
            Owner_Address1 = 311,
            // Code addedfor PXP-7424 by koshlendra end

            // 400 ACH
            [Description("Please enter a valid ACH monthly volume.")]
            ACH_MonthlyVolume = 401,
            [Description("Please enter a valid ACH average ticket.")]
            ACH_AverageTicket = 402,
            [Description("Please enter a valid ACH high ticket .")]
            ACH_HighTicket = 403,
            //Niranjan: PXP-2773 Require ACH/DD Bank to be selected by Credit Underwriting Agent
            [Description("Please select ACH/DD bank.")]
            ACH_Bank = 404,
            [Description("Please enter Descriptor.")]
            ACH_Descriptor = 405,
            [Description("Please enter ACH/DD Discretionary.")]
            ACH_Discretionary = 406,
            [Description("Please enter a valid 6 digit numeric NAICS.")]
            ACH_NAICS = 407,
            [Description("Please select AccountType .")]
            ACH_Acctype = 408,
            // code added for PXP-4990 by koshlendra start
            [Description("Sum of total transaction completed should be equal to 100.")]
            ACH_TotalACHTransCompleted = 409,
            [Description("Sum of total product sold should be equal to 100.")]
            ACH_TotalProductSold = 410,
            [Description("URL of payment page for internet initiated transaction is invalid. Valid format example: (http(s)://www.abc.com).")]
            ACH_PaymentPageURL = 411,
            [Description("Please enter a url of payment page for internet initiated transaction.")]
            ACH_PaymentPageURLRequired = 412,
            // code added for PXP-4990 by koshlendra end



            // 500 Credit

            // 600 Conditions

            // 700 Compliance

            // 800 Risk

            // 900 Product

            // 1000 Deployment

            // 1100 Statements
        }

        //Release Method Types
        public const string RELEASE_METHOD_3_MONTH_ROLLING = "940cd685-9326-42bf-9083-f6d9ad08bc55";
        public const string RELEASE_METHOD_6_MONTH_ROLLING = "f9d4ef85-ce82-4405-bf27-b8d8054f3d71";
        public const string RELEASE_METHOD_9_MONTH_ROLLING = "2e347a16-b2f2-4f4b-8e2d-efec034c61e4";
        public const string RELEASE_METHOD_12_MONTH_ROLLING = "0da44562-cd00-4d46-8d93-1235304efc9c";
        public const string RELEASE_METHOD_SET_SCHEDULE = "2ec149a7-6ddb-4676-a875-2c0a4b63d573";
        public const string RELEASE_METHOD_PERIODIC_REVIEW = "b4fd0f67-896e-4e70-84a0-d023d5a65fd9";
        public const string RELEASE_METHOD_OTHER = "158e8075-f0ae-4984-9854-e6a572948521";

        public static string GetDescription(Constants.ErrorCodes @enum)
        {
            //if (@enum == null)
            //    return null;
            string description = @enum.ToString();
            try
            {
                FieldInfo fi = @enum.GetType().GetField(@enum.ToString());

                DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes.Length > 0)
                    description = attributes[0].Description;
            }
            catch
            {
            }

            return description;
        }


        public static string PXP_URL = ConfigurationManager.AppSettings["PXP.URL"];
        public static string APEX_URL = ConfigurationManager.AppSettings["APEX.URL"];
        public static string INSIGHT_URL = ConfigurationManager.AppSettings["INSIGHT.URL"];
        public static string APPXP_URL = ConfigurationManager.AppSettings["APPXP.URL"];
        public static string APPXP_IMAGES = ConfigurationManager.AppSettings["APPXP.Images"];
        public static string APPXP_PAYSAFE_BANNER_HEADER = ConfigurationManager.AppSettings["APPXP.PaysafeBannerHeader"];


        //PXP-4448 for Find Allocation type reason code by Koshlendra start
        /// CargebackReason code Type Based on daysto respond
        public const int VISA_ALLOCATION_CB_REASONCODES_DAYSTORESPOND = 0;
        public const int VISA_COLLABORATION_CB_REASONCODES_DAYSTORESPOND = 15;
        //PXP-4448 for Find Allocation type reason code by Koshlendra end

        // Add merchant note every time when account goes 'In Collections'
        public static string MERCHANT_NOTE = "Account in collection";
        public static string MERCHANT_NOTE_CODE = "Collections -Miscellaneous";
        public static bool MERCHANT_RequiresCallback_Checked = false;
        public static bool MERCHANT_View_Agent_Checked = false;
        public static bool MERCHANT_View_Bank_Checked = true;
        public static bool MERCHANT_View_MPSAll_Checked = true;
        public static bool MERCHANT_Email_Agent_Checked = false;
        public static bool MERCHANT_ApplySameLegalName_Checked = false;

        //code added by PXP-4990 by koshlendra start
        //RegularExpressions for website url 
        public const String UrlRegex = @"http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?"; //Expression to validate website url.     
                                                                                         //code added by PXP-4990 by koshlendra end

        public const int CORPORATEBUSINESS_OWNERCATAGORYID = 1;
        public const int REGULAROWNER_OWNERCATAGORYID = 2;

        //Nutra Merchant MCC
        public static readonly string[] NUTRA_MCC = new string[] { "5968", "5964" };

        //START:PXP-9144 Autogenerated MID for Woodforest bank By Ali Khan
        //BackEnd Omaha UID
        public const string BankEndOmahaUID = "c044948e-dc40-47f1-bddc-e88addedf2bf";
        public const string BankEndTsysUID = "8cf65020-9d6a-4ef5-869e-0b3234d662df";
        //END:PXP-9144 Autogenerated MID for Woodforest bank By Ali Khan

        //PXP-9740 & PXP-9741 - code changes by Chandra
        public const string CLASSIFICATION_ECOMM = "59";
        public const string CLASSIFICATION_MOTO = "08";
        //PXP-11452 By Sanidhya
        public const string CLASSIFICATION_RETAIL = "00";
        public const string DPSOFT_SETTLEMENT_TIME = "1:00 PM";

        //Stored Credential Indicators
        public const string SC_INITIATEDBY_MERCHANT = "MERCHANT";
        public const string SC_INITIATEDBY_CUSTOMER = "CUSTOMER";
        public const string SC_SCHEDULEDTRANSINDICATOR_SCHEDULED = "SCHEDULED";
        public const string SC_SCHEDULEDTRANSINDICATOR_UNSCHEDULED = "UNSCHEDULED";
        public const string SC_STOREDCREDENTIALINDICATOR_STORED = "STORED";
        public const string SC_STOREDCREDENTIALINDICATOR_USED = "USED";
        public const string SC_MarketSegment_RETAIL = "RETAIL";
        public const string SC_MarketSegment_ECOMMERCE = "ECOMMERCE";
        public const string SC_MarketSegment_MOTO = "MOTO";

        //PXP-10890 - By Sanidhya
        public const string CBMS_CHARGEBACK_ALERTID = "14";
        public const string CBMS_PLUS_ACTIVITY_ALERTID = "26";
        public const string CBMS_PLUS_DAILYREPORT_ALERTID = "27";

        public const string PROCESSOR_NASHVILLE = "PROCESSORNASHVILLE";

        //Billing Method
        public const string BILLINGMETHOD_RECURRING = "RECURRING";
        public const string BILLINGMETHOD_INITIAL_RECURRING = "INITIAL_RECURRING";
        public const string BILLINGMETHOD_FIRST_RECURRING = "FIRSTRECURRING";
        public const string BILLINGMETHOD_REBILL = "REBILL";

        //PCCS

        public const string CRMBILLINGMODEL_FREETRIAL = "FREETRIAL";
        public const string CRMBILLINGMODEL_STRAIGHTSALE = "STRAIGHTSALE";
        public const string CRMBILLINGMODEL_RECURRING = "RECURRING";


        //ControlTypes - Admin page
        public const string CONTROLTYPEUID_PAGEPERMISSIONS = "PAGE PERMISSION";
        public const string CONTROLTYPEUID_HYPERLINK = "HYPERLINK";

        //Forms - Admin page
        public const string FORM_REPORTS = "FRMREPORTS"; // "BB666D90-8F3F-4186-8D91-506B8AC72BA9";


        //COF constants
        //DM-856 code
        public const string COF_INITIAL_TRANSACTION_ID = "INITIAL_TRANSACTION_ID";
        public const string COF_INITIATED_BY = "INITIATED_BY";
        public const string COF_STORED_CREDENTIALS_INDICATOR = "STORED_CREDENTIALS_INDICATOR";
        public const string COF_SCHEDULE_INDICATOR = "SCHEDULE_INDICATOR";
        public const string COF_MARKET_SEGMENT = "MARKET_SEGMENT";
        public const string COF_BILLINGMETHOD_RECURRING = "RECURRING";

        //DM-1243 Timeout Reversal
        public static readonly bool TOR_ENABLED = Convert.ToBoolean(ConfigurationManager.AppSettings["TOR_ENABLED"]);
        public static readonly int TOR_RESEND_ATTEMPTS = 3;
        public static readonly int TOR_TIME_TO_WAIT = 35000; //35 sec

        public static List<CardType> lstMasterCard = new List<CardType>() {
                        CardType.CT_305_MasterCard_05_16,
                        CardType.CT_305_MasterCard_15_16,
                        CardType.CT_315_MasterCard_07_16,
                        CardType.CT_305_MasterCard_36_16
                    };
        //public static readonly bool PARTIAL_AUTH_ENABLED = Convert.ToBoolean(ConfigurationManager.AppSettings["PartialAuthEnabled"]);
        //DM-2948        
        public static readonly string COF_MDOCWS_FILE_UPLOAD = string.IsNullOrEmpty(ConfigurationManager.AppSettings["MDocWS.fileupload"]) ? "" : ConfigurationManager.AppSettings["MDocWS.fileupload"].ToString();

        //DM-4764 - Enable MFA on Portal
        public static bool IS_MFA_ENABLED = string.IsNullOrEmpty(ConfigurationManager.AppSettings["IS_MFA_ENABLED"]) == true ? false : Convert.ToBoolean(ConfigurationManager.AppSettings["IS_MFA_ENABLED"]);
        public static string OKTA_STATUS_ACTIVE = "ACTIVE";
        public static string OKTA_STATUS_STAGED = "STAGED";
        public static string OKTA_STATUS_DEPROVISIONED = "DEPROVISIONED";
        public static string OKTA_STATUS_SUSPENDED = "SUSPENDED";
        public static string OKTA_STATUS_LOCKED_OUT = "LOCKED_OUT";

        public static int OKTA_TOKEN_PERSISTENCE_PERIOD = string.IsNullOrEmpty(ConfigurationManager.AppSettings["OKTA_TOKEN_PERSISTENCE_PERIOD"]) ? 7 : Convert.ToInt32(ConfigurationManager.AppSettings["OKTA_TOKEN_PERSISTENCE_PERIOD"]);

        public static string OTP_EXPIRATION_INTERVAL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["OTPExpirationInterval"]) == true ? "301" : ConfigurationManager.AppSettings["OTPExpirationInterval"].ToString();

        public static DateTimeIntervalType OKTA_TOKEN_PERSISTENCE_PERIOD_INTERVAL
        {
            get
            {
                if (string.IsNullOrEmpty(ConfigurationManager.AppSettings["OKTA_TOKEN_PERSISTENCE_PERIOD_INTERVAL"]))
                    return DateTimeIntervalType.Days;

                string periodType = ConfigurationManager.AppSettings["OKTA_TOKEN_PERSISTENCE_PERIOD_INTERVAL"].ToString();

                DateTimeIntervalType inverval;
                Enum.TryParse(periodType, out inverval);

                return inverval;
            }
        }

        public static string MFA_GROUP = string.IsNullOrEmpty(ConfigurationManager.AppSettings["MFAGroup"]) == true ? null : ConfigurationManager.AppSettings["MFAGroup"];
        public static string OKTA_USERTYPE_AGENT = "Agent";
        public static string OKTA_USERTYPE_MERCHANT = "Merchant";
        public static string OKTA_USERTYPE_INTERNAL = "Internal";

        public static string NMI_SECRET_KEY = "NMI";
        public static string FluidPay_SECRET_KEY = "FLUIDPAY";
        public static int[] AgentsCitizens = { 5225, 5242 }; // DM-5311
    }

    public static class CookieName
    {
        public static string DeviceId = "wq9hj2";

        public static string UserDeviceSession(string userID, int portalId)
        {
            return string.Concat(portalId, "_", userID, "_okta");
        }
    }
}
