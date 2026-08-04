using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class SalesPartnerDoc : MDoc
    {
        public SalesPartnerDoc()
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
            if (this.AgentID > 0)
            {
                path = string.Format("{0}\\{1}"
                       , "SalesPartner"
                       , this.AgentID.ToString()
                       );
            }
            else
            {
                throw new Exception("No AgentID defined");
            }

            return path;
        }
    }
}
