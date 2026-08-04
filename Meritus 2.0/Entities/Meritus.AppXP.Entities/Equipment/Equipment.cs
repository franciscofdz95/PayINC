using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.AppXP.Apps;
using Meritus.GroupFields;

namespace Meritus.AppXP.Equipment
{
    public abstract class Equipment : IEquipment
    {
        protected BankApplication _BankApplication = BankApplication.Unknown;
        protected Dictionary<string, AppField> Items = null;

        public BankApplication BankApplication
        {
            get
            {
                return this._BankApplication;
            }
            set
            {
                this._BankApplication = value;
            }
        }

        // todo: add in more error checking. check to make sure the key exists first, otherwise you'll get an exception.
        #region Dictionary Helpers

        public AppField WhoWillProvideTheEquipment
        {
            get
            {
                if (Items.ContainsKey("WhoWillProvideTheEquipment"))
                    return this.Items["WhoWillProvideTheEquipment"];
                else return null;
            }
        }

        public AppField WhatTypeOfEquipment
        {
            get
            {
                if (Items.ContainsKey("WhatTypeOfEquipment"))
                    return this.Items["WhatTypeOfEquipment"];
                else return null;
            }
        }

        public AppField TerminalMode
        {
            get
            {
                if (Items.ContainsKey("TerminalMode"))
                    return this.Items["TerminalMode"];
                else return null;
            }
        }

        public AppField TerminalConnection
        {
            get
            {
                if (Items.ContainsKey("TerminalConnection"))
                    return this.Items["TerminalConnection"];
                else return null;
            }
        }

        public AppField PinDebit
        {
            get
            {
                if (Items.ContainsKey("PinDebit"))
                    return this.Items["PinDebit"];
                else return null;
            }
        }

        public AppField IsPinPadNeeded
        {
            get
            {
                if (Items.ContainsKey("IsPinPadNeeded"))
                    return this.Items["IsPinPadNeeded"];
                else return null;
            }
        }

        public AppField IsWirelessTerminalRequired
        {
            get
            {
                if (Items.ContainsKey("IsWirelessTerminalRequired"))
                    return this.Items["IsWirelessTerminalRequired"];
                else return null;
            }
        }

        public AppField SerialNumber
        {
            get
            {
                if (Items.ContainsKey("SerialNumber"))
                    return this.Items["SerialNumber"];
                else return null;
            }
        }

        public AppField SimCard
        {
            get
            {
                if (Items.ContainsKey("SimCard"))
                    return this.Items["SimCard"];
                else return null; 
            }
        }

        public AppField IsCheckServiceRequired
        {
            get
            {
                if (Items.ContainsKey("IsCheckServiceRequired"))
                    return this.Items["IsCheckServiceRequired"];
                else return null; 
            }
        }

        public AppField IsThereExistingVendor
        {
            get
            {
                if (Items.ContainsKey("IsThereExistingVendor"))
                    return this.Items["IsThereExistingVendor"];
                else return null; 
            }
        }

        public AppField VendorName
        {
            get
            {
                if (Items.ContainsKey("VendorName"))
                    return this.Items["VendorName"];
                else return null; 
            }
        }

        public AppField VendorEntitlementNumber
        {
            get
            {
                if (Items.ContainsKey("VendorEntitlementNumber"))
                    return this.Items["VendorEntitlementNumber"];
                else return null; 
            }
        }

        public AppField IsCheckReaderRequired
        {
            get
            {
                if (Items.ContainsKey("IsCheckReaderRequired"))
                    return this.Items["IsCheckReaderRequired"];
                else return null; 
            }
        }

        public AppField IsPetroleumTransRequired
        {
            get
            {
                if (Items.ContainsKey("IsPetroleumTransRequired"))
                    return this.Items["IsPetroleumTransRequired"];
                else return null;
            }
        }

        public AppField IsWrightExpressAccepted
        {
            get
            {
                if (Items.ContainsKey("IsWrightExpressAccepted"))
                    return this.Items["IsWrightExpressAccepted"];
                else return null; 
            }
        }

        public AppField WEXEntitlementNumber
        {
            get
            {
                if (Items.ContainsKey("WEXEntitlementNumber"))
                    return this.Items["WEXEntitlementNumber"];
                else return null; ;
            }
        }

        public AppField IsVoyagerAccepted
        {
            get
            {
                if (Items.ContainsKey("IsVoyagerAccepted"))
                    return this.Items["IsVoyagerAccepted"];
                else return null; 
            }
        }

        public AppField VoyagerEntitlementNumber
        {
            get
            {
                if (Items.ContainsKey("VoyagerEntitlementNumber"))
                    return this.Items["VoyagerEntitlementNumber"];
                else return null; 
            }
        }

        public AppField IsEBTTransRequired
        {
            get
            {
                if (Items.ContainsKey("IsEBTTransRequired"))
                    return this.Items["IsEBTTransRequired"];
                else return null; 
            }
        }

        public AppField IsFoodStampNeeded
        {
            get
            {
                if (Items.ContainsKey("IsFoodStampNeeded"))
                    return this.Items["IsFoodStampNeeded"];
                else return null; 
            }
        }

        public AppField FCSEntitlementNumber
        {
            get
            {
                if (Items.ContainsKey("FCSEntitlementNumber"))
                    return this.Items["FCSEntitlementNumber"];
                else return null; 
            }
        }

        public AppField IsMerchantClubSetupRequired
        {
            get
            {
                if (Items.ContainsKey("IsMerchantClubSetupRequired"))
                    return this.Items["IsMerchantClubSetupRequired"];
                else return null; 
            }
        }

        public AppField GatewayProviderID
        {
            get
            {
                if (Items.ContainsKey("GatewayProviderID"))
                    return this.Items["GatewayProviderID"];
                else return null; 
            }
        }

        public AppField SoftwareVendor
        {
            get
            {
                if (Items.ContainsKey("SoftwareVendor"))
                    return this.Items["SoftwareVendor"];
                else return null; 
            }
        }

        public AppField EquipmentBillPartyID
        {
            get
            {
                if (Items.ContainsKey("EquipmentBillPartyID"))
                    return this.Items["EquipmentBillPartyID"];
                else return null; 
            }
        }

        public AppField CompletionDeploymentContact
        {
            get
            {
                if (Items.ContainsKey("CompletionDeploymentContact"))
                    return this.Items["CompletionDeploymentContact"];
                else return null; 
            }
        }

        public AppField SpecialRequest
        {
            get
            {
                if (Items.ContainsKey("SpecialRequest"))
                    return this.Items["SpecialRequest"];
                else return null;
            }
        }

        #endregion

        abstract public List<IValidationError> Validate();

        /// <summary>
        /// creates a DataTable of all fees. use this method get a DataTable to be used as 
        /// a parameter to insert/update fees in primuspayments database
        /// </summary>
        /// <returns></returns>
        public DataTable GetEquipmentsTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("GroupID", typeof(int));
            table.Columns.Add("FieldPropertyName", typeof(string));
            table.Columns.Add("FieldValue", typeof(string));
            table.Columns.Add("IsDisplay", typeof(bool));

            DataRow row = null;

            row = table.NewRow();
            row["FieldPropertyName"] = "WhoWillProvideTheEquipment";
            row["FieldValue"] = this.WhoWillProvideTheEquipment.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "WhatTypeOfEquipment";
            row["FieldValue"] = this.WhatTypeOfEquipment.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "TerminalMode";
            row["FieldValue"] = this.TerminalMode.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "TerminalConnection";
            row["FieldValue"] = this.TerminalConnection.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "PinDebit";
            row["FieldValue"] = this.PinDebit.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsPinPadNeeded";
            row["FieldValue"] = this.IsPinPadNeeded.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsWirelessTerminalRequired";
            row["FieldValue"] = this.IsWirelessTerminalRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SerialNumber";
            row["FieldValue"] = this.SerialNumber.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SimCard";
            row["FieldValue"] = this.SimCard.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsCheckServiceRequired";
            row["FieldValue"] = this.IsCheckServiceRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsThereExistingVendor";
            row["FieldValue"] = this.IsThereExistingVendor.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "VendorName";
            row["FieldValue"] = this.VendorName.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "VendorEntitlementNumber";
            row["FieldValue"] = this.VendorEntitlementNumber.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsCheckReaderRequired";
            row["FieldValue"] = this.IsCheckReaderRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsPetroleumTransRequired";
            row["FieldValue"] = this.IsPetroleumTransRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsWrightExpressAccepted";
            row["FieldValue"] = this.IsWrightExpressAccepted.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "WEXEntitlementNumber";
            row["FieldValue"] = this.WEXEntitlementNumber.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsVoyagerAccepted";
            row["FieldValue"] = this.IsVoyagerAccepted.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "VoyagerEntitlementNumber";
            row["FieldValue"] = this.VoyagerEntitlementNumber.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsEBTTransRequired";
            row["FieldValue"] = this.IsEBTTransRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsFoodStampNeeded";
            row["FieldValue"] = this.IsFoodStampNeeded.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "FCSEntitlementNumber";
            row["FieldValue"] = this.FCSEntitlementNumber.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IsMerchantClubSetupRequired";
            row["FieldValue"] = this.IsMerchantClubSetupRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "GatewayProviderID";
            row["FieldValue"] = this.GatewayProviderID.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SoftwareVendor";
            row["FieldValue"] = this.SoftwareVendor.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "EquipmentBillPartyID";
            row["FieldValue"] = this.EquipmentBillPartyID.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "CompletionDeploymentContact";
            row["FieldValue"] = this.CompletionDeploymentContact.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SpecialRequest";
            row["FieldValue"] = this.SpecialRequest.Value ?? "";
            row["GroupID"] = (int)eGroups.Equipment;
            row["IsDisplay"] = true;
            table.Rows.Add(row);






            return table;
        }

        public IEnumerable<AppField> GetEquipmentItems()
        {
            return this.Items.Values;
        }

    }
}
