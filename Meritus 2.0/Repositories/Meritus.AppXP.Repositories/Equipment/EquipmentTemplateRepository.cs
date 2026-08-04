using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.GroupFields;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Equipment
{
    public class EquipmentTemplateRepository : AppFieldRepository, IEquipmentTemplateRepository
    {

        protected ILogging _Log = new Log();

        public EquipmentTemplateRepository()
        {

        }

        public EquipmentTemplateRepository(ILogging log)
        {
            this._Log = log;
        }


        public void SaveEquipmentTemplate(EquipmentTemplate template)
        {
            try
            {
                this._Log.InfoFormat("Saving Equipment Template '{0}'......", template.TemplateName);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertEquipmentTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", template.SalesPartnerID);
                    cmd.Parameters.AddWithValue("@TemplateEquipments", template.GetEquipmentsTable());
                    cmd.Parameters.AddWithValue("@EquipmentTemplateName", template.TemplateName);
                    cmd.Parameters.AddWithValue("@UserModified", template.UserModified);

                    if (template.EquipmentTemplateID == 0)
                    {
                        //insert Equipment template
                        this._Log.InfoFormat("Inserting Equipment Template '{0}'......", template.TemplateName);

                        //execute insert and assign Equipment template id
                        

                        template.EquipmentTemplateID = int.Parse(cmd.ExecuteScalar().ToString());

                        this._Log.InfoFormat("Equipment Template '{0}' added and assigned [ID={1}].", template.TemplateName, template.EquipmentTemplateID);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EquipmentTemplateID", template.EquipmentTemplateID);

                        //update Equipment template
                        this._Log.InfoFormat("Updating Equipment Template '{0}' [ID={1}]......", template.TemplateName, template.EquipmentTemplateID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("Equipment Template '{0}' [ID={1}] updated.", template.TemplateName, template.EquipmentTemplateID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in EquipmentTemplateRepository.SaveEquipmentTemplate while saving Equipment Template {0}: {1}", template.EquipmentTemplateID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentTemplateException(string.Format("Failed to save Equipment template '{0}' [ID={1}].", template.TemplateName, template.EquipmentTemplateID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in EquipmentTemplateRepository.SaveEquipmentTemplate while saving Equipment Template {0}: {1}", template.EquipmentTemplateID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentTemplateException(string.Format("Failed to save Equipment template '{0}' [ID={1}].", template.TemplateName, template.EquipmentTemplateID));
            }
        }

        public EquipmentTemplate GetEquipmentTemplate(int SalesPartnerID, int EquipmentTemplateID)
        {
            EquipmentTemplate template = null;

            try
            {
                this._Log.InfoFormat("Retrieving Equipment Template [ID={0}] from the database......", EquipmentTemplateID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchEquipmentTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", SalesPartnerID);
                    cmd.Parameters.AddWithValue("@EquipmentTemplateID", EquipmentTemplateID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Equipment Template [ID={0}]......", EquipmentTemplateID);

                            template = this.FillEquipmentTemplate(rdr);

                            this._Log.InfoFormat("Equipment Template [ID={0}] retrieved.", EquipmentTemplateID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Equipment Template [ID={0}] does not exist.", EquipmentTemplateID);
                            
                            template = new EquipmentTemplate();
                        }

                        rdr.Close();
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in EquipmentTemplateRepository.GetEquipmentTemplate while retrieving Equipment Template {0}: {1}", EquipmentTemplateID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentTemplateException(string.Format("Failed to retrieve Equipment template [ID={0}] from database.", EquipmentTemplateID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in EquipmentTemplateRepository.GetEquipmentTemplate while retrieving Equipment Template {0}: {1}", EquipmentTemplateID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentTemplateException(string.Format("Failed to retrieve Equipment template [ID={0}].", EquipmentTemplateID));
            }


            return template;
        }

        public IEnumerable<EquipmentTemplate> GetEquipmentTemplates(int salesPartnerID)
        {
            List<EquipmentTemplate> templates = new List<EquipmentTemplate>();

            try
            {
                this._Log.InfoFormat("Retrieving Equipment Templates for Sales Partner [ID={0}] from the database......", salesPartnerID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchEquipmentTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", salesPartnerID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            EquipmentTemplate template = this.FillEquipmentTemplate(rdr);

                            this._Log.DebugFormat("Equipment Template '{0}' [ID={1}] loaded for Sales Partner [ID={2}].", template.TemplateName, template.EquipmentTemplateID, salesPartnerID);

                            templates.Add(template);
                        }

                    }

                    this._Log.InfoFormat("{0} Equipment Templates retrieved Sales Partner [ID={0}].", templates.Count, salesPartnerID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in EquipmentTemplateRepository.GetEquipmentTemplates while retrieving Equipment Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentTemplateException(string.Format("Failed to retrieve Equipment templates for Sales Partner [ID={0}].", salesPartnerID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in EquipmentTemplateRepository.GetEquipmentTemplates while retrieving Equipment Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentTemplateException(string.Format("Failed to retrieve Equipment templates for Sales Partner [ID={0}].", salesPartnerID));
            }

            return templates;
        }


        private EquipmentTemplate FillEquipmentTemplate(SqlDataReader rdr)
        {
            BankApplication bankApp = (BankApplication)int.Parse(rdr["FileID"].ToString());

            Dictionary<string, AppField> diGF = GetAppFields(eGroups.Equipment, bankApp)
                .GroupBy(g => g.FieldPropertyName)
                .ToDictionary(p => p.Key, p => p.First());

            EquipmentTemplate appTemplate = new EquipmentTemplate(diGF);
           
            appTemplate.WhoWillProvideTheEquipment.Value = Validation.if_s(rdr["WhoWillProvideTheEquipment"]);
            appTemplate.WhatTypeOfEquipment.Value = Validation.if_s(rdr["WhatTypeOfEquipment"]);
            appTemplate.TerminalMode.Value = Validation.if_s(rdr["TerminalMode"]);
            appTemplate.TerminalConnection.Value = Validation.if_s(rdr["TerminalConnection"]);
            appTemplate.PinDebit.Value = Validation.if_s(rdr["PinDebit"]);
            appTemplate.IsPinPadNeeded.Value = Validation.if_s(rdr["IsPinPadNeeded"]);
            appTemplate.IsWirelessTerminalRequired.Value = Validation.if_s(rdr["IsWirelessTerminalRequired"]);
            appTemplate.SerialNumber.Value = Validation.if_s(rdr["SerialNumber"]);
            appTemplate.SimCard.Value = Validation.if_s(rdr["SimCard"]);
            appTemplate.IsCheckServiceRequired.Value = Validation.if_s(rdr["IsCheckServiceRequired"]);
            appTemplate.IsThereExistingVendor.Value = Validation.if_s(rdr["IsThereExistingVendor"]);
            appTemplate.VendorName.Value = Validation.if_s(rdr["VendorName"]);
            appTemplate.IsCheckReaderRequired.Value = Validation.if_s(rdr["IsCheckReaderRequired"]);
            appTemplate.IsPetroleumTransRequired.Value = Validation.if_s(rdr["IsPetroleumTransRequired"]);
            appTemplate.IsWrightExpressAccepted.Value = Validation.if_s(rdr["IsWrightExpressAccepted"]);
            appTemplate.WEXEntitlementNumber.Value = Validation.if_s(rdr["WEXEntitlementNumber"]);
            appTemplate.IsVoyagerAccepted.Value = Validation.if_s(rdr["IsVoyagerAccepted"]);
            appTemplate.VoyagerEntitlementNumber.Value = Validation.if_s(rdr["VoyagerEntitlementNumber"]);
            appTemplate.IsEBTTransRequired.Value = Validation.if_s(rdr["IsEBTTransRequired"]);
            appTemplate.IsFoodStampNeeded.Value = Validation.if_s(rdr["IsFoodStampNeeded"]);
            appTemplate.FCSEntitlementNumber.Value = Validation.if_s(rdr["FCSEntitlementNumber"]);
            appTemplate.IsMerchantClubSetupRequired.Value = Validation.if_s(rdr["IsMerchantClubSetupRequired"]);
            appTemplate.GatewayProviderID.Value = Validation.if_s(rdr["GatewayProviderID"]);
            appTemplate.SoftwareVendor.Value = Validation.if_s(rdr["SoftwareVendor"]);
            appTemplate.EquipmentBillPartyID.Value = Validation.if_s(rdr["EquipmentBillPartyID"]);
            appTemplate.CompletionDeploymentContact.Value = Validation.if_s(rdr["CompletionDeploymentContact"]);
            appTemplate.SpecialRequest.Value = Validation.if_s(rdr["SpecialRequest"]);
            appTemplate.TemplateName = Validation.if_s(rdr["EquipmentTemplateName"]);
            appTemplate.EquipmentTemplateID = Validation.if_i(rdr["EquipmentTemplateID"], 0);
            appTemplate.BankApplication = bankApp;
            appTemplate.SalesPartnerID = Validation.if_i(rdr["PartnerID"], 0);

            return appTemplate;
        }

        
    }
}
