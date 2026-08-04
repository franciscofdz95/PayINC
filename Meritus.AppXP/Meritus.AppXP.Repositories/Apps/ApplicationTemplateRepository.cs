using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    public class ApplicationTemplateRepository : IApplicationTemplateRepository
    {
        public void SaveTemplate(ApplicationTemplate appTemplate)
        {
            throw new NotImplementedException();
        }

        public ApplicationTemplate GetTemplate(int appTemplateID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ApplicationTemplate> GetTemplates(int salesPartnerID)
        {
            throw new NotImplementedException();
        }
    }
}
