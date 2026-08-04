using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Questions
{
    public class QuestionTemplateService
    {
        protected IQuestionTemplateRepository _TemplateRepository;


        protected ILogging _Log = new Log();

        public QuestionTemplateService(IQuestionTemplateRepository repository)
        {
            this._TemplateRepository = repository;

        }

        public QuestionTemplateService(IQuestionTemplateRepository repository, ILogging log)
        {
            this._Log = log;
            this._TemplateRepository = repository;
        }

        public QuestionTemplate GetQuestionTemplate(int salesPartnerID, int templateID)
        {
            return this._TemplateRepository.GetQuestionTemplate(salesPartnerID, templateID);
        }

        public IEnumerable<QuestionTemplate> GetQuestionTemplates(int salesPartnerID)
        {
            return this._TemplateRepository.GetQuestionTemplates(salesPartnerID);
        }

        public void SaveQuestionTemplate(QuestionTemplate template)
        {
            try
            {
                //validate Question template
                template.Validate();

                //save Question template
                this._TemplateRepository.SaveQuestionTemplate(template);
            }
            catch (QuestionTemplateException ex)
            {
                throw ex;
            }
        }
    }
}
