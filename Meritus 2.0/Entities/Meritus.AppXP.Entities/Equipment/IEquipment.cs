using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Equipment
{
    /// <summary>
    /// interface for equipment. all common equipment properties should be added here
    /// </summary>
    public interface IEquipment
    {
        BankApplication BankApplication
        {
            get;
            set;
        }

        AppField WhoWillProvideTheEquipment { get; }
        AppField WhatTypeOfEquipment { get; }
        AppField TerminalMode { get; }
        AppField TerminalConnection { get; }
        AppField PinDebit { get; }
        AppField IsPinPadNeeded { get; }
        AppField IsWirelessTerminalRequired { get; }
        AppField SerialNumber { get; }
        AppField SimCard { get; }
        AppField IsCheckServiceRequired { get; }
        AppField IsThereExistingVendor { get; }
        AppField VendorName { get; }
        AppField VendorEntitlementNumber { get; }
        AppField IsCheckReaderRequired { get; }
        AppField IsPetroleumTransRequired { get; }
        AppField IsWrightExpressAccepted { get; }
        AppField WEXEntitlementNumber { get; }
        AppField IsVoyagerAccepted { get; }
        AppField VoyagerEntitlementNumber { get; }
        AppField IsEBTTransRequired { get; }
        AppField IsFoodStampNeeded { get; }
        AppField FCSEntitlementNumber { get; }
        AppField IsMerchantClubSetupRequired { get; }
        AppField GatewayProviderID { get; }
        AppField SoftwareVendor { get; }
        AppField EquipmentBillPartyID { get; }
        AppField CompletionDeploymentContact { get; }
        AppField SpecialRequest { get; }

        List<IValidationError> Validate();
    }
}
