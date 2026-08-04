using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Campaigns
{
    public class CampaignService
    {
        protected ICampaignRepository _CampaignRepository;
        protected ILogging _Log = new Log();

        public CampaignService(ICampaignRepository repository)
        {
            this._CampaignRepository = repository;
        }

        public CampaignService(ICampaignRepository repository, ILogging log)
        {
            this._Log = log;
            this._CampaignRepository = repository;
        }

        public ICampaign GetCampaign(int campaignID)
        {
            return this._CampaignRepository.GetCampaign(campaignID);
        }

        public IEnumerable<ICampaign> GetCampaigns(int salesPartnerID)
        {
            return this._CampaignRepository.GetCampaigns(salesPartnerID);
        }

        public void SaveCampaign(ICampaign campaign)
        {
            try
            {
                //save Campaign
                this._CampaignRepository.SaveCampaign(campaign);
            }
            catch (CampaignException ex)
            {
                throw ex;
            }
        }


    }
}
