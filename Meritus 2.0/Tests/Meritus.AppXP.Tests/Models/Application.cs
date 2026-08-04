using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Tests.Models
{
    public class Application : Apps.Application
    {
        public new int SalesPartnerID
        {
            get { return _SalesPartnerID; }
            set { _SalesPartnerID = value; }
        }
    }

}
