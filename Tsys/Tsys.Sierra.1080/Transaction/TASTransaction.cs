using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Transaction
{
    public class TASTransaction : ITASTransaction
    {
        public TASTransaction()
        {

        }

        public CardType CardType
        {
            get;
            set;
        }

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

        public ReturnedACI ReturnedACI
        {
            get;
            set;
        }

        public bool IsInstallment
        {
            get;
            set;
        }

        public int EntryMode { get; set; }

        string CAVVResponseCode
        {
            get;
            set;
        }

    }
}
