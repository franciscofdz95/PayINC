using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.Merchants
{
    public class MerchantService
    {
        protected IMerchantRepository _Repository = null;
        protected ILogging _Log = new Log();

        public MerchantService(IMerchantRepository repository)
        {
            this._Repository = repository;
        }

        public MerchantService(IMerchantRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public bool ValidateActivationCode(string ActivationCode, string ZID)
        {
            return this._Repository.ValidateActivationCode(ActivationCode, ZID);
        }


    }
}
