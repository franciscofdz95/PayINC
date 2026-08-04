using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    public enum ServiceCategories
    {
        MERCHANT_SERVICES = 1,
        APPROVAL_EXCEPTIONS = 2,
        DEPLOYMENT = 3,
        RESIDUALS = 4,
        FIRST_TEAM = 5,
        INFORMATION = 6,
        MERCHANT = 7,
        BUSINESS = 8,
        CREDITPRODUCTS = 9
    }


    public class MerchantServices
    {

        string m_MerchantServiceID = string.Empty;
        string m_Name = string.Empty;
        string m_Description = string.Empty;
        bool m_Checked = false;

        //Properties

        /// <summary>
        /// MerchantServices.UID
        /// </summary>
        public string MerchantServiceID
        {
            get { return m_MerchantServiceID; }
            set { m_MerchantServiceID = value; }
        }

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public bool Checked
        {
            get { return m_Checked; }
            set { m_Checked = value; }
        }
    }
}
