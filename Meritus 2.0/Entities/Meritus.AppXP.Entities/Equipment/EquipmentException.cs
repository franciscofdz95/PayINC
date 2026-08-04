using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Equipment
{
    public enum EquipmentValidationError
    {
        ACHGateway = 12000,
        ACHPaymentXP = 12001,
        TerminalModel = 12002,
        BankAppRequired = 12003,
        WhatTypeOfEquipment,
        WhoWillProvideTheEquipment,
        GatewayProviderID,
        SoftwareVendor,
        SpecialRequest,
        EquipmentBillPartyID,
        CompletionDeploymentContact,
        FCSEntitlementNumber,
        IsFoodStampNeeded,
        IsEBTTransRequired,
        IsVoyagerAccepted,
        IsMerchantClubSetupRequired,
        VoyagerEntitlementNumber,
        IsWrightExpressAccepted,
        WEXEntitlementNumber,
        IsPetroleumTransRequired,
        IsCheckReaderRequired,
        VendorEntitlementNumber,
        VendorName,
        IsThereExistingVendor,
        IsCheckServiceRequired,
        TerminalMode,
        TerminalConnection,
        PinDebit,
        IsPinPadNeeded,
        IsWirelessTerminalRequired,
        SimCard,
        SerialNumber,
    }

    /// <summary>
    /// defines a general equipment exception. throw this exception any time there's an error related
    /// to the equipment business logic, DAO or service. defines new error codes as we encounter
    /// new unaccounted for errors so that we can build unit tests for these errors
    /// </summary>
    public class EquipmentException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }


        public EquipmentException()
        {
        }

        public EquipmentException(string message)
            : base(message)
        {
        }


        public EquipmentException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public EquipmentException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
