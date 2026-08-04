using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Records.ODG;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Records
{
    public class DetailAmericanExpressRecord : DetailRecord
    {
         public DetailAmericanExpressRecord(TransactionCode trtype, bool isL3)
            : base(trtype, isL3)
        {

        }

         public DetailAmericanExpressRecord(ITASTransaction trans)
            : base(trans)
        {

        }


         protected override void SetDefaultODGs(ITASTransaction tran)
         {
             base.SetDefaultODGs(tran);

             if (tran.IsLevel2)
             {
                 //send odgs 21, 39
                 //CardHolderReference and ChargeDiscriptro are passes as Empty always.
                 this.SetOptionalDataGroup(new ODG21(tran.ReferenceNumber,"" ,tran.DestinationZipCode, tran.TaxAmount, ""));

                 this.SetOptionalDataGroup(new ODG39("",tran.TaxAmount));
                    
             }
         }
    }
}
