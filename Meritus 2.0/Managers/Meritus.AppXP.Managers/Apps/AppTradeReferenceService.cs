using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Owners;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class AppTradeReferenceService
    {
        
        protected IAppTradeReferenceRepository _Repository = null;
        protected ILogging _Log = new Log();

        public AppTradeReferenceService(IAppTradeReferenceRepository repository)
        {
            this._Repository = repository;
        }

        public AppTradeReferenceService(IAppTradeReferenceRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public void DeleteTradeReferences(int ApplicationID)
        {
            this._Repository.DeleteTradeReferences(ApplicationID);
        }

        public void SaveTradeReference(AppTradeReference appTD)
        {
            try
            {                
                //save tradereference
                this._Repository.SaveTradeReference(appTD);
            }
            catch (ApplicationException ex)
            {
                throw ex;
            }
        }

        public AppTradeReference GetTradeReference(int TradeReferenceID)
        {
            return this._Repository.GetTradeReference(TradeReferenceID);
        }

        public IEnumerable<AppTradeReference> GetTradeReferences(int ApplicationID)
        {
            return this._Repository.GetTradeReferences(ApplicationID);
        }
       
    }
}
