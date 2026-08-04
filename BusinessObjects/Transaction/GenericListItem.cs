using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class GenericListItem
    {

        string m_ItemText = string.Empty;
        string m_ItemValue = string.Empty;
        bool m_Selected = false;

        
        public string ItemText
        {
            get { return m_ItemText; }
            set { m_ItemText = value; }
        }

        public string ItemValue
        {
            get { return m_ItemValue; }
            set { m_ItemValue = value; }
        }

        public bool Selected
        {
            get { return m_Selected; }
            set { m_Selected = value; }
        }
    }
}
