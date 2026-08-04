using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Records.ODG;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Records
{
    public class DetailVisaRecord : DetailRecord
    {
        public DetailVisaRecord(TransactionCode trtype, bool isL3)
            : base(trtype, isL3)
        {

        }

        public DetailVisaRecord(ITASTransaction trans)
            : base(trans)
        {


        }

        protected override void SetDefaultODGs(ITASTransaction tran)
        {
            base.SetDefaultODGs(tran);

            //visa always requires 38 and 41 no matter so we'll send them
            //odg 38 needs to be the CAVV response we receive from the auth record
            //please add it, if you can't see if we can get away with hard coding this value
            this.SetOptionalDataGroup(new ODG38("001", tran.CardProductCode==null? "": tran.CardProductCode));

            //set odg 41
            if (!tran.L2L3Qualified)
            {
            ODG41 odg41 = new ODG41();
            odg41.SetOptionalDataGroup41(new ODG41Tags("SQI", " ", 1, typeof(string), false), 0);
            this.SetOptionalDataGroup(odg41);
            }

            if(tran.IsLevel2)
            {
                //As ODG22 is not compatible with ODG25 we can add only one ODG for L2.
                if (!tran.IsLevel3)
                this.SetOptionalDataGroup(new ODG22("0", 0m, tran.TransactionIdentifier));
            }

            if(tran.IsLevel3)
            {

                //in future if we define isLevel2 then move this to the above if condition
                this.SetOptionalDataGroup(new ODG25()
                {
                    TotalAuthAmt = tran.AuthorizedAmt,
                    PurchaseIdFormatCode = PurchaseIdentifierFormat.DirectMarketing,
                    PurchaseIdentifier = tran.TransactionIdentifier,
                    TaxFlag = tran.LocalTaxFlag,
                    LocalTaxAmt = tran.LocalTaxAmount,
                    NationalTaxIncluded = false,
                    NationalTaxAmt = 0.00m,
                    PurchaseOrderNo = string.Empty
                });

                this.SetOptionalDataGroup(new ODG26()
                {
                    LineItemCount = tran.Level3LineItems.Count(),
                    MerchantVATRegNo = string.Empty, //TODO: Take this infor from Zeus
                    CustomerVATRegNo = string.Empty, // We do nto save this on PXP.
                    SummaryCommodityCode = "1234", //Always Hardcoded to 1234.
                    DestinationZipCode = tran.DestinationZipCode,
                    ShipFromZipCode = tran.ShipFromZipCode,
                    DestinationCountryCode = "840", //We only do USA
                    ReferenceNumber = TsysUtility.TsysValidator.Truncate(tran.ReferenceNumber,15),
                    OrderDate = tran.OrderDate.ToString("yyMMdd"),
                    DiscountAmt = tran.DiscountAmount,
                    DutyAmt = tran.DutyAmount,
                    FreightAmt = tran.FrieghtAmount,
                    TaxAmt = tran.TaxAmount,
                    TaxRate = tran.TaxRate //Always Zero as PXP trans does not have a TaxRate
                });
            }
        }
    }
}
