using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace CBMSCommon
{
    public class Core
    {
        public static CBResponse GetResponseObject(string MerchantID, int CBCaseID)
        {
            CBResponse objCBResp = null;

            Hashtable ht = new Hashtable();

            ht.Add("@MerchantID", MerchantID);
            ht.Add("@CBCaseID", CBCaseID);
            List<CBResponse> liCBResp = DataCBResponse.SelectCBResponse(ht);

            if (liCBResp != null)
            {
                if (liCBResp.Count == 1)
                {
                    objCBResp = liCBResp[0];
                }
                else
                {
                    throw new Exception("This chargeback case has more than 1 response when it shouldn't.");
                }

            }
            else
            {
                objCBResp = new CBResponse();
                objCBResp.CBCaseID = CBCaseID;
            }

            return objCBResp;
        }
    }
}
