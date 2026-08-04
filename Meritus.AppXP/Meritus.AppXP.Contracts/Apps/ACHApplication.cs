using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    public class ACHApplication : Application
    {
        /// <summary>
        /// % of majority of your sales transactions the occur directly to a consumer/business
        /// </summary>
        protected decimal _ProductsSold = decimal.Zero;
        public decimal ProductsSold
        {
            get { return _ProductsSold; }
            set { _ProductsSold = value; }
        }

        /// <summary>
        /// check if the business uses third party system to store or ship goods and services
        /// </summary>
        protected string _IsThirdParty = string.Empty;
        public string IsThirdParty
        {
            set
            {
                _IsThirdParty = value;
            }
            get
            {
                return _IsThirdParty;
            }
        }

        /// <summary>
        /// third party system that is used to store or ship goods and services
        /// </summary>
        protected string _Software = string.Empty;
        public string Software
        {
            get { return _Software; }
            set { _Software = value; }
        }

        /// <summary>
        /// time from when a customer purchases to completed delivery of goods and services
        /// </summary>
        protected decimal _DeliveryTime = 0.0M;
        public decimal DeliveryTime
        {
            get { return _DeliveryTime; }
            set { _DeliveryTime = value; }
        }
    }
}
