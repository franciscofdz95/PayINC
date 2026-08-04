using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    #region " <ApplicationStatus> Block "

    public class ApplicationStatusConfigSection : ConfigurationSection
    {
        /// <summary>
        /// The value of the property here "Folders" needs to match that of the config file section
        /// </summary>
        /// 

        [ConfigurationProperty("AgentRelationsApplicationOut")]
        public AgentRelationsApplicationOutStatusCollection AgentRelationsApplicationOutItems
        {
            get { return ((AgentRelationsApplicationOutStatusCollection)(base["AgentRelationsApplicationOut"])); }
        }

        [ConfigurationProperty("UnderwritingApplicationReceived")]
        public UnderwritingApplicationReceivedStatusCollection UnderwritingApplicationReceivedItems
        {
            get { return ((UnderwritingApplicationReceivedStatusCollection)(base["UnderwritingApplicationReceived"])); }
        }

        [ConfigurationProperty("UnderwritingApproved")]
        public UnderwritingApprovedStatusCollection UnderwritingApprovedItems
        {
            get { return ((UnderwritingApprovedStatusCollection)(base["UnderwritingApproved"])); }
        }

        [ConfigurationProperty("UnderwritingPending")]
        public UnderwritingPendingStatusCollection UnderwritingPendingItems
        {
            get { return ((UnderwritingPendingStatusCollection)(base["UnderwritingPending"])); }
        }

        [ConfigurationProperty("UnderwritingDecline")]
        public UnderwritingDeclineStatusCollection UnderwritingDeclineItems
        {
            get { return ((UnderwritingDeclineStatusCollection)(base["UnderwritingDecline"])); }
        }
    }

    #endregion
    
}
