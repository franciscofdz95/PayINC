using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{

    public enum AppValidationErrorCode
    {
        /// <summary>
        /// default error code for AppValidationException
        /// </summary>

        GeneralError = 0,
        BusinessEmailAddress = 10000,
        BusinessPhoneNumber = 10001,
        BusinessZip = 10002,
        BusinessStartDate = 10003,
        BusinessTaxID = 10004,
        BankPhone = 10005,
        RoutingNumber = 10006,
        AccountNumber = 10007,
        AverageMonthlyVMCVolume = 10008,
        TinfoAverageVMCTicket = 10010,
        TinfoHighestTicketAmount = 10011,
        ProcessTransactions = 10012,
        AcceptTransactions = 10013,
        AmericanExpress = 10014,
        AmexStatementSeperate = 10015,
        AmericanExpressMID = 10016,
        Network = 10017,
        Website = 10018,
        BusinessWebsite = 10019,
        ProductsSold = 10020,
        Software = 10021,
        IsThirdParty = 10022,
        InternationalSales = 10023,
        ProductOwner = 10024,
        IsConsumers = 10025,
        ConsumersDeposit = 10026,
        IsFulfillment = 10027,
        IsVendorList = 10028,
        Vendors = 10029,
        Warranty = 10030,
        IsSeasonal = 10031,
        IsAgree = 10032,
        IsGuaranty = 10033,
        BusinessDBA = 10034,
        InvalidBusinessPhone = 10035,
        OwnershipType = 10036,
        BusinessLegalName = 10037,
        BusinessAddress = 10038,
        BusinessCity = 10039,
        BusinessState = 10040,
        MailingAddress = 10041,
        MailingCity = 10042,
        MailingState = 10043,
        MailingZip = 10044,
        InvalidMailingZip = 10045,
        InvalidBusinessZip = 10046,
        CustomerPhone = 10047,
        InvalidCustomerPhone = 10048,
        BusinessLocation = 10052,
        BuildingSize = 10053,
        Zone = 10054,
        BankAccountType = 10055,
        InvalidBankPhone = 10056,
        InvalidRouting = 10058,
        InvalidAccountNumber = 10060,
        InvalidOwnerPercent = 10061,
        GuarantorName = 10062,
        BusinessContact = 10063,
        InvalidBusinessEmail = 10064,
        InvalidInternationalSales = 10065,
        InvalidConsumersDeposit = 10066,
        SeasonalMonths = 10067,
        FulfillmentHouseName = 10068,
        Advertisements = 10069,
        TradeReferenceDBA = 10070,
        TradeReferencePhone = 10071,
        ReturnPolicy = 10072,
        DeliveryTime = 10073,
        InvalidAvgTicket = 10074,
        AvgTicketHigherThanMonthly = 10075,
        AvgTicketHigherThanHigh = 10076,
        OwnerTitle = 10077,
        OwnerPhone = 10078,
        OwnerFirstName = 10079,
        OwnerLastName = 10080,
        OwnerAddress = 10081,
        OwnerCity = 10082,
        OwnerState = 10083,
        OwnerZip = 10084,
        OwnerDOB = 10085,
        OwnerSSN = 10086,
        OwnerNot18 = 10087,
        OwnerPercent = 10088,
        InvalidOwnerSSN = 10089,
        InvalidOwnerZip = 10090,
        InvalidBusinessWebsite = 10091,
        InvalidAmexMID = 10092,
        InvalidActivationCode = 10093,
        InvalidBusinessTaxID = 10094,
        InvalidOwnerPhone = 10095,
        UnassignedPartner = 10096,
        AppTemplateName = 10097,
        AppBankRequired = 10098,
        NoAppStep = 10099,
        NoAppMode = 10100,
        InvalidBusinessDBAPhone = 10101,
        InvalidTradeReferencePhone = 10102,
        InvalidStoreFront = 10103,
        InvalidInternet = 10104,
        InvalidMOTO = 10105,
        InvalidTele = 10106,
        InvalidSwiped = 10107,
        InvalidManual = 10108,
        SecondOwnerRequired = 10109,
        ProductsServices,
        //DocumentAtLeastOneRequired = 10110,
        IRSReporting,
        Descriptor,
        WebsiteRequired,

    }

    /// <summary>
    /// inherits from AppException is a specialized exception when validation of an app fails for any
    /// reason, we'll throw this exception with a corresponding error code to define the reson of failure
    /// </summary>
    public class AppValidationException : AppException
    {
        protected List<IValidationError> _Errors = new List<IValidationError>();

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

        public AppValidationException(string message, List<IValidationError> errors)
            : base(message)
        {
            this._Errors = errors;
        }

        public IEnumerable<IValidationError> Errors
        {
            get
            {
                return this._Errors;
            }
        }
    }
}
