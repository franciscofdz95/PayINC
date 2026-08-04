using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Campaigns
{
    /// <summary>
    /// defines general campaign errors. throw this exception any time there's an error related
    /// to the campaign business logic, DAO or service. defines new error codes as we encounter
    /// new unaccounted for errors so that we can build unit tests for these errors
    /// </summary>
    public class CampaignException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

        #region constructors

        public CampaignException()
        {
        }

        public CampaignException(string message)
            : base(message)
        {
        }


        public CampaignException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public CampaignException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

        #endregion
    }
}
