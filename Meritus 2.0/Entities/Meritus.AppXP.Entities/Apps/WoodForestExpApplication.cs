using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.Common;

namespace Meritus.AppXP.Apps
{
    public class WoodForestExpApplication : Application
    {
        public WoodForestExpApplication()
        {
            this._BankApplication = BankApplication.WoodForestExpress;
        }

        public override void Validate()
        {
            List<IValidationError> errors = null;

            //only validate application for partner and merchant in review mode when they are submitting the application at the summary step
            if (this.Mode == ApplicationMode.IsPartner)
            {
                errors = this.ValidateFormatting(this.Step);
            }
            else
            {
                errors = this.ValidateStep(this.Step);

                if (this.Step == ApplicationStep.Business || this.Step == ApplicationStep.Summary)
                {
                   if (string.IsNullOrEmpty(this.Descriptor))
                       errors.Add(new ValidationError((int)AppValidationErrorCode.Descriptor, "Suggested Descriptor is required."));
                }

                if ((this.Mode == ApplicationMode.IsMerchant && (this.Step == ApplicationStep.Processing || this.Step == ApplicationStep.Summary))
                    || ((this.Mode == ApplicationMode.IsPartnerReview || this.Mode == ApplicationMode.IsMerchantReview) && this.Step == ApplicationStep.Summary))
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

                    if (string.IsNullOrWhiteSpace(this._Question.ProcessAMEX.Value))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.AmericanExpress, "Please specify if you are interested in processing American Express transactions."));
                    }
                    else if (this._Question.ProcessAMEX.Value == "1")
                    {
                        //this assumes the applicant selected "Yes, I am currently processing Amex". if they did then
                        //they need to answer the following nested questions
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
                    

                    if (string.IsNullOrWhiteSpace(this._Question.NetworkTransactions.Value))
                        errors.Add(new ValidationError((int)AppValidationErrorCode.Network, "Please specify if you currently accept Visa, MC or Discover transactions"));

                }

            }


            if (Step == ApplicationStep.Processing || Step == ApplicationStep.Summary)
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

                if (this._Question.ProcessAMEX.Value == "1" && this._Question.AmexStatement.Value == "1")
                {
                    if (!string.IsNullOrWhiteSpace(this._Question.AMEXMID.Value) && this._Question.AMEXMID.Value.Length != 10)
                        errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidAmexMID, "Please enter a valid American Express Account Number"));

                }


                if (this._Question.ProcessAMEX.Value != "1")
                {
                    this._Question.AmexStatement.Value = "";
                    this._Question.AMEXMID.Value = "";
                }
                else if (this._Question.AmexStatement.Value != "1")
                {
                    this._Question.AMEXMID.Value = "";
                }

            }

            if (errors != null && errors.Count > 0)
            {
                throw new AppValidationException("Application has encountered validation errors", errors);
            }
        }

    }
}
