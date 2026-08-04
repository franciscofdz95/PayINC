using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Campaigns
{
    /// <summary>
    /// defines properties and methods to be defined for an App XP campaign. campaign
    /// classes must implement this interface
    /// </summary>
    public interface ICampaign
    {
        int CampaignID
        {
            get;
        }

        string CampaignName
        {
            get;
            set;
        }

        DateTime StartDate
        {
            get;
            set;
        }

        int SalesPartnerID
        {
            get;
        }

        ApplicationTemplate AppTemplate
        {
            get;
            set;
        }

        IEnumerable<IApplication> Applications
        {
            get;
        }

        IEnumerable<ILead> Leads
        {
            get;
        }
    }
}
