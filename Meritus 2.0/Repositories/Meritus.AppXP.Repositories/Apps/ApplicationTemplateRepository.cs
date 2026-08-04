using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class ApplicationTemplateRepository : IApplicationTemplateRepository
    {
        
        protected ILogging _Log = new Log();

        public ApplicationTemplateRepository()
        {

        }

        public ApplicationTemplateRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveAppTemplate(ApplicationTemplate template)
        {
            try
            {
                this._Log.InfoFormat("Saving App Template '{0}'......", template.TemplateName);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", template.SalesPartnerID);
                    cmd.Parameters.AddWithValue("@FileID", (int)template.BankApplication);
                    cmd.Parameters.AddWithValue("@appTemplateID", template.ApplicationTemplateID);
                    cmd.Parameters.AddWithValue("@FeeTemplateID", template.Fee.FeeTemplateID);
                    cmd.Parameters.AddWithValue("@EquipmentTemplateID", template.Equipment.EquipmentTemplateID);
                    cmd.Parameters.AddWithValue("@TestMode", template.TestMode);
                    //cmd.Parameters.AddWithValue("@QuestionTemplateID", template.QuestionTemplate.QuestionTemplateID); needs to be added to the classes
                                        
                    if (template.ApplicationTemplateID <= 0)
                    {
                        //insert app template
                        this._Log.InfoFormat("Inserting a new App Template '{0}'......", template.TemplateName);

                        cmd.CommandText = "sp_AXP_InsertAppTemplate";

                        SqlParameter prm = new SqlParameter("@ApplicationTemplateID", -1);
                        prm.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(prm);

                        //execute insert
                        cmd.ExecuteNonQuery();

                        //output and assign app template id
                        template.ApplicationTemplateID = int.Parse(cmd.Parameters["@ApplicationTemplateID"].Value.ToString());

                        this._Log.InfoFormat("App Template '{0}' added and assigned [ID={1}].", template.TemplateName, template.ApplicationTemplateID);
                    }
                    else
                    {
                        //update app template
                        this._Log.InfoFormat("Updating App Template '{0}' [ID={1}]......", template.TemplateName, template.ApplicationTemplateID);

                        cmd.CommandText = "sp_AXP_UpdateAppTemplate";
                        cmd.Parameters.AddWithValue("@ApplicationTemplateID", template.ApplicationTemplateID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("App Template '{0}' [ID={1}] updated.", template.TemplateName, template.ApplicationTemplateID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in ApplicationTemplateRepository.SaveAppTemplate while saving App Template {0}: {1}", template.ApplicationTemplateID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppTemplateException(string.Format("Failed to save app template '{0}' [ID={1}].", template.TemplateName, template.ApplicationTemplateID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in ApplicationTemplateRepository.SaveAppTemplate while saving app Template {0}: {1}", template.ApplicationTemplateID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppTemplateException(string.Format("Failed to save app template '{0}' [ID={1}].", template.TemplateName, template.ApplicationTemplateID));
            }
        }

        public ApplicationTemplate GetAppTemplate(int appTemplateID)
        {
            ApplicationTemplate template = null;

            try
            {
                this._Log.InfoFormat("Retrieving App Template [ID={0}] from the database......", appTemplateID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectAppTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppTemplateID", appTemplateID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading App Template [ID={0}]......", appTemplateID);

                            template = new ApplicationTemplate()
                            {
                                ApplicationTemplateID = int.Parse(rdr["AppTemplateID"].ToString()),
                                FeeTemplateID = int.Parse(rdr["FeeTemplateID"].ToString()),
                                EquipmentTemplateID = int.Parse(rdr["EquipmentTemplateID"].ToString()),
                                QuestionTemplateID = int.Parse(rdr["QuestionTemplateID"].ToString()),
                                TemplateName = rdr["AppTemplateName"].ToString(),
                                SalesPartnerID = int.Parse(rdr["PartnerID"].ToString()),
                                BankApplication = (BankApplication)rdr["FileID"],
                                TestMode = Validation.if_b(rdr["TestMode"].ToString(),false)
                            };

                            this._Log.InfoFormat("App Template [ID={0}] retrieved.", appTemplateID);
                        }
                        else
                        {
                            this._Log.WarnFormat("App Template [ID={0}] does not exist.", appTemplateID);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in ApplicationTemplateRepository.GetAppTemplate while retrieving App Template {0}: {1}", appTemplateID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppTemplateException(string.Format("Failed to retrieve app template [ID={0}] from database.", appTemplateID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in ApplicationTemplateRepository.GetAppTemplate while retrieving App Template {0}: {1}", appTemplateID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppTemplateException(string.Format("Failed to retrieve app template [ID={0}].", appTemplateID));
            }


            return template;
        }

        public IEnumerable<ApplicationTemplate> GetAppTemplates(int salesPartnerID)
        {
            List<ApplicationTemplate> templates = new List<ApplicationTemplate>();

            try
            {
                this._Log.InfoFormat("Retrieving App Templates for Sales Partner [ID={0}] from the database......", salesPartnerID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchAppTemplates", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", salesPartnerID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            ApplicationTemplate template = new ApplicationTemplate()
                            {
                                ApplicationTemplateID = int.Parse(rdr["ApplicationTemplateID"].ToString()),
                                TemplateName = rdr["TemplateName"].ToString(),
                                SalesPartnerID = int.Parse(rdr["SalesPartnerID"].ToString()),
                                BankApplication = (BankApplication)rdr["FileID"],
                                TestMode = Validation.if_b(rdr["TestMode"].ToString(), false)
                            };

                            this._Log.DebugFormat("App Template '{0}' [ID={1}] loaded for Sales Partner [ID={2}].", template.TemplateName, template.ApplicationTemplateID, salesPartnerID);

                            templates.Add(template);
                        }
                        
                    }

                    this._Log.InfoFormat("{0} App Templates retrieved Sales Partner [ID={0}].", templates.Count, salesPartnerID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in ApplicationTemplateRepository.GetAppTemplates while retrieving App Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppTemplateException(string.Format("Failed to retrieve app templates for Sales Partner [ID={0}].", salesPartnerID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in ApplicationTemplateRepository.GetAppTemplates while retrieving App Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppTemplateException(string.Format("Failed to retrieve app templates for Sales Partner [ID={0}].", salesPartnerID));
            }

            return templates;
        }

    }
}
