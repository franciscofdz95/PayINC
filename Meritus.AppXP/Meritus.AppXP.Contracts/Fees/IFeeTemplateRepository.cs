using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// interface for fee template CRUD methods. fee template repository classes must inherit from this interface
    /// and implement all of its methods 
    /// </summary>
    public interface IFeeTemplateRepository
    {
        /// <summary>
        /// save fee template to database
        /// </summary>
        /// <param name="template">fee template to be saved</param>
        void SaveFeeTemplate(FeeTemplate template);

        /// <summary>
        /// retrieve fee template from database
        /// </summary>
        /// <param name="feeTemplateID">fee template id</param>
        /// <returns>fee template object</returns>
        FeeTemplate GetFeeTemplate(int feeTemplateID);

        /// <summary>
        /// retrieves a collection of fee templates for a sales partner
        /// </summary>
        /// <param name="salesPartnerID">sales partner id</param>
        /// <returns>collection of fee templates</returns>
        IEnumerable<FeeTemplate> GetFeeTemplates(int salesPartnerID);
    }
}
