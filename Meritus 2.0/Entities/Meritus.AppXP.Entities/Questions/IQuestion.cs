using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Questions
{
    public interface IQuestion
    {
        #region Business Information
        AppField ProductsServices { get; }
        AppField BusinessLocation { get; }
        AppField BuildingSize { get; }
        AppField Zone { get; }
        AppField IRSReporting { get; }
        #endregion

        #region Processing Volume
        AppField AverageMonthlyVolume { get; }
        AppField AverageTicketPerTransaction { get; }
        AppField HighestTicketAmount { get; }
        #endregion

        #region Processing Trade Reference
        AppField VendorName { get; }
        AppField PhoneNumber { get; }
        #endregion

        #region Processing Additional Information
        
        AppField SalesMethod { get; }
        AppField ReturnPolicy { get; }
        AppField ProcessAMEX { get; }
        AppField NetworkTransactions { get; }
        AppField Website { get; }
        AppField AmexStatement { get; }
        AppField ProcessMethod { get; }
        AppField AMEXMID { get; }
        AppField BusinessWebsite { get; }
        AppField StoreFront { get; }
        AppField Internet { get; }
        AppField MailOrder { get; }
        AppField TeleOrder { get; }
        AppField Swiped { get; }
        AppField ManualEntry { get; }

        #endregion

        #region Processing Merchant Profile
        AppField ProductSold { get; }
        AppField ThirdPartySystem { get; }
        AppField SystemSoftwareName { get; }
        AppField DeliveryTime { get; }
        #endregion

        #region MOTO Internet Questionnaire
        AppField InternationalSales { get; }
        AppField ProductServicesOwner { get; }
        AppField ConsumersRequired { get; }
        AppField FulfillmentHouseRequired { get; }
        AppField ThirdPartyVendor { get; }
        AppField AdvertiseProductServices { get; }
        AppField WarrantyGuaranty { get; }
        AppField SeasonalBusiness { get; }
        AppField SeasonalMonths { get; }
        AppField ConsumersDeposit { get; }
        AppField FulfilmentHouseName { get; }
        AppField Vendors { get; }
        #endregion

        List<IValidationError> Validate();
    }
}
