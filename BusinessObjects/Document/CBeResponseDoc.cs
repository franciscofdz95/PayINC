using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class CBeResponseDoc : MDoc
    {
        public CBeResponseDoc()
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
                           , "CBeResponse"
                           , this.PrimaryKeyID.ToString()
                           );
            }
            else
            {
                throw new Exception("CBeResponse CaseID not defined");
            }

            return path;
        }
    }
}
