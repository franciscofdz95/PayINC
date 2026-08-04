using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Paysafe.Rapidconnect.Settlement.Core;
using CommonUtility.Logging;
using Paysafe.RapidConnect.Utility;

namespace Paysafe.Rapidconnect.Settlement
{
    class Program
    {
        static void Main(string[] args)
        {
            int sequenceNumber = 0;
            int fileNum = 0;
            Log.LogFile = Log.LoggerName.RapidConnect;
            try
            {
                // Test date 
                //Console.WriteLine(RCFormat.Get_Time_HHMMSS(DateTime.Now));

                // M Record
                Console.WriteLine(RCManager.GetMerchantRecord(
                    fileNum,
                    sequenceNumber,
                    "RCTST0000055962", // MerchantID
                    RCStatic.SubmissionType.ChannelEncryptedCommerceTransaction_Visa, // SubmissionType
                    "000",     // SecurityCode
                    " ",     // ExtensionInd OPTIONAL SPACE if merchantID filled
                    "",     // PlatformID
                    "",     // ClearingCode
                    " ",     // ExtMerchantNo OPTIONAL SPACE if merchantID filled
                    "",     // MerchantBIN
                    ""));   // MerchantICA

                // N Record
                sequenceNumber += 1;
                Console.WriteLine(RCManager.GetDescriptorRecord(
                    sequenceNumber,
                    "Merchant Test Name",     // Merchant Name
                    "Irvine",     // Merchant City
                    "CA"));   // StateProvinceCountry

                // Batch Record
                sequenceNumber += 1;
                Console.WriteLine(RCManager.GetBatchRecord(
                    sequenceNumber,
                    1,      // BatchNumber
                    "",     // BatchTerminalID
                    DateTime.Now)); // BatchCreationDate

                // Enriched Record       
                // Test Visa A/c No 4005571701111111
                // Test Visa A/c No  4005562231212149
                Console.WriteLine(RCManager.GetEnrichedRecord(
                    "",         // StoreID
                    "001",      // TerminalID
                    "5965",     // MCC 
                    RCStatic.Cardholder_Activated_Terminal.Space, // CardholderActivatedTerminal
                    RCStatic.Magnetic_Stripe_Status.KeyEntered_AuthorizationRequest)); // MagneticStripeStatus

                // Special Condition Record "S"
                sequenceNumber += 1;
                Console.WriteLine(RCManager.GetSpecialConditionRecord(
                    sequenceNumber,
                    RCStatic.Quasi_Cash_Indicator.Not_Quasi_Cash,       // QuasiCash_Indicator
                    RCStatic.SpecialCondition_Indicator.Non_Authenticated_3DSecureSpecification_ChannelEncryptedEcommerce_Visa, // SpecialCondition_Indicator
                    DateTime.Now,       // TransactionTime
                    "123",              // InvoiceNo
                    RCStatic.MerchantTransaction_Indicator.NotPayment_Space,    // MerchantTransaction_Indicator
                    RCStatic.MasterCardTransaction_Indicator.SPACE,             // MasterCardTransaction_Indicator
                    RCStatic.Automated_Furl_Dispenser_AFD.NotApplicable,        // AutomatedFurlDispenser_AFD
                    ""));               // PumpIdentifier

                // Visa Record XN01 RECORD
                string OrderNo = "123", CustomerServiceNo = "123-456-7890";
                Console.WriteLine(RCManager.GetExtendedDescriptorRecord(
                    sequenceNumber,
                    RCStatic.MarketSpecificData.DirectMarketing_ECommerce,
                    OrderNo,
                    CustomerServiceNo
                    ));

                // Visa Record "XD01"
                sequenceNumber += 1;

                string AuthResponseCode = "123456";
                int CashBackAmount = 0, InitialAuthAmount = 1, AcknowledgmentTransactionID = 0;
                string AuthCharateristicIndicator = "", AVSResponse = "", AcknowledgmentValidationCode = "", CVV2ResultCode = "";

                Console.WriteLine(RCManager.GetXD01Record(
                    sequenceNumber,
                    InitialAuthAmount,
                    RCStatic.CurrencyCode.USA,
                    AuthResponseCode,
                    CashBackAmount,
                    AuthCharateristicIndicator,
                    AVSResponse,
                    AcknowledgmentTransactionID,
                    AcknowledgmentValidationCode,
                    CVV2ResultCode
                    ));

                //
                // Visa Record "XD05"
                sequenceNumber += 1;
                string PurchaseIDFormat = RCStatic.PurchaseIDFormat.Visa_DirectMarketing_ECommerce, NoShowIndicator = RCStatic.NoShow_Indicator.NoShow,
                    ExtraChargesIndicator = RCStatic.ExtraCharges_Indicator.NoExtraCharge, MarketSpecificAuthIndicator = RCStatic.MarketSpecificAuth_Indicator.VISA.ECommerce,
                    //value to supply in this field is the value that is returned to the merchant in the authorization response message
                    VisaCardLevelIndicator = "00",
                    ServiceCode = "000", VisaPOSConditionCode = RCStatic.VisaPOSCondition_Code.ECommerce_Request, ChipConditionCode = RCStatic.ChipCondition_Code.Unknown,
                    SpendQualifiedIndicator = RCStatic.SpendQualified_Indicator.Space, WalletID = "000";
                DateTime MarketSpecificDate = DateTime.Now;

                Console.WriteLine(RCManager.GetXD05Record(sequenceNumber, PurchaseIDFormat, NoShowIndicator, ExtraChargesIndicator, MarketSpecificDate, MarketSpecificAuthIndicator,
             VisaCardLevelIndicator, ServiceCode, VisaPOSConditionCode, ChipConditionCode, SpendQualifiedIndicator, WalletID));

                //
                // Detailed Record "D"
                sequenceNumber += 1;
                int TransactionAmount = 1;
                DateTime TransactionDate = DateTime.Now.AddDays(-1).Date, AuthorizationDate = DateTime.Now.AddDays(-1).Date, CardExpirationDate = DateTime.Now.AddYears(5).Date;
                string TransactionCode = RCStatic.TransactionCode.SaleDeposit, AuthorizationCode = "authcode", ReferenceNo = "85799339",
                    RPSIndicator = RCStatic.RPS_Indicator.Visa_MCC, PrepaidCardIndicator = RCStatic.PrepaidCard_Indicator.Space, TransactionIdentifier = "", ValidationCode = "";

                Console.WriteLine(RCManager.GetDetailedRecord(sequenceNumber, TransactionCode, TransactionAmount, TransactionDate, AuthorizationCode, AuthorizationDate, CardExpirationDate,
             ReferenceNo, RPSIndicator, PrepaidCardIndicator, TransactionIdentifier, ValidationCode));

                //
                // Trailer Record "T"
                sequenceNumber += 1;
                int SalesDeposit = 1, Credit = 0, CashAdvanceDeposit = 0, SalesDeposit_Request = 1, CashAdvanceDeposit_Request = 0;

                Console.WriteLine(RCManager.GetTrailerRecord(sequenceNumber, SalesDeposit, Credit, CashAdvanceDeposit, SalesDeposit_Request, CashAdvanceDeposit_Request));
                //var test = new Tuple<string, string, string>(RCManager.GetMerchantRecord(fileNum, sequenceNumber), RCManager.GetDescriptorRecord(sequenceNumber), RCManager.GetExtendedDescriptorRecord(sequenceNumber, RCStatic.MarketSpecificData.DirectMarketing_ECommerce));
                //var test2 = Tuple.Create(RCManager.GetMerchantRecord(fileNum, sequenceNumber), RCManager.GetDescriptorRecord(sequenceNumber), RCManager.GetExtendedDescriptorRecord(sequenceNumber, RCStatic.MarketSpecificData.DirectMarketing_ECommerce));
                //Console.WriteLine(test2.Item1 + test2.Item2 + test2.Item3);
            }
            catch (Exception ex)
            {

            }

        }
    }
}