using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Questions
{
    /// <summary>
    /// base class for Question templates. all implementations of Question templates should inherit
    /// from this class. define all common Question properties here
    /// </summary>
    public class QuestionTemplate : Question
    {
        protected ILogging _Log = new Log();
        protected BankApplication _BankApplication = BankApplication.Unknown;

        public QuestionTemplate(Dictionary<string, AppField> fields)
        {
            this.Items = fields;
        }

        public QuestionTemplate(Dictionary<string, AppField> fields, ILogging log)
        {
            this.Items = fields;
            this._Log = log;
        }

        #region Properties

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

        public int QuestionTemplateID { get; set; }

        public string TemplateName { get; set; }

        public int SalesPartnerID { get; set; }

        public string UserModified { get; set; }

        #endregion

        public override List<IValidationError> Validate()
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (this._BankApplication == Apps.BankApplication.Unknown)
                errors.Add(new ValidationError((int)AppValidationErrorCode.AppBankRequired, "A Bank Application must be assigned to the Question Template"));

            //if the partner decides not to display any questions, then he must provide a default value
            if (!this.BusinessLocation.Display && string.IsNullOrEmpty(this.BusinessLocation.Value))
                errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessLocation, "Business Location is Required."));

            if (!this.BuildingSize.Display && string.IsNullOrEmpty(this.BuildingSize.Value))
                errors.Add(new ValidationError((int)AppValidationErrorCode.BuildingSize, "Approximate Size is Required."));

            if (!this.Zone.Display && string.IsNullOrEmpty(this.Zone.Value))
                errors.Add(new ValidationError((int)AppValidationErrorCode.Zone, "Zone is Required."));

            if (!this.VendorName.Display && string.IsNullOrEmpty(this.VendorName.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.TradeReferenceDBA, "Please enter the Business DBA of your trade reference."));
            }

            if (!this.PhoneNumber.Display && string.IsNullOrEmpty(this.PhoneNumber.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.TradeReferencePhone, "Please provide a business phone number for you trade reference."));
            }

            //validate credit card questions
            //processing volume validation
            decimal avgMonthly;
            decimal avgTransaction;
            decimal highTransaction;

            decimal.TryParse(this.AverageMonthlyVolume.Value, out avgMonthly);

            if (avgMonthly < 0.01M || avgMonthly > 9999999999.99M)
                errors.Add(new ValidationError((int)AppValidationErrorCode.AverageMonthlyVMCVolume, "Invalid Average Monthly Processing Volume."));

            decimal.TryParse(this.AverageTicketPerTransaction.Value, out avgTransaction);

            if (avgTransaction < 0.01M || avgTransaction > 9999999999.99M)
                errors.Add(new ValidationError((int)AppValidationErrorCode.TinfoAverageVMCTicket, "Invalid Average Processing Volume per Transaction."));

            decimal.TryParse(this.HighestTicketAmount.Value, out highTransaction);

            if (highTransaction < 0.01M || highTransaction > 9999999999.99M)
                errors.Add(new ValidationError((int)AppValidationErrorCode.TinfoHighestTicketAmount, "Invalid Highest Processing Volume Per Transaction."));

            if (avgTransaction > avgMonthly && avgTransaction > highTransaction)
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidAvgTicket, "Average Ticket amount cannot be greater than the Monthly Volume Amount and High Ticket Amount."));
            }
            else if (avgTransaction > avgMonthly)
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.AvgTicketHigherThanMonthly, "Average Ticket amount cannot be greater than the Monthly Volume Amount."));
            }
            else if (avgTransaction > highTransaction)
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.AvgTicketHigherThanHigh, "Average Ticket amount cannot be greater than the High Ticket Amount."));
            }

            //questions just for credit care processing
            if (this._BankApplication != Apps.BankApplication.ACHOnly)
            {
                //processing additional information section
                decimal storeFront;
                decimal internet;
                decimal moto;
                decimal tele;

                decimal.TryParse(this.StoreFront.Value, out storeFront);
                decimal.TryParse(this.Internet.Value, out internet);
                decimal.TryParse(this.MailOrder.Value, out moto);
                decimal.TryParse(this.TeleOrder.Value, out tele);

                if ((storeFront + internet + moto + tele) != 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AcceptTransactions, "Percentage of accepted transactions must equal 100%"));

                decimal swiped;
                decimal manual;

                decimal.TryParse(this.Swiped.Value, out swiped);
                decimal.TryParse(this.ManualEntry.Value, out manual);

                if ((swiped + manual) != 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.ProcessTransactions, "Percentage of transaction processed must equal 100%"));

                if (!this.ReturnPolicy.Display && string.IsNullOrEmpty(this.ReturnPolicy.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.ReturnPolicy, "Refund Policy required."));

                if (!this.ProcessAMEX.Display && string.IsNullOrEmpty(this.ProcessAMEX.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AmericanExpress, "Please specify if you are interested in processing American Express transactions."));
                }
                else if (this.ProcessAMEX.Value == "1")
                {
                    //this assumes the applicant selected "Yes, I am currently processing Amex". if they did then
                    //they need to answer the following nested questions
                    if (!this.AmexStatement.Display && string.IsNullOrEmpty(this.AmexStatement.Value))
                        errors.Add(new ValidationError((int)AppValidationErrorCode.AmexStatementSeperate, "Please specify if you currently receive a separate Amex statement"));

                    if (!this.AMEXMID.Display && string.IsNullOrEmpty(this.AMEXMID.Value))
                        errors.Add(new ValidationError((int)AppValidationErrorCode.AmericanExpressMID, "Please enter your current American Express Account Number"));

                }

                if (!this.NetworkTransactions.Display && string.IsNullOrEmpty(this.NetworkTransactions.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.Network, "Please specify if you currently accept Visa, MC or Discover transactions"));


                if (!this.Website.Display && string.IsNullOrEmpty(this.Website.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.Website, "Please specify if you have a website for your business."));
                }
                else if (this.Website.Value == "1")
                {
                    //this assumes the applicant selected "Yes". if they did then
                    //they need to answer the following nested questions
                    if (!this.BusinessWebsite.Display && !this.BusinessWebsite.Value.IsValidWebsite())
                        errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessWebsite, "Please enter a valid website address."));
                }

                //processing merchant profile
                if (!this.BusinessWebsite.Display && string.IsNullOrEmpty(this.ProductSold.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.ProductsSold, "Please specify who you primarily do business with."));


                if (!this.ThirdPartySystem.Display && string.IsNullOrEmpty(this.ThirdPartySystem.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.IsThirdParty, "Please specify if you your business uses any third party system or software to store, process or transmit cardholder data."));
                }
                else if (this.ThirdPartySystem.Value == "1")
                {
                    //this assumes the applicant selected "Yes". if they did then
                    //they need to answer the following nested questions
                    if (!this.ThirdPartyVendor.Display && string.IsNullOrEmpty(this.ThirdPartyVendor.Value))
                        errors.Add(new ValidationError((int)AppValidationErrorCode.Software, "Please specify the name of the third party system or software."));
                }

                if (!this.DeliveryTime.Display && string.IsNullOrEmpty(this.DeliveryTime.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.DeliveryTime, "Please specify the delivery time for products or services."));
                }

                //validate trade ref and moto questions for the following bank app types
                if (this._BankApplication == Apps.BankApplication.WellsCapo ||
                    this._BankApplication == Apps.BankApplication.WellsMeritus ||
                    this._BankApplication == Apps.BankApplication.WoodForest ||
                    this._BankApplication == Apps.BankApplication.WoodForestPropertyManagement)
                {
                    errors.AddRange(this.ValidateMOTOQuestion());
                }
            }

            return errors;
        }

        // for nice debugging.
        public override string ToString()
        {
            return string.Format("{0}: {1}", QuestionTemplateID.ToString(), TemplateName);
        }


        protected List<IValidationError> ValidateMOTOQuestion()
        {
            List<IValidationError> errors = new List<IValidationError>();

            //this assumes sales method/application is retail, so as a result we do not need to
            //validate the moto questionnaire
            if (Validation.if_dec(this.StoreFront.Value, 0M) <= 0 || Validation.if_dec(this.StoreFront.Value, 0M) >= 70)
            {
                return errors;
            }

            decimal dVal;

            if (!this.InternationalSales.Display && string.IsNullOrEmpty(this.InternationalSales.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.InternationalSales, "Please enter the percentage of transactions processed with international cards."));
            }
            else if (!decimal.TryParse(this.InternationalSales.Value, out dVal) || dVal > 100 || dVal < 0)
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidInternationalSales, "Please enter a valid percentage of transactions processed with international cards."));
            }

            if (!this.ProductServicesOwner.Display && string.IsNullOrEmpty(this.ProductServicesOwner.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.ProductOwner, "Please specify who owns products or services sold."));
            }

            if (!this.ConsumersRequired.Display && string.IsNullOrEmpty(this.ConsumersRequired.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.IsConsumers, "Please specify if customers are required to provide a deposit for products or services."));
            }
            else
            {
                //value of "1" assumes the applicant answered "Yes" to a customer deposit required
                if (this.ConsumersRequired.Value == "1")
                {
                    if (!this.ConsumersDeposit.Display && string.IsNullOrEmpty(this.ConsumersDeposit.Value))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.ConsumersDeposit, "Please enter the customer's deposit percentage."));
                    }
                    else if (!decimal.TryParse(this.ConsumersDeposit.Value, out dVal) || dVal > 100 || dVal < 0)
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidConsumersDeposit, "Please enter a valid customer deposit percentage."));
                    }
                }
            }


            if (!this.FulfillmentHouseRequired.Display && string.IsNullOrEmpty(this.FulfillmentHouseRequired.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.IsFulfillment, "Please specify if you have a third party fulfillment house."));
            }
            else
            {
                //value of "1" assumes the applicant answered "Yes" to the 3rd party fulfillment house
                if (this.FulfillmentHouseRequired.Value == "1")
                {
                    if (!this.FulfilmentHouseName.Display && string.IsNullOrEmpty(this.FulfilmentHouseName.Value))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.FulfillmentHouseName, "Please enter the name of the third party fulfillment house."));
                    }
                }
            }

            if (!this.ThirdPartyVendor.Display && string.IsNullOrEmpty(this.ThirdPartyVendor.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.IsVendorList, "Please specify if you purchase goods or service from a third party vendor."));
            }
            else
            {
                //value of "1" assumes the applicant answered "Yes" to the 3rd party vendor
                if (this.ThirdPartyVendor.Value == "1")
                {
                    if (!this.Vendors.Display && string.IsNullOrEmpty(this.Vendors.Value))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.Vendors, "Please enter the name of the third party vendor."));
                    }
                }
            }

            if (!this.AdvertiseProductServices.Display && string.IsNullOrEmpty(this.AdvertiseProductServices.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.Advertisements, "Please select how you advertise your products or services."));
            }

            if (!this.WarrantyGuaranty.Display && string.IsNullOrEmpty(this.WarrantyGuaranty.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.Warranty, "Please give a brief description of your warranty or guaranty."));
            }

            if (!this.SeasonalBusiness.Display && string.IsNullOrEmpty(this.SeasonalBusiness.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.IsSeasonal, "Please specify if your business is seasonal."));
            }
            else
            {
                //value of "1" assumes the applicant answered "Yes" to seasonal business
                if (this.SeasonalBusiness.Value == "1")
                {
                    if (!this.SeasonalMonths.Display && string.IsNullOrEmpty(this.SeasonalMonths.Value))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.SeasonalMonths, "Please specify the months of the year you operate in."));
                    }
                }
            }

            return errors;
        }
    }
}
