using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    #region " <ApplicationStatus> Block "

    public class UnderwritingApplicationReceivedElement : ConfigurationElement
    {
        [ConfigurationProperty("uid", DefaultValue = "", IsKey = true, IsRequired = true)]
        public string StatusUID
        {
            get { return ((string)(base["uid"])); }
            set { base["uid"] = value; }
        }

        [ConfigurationProperty("name", DefaultValue = "", IsKey = false, IsRequired = false)]
        public string StatusName
        {
            get { return ((string)(base["name"])); }
            set { base["name"] = value; }
        }
    }

    public class AgentRelationsApplicationOutElement : ConfigurationElement
    {
        [ConfigurationProperty("uid", DefaultValue = "", IsKey = true, IsRequired = true)]
        public string StatusUID
        {
            get { return ((string)(base["uid"])); }
            set { base["uid"] = value; }
        }

        [ConfigurationProperty("name", DefaultValue = "", IsKey = false, IsRequired = false)]
        public string StatusName
        {
            get { return ((string)(base["name"])); }
            set { base["name"] = value; }
        }
    }

    public class UnderwritingApprovedElement : ConfigurationElement
    {
        [ConfigurationProperty("uid", DefaultValue = "", IsKey = true, IsRequired = true)]
        public string StatusUID
        {
            get { return ((string)(base["uid"])); }
            set { base["uid"] = value; }
        }

        [ConfigurationProperty("name", DefaultValue = "", IsKey = false, IsRequired = false)]
        public string StatusName
        {
            get { return ((string)(base["name"])); }
            set { base["name"] = value; }
        }
    }

    public class UnderwritingPendingElement : ConfigurationElement
    {
        [ConfigurationProperty("uid", DefaultValue = "", IsKey = true, IsRequired = true)]
        public string StatusUID
        {
            get { return ((string)(base["uid"])); }
            set { base["uid"] = value; }
        }

        [ConfigurationProperty("name", DefaultValue = "", IsKey = false, IsRequired = false)]
        public string StatusName
        {
            get { return ((string)(base["name"])); }
            set { base["name"] = value; }
        }
    }

    public class UnderwritingDeclineElement : ConfigurationElement
    {
        [ConfigurationProperty("uid", DefaultValue = "", IsKey = true, IsRequired = true)]
        public string StatusUID
        {
            get { return ((string)(base["uid"])); }
            set { base["uid"] = value; }
        }

        [ConfigurationProperty("name", DefaultValue = "", IsKey = false, IsRequired = false)]
        public string StatusName
        {
            get { return ((string)(base["name"])); }
            set { base["name"] = value; }
        }
    }

    #endregion    

}
