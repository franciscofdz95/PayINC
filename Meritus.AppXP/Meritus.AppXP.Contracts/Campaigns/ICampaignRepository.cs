using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Campaigns
{
    /// <summary>
    /// interface for campaign CRUD methods. campaign repository classes must inherit from this interface
    /// and implement all of its methods
    /// </summary>
    public interface ICampaignRepository
    {
        /// <summary>
        /// saves the campaign to the database after validation passes. this method should not have to do
        /// any validation for campaigns and just trust that the campaign has been validate either by the 
        /// class or the service calling this method
        /// </summary>
        /// <param name="campaign"></param>
        void SaveCampaign(ICampaign campaign);

        /// <summary>
        /// retrieves campaign from the database and populates properties into an instantiated class
        /// </summary>
        /// <param name="campaignID">campaign ID used to retrieve campaign</param>
        /// <returns></returns>
        ICampaign GetCampaign(int campaignID);

        /// <summary>
        /// gets a collection of all campaigns for a given sales partner ID.
        /// </summary>
        /// <param name="salesPartnerID">sale partner ID</param>
        /// <returns>IEnumerable of campaigns</returns>
        IEnumerable<ICampaign> GetCampaigns(int salesPartnerID);

    }
}
