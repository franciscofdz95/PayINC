using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;

namespace Paysafe.RapidConnect.Auth
{

    public  class ParseRCResponse
    {
        public ParseRCResponse()
        {
 
        }

        public ResponseUMF ParseResponse(string responseXML, ResponseType responsetype, CardTypeType cardType)
        {
            if (string.IsNullOrEmpty(responseXML))
            {
                throw new RCResponseException("The Response received is empty.", 3100);
            }

            ResponseUMF rcResponse = new ResponseUMF();

            try
            {
                StringReader reader = new StringReader(responseXML);
                XmlSerializer xs = new XmlSerializer(typeof(GMFMessageVariants));
                GMFMessageVariants responseVar = (GMFMessageVariants)xs.Deserialize(reader);

                if (responsetype == ResponseType.Credit)
                {
                    CreditResponseDetails creditResponse = (CreditResponseDetails)responseVar.Item;

                    rcResponse.CommonGrp = creditResponse.CommonGrp;
                    rcResponse.BillPayGrp = creditResponse.BillPayGrp;
                    rcResponse.CardGrp = creditResponse.CardGrp;
                    rcResponse.MEXCardGrp = creditResponse.MEXCardGrp;
                    rcResponse.AddtlAmtGrp = creditResponse.AddtlAmtGrp;
                    rcResponse.EMVGrp = creditResponse.EMVGrp;
                    rcResponse.TAGrp = creditResponse.TAGrp;
                    rcResponse.TknGrp = creditResponse.TknGrp;
                    rcResponse.EcommGrp = creditResponse.EcommGrp;
                    rcResponse.SecrTxnGrp = creditResponse.SecrTxnGrp;
                    rcResponse.CustInfoGrp = creditResponse.CustInfoGrp;
                    rcResponse.SAGrp = creditResponse.SAGrp;
                    rcResponse.RespGrp = creditResponse.RespGrp;
                    rcResponse.CardInfoRespGrp = creditResponse.CardInfoRespGrp;
                    rcResponse.OrigAuthGrp = creditResponse.OrigAuthGrp;
                    rcResponse.FileDLGrp = creditResponse.FileDLGrp;
                    rcResponse.FraudMitRespGrp = creditResponse.FraudMitRespGrp;

                    switch (cardType)
                    {
                        case CardTypeType.MasterCard:
                            rcResponse.MCGrp = (MCGrp)creditResponse.Item;
                            break;
                        case CardTypeType.Visa:
                            rcResponse.VisaGrp = (VisaGrp)creditResponse.Item;
                            break;
                        case CardTypeType.Amex:
                            rcResponse.AmexGrp = (AmexGrp)creditResponse.Item;
                            break;
                        case CardTypeType.Discover:
                            rcResponse.DSGrp = (DSGrp)creditResponse.Item;
                            break;
                    }

                }
                else if (responsetype == ResponseType.Void)
                {
                    VoidTOReversalResponseDetails voidResponse = (VoidTOReversalResponseDetails)responseVar.Item;

                    rcResponse.CommonGrp = voidResponse.CommonGrp;
                    rcResponse.CardGrp = voidResponse.CardGrp;
                    rcResponse.AddtlAmtGrp = voidResponse.AddtlAmtGrp;
                    rcResponse.EMVGrp = voidResponse.EMVGrp;
                    rcResponse.TAGrp = voidResponse.TAGrp;
                    rcResponse.TknGrp = voidResponse.TknGrp;
                    rcResponse.CustInfoGrp = voidResponse.CustInfoGrp;
                    rcResponse.RespGrp = voidResponse.RespGrp;
                    rcResponse.OrigAuthGrp = voidResponse.OrigAuthGrp;
                    rcResponse.FileDLGrp = voidResponse.FileDLGrp;
                    rcResponse.CanDebitGrp = voidResponse.CanDebitGrp;
                    rcResponse.StoredValueGrp = voidResponse.StoredValueGrp;
                    rcResponse.AltMerchNameAndAddrGrp = voidResponse.AltMerchNameAndAddrGrp;
                    rcResponse.TeleCheckECAGrp = voidResponse.TeleCheckECAGrp;
                    rcResponse.TCNFTFGrp = voidResponse.TCNFTFGrp;
                    rcResponse.PrvLblGrp = voidResponse.PrvLblGrp;
                    rcResponse.EbtGrp = voidResponse.EbtGrp;
                    rcResponse.EWICDetGrp = voidResponse.EWICDetGrp;
                    rcResponse.DebitGrp = voidResponse.DebitGrp;
                    rcResponse.PurchCardlvl2Grp = voidResponse.PurchCardlvl2Grp;
                    rcResponse.OrderGrp = voidResponse.OrderGrp;
                    rcResponse.FltGrp = voidResponse.FltGrp;
                    rcResponse.LodgingGrp = voidResponse.LodgingGrp;

                    switch (cardType)
                    {
                        case CardTypeType.MasterCard:
                            rcResponse.MCGrp = (MCGrp)voidResponse.Item;
                            break;
                        case CardTypeType.Visa:
                            rcResponse.VisaGrp = (VisaGrp)voidResponse.Item;
                            break;
                        case CardTypeType.Amex:
                            rcResponse.AmexGrp = (AmexGrp)voidResponse.Item;
                            break;
                        case CardTypeType.Discover:
                            rcResponse.DSGrp = (DSGrp)voidResponse.Item;
                            break;
                    }

                }
                else if (responsetype == ResponseType.Reject)
                {
                    RejectResponseDetails rejectResponse = (RejectResponseDetails)responseVar.Item;

                    rcResponse.CommonGrp = rejectResponse.CommonGrp;
                    rcResponse.RespGrp = rejectResponse.RespGrp;
                }
                else if (responsetype == ResponseType.PinLessDebit)
                {
                    PinlessDebitResponseDetails pinLessResponse = (PinlessDebitResponseDetails)responseVar.Item;

                    rcResponse.CommonGrp = pinLessResponse.CommonGrp;
                    rcResponse.BillPayGrp = pinLessResponse.BillPayGrp;
                    rcResponse.CardGrp = pinLessResponse.CardGrp;
                    rcResponse.AddtlAmtGrp = pinLessResponse.AddtlAmtGrp;
                    rcResponse.TAGrp = pinLessResponse.TAGrp;
                    
                }


                reader.Close();
                           
            }

            catch (RCResponseException Ex)
            {
                throw new RCResponseException("The Response received is empty.", 3100);
            }


            return rcResponse;
        }

    }
}
         