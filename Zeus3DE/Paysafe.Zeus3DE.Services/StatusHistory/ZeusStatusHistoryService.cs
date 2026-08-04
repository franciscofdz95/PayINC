using System;
using System.Collections.Generic;
using System.Linq;
using Paysafe.Zeus3DE.Core;
using Paysafe.Zeus3DE.Data;

namespace Paysafe.Zeus3DE.Services
{
    public class ZeusStatusHistoryService : BaseRepository<ZeusStatusHistory>
    {

        public ZeusStatusHistoryService() { }

        public IEnumerable<ZeusStatusHistory> GetList(Guid merchantAppUID)
        {            
            return this.Get(ZeusStatusHistory => ZeusStatusHistory.MerchantAppUID == merchantAppUID);
        }
    }
}
