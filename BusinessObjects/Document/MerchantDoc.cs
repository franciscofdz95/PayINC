using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;

namespace PaymentXP.BusinessObjects
{

    public class MerchantDoc : MDoc
    {
        public MerchantDoc()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public override string GetRelativeFilePath()
        {
            string path = "";

            if (this.MerchantID > 0)
            {
                path = string.Format("{0}{1}"
                    , ConfigurationManager.AppSettings["MDoc_Output"]
                    , this.MerchantID.ToString()
                    );
            }
            else
            {
                throw new Exception("MerchantID not defined");
            }

            return path;
        }
    }
}
