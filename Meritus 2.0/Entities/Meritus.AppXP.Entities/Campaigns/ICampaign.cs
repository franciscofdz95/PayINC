using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;
using Meritus.AppXP.Leads;
using Meritus.Logging;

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
            set;
        }

        string CampaignName
        {
            get;
            set;
        }

        DateTime DateCreated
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
        
        DateTime DateModified
        {
            get;
            set;
        }
        
        string UserCreated
        {
            get;
            set;
        }
        
        string UserModified
        {
            get;
            set;
        }

        //validate the campaign class
        void Validate();

    }
}
