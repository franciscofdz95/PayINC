using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.AppXP.Fees
{
    public class FeeTemplateRepository : IFeeTemplateRepository
    {
        protected ILogging _Log = new Log();

        public FeeTemplateRepository()
        {

        }

        public FeeTemplateRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveFeeTemplate(FeeTemplate template)
        {
            try
            {
                this._Log.InfoFormat("Saving Fee Template '{0}'......", template.TemplateName);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertFeeTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", template.SalesPartnerID);
                    cmd.Parameters.AddWithValue("@TemplateFees", template.GetFeesTable());
                    cmd.Parameters.AddWithValue("@IsACH", template.IncludeACHFees);
                    cmd.Parameters.AddWithValue("@PricingTypeID", template.Pricing.GetHashCode());
                    cmd.Parameters.AddWithValue("@FeeTemplateName", template.TemplateName);
                    cmd.Parameters.AddWithValue("@FeeTemplateID", template.FeeTemplateID);

                    if (template.IsNew)
                    {
                        //insert fee template
                        this._Log.InfoFormat("Inserting Fee Template '{0}'......", template.TemplateName);

                        //execute insert and assign fee template id
                        template.FeeTemplateID = int.Parse(cmd.ExecuteScalar().ToString());

                        this._Log.InfoFormat("Fee Template '{0}' added and assigned [ID={1}].", template.TemplateName, template.FeeTemplateID);
                    }
                    else
                    {
                        //update fee template
                        this._Log.InfoFormat("Updating Fee Template '{0}' [ID={1}]......", template.TemplateName, template.FeeTemplateID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("Fee Template '{0}' [ID={1}] updated.", template.TemplateName, template.FeeTemplateID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in FeeTemplateRepository.SaveFeeTemplate while saving Fee Template {0}: {1}", template.FeeTemplateID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeTemplateException(string.Format("Failed to save fee template '{0}' [ID={1}].", template.TemplateName, template.FeeTemplateID), 11500);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in FeeTemplateRepository.SaveFeeTemplate while saving Fee Template {0}: {1}", template.FeeTemplateID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeTemplateException(string.Format("Failed to save fee template '{0}' [ID={1}].", template.TemplateName, template.FeeTemplateID), 11503);
            }
        }

        public FeeTemplate GetFeeTemplate(int feeTemplateID)
        {
            FeeTemplate template = null;

            try
            {
                this._Log.InfoFormat("Retrieving Fee Template [ID={0}] from the database......", feeTemplateID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectFeeTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FeeTemplateID", feeTemplateID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Fee Template [ID={0}]......", feeTemplateID);

                            template = this.LoadFeeTemplate(rdr);

                            this._Log.InfoFormat("Fee Template [ID={0}] retrieved.", feeTemplateID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Fee Template [ID={0}] does not exist.", feeTemplateID);
                        }

                        rdr.Close();
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in FeeTemplateRepository.GetFeeTemplate while retrieving Fee Template {0}: {1}", feeTemplateID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeTemplateException(string.Format("Failed to retrieve fee template [ID={0}] from database.", feeTemplateID), 11500);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in FeeTemplateRepository.GetFeeTemplate while retrieving Fee Template {0}: {1}", feeTemplateID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeTemplateException(string.Format("Failed to retrieve fee template [ID={0}].", feeTemplateID), 11501);
            }


            return template;
        }

        public List<FeeTemplate> GetFeeTemplates(int salesPartnerID)
        {
            List<FeeTemplate> templates = new List<FeeTemplate>();

            try
            {
                this._Log.InfoFormat("Retrieving Fee Templates for Sales Partner [ID={0}] from the database......", salesPartnerID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchFeeTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", salesPartnerID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            FeeTemplate template = this.LoadFeeTemplate(rdr);
                            
                            this._Log.DebugFormat("Fee Template '{0}' [ID={1}] loaded for Sales Partner [ID={2}].", template.TemplateName, template.FeeTemplateID, salesPartnerID);

                            templates.Add(template);
                        }

                    }

                    this._Log.InfoFormat("{0} Fee Templates retrieved Sales Partner [ID={0}].", templates.Count, salesPartnerID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in FeeTemplateRepository.GetFeeTemplates while retrieving Fee Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeTemplateException(string.Format("Failed to retrieve fee templates for Sales Partner [ID={0}].", salesPartnerID), 11500);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in FeeTemplateRepository.GetFeeTemplates while retrieving Fee Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeTemplateException(string.Format("Failed to retrieve fee templates for Sales Partner [ID={0}].", salesPartnerID), 11502);
            }

            return templates;

        }

        protected virtual FeeTemplate LoadFeeTemplate(SqlDataReader rdr)
        {
            FeeTemplate template = new FeeTemplate()
            {
                FeeTemplateID = int.Parse(rdr["FeeTemplateID"].ToString()),
                TemplateName = rdr["FeeTemplateName"].ToString(),
                Pricing = (PricingType)(int.Parse(rdr["PricingTypeID"].ToString())),
                ACHBatch = Validation.if_dec(rdr["ACHBatch"].ToString(), 0),
                ACHDiscount = Validation.if_dec(rdr["ACHDiscount"].ToString(), 0),
                ACHMonthlyMin = Validation.if_dec(rdr["ACHMonthlyMin"].ToString(), 0),
                ACHOverDraft = Validation.if_dec(rdr["ACHOverDraft"].ToString(), 0),
                ACHReturn = Validation.if_dec(rdr["ACHReturn"].ToString(), 0),
                ACHStatement = Validation.if_dec(rdr["ACHStatement"].ToString(), 0),
                ACHTrans = Validation.if_dec(rdr["ACHTrans"].ToString(), 0),
                Annual = Validation.if_dec(rdr["Annual"].ToString(), 0),
                Application = Validation.if_dec(rdr["Application"].ToString(), 0),
                AVSVoiceAuth = Validation.if_dec(rdr["AVSVoiceAuth"].ToString(), 0),
                Chargeback = Validation.if_dec(rdr["Chargeback"].ToString(), 0),
                ElectronicAVS = Validation.if_dec(rdr["ElectronicAVS"].ToString(), 0),
                ERRCheckCard = Validation.if_dec(rdr["ERRCheckCard"].ToString(), 0),
                ERRCheckCardTrans = Validation.if_dec(rdr["ERRCheckCardTrans"].ToString(), 0),
                ERRDiscount = Validation.if_dec(rdr["ERRDiscount"].ToString(), 0),
                ERRNonQual = Validation.if_dec(rdr["ERRNonQual"].ToString(), 0),
                ERRTrans = Validation.if_dec(rdr["ERRTrans"].ToString(), 0),
                GatewayMonthly = Validation.if_dec(rdr["GatewayMonthly"].ToString(), 0),
                GatewaySetup = Validation.if_dec(rdr["GatewaySetup"].ToString(), 0),
                GatewayTrans = Validation.if_dec(rdr["GatewayTrans"].ToString(), 0),
                InterchangePlus = Validation.if_dec(rdr["InterchangePlus"].ToString(), 0),
                InterchangeTrans = Validation.if_dec(rdr["InterchangeTrans"].ToString(), 0),
                MonthlyMin = Validation.if_dec(rdr["MonthlyMin"].ToString(), 0),
                PCI = Validation.if_dec(rdr["PCI"].ToString(), 0),
                RetrievalRequest = Validation.if_dec(rdr["RetrievalRequest"].ToString(), 0),
                ReturnItem = Validation.if_dec(rdr["ReturnItem"].ToString(), 0),
                Statement = Validation.if_dec(rdr["Statement"].ToString(), 0),
                TierCheckCard = Validation.if_dec(rdr["TierCheckCard"].ToString(), 0),
                TierCheckCardTrans = Validation.if_dec(rdr["TierCheckCardTrans"].ToString(), 0),
                TierMidQual = Validation.if_dec(rdr["TierMidQual"].ToString(), 0),
                TierNonQual = Validation.if_dec(rdr["TierNonQual"].ToString(), 0),
                TierQual = Validation.if_dec(rdr["TierQual"].ToString(), 0),
                TierTrans = Validation.if_dec(rdr["TierTrans"].ToString(), 0),
                VoiceAuth = Validation.if_dec(rdr["VoiceAuth"].ToString(), 0),
                VruAru = Validation.if_dec(rdr["VruAru"].ToString(), 0),
                MerchantClub = Validation.if_dec(rdr["MerchantClub"].ToString(), 0),
                DebitAuthorization = Validation.if_dec(rdr["DebitAuthorization"].ToString(), 0),
                DebitDiscount = Validation.if_dec(rdr["DebitDiscount"].ToString(), 0),
                DebitMonthly = Validation.if_dec(rdr["DebitMonthly"].ToString(), 0),
                DebitNetwork = Validation.if_dec(rdr["DebitNetwork"].ToString(), 0),
                WirelessMonthly = Validation.if_dec(rdr["WirelessMonthly"].ToString(), 0),
                WirelessSetup = Validation.if_dec(rdr["WirelessSetup"].ToString(), 0),
                WirelessTrans = Validation.if_dec(rdr["WirelessTrans"].ToString(), 0),
                IncludeACHFees = Validation.if_b(rdr["IsACH"].ToString(), false),
                SalesPartnerID = int.Parse(rdr["PartnerID"].ToString())
            };

            return template;
        }
    }
}
