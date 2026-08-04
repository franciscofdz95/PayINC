using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.Security
{
    public class PermissionRepository : IPermissionRepository
    {
       
        protected ILogging _Log = new Log();

        public PermissionRepository()
        {

        }

        public PermissionRepository(ILogging log)
        {
            this._Log = log;
        }

        public IEnumerable<Permissions> GetUserPermissions(Guid userUID, Guid PortalUID)
        {
           
            IList<Permissions> UserPermissions = new List<Permissions>(); 
            Permissions permission = null;

            try
            {

                this._Log.InfoFormat("Retrieving Permissions for User {0} and Portal {1}, from the database......", userUID, PortalUID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_SearchUserFormPermissions2", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserUID", userUID);
                    cmd.Parameters.AddWithValue("@PortalUID", PortalUID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            permission = new Permissions()
                            {

                                PermissionUID = new Guid(dr["FormUID"].ToString()),
                                UserUID = new Guid(dr["UserUID"].ToString()),
                                Read = bool.Parse(dr["HasAccess"].ToString()),
                                PermissionID = dr["ID"].ToString(),
                                Description = dr["Description"].ToString()
                            };

                            UserPermissions.Add(permission);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in PermissionRepository.GetUserPermissions while retrieving permissions for user [UserUID={0}] and portal [PortalUID={1}]: {2}", userUID, PortalUID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve permissions for user [UserUID={0}] and portal [PortalUID={1}]: {2}", userUID, PortalUID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {3} was thrown in PermissionRepository.GetUserPermissions while retrieving permissions for user [UserUID={0}] and portal [PortalUID={1}]: {2}", userUID, PortalUID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve permissions for user [UserUID={0}] and portal [PortalUID={1}]: {2}", userUID, PortalUID));
            }

            return UserPermissions;
        }

        public IPermission GetPermission(Guid permissionUID)
        {
            throw new NotImplementedException();
        }

        public void SavePermission(IPermission permission)
        {
            throw new NotImplementedException();
        }


        public IEnumerable<Permissions> GetFormPermissions(Guid groupUID, Guid portalUID)
        {

            IList<Permissions> UserPermissions = new List<Permissions>();
            Permissions permission = null;

            try
            {

                this._Log.InfoFormat("Retrieving Permissions for Group {0} and Portal {1}, from the database......", groupUID, portalUID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_SearchFormPermissions", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RoleUID", groupUID);
                    cmd.Parameters.AddWithValue("@PortalUID", portalUID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            permission = new Permissions()
                            {

                                PermissionUID = new Guid(dr["FormUID"].ToString()),
                                Read = bool.Parse(dr["HasAccess"].ToString()),
                                PermissionID = dr["ID"].ToString(),
                                Description = dr["Description"].ToString()
                            };

                            UserPermissions.Add(permission);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in PermissionRepository.GetFormPermissions while retrieving permissions for group [GroupUID={0}] and portal [PortalUID={1}]: {2}", groupUID, portalUID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve permissions for group [GroupUID={0}] and portal [PortalUID={1}]: {2}", groupUID, portalUID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {3} was thrown in PermissionRepository.GetFormPermissions while retrieving permissions for group [GroupUID={0}] and portal [PortalUID={1}]: {2}", groupUID, portalUID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve permissions for group [GroupUID={0}] and portal [PortalUID={1}]: {2}", groupUID, portalUID));
            }

            return UserPermissions;
        }

    }
}
