using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Questions
{
    public class AppQuestion : Question
    {
        protected ILogging _Log = new Log();
        protected int _ApplicationID = 0;

        public AppQuestion()
        {
            this.Items = new Dictionary<string, AppField>();

            InitAppQuestion();
        }

        public AppQuestion(Dictionary<string, AppField> fields)
        {
            this.Items = fields;
        }

        public AppQuestion(Dictionary<string, AppField> fields, ILogging log)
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

        protected virtual void InitAppQuestion()
        {
            this.Items.Add("ProductsServices", new AppField());
            this.Items.Add("BusinessLocation", new AppField());
            this.Items.Add("BuildingSize", new AppField());
            this.Items.Add("Zone", new AppField());
            this.Items.Add("AverageMonthlyVolume", new AppField());
            this.Items.Add("AverageTicketPerTransaction", new AppField());
            this.Items.Add("HighestTicketAmount", new AppField());
            this.Items.Add("VendorName", new AppField());
            this.Items.Add("PhoneNumber", new AppField());
            this.Items.Add("SalesMethod", new AppField());
            this.Items.Add("StoreFront", new AppField());
            this.Items.Add("Internet", new AppField());
            this.Items.Add("MailOrder", new AppField());
            this.Items.Add("TeleOrder", new AppField());
            this.Items.Add("ReturnPolicy", new AppField());
            this.Items.Add("ProcessAMEX", new AppField());
            this.Items.Add("NetworkTransactions", new AppField());
            this.Items.Add("Website", new AppField());
            this.Items.Add("AmexStatement", new AppField());
            this.Items.Add("ProcessMethod", new AppField());
            this.Items.Add("Swiped", new AppField());
            this.Items.Add("ManualEntry", new AppField());
            this.Items.Add("AMEXMID", new AppField());
            this.Items.Add("BusinessWebsite", new AppField());
            this.Items.Add("ProductSold", new AppField());
            this.Items.Add("ThirdPartySystem", new AppField());
            this.Items.Add("SystemSoftwareName", new AppField());
            this.Items.Add("DeliveryTime", new AppField());
            this.Items.Add("InternationalSales", new AppField());
            this.Items.Add("ProductServicesOwner", new AppField());
            this.Items.Add("ConsumersRequired", new AppField());
            this.Items.Add("FulfillmentHouseRequired", new AppField());
            this.Items.Add("ThirdPartyVendor", new AppField());
            this.Items.Add("AdvertiseProductServices", new AppField());
            this.Items.Add("WarrantyGuaranty", new AppField());
            this.Items.Add("SeasonalBusiness", new AppField());
            this.Items.Add("SeasonalMonths", new AppField());
            this.Items.Add("ConsumersDeposit", new AppField());
            this.Items.Add("FulfilmentHouseName", new AppField());
            this.Items.Add("Vendors", new AppField());
            this.Items.Add("IRSReporting", new AppField());

        }





        public override List<IValidationError> Validate()
        {
            throw new NotImplementedException();
        }
    }
}
