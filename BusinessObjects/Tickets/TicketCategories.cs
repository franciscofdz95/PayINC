using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class TicketCategories
    {
        string m_CatID = string.Empty;
        string m_DepartmentID = string.Empty;
        string m_Name = string.Empty;
        string m_CategoryDescription = string.Empty;
        string m_DepartmentName = string.Empty;

        public string CatID
        {
            get { return m_CatID; }
            set { m_CatID = value; }
        }
        
        public string DepartmentID
        {
            get { return m_DepartmentID; }
            set { m_DepartmentID = value; }
        }
        
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }
        
        public string CategoryDescription
        {
            get { return m_CategoryDescription; }
            set { m_CategoryDescription = value; }
        }

        public string DepartmentName
        {
            get { return m_DepartmentName; }
            set { m_DepartmentName = value; }
        }

        public string NameWithDept { get; set; }

        public int ParentID { get; set; }

        public bool ShowMerchant { get; set; }

        public bool ShowPaymentXP { get; set; }

        public bool ShowZeus { get; set; }

        public bool ShowAgent { get; set; }
    }
}
