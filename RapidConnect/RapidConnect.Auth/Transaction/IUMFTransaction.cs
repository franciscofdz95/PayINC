using Paysafe.RapidConnect.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth.Transaction
{
    public enum TransactionType
    {
        Authorization = 1,

        Void = 2,
        
    }

    public interface IUMFTransaction
    {
        long TransID
        {
            get;
        }

        decimal Amount
        {
            get;
        }

        decimal ReturnAmount
        {
            get;
        }

        string CurrencyCode
        {
            get;
        }

        string BillingAddress
        {
            get;
        }

        string BillingPostalCode
        {
            get;
        }

        string Track1Data
        {
            get;
        }

        string Track2Data
        {
            get;
        }

        string CardNumber
        {
            get;
        }

        string CardExpMMYY
        {
            get;
        }

        string CVV
        {
            get;
        }

        bool IsCommercialCard
        {
            get;
        }

        string TransactionIdentifier
        {
            get;
        }

        string AuthCode
        {
            get;
        }

        DateTime TransDateTime
        {
            get;
        }

        DateTime OriginalLocalDate
        {
            get;
        }

        DateTime OriginalTransDate
        {
            get;
        }

        string RetrievalReferenceNumber
        {
            get;
        }

        bool IsRecurring
        {
            get;
        }
       
        bool IsInstallment
        {
            get;
        }

        TxnTypeType UMFTransactionType
        {
            get;
        }

        DateTime LocalDateTime
        {
            get;
        }

        CardTypeType CardType
        {
            get;
        }

        FndSrcType UMFFundingSourceType
        {
            get;
        }

        //This is required for voids or reversal.
        //Get from response
        string VisaGrpTransIdentifier
        {
            get;
        }

        PymtTypeType PaymentType
        {
            get;
        }

        long OrigTransID
        {
            get;
        }

        TransactionType TransTypeID
        {
            get;
        }

        string OrigSTAN { get; }

        string RespCode { get; }

        string ACIType { get; }

        string ReferenceNumber { get; }

        string AVSResultCode { get; }

        string DiscNRID { get; }

        /// <summary>
        /// Will be used for visa and amex transid tag 
        /// </summary>
        string CardTransID
        {
            get;
        }

        /// <summary>
        /// used for MC,Disc and Amex
        /// </summary>
        string POSData
        {
            get;
        }

        /// <summary>
        /// used by MC
        /// </summary>
        string BankNetData
        {
            get;
        }

        string NetworkAccessInd
        {
            get;
        }

        string DiscRespCode { get; }

        string DiscProcCode { get; }

        string DiscTransQualifier { get; }

        string DiscPOSEntry { get; }

        Boolean AVSEnabled
        {
            get;
        }

        string FirstName
        {
            get;
        }

        string LastName
        {
            get;
        }

        string EmailAddress
        {
            get;
        }

        string PLPayeePhoneNumber
        {
            get;
        }

        string PLPayeeAccountNumber
        {
            get;
        }

        string PLPayeeID
        {
            get;
        }

    }
}
