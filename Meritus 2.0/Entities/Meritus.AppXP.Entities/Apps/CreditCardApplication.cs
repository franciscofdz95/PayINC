using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class CreditCardApplication : Application
    {

        /// <summary>
        /// all the classes that are derived from this class can override or hide this method
        /// </summary>
        public override void Validate()
        {
            List<IValidationError> errors = null;

            if (this.Mode == ApplicationMode.IsPartner)
            {
                errors = this.ValidateFormatting(this.Step);
            }
            else
            {
                errors = this.ValidateStep(this.Step);
                
                if ((this.Mode == ApplicationMode.IsMerchant && (this.Step == ApplicationStep.Processing || this.Step == ApplicationStep.Summary))
                        || ((this.Mode == ApplicationMode.IsPartnerReview || this.Mode == ApplicationMode.IsMerchantReview) && this.Step == ApplicationStep.Summary))
                {
                    errors.AddRange(this.ValidateTradeReference());
                    errors.AddRange(this.ValidateMerchantProfile());                    
                    errors.AddRange(this.ValidateMOTOQuestion());
                }
            }

            errors.AddRange(ValidateProcessingFormat(this.Step));
            
            if (errors != null && errors.Count > 0)
            {
                throw new AppValidationException("Application has encountered validation errors", errors);
            }

        }

        protected override List<IValidationError> ValidateStep(ApplicationStep step)
        {
            List<IValidationError> errors = base.ValidateStep(step);
            

            if (step == ApplicationStep.Processing || step == ApplicationStep.Summary)
            {

                decimal swiped;
                decimal manual;

                if (Validation.IsValidDec(this._Question.Swiped.Value) && Validation.IsValidDec(this._Question.ManualEntry.Value))
                {
                    decimal.TryParse(this._Question.Swiped.Value, out swiped);
                    decimal.TryParse(this._Question.ManualEntry.Value, out manual);

                    if ((swiped + manual) <= 0)
                        errors.Add(new ValidationError((int)AppValidationErrorCode.ProcessTransactions, "Percentage of transaction processed must be greater than 0."));
                }


                if (string.IsNullOrWhiteSpace(this._Question.ReturnPolicy.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.ReturnPolicy, "Refund Policy is required."));


                if (string.IsNullOrWhiteSpace(this._Question.ProcessAMEX.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AmericanExpress, "Please specify if you are interested in processing American Express transactions."));
                }
                else if (this._Question.ProcessAMEX.Value == "1")
                {
                    //this assumes the applicant selected "Yes, I am currently processing Amex". if they did then
                    //they need to answer the following nested questions
                    if (this._Question.AmexStatement.AppVisibility)
                    {
                        if (string.IsNullOrWhiteSpace(this._Question.AmexStatement.Value))
                        {
                            errors.Add(new ValidationError((int)AppValidationErrorCode.AmexStatementSeperate, "Please specify if you currently receive a separate Amex statement"));
                        }
                        else if (this._Question.AmexStatement.Value == "1")
                        {
                            if (string.IsNullOrWhiteSpace(this._Question.AMEXMID.Value))
                                errors.Add(new ValidationError((int)AppValidationErrorCode.AmericanExpressMID, "Please enter your current American Express Account Number"));
                        }
                    }
                    else if(this._Question.AMEXMID.AppVisibility && string.IsNullOrWhiteSpace(this._Question.AMEXMID.Value))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.AmericanExpressMID, "Please enter your current American Express Account Number"));
                    }

                }
                

                if (string.IsNullOrWhiteSpace(this._Question.NetworkTransactions.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.Network, "Please specify if you currently accept Visa, MC or Discover transactions"));


            }
            
            return errors;        

        }

        protected List<IValidationError> ValidateProcessingFormat(ApplicationStep step)
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (step == ApplicationStep.Processing || step == ApplicationStep.Summary)
            {

                decimal swiped;
                decimal manual;

                decimal.TryParse(this._Question.Swiped.Value, out swiped);
                decimal.TryParse(this._Question.ManualEntry.Value, out manual);

                if (!Validation.IsValidDec(this._Question.Swiped.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidSwiped, "Invalid swiped percentage: percentage must be a numeric value between 0 and 100"));
                }
                else if (swiped < 0 || swiped > 100)
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidSwiped, "Invalid swiped percentage: percentage must be a numeric value between 0 and 100"));
                }

                if (!Validation.IsValidDec(this._Question.ManualEntry.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidManual, "Invalid manual entry percentage: percentage must be a numeric value between 0 and 100"));
                }
                else if (manual < 0 || manual > 100)
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidManual, "Invalid manual entry percentage: percentage must be a numeric value between 0 and 100"));
                }

                if ((swiped + manual) > 0 && (swiped + manual) != 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.ProcessTransactions, "Percentage of transaction processed must equal 100%"));

                if (this._Question.ProcessAMEX.Value == "1")
                {
                    if ((this._Question.AmexStatement.Value == "1" && this._Question.AmexStatement.AppVisibility) || !this._Question.AmexStatement.AppVisibility)
                    {
                        if (!string.IsNullOrWhiteSpace(this._Question.AMEXMID.Value) && this._Question.AMEXMID.Value.Length != 10)
                            errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidAmexMID, "Please enter a valid American Express Account Number"));
                    }
                }

                if (this._Question.ProcessAMEX.Value != "1")
                {
                    this._Question.AmexStatement.Value = "";
                    this._Question.AMEXMID.Value = "";
                }
                else if (this._Question.AmexStatement.Value != "1" && this._Question.AmexStatement.AppVisibility)
                {
                    this._Question.AMEXMID.Value = "";
                }

            }

            return errors;

        }

        protected override List<IValidationError> ValidateMOTOQuestion()
        {
            List<IValidationError> errors = new List<IValidationError>();

            //this assumes sales method/application is retail, so as a result we do not need to
            //validate the moto questionnaire
            if (Validation.if_dec(this._Question.StoreFront.Value,0M) <= 0 || Validation.if_dec(this._Question.StoreFront.Value,0M) >= 70)
            {
                return errors;
            }

            decimal dVal;

            if (this._Question.InternationalSales.AppVisibility)
            {
                if (string.IsNullOrWhiteSpace(this._Question.InternationalSales.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InternationalSales, "Please enter the percentage of transactions processed with international cards."));
                }
                else if (!decimal.TryParse(this._Question.InternationalSales.Value, out dVal) || dVal > 100 || dVal < 0)
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidInternationalSales, "Please enter a valid percentage of transactions processed with international cards."));
                }
            }

            if (this._Question.ProductServicesOwner.AppVisibility && string.IsNullOrWhiteSpace(this._Question.ProductServicesOwner.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.ProductOwner, "Please specify who owns products or services sold."));
            }

            if (this._Question.ConsumersRequired.AppVisibility)
            {
                if (string.IsNullOrWhiteSpace(this._Question.ConsumersRequired.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.IsConsumers, "Please specify if customers are required to provide a deposit for products or services."));
                }
                else
                {
                    //value of "1" assumes the applicant answered "Yes" to a customer deposit required
                    if (this._Question.ConsumersRequired.Value == "1")
                    {
                        if (string.IsNullOrWhiteSpace(this._Question.ConsumersDeposit.Value))
                        {
                            errors.Add(new ValidationError((int)AppValidationErrorCode.ConsumersDeposit, "Please enter the customer's deposit percentage."));
                        }
                        else if (!decimal.TryParse(this._Question.ConsumersDeposit.Value, out dVal) || dVal > 100 || dVal < 0)
                        {
                            errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidConsumersDeposit, "Please enter a valid customer deposit percentage."));
                        }
                    }
                }
            }

            if (this._Question.FulfillmentHouseRequired.AppVisibility)
            {
                if (string.IsNullOrWhiteSpace(this._Question.FulfillmentHouseRequired.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.IsFulfillment, "Please specify if you have a third party fulfillment house."));
                }
                else
                {
                    //value of "1" assumes the applicant answered "Yes" to the 3rd party fulfillment house
                    if (this._Question.FulfillmentHouseRequired.Value == "1")
                    {
                        if (string.IsNullOrWhiteSpace(this._Question.FulfilmentHouseName.Value))
                        {
                            errors.Add(new ValidationError((int)AppValidationErrorCode.FulfillmentHouseName, "Please enter the name of the third party fulfillment house."));
                        }
                    }
                }
            }

            if (this._Question.ThirdPartyVendor.AppVisibility)
            {
                if (string.IsNullOrWhiteSpace(this._Question.ThirdPartyVendor.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.IsVendorList, "Please specify if you purchase goods or service from a third party vendor."));
                }
                else
                {
                    //value of "1" assumes the applicant answered "Yes" to the 3rd party vendor
                    if (this._Question.ThirdPartyVendor.Value == "1")
                    {
                        if (string.IsNullOrWhiteSpace(this._Question.Vendors.Value))
                        {
                            errors.Add(new ValidationError((int)AppValidationErrorCode.Vendors, "Please enter the name of the third party vendor."));
                        }
                    }
                }
            }


            if (this._Question.AdvertiseProductServices.AppVisibility && string.IsNullOrWhiteSpace(this._Question.AdvertiseProductServices.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.Advertisements, "Please select how you advertise your products or services."));
            }

            if (this._Question.WarrantyGuaranty.AppVisibility && string.IsNullOrWhiteSpace(this._Question.WarrantyGuaranty.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.Warranty, "Please give a brief description of your warranty or guaranty."));
            }


            if (this._Question.SeasonalBusiness.AppVisibility)
            {
                if (string.IsNullOrWhiteSpace(this._Question.SeasonalBusiness.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.IsSeasonal, "Please specify if your business is seasonal."));
                }
                else
                {
                    //value of "1" assumes the applicant answered "Yes" to seasonal business
                    if (this._Question.SeasonalBusiness.Value == "1")
                    {
                        if (string.IsNullOrWhiteSpace(this._Question.SeasonalMonths.Value))
                        {
                            errors.Add(new ValidationError((int)AppValidationErrorCode.SeasonalMonths, "Please specify the months of the year you operate in."));
                        }
                    }
                }
            }

            return errors;
        }

    }
}
