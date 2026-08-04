using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CallResult
    {
        string m_CallResultID;
        string m_Name;
        string m_Description;

        public string CallResultID
        {
            get { return m_CallResultID; }
            set { m_CallResultID = value; }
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
    }
}
