using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AppsProductFulfillment
    {         
        int appsproductfulfillmentID;
        [ParameterIgnore()]
        public int AppsProductFulfillmentID
        {
            get { return appsproductfulfillmentID; }
            set { appsproductfulfillmentID = value; }
        }

        int appid;
        public int AppID
        {
            get { return appid; }
            set { appid = value; }
        }

        int productID;
        public int ProductID
        {
            get { return productID; }
            set { productID = value; }
        }

        string period;
        public string Period
        {
            get { return period; }
            set { period = value; }
        }
        
        decimal percentage;
        public decimal Percentage
        {
            get { return percentage; }
            set { percentage = value; }
        }

    }
}
