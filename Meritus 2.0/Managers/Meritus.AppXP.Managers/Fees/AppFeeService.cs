using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Fees
{
    public class AppFeeService
    {
        protected IFeeRepository _Repository = null;
        protected ILogging _Log = new Log();

        public AppFeeService(IFeeRepository repository)
        {
            this._Repository = repository;
        }

        public AppFeeService(IFeeRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public void SaveFee(AppFee fee)
        {
            try
            {
                //validate fee template
                fee.Validate();

                //save fee template
                this._Repository.SaveFee(fee);
            }
            catch (FeeException ex)
            {
                throw ex;
            }
        }

        public AppFee GetFee(int appID)
        {
            return this._Repository.GetFee(appID);
        }
    }
}
