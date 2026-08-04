using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    /// <summary>
    /// this interface defines all CRUD methods related to application templates. make sure all application template
    /// repository implementations inherit from this interface. 
    /// </summary>
    public interface IApplicationTemplateRepository
    {
        /// <summary>
        /// saves application template
        /// </summary>
        /// <param name="appTemplate">application template to be saved</param>
        void SaveAppTemplate(ApplicationTemplate appTemplate);

        /// <summary>
        /// retrieves an application template
        /// </summary>
        /// <param name="appTemplateID">application template ID</param>
        /// <returns>application template</returns>
        ApplicationTemplate GetAppTemplate(int appTemplateID);

        /// <summary>
        /// retrieves an IEnumerable collection of application templates for a sales parter
        /// </summary>
        /// <param name="salesPartnerID">sales partner id</param>
        /// <returns>collection of application templates for a given sales partner</returns>
        IEnumerable<ApplicationTemplate> GetAppTemplates(int salesPartnerID);

    }
}
