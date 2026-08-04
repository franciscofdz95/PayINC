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
    public class FeeRepository : IFeeRepository
    {
        protected ILogging _Log = new Log();

        public FeeRepository()
        {

        }

        public FeeRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveFee(AppFee fee)
        {
            try
            {
                this._Log.InfoFormat("Saving App Fee [AppID={0}]......", fee.ApplicationID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertAppFee", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", fee.ApplicationID);
                    cmd.Parameters.AddWithValue("@AppFees", fee.GetFeesTable());
                    cmd.Parameters.AddWithValue("@IsACH", fee.IncludeACHFees);
                    cmd.Parameters.AddWithValue("@PricingTypeID", fee.Pricing.GetHashCode());

                    //execute insert
                    cmd.ExecuteNonQuery();

                    this._Log.InfoFormat("Application Fee [AppID={0}] saved.", fee.ApplicationID);
                   
                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in FeeRepository.FeeRepository while saving Application Fee {0}: {1}", fee.ApplicationID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeException(string.Format("Failed to save Application Fee [ID={0}].", fee.ApplicationID), 11001);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in FeeRepository.FeeRepository while saving Application Fee [AppID={0}]: {1}", fee.ApplicationID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeException(string.Format("Failed to save Application Fee [AppID={0}].", fee.ApplicationID, 11002));
            }
        }

        public AppFee GetFee(int appID)
        {
            AppFee fee = null;

            try
            {
                this._Log.InfoFormat("Retrieving Application Fee [AppID={0}] from the database......", appID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectAppFee", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", appID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Application Fee [AppID={0}]......", appID);

                            fee = new AppFee()
                            {
                                ApplicationID = appID,

                                Pricing = (PricingType)(Validation.if_i(rdr["PricingTypeID"].ToString(),0)),
                                ACHBatch = Validation.if_dec(rdr["ACHBatch"].ToString(),0),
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
                                IncludeACHFees = Validation.if_b(rdr["IsACH"].ToString(),false)

                            };

                            this._Log.InfoFormat("Application Fee [AppID={0}] retrieved.", appID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Application Fee [AppID={0}] does not exist.", appID);
                        }

                        rdr.Close();
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in FeeRepository.GetFee while retrieving Application Fee {0}: {1}", appID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeException(string.Format("Failed to retrieve Application Fee [AppID={0}] from database.", appID), 11001);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in FeeRepository.GetFee while retrieving Application Fee {0}: {1}", appID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new FeeException(string.Format("Failed to retrieve Application Fee [AppID={0}].", appID), 11003);
            }


            return fee;
        }
    }
}
