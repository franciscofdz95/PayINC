using Paysafe.RapidConnect.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth.Transaction
{
    public class UMFTransaction: IUMFTransaction
    {
        public UMFTransaction()
        {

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

        public string CardNumber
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

        public string AuthCode
        {
            get;
            set;
        }

        public DateTime TransDateTime
        {
            get;
            set;
        }

        public DateTime OriginalLocalDate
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

        public bool IsRecurring
        {
            get;
            set;
        }

        public bool IsInstallment
        {
            get;
            set;
        }

        public TxnTypeType UMFTransactionType
        {
            get;
            set;
        }
        
        public DateTime LocalDateTime
        {
            get;
            set;
        }


        public CardTypeType CardType
        {
            get;
            set;
        }


        public FndSrcType UMFFundingSourceType
        {
            get;
            set;
        }


        public string VisaGrpTransIdentifier
        {
            get;
            set;
        }

        public PymtTypeType PaymentType
        {
            get;
            set;
        }

        public long OrigTransID
        { 
            get; 
            set; 
        }

        public TransactionType TransTypeID
        {
            get;
            set;
        }

        public string OrigSTAN
        {
            get;
            set;
        }

        public string RespCode
        {
            get;
            set;
        }

        public string ACIType
        {
            get;
            set;
        }

        public string ReferenceNumber 
        { 
            get; 
            set; 
        }

        public string AVSResultCode
        {
            get;
            set;
        }

        public string DiscNRID
        { 
            get; 
            set; 
        }

        /// <summary>
        /// Will be used for visa and amex transid tag 
        /// </summary>
        public string CardTransID
        {
            get;
            set; 
        }

        /// <summary>
        /// used for MC,Disc and Amex
        /// </summary>
        public string POSData
        {
            get;
            set;
        }

        /// <summary>
        /// used by MC
        /// </summary>
        public string BankNetData
        {
            get;
            set;
        }

        public string NetworkAccessInd
        {
            get;
            set;
        }


        public string DiscRespCode { get; set; }

        public string DiscProcCode { get; set; }

        public string DiscTransQualifier { get; set; }

        public string DiscPOSEntry { get; set; }

        public bool AVSEnabled
        {
            get;
            set;
        }


        public string FirstName
        {
            get;
            set;
        }

        public string LastName
        {
            get;
            set;
        }

        public string EmailAddress
        {
            get;
            set;
        }


        public string PLPayeePhoneNumber
        {
            get;
            set;
        }

        public string PLPayeeAccountNumber
        {
            get;
            set;
        }

        public string PLPayeeID
        {
            get;
            set;
        }


    }
}
