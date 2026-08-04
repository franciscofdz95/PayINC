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
    /// <summary>
    /// base class for equipment templates. all implementations of equipment templates should inherit
    /// from this class. define all common equipment properties here
    /// </summary>
    public class EquipmentTemplate : Equipment
    {
        protected ILogging _Log = new Log();

        public EquipmentTemplate()
        {
            this.Items = new Dictionary<string, AppField>();

            //init default dictionary for equipment template class
            //is instantiated with no constructor
            InitEquipmentTemplate();
        }

        public EquipmentTemplate(Dictionary<string, AppField> fields)
        {
            this.Items = fields;
        }

        public EquipmentTemplate(Dictionary<string, AppField> fields, ILogging log)
        {
            this.Items = fields;
            this._Log = log;
        }

        #region Properties

        public int EquipmentTemplateID { get; set; }

        public string TemplateName { get; set; }

        public int SalesPartnerID { get; set; }

        public string UserModified { get; set; }

        #endregion  

        public override List<IValidationError> Validate()
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (this.BankApplication == Apps.BankApplication.Unknown)
            {
                //this should be an error
                errors.Add(new ValidationError(EquipmentValidationError.BankAppRequired.GetHashCode(), "Bank application must be assigned to equipment template."));
            }

            if (this.BankApplication == Apps.BankApplication.ACHOnly)
            {
                //ACH must have Gateway select which we assume is "2"
                if(this.WhatTypeOfEquipment.Value != "1")
                    errors.Add(new ValidationError(EquipmentValidationError.ACHGateway.GetHashCode(), "Gateway equipment must be selected for ACH Only applications."));

                if (this.GatewayProviderID.Value != "0")
                    errors.Add(new ValidationError(EquipmentValidationError.ACHPaymentXP.GetHashCode(), "PaymentXP must be selected as default Gateway for ACH Only applications."));
            }
            else 
            {
                //apply rules for all credit card apps
                if (!(this.WhatTypeOfEquipment.Value == "2" || this.WhatTypeOfEquipment.Value == "3"))
                {
                    //terminal model is required if user selects retail or both for equipment used
                    if(string.IsNullOrEmpty(this.TerminalMode.Value))
                        errors.Add(new ValidationError(EquipmentValidationError.ACHPaymentXP.GetHashCode(), "Terminal Model required."));
                }
            }

            return errors;
        }
        
        // for nice debugging.
        public override string ToString()
        {
            return string.Format("{0}: {1}", EquipmentTemplateID.ToString(), TemplateName);
        }
        
        protected virtual void InitEquipmentTemplate()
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

    }
}
