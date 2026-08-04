using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class QAAppError
    {
        int m_QAAppErrorID = 0;
        DateTime m_DateErrorFound;
        string m_MID = string.Empty;
        string m_Rep = string.Empty;
        string m_Dept = string.Empty;
        string m_ErrorFoundBy = string.Empty;
        string m_ErrorOccuredStage = string.Empty;
        string m_Category = string.Empty;
        string m_SubCategory = string.Empty;
        string m_Description = string.Empty;
        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;

        public int QAAppErrorID
        {
            get { return m_QAAppErrorID; }
            set { m_QAAppErrorID = value; }
        }

        public DateTime DateErrorFound
        {
            get { return m_DateErrorFound; }
            set { m_DateErrorFound = value; }
        }

        public string MID
        {
            get { return m_MID; }
            set { m_MID = value; }
        }


        public string Rep
        {
            get { return m_Rep; }
            set { m_Rep = value; }
        }

        public string Dept
        {
            get { return m_Dept; }
            set { m_Dept = value; }
        }

        public string ErrorFoundBy
        {
            get { return m_ErrorFoundBy; }
            set { m_ErrorFoundBy = value; }
        }

        public string ErrorOccuredStage
        {
            get { return m_ErrorOccuredStage; }
            set { m_ErrorOccuredStage = value; }
        }

        public string Category
        {
            get { return m_Category; }
            set { m_Category = value; }
        }

        public string SubCategory
        {
            get { return m_SubCategory; }
            set { m_SubCategory = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }


        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }
        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }
        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }

        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }


    }
}
