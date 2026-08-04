using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tsys.Sierra1081.Interfaces;

namespace Tsys.Sierra1081.Classes
{
    public class TASResponse : ITASResponse, ITASG3Response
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

        public string TransactionDate
        {
            get;
            set;
        }

        public string LocalTransactionTime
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
    }
}
