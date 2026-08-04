using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    public class AgentDoc : MDoc
    {
        public AgentDoc()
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
                path = string.Format("{0}\\{1}\\{2}"
                       , "Agent"
                       , DateTime.Now.Year.ToString()
                       , DateTime.Now.Month.ToString().PadLeft(2, '0')
                       );
            }
            else
            {
                throw new Exception("AgentID required, but not defined");
            }

            return path;

        }


    }
}
 
