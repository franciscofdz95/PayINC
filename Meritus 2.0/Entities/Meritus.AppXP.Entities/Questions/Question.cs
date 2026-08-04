using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.GroupFields;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Questions
{
    public abstract class Question: IQuestion
    {
        protected Dictionary<string, AppField> Items = null;

        #region Dictionary Helpers
        
        public AppField ProductsServices
        {
            get
            {
                if (this.Items.ContainsKey("ProductsServices"))
                    return this.Items["ProductsServices"];
                else
                    return null;
            }
        }

        public AppField BusinessLocation
        {
            get
            {
                if (this.Items.ContainsKey("BusinessLocation"))
                    return this.Items["BusinessLocation"];
                else
                    return null;
            }
        }

        public AppField BuildingSize
        {
            get
            {
                if (this.Items.ContainsKey("BuildingSize"))
                    return this.Items["BuildingSize"];
                else
                    return null;
            }
        }

        public AppField Zone
        {
            get
            {
                if (this.Items.ContainsKey("Zone"))
                    return this.Items["Zone"];
                else
                    return null;
            }
        }

        public AppField IRSReporting
        {
            get 
            {
                if (this.Items.ContainsKey("IRSReporting"))
                    return this.Items["IRSReporting"];
                else
                    return null;
            }
        }

        public AppField AverageMonthlyVolume
        {
            get
            {
                if (this.Items.ContainsKey("AverageMonthlyVolume"))
                    return this.Items["AverageMonthlyVolume"];
                else
                    return null;
            }
        }

        public AppField AverageTicketPerTransaction
        {
            get
            {
                if (this.Items.ContainsKey("AverageTicketPerTransaction"))
                    return this.Items["AverageTicketPerTransaction"];
                else
                    return null;
            }
        }

        public AppField HighestTicketAmount
        {
            get
            {
                if (this.Items.ContainsKey("HighestTicketAmount"))
                    return this.Items["HighestTicketAmount"];
                else
                    return null;
            }
        }

        public AppField VendorName
        {
            get
            {
                if (this.Items.ContainsKey("VendorName"))
                    return this.Items["VendorName"];
                else
                    return null;
            }
        }

        public AppField PhoneNumber
        {
            get
            {
                if (this.Items.ContainsKey("PhoneNumber"))
                    return this.Items["PhoneNumber"];
                else
                    return null;
            }
        }

        public AppField SalesMethod
        {
            get
            {
                if (this.Items.ContainsKey("SalesMethod"))
                    return this.Items["SalesMethod"];
                else
                    return null;
            }
        }

        public AppField StoreFront
        {
            get
            {
                if (this.Items.ContainsKey("StoreFront"))
                    return this.Items["StoreFront"];
                else
                    return null;
            }
        }

        public AppField Internet
        {
            get
            {
                if (this.Items.ContainsKey("Internet"))
                    return this.Items["Internet"];
                else
                    return null;
            }
        }

        public AppField MailOrder
        {
            get
            {
                if (this.Items.ContainsKey("MailOrder"))
                    return this.Items["MailOrder"];
                else
                    return null;
            }
        }

        public AppField TeleOrder
        {
            get
            {
                if (this.Items.ContainsKey("TeleOrder"))
                    return this.Items["TeleOrder"];
                else
                    return null;
            }
        }

        public AppField ReturnPolicy
        {
            get
            {
                if (this.Items.ContainsKey("ReturnPolicy"))
                    return this.Items["ReturnPolicy"];
                else
                    return null;
            }
        }

        public AppField ProcessAMEX
        {
            get
            {
                if (this.Items.ContainsKey("ProcessAMEX"))
                    return this.Items["ProcessAMEX"];
                else
                    return null;
            }
        }

        public AppField NetworkTransactions
        {
            get
            {
                if (this.Items.ContainsKey("NetworkTransactions"))
                    return this.Items["NetworkTransactions"];
                else
                    return null;
            }
        }

        public AppField Website
        {
            get
            {
                if (this.Items.ContainsKey("Website"))
                    return this.Items["Website"];
                else
                    return null;
            }
        }

        public AppField AmexStatement
        {
            get
            {
                if (this.Items.ContainsKey("AmexStatement"))
                    return this.Items["AmexStatement"];
                else
                    return null;
            }
        }

        public AppField ProcessMethod
        {
            get
            {
                if (this.Items.ContainsKey("ProcessMethod"))
                    return this.Items["ProcessMethod"];
                else
                    return null;
            }
        }

        public AppField Swiped
        {
            get
            {
                if (this.Items.ContainsKey("Swiped"))
                    return this.Items["Swiped"];
                else
                    return null;
            }
        }

        public AppField ManualEntry
        {
            get
            {
                if (this.Items.ContainsKey("ManualEntry"))
                    return this.Items["ManualEntry"];
                else
                    return null;
            }
        }

        public AppField AMEXMID
        {
            get
            {
                if (this.Items.ContainsKey("AMEXMID"))
                    return this.Items["AMEXMID"];
                else
                    return null;
            }
        }

        public AppField BusinessWebsite
        {
            get
            {
                if (this.Items.ContainsKey("BusinessWebsite"))
                    return this.Items["BusinessWebsite"];
                else
                    return null;
            }
        }

        public AppField ProductSold
        {
            get
            {
                if (this.Items.ContainsKey("ProductSold"))
                    return this.Items["ProductSold"];
                else
                    return null;
            }
        }

        public AppField ThirdPartySystem
        {
            get
            {
                if (this.Items.ContainsKey("ThirdPartySystem"))
                    return this.Items["ThirdPartySystem"];
                else
                    return null;
            }
        }

        public AppField SystemSoftwareName
        {
            get
            {
                if (this.Items.ContainsKey("SystemSoftwareName"))
                    return this.Items["SystemSoftwareName"];
                else
                    return null;
            }
        }

        public AppField DeliveryTime
        {
            get
            {
                if (this.Items.ContainsKey("DeliveryTime"))
                    return this.Items["DeliveryTime"];
                else
                    return null;
            }
        }

        public AppField InternationalSales
        {
            get
            {
                if (this.Items.ContainsKey("InternationalSales"))
                    return this.Items["InternationalSales"];
                else
                    return null;
            }
        }

        public AppField ProductServicesOwner
        {
            get
            {
                if (this.Items.ContainsKey("ProductServicesOwner"))
                    return this.Items["ProductServicesOwner"];
                else
                    return null;
            }
        }

        public AppField ConsumersRequired
        {
            get
            {
                if (this.Items.ContainsKey("ConsumersRequired"))
                    return this.Items["ConsumersRequired"];
                else
                    return null;
            }
        }

        public AppField FulfillmentHouseRequired
        {
            get
            {
                if (this.Items.ContainsKey("FulfillmentHouseRequired"))
                    return this.Items["FulfillmentHouseRequired"];
                else
                    return null;
            }
        }

        public AppField ThirdPartyVendor
        {
            get
            {
                if (this.Items.ContainsKey("ThirdPartyVendor"))
                    return this.Items["ThirdPartyVendor"];
                else
                    return null;
            }
        }

        public AppField AdvertiseProductServices
        {
            get
            {
                if (this.Items.ContainsKey("AdvertiseProductServices"))
                    return this.Items["AdvertiseProductServices"];
                else
                    return null;
            }
        }

        public AppField WarrantyGuaranty
        {
            get
            {
                if (this.Items.ContainsKey("WarrantyGuaranty"))
                    return this.Items["WarrantyGuaranty"];
                else
                    return null;
            }
        }

        public AppField SeasonalBusiness
        {
            get
            {
                if (this.Items.ContainsKey("SeasonalBusiness"))
                    return this.Items["SeasonalBusiness"];
                else
                    return null;
            }
        }

        public AppField SeasonalMonths
        {
            get
            {
                if (this.Items.ContainsKey("SeasonalMonths"))
                    return this.Items["SeasonalMonths"];
                else
                    return null;
            }
        }

        public AppField ConsumersDeposit
        {
            get
            {
                if (this.Items.ContainsKey("ConsumersDeposit"))
                    return this.Items["ConsumersDeposit"];
                else
                    return null;
            }
        }

        public AppField FulfilmentHouseName
        {
            get
            {
                if (this.Items.ContainsKey("FulfilmentHouseName"))
                    return this.Items["FulfilmentHouseName"];
                else
                    return null;
            }
        }

        public AppField Vendors
        {
            get
            {
                if (this.Items.ContainsKey("Vendors"))
                    return this.Items["Vendors"];
                else
                    return null;
            }
        }



        
        #endregion

        public abstract List<IValidationError> Validate();

        /// <summary>
        /// creates a DataTable of all fees. use this method get a DataTable to be used as 
        /// a parameter to insert/update fees in primuspayments database
        /// </summary>
        /// <returns></returns>
        public DataTable GetQuestionsTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("GroupID", typeof(int));
            table.Columns.Add("FieldPropertyName", typeof(string));
            table.Columns.Add("FieldValue", typeof(string));
            table.Columns.Add("IsDisplay", typeof(bool));

            DataRow row = null;

            row = table.NewRow();
            row["FieldPropertyName"] = "ProductsServices";
            row["FieldValue"] = this.ProductsServices.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "BusinessLocation";
            row["FieldValue"] = this.BusinessLocation.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "BuildingSize";
            row["FieldValue"] = this.BuildingSize.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "Zone";
            row["FieldValue"] = this.Zone.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "IRSReporting";
            row["FieldValue"] = this.IRSReporting.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "AverageMonthlyVolume";
            row["FieldValue"] = this.AverageMonthlyVolume.Value ?? "0";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "AverageTicketPerTransaction";
            row["FieldValue"] = this.AverageTicketPerTransaction.Value ?? "0";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "HighestTicketAmount";
            row["FieldValue"] = this.HighestTicketAmount.Value ?? "0";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "VendorName";
            row["FieldValue"] = this.VendorName.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "PhoneNumber";
            row["FieldValue"] = this.PhoneNumber.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SalesMethod";
            row["FieldValue"] = this.SalesMethod.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "StoreFront";
            row["FieldValue"] = this.StoreFront.Value ?? "0";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "Internet";
            row["FieldValue"] = this.Internet.Value ?? "0";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "MailOrder";
            row["FieldValue"] = this.MailOrder.Value ?? "0";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "TeleOrder";
            row["FieldValue"] = this.TeleOrder.Value ?? "0";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ReturnPolicy";
            row["FieldValue"] = this.ReturnPolicy.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ProcessAMEX";
            row["FieldValue"] = this.ProcessAMEX.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "AmexStatement";
            row["FieldValue"] = (this.AmexStatement.Value ?? "");
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "AMEXMID";
            row["FieldValue"] = this.AMEXMID.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "NetworkTransactions";
            row["FieldValue"] = this.NetworkTransactions.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "Website";
            row["FieldValue"] = this.Website.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ProcessMethod";
            row["FieldValue"] = this.ProcessMethod.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "Swiped";
            row["FieldValue"] = this.Swiped.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ManualEntry";
            row["FieldValue"] = this.ManualEntry.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);
            
            row = table.NewRow();
            row["FieldPropertyName"] = "BusinessWebsite";
            row["FieldValue"] = this.BusinessWebsite.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ProductSold";
            row["FieldValue"] = this.ProductSold.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ThirdPartySystem";
            row["FieldValue"] = this.ThirdPartySystem.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SystemSoftwareName";
            row["FieldValue"] = this.SystemSoftwareName.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "DeliveryTime";
            row["FieldValue"] = this.DeliveryTime.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "InternationalSales";
            row["FieldValue"] = this.InternationalSales.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ProductServicesOwner";
            row["FieldValue"] = this.ProductServicesOwner.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ConsumersRequired";
            row["FieldValue"] = this.ConsumersRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "FulfillmentHouseRequired";
            row["FieldValue"] = this.FulfillmentHouseRequired.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ThirdPartyVendor";
            row["FieldValue"] = this.ThirdPartyVendor.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "AdvertiseProductServices";
            row["FieldValue"] = this.AdvertiseProductServices.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "WarrantyGuaranty";
            row["FieldValue"] = this.WarrantyGuaranty.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SeasonalBusiness";
            row["FieldValue"] = this.SeasonalBusiness.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "SeasonalMonths";
            row["FieldValue"] = this.SeasonalMonths.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "ConsumersDeposit";
            row["FieldValue"] = this.ConsumersDeposit.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "FulfilmentHouseName";
            row["FieldValue"] = this.FulfilmentHouseName.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FieldPropertyName"] = "Vendors";
            row["FieldValue"] = this.Vendors.Value ?? "";
            row["GroupID"] = (int)eGroups.QuestionSettings;
            row["IsDisplay"] = true;
            table.Rows.Add(row);


            return table;
        }
    }
}
