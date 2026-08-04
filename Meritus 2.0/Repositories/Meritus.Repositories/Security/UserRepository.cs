using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.Common;

namespace Meritus.Security
{
    public class UserRepository : IUserRepository
    {

        protected ILogging _Log = new Log();

        public UserRepository()
        {

        }

        public UserRepository(ILogging log)
        {
            this._Log = log;
        }

        public User Login(string userName, string password, UserType userType)
        {
            User user = null;

            try
            {
                this._Log.InfoFormat("Get User information using the username and password......");

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@HasDBAccess", 1);

                //eluxa (201.08.20)comment out default role for now until we figure out how to 
                //use an int for default role id instead of a guid
                //cmd.Parameters.AddWithValue("@DefaultRole", userType.GetHashCode());
                
                cmd.CommandText = "sp_SearchUsers";

                user = this.GetUser(cmd);
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in UserRepository.Login while retrieving user {0}: {1}", userName, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve user {0}.", userName));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in UserRepository.Login while saving user {0}: {1}", userName, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to save user {0}.", userName));
            }

            return user;
        }

        public User Login(string userName, string password, string PortalUID, string IPAddress)
        {
            User user = null;

            try
            {
                this._Log.InfoFormat("Get User information using the username and password......");

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@PortalUID", PortalUID);
                cmd.Parameters.AddWithValue("@HasDBAccess", 1);
                cmd.Parameters.AddWithValue("@IPAddress", IPAddress);

                cmd.CommandText = "sp_SearchUsers";

                user = this.GetUser(cmd);
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in UserRepository.Login while retrieving user {0}: {1}", userName, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve user {0}.", userName));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in UserRepository.Login while saving user {0}: {1}", userName, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to save user {0}.", userName));
            }
            
            return user;

        }

        public User GetUserByUserName(string userName)
        {
            User user = null;

            try
            {
                this._Log.InfoFormat("Get User information for username: {0}......", userName);

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.CommandText = "sp_SearchUsers";

                user = this.GetUser(cmd);
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in UserRepository.GetUserByUserName while retrieving user {0}: {1}", userName, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve user {0}.", userName));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in UserRepository.GetUserByUserName while saving user {0}: {1}", userName, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to save user {0}.", userName));
            }

            return user;

        }

        protected User GetUser(SqlCommand cmd)
        {
            User user = null;

            using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
            {
                connection.Open();

                cmd.Connection = connection;

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        user = this.FillUser(dr);
                    }

                    dr.Close();
                }

                connection.Close();
            }
           
            return user;
        }

        public void SaveUser(User user)
        {

            try
            {
                this._Log.InfoFormat("Saving User '{0}'......", user.UserName);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@HookTableKeyUID", user.HookTableKeyUID);
                    cmd.Parameters.AddWithValue("@HookTableUID", user.HookTableUID);
                    cmd.Parameters.AddWithValue("@HookTableName", user.HookTableName);
                    cmd.Parameters.AddWithValue("@UserName", user.UserName);
                    cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", user.LastName);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@GroupUID", user.GroupUID);
                    cmd.Parameters.AddWithValue("@Disabled", user.Disabled);
                    cmd.Parameters.AddWithValue("@HasDBAccess", user.HasDBAccess);
                    cmd.Parameters.AddWithValue("@AccessLevelUID", user.AccessLevelUID);
                    cmd.Parameters.AddWithValue("@PasswordQuestion", user.PasswordQuestion);
                    cmd.Parameters.AddWithValue("@PasswordAnswer", user.PasswordAnswer);
                    cmd.Parameters.AddWithValue("@UserCreated", user.UserCreated);
                    cmd.Parameters.AddWithValue("@DefaultRoleUID", user.DefaultRoleUID);
                    cmd.Parameters.AddWithValue("@ParentUID", user.ParentUID);
                    cmd.Parameters.AddWithValue("CustomerUID", user.CustomerUID);
                    cmd.Parameters.AddWithValue("@ChangePwdDate", user.ChangePwdDate);
                    cmd.Parameters.AddWithValue("@InternalAccountAccess", user.InternalAccountAccess);
                    cmd.Parameters.AddWithValue("@EmailReceipt", user.EmailReceipt);


                    if (int.Parse(user.UserID) <= 0)
                    {
                        //insert user
                        this._Log.InfoFormat("Inserting a new User '{0}'......", user.UserName);

                        cmd.CommandText = "sp_InsertUser";

                        SqlParameter prm = new SqlParameter("@UID", new Guid("d"));
                        prm.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(prm);

                        //execute insert
                        cmd.ExecuteNonQuery();

                        //output and assign UserUID
                        user.UserUID = new Guid(cmd.Parameters["@UID"].Value.ToString());

                        this._Log.InfoFormat("User '{0}' added and assigned [ID={1}].", user.UserName, user.UserID);
                    }
                    else
                    {
                        //update user
                        this._Log.InfoFormat("Updating User '{0}' [ID={1}]......", user.UserName, user.UserID);

                        cmd.CommandText = "sp_AXP_UpdateAppTemplate";
                        cmd.Parameters.AddWithValue("@UID", user.UserUID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("User '{0}' [ID={1}] updated.", user.UserName, user.UserID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in UserRepository.SaveUser while saving User {0}: {1}", user.UserName, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to save user '{0}' [ID={1}].", user.UserName, user.UserID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in UserRepository.SaveUser while saving User {0}: {1}", user.UserName, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to save user '{0}' [ID={1}].", user.UserName, user.UserID));
            }
        }

        public IEnumerable<Portal> GetUserPortals(Guid UserUID)
        {
            List<Portal> PortalList = new List<Portal>();

            try
            {
                this._Log.InfoFormat("Retrieving Portals from the database......");

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserUID", UserUID);
                    cmd.CommandText = "sp_SearchUserPortals";

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Portal portal = new Portal()
                            {
                                PortalID = int.Parse(dr["UID"].ToString()),
                                MeritusPortal = (MPortal)int.Parse(dr["UID"].ToString()),
                                PortalName = dr["Name"].ToString(),
                                Description = dr["Description"].ToString(),
                                Enabled = bool.Parse(dr["Enabled"].ToString())
                            };

                            this._Log.DebugFormat("Load all the groups for the UserUID: {0}.", UserUID);

                            PortalList.Add(portal);
                        }

                    }

                    this._Log.InfoFormat("All the groups are retrieved for the UserUID: {0}.", UserUID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in UserRepository.GetUserGroups while retrieving all the groups for the UserUID '{1}': {0}", ex.Message, UserUID);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the groups for given user"));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {1} was thrown in UserRepository.GetUserGroups while retrieving all the groups for the UserUID '{2}': {0}", ex.Message, ex.GetType().Name, UserUID);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the groups for given user"));
            }

            return PortalList;
        }

        public IEnumerable<User> GetChildUsers(Guid UserUID)
        {
            List<User> ChildUsers = new List<User>();

            try
            {
                this._Log.InfoFormat("Retrieving Child Users from the database......");

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ParentUID", UserUID);
                    cmd.Parameters.AddWithValue("@Enabled", 1);

                    cmd.CommandText = "sp_SearchUsers";

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            User user = this.FillUser(dr);

                            this._Log.DebugFormat("Load all the groups for the UserUID: {0}.", UserUID);

                            ChildUsers.Add(user);
                        }
                    }

                    this._Log.InfoFormat("All the child users are retrieved for the UserUID: {0}.", UserUID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in UserRepository.GetChildUsers while retrieving all the child users for the UserUID '{1}': {0}", ex.Message, UserUID);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the child users for given user"));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {1} was thrown in UserRepository.GetChildUsers while retrieving all the child users for the UserUID '{2}': {0}", ex.Message, ex.GetType().Name, UserUID);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the child users for given user"));
            }

            return ChildUsers;
        }
        
        public IEnumerable<Group> GetUserGroups(Guid UserUID)
        {

            List<Group> groupsList = new List<Group>();

            try
            {
                this._Log.InfoFormat("Retrieving Roles from the database......");

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;     

                    cmd.Parameters.AddWithValue("@UserUID", UserUID);
                    cmd.Parameters.AddWithValue("@Enabled", 1);
                    cmd.CommandText = "sp_SearchUserRoles";

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Group group = new Group()
                            {
                                GroupUID = new Guid(rdr["GroupUID"].ToString()),
                                GroupID = rdr["TemplateName"].ToString(),
                                GroupName = rdr["SalesPartnerID"].ToString(),
                                Description = rdr["BankID"].ToString(),
                                Enabled = bool.Parse(rdr["BankID"].ToString())
                            };

                            this._Log.DebugFormat("Load all the groups for the UserUID: {0}.",UserUID);

                            groupsList.Add(group);
                        }

                    }

                    this._Log.InfoFormat("All the groups are retrieved for the UserUID: {0}.", UserUID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in UserRepository.GetUserGroups while retrieving all the groups for the UserUID '{1}': {0}", ex.Message,UserUID);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the groups for given user"));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {1} was thrown in UserRepository.GetUserGroups while retrieving all the groups for the UserUID '{2}': {0}", ex.Message, ex.GetType().Name,UserUID);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the groups for given user"));
            }

            return groupsList;

        }

        protected User FillUser(SqlDataReader dr)
        {
            User user = new User();

            Guid g;
            DateTime t;

            //output and assign user object
            if(Guid.TryParse(dr["UID"].ToString(), out g))
                user.UserUID = g;

            user.UserID = dr["UserID"].ToString();

            if (Guid.TryParse(dr["AccessLevelUID"].ToString(), out g))
                user.AccessLevelUID = g;

            if (Guid.TryParse(dr["HookTableKeyUID"].ToString(), out g))
                user.HookTableKeyUID = g;

            if (Guid.TryParse(dr["HookTableUID"].ToString(), out g))
                user.HookTableUID = g;

            user.HookTableName = dr["HookTableName"].ToString();
            user.AgentDBA = dr["AgentDBA"].ToString();
            user.AgentID = Validation.if_i(dr["AgentID2"].ToString(), 0);

            if (Guid.TryParse(dr["AgentID"].ToString(), out g))
                user.AgentUID = g;

            user.UserName = dr["UserName"].ToString();
            user.LastName = dr["LastName"].ToString();
            user.FirstName = dr["FirstName"].ToString();

            if (Guid.TryParse(dr["GroupUID"].ToString(), out g))
                user.GroupUID = g;

            user.Email = dr["Email"].ToString();

            if (Guid.TryParse(dr["DefaultRoleUID"].ToString(), out g))
                user.DefaultRoleUID = g;

            user.DefaultRoleName = dr["DefaultRoleName"].ToString();
            user.HasDBAccess = Validation.if_b(dr["HasDBAccess"].ToString(), false);
            user.IsInternal = Validation.if_b(dr["IsInternal"].ToString(), false);
            user.IsAgent = Validation.if_b(dr["IsAgent"].ToString(), false);
            user.IsMerchant = Validation.if_b(dr["IsMerchant"].ToString(), false);
            user.IsSuperUser = Validation.if_b(dr["IsSuperUser"].ToString(), false);
            user.IsBank = Validation.if_b(dr["IsBank"].ToString(), false);
            user.IsCorporateAccount = Validation.if_b(dr["IsCorporateAccount"].ToString(), false);
            user.PwdChangeDays = Validation.if_i(dr["PwdChangeDays"].ToString(), 0);

            if (Guid.TryParse(dr["ParentUID"].ToString(), out g))
                user.ParentUID = g;

            user.LoginAttempts = Validation.if_i(dr["LoginAttempts"].ToString(), 0);
            user.ParentUserFullName = dr["ParentUserFullName"].ToString();
            //user.FirstLastName = dr["UserFullName"].ToString();

            if (Guid.TryParse(dr["CustomerUID"].ToString(), out g))
                user.CustomerUID = g;

            user.DBA = dr["DBA"].ToString();
            user.HookTableKeyID = dr["HookTableKeyID"].ToString();
            user.InternalAccountAccess = Validation.if_b(dr["InternalAccountAccess"].ToString(), false);

            if (DateTime.TryParse(dr["ChangePwdDate"].ToString(), out t))
                user.ChangePwdDate = t;

            if (DateTime.TryParse(dr["LastPwdChangeDate"].ToString(), out t))
                user.LastPwdChangeDate = t;

            user.EmailReceipt = Validation.if_b(dr["EmailReceipt"].ToString(), false);
            

            return user;
        }
    }
}
