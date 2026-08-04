using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Fees
{

    /// <summary>
    /// Fee validation error defines the different types of validation errors that can
    /// occur whil validating a app fees and fee templates. we use these codes to identify
    /// the types of validation errors and for unit testing
    /// </summary>
    public enum FeeValidationError
    {
        Chargeback = 11500,
        ElectronicAVS = 11501,
        RetrievalRequest = 11502,
        MonthlyMin = 11503,
        Application = 11504,
        AVSVoiceAuth = 11505,
        Annual = 11506,
        ACHBatch = 11507,
        ReturnItem = 11508,
        PCI = 11509,
        VoiceAuth = 11510,
        VRUARU = 11511,
        MerchantClub = 11512,
        TierQual = 11513,
        TierMidQual = 11514,
        TierCheckCard = 11515,
        TierNonQual = 11516,
        TierTrans = 11517,
        TierCheckCardTrans = 11518,
        InterchangeTrans = 11519,
        ERRDiscount = 11520,
        ERRCheckCard = 11521,
        ERRTrans = 11522,
        ERRNonQual = 11523,
        ERRCheckCardTrans = 11524,
        ACHTrans = 11525,
        ACHMonthlyMin = 11526,
        ACHDiscount = 11527,
        ACHReturn = 11528,
        ACHOverDraft = 11529,
        ACHStatement = 11530,
        GatewayTrans = 11531,
        GatewayMonthly = 11532,
        GatewaySetup = 11533,
        WirelessTrans = 11534,
        WirelessMonthly = 11535,
        WirelessSetup = 11536,
        DebitAuthorization = 11537,
        DebitDiscount = 11538,
        DebitMonthly = 11539,
        DebitNetwork = 11540,
        InterchangePlus = 11541,
        InterchangeVisa = 11542,
        InterchangeMC = 11543,
        InterchangeDisc = 11544,
        UnassignedPartner = 11545,
        FeeTemplateName = 11546,
    }


    /// <summary>
    /// defines a general fee exception. throw this exception any time there's an error related
    /// to the fee business logic, DAO or service. defines new error codes as we encounter
    /// new unaccounted for errors so that we can build unit tests for these errors
    /// </summary>
    public class FeeException : Exception
    {
        //Error code decriptions
        //11000 = Cannot override Application ID property
        //11001 = SQL Exception thrown when performing CRUD on application fee
        //11002 = Failed to save application fee
        //11003 = Failed to retrieve application fee
        //11004 = Fee Validation error, fee values cannot be negative number

        protected int _ErrorCode = 0;
        protected List<IValidationError> _Errors = new List<IValidationError>();

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

        public IEnumerable<IValidationError> Errors
        {
            get
            {
                return this._Errors;
            }
        }

        public FeeException()
        {
        }

        public FeeException(string message)
            : base(message)
        {
        }


        public FeeException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public FeeException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

        public FeeException(string message, int errorCode, List<IValidationError> errors)
            : base(message)
        {
            this._ErrorCode = errorCode;
            this._Errors = errors;
        }
    }
}
