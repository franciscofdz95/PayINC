using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.AppXP.Apps;
using Meritus.GroupFields;

namespace Meritus.AppXP.Equipment
{
    public class AppEquipment : Equipment
    {
        protected int _ApplicationID = 0;
        protected ILogging _Log = new Log();

        public AppEquipment()
        {
            this.Items = new Dictionary<string, AppField>();

            //init default dictionary for app equipment this class
            //is instantiated with no constructor
            InitAppEquipment();
        }

        public AppEquipment(Dictionary<string, AppField> fields)
        {
            this.Items = fields;
        }

        public AppEquipment(Dictionary<string, AppField> fields, ILogging log)
        {
            this.Items = fields;
            this._Log = log;
        }

        public int ApplicationID
        {
            get
            {
                return this._ApplicationID;
            }
            set
            {
                this._ApplicationID = value;
            }
        }

        protected virtual void InitAppEquipment()
        {
            this.Items.Add("WhoWillProvideTheEquipment", new AppField());
            this.Items.Add("WhatTypeOfEquipment", new AppField());
            this.Items.Add("TerminalMode", new AppField());
            this.Items.Add("TerminalConnection", new AppField());
            this.Items.Add("PinDebit", new AppField());
            this.Items.Add("IsPinPadNeeded", new AppField());
            this.Items.Add("IsWirelessTerminalRequired", new AppField());
            this.Items.Add("SerialNumber", new AppField());
            this.Items.Add("SimCard", new AppField());
            this.Items.Add("IsCheckServiceRequired", new AppField());
            this.Items.Add("IsThereExistingVendor", new AppField());
            this.Items.Add("VendorName", new AppField());
            this.Items.Add("VendorEntitlementNumber", new AppField());
            this.Items.Add("IsCheckReaderRequired", new AppField());
            this.Items.Add("IsPetroleumTransRequired", new AppField());
            this.Items.Add("IsWrightExpressAccepted", new AppField());
            this.Items.Add("WEXEntitlementNumber", new AppField());
            this.Items.Add("IsVoyagerAccepted", new AppField());
            this.Items.Add("VoyagerEntitlementNumber", new AppField());
            this.Items.Add("IsEBTTransRequired", new AppField());
            this.Items.Add("IsFoodStampNeeded", new AppField());
            this.Items.Add("FCSEntitlementNumber", new AppField());
            this.Items.Add("IsMerchantClubSetupRequired", new AppField());
            this.Items.Add("GatewayProviderID", new AppField());
            this.Items.Add("SoftwareVendor", new AppField());
            this.Items.Add("EquipmentBillPartyID", new AppField());
            this.Items.Add("CompletionDeploymentContact", new AppField());
            this.Items.Add("SpecialRequest", new AppField());
        }

        public override List<IValidationError> Validate()
        {
            List<IValidationError> errors = new List<IValidationError>();


            if (this.WhoWillProvideTheEquipment.AppVisibility && string.IsNullOrWhiteSpace(this.WhoWillProvideTheEquipment.Value))
                errors.Add(new ValidationError(EquipmentValidationError.WhoWillProvideTheEquipment.GetHashCode(), this.WhoWillProvideTheEquipment.FieldName + " is required."));


            if (this.BankApplication == Apps.BankApplication.ACHOnly)
            {
                //ACH must have Gateway select which we assume is "2"
                if (this.WhatTypeOfEquipment.AppVisibility && this.WhatTypeOfEquipment.Value != "1")
                    errors.Add(new ValidationError(EquipmentValidationError.ACHGateway.GetHashCode(), "Gateway equipment must be selected for ACH Only applications."));

                if (this.GatewayProviderID.AppVisibility && this.GatewayProviderID.Value != "0")
                    errors.Add(new ValidationError(EquipmentValidationError.ACHPaymentXP.GetHashCode(), "PaymentXP must be selected as default Gateway for ACH Only applications."));
            }
            else
            {
                //apply rules for all credit card apps
                if (this.WhatTypeOfEquipment.AppVisibility)
                {
                    if (string.IsNullOrWhiteSpace(this.WhatTypeOfEquipment.Value))
                        errors.Add(new ValidationError(EquipmentValidationError.WhatTypeOfEquipment.GetHashCode(), this.WhatTypeOfEquipment.FieldName + " is required."));

                    if (this.WhatTypeOfEquipment.Value == "1" || this.WhatTypeOfEquipment.Value == "3")
                    {
                        if (this.GatewayProviderID.AppVisibility)
                        {
                            if (string.IsNullOrWhiteSpace(this.GatewayProviderID.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.GatewayProviderID.GetHashCode(), this.GatewayProviderID.FieldName + " is required."));
                            else if (this.GatewayProviderID.Value == "1" && this.SoftwareVendor.AppVisibility && string.IsNullOrWhiteSpace(this.SoftwareVendor.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.SoftwareVendor.GetHashCode(), this.SoftwareVendor.FieldName + " is required."));
                        }
                    }

                    if (this.WhatTypeOfEquipment.Value == "2" || this.WhatTypeOfEquipment.Value == "3")
                    {
                        //terminal model is required if user selects retail or both for equipment used

                        if (this.TerminalMode.AppVisibility && string.IsNullOrWhiteSpace(this.TerminalMode.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.TerminalMode.GetHashCode(), this.TerminalMode.FieldName + " is required."));

                        if (this.TerminalConnection.AppVisibility && string.IsNullOrWhiteSpace(this.TerminalConnection.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.TerminalConnection.GetHashCode(), this.TerminalConnection.FieldName + " is required."));
                        else if (this.TerminalConnection.Value == "1")
                        {
                            if (this.SerialNumber.AppVisibility && string.IsNullOrWhiteSpace(this.SerialNumber.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.SerialNumber.GetHashCode(), this.SerialNumber.FieldName + " is required."));
                        }

                        if (this.PinDebit.AppVisibility && string.IsNullOrWhiteSpace(this.PinDebit.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.PinDebit.GetHashCode(), this.PinDebit.FieldName + " is required."));
                        else if (this.PinDebit.Value == "1")
                        {
                            if (this.IsPinPadNeeded.AppVisibility && string.IsNullOrWhiteSpace(this.IsPinPadNeeded.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.IsPinPadNeeded.GetHashCode(), this.IsPinPadNeeded.FieldName + " is required."));
                        }

                        if (this.IsWirelessTerminalRequired.AppVisibility && string.IsNullOrWhiteSpace(this.IsWirelessTerminalRequired.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.IsWirelessTerminalRequired.GetHashCode(), this.IsWirelessTerminalRequired.FieldName + " is required."));
                        else if (this.IsWirelessTerminalRequired.Value == "1")
                        {
                            if (this.SimCard.AppVisibility && string.IsNullOrWhiteSpace(this.SimCard.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.SimCard.GetHashCode(), this.SimCard.FieldName + " is required."));
                        }

                        if (this.IsCheckServiceRequired.AppVisibility && string.IsNullOrWhiteSpace(this.IsCheckServiceRequired.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.IsCheckServiceRequired.GetHashCode(), this.IsCheckServiceRequired.FieldName + " is required."));
                        else if (this.IsCheckServiceRequired.Value == "1")
                        {
                            if (this.IsThereExistingVendor.AppVisibility && string.IsNullOrWhiteSpace(this.IsThereExistingVendor.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.IsThereExistingVendor.GetHashCode(), this.IsThereExistingVendor.FieldName + " is required."));
                            else if (this.IsThereExistingVendor.Value == "1")
                            {
                                if (this.VendorName.AppVisibility && string.IsNullOrWhiteSpace(this.VendorName.Value))
                                    errors.Add(new ValidationError(EquipmentValidationError.VendorName.GetHashCode(), this.VendorName.FieldName + " is required."));

                                if (this.VendorEntitlementNumber.AppVisibility && string.IsNullOrWhiteSpace(this.VendorEntitlementNumber.Value))
                                    errors.Add(new ValidationError(EquipmentValidationError.VendorEntitlementNumber.GetHashCode(), this.VendorEntitlementNumber.FieldName + " is required."));
                            }

                            if (this.IsCheckReaderRequired.AppVisibility && string.IsNullOrWhiteSpace(this.IsCheckReaderRequired.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.IsCheckReaderRequired.GetHashCode(), this.IsCheckReaderRequired.FieldName + " is required."));
                        }

                        if (this.IsPetroleumTransRequired.AppVisibility && string.IsNullOrWhiteSpace(this.IsPetroleumTransRequired.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.IsPetroleumTransRequired.GetHashCode(), this.IsPetroleumTransRequired.FieldName + " is required."));
                        else if (this.IsPetroleumTransRequired.Value == "1")
                        {

                            if (this.IsVoyagerAccepted.AppVisibility && string.IsNullOrWhiteSpace(this.IsVoyagerAccepted.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.IsVoyagerAccepted.GetHashCode(), this.IsVoyagerAccepted.FieldName + " is required."));
                            else if (this.IsVoyagerAccepted.Value == "1")
                            {
                                errors.Add(new ValidationError(EquipmentValidationError.VoyagerEntitlementNumber.GetHashCode(), this.VoyagerEntitlementNumber.FieldName + " is required."));
                            }


                            if (this.IsWrightExpressAccepted.AppVisibility && string.IsNullOrWhiteSpace(this.IsWrightExpressAccepted.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.IsWrightExpressAccepted.GetHashCode(), this.IsWrightExpressAccepted.FieldName + " is required."));
                            else if (this.IsWrightExpressAccepted.Value == "1")
                            {
                                errors.Add(new ValidationError(EquipmentValidationError.WEXEntitlementNumber.GetHashCode(), this.WEXEntitlementNumber.FieldName + " is required."));
                            }

                        }

                        if (this.IsEBTTransRequired.AppVisibility && string.IsNullOrWhiteSpace(this.IsEBTTransRequired.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.IsEBTTransRequired.GetHashCode(), this.IsEBTTransRequired.FieldName + " is required."));
                        else if (this.IsEBTTransRequired.Value == "1")
                        {
                            if (this.FCSEntitlementNumber.AppVisibility && string.IsNullOrWhiteSpace(this.FCSEntitlementNumber.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.FCSEntitlementNumber.GetHashCode(), this.FCSEntitlementNumber.FieldName + " is required."));

                            if (this.IsFoodStampNeeded.AppVisibility && string.IsNullOrWhiteSpace(this.IsFoodStampNeeded.Value))
                                errors.Add(new ValidationError(EquipmentValidationError.IsFoodStampNeeded.GetHashCode(), this.IsFoodStampNeeded.FieldName + " is required."));
                        }

                        if (this.IsMerchantClubSetupRequired.AppVisibility && string.IsNullOrWhiteSpace(this.IsMerchantClubSetupRequired.Value))
                            errors.Add(new ValidationError(EquipmentValidationError.IsMerchantClubSetupRequired.GetHashCode(), this.IsMerchantClubSetupRequired.FieldName + " is required."));

                    }
                }
            }

            if (this.SpecialRequest.AppVisibility && string.IsNullOrWhiteSpace(this.SpecialRequest.Value))
                errors.Add(new ValidationError(EquipmentValidationError.SpecialRequest.GetHashCode(), this.SpecialRequest.FieldName + " is required."));

            if (this.EquipmentBillPartyID.AppVisibility && string.IsNullOrWhiteSpace(this.EquipmentBillPartyID.Value))
                errors.Add(new ValidationError(EquipmentValidationError.EquipmentBillPartyID.GetHashCode(), this.EquipmentBillPartyID.FieldName + " is required."));

            if (this.CompletionDeploymentContact.AppVisibility && string.IsNullOrWhiteSpace(this.CompletionDeploymentContact.Value))
                errors.Add(new ValidationError(EquipmentValidationError.CompletionDeploymentContact.GetHashCode(), this.CompletionDeploymentContact.FieldName + " is required."));


            return errors;
        }

    }
}
