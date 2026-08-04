using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Questions
{
    public interface IQuestionTemplateRepository
    {
        /// <summary>
        /// save Question template to database
        /// </summary>
        /// <param name="template">Question template to be saved</param>
        void SaveQuestionTemplate(QuestionTemplate template);

        /// <summary>
        /// retrieve Question template from database
        /// </summary>
        /// <param name="feeTemplateID">Question template id</param>
        /// <returns>Question template object</returns>
        QuestionTemplate GetQuestionTemplate(int salesPartnerID, int QuestionTemplateID);

        /// <summary>
        /// retrieves a collection of Question templates for a sales partner
        /// </summary>
        /// <param name="salesPartnerID">sales partner id</param>
        /// <returns>collection of Question templates</returns>
        IEnumerable<QuestionTemplate> GetQuestionTemplates(int salesPartnerID);
    }
}
