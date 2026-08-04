using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Records.ODG;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Records
{
    public class DetailMasterCardRecord : DetailRecord
    {
         public DetailMasterCardRecord(TransactionCode trtype, bool isL3)
            : base(trtype, isL3)
        {

        }

         public DetailMasterCardRecord(ITASTransaction trans)
            : base(trans)
        {

        }


         protected override void SetDefaultODGs(ITASTransaction tran)
         {
             base.SetDefaultODGs(tran);

             if(tran.IsLevel2 && !tran.IsLevel3)
             {
                 //send odg 41 with tag "PON"
                 ODG41 odg41 = new ODG41();
                 odg41.SetOptionalDataGroup41(new ODG41Tags("PON", tran.ReferenceNumber, 25, typeof(string), false), 2);
             }
             
             if (tran.IsLevel3)
             {

                 //send odg 41 with tag "PON"
                 ODG41 odg41 = new ODG41();
                 odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string), false), 0);
                 odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal), true), 1);
                 odg41.SetOptionalDataGroup41(new ODG41Tags("PON", tran.ReferenceNumber, 25, typeof(string), false), 2);

                 //send odgs 25, 27
                 this.SetOptionalDataGroup(new ODG25()
                 {
                     TotalAuthAmt = tran.AuthorizedAmt,
                     PurchaseIdFormatCode = PurchaseIdentifierFormat.NotUsed,
                     PurchaseIdentifier = tran.TransactionIdentifier,
                     TaxFlag = tran.LocalTaxFlag,
                     LocalTaxAmt = tran.LocalTaxAmount, //In PXP we only have one TaxAmount on the transaction. 
                     NationalTaxIncluded = false,
                     NationalTaxAmt = 0.00m,
                     PurchaseOrderNo = string.Empty
                 });

                 this.SetOptionalDataGroup(new ODG27()
                 {
                     LineItemCount = tran.Level3LineItems.Count(),
                     DestinationZipCode = tran.DestinationZipCode,
                     ShipFromZipCode = tran.ShipFromZipCode,
                     DestinationCountryCode = "840", //Always USA
                     FreightAmt = tran.FrieghtAmount,
                     DutyAmt = tran.DutyAmount,
                     AlternateTaxAmt = tran.AlternateTaxAmt,  // No Alternate Tax on PXP
                     AlternateTaxIndicator = false //Indicator is false as there is no Alternate Tax on PXP
                     
                 });
             }
         }
    }
}
