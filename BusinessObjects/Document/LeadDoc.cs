using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class LeadDoc : MDoc
    {
        public LeadDoc()
        {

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
                       , "Lead"
                       , this.PrimaryKeyID.ToString()
                       );
            }
            else
            {
                throw new Exception("No LeadID defined");
            }

            return path;
        }
    }

}
