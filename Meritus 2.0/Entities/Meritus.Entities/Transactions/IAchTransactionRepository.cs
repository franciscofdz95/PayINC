using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Transactions
{
    public interface IAchTransactionRepository
    {
        /// <summary>
        /// check if the routing number is numeric and 9 digits length
        /// Validate the routing number against the ACH Banks table
        /// </summary>
        /// <param name="RoutingNumber">Routing Number</param>
        
        bool ValidateRouting(string RoutingNumber);

    }
}
