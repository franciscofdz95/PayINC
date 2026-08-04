using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records
{
    public enum LocalTaxIncludedFlag
    {
        SalesTaxNotProvided = 0,
        LocalorSalesTaxAmount = 1,
        TaxExempt = 2,
    }

    public enum PurchaseIdentifierFormat : byte
    {
        NotUsed = 90, 
        Reserved1 = 48,
        DirectMarketing = 49,
        Reserved2 = 50,
        AutoRental = 51,
        Hotel = 52,
    }

    public enum TransactionCode
    {
        /// <summary>
        /// 54 Purchase (Online or Offline)
        /// </summary>
        Purchase = 1,

        /// <summary>
        /// 55 Cash Advance
        /// </summary>
        CashAdvance = 2,

        /// <summary>
        /// 56 Purchase/Card Not Present (Online or Offline)
        /// </summary>
        PurchaseCNP = 3,

        /// <summary>
        /// 57 Quasi-Cash
        /// </summary>
        QuasiCash = 4,

        /// <summary>
        /// 5B Bill Payment Transaction
        /// </summary>
        BillPayment = 5,

        /// <summary>
        /// 5G Account Funding Purchase (Online or Offline)
        /// </summary>
        AccountFundingPurchase = 6,

        /// <summary>
        /// 5H Account Funding Purchase/Card Not Present (Online or Offline)
        /// </summary>
        AccountFundingPurchaseCNP = 7,

        /// <summary>
        /// CR Credit/Return (Offline)
        /// </summary>
        CreditReturn = 8,
    }

//    SPACE Not a Mail/Telephone Order Transaction
//1 One Time Occurrence of a Mail/Telephone Order
//Transaction
//2 Recurring Mail/Telephone Order Transaction
//3 Installment Payment of a Mail/Telephone Order
//Transaction
//4 Unknown Classification
//5 Secure Electronic Commerce Transaction (3-D Secure) and
//Electronic Commerce Transaction (MasterCard Online
//Checkout Service)
    
    public enum EciIndicatorFormat : byte
    {
        NotMOTO = 32,
        OneTimeMOTO = 49,
        RecurringMOTO = 50,
        InstallmentMOTO = 51,
        Unknown = 52,
        SecureECommerce = 53,
    }

    //ODG41 - SQI values
    public enum SQI : byte
    {
        B = 66, //Base spend assessment threshold has been met.
        N = 78, //Spend qualification threshold has not been met.
        Q = 81, //Spend qualification threshold has been met.
        SPACE = 32,//Space Spend qualification does not apply.
    }

    /// <summary>
    /// cardholder identification code, see section 4.57, page 84-85
    /// </summary>
    public enum CardholderIDCode
    {
        //A Personal Identification Number - 23-character static key
        //(non-USA)
        //B PIN at Automated Dispensing Machine - 32-character static key
        //C Self-Service Limited Amount Terminal (No ID method
        //available)
        //D Self-Service Terminal (No ID method available)
        //E Customer Activated Automated Fuel Dispenser (No ID method
        //available)
        //F PIN Authentication by ICC (Offline PIN authentication for
        //debit and credit chip card transactions)
        //If F is sent then Cardholder Identification Data does not need
        //to be sent in the transaction
        //G Clear Text PIN
        //J PIN at Automated Dispensing Machine 32-character DUK/PT
        //K Personal Identification Number 32-character DUK/PT (Online
        //PIN authentication for debit and credit transactions)
        //M Card Present: Unable to read Mag stripe, sending Address
        //Verification Data
        //N Card Not Present: Includes e-Commerce and Full Address
        //Verification Data
        //P No CVM Required (only valid on EMV contact and EMV mode
        //contactless transactions)
        //R Reserved internal use only
        //S Personal Identification Number - 32-character static key
        //T Reserved internal use only
        //Z Cardholder Signature - Terminal has a PIN pad
        //@ Cardholder Signature - No PIN pad available
        //1-8 Reserved internal use only
        //0,9, H, I, L, O, Q, U-Y Reserved for future use

        /// <summary>
        /// M Card Present: Unable to read Mag stripe, sending Address Verification Data
        /// </summary>
        CardPresent = 77,

        /// <summary>
        /// N Card Not Present: Includes e-Commerce and Full Address Verification Data
        /// </summary>
        CardNotPresent = 78,

        /// <summary>
        /// @ Cardholder Signature - No PIN pad available
        /// </summary>
        CardHolderSignature = 64,

        /// <summary>
        /// Z Cardholder Signature - Terminal has a PIN pad
        /// </summary>
        TerminalCardHolderSignature = 90,
    }

    /// <summary>
    /// Account data source code, see section 4.1, Page 67
    /// </summary>
    public enum AccountDataSourceCode
    {
        //A Bar code/Payment code read
        //D Full magnetic stripe read and transmit, Track two
        //G Chip Card Read Data (CCPS)
        //H Full magnetic stripe read and transmit, Track one
        //P Manually keyed, Chip Card read capable terminal
        //Q Proximity payment device using track data rules (transmit
        //only Track two to Sierra)
        //R Proximity payment device using EMV-Chip data rules
        //S Full magnetic stripe read (Track two only), Chip Card capable
        //terminal
        //T Manually keyed, Track two capable
        //X Manually keyed, Track one capable
        //@ Manually keyed, terminal has no card reading capability
        //E-F, I-O Reserved for Asia/Pacific Region
        //W Chip Card transaction processed as magnetic stripe due to the
        //terminal application not having any EMV applications in
        //common with the chip card.
        //Z Chip Card transaction processed as magnetic stripe from a
        //chip capable terminal, due to card or terminal failure
        //U-V, Y, 1-9 Reserved for future use

        /// <summary>
        /// D Full magnetic stripe read and transmit, Track two
        /// </summary>
        TrackTwoRead = 68,

        /// <summary>
        /// H Full magnetic stripe read and transmit, Track one
        /// </summary>
        TrackOneRead = 72,

        /// <summary>
        /// T Manually keyed, Track two capable
        /// </summary>
        ManualKeyTrack2Capable = 84,

        /// <summary>
        /// X Manually keyed, Track one capable
        /// </summary>
        ManualKeyTrack1Capable = 88,

        /// <summary>
        /// @ Manually keyed, terminal has no card reading capability
        /// </summary>
        ManualKeyNoReadCapability = 64,
    }


}
