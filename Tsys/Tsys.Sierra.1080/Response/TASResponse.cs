using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Response
{
    public class TASResponse : ITASResponse,ITASG3Response
    {
        public ReturnedACI ReturnedACI
        {
            get;
            set;
        }

        public AuthSourceCode AuthorizationSourceCode
        {
            get;
            set;
        }

        public string TransactionSequenceNumber
        {
            get;
            set;
        }

        public string ResponseCode
        {
            get;
            set;
        }

        public string ApprovalCode
        {
            get;
            set;
        }

        public string TransactionDateTime
        {
            get;
            set;
        }


        public string AuthorizationResponseText
        {
            get;
            set;
        }

        public AVSResultCode AVSResultCode
        {
            get;
            set;
        }

        public string RetrievalReferenceNumber
        {
            get;
            set;
        }

        public string MarketSpecificDataIdentifier
        {
            get;
            set;
        }

        public string TransactionIdentifier
        {
            get;
            set;
        }

        public string ValidationCode
        {
            get;
            set;
        }

        public CVV2ResponseCode CVV2ResponseCode
        {
            get;
            set;
        }

        public string SettledAmount
        {
            get;
            set;
        }

        public string CardProductCode
        {
            get;
            set;
        }


        //Values used from Request Object
        public RequestedACI RequestedACI
        {
            get;
            set;
        }

        public CardholderIDCode CardHolderIDCode
        {
            get;
            set;
        }

        public AccountDataSourceCode AccountDataSource
        {
            get;
            set;
        }

        public string CardNumber
        {
            get;
            set;
        }

        public TransactionCode TransCode
        {
            get;
            set;
        }

        public decimal AuthorizedAmount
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

        //L2 L3
        public bool IsCommercialCard
        {
            get;
            set;
        }

        public CardType CardType
        {
            get;
            set;
        }


        public int MultipleClearingSequenceCount
        {
            get;
            set;
        }

        public int MultipleClearingSequenceNumber
        {
            get;
            set;
        }
    }
}
