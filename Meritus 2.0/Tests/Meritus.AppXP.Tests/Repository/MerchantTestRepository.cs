using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Merchants;

namespace Meritus.AppXP.Tests.Repository
{
    class MerchantTestRepository : MerchantRepository
    {
        List<string> _ActivationCodes = new List<string>() { "1234", "2345", "99999" };

        public bool ValidateActivationCode(string ActivationCode)
        {
            bool valid = true;

            foreach (string code in _ActivationCodes)
            {
                if (ActivationCode == code)
                    return false;
            }

            return valid;
        }
    }
}
