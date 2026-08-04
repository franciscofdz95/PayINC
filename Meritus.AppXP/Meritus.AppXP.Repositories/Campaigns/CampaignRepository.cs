using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Campaigns
{
    public class CampaignRepository : ICampaignRepository
    {
        public void SaveCampaign(ICampaign campaign)
        {
            throw new NotImplementedException();
        }

        public ICampaign GetCampaign(int campaignID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ICampaign> GetCampaigns(int salesPartnerID)
        {
            throw new NotImplementedException();
        }
    }
}
