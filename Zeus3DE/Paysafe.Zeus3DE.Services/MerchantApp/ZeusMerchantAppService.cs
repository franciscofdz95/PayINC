using Paysafe.Zeus3DE.Core;
using Paysafe.Zeus3DE.Data;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
//using System.Data.Entity.Infrastructure;

namespace Paysafe.Zeus3DE.Services
{
    public class ZeusMerchantAppService : BaseRepository<ZeusMerchantApp>
    {
        public ZeusMerchantAppService() { }

        public Guid GetMerchantAppUIDFromID(int ZID)
        {
            Guid _return = new Guid();
            try
            {
                _return = Get(x => x.ID == ZID).FirstOrDefault().UID; 
            }
            catch (Exception ex)
            {
            
            }
            //DbRawSqlQuery<ZeusMerchantApp> data = DAL.pp.SqlQuery<ZeusMerchantApp>("Select UID,StatusUID from PrimusPayments.dbo.MerchantApps where ID=" + ZID);
           // return DAL.pp.SqlQuery<Guid>("Select UID from PrimusPayments.dbo.MerchantApps where ID=" + ZID).FirstOrDefault();
            return _return;
        }

        public ZeusMerchantApp GetByZID(int ZID)
        {
            ZeusMerchantApp _return = new ZeusMerchantApp();
            try
            {
                _return = Get(x => x.ID == ZID).FirstOrDefault();
                //_return = Find(ZID);
            }
            catch (Exception ex)
            {

            }
            return _return;
        }
    }
}
