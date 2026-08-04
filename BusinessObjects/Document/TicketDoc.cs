using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    public class TicketDoc : MDoc
    {
        public TicketDoc()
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
                       , "Ticket"
                       , this.PrimaryKeyID.ToString()
                       );
            }
            else
            {
                throw new Exception("No TicketID defined");
            }

            return path;
        }
    }
}
