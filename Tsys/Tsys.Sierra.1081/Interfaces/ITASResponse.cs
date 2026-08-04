using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tsys.Sierra1081.Interfaces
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

        //MMDDYY
        string TransactionDate
        {
            get;
        }

        //HHMMSS
        string LocalTransactionTime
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
    }

    public interface ITASG3Response
    {
        //G3V07 Response
        CVV2ResponseCode CVV2ResponseCode
        {
            get;
        }

        //G3V22 Response - Additional Amounts
        string SettledAmount
        {
            get;
        }

        //G3V34 Response - 
        string CardProductCode
        {
            get;
        }
    }
}
