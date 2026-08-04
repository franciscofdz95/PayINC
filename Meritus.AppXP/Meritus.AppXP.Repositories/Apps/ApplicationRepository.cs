using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    public class ApplicationRepository : IApplicationRepository
    {
        public void SaveApp(IApplication app)
        {
            throw new NotImplementedException();
        }

        public IApplication GetApplication(int appID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IApplication> GetApplications(int salesPartnerID)
        {
            throw new NotImplementedException();
        }
    }
}
