using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Paysafe.Rapidconnect.Settlement.Model;
using Paysafe.RapidConnect.Utility;
using System.Data.SqlClient;
using System.Data;
using CommonUtility.Logging;
using System.Collections;


namespace Paysafe.Rapidconnect.Settlement.Core
{
    /// <summary>
    /// Responsible For Shared Functionality
    /// </summary>
    public static class RCManager
    {
        #region 1. Merchant Record "M"
        public static string GetString(MerchantRecord record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|",
                record.RecordID,
                record.MerchantAccount,
                record.ReferenceID,
                record.MerchantID,
                record.SubmissionType,
                record.JulianSubmissionCreateDate,
                record.SubmissionSequenceNo,
                record.SecurityCode,
                record.GregorianSubmissionCreateDate,
                record.SequenceNo,
                record.ExtensionInd,
                record.PlatformID,
                record.Filler1,
                record.ClearingCode,
                record.ExtMerchantNo,
                record.Filler2,
                record.MerchantBIN,
                record.MerchantICA);
        }

        /// <summary>
        /// Merchant Record "M"
        /// </summary>
        /// <returns></returns>
        public static string GetMerchantRecord(int FileNum, int SequenceNo, string MerchantID, string SubmissionType, string SecurityCode, string ExtensionInd, string PlatformID, string ClearingCode, string ExtMerchantNo, string MerchantBIN, string MerchantICA)
        {
            MerchantRecord Record = new MerchantRecord();
            try
            {
                Record = new MerchantRecord()
                {
                    MerchantID = RCFormat.Get_FixedWidthString(4, MerchantID),
                    SubmissionType = SubmissionType,
                    JulianSubmissionCreateDate = RCFormat.Get_Date_Julian(DateTime.Now),
                    SubmissionSequenceNo = FileNum.ToString(),
                    SecurityCode = RCFormat.Get_FixedWidthString(4, SecurityCode),
                    GregorianSubmissionCreateDate = RCFormat.Get_Date_Gregorian(DateTime.Now),
                    SequenceNo = RCFormat.Get_LeadingZeroString(6, SequenceNo),
                    ExtensionInd = RCFormat.Get_FixedWidthString(1, ExtensionInd),
                    PlatformID = RCFormat.Get_FixedWidthString(1, PlatformID),
                    Filler1 = RCFormat.Get_FixedWidthString(1, ""),
                    ClearingCode = RCFormat.Get_FixedWidthString(3, ClearingCode),
                    ExtMerchantNo = RCFormat.Get_FixedWidthString(16, ExtMerchantNo),
                    Filler2 = RCFormat.Get_FixedWidthString(4, ""),
                    MerchantBIN = RCFormat.Get_FixedWidthString(6, MerchantBIN),
                    MerchantICA = RCFormat.Get_FixedWidthString(6, MerchantICA)
                };

                // Unit Test
                Record.MerchantAccount = DAL.MerchantAccount;

                // Getting 12 digit MID for RapidConnect
                //SqlParameter[] myParams = new SqlParameter[1];
                //SqlParameter myParam = new SqlParameter("@PlatformName", SqlDbType.VarChar);
                //myParam.Direction = ParameterDirection.Input;
                //myParam.Value = "PTS"; // For RapidConnect
                //myParams[0] = myParam;
                //SqlDataReader dr = DAL.ExecuteReader("sp_SearchPlatforms",myParams);
                //while (dr.Read())
                //{
                //    mRecord.MerchantAccount = dr["MerchantAccount"].ToString();
                //}
                //dr.Close();
            }
            catch (Exception ex)
            {
                Log.Exception("GetMerchantRecord() FileNum: " + FileNum + " SequenceNo: " + SequenceNo, ex);
            }
            finally
            {
                //Log.Info("GetMerchantRecord() FileNum: " + FileNum + " SequenceNo: " + SequenceNo);
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }

        #endregion


        #region 2. Descriptor Record "N"
        public static string GetString(DescriptorRecord nRecord)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|",
                nRecord.RecordID,
                nRecord.MerchantName,
                nRecord.MerchantCity,
                nRecord.StateProvinceCountry,
                nRecord.SequenceNo,
                nRecord.Filler
              );
        }
        /// <summary>
        /// Decriptor Record "N"
        /// </summary>
        /// <returns></returns>
        public static string GetDescriptorRecord(int sequenceNo, string MerchantName, string MerchantCity, string StateProvinceCountry)
        {
            DescriptorRecord Record = new DescriptorRecord();
            try
            {
                Record = new DescriptorRecord()
               {
                   MerchantName = RCFormat.Get_FixedWidthString(19, MerchantName),
                   MerchantCity = RCFormat.Get_FixedWidthString(13, MerchantCity),
                   StateProvinceCountry = RCFormat.Get_FixedWidthString(3, StateProvinceCountry),
                   SequenceNo = RCFormat.Get_LeadingZeroString(6, sequenceNo),
                   Filler = RCFormat.Get_FixedWidthString(38, "")
               };
            }
            catch (Exception ex)
            {
                Log.Exception("GetDescriptorRecord() sequenceNo: " + sequenceNo, ex);
            }
            finally
            {
                //Log.Info("GetDescriptorRecord() sequenceNo: " + sequenceNo);
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }


        #region 2.1 Extended Descriptor Record "XN01"
        public static string GetString(ExtendedDescriptor XN01Record)
        {
            return String.Format("{0}|{1}|{2}|{3}|",
                XN01Record.RecordID,
                XN01Record.SequenceNo,
                XN01Record.MarketSpecificData,
                XN01Record.Filler
              );
        }
        /// <summary>
        /// Decriptor Extended Record "XN01"
        /// </summary>
        /// <returns></returns>
        public static string GetExtendedDescriptorRecord(int sequenceNo, string MarketSpecific, string OrderNo = "", string CustomerServiceNo = "", string Folio = "", string CarRentalAgreementNo = "", string ExtendedPaymentCode = RCStatic.MarketSpecificData.ExtendedPaymentCode.NotRequested, string TicketNo = "", string CustomerCode = "")
        {
            ExtendedDescriptor Record = new ExtendedDescriptor();
            try
            {
                Record = new ExtendedDescriptor()
                {
                    SequenceNo = RCFormat.Get_LeadingZeroString(6, sequenceNo),
                    Filler = RCFormat.Get_FixedWidthString(45, "")
                };
                switch (MarketSpecific)
                {
                    case RCStatic.MarketSpecificData.DirectMarketing_ECommerce:
                        Mkt_ECommerce _MkEC = new Mkt_ECommerce()
                        {
                            OrderNo = RCFormat.Get_FixedWidthString(15, OrderNo),
                            CustomerServiceNo = RCFormat.Get_FixedWidthString(10, CustomerServiceNo),
                        };
                        Record.MarketSpecificData = _MkEC.OrderNo + _MkEC.CustomerServiceNo;
                        break;

                    case RCStatic.MarketSpecificData.Lodging_Visa_STAR:
                        Mkt_Lodging _MktL = new Mkt_Lodging()
                        {
                            FolioNo = RCFormat.Get_FixedWidthString(25, Folio),
                        };
                        Record.MarketSpecificData = _MktL.FolioNo;
                        break;

                    case RCStatic.MarketSpecificData.CarRental_Visa_STAR:
                        Mkt_CarRental _MktCR = new Mkt_CarRental()
                        {
                            CarRentalAgreementNo = RCFormat.Get_FixedWidthString(25, CarRentalAgreementNo),
                        };
                        Record.MarketSpecificData = _MktCR.CarRentalAgreementNo;
                        break;

                    case RCStatic.MarketSpecificData.CruiseLine_AMEX:
                        Mkt_CruiseLine _MktCL = new Mkt_CruiseLine()
                        {
                            /// "00" Extended Payment Not Requested 
                            /// "12" Extended Payment Requested
                            ExtendedPaymentCode = RCFormat.Get_FixedWidthString(2, ExtendedPaymentCode),
                            TicketNo = RCFormat.Get_FixedWidthString(14, TicketNo),
                            Filler = RCFormat.Get_FixedWidthString(9, "")
                        };
                        Record.MarketSpecificData = _MktCL.ExtendedPaymentCode + _MktCL.TicketNo + _MktCL.Filler;
                        break;

                    case RCStatic.MarketSpecificData.FleetCard_Visa:
                        Mkt_VisaFleetCard _MktFV = new Mkt_VisaFleetCard()
                        {
                            CustomerCode = RCFormat.Get_FixedWidthString(17, CustomerCode),
                            Filler = RCFormat.Get_FixedWidthString(8, "")
                        };
                        Record.MarketSpecificData = _MktFV.CustomerCode + _MktFV.Filler;
                        break;

                    case RCStatic.MarketSpecificData.PurchaseCard_Visa:
                        Mkt_VisaPurchaseCard _MktPCV = new Mkt_VisaPurchaseCard()
                        {
                            CustomerCode = RCFormat.Get_FixedWidthString(17, CustomerCode),
                            Filler = RCFormat.Get_FixedWidthString(8, "")
                        };
                        Record.MarketSpecificData = _MktPCV.CustomerCode + _MktPCV.Filler;
                        break;

                    case RCStatic.MarketSpecificData.PurchaseCard_MasterCard:
                        Mkt_MasterCardPurchaseCard _MktPCM = new Mkt_MasterCardPurchaseCard()
                        {
                            CustomerCode = RCFormat.Get_FixedWidthString(25, CustomerCode)
                        };
                        Record.MarketSpecificData = _MktPCM.CustomerCode;
                        break;

                    case RCStatic.MarketSpecificData.PurchaseCard_AMEX:
                        Mkt_AMEXCardPurchaseCard _MktPCAMEX = new Mkt_AMEXCardPurchaseCard()
                        {
                            CustomerCode = RCFormat.Get_FixedWidthString(25, CustomerCode)
                        };
                        Record.MarketSpecificData = _MktPCAMEX.CustomerCode;
                        break;

                    case RCStatic.MarketSpecificData.STAR_Fleet:
                        Mkt_STARFleet _MktFS = new Mkt_STARFleet()
                        {
                            CustomerCode = RCFormat.Get_FixedWidthString(17, CustomerCode),
                            Filler = RCFormat.Get_FixedWidthString(8, "")
                        };
                        Record.MarketSpecificData = _MktFS.CustomerCode + _MktFS.Filler;
                        break;


                }


            }
            catch (Exception ex)
            {
                Log.Exception("GetExtendedDescriptorRecord() sequenceNo: " + sequenceNo + " MarketSpecific: " + MarketSpecific, ex);
            }
            finally
            {
                //Log.Info("GetExtendedDescriptorRecord() sequenceNo: " + sequenceNo + " MarketSpecific: " + MarketSpecific);
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }

        #endregion

        #region 2.2 Expanded Descriptor Record
        /// <summary>
        /// Decriptor Expanded Record "N"
        /// </summary>
        /// <returns></returns>
        public static string GetExpandedDescriptorRecord()
        {

            return "";
        }
        #endregion

        #endregion

        #region 3. Batch Record "B"
        public static string GetString(BatchRecord record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|",
                record.RecordID,
                record.BatchNumber,
                record.BatchTerminalID,
                record.BatchCreationDate,
                record.Filler,
                record.SequenceNo,
                record.Filler2
              );
        }
        /// <summary>
        /// Batch Record "B"
        /// </summary>
        /// <returns></returns>
        public static string GetBatchRecord(int SequenceNo, int BatchNumber, string BatchTerminalID, DateTime BatchCreationDate)
        {

            BatchRecord Record = new BatchRecord();
            try
            {
                Record = new BatchRecord()
                {
                    BatchNumber = RCFormat.Get_LeadingZeroString(12, 1),
                    BatchTerminalID = RCFormat.Get_FixedWidthString(5, BatchTerminalID),
                    BatchCreationDate = RCFormat.Get_Date_Julian(BatchCreationDate),
                    Filler = RCFormat.Get_FixedWidthString(13, ""),
                    SequenceNo = RCFormat.Get_LeadingZeroString(6, SequenceNo),
                    Filler2 = RCFormat.Get_FixedWidthString(38, "")
                };
            }
            catch (Exception ex)
            {
                Log.Exception("GetBatchRecord() sequenceNo: " + SequenceNo + " BatchNumber " + Record.BatchNumber, ex);
            }
            finally
            {
                //Log.Info("GetBatchRecord() sequenceNo: " + sequenceNo + " BatchNumber: " + Record.BatchNumber);
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }
        #endregion

        #region 4. Enriched Record "E"
        public static string GetString(EnrichedRecord record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|",
                record.RecordID,
                record.StoreID,
                record.TerminalID,
                record.MerchantCategoryCode,
                record.CardholderActivatedTerminal,
                record.MagneticStripeStatus,
                record.Filler
              );
        }
        /// <summary>
        /// Enriched Record "E"
        /// </summary>
        /// <returns></returns>
        public static string GetEnrichedRecord(string StoreID, string TerminalID, string MCC, string CardholderActivatedTerminal, string MagneticStripeStatus)
        {
            EnrichedRecord Record = new EnrichedRecord();
            try
            {
                Record = new EnrichedRecord()
                {
                    StoreID = RCFormat.Get_FixedWidthString(4, StoreID),
                    TerminalID = RCFormat.Get_FixedWidthString(4, TerminalID),
                    MerchantCategoryCode = RCFormat.Get_FixedWidthString(4, MCC),
                    CardholderActivatedTerminal = RCFormat.Get_FixedWidthString(1, CardholderActivatedTerminal),
                    MagneticStripeStatus = RCFormat.Get_FixedWidthString(2, MagneticStripeStatus),
                    Filler = RCFormat.Get_FixedWidthString(38, "")
                };
            }
            catch (Exception ex)
            {
                Log.Exception("GetEnrichedRecord() ", ex);
            }
            finally
            {
                //Log.Info("GetEnrichedRecord() ");
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }


        #region 4.1 Special Condition Record "S"
        public static string GetString(SpecialConditionRecord record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|",
                   record.RecordID,
                   record.QuasiCash_Indicator,
                   record.SpecialCondition_Indicator,
                   record.Filler,
                   record.SequenceNo,
                   record.TransactionTime,
                   record.InvoiceNo,
                   record.Filler2,
                   record.MerchantTransaction_Indicator,
                   record.Filler3,
                   record.MasterCardTransaction_Indicator,
                   record.Filler4,
                   record.AutomatedFurlDispenser_AFD,
                   record.PumpIdentifier,
                   record.Filler5
                 );
        }
        /// <summary>
        /// Special Condition Record "S"
        /// </summary>
        /// <returns></returns>
        public static string GetSpecialConditionRecord(int sequenceNo, string QuasiCash_Indicator, string SpecialCondition_Indicator, DateTime TransactionTime, string InvoiceNo, string MerchantTransaction_Indicator, string MasterCardTransaction_Indicator, string AutomatedFurlDispenser_AFD, string PumpIdentifier)
        {
            SpecialConditionRecord Record = new SpecialConditionRecord();
            try
            {
                Record = new SpecialConditionRecord()
                 {
                     QuasiCash_Indicator = RCFormat.Get_FixedWidthString(1, QuasiCash_Indicator),               //RCStatic.Quasi_Cash_Indicator.Not_Quasi_Cash
                     SpecialCondition_Indicator = RCFormat.Get_FixedWidthString(1, SpecialCondition_Indicator), //RCStatic.SpecialCondition_Indicator.Non_Authenticated_3DSecureSpecification_ChannelEncryptedEcommerce_Visa
                     Filler = RCFormat.Get_FixedWidthString(39, ""),
                     SequenceNo = RCFormat.Get_LeadingZeroString(6, sequenceNo),
                     TransactionTime = RCFormat.Get_Time_HHMMSS(TransactionTime),
                     InvoiceNo = RCFormat.Get_FixedWidthString(12, InvoiceNo),
                     Filler2 = RCFormat.Get_FixedWidthString(1, ""),
                     MerchantTransaction_Indicator = RCFormat.Get_FixedWidthString(1, MerchantTransaction_Indicator),         // RCStatic.MerchantTransaction_Indicator
                     Filler3 = RCFormat.Get_FixedWidthString(1, ""),
                     MasterCardTransaction_Indicator = RCFormat.Get_FixedWidthString(1, MasterCardTransaction_Indicator),       // RCStatic.MasterCardTransaction_Indicator.
                     Filler4 = RCFormat.Get_FixedWidthString(1, ""),
                     AutomatedFurlDispenser_AFD = RCFormat.Get_FixedWidthString(1, AutomatedFurlDispenser_AFD),            // RCStatic.Automated_Furl_Dispenser_AFD
                     PumpIdentifier = RCFormat.Get_FixedWidthString(4, PumpIdentifier), // PumpIdentifier
                     Filler5 = RCFormat.Get_FixedWidthString(1, "")
                 };
            }
            catch (Exception ex)
            {
                Log.Exception("GetSpecialConditionRecord() ", ex);
            }
            finally
            {
                //Log.Info("GetSpecialConditionRecord() ");
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }

        #endregion


        #region 4.2 XD01 Record  VISA - STAR
        public static string GetString(XD01Record record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|",
                record.RecordID,
                record.SequenceNo,
                record.InitialAuthAmount,
                record.AuthCurrencyCode,
                record.AuthResponseCode,
                record.CashBackAmount,
                record.AuthCharateristicIndicator,
                record.AVSResponse,
                record.AcknowledgmentTransactionID,
                record.AcknowledgmentValidationCode,
                record.CVV2ResultCode,
                record.Filler
              );
        }
        public static string GetXD01Record(int sequenceNo, int InitialAuthAmount, string AuthCurrencyCode, string AuthResponseCode, int CashBackAmount, string AuthCharateristicIndicator, string AVSResponse,
            int AcknowledgmentTransactionID, string AcknowledgmentValidationCode, string CVV2ResultCode)
        {
            XD01Record Record = new XD01Record();
            try
            {
                Record = new XD01Record()
                {
                    SequenceNo = RCFormat.Get_LeadingZeroString(6, sequenceNo),
                    // contains decimal how to format with leading 00 ? 
                    InitialAuthAmount = RCFormat.Get_LeadingZeroString(12, 0),

                    // US Curreny = 840
                    AuthCurrencyCode = RCFormat.Get_FixedWidthString(3, AuthCurrencyCode),
                    // response  code 
                    AuthResponseCode = RCFormat.Get_FixedWidthString(2, AuthResponseCode),
                    CashBackAmount = RCFormat.Get_LeadingZeroString(7, 0),
                    AuthCharateristicIndicator = RCFormat.Get_FixedWidthString(1, AuthCharateristicIndicator),
                    AVSResponse = RCFormat.Get_FixedWidthString(1, AVSResponse),
                    AcknowledgmentTransactionID = RCFormat.Get_LeadingZeroString(15, 0),
                    AcknowledgmentValidationCode = RCFormat.Get_FixedWidthString(4, AcknowledgmentValidationCode),
                    CVV2ResultCode = RCFormat.Get_FixedWidthString(1, CVV2ResultCode),
                    Filler = RCFormat.Get_FixedWidthString(24, "")
                };
            }
            catch (Exception ex)
            {
                Log.Exception("GetXD01Record() ", ex);
            }
            finally
            {
                //Log.Info("GetXD01Record() ");
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }

        #endregion

        #region 4.3 XD05 Record
        public static string GetString(XD05Record record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|",
                record.RecordID,
                record.SequenceNo,
                record.PurchaseIDFormat,
                record.NoShowIndicator,
                record.ExtraChargesIndicator,
                record.MarketSpecificDate,
                record.MarketSpecificAuthIndicator,
                record.VisaCardLevelIndicator,
                record.ServiceCode,
                record.VisaPOSConditionCode,
                record.ChipConditionCode,
                record.SpendQualifiedIndicator,
                record.WalletID,
                record.Filler
              );
        }
        public static string GetXD05Record(int sequenceNo, string PurchaseIDFormat, string NoShowIndicator, string ExtraChargesIndicator, DateTime MarketSpecificDate, string MarketSpecificAuthIndicator,
            string VisaCardLevelIndicator, string ServiceCode, string VisaPOSConditionCode, string ChipConditionCode, string SpendQualifiedIndicator, string WalletID)
        {
            XD05Record Record = new XD05Record();
            try
            {
                Record = new XD05Record()
                {
                    SequenceNo = RCFormat.Get_LeadingZeroString(6, sequenceNo),
                    PurchaseIDFormat = RCFormat.Get_FixedWidthString(1, PurchaseIDFormat),               // RCStatic.PurchaseIDFormat
                    NoShowIndicator = RCFormat.Get_FixedWidthString(1, NoShowIndicator),                // RCStatic.NoShow_Indicator
                    ExtraChargesIndicator = RCFormat.Get_FixedWidthString(6, ExtraChargesIndicator),     // RCStatic.ExtraCharges_Indicator
                    MarketSpecificDate = RCFormat.Get_Date_YYMMDD(MarketSpecificDate),
                    MarketSpecificAuthIndicator = RCFormat.Get_FixedWidthString(1, MarketSpecificAuthIndicator),    // RCStatic.MarketSpecificAuth_Indicator
                    VisaCardLevelIndicator = RCFormat.Get_FixedWidthString(2, VisaCardLevelIndicator),
                    ServiceCode = RCFormat.Get_FixedWidthString(3, ServiceCode),
                    VisaPOSConditionCode = RCFormat.Get_FixedWidthString(2, VisaPOSConditionCode),          // RCStatic.VisaPOSCondition_Code
                    ChipConditionCode = RCFormat.Get_FixedWidthString(1, ChipConditionCode),              // RCStatic.ChipCondition_Code
                    SpendQualifiedIndicator = RCFormat.Get_FixedWidthString(1, SpendQualifiedIndicator),        // RCStatic.SpendQualified_Indicator
                    WalletID = RCFormat.Get_FixedWidthString(3, WalletID),
                    Filler = RCFormat.Get_FixedWidthString(31, "")
                };
            }
            catch (Exception ex)
            {
                Log.Exception("GetXD05Record() ", ex);
            }
            finally
            {
                //Log.Info("GetXD05Record() ");
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }


        #endregion


        #endregion

        #region 5. Detailed Record
        public static string GetString(DetailedRecord record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|",
                record.RecordID,
                record.CardholderAccountNo,
                record.TransactionCode,
                record.TransactionAmount,
                record.TransactionDate,
                record.AuthorizationCode,
                record.AuthorizationDate,
                record.CardExpirationDate,
                record.ReferenceNo,
                record.SequenceNo,
                record.RPSIndicator,
                record.PrepaidCardIndicator,
                record.TransactionIdentifier,
                record.Filler,
                record.ValidationCode
              );
        }
        /// <summary>
        /// Detailed Record "D"
        /// </summary>
        /// <returns></returns>
        public static string GetDetailedRecord(int sequenceNo, string TransactionCode, int TransactionAmount, DateTime TransactionDate, string AuthorizationCode, DateTime AuthorizationDate, DateTime CardExpirationDate,
            string ReferenceNo, string RPSIndicator, string PrepaidCardIndicator, string TransactionIdentifier, string ValidationCode)
        {
            DetailedRecord Record = new DetailedRecord();
            try
            {
                Record = new DetailedRecord()
                {
                    CardholderAccountNo = RCFormat.Get_LeadingZeroString(16, 0),
                    TransactionCode = RCFormat.Get_FixedWidthString(1, TransactionCode),                                          // RCStatic.TransactionCode
                    TransactionAmount = RCFormat.Get_FixedWidthString(8, TransactionAmount.ToString()),
                    TransactionDate = RCFormat.Get_Date_MMDD(TransactionDate),
                    AuthorizationCode = RCFormat.Get_FixedWidthString(6, AuthorizationCode),
                    AuthorizationDate = RCFormat.Get_Date_MMDD(AuthorizationDate),
                    CardExpirationDate = RCFormat.Get_Date_MMYY(CardExpirationDate),

                    ReferenceNo = RCFormat.Get_FixedWidthString(8, ReferenceNo),                                    // Must Be numeric and not all zeros
                    SequenceNo = RCFormat.Get_LeadingZeroString(6, sequenceNo),
                    RPSIndicator = RCFormat.Get_FixedWidthString(1, RPSIndicator),                                  // RCStatic.RPS_Indicator
                    PrepaidCardIndicator = RCFormat.Get_FixedWidthString(1, PrepaidCardIndicator),                  // RCStatic.PrepaidCard_Indicator
                    TransactionIdentifier = RCFormat.Get_FixedWidthString(15, TransactionIdentifier),               // From Authorization response
                    Filler = RCFormat.Get_FixedWidthString(31, ""),
                    ValidationCode = RCFormat.Get_FixedWidthString(4, ValidationCode),                              // From Authorization response
                };
            }
            catch (Exception ex)
            {
                Log.Exception("GetDetailedRecord() ", ex);
            }
            finally
            {
                //Log.Info("GetDetailedRecord() ");
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }
        #endregion

        #region 6. Trailer Record
        public static string GetString(TRecord record)
        {
            return String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|",
                record.RecordID,
                record.TotalSalesDepositAmount,
                record.TotalCreditAmount,
                record.TotalCashAdvanceDepositAmount,
                record.TotalSalesDeposit_RequestAmount,
                record.TotalCashAdvanceDeposit_RequestAmount,
                record.SequenceNo,
                record.Filler
              );
        }
        /// <summary>
        /// Trailer Record "T" or "U"
        /// </summary>
        /// <returns></returns>
        public static string GetTrailerRecord(int sequenceNo, int SalesDeposit, int Credit, int CashAdvanceDeposit, int SalesDeposit_Request, int CashAdvanceDeposit_Request)
        {
            TRecord Record = new TRecord();
            try
            {
                Record = new TRecord()
                {
                    TotalSalesDepositAmount = RCFormat.Get_LeadingZeroString(12, SalesDeposit),
                    TotalCreditAmount = RCFormat.Get_LeadingZeroString(12, Credit),
                    TotalCashAdvanceDepositAmount = RCFormat.Get_LeadingZeroString(12, CashAdvanceDeposit),
                    TotalSalesDeposit_RequestAmount = RCFormat.Get_LeadingZeroString(12, SalesDeposit_Request),
                    TotalCashAdvanceDeposit_RequestAmount = RCFormat.Get_LeadingZeroString(12, CashAdvanceDeposit_Request),
                    SequenceNo = RCFormat.Get_LeadingZeroString(6, sequenceNo),
                    Filler = RCFormat.Get_FixedWidthString(13, "")
                };
            }
            catch (Exception ex)
            {
                Log.Exception("GetTrailerRecord() ", ex);
            }
            finally
            {
                //Log.Info("GetTrailerRecord() ");
                Log.Info(GetString(Record));
            }
            return GetString(Record);
        }
        #endregion
    }
}
