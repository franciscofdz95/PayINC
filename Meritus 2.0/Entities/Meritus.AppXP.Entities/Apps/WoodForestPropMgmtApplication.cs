using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.Common;

namespace Meritus.AppXP.Apps
{
    public class WoodForestPropMgmtApplication : Application
    {
        public WoodForestPropMgmtApplication()
        {
            this._BankApplication = BankApplication.WoodForestPropertyManagement;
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
                    || ((this.Mode == ApplicationMode.IsPartnerReview || this.Mode == ApplicationMode.IsMerchantReview) && this.Step == ApplicationStep.Summary))
                {
                   
                    errors.AddRange(ValidateTradeReference());              
                    
                    if (string.IsNullOrWhiteSpace(this._Question.ReturnPolicy.Value))
                        errors.Add(new ValidationError((int)AppValidationErrorCode.ReturnPolicy, "Refund Policy is required."));

                    if (string.IsNullOrWhiteSpace(this._Question.NetworkTransactions.Value))
                        errors.Add(new ValidationError((int)AppValidationErrorCode.Network, "Please specify if you currently accept Visa, MC or Discover transactions"));

                }
            }
                        
            if (errors != null && errors.Count > 0)
            {
                throw new AppValidationException("Application has encountered validation errors", errors);
            }
        }
    }
}
