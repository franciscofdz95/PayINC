using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;
using CommonUtility;


namespace PaymentXP.DataObjects
{
    public class DataUser
    {

        private static DataUser m_Instance;

        public static DataUser GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataUser();

            return m_Instance;
        }

        //public int InsertChangeLog(string DBA, string UserName, string UID, int ID, string Objectname, string Change)
        //{
        //    return InsertChangeLog(DBA, UserName, UID, ID.ToString(), Objectname, Change, string.Empty);
        //}

        //public int InsertChangeLog(string DBA, string UserName, string UID, string ID, string Objectname, string Change)
        //{
        //    return InsertChangeLog(DBA, UserName, UID, ID.ToString(), Objectname, Change, string.Empty);
        //}

        public int InsertChangeLog(string DBA, string UserName, string UID, int ID, string Objectname, string Change, string PortalUID)
        {
            return InsertChangeLog(DBA, UserName, UID, ID.ToString(), Objectname, Change, PortalUID);
        }

        public int InsertChangeLog(string DBA, string UserName, string UID, string ID, string Objectname, string Change, string PortalUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertChangeLog";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@LogID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(UID)));
            cmd.Parameters.Add(new SqlParameter("@ID", ID));
            cmd.Parameters.Add(new SqlParameter("@Change", Change));
            cmd.Parameters.Add(new SqlParameter("@Objectname", Objectname));
            cmd.Parameters.Add(new SqlParameter("@UserID", UserName));
            cmd.Parameters.Add(new SqlParameter("@DBA", DBA));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", DataLayer.UID2Field(PortalUID)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return Convert.ToInt32(cmd.Parameters["@LogID"].Value);
            else
                return -1;



        }

        public int DeleteUser(string UserUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteUser";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", UserUID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public int UpdateUserRoles(string UserUID, string RoleUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserRole";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@RoleUID", RoleUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public int InsertUserRoles(string UserUID, string RoleUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUserRole";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@RoleUID", RoleUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public int CopyUserRoles(string UserUID, string RoleUID, bool Checked, string CopyUserUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CopyUserRole";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserUID", UserUID);
            cmd.Parameters.AddWithValue("@RoleUID", RoleUID);
            cmd.Parameters.AddWithValue("@Checked", Checked);
            cmd.Parameters.AddWithValue("@CopyUserUID", CopyUserUID);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public void DeleteMerchantUser(string RoleUID, string UserUID)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_DeleteMerchantUser";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@RoleUID", RoleUID));
                cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public int UpdateUserPortals(string UserUID, string RoleUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserPortal";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", RoleUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public int UpdateMerchantUserPortals(string MerchantUID, string RoleUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantUserPortal";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", RoleUID));
            cmd.Parameters.Add(new SqlParameter("@Enabled", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateUserStatus(string UserUID, bool Active)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserStatus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@Active", Active));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public int InsertUserPortals(string UserUID, string RoleUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUserPortal";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", RoleUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public IList<User> GetUserParents(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUserParents";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<User> list = new List<User>();
            User user;
            while (dr.Read())
            {
                user = new User();
                user.UID = dr["UID"].ToString();
                user.UserID = dr["UserID"].ToString();
                user.AccessLevelUID = dr["AccessLevelUID"].ToString();
                user.HookTableKeyUID = DataLayer.Field2Str(dr["HookTableKeyUID"]);
                user.HookTableUID = dr["HookTableUID"].ToString();
                user.HookTableName = dr["HookTableName"].ToString();
                user.AgentUID = dr["AgentID"].ToString();
                user.UserName = dr["UserName"].ToString();
                user.Password = dr["Password"].ToString();
                user.LastName = dr["LastName"].ToString();
                user.FirstName = dr["FirstName"].ToString();
                user.GroupUID = dr["GroupUID"].ToString();
                user.Email = dr["Email"].ToString();
                user.DefaultRoleUID = dr["DefaultRoleUID"].ToString();
                user.DefaultRoleName = dr["DefaultRoleName"].ToString();
                user.HasDBAccess = DataLayer.Field2Bool(dr["HasDBAccess"]);
                user.IsInternal = DataLayer.Field2Bool(dr["IsInternal"]);
                user.IsAgent = DataLayer.Field2Bool(dr["IsAgent"]);
                user.IsMerchant = DataLayer.Field2Bool(dr["IsMerchant"]);
                user.IsBank = DataLayer.Field2Bool(dr["IsBank"]);
                user.IsSuperUser = DataLayer.Field2Bool(dr["IsSuperUser"]);
                user.PwdChangeDays = DataLayer.Field2Int(dr["PwdChangeDays"]);
                user.ParentUID = dr["ParentUID"].ToString();
                user.LoginAttempts = DataLayer.Field2Int(dr["LoginAttempts"]);
                user.ParentUserFullName = dr["ParentUserFullName"].ToString();
                user.FirstLastName = dr["UserFullName"].ToString();
                list.Add(user);
            }
            dr.Close();
            return list;
        }
        /// <summary>
        /// Update AlternativeGatewayKey in user table for PXP-12673 by koshlendra
        /// </summary>
        /// <param name="UserUID"></param>
        /// <param name="Enabled"></param>
        /// <param name="AltGatewayKey"></param>
        /// <returns></returns>
        public int UpdateAlternativeGatewayKey(string UserUID, bool Enabled, string AltGatewayKey)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserAltGatewayKey";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@EnableAltGatewayKey", Enabled));
            cmd.Parameters.Add(new SqlParameter("@AltGatewayKey", AltGatewayKey));


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public IList<User> GetUsers(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUsers";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<User> list = new List<User>();
            User user;

            while (dr.Read())
            {
                user = new User();
                user.UID = dr["UID"].ToString();
                user.UserID = dr["UserID"].ToString();
                user.AccessLevelUID = dr["AccessLevelUID"].ToString();
                user.HookTableKeyUID = DataLayer.Field2Str(dr["HookTableKeyUID"]);
                user.HookTableUID = dr["HookTableUID"].ToString();
                user.HookTableName = dr["HookTableName"].ToString();
                user.AgentDBA = dr["AgentDBA"].ToString();
                user.AgentID = DataLayer.Field2Int(dr["AgentID2"]);
                user.AgentUID = dr["AgentID"].ToString();
                user.UserName = dr["UserName"].ToString();
                user.Password = dr["Password"].ToString();
                user.PasswordMask = dr["PasswordMask"].ToString();
                user.LastName = dr["LastName"].ToString();
                user.FirstName = dr["FirstName"].ToString();
                user.GroupUID = dr["GroupUID"].ToString();
                user.Email = dr["Email"].ToString();
                user.DefaultRoleUID = dr["DefaultRoleUID"].ToString();
                user.DefaultRoleName = dr["DefaultRoleName"].ToString();
                user.HasDBAccess = DataLayer.Field2Bool(dr["HasDBAccess"]);
                user.IsInternal = DataLayer.Field2Bool(dr["IsInternal"]);
                user.IsAgent = DataLayer.Field2Bool(dr["IsAgent"]);
                user.IsMerchant = DataLayer.Field2Bool(dr["IsMerchant"]);
                user.IsSuperUser = DataLayer.Field2Bool(dr["IsSuperUser"]);
                user.IsBank = DataLayer.Field2Bool(dr["IsBank"]);
                user.IsCorporateAccount = DataLayer.Field2Bool(dr["IsCorporateAccount"]);
                user.PwdChangeDays = DataLayer.Field2Int(dr["PwdChangeDays"]);
                user.ParentUID = dr["ParentUID"].ToString();
                user.LoginAttempts = DataLayer.Field2Int(dr["LoginAttempts"]);
                user.ParentUserFullName = dr["ParentUserFullName"].ToString();
                user.FirstLastName = dr["UserFullName"].ToString();
                user.CustomerUID = dr["CustomerUID"].ToString();
                user.DBA = dr["DBA"].ToString();
                user.HookTableKeyID = dr["HookTableKeyID"].ToString();
                user.InternalAccountAccess = DataLayer.Field2Bool(dr["InternalAccountAccess"]);
                user.EmailReceipt = DataLayer.Field2Bool(dr["EmailReceipt"]);
                //code changes for PXP-12673 by koshlendra start
                user.EnableAltGatewayKey = DataLayer.Field2Bool(dr["EnableAltGatewayKey"]);
                user.AltGatewayKey = dr["AltGatewayKey"].ToString();
                //code changes for PXP-12673 by koshlendra end

                user.DatePattern = dr["DatePattern"].ToString();
                user.TimePattern = dr["TimePattern"].ToString();
                int timezoneId;
                if (int.TryParse(dr["TimeZoneID"].ToString(), out timezoneId))
                    user.TimeZone = (TimeZones)timezoneId;

                user.ChangePwdDate = DataLayer.Field2Date(dr["ChangePwdDate"]);
                user.LastPwdChangeDate = DataLayer.Field2Date(dr["LastPwdChangeDate"]);

                if (dr["PasswordHash"] != DBNull.Value)
                    user.PasswordHash = (byte[])dr["PasswordHash"];

                if (prms.ContainsKey("@HookTableKeyUID"))
                {
                    Hashtable p = new Hashtable();
                    p.Add("@UserUID", user.UID);
                    user.UserPortals = GetUserPortals(p);
                }


                int officeid;
                if (int.TryParse(dr["OfficeID"].ToString(), out officeid))
                    user.Office = (CommonUtility.Util.Offices)officeid;

                user.OfficeName = dr["OfficeName"].ToString();

                //MFA
                user.OktaUserID = dr["OktaUserID"].ToString();
                user.IsMFAEnabled = DataLayer.Field2Bool(dr["IsMFAEnabled"]);
                user.IsMFAActive = DataLayer.Field2Bool(dr["IsMFAActive"]);
                user.OktaPassword = dr["OktaPassword"].ToString();
                user.MFAGroupID = dr["MFAGroupID"].ToString();

                list.Add(user);
            }

            dr.Close();

            return list;
        }


        public struct UserMerchant
        {
            public string UserName;
            public int MerchantID;
            public bool IsInternal;
        }

        public UserMerchant GetMerchantID(string UserName)
        {
            UserMerchant userMerchant = new UserMerchant();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchUser_Merchant";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();
                prms.Add("@UserName", UserName);
                DataLayer.AppendParamters(cmd, prms);

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    userMerchant.UserName = dr["UserName"].ToString();
                    userMerchant.MerchantID = DataLayer.Field2Int(dr["MerchantID"]);
                    userMerchant.IsInternal = DataLayer.Field2Bool(dr["IsInternal"]);
                }
            }
            catch
            {

            }

            return userMerchant;
        }

        /// <summary>
        /// includes token data
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public IList<User> GetUsersSingleSignOn(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUsers";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<User> list = new List<User>();
            User user;

            while (dr.Read())
            {
                user = new User();
                user.UID = dr["UID"].ToString();
                user.UserID = dr["UserID"].ToString();
                user.AccessLevelUID = dr["AccessLevelUID"].ToString();
                user.HookTableKeyUID = DataLayer.Field2Str(dr["HookTableKeyUID"]);
                user.HookTableUID = dr["HookTableUID"].ToString();
                user.HookTableName = dr["HookTableName"].ToString();
                user.AgentDBA = dr["AgentDBA"].ToString();
                user.AgentID = DataLayer.Field2Int(dr["AgentID2"]);
                user.AgentUID = dr["AgentID"].ToString();
                user.UserName = dr["UserName"].ToString();
                user.Password = dr["Password"].ToString();
                user.PasswordMask = dr["PasswordMask"].ToString();
                user.LastName = dr["LastName"].ToString();
                user.FirstName = dr["FirstName"].ToString();
                user.GroupUID = dr["GroupUID"].ToString();
                user.Email = dr["Email"].ToString();
                user.DefaultRoleUID = dr["DefaultRoleUID"].ToString();
                user.DefaultRoleName = dr["DefaultRoleName"].ToString();
                user.HasDBAccess = DataLayer.Field2Bool(dr["HasDBAccess"]);
                user.IsInternal = DataLayer.Field2Bool(dr["IsInternal"]);
                user.IsAgent = DataLayer.Field2Bool(dr["IsAgent"]);
                user.IsMerchant = DataLayer.Field2Bool(dr["IsMerchant"]);
                user.IsSuperUser = DataLayer.Field2Bool(dr["IsSuperUser"]);
                user.IsBank = DataLayer.Field2Bool(dr["IsBank"]);
                user.IsCorporateAccount = DataLayer.Field2Bool(dr["IsCorporateAccount"]);
                user.PwdChangeDays = DataLayer.Field2Int(dr["PwdChangeDays"]);
                user.ParentUID = dr["ParentUID"].ToString();
                user.LoginAttempts = DataLayer.Field2Int(dr["LoginAttempts"]);
                user.ParentUserFullName = dr["ParentUserFullName"].ToString();
                user.FirstLastName = dr["UserFullName"].ToString();
                user.CustomerUID = dr["CustomerUID"].ToString();
                user.DBA = dr["DBA"].ToString();
                user.HookTableKeyID = dr["HookTableKeyID"].ToString();
                user.InternalAccountAccess = DataLayer.Field2Bool(dr["InternalAccountAccess"]);
                user.ChangePwdDate = DataLayer.Field2Date(dr["ChangePwdDate"]);
                user.LastPwdChangeDate = DataLayer.Field2Date(dr["LastPwdChangeDate"]);
                user.EmailReceipt = DataLayer.Field2Bool(dr["EmailReceipt"]);
                if (dr["PasswordHash"] != DBNull.Value)
                    user.PasswordHash = (byte[])dr["PasswordHash"];

                if (prms.ContainsKey("@HookTableKeyUID"))
                {
                    Hashtable p = new Hashtable();
                    p.Add("@UserUID", user.UID);
                    user.UserPortals = GetUserPortals(p);
                }

                list.Add(user);
            }

            dr.Close();

            return list;
        }

        public IList<User> GetInternalUsers()
        {
            return GetInternalUsers(new Hashtable());
        }

        public IList<User> GetInternalUsers(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectInternalUsers";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<User> list = new List<User>();
            User user;

            while (dr.Read())
            {
                user = new User();
                user.UID = dr["UID"].ToString();
                user.UserID = dr["UserID"].ToString();
                user.AccessLevelUID = dr["AccessLevelUID"].ToString();
                user.HookTableKeyUID = DataLayer.Field2Str(dr["HookTableKeyUID"]);
                user.HookTableUID = dr["HookTableUID"].ToString();
                user.HookTableName = dr["HookTableName"].ToString();
                user.AgentDBA = dr["AgentDBA"].ToString();
                user.AgentID = DataLayer.Field2Int(dr["AgentID2"]);
                user.AgentUID = dr["AgentID"].ToString();
                user.UserName = dr["UserName"].ToString();
                user.Password = dr["Password"].ToString();
                user.PasswordMask = dr["PasswordMask"].ToString();
                user.LastName = dr["LastName"].ToString();
                user.FirstName = dr["FirstName"].ToString();
                user.GroupUID = dr["GroupUID"].ToString();
                user.Email = dr["Email"].ToString();
                user.DefaultRoleUID = dr["DefaultRoleUID"].ToString();
                user.DefaultRoleName = dr["DefaultRoleName"].ToString();
                user.HasDBAccess = DataLayer.Field2Bool(dr["HasDBAccess"]);
                user.IsInternal = DataLayer.Field2Bool(dr["IsInternal"]);
                user.IsAgent = DataLayer.Field2Bool(dr["IsAgent"]);
                user.IsMerchant = DataLayer.Field2Bool(dr["IsMerchant"]);
                user.IsSuperUser = DataLayer.Field2Bool(dr["IsSuperUser"]);
                //user.IsBank = DataLayer.Field2Bool(dr["IsBank"]);
                user.PwdChangeDays = DataLayer.Field2Int(dr["PwdChangeDays"]);
                user.ParentUID = dr["ParentUID"].ToString();
                user.LoginAttempts = DataLayer.Field2Int(dr["LoginAttempts"]);
                user.ParentUserFullName = dr["ParentUserFullName"].ToString();
                user.FirstLastName = dr["UserFullName"].ToString();
                user.CustomerUID = dr["CustomerUID"].ToString();
                user.FirstLastName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString();
                list.Add(user);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetInternalUsers_List()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectInternalUsers";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["UID"].ToString();
                item.ItemText = dr["UserFullName"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetSalesSupport_List(string RoleUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectInternalUsers";
            cmd.Parameters.AddWithValue("@DefaultRoleUID", RoleUID);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["UID"].ToString();
                item.ItemText = dr["UserFullName"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public User GetUserByUserID(int UserID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UserID", UserID);

            IList<User> list = this.GetUsers(prms);

            if (list.Count > 0)
            {
                User user = list[0];
                return user;
            }
            else
                return null;
        }

        public User GetUser(string UserUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", UserUID);

            IList<User> list = this.GetUsers(prms);

            if (list.Count > 0)
            {
                User user = list[0];
                prms.Clear();
                prms.Add("@UserUID", user.UID);
                user.UserRoles = GetUserRoles(prms);
                user.UserPortals = GetUserPortals(prms);

                return user;
            }
            else
                return null;
        }

        public bool IPAddressHasAccess(string IPAddress)
        {
            bool perform = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserIPAddress";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@IPAddress", IPAddress));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            if (dr.Read())
                perform = true;
            else
                perform = false;

            dr.Close();

            return perform;

        }

        public User GetUserPassword(string UserName, string CheckingAccountNumber)
        {
            User user = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUserPassword";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
            cmd.Parameters.Add(new SqlParameter("@CheckingAccountNumber", CheckingAccountNumber));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            if (dr.Read())
            {
                user = new User();
                user.Password = dr["Password"].ToString();
                user.Email = dr["BusinessEmailAddress"].ToString();

            }

            dr.Close();


            return user;

        }

        public User GetUserLoginSingleSignOn(long tokenID, Guid token, Guid userUID, string userAgent, Guid merchantAppUID, string PortalUID, string IPAddress)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", userUID);
            prms.Add("@TokenID", tokenID);
            prms.Add("@Token", token);
            prms.Add("@UserAgent", userAgent);

            if (merchantAppUID != Guid.Empty)
            {
                prms.Add("@MerchantAppUID", merchantAppUID);
            }

            prms.Add("@HasDBAccess", 1);
            prms.Add("@IPAddress", IPAddress);

            IList<User> list = this.GetUsersSingleSignOn(prms);

            User user = null;

            if (list.Count > 0)
                user = list[0];

            return user;
        }

        /// <summary>
        /// This seems to be exactly the same as GetUserPortalLogin!?
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <param name="PortalUID"></param>
        /// <param name="IPAddress"></param>
        /// <returns></returns>
        public User GetUserLogin(string UserName, string Password, string PortalUID, string IPAddress)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UserName", UserName);
            prms.Add("@Password", Password);
            prms.Add("@PortalUID", PortalUID);
            prms.Add("@HasDBAccess", 1);
            prms.Add("@IPAddress", IPAddress);

            IList<User> list = this.GetUsers(prms);

            User user = null;

            if (list.Count > 0)
                user = list[0];

            return user;
        }
        public LogonToken InsertLogonToken(Guid uid, string userAgent)
        {
            return InsertLogonToken(uid, userAgent, Guid.Empty);
        }

        public LogonToken InsertLogonToken(Guid uid, string userAgent, Guid merchantAppUID)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertLogonToken";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();

                prms.Add("@UserUID", uid);
                prms.Add("@UserAgent", userAgent);

                if (merchantAppUID != Guid.Empty)
                {
                    prms.Add("@MerchantAppUID", merchantAppUID);
                }

                DataLayer.AppendParamters(cmd, prms);

                using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    if (dr.Read())
                    {
                        return new LogonToken()
                        {
                            Token = new Guid(dr["Token"].ToString()),
                            TokenID = DataLayer.Field2Long(dr["TokenID"]),
                            UserUID = new Guid(dr["UserUID"].ToString()),
                            MerchantAppUID = (dr["MerchantAppUID"] != DBNull.Value) ? new Guid(dr["MerchantAppUID"].ToString()) : Guid.Empty
                        };
                    }
                }
            }

            return null;
        }

        //This may not be needed because sp_SearchUsers calls it for verification
        public bool GetLogonToken(long tokenID, Guid token, string urlReferrer, string userAgent, Guid userUID)
        {
            return GetLogonToken(tokenID, token, userUID, urlReferrer, userAgent, Guid.Empty);
        }

        //This may not be needed because sp_SearchUsers calls it for verification
        public bool GetLogonToken(long tokenID, Guid token, Guid userUID, string urlReferrer, string userAgent, Guid merchantAppUID)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectLogonToken";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@TokenID", tokenID);
                prms.Add("@Token", token);
                prms.Add("@UserUID", userUID);
                prms.Add("@UrlReferrer", urlReferrer);
                prms.Add("@UserAgent", userAgent);

                if (merchantAppUID != Guid.Empty)
                {
                    prms.Add("@MerchantAppUID", merchantAppUID);
                }
                SqlParameter outputParam = new SqlParameter()
                {
                    Direction = ParameterDirection.Output,
                    ParameterName = "@IsValid",
                    SqlDbType = SqlDbType.Bit
                };

                DataLayer.AppendParamters(cmd, prms);
                cmd.Parameters.Add(outputParam);

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                return bool.Parse(outputParam.Value.ToString());
            }
        }


        /// <summary>
        /// This method was added to support login to merchant web for merchant accounts that have been disabled.
        /// This method is similar to GetUserLogin with the exception of excluding the @HasDBAccess parameter for 
        /// the stored procedure. I added this method because I did not want to modify the GetUserLogin method
        /// </summary>
        /// <param name="UserName">login account</param>
        /// <param name="Password">password</param>
        /// <param name="PortalUID">user portal Id</param>
        /// <param name="IPAddress">IP Address of login</param>
        /// <returns>User account</returns>
        public User GetUserPortalLogin(string UserName, string Password, string PortalUID, string IPAddress)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UserName", UserName);
            prms.Add("@Password", Password);
            prms.Add("@PortalUID", PortalUID);
            prms.Add("@IPAddress", IPAddress);

            IList<User> list = this.GetUsers(prms);

            User user = null;

            if (list.Count > 0)
                user = list[0];

            return user;
        }

        public User GetPassword(int MerchantID, string CheckingAccount, string PortalUID, string IPAddress)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@CheckingAccount", CheckingAccount);
            prms.Add("@PortalUID", PortalUID);
            prms.Add("@IPAddress", IPAddress);

            IList<User> list = this.GetUsers(prms);

            User user = null;

            if (list.Count > 0)
                user = list[0];

            return user;
        }

        public IList<UserPortal> GetUserPortals(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserPortals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            //Get user roles
            IList<UserPortal> PortalList = new List<UserPortal>();
            UserPortal portal = null;

            while (dr.Read())
            {
                portal = new UserPortal();
                portal.PortalID = dr["UID"].ToString();
                portal.Name = dr["Name"].ToString();
                portal.Description = dr["Description"].ToString();
                portal.Enabled = DataLayer.Field2Bool(dr["Enabled"]);
                PortalList.Add(portal);
            }

            dr.Close();

            return PortalList;
        }

        public IDictionary<string, UserRole> GetUserRoles(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserRoles";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            //Get user roles
            IDictionary<string, UserRole> RoleList = new Dictionary<string, UserRole>();
            UserRole role = null;

            while (dr.Read())
            {
                role = new UserRole();
                role.RoleID = dr["UID"].ToString().ToUpper();
                role.Name = dr["Name"].ToString();
                role.Description = dr["Description"].ToString();
                role.Enabled = DataLayer.Field2Bool(dr["Enabled"]);
                RoleList.Add(role.RoleID, role);
            }

            dr.Close();

            return RoleList;
        }

        public void GetFormPermissions(UserRole role)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchFormPermissions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RoleUID", role.RoleID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            //Get form access
            IList<UserForm> FormList = new List<UserForm>();
            UserForm frm = null;

            while (dr.Read())
            {
                frm = new UserForm();
                frm.FormUID = dr["FormUID"].ToString();
                frm.ID = dr["ID"].ToString();
                frm.Description = dr["Description"].ToString();
                frm.HasAccess = DataLayer.Field2Bool(dr["HasAccess"]);
                FormList.Add(frm);
            }
            dr.Close();
            role.UserForms = FormList;
        }

        public void GetUserFormPermissions(User user, string PortalUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserFormPermissions2";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UserUID", user.UID));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", PortalUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            //Get form access
            UserForm frm = null;

            while (dr.Read())
            {
                frm = new UserForm();
                frm.FormUID = dr["FormUID"].ToString();
                frm.ID = dr["ID"].ToString();
                frm.HasAccess = DataLayer.Field2Bool(dr["HasAccess"]);
                frm.Description = dr["Description"].ToString();
                user.UserForms.Add(frm.ID.ToUpper(), frm);

            }
            dr.Close();
        }

        public DataSet GetFormPermissions(string role, string PortalUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchFormPermissions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RoleUID", role));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", PortalUID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetUserFormPermissionsAll(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserFormPermissionsAll";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetUserObjectPermissionsAll(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserObjectPermissionsAll";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public void GetUserObjectPermissions(UserForm frm, User user, string PortalUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserObjectPermissions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UserUID", user.UID));
            cmd.Parameters.Add(new SqlParameter("@FormUID", frm.FormUID));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", PortalUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            //Get form access
            IList<ControlObject> ObjectList = new List<ControlObject>();
            ControlObject obj = null;

            while (dr.Read())
            {
                obj = new ControlObject();
                obj.ID = dr["ID"].ToString();
                obj.FormUID = dr["FormUID"].ToString();
                obj.FormID = dr["FormID"].ToString();
                obj.IsVisible = DataLayer.Field2Bool(dr["Visible"]);
                obj.IsEnabled = DataLayer.Field2Bool(dr["Enabled"]);
                obj.ItemKey = dr["ItemKey"].ToString();
                obj.Type = dr["Type"].ToString();
                ObjectList.Add(obj);
            }

            dr.Close();
            frm.ControlObjects = ObjectList;
        }

        public DataSet GetRoleObjects(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchObjectPermissions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public void GetRoleObjects(UserForm frm)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchObjectPermissions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@FormUID", frm.FormUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            //Get form access
            IList<ControlObject> ObjectList = new List<ControlObject>();
            ControlObject obj = null;

            while (dr.Read())
            {
                obj = new ControlObject();
                obj.ObjectID = dr["UID"].ToString();
                obj.ID = dr["ID"].ToString();
                obj.FormUID = dr["FormUID"].ToString();
                obj.Description = dr["Description"].ToString();
                obj.IsVisible = DataLayer.Field2Bool(dr["Visible"]);
                obj.IsEnabled = DataLayer.Field2Bool(dr["Enabled"]);
                obj.ItemKey = dr["ItemKey"].ToString();
                ObjectList.Add(obj);
            }
            dr.Close();
        }

        public DataSet GetRoleObjects(string RoleUID, string FormUID, string PortalUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchObjectPermissions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RoleUID", RoleUID));
            cmd.Parameters.Add(new SqlParameter("@FormUID", FormUID));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", PortalUID));

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }

        public void GetObjectDetails(ControlObject controlobject)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchObjectDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ObjectID", controlobject.ObjectID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            //Get form access
            IList<ControlObject> ObjectDtailList = new List<ControlObject>();
            ControlObject obj = null;

            while (dr.Read())
            {
                obj = new ControlObject();
                obj.ObjectID = dr["UID"].ToString();
                obj.ID = dr["ID"].ToString();
                obj.Description = dr["Description"].ToString();
                obj.IsVisible = DataLayer.Field2Bool(dr["Visible"]);
                obj.IsEnabled = DataLayer.Field2Bool(dr["Enabled"]);
                obj.ItemKey = dr["ItemKey"].ToString();
                obj.Type = dr["Type"].ToString();
                ObjectDtailList.Add(obj);
            }
            dr.Close();
            controlobject.ControlObjectDetails = ObjectDtailList;
        }


        public IList<UserPermissions> LoadUserObjectPermissionsAll(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserObjectPermissionsAll";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<UserPermissions> list = new List<UserPermissions>();
            UserPermissions item = null;

            while (dr.Read())
            {
                item = new UserPermissions();
                item.UserRoleObjectUID = dr["UserRoleObjectUID"].ToString();
                item.ObjectUID = dr["ObjectUID"].ToString();
                item.RoleUID = dr["RoleUID"].ToString();
                item.UserUID = dr["UserUID"].ToString();
                item.FormUID = dr["FormUID"].ToString();
                item.FormID = dr["FormID"].ToString();
                item.ID = dr["ID"].ToString();
                item.ControlDesc = dr["ControlDesc"].ToString();
                item.ItemKey = dr["ItemKey"].ToString();
                item.Type = dr["Type"].ToString();
                item.RoleName = dr["RoleName"].ToString();
                item.ObjectDesc = dr["ObjectDesc"].ToString();
                item.FormDesc = dr["FormDesc"].ToString();
                item.PortalName = dr["PortalName"].ToString();
                item.Visible = Convert.ToBoolean(dr["Visible"]);
                item.Enabled = Convert.ToBoolean(dr["Enabled"]);
                item.FormRef = dr["FormRef"].ToString();
                item.FormRefUID = dr["FormRefUID"].ToString();

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<UserPermissions> LoadRoleObjects(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchObjectPermissions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<UserPermissions> list = new List<UserPermissions>();
            UserPermissions item = null;

            while (dr.Read())
            {
                item = new UserPermissions();
                item.RoleObjectUID = dr["RoleObjectUID"].ToString();
                item.ObjectUID = dr["ObjectUID"].ToString();
                item.FormUID = dr["FormUID"].ToString();
                item.ID = dr["ID"].ToString();
                item.Description = dr["Description"].ToString();
                item.Visible = Convert.ToBoolean(dr["Visible"]);
                item.Enabled = Convert.ToBoolean(dr["Enabled"]);
                item.ItemKey = dr["ItemKey"].ToString();
                item.Type = dr["Type"].ToString();
                item.RoleUID = dr["RoleUID"].ToString();
                item.ControlDesc = dr["ControlDesc"].ToString();
                item.UserRoleObjectUID = dr["UserRoleObjectUID"].ToString();
                item.UserUID = dr["UserUID"].ToString();
                item.FormRef = dr["FormRef"].ToString();
                item.FormRefUID = dr["FormRefUID"].ToString();

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetAccessLevels(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAccessLevels";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Level"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetHookTables(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchHookTables";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetRoles(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRoles";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetPortals(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPortals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public int ChangePassword(string UserID, string OldPassword, string NewPassword, string UIDCodeResetPassword = null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateChangePassword";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", UserID));
            if (!string.IsNullOrEmpty(UIDCodeResetPassword))
                cmd.Parameters.Add(new SqlParameter("@UIDCodeResetPassword", UIDCodeResetPassword));
            cmd.Parameters.Add(new SqlParameter("@OldPassword", OldPassword));
            cmd.Parameters.Add(new SqlParameter("@NewPassword", NewPassword));

            //int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            //return intRows;

            SqlParameter prm = new SqlParameter("@Result", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            int result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            return result;
        }

        public int ChangePassword(string UserID, byte[] PasswordHash, string NewPassword, string UIDCodeResetPassword = null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateChangePassword";
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add(new SqlParameter("@UID", UserID));
            if (!string.IsNullOrEmpty(UIDCodeResetPassword))
                cmd.Parameters.Add(new SqlParameter("@UIDCodeResetPassword", UIDCodeResetPassword));
            SqlParameter x = new SqlParameter("@PasswordHash", PasswordHash);
            x.DbType = DbType.Binary;
            cmd.Parameters.Add(x);
            cmd.Parameters.Add(new SqlParameter("@NewPassword", NewPassword));

            //int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            //return intRows;

            SqlParameter prm = new SqlParameter("@Result", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            int result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            return result;
        }

        public int UpdateUserPassword(string UserName, string Password)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserPassword";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
            cmd.Parameters.Add(new SqlParameter("@Password", Password));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateUser(User user)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUser";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", user.UID));
            cmd.Parameters.Add(new SqlParameter("@HookTableKeyUID", DataLayer.UID2Field(user.HookTableKeyUID)));
            cmd.Parameters.Add(new SqlParameter("@HookTableUID", DataLayer.UID2Field(user.HookTableUID)));
            cmd.Parameters.Add(new SqlParameter("@HookTableName", user.HookTableName));
            cmd.Parameters.Add(new SqlParameter("@UserName", user.UserName));
            cmd.Parameters.Add(new SqlParameter("@Password", user.Password));
            cmd.Parameters.Add(new SqlParameter("@FirstName", user.FirstName));
            cmd.Parameters.Add(new SqlParameter("@LastName", user.LastName));
            cmd.Parameters.Add(new SqlParameter("@Email", user.Email));
            cmd.Parameters.Add(new SqlParameter("@GroupUID", DataLayer.UID2Field(user.GroupUID)));
            cmd.Parameters.Add(new SqlParameter("@Disabled", user.Disabled));
            cmd.Parameters.Add(new SqlParameter("@HasDBAccess", user.HasDBAccess));
            cmd.Parameters.Add(new SqlParameter("@AccessLevelUID", DataLayer.UID2Field(user.AccessLevelUID)));
            cmd.Parameters.Add(new SqlParameter("@PasswordQuestion", user.PasswordQuestion));
            cmd.Parameters.Add(new SqlParameter("@PasswordAnswer", user.PasswordAnswer));
            cmd.Parameters.Add(new SqlParameter("@UserModified", user.UserModified));
            cmd.Parameters.Add(new SqlParameter("@DefaultRoleUID", DataLayer.UID2Field(user.DefaultRoleUID)));
            cmd.Parameters.Add(new SqlParameter("CustomerUID", DataLayer.UID2Field(user.CustomerUID)));
            cmd.Parameters.Add(new SqlParameter("@ChangePwdDate", DataLayer.Date2Field(user.ChangePwdDate)));
            cmd.Parameters.Add(new SqlParameter("@InternalAccountAccess", DataLayer.Bool2Field(user.InternalAccountAccess)));
            cmd.Parameters.Add(new SqlParameter("@EmailReceipt", DataLayer.Bool2Field(user.EmailReceipt)));
            cmd.Parameters.Add(new SqlParameter("@LoginAttempts", DataLayer.Int2Field(user.LoginAttempts)));
            cmd.Parameters.Add(new SqlParameter("@TimePattern", user.TimePattern));
            cmd.Parameters.Add(new SqlParameter("@DatePattern", user.DatePattern));
            cmd.Parameters.Add(new SqlParameter("@TimeZoneID", (int)user.TimeZone));
            cmd.Parameters.Add(new SqlParameter("@OfficeID", (int)user.Office));
            //Ani - DM-4718
            cmd.Parameters.Add(new SqlParameter("@IsMFAEnabled", DataLayer.Bool2Field(user.IsMFAEnabled)));
            cmd.Parameters.Add(new SqlParameter("@OktaUserID", user.OktaUserID));
            //alamadrid DM-4764
            cmd.Parameters.Add(new SqlParameter("@IsMFAActive", DataLayer.Bool2Field(user.IsMFAActive)));
            cmd.Parameters.Add(new SqlParameter("@OktaPassword", user.OktaPassword));
            //alamadrid DM-4981
            cmd.Parameters.Add(new SqlParameter("@MFAGroupID", user.MFAGroupID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public void InsertUser(User user)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUser";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@HookTableKeyUID", DataLayer.UID2Field(user.HookTableKeyUID)));
            cmd.Parameters.Add(new SqlParameter("@HookTableUID", DataLayer.UID2Field(user.HookTableUID)));
            cmd.Parameters.Add(new SqlParameter("@HookTableName", user.HookTableName));
            cmd.Parameters.Add(new SqlParameter("@UserName", user.UserName));
            cmd.Parameters.Add(new SqlParameter("@Password", user.Password));
            cmd.Parameters.Add(new SqlParameter("@FirstName", user.FirstName));
            cmd.Parameters.Add(new SqlParameter("@LastName", user.LastName));
            cmd.Parameters.Add(new SqlParameter("@Email", user.Email));
            cmd.Parameters.Add(new SqlParameter("@GroupUID", DataLayer.UID2Field(user.GroupUID)));
            cmd.Parameters.Add(new SqlParameter("@Disabled", user.Disabled));
            cmd.Parameters.Add(new SqlParameter("@HasDBAccess", user.HasDBAccess));
            cmd.Parameters.Add(new SqlParameter("@AccessLevelUID", DataLayer.UID2Field(user.AccessLevelUID)));
            cmd.Parameters.Add(new SqlParameter("@PasswordQuestion", user.PasswordQuestion));
            cmd.Parameters.Add(new SqlParameter("@PasswordAnswer", user.PasswordAnswer));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", user.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@DefaultRoleUID", DataLayer.UID2Field(user.DefaultRoleUID)));
            cmd.Parameters.Add(new SqlParameter("@ParentUID", DataLayer.UID2Field(user.ParentUID)));
            cmd.Parameters.Add(new SqlParameter("CustomerUID", DataLayer.UID2Field(user.CustomerUID)));
            cmd.Parameters.Add(new SqlParameter("@ChangePwdDate", DataLayer.Date2Field(user.ChangePwdDate)));
            cmd.Parameters.Add(new SqlParameter("@InternalAccountAccess", DataLayer.Bool2Field(user.InternalAccountAccess)));
            cmd.Parameters.Add(new SqlParameter("@EmailReceipt", DataLayer.Bool2Field(user.EmailReceipt)));
            cmd.Parameters.Add(new SqlParameter("@TimePattern", user.TimePattern));
            cmd.Parameters.Add(new SqlParameter("@DatePattern", user.DatePattern));
            cmd.Parameters.Add(new SqlParameter("@TimeZoneID", (int)user.TimeZone));
            cmd.Parameters.Add(new SqlParameter("@OfficeID", (int)user.Office));
            //Ani - DM-4718
            cmd.Parameters.Add(new SqlParameter("@IsMFAEnabled", DataLayer.Bool2Field(user.IsMFAEnabled)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                user.UID = cmd.Parameters["@UID"].Value.ToString();
            else
                user.UID = "-1";
        }

        public int UpdateRoleForm(string RoleFormUID, bool HasAccess)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateRoleForm";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@RoleFormUID", RoleFormUID));
            cmd.Parameters.Add(new SqlParameter("@HasAccess", HasAccess));


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateRoleObject(string RoleObjectUID, bool Visible, bool Enabled)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateRoleObject";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@RoleObjectUID", RoleObjectUID));
            cmd.Parameters.Add(new SqlParameter("@Visible", Visible));
            cmd.Parameters.Add(new SqlParameter("@Enabled", Enabled));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateUserRoleObject(string UserRoleObjectUID, bool Visible, bool Enabled)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserRoleObject";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserRoleObjectUID", UserRoleObjectUID));
            cmd.Parameters.Add(new SqlParameter("@Visible", Visible));
            cmd.Parameters.Add(new SqlParameter("@Enabled", Enabled));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateUserRoleForm(string UserRoleFormUID, bool HasAccess)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserRoleForm";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserRoleFormUID", UserRoleFormUID));
            cmd.Parameters.Add(new SqlParameter("@HasAccess", HasAccess));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateUserRoleForm2(string UserUID, string FormUID, bool HasAccess)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserRoleForm2";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@FormUID", FormUID));
            cmd.Parameters.Add(new SqlParameter("@HasAccess", HasAccess));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int AddUserRoleObject(string UserUID, string RoleUID, string ObjectUID, bool Visible, bool Enabled)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUserRoleObject";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", UserUID));
            cmd.Parameters.Add(new SqlParameter("@RoleUID", RoleUID));
            cmd.Parameters.Add(new SqlParameter("@ObjectUID", ObjectUID));
            cmd.Parameters.Add(new SqlParameter("@Visible", Visible));
            cmd.Parameters.Add(new SqlParameter("@Enabled", Enabled));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public string InsertUserPasswordReset(string UserUID, string Email)
        {
            string new_UID = "";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUserPasswordReset";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@UserUID", UserUID);
            prms.Add("@Email", Email);
            prms.Add("@DateCreated", DateTime.Now.ToString());


            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            //int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            int intRows = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            if (intRows == 1)
            {
                new_UID = cmd.Parameters["@UID"].Value.ToString();
            }

            return new_UID;
        }

        public UserPasswordReset GetUserPasswordReset(string UID)
        {
            return GetUserPasswordReset(UID, TimeZones.NoTimeZone);
        }

        public UserPasswordReset GetUserPasswordReset(string UID, TimeZones usrTimeZone)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetUserPasswordReset";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@UID", UID);
            DataLayer.AppendParamters(cmd, prms);

            UserPasswordReset objUPR = null;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (dr != null)
                {
                    while (dr.Read())
                    {
                        objUPR = new UserPasswordReset();

                        objUPR.UID = dr["UID"].ToString();
                        objUPR.UserUID = dr["UserUID"].ToString();

                        DateTime dt;

                        if (DateTime.TryParse(dr["DateCreated"].ToString(), out dt))
                        {
                            if (usrTimeZone != TimeZones.NoTimeZone)
                            {
                                objUPR.DateCreated = dt.ConvertPSTToUserTime(usrTimeZone);
                            }
                            else
                            {
                                objUPR.DateCreated = dt;
                            }
                        }

                        objUPR.Email = dr["Email"].ToString();
                        objUPR.Username = dr["Username"].ToString();

                        if (dr["DateChanged"] == DBNull.Value)
                        {
                            objUPR.DateChanged = DateTime.MinValue;
                        }
                        else if (DateTime.TryParse(dr["DateChanged"].ToString(), out dt))
                        {
                            if (usrTimeZone != TimeZones.NoTimeZone)
                            {
                                objUPR.DateChanged = dt.ConvertPSTToUserTime(usrTimeZone);
                            }
                            else
                            {
                                objUPR.DateChanged = dt;
                            }
                        }

                        // should only run at max once.
                        break;

                    }
                }
            }

            return objUPR;
        }

        public int UpdateUserPasswordReset(string UID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserPasswordReset";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", UID));
            cmd.Parameters.Add(new SqlParameter("@DateChanged", DateTime.Now));

            int intRows = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return intRows;
        }

        /// <summary>
        /// Added by eluxa on 03/01/2013 to fix a bug in PXP where no user role forms were being populated when a new user
        /// gets created.
        /// </summary>
        /// <param name="userUID"></param>
        /// <param name="roleUID"></param>
        /// <param name="formUID"></param>
        /// <param name="hasAccess"></param>
        /// <returns>number of rows affected</returns>
        public int InsertUserRoleForm(string userUID, string roleUID, string formUID, bool hasAccess)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUserRoleForm";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserUID", userUID));
            cmd.Parameters.Add(new SqlParameter("@RoleUID", roleUID));
            cmd.Parameters.Add(new SqlParameter("@FormUID", formUID));
            cmd.Parameters.Add(new SqlParameter("@HasAccess", hasAccess));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }



        public IList<GenericListItem> GetMerchantUsers(string RoleUID)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantUsers";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@RoleUID", RoleUID);

            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["UserName"].ToString();
                item.ItemValue = dr["UserUID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public void SavePartnerChannelAccess(string userUID, List<int> partnerChannels)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserParterChannelAccess";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserUID", userUID);
            cmd.Parameters.AddWithValue("@PartnerChannelIDs", string.Join(",", partnerChannels));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void SaveOfficeAccess(string userUID, List<int> officeAccessList)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUserOfficeAccess";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserUID", userUID);
            cmd.Parameters.AddWithValue("@OfficeIDs", string.Join(",", officeAccessList));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void SaveUserQueueOffice(string userUID, List<int> qOfficeList, string updatedBy)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateQueueOfficeAccess";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserUID", userUID);
            cmd.Parameters.AddWithValue("@SelectedQueueOfficeIDs", string.Join(",", qOfficeList));
            cmd.Parameters.AddWithValue("@UserUpdatedBy", updatedBy);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public List<Office> GetUserOfficeAccess(string userID)
        {
            List<Office> officeAccess = new List<Office>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUserOfficeAccess";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    Office office = new Office()
                    {
                        OfficeID = int.Parse(rdr["OfficeID"].ToString()),
                        Name = rdr["OfficeName"].ToString(),
                        ViewQueue = Convert.ToBoolean(rdr["ViewQueue"])
                    };

                    officeAccess.Add(office);
                }

                rdr.Close();
            }

            return officeAccess;
        }

        public List<int> GetUserPartnerChannelAccess(string userUID)
        {
            List<int> partnerChannels = new List<int>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUserParterChannelAccess";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserUID", userUID);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    partnerChannels.Add(int.Parse(rdr["AgentGroupID"].ToString()));
                }

                rdr.Close();
            }


            return partnerChannels;
        }

        public List<GenericListItem> GetTimeZones(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTimeZones";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            List<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["TimeZoneID"].ToString();
                item.ItemText = dr["TimeZoneUTCOffset"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public List<GenericListItem> GetOfficeLocations(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectOffices";
            cmd.CommandType = CommandType.StoredProcedure;

            List<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (dr.Read())
                {
                    item = new GenericListItem();
                    item.ItemValue = dr["OfficeID"].ToString();
                    item.ItemText = dr["Name"].ToString();
                    list.Add(item);
                }

                dr.Close();
            }



            return list;
        }


        public void InsertExperianPassword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertExperianPassword";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public bool IsUserInAccountingRole(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_IsUserInAccountingRole";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = new DataSet();
            ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return Convert.ToBoolean(ds.Tables[0].Rows[0][0]);            
        }

        public bool UpdateLoginAttempts(string UID, string UserName, string PortalUID, bool HasDBAccess, string IPAddress, bool Success)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateLoginAttempts";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", UID));
            cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", PortalUID));
            cmd.Parameters.Add(new SqlParameter("@HasDBAccess", HasDBAccess));
            cmd.Parameters.Add(new SqlParameter("@IPAddress", IPAddress));
            cmd.Parameters.Add(new SqlParameter("@Success", Success));

            var value = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
            
            return string.IsNullOrWhiteSpace(value) ? false : Convert.ToBoolean(value);
        }

        public int InsertUserDeviceSession(int portalId, string portalUid, string userId, string userUid, string deviceUid, string sessionUid, string userAgent, DateTime sessionExpireDate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUserDeviceSession";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@PortalId", portalId));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", portalUid));
            cmd.Parameters.Add(new SqlParameter("@UserId", userId));
            cmd.Parameters.Add(new SqlParameter("@UserUID", userUid));
            cmd.Parameters.Add(new SqlParameter("@DeviceUID", deviceUid));
            cmd.Parameters.Add(new SqlParameter("@SessionUID", sessionUid));
            cmd.Parameters.Add(new SqlParameter("@UserAgent", userAgent));
            cmd.Parameters.Add(new SqlParameter("@sessionExpireDate", sessionExpireDate));

            var id = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
            return Convert.ToInt32(id);
        }

        public bool IsValidUserDeviceSession(string sessionUid, int portalId, string portalUid, string userId, string userUid, bool isLogin)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_IsValidUserDeviceSession";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@SessionUID", sessionUid));
            cmd.Parameters.Add(new SqlParameter("@PortalId", portalId));
            cmd.Parameters.Add(new SqlParameter("@PortalUID", portalUid));
            cmd.Parameters.Add(new SqlParameter("@UserId", userId));
            cmd.Parameters.Add(new SqlParameter("@UserUID", userUid));
            cmd.Parameters.Add(new SqlParameter("@IsLogin", isLogin));

            var value = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return string.IsNullOrWhiteSpace(value) ? false : Convert.ToBoolean(value);
        }

        public void UpdateCloseUserDeviceSession(string userId, string userUid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateCloseUserDeviceSession";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserId", userId));
            cmd.Parameters.Add(new SqlParameter("@UserUID", userUid));

            DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
        }
    }
}
