using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.Common;

namespace Meritus.AppXP.Apps
{
    public class ACHApplication : Application
    {
        public ACHApplication()
        {
            this._BankApplication = BankApplication.ACHOnly;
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
                              

                if ((this.Mode == ApplicationMode.IsMerchant && (this.Step == ApplicationStep.Processing || this.Step == ApplicationStep.Summary))
                    ||((this.Mode == ApplicationMode.IsPartnerReview || this.Mode == ApplicationMode.IsMerchantReview) && this.Step == ApplicationStep.Summary))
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
                    
                    
                    errors.AddRange(this.ValidateTradeReference());
                    errors.AddRange(this.ValidateMerchantProfile());                    
                    errors.AddRange(this.ValidateMOTOQuestion());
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
                
            }

            if (errors != null && errors.Count > 0)
            {
                throw new AppValidationException("Application has encountered validation errors", errors);
            }
        }
        
    }
}
