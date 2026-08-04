using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Fees
{
    public class FeeTemplateService
    {
        protected IFeeTemplateRepository _Repository = null;
        protected ILogging _Log = new Log();

        public FeeTemplateService(IFeeTemplateRepository repository)
        {
            this._Repository = repository;
        }

        public FeeTemplateService(IFeeTemplateRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public void SaveFeeTemplate(FeeTemplate template)
        {
            try
            {
                //validate fee template
                template.Validate();

                //save fee template
                this._Repository.SaveFeeTemplate(template);
            }
            catch (FeeTemplateException ex)
            {
                throw ex;
            }
        }

        public FeeTemplate GetFeeTemplate(int feeTemplateID)
        {
            return this._Repository.GetFeeTemplate(feeTemplateID);
        }

        public List<FeeTemplate> GetFeeTemplates(int salesPartnerID)
        {
            return this._Repository.GetFeeTemplates(salesPartnerID);
        }
    }
}
