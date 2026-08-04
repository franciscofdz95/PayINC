using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AchJournal
    {
        string m_Period = string.Empty;

        public string Period
        {
            get { return m_Period; }
            set { m_Period = value; }
        }
      

    }
}
