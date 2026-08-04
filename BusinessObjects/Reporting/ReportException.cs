using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reporting
{
    [Serializable]
    public class ReportException : System.Exception
    {
        public eReportErrorList eMyReportError;

        public string myErrorString;

        public ReportException(eReportErrorList err, string message)
            : base(message)
        {
            this.eMyReportError = err;

            this.myErrorString = message;
        }

        public override string ToString()
        {
            return string.Format("{0}: {1}", eMyReportError.ToString(), myErrorString);
        }
    }
}
