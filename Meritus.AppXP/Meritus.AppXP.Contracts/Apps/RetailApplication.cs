using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MPSUtil;

namespace Meritus.AppXP.Apps
{
    public class RetailApplication : Application
    {

        protected string _ProductsSold = string.Empty;
        protected string _IsThirdParty = string.Empty;
        protected string _Software = string.Empty;
        protected string _DeliveryTime = string.Empty;
        protected decimal _InternationalSales = 0.0M;
        protected string _ProductOwner = string.Empty;
        protected string _IsConsumers = string.Empty;
        protected decimal _ConsumersDeposit = 0.0M;
        protected string _IsFulfillment = string.Empty;
        protected string _FulfilmentHouse = string.Empty;
        protected string _IsVendorList = string.Empty;
        protected string _Vendors = string.Empty;
        protected string _Warranty = string.Empty;
        protected string _IsSeasonal = string.Empty;
        //protected string Advertise = string.Empty;
        //protected string SeasonalMonths = string.Empty;
        

        /// <summary>
        /// % of majority of your sales transactions the occur directly to a consumer/business
        /// </summary>
        public string ProductsSold
        {
            get { return _ProductsSold; }
            set { _ProductsSold = value; }
        }

        /// <summary>
        /// check if the business uses third party system to store or ship goods and services
        /// </summary>
        public string IsThirdParty
        {
            set
            {
                _IsThirdParty = value;
            }
            get
            {
                return _IsThirdParty;
            }
        }

        /// <summary>
        /// third party system that is used to store or ship goods and services
        /// </summary>
        public string Software
        {
            get { return _Software; }
            set { _Software = value; }
        }

        /// <summary>
        /// time from when a customer purchases to completed delivery of goods and services
        /// </summary>
        public string DeliveryTime
        {
            get { return _DeliveryTime; }
            set { _DeliveryTime = value; }
        }

        /// <summary>
        /// transactions processed using international credi cards
        /// </summary>
        public decimal InternationalSales
        {
            get { return _InternationalSales; }
            set { _InternationalSales = value; }
        }

        /// <summary>
        /// ownership of the goods and services sold
        /// </summary>
        public string ProductOwner
        {
            get { return _ProductOwner; }
            set { _ProductOwner = value; }
        }

        /// <summary>
        /// check to see if customer has to give an initial payment for goods or services before they are delivered
        /// </summary>
        public string IsConsumers
        {
            set
            {
                _IsConsumers = value;
            }
            get
            {
                return _IsConsumers;
            }
        }

        /// <summary>
        /// percentage of the total transaction volume that must be paid up front
        /// </summary>
        public decimal ConsumersDeposit
        {
            get { return _ConsumersDeposit; }
            set { _ConsumersDeposit = value; }
        }

        /// <summary>
        /// used to check if fulfillment house is used to store or ship goods and services
        /// </summary>
        public string IsFulfillment
        {
            set
            {
                _IsFulfillment = value;
            }
            get
            {
                return _IsFulfillment;
            }
        }

        /// <summary>
        /// fulfillment house that is used to store or ship goods and services
        /// </summary>
        public string FulfilmentHouse
        {
            get { return _FulfilmentHouse; }
            set { _FulfilmentHouse = value; }
        }

        /// <summary>
        /// used to check if the third party vendor system is used by the business
        /// </summary>
        public string IsVendorList
        {
            set
            {
                _IsVendorList = value;
            }
            get
            {
                return _IsVendorList;
            }
        }

        /// <summary>
        /// third party vendor name
        /// </summary>
        public string Vendors
        {
            get { return _Vendors; }
            set { _Vendors = value; }
        }

        ///// <summary>
        ///// used to store different advertising methods used by business
        ///// this is a checkbox list and we have to see how we can store this on database
        ///// </summary>

        /// <summary>
        /// Warranty or Guaranty that the business provides for their goods and services
        /// </summary>
        public string Warranty
        {
            get { return _Warranty; }
            set { _Warranty = value; }
        }

        /// <summary>
        /// used to check if the business is seasonal
        /// </summary>
        public string IsSeasonal
        {
            set
            {
                _IsSeasonal = value;
            }
            get
            {
                return _IsSeasonal;
            }
        }
        
        ///// <summary>
        ///// used to store all the months that business is active
        ///// this is a checkbox list and we have to see how we can store this on database
        ///// </summary>

        /// <summary>
        /// all the classes that are derived from this class can override or hide this method
        /// </summary>
        public virtual new void Validate()
        {
            if (Validation.if_s(this.ProductsSold, "-1") == "-1")
                throw new AppValidationException(string.Format("You have not answered the question: Who do you primarily do business with?"), (int)AppValidationErrorCode.ProductsSold);

            if (Validation.if_s(this.IsThirdParty, "-1") == "-1")
                throw new AppValidationException(string.Format("You have not answered the question: Do you use any third party system or software to store, process, or transmit cardholder data?"), (int)AppValidationErrorCode.IsThirdParty);

            if (Validation.if_s(this.Software, "-1") == "-1")
                throw new AppValidationException(string.Format("You have not answered the question: What is the name of the third party system or software?"), (int)AppValidationErrorCode.Software);

            if (Validation.if_s(this.DeliveryTime, "-1") == "-1")
                throw new AppValidationException(string.Format("You have not answered the question: How soon does a consumer receive products or services after a transaction has processed?"), (int)AppValidationErrorCode.Software);
            
            decimal total = TinfoStoreFrontSwipedPercent + TinfoInterntPercent + TinfoMailOrderPercent + TinfoTelephoneOrderPercent;

            if (total == 100 && TinfoStoreFrontSwipedPercent < 70)
            {
                if (Validation.if_s(this.InternationalSales, "-1") == "-1")
                    throw new AppValidationException(string.Format("You have not answered the question: What percentage of your transactions are processed with international cards?"), (int)AppValidationErrorCode.InternationalSales);

                if (Validation.if_s(this.ProductOwner, "-1") == "-1")
                    throw new AppValidationException(string.Format("You have not answered the question: who owns the products or services sold?"), (int)AppValidationErrorCode.ProductOwner);

                if (Validation.if_s(this.IsConsumers, "-1") == "-1")
                    throw new AppValidationException(string.Format("You have not answered the question: Are Consumers required to provide deposit for product or services sold?"), (int)AppValidationErrorCode.IsConsumers);

                if (Validation.if_s(this.IsConsumers, "-1") == "1" && Validation.if_dec(this.ConsumersDeposit, 0M) <= 0M)
                    throw new AppValidationException(string.Format("You have not answered the question: What is the Consumer's deposit %?"), (int)AppValidationErrorCode.ConsumersDeposit);

                if (Validation.if_s(this.IsFulfillment, "-1") == "-1")
                    throw new AppValidationException(string.Format("You have not answered the question: Do you have a third party fulfillment house?"), (int)AppValidationErrorCode.IsFulfillment);

                if (Validation.if_s(this.IsFulfillment, "-1") == "1" &&  string.IsNullOrWhiteSpace(this.FulfilmentHouse))
                    throw new AppValidationException(string.Format("You have not answered the question: What is the name of the third party fulfillment house?"), (int)AppValidationErrorCode.Software);

                if (Validation.if_s(this.IsVendorList, "-1") == "-1")
                    throw new AppValidationException(string.Format("You have not answered the question: Do you purchase your goods or services from a third party vendor?"), (int)AppValidationErrorCode.IsVendorList);

                if (Validation.if_s(this.IsVendorList, "-1") == "1" && string.IsNullOrWhiteSpace(this.Vendors))
                    throw new AppValidationException(string.Format("You have not answered the question: What is the name of the third party vendor?"), (int)AppValidationErrorCode.Vendors);

                if (string.IsNullOrWhiteSpace(this.Warranty))
                    throw new AppValidationException(string.Format("Description of your Warranty or Guaranty is required"), (int)AppValidationErrorCode.Warranty);

                if (Validation.if_s(this.IsSeasonal, "-1") == "-1")
                    throw new AppValidationException(string.Format("You have not answered the question: Is your business seasonal?"), (int)AppValidationErrorCode.IsSeasonal);
            }

        }

    }
}
