using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Owners;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class AppTradeReferenceRepository : IAppTradeReferenceRepository
    {
        protected ILogging _Log = new Log();

        public AppTradeReferenceRepository()
        {

        }

        public AppTradeReferenceRepository(ILogging log)
        {
            this._Log = log;
        }
        
        public void DeleteTradeReferences(int AppID)
        {
            try
            {
                this._Log.InfoFormat("Deleting TradeReferences of the Application ID '{0}'......", AppID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //delete tradereferences
                    this._Log.InfoFormat("Deleting TradeReferences with Application ID '{0}'......", AppID);

                    cmd.CommandText = "sp_AXP_DeleteTradeReferences";

                    cmd.Parameters.AddWithValue("@AppID", AppID);

                    cmd.ExecuteNonQuery();

                    this._Log.InfoFormat("TradeReferences deleted for Application [ID={0}].", AppID);


                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppTradeReferenceRepository.DeleteTradereferences while deleting TradeReferences of Application ID {0}: {1}", AppID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to delete tradereferences of Application [ID={0}].", AppID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppTradeReferenceRepository.DeleteTradereferences while deleting TradeReferences of Application ID {0}: {1}", AppID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to delete tradereferences of Application [ID={0}].", AppID));
            }
        }
        
        public void SaveTradeReference(AppTradeReference tradereference)
        {
            try
            {
                this._Log.InfoFormat("Saving TradeReference '{0}'......", tradereference.TradeReferenceID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //insert tradereference
                    this._Log.InfoFormat("Inserting a new TradeReference......");

                    cmd.CommandText = "sp_AXP_InsertTradeReference";

                    cmd.Parameters.Add(new SqlParameter("@AppID", tradereference.ApplicationID));
                    cmd.Parameters.Add(new SqlParameter("@VendorName", tradereference.VendorName));
                    cmd.Parameters.Add(new SqlParameter("@PhoneNumber", tradereference.PhoneNumber));
                    cmd.Parameters.Add(new SqlParameter("@Position", tradereference.Position));
                    cmd.Parameters.Add(new SqlParameter("@UserCreated", tradereference.UserUpdated));

                    SqlParameter prm = new SqlParameter("@TradeReferenceID", -1);
                    prm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(prm);

                    //execute insert
                    cmd.ExecuteNonQuery();

                    //output and assign trade reference id
                    tradereference.TradeReferenceID = int.Parse(cmd.Parameters["@TradeReferenceID"].Value.ToString());

                    this._Log.InfoFormat("TradeReference added and assigned [ID={0}].", tradereference.TradeReferenceID);


                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppTradeReferenceRepository.SaveTradereference while saving TradeReference {0}: {1}", tradereference.TradeReferenceID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to save tradereference with [ID={0}].", tradereference.TradeReferenceID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppTradeReferenceRepository.SaveTradereference while saving TradeReference {0}: {1}", tradereference.TradeReferenceID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to save tradereference with [ID={0}].", tradereference.TradeReferenceID));
            }
        }

        public AppTradeReference GetTradeReference(int tradeReferenceID)
        {
            AppTradeReference tradeReference = null;

            try
            {
                this._Log.InfoFormat("Retrieving Tradereference with [ID={0}] from the database......", tradeReferenceID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectTradeReference", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TradeReferenceID", tradeReferenceID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading TradeReference with [ID={0}]......", tradeReferenceID);

                            tradeReference = new AppTradeReference()
                            {
                                TradeReferenceID = int.Parse(rdr["TradeReferenceID"].ToString()),
                                VendorName = rdr["VendorName"].ToString(),
                                PhoneNumber = rdr["PhoneNumber"].ToString(),
                                Position = int.Parse(rdr["Position"].ToString()),
                                DateCreated = DateTime.Parse(rdr["DateCreated"].ToString()),
                                UserCreated = rdr["UserCreated"].ToString(),
                                DateUpdated = DateTime.Parse(rdr["DateUpdated"].ToString()),
                                UserUpdated = rdr["UserUpdated"].ToString()
                            };

                            this._Log.InfoFormat("TradeReference [ID={0}] retrieved.", tradeReferenceID);
                        }
                        else
                        {
                            this._Log.WarnFormat("TradeReference [ID={0}] does not exist.", tradeReferenceID);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppTradeReferenceRepository.GetTradeReference while retrieving TradeReference {0}: {1}", tradeReferenceID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve tradeReference [ID={0}] from database.", tradeReferenceID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppTradeReferenceRepository.GetTradeReference while retrieving TradeReference {0}: {1}", tradeReferenceID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve tradeReference [ID={0}].", tradeReferenceID));
            }


            return tradeReference;
        }

        public IEnumerable<AppTradeReference> GetTradeReferences(int appID)
        {
            List<AppTradeReference> tradeReferences = new List<AppTradeReference>();

            try
            {

                this._Log.InfoFormat("Retrieving TradeReference for Application [ID={0}] from the database......", appID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchTradeReferences", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", appID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            AppTradeReference tradeReference = new AppTradeReference()
                            {
                                TradeReferenceID = int.Parse(rdr["TradeReferenceID"].ToString()),
                                VendorName = rdr["VendorName"].ToString(),
                                PhoneNumber = rdr["PhoneNumber"].ToString(),
                                Position = int.Parse(rdr["Position"].ToString()),
                                DateCreated = DateTime.Parse(rdr["DateCreated"].ToString()),
                                UserCreated = rdr["UserCreated"].ToString(),
                                DateUpdated = DateTime.Parse(rdr["DateUpdated"].ToString()),
                                UserUpdated = rdr["UserUpdated"].ToString()
                            };

                            this._Log.DebugFormat("TradeReference [ID={0}] loaded for Application [ID={1}].", tradeReference.TradeReferenceID, appID);

                            tradeReferences.Add(tradeReference);
                        }

                    }

                    this._Log.InfoFormat("{0} TradeReferences are retrieved for Application [ID={1}].", tradeReferences.Count, appID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppTradeReferenceRepository.GetTradeReferences while retrieving TradeReferences for Application [ID={0}]: {1}", appID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve TradeReferences for Application [ID={0}].", appID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppTradeReferenceRepository.GetTradeReferences while retrieving TradeReferences for Application [ID={0}]: {1}", appID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve Tradereferences for Application [ID={0}].", appID));
            }

            return tradeReferences;
        }

    }
}
