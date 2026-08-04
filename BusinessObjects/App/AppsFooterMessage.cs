using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.App
{
    // PXP-10181 RThakur Dynamic Footer Message
    public class AppsFooterMessage
    { 
        private int portalID = 0;
        public int PortalID
        {
            get { return portalID; }
            set { portalID = value; }
        }

        private string portalName = string.Empty;
        public string PortalName
        {
            get { return portalName; }
            set { portalName = value; }
        }

        private string description = string.Empty;
        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        private string footerMessage = string.Empty;
        public string FooterMessage
        {
            get { return footerMessage; }
            set { footerMessage = value; }
        }
    }
}
