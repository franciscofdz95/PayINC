using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.GroupFields
{
    public class GroupFieldRepository : IGroupFieldRepository
    {

        protected ILogging _Log = new Log();

        public IEnumerable<IGroupField> GetGroupFields(Hashtable prms)
        {
            List<IGroupField> li = null;

            int GroupID = 0;

            if (prms != null && prms.ContainsKey("@GroupID"))
            {
                GroupID = Validation.if_i(prms["@GroupID"], 0);
            }

            try
            {
                this._Log.InfoFormat("Retrieving GroupFields with [GroupID={0}]  from the database......", GroupID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_SelectGroupField", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    DataLayer.AppendParameters(cmd, prms);

                    li = new List<IGroupField>();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            GroupField gf = FillGroupField(rdr);
                            li.Add(gf);
                        }
                    }

                    List<IGroupFieldAnswer> liAnswers = this.GetGroupFieldAnswers((eGroups)GroupID).ToList();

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
                this._Log.ErrorFormat("A SqlException was thrown in GroupFieldRepository.GetGroupFields while retrieving GroupID {0}: {2}", GroupID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve GroupField [GroupID={0}] from database.", GroupID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {0} was thrown in GroupFieldRepository.GetGroupFields while retrieving GroupField {1}: {2}", ex.GetType().Name, GroupID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve GroupField [GroupID={0}].", GroupID));
            }


            return li;
        }

        public IEnumerable<IGroupFieldAnswer> GetGroupFieldAnswers(eGroups GroupID)
        {
            List<IGroupFieldAnswer> li = null;

            try
            {
                this._Log.InfoFormat("Retrieving GroupFields with [GroupID={0}]  from the database......", GroupID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_SelectGroupFieldAnswer", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (GroupID > 0)
                    {
                        cmd.Parameters.AddWithValue("@GroupID", GroupID);
                    }

                    li = new List<IGroupFieldAnswer>();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            GroupFieldAnswer gfa = FillGroupFieldAnswer(rdr);
                            li.Add(gfa);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in GroupFieldRepository.GetGroupFields while retrieving GroupID {0}: {2}", GroupID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve GroupField [GroupID={0}] from database.", GroupID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {0} was thrown in GroupFieldRepository.GetGroupFields while retrieving GroupField {1}: {2}", ex.GetType().Name, GroupID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new ApplicationException(string.Format("Failed to retrieve GroupField [GroupID={0}].", GroupID));
            }


            return li;

        }

        public GroupField FillGroupField(SqlDataReader rdr)
        {
            GroupField gf = new GroupField()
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
            };

            return gf;
        }

        public GroupFieldAnswer FillGroupFieldAnswer(SqlDataReader rdr)
        {
            GroupFieldAnswer gfa = new GroupFieldAnswer()
            {
                GroupFieldID = Validation.if_i(rdr["GroupFieldID"], 0),
                AnswerID = Validation.if_s(rdr["AnswerID"], "0"),
                AnswerValue = Validation.if_s(rdr["AnswerValue"]),
            };

            return gfa;
        }

    }
}
