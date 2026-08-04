using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Records;

namespace Tsys.Sierra1081.Classes
{
   
    public class TASTransaction 
    {
        
        public bool L2L3Qualified
        {
            get;
            set;
        }

        //constructor
        public TASTransaction()
        {

        }

        public string ValidationCode
        {
            get;
            set;
        }

        public string AuthCharID
        {
            get;
            set;
        }
        
        public string TransTypeName
        {
            get;
            set;
        }

        public string CardNumber
        {
            get;
            set;
        }
        
        public CardType CardType
        {
            get;
            set;
        }

        public string TrackData2
        {
            get;
            set;
        }

        public int EntryMode
        {
            get;
            set;
        }
        
        public TASResponse TransactionResponse
        {
            get;
            set;
        }

        public string Currency
        {
            get;
            set;
        }

        public string AuthCode
        {
            get;
            set;
        }

        public string ResponseCode
        {
            get;
            set;
        }

        public string ShipToCountryCode
        {
            get;
            set;
        }

        public string ShipToPostalCode
        {
            get;
            set;
        }

        public string ShipFromPostalCode
        {
            get;
            set;
        }

        public string XID
        {
            get;
            set;
        }

        public string CAVV
        {
            get;
            set;
        }

        public int LineItemCount
        {
            get;
            set;
        }
                
        public string Table14Response
        {
            get;
            set;
        }

        public string MerchantData
        {
            get;
            set;
        }

        /// <summary>
        /// used to flag a credit card charge as a recurring transaction so that we can send
        /// the correct recurring/rebill flags to Tsys.
        /// </summary>
        public bool IsRecurring
        {
            get;
            set;
        }


        /// <summary>
        /// used to generate the detail record
        /// </summary>
        //public void ToDetailRecord()
        //{

        //    DetailRecord detail = new DetailRecord(this.TransCode, L2L3Qualified);

        //    string tid = this.TransID.ToString();
        //    tid = tid.Substring(tid.Length - 4, 4);

        //    string[] merchantData = this.MerchantData.ToString().Split('|');
        //    string mmddyy = merchantData[1].Substring(0, 6);
        //    string hhmmss = merchantData[1].Substring(6, 6);

        //    int entrymode = this.EntryMode;

        //    DateTime authDate = new DateTime(Int32.Parse("20" + mmddyy.Substring(4, 2)), Int32.Parse(mmddyy.Substring(0, 2)), Int32.Parse(mmddyy.Substring(2, 2)), Int32.Parse(hhmmss.Substring(0, 2)), Int32.Parse(hhmmss.Substring(2, 2)), Int32.Parse(hhmmss.Substring(4, 2)));

        //    detail.DR_09RequestedACI = "Y";

        //    if (trtype == SettlementTransactionCode.Purchase)
        //    {
        //        if (entrymode == Constants.ENTRYMODE_MANUAL)                                                  // keyed (300)
        //        {
        //            detail.DR_06CardholderIdentificationCode = "M";                                          // (SAME AS AUTHORIZATION) Cardholder ID Code = Card Present: Includes e-Commerce and Full Address Verification Data
        //            detail.DR_07AccountDataSourceCode = "T";                                                 // (SAME AS AUTHORIZATION) Account Data Source = Manually Keyed                                                                    
        //        }
        //        else                                                                                          // swiped (301)
        //        {
        //            detail.DR_06CardholderIdentificationCode = "@";                                          // (SAME AS AUTHORIZATION) Cardholder ID Code = Card Present: Cardholder Signature - No PIN pad available
        //            detail.DR_07AccountDataSourceCode = "D";                                                 // (SAME AS AUTHORIZATION) Account Data Source = Swiped 
        //        }
        //    }
        //    else if (trtype == SettlementTransactionCode.PurchaseCNP)
        //    {
        //        detail.DR_06CardholderIdentificationCode = "N";                                              // (SAME AS AUTHORIZATION) Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
        //        detail.DR_07AccountDataSourceCode = "T";                                                     // (SAME AS AUTHORIZATION) Account Data Source = Manually Keyed 

        //        if (this.RecurID > 0)
        //        {
        //            detail.DR_09RequestedACI = "R";
        //        }
        //    }

        //    detail.DR_08CardholderAccountNumber = this.CardNumber.ToString();
        //    detail.DR_10ReturnedACI = this.AuthCharID.ToString();                                           // ***field 03 Returned ACI                     (4.115): Transactions..AuthCharID (required for settlement)

        //    detail.DR_11AuthorizationSourceCode = merchantData[0];                                           // ***field 06 Authorization Source Code        (4.26) : Transactions..MerchantData (required for settlement)

        //    if (trtype == SettlementTransactionCode.CreditReturn)
        //        detail.DR_11AuthorizationSourceCode = "9";                                                   // ***field 06 Authorization Source Code        (4.26) : Transactions..MerchantData (required for settlement)

        //    detail.DR_12TransactionSequenceNumber = tid;
        //    detail.DR_13ResponseCode = this.ResponseCode;                                                   // ***field 08 Response Code                    (4.113): Transactions..ResponseCode (required for settlement)
        //    detail.DR_14ApprovalCode = this.AuthCode.ToString();                                            // ***field 09 Approval Code                    (4.21) : Transactions..AuthCode (required for settlement)
        //    detail.DR_15LocalTransactionDate = authDate;
        //    detail.DR_16LocalTransactionTime = authDate;
        //    detail.DR_17AVSResultCode = this.ResponseAVSCode.ToString();                                    // ***field 13 AVS Result Code                  (4.10) : Transactions..ResponseAVSCode (required for settlement)
        //    detail.DR_18TransactionIdentifier = this.Table14Response;                                       // ***field 16 Transaction Identifier           (4.144): Transactions..Table14Response (required for settlement) If “MAV” is in positions 5-7 of this field, the transaction should not be submitted for capture.
        //    detail.DR_19ValidationCode = this.ValidationCode.ToString();                                    // ***field 18 Validation Code                  (4.150): Transactions..ValidationCode (required for settlement)
        //    detail.DR_20VoidIndicator = " ";                                                                 // DEFAULT IS SPACE
        //    detail.DR_21TransactionStatusCode = "00";
        //    detail.DR_22ReimbursementAttribute = "0";                                                        // DEFAULT IS 0

        //    detail.DR_23SettlementAmount = (adhoctrans == null) ? Decimal.Parse(this.Amount.ToString())
        //                                                      : Decimal.Parse(adhoctrans.Amount.ToString());  // Settle the amount on the current transaction

        //    detail.DR_24AuthorizedAmount = Decimal.Parse(this.Amount.ToString());
        //    // END OF BASE DATA GROUP


        //    // START OPTIONAL DATA GROUPS
        //    //ODG23 - Automatically generated by the Detail record class
        //    //Group Map Extension (Group 25 - 48) Reserved

        //    switch (cardtype)
        //    {
        //        case CardType.CT_306_VISA_04_16:

        //            //ODG38 - Visa Miscellaneous Fields
        //            //If the transaction being settled was authorized online, this field must contain the value returned in the authorization response.
        //            //Group III Versions 034 in the Auth Reponse is added to this ODG
        //            //If the transaction is a credit or was otherwise processed offline, this field should be defaulted to two spaces.
        //            string cavvResponse = (trans != null) ? this.ResponseCAVVMsg.ToString() : "  ";
        //            detail.SetOptionalDataGroup(new ODG38("001", cavvResponse));

        //            if (trtype == SettlementTransactionCode.CreditReturn)
        //                detail.SetOptionalDataGroup(new ODG38("001", "  "));

        //            break;
        //    }

        //    //ODG32 - Build POS DATA for Settlement transactions
        //    //The values sent for G3V027 of the Auth transaction should match the values of ODG32 of the settlement transaction
        //    if (entrymode == Constants.ENTRYMODE_SWIPE)
        //    {
        //        detail.SetOptionalDataGroup(new ODG32()
        //        {
        //            CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //            CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //            CardCaptureCapability = CardCaptureCapability.NoCapture,
        //            TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //            CardHolderPresentData = CardHolderPresentData.Present,
        //            CardPresentData = CardPresentData.Present,
        //            CardDataInputMode = CardDataInputMode.MagStripe,
        //            CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //            CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //            CardDataOutputCapability = CardDataOutputCapability.None,
        //            TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //            PinCaptureCapability = PINCaptureCapability.NoPIN
        //        });

        //    }
        //    else
        //    {
        //        bool isCardPresent = (trtype == SettlementTransactionCode.Purchase);

        //        detail.SetOptionalDataGroup(new ODG32()
        //        {
        //            CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //            CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //            CardCaptureCapability = CardCaptureCapability.NoCapture,
        //            TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //            CardHolderPresentData = isCardPresent ? CardHolderPresentData.Present : CardHolderPresentData.NotPresent,
        //            CardPresentData = isCardPresent ? CardPresentData.Present : CardPresentData.NotPresent,
        //            CardDataInputMode = CardDataInputMode.KeyEntered,
        //            CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //            CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //            CardDataOutputCapability = CardDataOutputCapability.None,
        //            TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //            PinCaptureCapability = PINCaptureCapability.NoPIN
        //        });

        //    }

        //    //Check if they are L2 L3 Transactions and fill in the details required.
        //    if (isL2L3)
        //    {

        //        LocalTaxIncludedFlag taxflag = (LocalTaxIncludedFlag)Util.if_i(this.TaxIndicator, 0);

        //        string purchaseorderorrefnumber = string.IsNullOrWhiteSpace(this.ReferenceNumber) ? this.PurchaseCode.ToString() : this.ReferenceNumber;

        //        //ODG25 - Commercial Card / Level II (Non-T&E and Fleet Non-fuel)
        //        //Send ODG22 only if it is L2 or Send ODG 25 when it is L3
        //        detail.SetOptionalDataGroup(new ODG25()
        //        {
        //            TotalAuthAmt = this.Amount,
        //            PurchaseIdFormatCode = PurchaseIdentifierFormat.DirectMarketing,
        //            PurchaseIdentifier = purchaseorderorrefnumber,
        //            TaxFlag = taxflag,
        //            LocalTaxAmt = Convert.ToDecimal(this.TaxAmount),
        //            NationalTaxIncluded = false,
        //            NationalTaxAmt = 0.00m,
        //            PurchaseOrderNo = purchaseorderorrefnumber
        //        });


        //        switch (cardtype)
        //        {

        //            //ODG26 - Visa Card Enhanced Data (Non-T&E and Fleet Non-fuel)
        //            case CardType.CT_306_VISA_04_16:

        //                detail.SetOptionalDataGroup(new ODG26()
        //                {
        //                    LineItemCount = this.LineItemCount,
        //                    MerchantVATRegNo = string.Empty,
        //                    CustomerVATRegNo = string.Empty,
        //                    SummaryCommodityCode = "1234",
        //                    DestinationZipCode = this.ShipToPostalCode,
        //                    ShipFromZipCode = this.ShipFromPostalCode,
        //                    DestinationCountryCode = "840",
        //                    ReferenceNumber = this.ReferenceNumber,
        //                    OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                    DiscountAmt = Util.if_dec(this.DiscountAmount, 0.0m),
        //                    DutyAmt = Util.if_dec(this.DutyAmount, 0.0m),
        //                    FreightAmt = Util.if_dec(this.FreightAmount, 0.0m),
        //                    TaxAmt = Util.if_dec(this.TaxAmount, 0.0m),
        //                    TaxRate = 0.0m
        //                });

        //                break;

        //            //ODG27 - MasterCard Enhanced Data (Non-T&E and Fleet Non-fuel)
        //            case CardType.CT_305_MasterCard_05_16:
        //            case CardType.CT_305_MasterCard_36_16:

        //                detail.SetOptionalDataGroup(new ODG27()
        //                {
        //                    LineItemCount = this.LineItemCount,
        //                    DestinationZipCode = this.ShipToPostalCode,
        //                    ShipFromZipCode = this.ShipFromPostalCode,
        //                    DestinationCountryCode = "840",
        //                    DutyAmt = Util.if_dec(this.DutyAmount, 0.0m),
        //                    FreightAmt = Util.if_dec(this.FreightAmount, 0.0m),
        //                    AlternateTaxAmt = Util.if_dec(this.AlternateTaxAmount, 0.0m),
        //                    AlternateTaxIndicator = Util.if_dec(this.AlternateTaxAmount, 0.0m) > 0 ? true : false
        //                });

        //                break;

        //        }

        //        List<TransactionItem> TransactionItems = DataAccess.DataCreditCardTransactionDao.GetTransactionItemslist(Convert.ToInt64(tid));

        //        if (TransactionItems != null && TransactionItems.Count > 0)
        //        {
        //            foreach (TransactionItem lineitem in TransactionItems)
        //            {
        //                BatchTransmission1052.transmissionRecordCounter++;
        //                detail.Level3LineItems.Add(BuildLevel3LineItem(cardtype, lineitem));
        //            }
        //        }
        //    }
        //    else
        //    {
        //        //ODG22 - U.S. Only Non-T&E Commercial Card Level II (Visa and MasterCard)
        //        //Build your ODG22 here. if there is a scenario where we need to send only L2 transactions then we need this ODG
        //        //detail.SetOptionalDataGroup(new ODG22(0.00m, "0", string.Empty));

        //        //ODG41 - Detail Extension
        //        //1 Detail Extension – Tag SQI is required on all Visa transactions.
        //        //Tag PON is required on all Mastercard Level 2 Transactions
        //        ODG41 odg41 = new ODG41();
        //        switch (cardtype)
        //        {
        //            case CardType.CT_306_VISA_04_16:

        //                //Build ODG41 for all Visa transactions non L3 transctions
        //                //SQI - Spend qualified indicator
        //                //For High Value card transactions, this value indicates whether or not the spend qualification threshold has been met.

        //                odg41.SetOptionalDataGroup41(new ODG41Tags("SQI", Convert.ToString((char)SQI.SPACE.GetHashCode()), 1, typeof(string), false), 0);
        //                detail.SetOptionalDataGroup(odg41);

        //                break;

        //            case CardType.CT_305_MasterCard_05_16:
        //            case CardType.CT_305_MasterCard_36_16:

        //                //build ODG41 for Mastercard L2/L3 transactions                       

        //                odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string), false), 0);
        //                odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal), true), 1);
        //                odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string), false), 2);

        //                detail.SetOptionalDataGroup(odg41);


        //                break;

        //            case CardType.CT_307_AMEX_03_15:

        //                //Build ODG21 and ODG39 for L2 transactions

        //                break;

        //        }

        //    }

        //    return detail;

        //}

        public TransactionCode TransCode
        {
            get;
            set;
        }

        public long TransID
        {
            get;
            set;
        }

        public decimal Amount
        {
            get;
            set;
        }

        public decimal ReturnAmount
        {
            get;
            set;
        }

        public string CurrencyCode
        {
            get;
            set;
        }

        public string BillingAddress
        {
            get;
            set;
        }

        public string BillingPostalCode
        {
            get;
            set;
        }

        public string Track1Data
        {
            get;
            set;
        }

        public string Track2Data
        {
            get;
            set;
        }

        public string CardExpMMYY
        {
            get;
            set;
        }

        public string CVV
        {
            get;
            set;
        }

        public bool IsCommercialCard
        {
            get;
            set;
        }

        public string TransactionIdentifier
        {
            get;
            set;
        }

        public DateTime OriginalTransDate
        {
            get;
            set;
        }

        public string RetrievalReferenceNumber
        {
            get;
            set;
        }


        public ReturnedACI ReturnedACI
        {
            get;
            set;
        }
    }

}
