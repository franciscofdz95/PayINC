using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Core
{
    /// <summary>
    /// Holds all types/categories for RC Settlements
    /// </summary>
    public static class RCStatic
    {
        public enum Industry
        {
            ECommerce = 1,
            MOTO = 2,
            Petroleum = 3,
            AutoRental = 4,
            AIrline = 5,
            Restaurant = 6,
            Loding_Cruise = 7,
            Retail_QSR = 8,
            Supermarket = 9
        }

        public enum PaymentType
        {
            Credit,
            Debit,
            EBT,
            Fleet,
            Check,
            Prepaid,
            Other,
            AlternatePayments
        }

        public enum CreditType
        {
            Visa = 1,
            MasterCard = 2,
            Amex = 3,
            Discover = 4,
            DinersClub = 5,
            JCB = 6
        }

        public enum DebitType
        {
            PIN_Debit = 1,
            PINless_BillPay_Debit = 2,
            PINless_POS_Debit = 3,
            Signature_Debit = 4,
            Interac = 5,
            Interac_Flash = 6
        }

        public enum AccountEntryMode
        {
            Swiped,
            Keyed,
            Contactless, EMV,
            InApplication
        }

       

        #region Records

        #region Common

        public static class CurrencyCode
        {
            public const string USA = "840";
        }

        public static class TransactionCode
        {
            public const string SaleDeposit = "5";
            public const string Credit = "6";
            public const string MerchantCashAdvance = "7";
            public const string Conditional_Deposit = "8";
            public const string CashAdvance_Deposit = "9";
            public const string Sale_AuthorizationRequest = "A";
            public const string CashAdvance_AuthorizationRequest = "B";
            public const string AMEX_AuthorizationRequest = "C";
            public const string CarteBlanche_AuthorizationRequest = "D";
            public const string DinersClub_AuthorizationRequest = "E";
            public const string Discover_AuthorizationRequest = "F";
            public const string Reserved_G = "G";
            public const string Reserved_H = "H";
            public const string JCB_AuthorizationRequest = "J";
            public const string SignatureDebit_Sale = "K";
            public const string SignatureDebit_Return = "L";
            public const string Authorization_ReversalRequest = "R";
            public const string AddressVerification = "V";
        }

        //public static class AVS_ResponseCode
        //{
        //    /// <summary>
        //    /// For Domestic _D 
        //    /// For International _I
        //    /// </summary>
        //    public static class VISA
        //    {
        //        public const string AddressMatch_ZipNot_D_I = "A";
        //        public const string AddressMatch_ZipNot_D_I = "B";
        //        public const string AddressNot_ZipNot_D_I = "C";
        //        public const string AddressMatch_PostalMatch_I = "D";
        //        public const string AddressMatch_PostalMatch_UKonly = "F";
        //        public const string AddressNot_I = "G";
        //        public const string Reserved_H = "I";
        //        public const string JCB_AuthorizationRequest = "M";
        //        public const string JCB_AuthorizationRequest = "N";
        //        public const string JCB_AuthorizationRequest = "P";
        //        public const string JCB_AuthorizationRequest = "R";
        //        public const string JCB_AuthorizationRequest = "S";
        //        public const string JCB_AuthorizationRequest = "U";
        //        public const string JCB_AuthorizationRequest = "Y";
        //        public const string JCB_AuthorizationRequest = "Z";
        //    }
        //}
        #endregion

        #region Merchant Record "M"
        /// <summary>
        /// In Merchant Record "M"
        /// </summary>
        public static class SubmissionType
        {
            public const string MailPhoneSingle_Visa_Master = "1";
            public const string RecurringPayment_Visa_Master = "2";
            public const string InstallmentPayment_Visa = "3";
            public const string MailPhoneUnknown = "4";
            public const string SecureTransaction_WithCardHolderCertification_Visa = "5";
            public const string SecureTransaction_WithoutCardHolderCertification_Visa = "6";
            public const string ChannelEncryptedCommerceTransaction_Visa = "7";
            public const string NonSecureCommerceTransaction_Visa = "8";
        }
        #endregion

        #region Extended Descriptor Record "XN01"
        /// <summary>
        /// For Extended Descriptor Record "XN01"
        /// </summary>
        public static class MarketSpecificData
        {
            public const string DirectMarketing_ECommerce = "1";
            public const string Lodging_Visa_STAR = "2";
            public const string CarRental_Visa_STAR = "3";
            public const string CruiseLine_AMEX = "4";
            public const string FleetCard_Visa = "5";
            public const string PurchaseCard_Visa = "6";
            public const string PurchaseCard_MasterCard = "7";
            public const string PurchaseCard_AMEX = "8";
            public const string STAR_Fleet = "9";

            /// <summary>
            /// For MarketSpecificData CruiseLine_AMEX
            /// </summary>
            public static class ExtendedPaymentCode
            {
                public const string NotRequested = "00";
                public const string Requested = "12";
            }
        }
        #endregion


        #region Enriched Record "E"
        public static class Cardholder_Activated_Terminal
        {
            public const string Space = " ";
            public const string LimitedAmount_Terminal = "1";
            public const string Automated_Dispensing_Machine = "2";
            public const string SelfService_Terminal = "3";
            public const string Airline_Inflight_Commerce_MasterCard_Sales_Returns = "4";
            public const string Electronic_Commerce_MasterCard_Sales_Returns = "6";
            public const string Transponder_MasterCard = "7";
            public const string Mobile_Acceptance_Visa = "9";
            public const string OriginalCredit_Visa = "A";
        }

        public static class Magnetic_Stripe_Status
        {
            public const string MagStripe_AuthorizationRequest = "90";
            public const string KeyEntered_AuthorizationRequest = "01";
            public const string STAR = "02";
            public const string SmartCardChip = "05";
            public const string Airline_Inflight_Commerce_MasterCard = "07";
            public const string Electronic_Commerce_MasterCard = "6";
            public const string Transponder_MasterCard = "7";
            public const string Mobile_Acceptance_Visa = "9";
            public const string OriginalCredit_Visa = "A";
        }
        #endregion

        #region Special Condition Record "S"
        public static class Quasi_Cash_Indicator
        {
            public const string Quasi_Cash = "Y";
            public const string Not_Quasi_Cash = "N";
        }

        /// <summary>
        /// Map From UMF Document page 324  PTS mapping
        /// use 7
        /// </summary>
        public static class SpecialCondition_Indicator
        {
            public const string Mail_Phone_Order_Visa_MC = "1";
            public const string Recurring_Visa_MC = "2";
            public const string InstallmentBilling_Visa = "3";
            public const string Unkown_Classification = "4";
            public const string Secure_Electronic_Commerce_Visa = "5";
            public const string Non_Authenticated_3DSecureSpecification_NoPassword_Visa = "6";
            public const string Non_Authenticated_3DSecureSpecification_ChannelEncryptedEcommerce_Visa = "7";
            public const string Non_Secure_ElectronicCommerce_Visa = "8";
        }

        public static class MerchantTransaction_Indicator
        {
            public const string Payment_Debit_Visa = "9"; // Only for Visa Debit cards
            public const string NotPayment_Space = " ";
        }

        public static class MasterCardTransaction_Indicator
        {
            public const string HealthCare_Expenses_IIAS = "03";
            public const string SPACE = " ";
        }

        /// <summary>
        /// For Visa and MasterCard
        /// Only For oil merchants
        /// </summary>
        public static class Automated_Furl_Dispenser_AFD
        {
            public const string CompletionAdvice_Received = "Y";
            public const string No_CompletionAdvice_Recieved = "N";
            public const string Untimely_CompletionAdvice = "U";
            public const string NotApplicable = " ";
        }
        #endregion


        #region Visa Record "XD01"
        /// <summary>
        /// Auth. Characteristic Indicator
        /// </summary>
        public static class AuthCharacteristic_Indicator_ACI
        {
            public const string CardPresent_CVVProcessed = "A";
            public const string Tokenized_ECommerce_Mobile = "B";
            public const string CardPresent_CVV_MerhcantName_Location_ActivatedTerminal = "C";
            public const string CardPresent_CVV_MerhcantName_Location_CheckCardTransaction = "E";
            public const string AccountFunding = "F";
            public const string Incremental_Authorization = "I";
            public const string CardNotPresent_Recurring = "J";
            public const string CardPresent_KeyEntry_AVS_Retail = "K";
            public const string NotPaymentService = "N";
            public const string CardNotPresent_PreferredCustomer = "P";
            public const string RecurringPayment_Installment = "R";
            public const string ECommerce_3DSecure = "S";
            public const string Transaction_NOT_CPS = "T";
            public const string CPS_EComerce_Preferred = "U";
            public const string CardNotPresent_AddressVerified = "V";
            public const string ECommerce_Non3DESecure = "W";
        }

        /// <summary>
        /// 
        /// </summary>
        public static class CVV2ResultCode
        {
            public static class VISA
            {
                public const string NotApplicable = " ";
                public const string CVV2_Match = "M";
                public const string CVV2_NoMatch = "N";
                public const string NotProcessed = "P";
                public const string CVV2_NotOnCard = "S";
                public const string NotCertified = "U";
                public const string NoRespond = "X";
            }
            public static class STAR
            {
                public const string CVV2_Match = "M";
                public const string CVV2_NoMatch = "N";
                public const string NotProcessed = "P";
                public const string CVV2_NotOnCard = "S";
                public const string NotCertified = "U";
            }
        }
        #endregion

        #region Visa - MasterCard Record "XD05"
        /// <summary>
        /// Purchase ID Format
        /// </summary>
        public static class PurchaseIDFormat
        {
            public const string Visa_DirectMarketing_ECommerce = "1";
            public const string Visa_CarRental = "3";
            public const string Visa_Lodging = "4";
            public const string Visa_MC_STAR_PurchaseCard = " ";
        }

        /// <summary>
        /// No Show Indicator 
        /// </summary>
        public static class NoShow_Indicator
        {
            public const string NotApplicable = "0";
            public const string NoShow = "1";
            public const string STAR_NoShow = "N";
        }

        /// <summary>
        /// Extra Charges Indicator
        /// </summary>
        public static class ExtraCharges_Indicator
        {
            public const string NoExtraCharge = "0"; // or space
            public const string Gas = "1";
            public const string ExtraMileage_Restaurant = "2";
            public const string LateReturn_GiftShop = "3";
            public const string OneWayService_MiniBar = "4";
            public const string ParkingViolation_Telephone = "5";
            public const string NotUsed_Other = "6";
            public const string NotUsed_Laundry = "7";

        }
        /// <summary>
        /// Market Speicifc Auth. Indicator
        /// </summary>
        public static class MarketSpecificAuth_Indicator
        {
            public static class VISA
            {
                public const string Other = " ";
                public const string CarRental = "A";
                public const string BillPayment = "B";
                public const string ECommerce = "E";
                public const string Hotel = "H";
                public const string B2B_Invoice = "J";
                public const string Healthcare_IIAS = "M";
                public const string Healthcare_Transit = "T";
            }

            public static class STAR
            {
                public const string Goods_Services = "G";
                public const string BillPay = "B";
                public const string QuasiCash = "Q";
                public const string Healthcare = "H";
                public const string ECommerce = "E";
            }
        }

        /// <summary>
        /// Visa POS Condition Codes
        /// </summary>
        public static class VisaPOSCondition_Code
        {
            public const string Normal = "00";
            public const string Cardholder_NotPresent = "01";
            public const string UnattendedTerminal = "02";                          // like Automated Dispensing Machine
            public const string MerchantSuspicious = "03";
            public const string CustomerPresent_CardNotPresent = "05";
            public const string PreAuthorization = "06";
            public const string Mail_Tel_Order = "08";
            public const string CustomerIdentity_Verified = "10";
            public const string RequestForAccountNo_Address_NoAuthorization = "51"; // Request for account number verification without authorization, or request for account number verification and address verification without authorization.
            public const string ECommerce_Request = "59";
            public const string CardPresent_KeyEntered = "71";                      // Magnetic Stripe cannot be read
            public const string PaymentToken = "73";                                // Original transaction was token-based with valid cryptogram ( payment Token)
        }

        /// <summary>
        /// Chip Condition Code
        /// This represents information about magnetic stripe read transactions of EMV-compliant chip cards at EMV-compliant terminals.
        /// Visa only.
        /// Space filled for Mastercard and STAR transactions. 
        /// </summary>
        public static class ChipCondition_Code
        {
            public const string NonChipCard = "0";
            public const string ChipRead_Success = "1"; // Magnetic stripe service code begins with 2 or 6, last transaction at a chip capable terminal was a successful chip read or was not a chip transaction.
            public const string ChipRead_Failed = "2";  // Magnetic stripe service code begins with 2 or 6, last transaction at a chip capable terminal was an unsuccessful chip read.
            public const string Unknown = " ";
        }

        /// <summary>
        /// Spend Qualified Indicator
        /// </summary>
        public static class SpendQualified_Indicator
        {
            public const string Space = " ";                    // Spend Processing does not apply/STAR transaction
            public const string Base_SpendAssessment_Met = "B"; // Base Spend Assessment threshold defined by Visa has been met
            public const string SpendAssessment_NotMet = "N";   // Spend Assessment threshold requirement defined by Visa, has not been met
            public const string SpendAssessment_Met = "Q";      // Spend Assessment threshold defined by Visa, has been met
        }
        #endregion

        #region MasterCard Record "XE02"
        /// <summary>
        /// 
        /// </summary>
        public static class TerminalData
        {
            public static class CardData_Input_Capability
            {
                public const string Unknown = "0";
                public const string Manual = "1";
                public const string MagneticStripeReader = "2";
                public const string OpticalCharacterReader_OCR = "4";
                public const string IntegratedCircuitCard_ICC = "5";
                public const string KeyEntry = "6";
                public const string PAN_AutoEntry = "A";
                public const string MagneticStripe_KeyEntry = "B";
                public const string MagneticStripe_KeyEntry_ICC = "C";
                public const string MagneticStripe_ICC = "D";
                public const string ICC_KeyEntry = "E";
                public const string PAN_AutoEntry_Chip_ = "M";
                public const string Other = "V";
            }
            public static class Cardholder_Authentication_Capability
            {
                public const string NoElectronic = "0";
                public const string PINEntry = "1";
                public const string ElectronicSignature = "2";
                public const string ElectronicAuthentication = "5";
                public const string Other = "6";
                public const string Unknown = "9";
            }

            public static class Cardholder_Capture_Capability
            {
                public const string NoCapture = "0";
                public const string CardCapture = "1";
                public const string Unknown = "9";
            }

            public static class Output_Capability
            {
                public const string Unknown = "0";
                public const string Non = "1";
                public const string Printing = "2";
                public const string Display = "3";
                public const string Printing_Display = "4";
            }
        }

        public static class Terminal_OperatingEnviroment
        {
            public const string NoTerminalUsed = "0";
            public const string Attended_ONCardAcceptorPremises = "1";
            public const string UnAttended_ONCardAcceptorPremises = "2";
            public const string Attended_OFFCardAcceptorPremises = "3";
            public const string UnAttended_OFFCardAcceptorPremises = "4";
            public const string UnAttended_ONCardHolderPremises = "5";
            public const string UnAttended_OFFCardHolderPremises = "6";
            public const string PrivateUse = "7";
            public const string Unknown = "9";
        }

        public static class CardHolder_PresentData
        {
            public const string NoTerminalUsed = "0";
            public const string Attended_ONCardAcceptorPremises = "1";
            public const string UnAttended_ONCardAcceptorPremises = "2";
            public const string Attended_OFFCardAcceptorPremises = "3";
            public const string UnAttended_OFFCardAcceptorPremises = "4";
            public const string UnAttended_ONCardHolderPremises = "5";
            public const string UnAttended_OFFCardHolderPremises = "6";
            public const string PrivateUse = "7";
            public const string Unknown = "9";
        }

        public static class Card_PresentData
        {
            public const string CardNotPresent = "0";
            public const string CardPresent = "1";
            public const string Unknown = "9";
        }

        public static class Card_InputMode
        {
            public const string Unspecified = "0";
            public const string ManualInput = "1";
            public const string MagneticStripe = "2";
            public const string KeyEnteredInput = "6";
            public const string PAN_AutoEntry_MagneticStripe = "A";
            public const string MagneticStripe_TrackdataCaptured = "B";
            public const string OnlineChip = "C";
            public const string OfflineChip = "F";
            public const string PAN_AutoEntry_Chip = "M";
            public const string ContactlessInput = "N";
            public const string ElectronicCommerce = "S";
        }

        public static class CardHolder_AuthenticationMethod
        {
            public const string NotAuthenticated = "0";
            public const string PIN = "1";
            public const string ElectronicSignature_Analysis = "2";
            public const string ManualSignature_Verification = "5";
            public const string OtherManual_Verfication = "6";
            public const string Unknown = "9";
            public const string OtherSystematicVerification = "S";
        }

        public static class CardHolder_AuthenticationEntity
        {
            public const string NotAuthenticated = "0";
            public const string ICC_OfflinePIN = "1";
            public const string CarAcceptanceDevice_CAD = "2";
            public const string AuthroizingAgent_OnlinePIN = "3";
            public const string MerchantAcceptor_Signature = "4";
            public const string Other = "5";
            public const string Unknown = "9";
        }
        public static class CardData_Output
        {
            public const string Unknown = "0";
            public const string Non = "1";
            public const string MagneticStripe = "2";
            public const string ICC = "3";
            public const string Other = "S";
        }
        public static class PinCapture_Capability
        {
            public const string NoPINCapture = "0";
            public const string Unknown = "1";
            public const string Reserved = "2";
            public const string Reserved2 = "3";
            public const string PIN_Capture_4Characters = "4";
            public const string PIN_Capture_5Characters = "5";
            public const string PIN_Capture_6Characters = "6";
            public const string PIN_Capture_7Characters = "7";
            public const string PIN_Capture_8Characters = "8";
            public const string PIN_Capture_9Characters = "9";
            public const string PIN_Capture_10Characters = "A";
            public const string PIN_Capture_11Characters = "B";
            public const string PIN_Capture_12Characters = "C";
        }
        #endregion




        #region Detailed Record "D"
        /// <summary>
        /// RPS Indicator
        /// For Visa with MCCs 3351-3500, 3501-3999, 4111, 4112, 4121, 4131, 4411, 4457, 5812, 5813, 7011, 7033, 7394, 7512, 7513, 7519, 7996, and 7999         
        /// Default value is spaces
        /// </summary>
        public static class RPS_Indicator
        {
            public const string Default = " ";
            public const string Visa_MCC = "I";
        }

        /// <summary>
        /// Prepaid Card Indicator
        /// </summary>
        public static class PrepaidCard_Indicator
        {
            public const string Space = " ";
            public const string PrepaidCard = "P";
        }

        #endregion

        #endregion





    }
}
