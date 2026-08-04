using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class WoodForestDirectSalesApplication : CreditCardApplication
    {
        public WoodForestDirectSalesApplication()
        {
            this._BankApplication = BankApplication.WoodForestDirectSales;
        }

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

            if (errors != null && errors.Count > 0)
            {
                throw new AppValidationException("Application has encountered validation errors", errors);
            }
        }

    }
}
