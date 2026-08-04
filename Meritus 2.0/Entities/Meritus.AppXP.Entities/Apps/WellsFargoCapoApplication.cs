using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    public class WellsFargoCapoApplication : CreditCardApplication
    {
        public WellsFargoCapoApplication()
        {
            this._BankApplication = BankApplication.WellsCapo;
        }
    }
}
