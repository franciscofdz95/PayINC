using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;
using Meritus.GroupFields;

namespace Meritus.AppXP.Apps
{
    public class AppFieldRepository : GroupFieldRepository
    {
        public AppFieldRepository()
        {

        }

        public AppFieldRepository(ILogging log)
        {
            this._Log = log;
        }

        /// <summary>
        /// TO DO: WE NEED TO FIIGURE OUT HOW TO CACHE THIS METHOD BECAUSE IT GETS CALLED 
        /// A LOT AND CAN POTENTIALLY BE A BOTTLE NECK
        /// </summary>
        /// <param name="group"></param>
        /// <param name="bankApp"></param>
        /// <returns></returns>
        public IEnumerable<AppField> GetAppFields(eGroups group, BankApplication bankApp)
        {
            List<AppField> li = null;

            int groupID = group.GetHashCode();

            try
            {
                this._Log.InfoFormat("Retrieving GroupFields with [GroupID={0}]  from the database......", groupID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectGroupField", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@GroupID", groupID);
                    cmd.Parameters.AddWithValue("@FileID", bankApp.GetHashCode());

                    li = new List<AppField>();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            AppField gf = FillAppField(rdr);
                            li.Add(gf);
                        }
                    }

                    List<IGroupFieldAnswer> liAnswers = this.GetGroupFieldAnswers(group).ToList();

                    foreach (IGroupField gf in li)
                    {
                        gf.Answers = liAnswers.FindAll(a => a.GroupFieldID == gf.GroupFieldID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppFieldRepository.GetAppFields while retrieving GroupID {0}: {2}", groupID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve AppField [GroupID={0}] from database.", groupID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {0} was thrown in AppFieldRepository.GetAppFields while retrieving GroupField {1}: {2}", ex.GetType().Name, groupID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve AppField [GroupID={0}].", groupID));
            }


            return li;
        }


        protected AppField FillAppField(SqlDataReader rdr)
        {
            AppField gf = new AppField()
            {
                GroupID = Validation.if_i(rdr["GroupID"], 0),
                GroupName = Validation.if_s(rdr["GroupName"]),
                PortalID = Validation.if_i(rdr["PortalID"], 0),
                GroupFieldCategoryID = Validation.if_i(rdr["GroupFieldCategoryID"], 0),
                Category = Validation.if_s(rdr["Category"]),
                GroupFieldID = Validation.if_i(rdr["GroupFieldID"], 0),
                FieldPropertyName = Validation.if_s(rdr["FieldPropertyName"]),
                FieldName = Validation.if_s(rdr["FieldName"]),
                DataTypeID = Validation.if_i(rdr["DataTypeID"], 0),
                DataType = Validation.if_s(rdr["DataType"]),
                MaxLengthAllowed = Validation.if_i(rdr["MaxLengthAllowed"], 0),
                SortOrder = Validation.if_i(rdr["SortOrder"], 0),
                GroupFieldMappingID = Validation.if_i(rdr["GroupFieldMappingID"], 0),
                ParentGroupFieldID = Validation.if_i(rdr["ParentGroupFieldID"], 0),
                ParentGroupFieldAnswerID = Validation.if_s(rdr["ParentGroupFieldAnswerID"], "0"),
                AppVisibility = Validation.if_b(rdr["IsBankGroupField"], false),
            };

            return gf;
        }
    }
}
