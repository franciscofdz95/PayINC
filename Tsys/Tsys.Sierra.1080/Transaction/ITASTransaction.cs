using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Transaction
{
    public interface ITASTransaction
    {
        TransactionCode TransCode
        {
            get;
        }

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

        ReturnedACI ReturnedACI
        {
            get;
        }

        bool IsInstallment
        {
            get;
        }

        CardType CardType
        {
            get;
        }
    }
}
