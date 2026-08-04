
using System.ComponentModel;
namespace Paysafe.Zeus3DE.Util
{
    public static class Constants
    {
        public enum FeedbackType : int { Request = 1, Response = 2 };

        public enum FeedbackStatus : int { SuccessRequest = 8000, SuccessResponse = 9000, ErrorRequest = 8001, ErrorResponse = 9001 };

        public enum ErrorCode : int
        {
            IOException = 100,
            IndexOutOfRangeException = 200,
            ArrayTypeMismatchException = 300,
            NullReferenceException = 400,
            DivideByZeroException = 500,
            InvalidCastException = 600,
            OutOfMemoryException = 700,
            StackOverflowException = 800,
            Unknown = 900
        };


        public enum VendorResponseStatus
        {
            Pass = 1,
            Fail = 2,
            CU_Decline = 3,
            RequestError = 4,
            //Ani: START: PXP-2750
            DataError=5,
            UNKNOWN = 6,
            SystemError = 7,
            VendorError = 8
            //Ani: END: PXP-2750
        }

        public enum ResponseStatus
        {
            cu_approved = 1,
            cu_received = 2,
            cu_declined = 3
        }

        public enum RequestStatus
        {
            Accepted = 202,
            // FiledErrors = 5068,
            InternalError = 1000
        }

        public const string CU_RECEIVED = "87F2DFAE-B0EC-4208-83FC-C9488393AA61";
        public const string CU_3DEDECISION = "908C113F-287F-4510-80AC-2D23FC5FA5E3";
        public const string CU_RECEIVED_PD = "1AA190B1-C964-4636-A01E-3177E546836E";
        public const string CU_PENDING = "4358B3A7-9936-448B-BEE5-FC8DB48FB9FF";
        public const string CU_SUBMITTED_TO_BANK = "4358B3A7-9936-448B-BEE5-FC8DB48FB9EE";
        public const string CU_BANK_REQUEST = "B0535662-2335-4220-A67F-A729C3617159";
        public const string CU_IN_REVIEW = "9A7C21B5-1FCA-4E58-ACB4-057A10D5A974";
        public const string CU_APPROVE = "2FDDA5E4-E80A-4155-8CB2-D5200992FA81";
        public const string CU_DECLINED = "330B9533-CFCF-439E-A135-CE10C633611C";
        public const string CU_Withdrawn = "FC8140C2-8789-4763-89E9-A86FF9153641";

        public const string QueueCU_Status = "CU";

        public static string GetVendorDescription(VendorName _VendorName)
        {
            string _return = string.Empty;

            switch (_VendorName)
            {
                case VendorName.MATCH: _return = "MATCH"; break;
                case VendorName.Lexis_Nexis_Business_Instant_ID: _return = "LNBUSINESSINSTANTID"; break;
                case VendorName.Lexis_Nexis_OFAC_PEP_or_Sanctions: _return = "LNOFACPEPSANCTIONS"; break;
                case VendorName.Experian_Premier: _return = "EXPERIANPREMIER"; break;
                case VendorName.Experian_Business_Owner: _return = "EXPERIANBUSINESSOWNER"; break;
                case VendorName.InvestiGate_Web_Shield: _return = "WEBSHIELD"; break;
                case VendorName.Giact: _return = "GIACT"; break;
                case VendorName.MAC_Alerts: _return = "MACALERTS"; break;
                case VendorName.Zeus_Multiple_Account_Links: _return = "ZEUS MULTIPLE ACCOUNT LINKS"; break;
                //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
                case VendorName.TRANSUNION: _return = "TRANSUNION"; break;
                case VendorName.DunBradstreet: _return = "DUNBRADSTREET"; break;
                case VendorName.TINCheck: _return = "TINCHECK"; break;
                default: break;
            }
            return _return;
        }
        public static VendorName GetVendorDescription(string _VendorName)
        {
            VendorName _return = VendorName.Undefined;

            switch (_VendorName)
            {
                case "MATCH": _return = VendorName.MATCH; break;
                case "LNBUSINESSINSTANTID": _return = VendorName.Lexis_Nexis_Business_Instant_ID; break;
                case "LNOFACPEPSANCTIONS": _return = VendorName.Lexis_Nexis_OFAC_PEP_or_Sanctions; break;
                case "EXPERIANPREMIER": _return = VendorName.Experian_Premier; break;
                case "EXPERIANBUSINESSOWNER": _return = VendorName.Experian_Business_Owner; break;
                case "WEBSHIELD": _return = VendorName.InvestiGate_Web_Shield; break;
                case "GIACT": _return = VendorName.Giact; break;
                case "MACALERTS": _return = VendorName.MAC_Alerts; break;
                case "ZEUS MULTIPLE ACCOUNT LINKS": _return = VendorName.Zeus_Multiple_Account_Links; break;
                //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
                case "TRANSUNION": _return = VendorName.TRANSUNION; break;
                case "DUNBRADSTREET": _return = VendorName.DunBradstreet; break;
                case "TINCHECK": _return = VendorName.TINCheck; break;
                default: break;
            }
            return _return;
        }
        public enum VendorName
        {
            [Description("MATCH")]
            MATCH = 1,
            [Description("LNBUSINESSINSTANTID")]
            Lexis_Nexis_Business_Instant_ID = 2,
            [Description("LNOFACPEPSANCTIONS")]
            Lexis_Nexis_OFAC_PEP_or_Sanctions = 3,
            [Description("EXPERIANPREMIER")]
            Experian_Premier = 4,
            [Description("EXPERIANBUSINESSOWNER")]
            Experian_Business_Owner = 5,
            [Description("WEBSHIELD")]
            InvestiGate_Web_Shield = 6,
            [Description("GIACT")]
            Giact = 7,
            [Description("MACALERTS")]
            MAC_Alerts = 8,
            [Description("ZEUS MULTIPLE ACCOUNT LINKS")]
            Zeus_Multiple_Account_Links = 9,            
            [Description("Undefined")]
            Undefined = 10,
            //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
            [Description("TRANSUNION")]
            TRANSUNION = 11,
            [Description("DunBradstreet")]
            DunBradstreet = 12,
            [Description("TINCheck")]
            TINCheck = 13

        }

        public enum MDocType
        {
            [Description("MATCH")]
            MATCH = 52,
            [Description("LN Business Instant ID")]
            Lexis_Nexis_Business_Instant_ID = 103,
            [Description("LN OFAC, PEP/Sanctions")]
            Lexis_Nexis_OFAC_PEP_or_Sanctions = 104,
            [Description("Experian Premier")]
            Experian_Premier = 101,
            [Description("Experian Business Owner")]
            Experian_Business_Owner = 102,
            [Description("InvestiGate")]
            InvestiGate_Web_Shield = 105,
            [Description("Giact")]
            Giact = 106,
            [Description("MacAlerts")]  
            MacAlerts=108,
            //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
            [Description("TRANSUNION")]
            TRANSUNION = 111,
            [Description("DunBradstreet")]
            DunBradstreet = 18098,
            [Description("TINCheck")]
            TINCheck = 6063
        }

        public enum MimeTypes
        {
            Unsupported = 0,
        }

        public static string[] PrivateRoleDocumentUID = { "8662169A-186E-4001-BC40-173C1DEC8578", "40B9E618-3BCB-4258-A367-CFB81F6F9B10", "AF339F12-A1D4-43BD-8E5F-238D4B20F580" };

        public const string MATCH = "MATCH";
        public const string LEXIS_NEXIS_BUSINESS_INSTANT_ID = "LNBUSINESSINSTANTID";
        public const string LEXIS_NEXIS_OFAC_PEP_SANCTIONS = "LNOFACPEPSANCTIONS";
        public const string EXPERIAN_PREMIER = "EXPERIANPREMIER";
        public const string EXPERIAN_BUSINESS_OWNER = "EXPERIANBUSINESSOWNER";
        public const string INVESTIGATE_WEB_SHIELD = "WEBSHIELD";
        public const string GIACT = "GIACT";
        public const string MAC_ALERTS = "MACALERTS";
        public const string ZEUS_MULTIPLE_ACCOUNT_LINKS = "ZEUS MULTIPLE ACCOUNT LINKS";
        //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
        public const string TRANSUNION = "TRANSUNION";
        public const string DUNBRADSTREET = "DUNBRADSTREET";
        public const string TINCHECK = "TINCHECK";

        public const string RESPONSE_STATUS_CU_APPROVED = "CU_APPROVED";
        public const string RESPONSE_STATUS_CU_RECEIVED = "CU_RECEIVED";
        public const string RESPONSE_STATUS_CU_DECLINED = "CU_DECLINED";
        public const string RESPONSE_STATUS_CU_3DEDECISION = "CU_3DEDECISION";

        public const string VENDOR_RESPONSE_STATUS_PASS = "PASS";
        public const string VENDOR_RESPONSE_STATUS_FAIL = "FAIL";
        public const string VENDOR_RESPONSE_STATUS_REQUESTERROR = "REQUESTERROR";
        public const string VENDOR_RESPONSE_STATUS_DECLINE = "CU_DECLINE";
        //Ani: START: PXP-2750
        public const string VENDOR_RESPONSE_STATUS_DATAERROR = "DATAERROR";
        public const string VENDOR_RESPONSE_STATUS_SYSTEMERROR = "SYSTEMERROR";
        public const string VENDOR_RESPONSE_STATUS_VENDORERROR = "VENDORERROR";
        //Ani: END: PXP-2750

        
        public const string INVALID_DATA = "INVALID DATA";

        public static int MDocSourceID_3DE = 8;
        public static string Source_Merchant = "Merchant";
        public static string ZEUS3DE = "3DE";
        public static string Success = "Success";

        public enum ResponseEvents
        {
            VENDOR_SEARCH_RESPONSE = 1,
            CASE_NOTE = 2,
            CASE_Action = 3
        }

        public const string Event_Type_VENDOR_SEARCH_RESPONSE = "VENDOR_SEARCH_RESPONSE";
        public const string Event_Type_CASE_NOTE = "CASE_NOTE";
        public const string Event_Type_CASE_ACTION = "CASE_ACTION";
        public const string Event_Type_CASE_NOTE_COMMON = "COMMON";


        public const string UWMERCHANTCHECKLISTUID_MATCH = "A49A1FFD-D430-4780-97B3-34375650A140";
        public const string UWMERCHANTCHECKLISTUID_LNBUSINESSINSTANTID = "C1B0BE8E-E514-4BAC-8C13-A6A2240D8437";
        public const string UWMERCHANTCHECKLISTUID_LNOFACPEPSANCTIONS = "73BD677B-7886-4338-8A27-562E570C6323";
        public const string UWMERCHANTCHECKLISTUID_EXPERIANPREMIER = "A12BADEA-2241-4F91-AD51-3FD7F12D104F";
        public const string UWMERCHANTCHECKLISTUID_EXPERIANBUSINESSOWNER = "4B45E8A9-EBD8-4682-81F2-2C67DB8C4B33";
        public const string UWMERCHANTCHECKLISTUID_WEBSHIELD = "BB0C89CC-0119-4AB1-8CA9-B3D60623F5A0";
        public const string UWMERCHANTCHECKLISTUID_GIACT = "53B4EEC8-850D-4A21-8463-2791575DE45D";
        public const string UWMERCHANTCHECKLISTUID_MACALERTS = "47928B13-5061-47AD-91DE-636F4A00068E";
        public const string UWMERCHANTCHECKLISTUID_ZEUS_MULTIPLE_ACCOUNT_LINKS = "C3DB9A44-F7CA-49A9-BA13-00CD653EB1C4";
        //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
        public const string UWMERCHANTCHECKLISTUID_TRANSUNION = "7885C4F6-791B-41E8-82FF-526206F8D22E";
        public const string UWMERCHANTCHECKLISTUID_DUNBRADSTREET = "F44587C7-9A17-4E41-8F39-BE5DC0B15497";
        public const string UWMERCHANTCHECKLISTUID_TINCHECK = "22BD1B3B-0220-4CD6-ACAF-4F00419D59DB";


        public static string GetCheckListUIDFromJsonResponseCategory(string categoryName)
        {
            string checkListUID = string.Empty;

            switch (Constants.GetVendorDescription(categoryName))
            {
                case Constants.VendorName.MATCH:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_MATCH;
                    break;
                case Constants.VendorName.Lexis_Nexis_Business_Instant_ID:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_LNBUSINESSINSTANTID;
                    break;
                case Constants.VendorName.Lexis_Nexis_OFAC_PEP_or_Sanctions:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_LNOFACPEPSANCTIONS;
                    break;
                case Constants.VendorName.Experian_Premier:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_EXPERIANPREMIER;
                    break;
                case Constants.VendorName.Experian_Business_Owner:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_EXPERIANBUSINESSOWNER;
                    break;
                case Constants.VendorName.InvestiGate_Web_Shield:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_WEBSHIELD;
                    break;
                case Constants.VendorName.Giact:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_GIACT;
                    break;
                case Constants.VendorName.MAC_Alerts:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_MACALERTS;
                    break;
                case Constants.VendorName.Zeus_Multiple_Account_Links:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_ZEUS_MULTIPLE_ACCOUNT_LINKS;
                    break;
                //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
                case Constants.VendorName.TRANSUNION:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_TRANSUNION;
                    break;
                case Constants.VendorName.DunBradstreet:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_DUNBRADSTREET;
                    break;
                case Constants.VendorName.TINCheck:
                    checkListUID = Constants.UWMERCHANTCHECKLISTUID_TINCHECK;
                    break;
                case Constants.VendorName.Undefined:
                    break;
                default:
                    break;
            }
            return checkListUID;
        }

   
    }
}
