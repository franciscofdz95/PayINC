using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.AppXP.Campaigns
{
    public class CampaignRepository : ICampaignRepository
    {
        protected ILogging _Log = new Log();

        public CampaignRepository()
        {

        }

        public CampaignRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveCampaign(ICampaign campaign)
        {
            try
            {
                this._Log.InfoFormat("Saving Campaign '{0}'......", campaign.CampaignID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CampaignName", campaign.CampaignName);
                    cmd.Parameters.AddWithValue("@UserCreated", campaign.UserCreated);
                    cmd.Parameters.AddWithValue("@AppTemplateID", campaign.AppTemplate.ApplicationTemplateID);

                    if (campaign.CampaignID <= 0)
                    {
                        //insert campaign
                        this._Log.InfoFormat("Inserting Campaign with ID '{0}'......", campaign.CampaignID);

                        cmd.CommandText = "sp_AXP_InsertCampaign";

                        SqlParameter prm = new SqlParameter("@CampaignID", -1);
                        prm.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(prm);

                        //execute insert
                        cmd.ExecuteNonQuery();

                        //output and assign campaign id
                        campaign.CampaignID = int.Parse(cmd.Parameters["@CampaignID"].Value.ToString());

                        this._Log.InfoFormat("Campaign added and assigned [ID={0}].", campaign.CampaignID);
                    }
                    else
                    {
                        //update campaign
                        this._Log.InfoFormat("Updating Campaign with [ID={0}]......", campaign.CampaignID);

                        cmd.CommandText = "sp_AXP_UpdateCampaign";
                        cmd.Parameters.AddWithValue("@CampaignID", campaign.CampaignID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("Campaign with [ID={0}] is updated.", campaign.CampaignID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in CampaignRepository.SaveCampaign while saving Campaign {0}: {1}", campaign.CampaignID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to save Campaign with [ID={0}].", campaign.CampaignID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in CampaignRepository.SaveCampaign while saving Campaign {0}: {1}", campaign.CampaignID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to save Campaign with [ID={0}].", campaign.CampaignID));
            }
        }

        public ICampaign GetCampaign(int campaignID)
        {
            Campaign campaign = null;

            try
            {
                this._Log.InfoFormat("Retrieving Campaign [ID={0}] from the database......", campaignID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectCampaign", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CampaignID", campaignID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Campaign [ID={0}]......", campaignID);

                            campaign = new Campaign()
                            {
                                CampaignID = int.Parse(rdr["CampaignID"].ToString()),
                                CampaignName = rdr["CampaignName"].ToString()
                            };

                            this._Log.InfoFormat("Campaign [ID={0}] retrieved.", campaignID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Campaign [ID={0}] does not exist.", campaignID);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in CampaignRepository.GetCampaign while retrieving campaign {0}: {1}", campaignID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new CampaignException(string.Format("Failed to retrieve campaign [ID={0}] from database.", campaignID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in CampaignRepository.GetCampaign while retrieving campaign {0}: {1}", campaignID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new CampaignException(string.Format("Failed to retrieve campaign [ID={0}].", campaignID));
            }


            return campaign;
        }

        public IEnumerable<ICampaign> GetCampaigns(int salesPartnerID)
        {
            List<Campaign> campaigns = new List<Campaign>();

            try
            {
                this._Log.InfoFormat("Retrieving Campaigns for Sales Partner [ID={0}] from the database......", salesPartnerID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchCampaigns", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", salesPartnerID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Campaign campaign = new Campaign()
                            {
                                CampaignID = int.Parse(rdr["CampaignID"].ToString()),
                                CampaignName = rdr["CampaignName"].ToString()
                            };

                            this._Log.DebugFormat("Campaign '{0}' [ID={1}] loaded for Sales Partner [ID={2}].", campaign.CampaignName, campaign.CampaignID, salesPartnerID);

                            campaigns.Add(campaign);
                        }
                        
                    }

                    this._Log.InfoFormat("{0} Campaigns retrieved Sales Partner [ID={0}].", campaigns.Count, salesPartnerID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in CampaignRepository.GetCampaigns while retrieving Campaigns for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new CampaignException(string.Format("Failed to retrieve campaigns for Sales Partner [ID={0}].", salesPartnerID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in CampaignRepository.GetCampaigns while retrieving Campaigns for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new CampaignException(string.Format("Failed to retrieve campaigns for Sales Partner [ID={0}].", salesPartnerID));
            }

            return campaigns;
        }

    }
}
