using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Merchants
{
    public interface IMerchantRepository
    {
        /// <summary>
        /// Validate the routing number against the ACH Banks table
        /// </summary>
        /// <param name="TransRouteNumber">Trans Route Number</param>
        bool ValidateActivationCode(string ActivationCode, string ZID);

    }
}
