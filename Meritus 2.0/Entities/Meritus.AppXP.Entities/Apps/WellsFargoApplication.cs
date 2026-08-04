using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class WellsFargoApplication : CreditCardApplication
    {
        public WellsFargoApplication()
        {
            this._BankApplication = BankApplication.WellsMeritus;
        }
    }
}
