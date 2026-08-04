using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{

    public enum AppValidationErrorCode
    {
        /// <summary>
        /// default error code for AppValidationException
        /// </summary>
        
        GeneralError = 0,
        RequiredFieldError,
        BusinessEmailAddress,
        BusinessPhoneNumber,
        BusinessZip,
        BusinessStartDate,
        BusinessTaxID,
        BankPhone,
        RoutingNumber,
        AccountNumber,
        AverageMonthlyVMCVolume,
        TinfoAverageVMCTicket,
        TinfoHighestTicketAmount,
        ProcessTransactions,
        AcceptTraansactions,
        AmericanExpress,
        AmexStatementSeperate,
        AmericanExpressMID,
        Network,
        Website,
        BusinessWebsite,
        ProductsSold,
        Software,
        IsThirdParty,
        InternationalSales,
        ProductOwner,
        IsConsumers,
        ConsumersDeposit,
        IsFulfillment,
        IsVendorList,
        Vendors,
        Warranty,
        IsSeasonal,
        IsAgree,
        IsGuaranty,
    }

    /// <summary>
    /// inherits from AppException is a specialized exception when validation of an app fails for any
    /// reason, we'll throw this exception with a corresponding error code to define the reson of failure
    /// </summary>
    public class AppValidationException : AppException
    {
        public AppValidationException()
        {
        }

        public AppValidationException(string message)
            : base(message)
        {
        }


        public AppValidationException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public AppValidationException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
