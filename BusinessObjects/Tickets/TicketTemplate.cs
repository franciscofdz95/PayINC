using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class TicketTemplate
    {
        int m_TicketTemplateID;
        string m_TicketTemplateName = string.Empty;
        string m_Description = string.Empty;
        string m_Issue = string.Empty;
        int m_DepartmentID;
        int m_CategoryID;
        int m_SubCategoryID;
        int m_DueDays;
        int m_OfficeID;
        bool m_IsActive;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateCreated;
        DateTime m_DateUpdated;
        DateTime m_DateCreatedUTC;
        DateTime m_DateUpdatedUTC;

        public int TicketTemplateID
        {
            get { return m_TicketTemplateID; }
            set { m_TicketTemplateID = value; }
        }

        public string TicketTemplateName
        {
            get { return m_TicketTemplateName; }
            set { m_TicketTemplateName = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public string Issue
        {
            get { return m_Issue; }
            set { m_Issue = value; }
        }

        public int DepartmentID
        {
            get { return m_DepartmentID; }
            set { m_DepartmentID = value; }
        }

        public int CategoryID
        {
            get { return m_CategoryID; }
            set { m_CategoryID = value; }
        }

        public int SubCategoryID
        {
            get { return m_SubCategoryID; }
            set { m_SubCategoryID = value; }
        }

        public int DueDays
        {
            get { return m_DueDays; }
            set { m_DueDays = value; }
        }

        public int OfficeID
        {
            get { return m_OfficeID; }
            set { m_OfficeID = value; }
        }

        public bool IsActive
        {
            get { return m_IsActive; }
            set { m_IsActive = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }

        public DateTime DateCreatedUTC
        {
            get { return m_DateCreatedUTC; }
            set { m_DateCreatedUTC = value; }
        }

        public DateTime DateUpdatedUTC
        {
            get { return m_DateUpdatedUTC; }
            set { m_DateUpdatedUTC = value; }
        }
    }
}
