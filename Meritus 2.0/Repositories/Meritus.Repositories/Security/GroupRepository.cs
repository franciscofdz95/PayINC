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
    public class GroupRepository : IGroupRepository
    {
        
        protected ILogging _Log = new Log();

        public GroupRepository()
        {

        }

        public GroupRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveGroup(IGroup group)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IGroup> GetAllGroups()
        {

            List<IGroup> groupsList = new List<IGroup>();

            try
            {
                this._Log.InfoFormat("Retrieving Roles from the database......");

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_SearchRoles", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            IGroup group = new Group()
                            {
                                GroupUID = new Guid(rdr["GroupUID"].ToString()),
                                GroupID = rdr["TemplateName"].ToString(),
                                GroupName = rdr["SalesPartnerID"].ToString(),
                                Description = rdr["BankID"].ToString(),
                                Enabled = bool.Parse(rdr["BankID"].ToString())
                            };

                            this._Log.DebugFormat("Load all the groups.");

                            groupsList.Add(group);
                        }
                        
                    }

                    this._Log.InfoFormat("All the groups are retrieved.");

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in GroupRepository.GetAllGroups while retrieving all the groups: {0}", ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the groups"));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {1} was thrown in GroupRepository.GetAllGroups while retrieving all the groups: {0}", ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new SecurityException(string.Format("Failed to retrieve the groups"));
            }

            return groupsList;
        }
  
        public IGroup GetGroup(Guid groupUID)
        {
            throw new NotImplementedException();
        }


    }
}
