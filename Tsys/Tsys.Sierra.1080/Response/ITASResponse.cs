using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Response
{
    public interface ITASResponse
    {
        ReturnedACI ReturnedACI
        {
            get;
        }

        AuthSourceCode AuthorizationSourceCode
        {
            get;
        }

        string TransactionSequenceNumber
        {
            get;
        }

        string ResponseCode
        {
            get;
        }

        string ApprovalCode
        {
            get;
        }

        //MMDDYYHHMMSS
        string TransactionDateTime
        {
            get;
        }

        string AuthorizationResponseText
        {
            get;
        }

        AVSResultCode AVSResultCode
        {
            get;
        }

        string RetrievalReferenceNumber
        {
            get;
        }

        string MarketSpecificDataIdentifier
        {
            get;
        }

        string TransactionIdentifier
        {
            get;
        }

        string ValidationCode
        {
            get;
        }

        RequestedACI RequestedACI
        {
            get;
            set;
        }

        CardholderIDCode CardHolderIDCode
        {
            get;
            set;
        }

        AccountDataSourceCode AccountDataSource
        {
            get;
            set;
        }

        string CardNumber
        {
            get;
            set;
        }

        TransactionCode TransCode
        {
            get;
            set;
        }

        decimal AuthorizedAmount
        {
            get;
            set;
        }

        bool IsRecurring
        {
            get;
            set;
        }

        bool IsInstallment
        {
            get;
            set;
        }

        //L2 L3
        bool IsCommercialCard
        {
            get;
            set;
        }

        CardType CardType
        {
            get;
            set;
        }

        string CardProductCode
        {
            get;
            set;
        }

        int MultipleClearingSequenceCount
        {
            get;
            set;
        }

        int MultipleClearingSequenceNumber
        {
            get;
            set;
        }
    }
}
