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
using Meritus.Owners;

namespace Meritus.AppXP.Apps
{
    public class AppOwnerRepository : IAppOwnerRepository
    {
        
        protected ILogging _Log = new Log();

        public AppOwnerRepository()
        {

        }

        public AppOwnerRepository(ILogging log)
        {
            this._Log = log;
        }
        
        public void DeleteOwners(int AppID)
        {
            try
            {
                this._Log.InfoFormat("Deleting Owners of the Application ID '{0}'......", AppID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //delete owners
                    this._Log.InfoFormat("Deleting Owners with Application ID '{0}'......", AppID);

                    cmd.CommandText = "sp_AXP_DeleteOwners";

                    cmd.Parameters.AddWithValue("@AppID", AppID);

                    cmd.ExecuteNonQuery();

                    this._Log.InfoFormat("Owners deleted for Application [ID={0}].", AppID);


                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppOwnerRepository.DeleteOwners while deleting Owners of Application ID {0}: {1}", AppID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to delete owners of Application [ID={0}].", AppID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppOwnerRepository.DeleteOwners while deleting Owners of Application ID {0}: {1}", AppID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to delete owners of Application [ID={0}].", AppID));
            }
        }
        
        public void SaveOwner(IAppOwner owner)
        {
            try
            {
                this._Log.InfoFormat("Saving Owner '{0}'......", owner.OwnerID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;


                    cmd.Parameters.AddWithValue("@OwnerID", owner.OwnerID);
                    cmd.Parameters.AddWithValue("@AppID", owner.ApplicationID);
                    cmd.Parameters.AddWithValue("@LastName", owner.LastName);
                    cmd.Parameters.AddWithValue("@FirstName", owner.FirstName);
                    cmd.Parameters.AddWithValue("@MiddleName", owner.MiddleName);
                    cmd.Parameters.AddWithValue("@SSN", owner.SSN);
                    cmd.Parameters.AddWithValue("@DOB", owner.DOB.DBNullDate());
                    cmd.Parameters.AddWithValue("@Title", owner.Title);
                    cmd.Parameters.AddWithValue("@PercentOwnership", owner.PercentOwnership);
                    cmd.Parameters.AddWithValue("@Address", owner.Address);
                    cmd.Parameters.AddWithValue("@Address2", owner.Address2);
                    cmd.Parameters.AddWithValue("@City", owner.City);
                    cmd.Parameters.AddWithValue("@State", owner.State);
                    cmd.Parameters.AddWithValue("@Zip", owner.Zip);
                    cmd.Parameters.AddWithValue("@HomePhone", owner.HomePhone);
                    cmd.Parameters.AddWithValue("@Position", owner.Position);
                    cmd.Parameters.AddWithValue("@UserModified", owner.UserCreated);
                    //cmd.Parameters.AddWithValue("@SignatureID",owner.SignatureID);

                    cmd.CommandText = "sp_AXP_InsertOwner";

                    if (owner.OwnerID <= 0)
                    {
                        //insert application
                        this._Log.InfoFormat("Inserting a new Owner......");

                        //output and assign owner id
                        owner.OwnerID = Validation.if_i(cmd.ExecuteScalar().ToString(),0);

                        this._Log.InfoFormat("Owner added and assigned [ID={0}].", owner.OwnerID);
                    }
                    else
                    {
                        //update application
                        this._Log.InfoFormat("Updating Owner with [ID={0}]......", owner.OwnerID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("Owner with [ID={0}] is updated.", owner.OwnerID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppOwnerRepository.SaveOwner while saving Owner {0}: {1}", owner.OwnerID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to save owner with [ID={0}].", owner.OwnerID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppOwnerRepository.SaveOwner while saving Owner {0}: {1}", owner.OwnerID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to save owner with [ID={0}].", owner.OwnerID));
            }
        }

        public AppOwner GetOwner(int ownerID)
        {
            AppOwner owner = null;

            try
            {
                this._Log.InfoFormat("Retrieving Owner with [ID={0}] from the database......", ownerID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectOwner", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OwnerID", ownerID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Owner with [ID={0}]......", ownerID);

                            owner = new AppOwner()
                            {
                                OwnerID = Validation.if_i(rdr["OwnerID"].ToString(), 0),
                                LastName = rdr["LastName"].ToString(),
                                FirstName = rdr["FirstName"].ToString(),
                                MiddleName = rdr["MiddleName"].ToString(),
                                SSN = rdr["SSN"].ToString(),
                                DOB = Validation.if_date(rdr["DOB"].ToString(), DateTime.MinValue),
                                Title = (OwnerTitle)Validation.if_i(rdr["Title"].ToString(), 0),
                                PercentOwnership = Math.Round(Validation.if_dec(rdr["PercentOwnership"].ToString(), 0), 2),
                                Address = rdr["Address"].ToString(),
                                Address2 = rdr["Address2"].ToString(),
                                City = rdr["City"].ToString(),
                                State = rdr["State"].ToString(),
                                Zip = rdr["Zip"].ToString(),
                                HomePhone = rdr["HomePhone"].ToString(),
                                Position = Validation.if_i(rdr["Position"].ToString(), 0),
                                //SignatureID = int.Parse(rdr["SignatureID"].ToString()),
                                //Signature = (byte[])rdr["Signature"],
                                UserCreated = rdr["UserCreated"].ToString(),
                                DateCreated = Validation.if_date(rdr["DateCreated"].ToString(), DateTime.MinValue),
                                ApplicationID = Validation.if_i(rdr["AppID"].ToString(), 0)
                            };

                            this._Log.InfoFormat("Owner [ID={0}] retrieved.", ownerID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Owner [ID={0}] does not exist.", ownerID);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppOwnerRepository.GetOwner while retrieving Owner {0}: {1}", ownerID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve owner [ID={0}] from database.", ownerID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppOwnerRepository.GetOwner while retrieving Owner {0}: {1}", ownerID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve owner [ID={0}].", ownerID));
            }


            return owner;
        }

        public IEnumerable<AppOwner> GetOwners(int appID)
        {
            List<AppOwner> owners = new List<AppOwner>();

            try
            {

                this._Log.InfoFormat("Retrieving Owner for Application [ID={0}] from the database......", appID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchOwner", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", appID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            AppOwner owner = new AppOwner()
                            {
                                OwnerID = Validation.if_i(rdr["OwnerID"].ToString(),0),
                                LastName = rdr["LastName"].ToString(),
                                FirstName = rdr["FirstName"].ToString(),
                                MiddleName = rdr["MiddleName"].ToString(),
                                SSN = rdr["SSN"].ToString(),
                                DOB = Validation.if_date(rdr["DOB"].ToString(),DateTime.MinValue),
                                Title = (OwnerTitle)Validation.if_i(rdr["Title"].ToString(),0),
                                PercentOwnership = Math.Round(Validation.if_dec(rdr["PercentOwnership"].ToString(),0), 2),
                                Address = rdr["Address"].ToString(),
                                Address2 = rdr["Address2"].ToString(),
                                City = rdr["City"].ToString(),
                                State = rdr["State"].ToString(),
                                Zip = rdr["Zip"].ToString(),
                                HomePhone = rdr["HomePhone"].ToString(),
                                Position = Validation.if_i(rdr["Position"].ToString(),0),
                                //SignatureID = int.Parse(rdr["SignatureID"].ToString()),
                                //Signature = (byte[])rdr["Signature"],
                                UserCreated = rdr["UserCreated"].ToString(),
                                DateCreated = Validation.if_date(rdr["DateCreated"].ToString(),DateTime.MinValue),
                                ApplicationID = Validation.if_i(rdr["AppID"].ToString(),0)
                            };

                            this._Log.DebugFormat("Owner [ID={0}] loaded for Application [ID={1}].", owner.OwnerID, appID);

                            owners.Add(owner);
                        }

                    }

                    this._Log.InfoFormat("{0} Owners are retrieved for Application [ID={1}].", owners.Count, appID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppOwnerRepository.GetOwners while retrieving Owners for Application [ID={0}]: {1}", appID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve Owners for Application [ID={0}].", appID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppOwnerRepository.GetOwners while retrieving Owners for Application [ID={0}]: {1}", appID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve Owners for Application [ID={0}].", appID));
            }

            return owners;
        }


        public void DeleteOwner(int ownerID)
        {
            try
            {
                this._Log.InfoFormat("Deleting Owner with [ID={0}] from the database......", ownerID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_DeleteOwner", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OwnerID", ownerID);

                    cmd.ExecuteNonQuery();

                    this._Log.InfoFormat("Owner [ID={0}] deleted.", ownerID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppOwnerRepository.DeleteOwner while deleting Owner {0}: {1}", ownerID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to delete owner [ID={0}] from database.", ownerID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppOwnerRepository.DeleteOwner while deleting Owner {0}: {1}", ownerID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to delete owner [ID={0}].", ownerID));
            }
        }
        
    }

}
