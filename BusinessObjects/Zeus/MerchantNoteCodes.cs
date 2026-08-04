using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantNoteCodes
    {
        string m_MerchantCodeUID = string.Empty;
        string m_NoteID = string.Empty;
        string m_Description = string.Empty;
        string m_Type = string.Empty;
        string m_TypeDesc = string.Empty;
        bool m_Email_Agent;
        bool m_View_MPSAll;
        bool m_View_Agent;
        bool m_View_Bank;


        public string MerchantCodeUID
        {
            get { return m_MerchantCodeUID; }
            set { m_MerchantCodeUID = value; }
        }

        public string NoteID
        {
            get { return m_NoteID; }
            set { m_NoteID = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public string Type
        {
            get { return m_Type; }
            set { m_Type = value; }
        }

        public string TypeDesc
        {
            get { return m_TypeDesc; }
            set { m_TypeDesc = value; }
        }

        public bool Email_Agent
        {
            get { return m_Email_Agent; }
            set { m_Email_Agent = value; }
        }

        public bool View_MPSAll
        {
            get { return m_View_MPSAll; }
            set { m_View_MPSAll = value; }
        }

        public bool View_Agent
        {
            get { return m_View_Agent; }
            set { m_View_Agent = value; }
        }

        public bool View_Bank
        {
            get { return m_View_Bank; }
            set { m_View_Bank = value; }
        }

    }
}
