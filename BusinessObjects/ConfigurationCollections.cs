using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace PaymentXP.BusinessObjects
{

       #region " <ApplicationStatus> Block "

        [ConfigurationCollection(typeof(UnderwritingApplicationReceivedElement))]
        public class UnderwritingApplicationReceivedStatusCollection : ConfigurationElementCollection
        {
        protected override ConfigurationElement CreateNewElement() { return new UnderwritingApplicationReceivedElement(); }
        protected override object GetElementKey(ConfigurationElement element) { return ((UnderwritingApplicationReceivedElement)(element)).StatusUID; }
        public UnderwritingApplicationReceivedElement this[int idx] { get { return (UnderwritingApplicationReceivedElement)BaseGet(idx); } }
        }

        [ConfigurationCollection(typeof(AgentRelationsApplicationOutElement))]
        public class AgentRelationsApplicationOutStatusCollection : ConfigurationElementCollection
        {
        protected override ConfigurationElement CreateNewElement() { return new AgentRelationsApplicationOutElement(); }
        protected override object GetElementKey(ConfigurationElement element) { return ((AgentRelationsApplicationOutElement)(element)).StatusUID; }
        public AgentRelationsApplicationOutElement this[int idx] { get { return (AgentRelationsApplicationOutElement)BaseGet(idx); } }
        }

        [ConfigurationCollection(typeof(UnderwritingApprovedElement))]
        public class UnderwritingApprovedStatusCollection : ConfigurationElementCollection
        {
            protected override ConfigurationElement CreateNewElement() { return new UnderwritingApprovedElement(); }
            protected override object GetElementKey(ConfigurationElement element) { return ((UnderwritingApprovedElement)(element)).StatusUID; }
            public UnderwritingApprovedElement this[int idx] { get { return (UnderwritingApprovedElement)BaseGet(idx); } }
        }

        [ConfigurationCollection(typeof(UnderwritingPendingElement))]
        public class UnderwritingPendingStatusCollection : ConfigurationElementCollection
        {
        protected override ConfigurationElement CreateNewElement() { return new UnderwritingPendingElement(); }
        protected override object GetElementKey(ConfigurationElement element) { return ((UnderwritingPendingElement)(element)).StatusUID; }
        public UnderwritingPendingElement this[int idx] { get { return (UnderwritingPendingElement)BaseGet(idx); } }
        }

        [ConfigurationCollection(typeof(UnderwritingDeclineElement))]
        public class UnderwritingDeclineStatusCollection : ConfigurationElementCollection
        {
        protected override ConfigurationElement CreateNewElement() { return new UnderwritingDeclineElement(); }
        protected override object GetElementKey(ConfigurationElement element) { return ((UnderwritingDeclineElement)(element)).StatusUID; }
        public UnderwritingDeclineElement this[int idx] { get { return (UnderwritingDeclineElement)BaseGet(idx); } }
        }

        #endregion
    
}
