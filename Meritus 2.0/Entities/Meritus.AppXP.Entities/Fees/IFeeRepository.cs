using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// interface for fee CRUD methods. fee repository classes must inherit from this interface
    /// and implement all of its methods or at least throw a MethodNotImplmented exception if
    /// you're too lazy or can't implement any of the methods
    /// </summary>
    public interface IFeeRepository
    {
        /// <summary>
        /// save the fee to the database
        /// </summary>
        /// <param name="fee">fee to be saved</param>
        void SaveFee(AppFee fee);

        /// <summary>
        /// retrieves fee from the database and sets the fee properties
        /// </summary>
        /// <param name="appID">application ID fee is tied too</param>
        /// <returns>fee object</returns>
        AppFee GetFee(int appID);
    }
}
