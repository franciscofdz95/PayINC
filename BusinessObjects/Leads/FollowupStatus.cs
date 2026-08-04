using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class FollowupStatus
    {
        string m_FollowupStatusID;
        string m_Name;
        string m_Description;

        public string FollowupStatusID
        {
            get { return m_FollowupStatusID; }
            set { m_FollowupStatusID = value; }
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
