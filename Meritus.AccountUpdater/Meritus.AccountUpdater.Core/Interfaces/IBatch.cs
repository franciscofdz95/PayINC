using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AccountUpdater
{
    public enum BatchStatus
    {
        NotInitialized = 0,

        Open = 1,

        SentRequest = 2,

        WaitingResponse = 3,

        ProcessingResponse = 4,

        Closed = 5,

        ClosedWithErrors = 6,
    }

    public interface IBatch
    {
        int BatchID
        {
            get;
        }

        int FileTraceNumber
        {
            get;
        }

        BatchStatus Status
        {
            get;
        }

        string ToRequestString();
    }
}
