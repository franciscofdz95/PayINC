using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    public class ChargebackDoc : MDoc
    {
        public ChargebackDoc()
        {
            //
            // TODO: Add constructor logic here
            //
        }
       

        /// <summary>
        /// returns the final path WITHOUT trailing slash!
        /// </summary>
        /// <returns></returns>
        public override string GetRelativeFilePath()
        {
            string path = "";

            if (this.PrimaryKeyID > 0)
            {
                path = string.Format("{0}\\{1}"
                           , "Chargeback"
                           , this.PrimaryKeyID.ToString()
                           );
            }
            else
            {
                throw new Exception("Chargeback CaseID not defined");
            }

            return path;
        }


    }
}
