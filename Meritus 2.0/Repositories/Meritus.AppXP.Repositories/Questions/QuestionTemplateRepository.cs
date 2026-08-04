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

namespace Meritus.AppXP.Questions
{
    public class QuestionTemplateRepository : AppFieldRepository, IQuestionTemplateRepository
    {

        protected ILogging _Log = new Log();

        public QuestionTemplateRepository()
        {

        }

        public QuestionTemplateRepository(ILogging log)
        {
            this._Log = log;
        }


        public void SaveQuestionTemplate(QuestionTemplate template)
        {
            try
            {
                this._Log.InfoFormat("Saving Question Template '{0}'......", template.TemplateName);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertQuestionTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", template.SalesPartnerID);
                    cmd.Parameters.AddWithValue("@TemplateQuestions", template.GetQuestionsTable());
                    cmd.Parameters.AddWithValue("@QuestionTemplateName", template.TemplateName);
                    cmd.Parameters.AddWithValue("@UserModified", template.UserModified);

                    if (template.QuestionTemplateID == 0)
                    {
                        //insert Question template
                        this._Log.InfoFormat("Inserting Question Template '{0}'......", template.TemplateName);

                        //execute insert and assign Question template id


                        template.QuestionTemplateID = int.Parse(cmd.ExecuteScalar().ToString());

                        this._Log.InfoFormat("Question Template '{0}' added and assigned [ID={1}].", template.TemplateName, template.QuestionTemplateID);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QuestionTemplateID", template.QuestionTemplateID);

                        //update Question template
                        this._Log.InfoFormat("Updating Question Template '{0}' [ID={1}]......", template.TemplateName, template.QuestionTemplateID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("Question Template '{0}' [ID={1}] updated.", template.TemplateName, template.QuestionTemplateID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in QuestionTemplateRepository.SaveQuestionTemplate while saving Question Template {0}: {1}", template.QuestionTemplateID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionTemplateException(string.Format("Failed to save Question template '{0}' [ID={1}].", template.TemplateName, template.QuestionTemplateID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in QuestionTemplateRepository.SaveQuestionTemplate while saving Question Template {0}: {1}", template.QuestionTemplateID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionTemplateException(string.Format("Failed to save Question template '{0}' [ID={1}].", template.TemplateName, template.QuestionTemplateID));
            }
        }


        public QuestionTemplate GetQuestionTemplate(int SalesPartnerID, int QuestionTemplateID)
        {
            QuestionTemplate template = null;

            try
            {
                this._Log.InfoFormat("Retrieving Question Template [ID={0}] from the database......", QuestionTemplateID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchQuestionTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", SalesPartnerID);
                    cmd.Parameters.AddWithValue("@QuestionTemplateID", QuestionTemplateID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Question Template [ID={0}]......", QuestionTemplateID);

                            template = this.FillQuestionTemplate(rdr);

                            this._Log.InfoFormat("Question Template [ID={0}] retrieved.", QuestionTemplateID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Question Template [ID={0}] does not exist.", QuestionTemplateID);
                        }

                        rdr.Close();
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in QuestionTemplateRepository.GetQuestionTemplate while retrieving Question Template {0}: {1}", QuestionTemplateID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionTemplateException(string.Format("Failed to retrieve Question template [ID={0}] from database.", QuestionTemplateID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in QuestionTemplateRepository.GetQuestionTemplate while retrieving Question Template {0}: {1}", QuestionTemplateID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionTemplateException(string.Format("Failed to retrieve Question template [ID={0}].", QuestionTemplateID));
            }


            return template;
        }

        public IEnumerable<QuestionTemplate> GetQuestionTemplates(int salesPartnerID)
        {
            List<QuestionTemplate> templates = new List<QuestionTemplate>();

            try
            {
                this._Log.InfoFormat("Retrieving Question Templates for Sales Partner [ID={0}] from the database......", salesPartnerID);

                Dictionary<string, IGroupField> diGF = this.GetGroupFields(new Hashtable() { { "@GroupID", (int)eGroups.QuestionSettings } })
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchQuestionTemplate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", salesPartnerID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            QuestionTemplate template = this.FillQuestionTemplate(rdr);

                            this._Log.DebugFormat("Question Template '{0}' [ID={1}] loaded for Sales Partner [ID={2}].", template.TemplateName, template.QuestionTemplateID, salesPartnerID);

                            templates.Add(template);
                        }

                    }

                    this._Log.InfoFormat("{0} Question Templates retrieved Sales Partner [ID={0}].", templates.Count, salesPartnerID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in QuestionTemplateRepository.GetQuestionTemplates while retrieving Question Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionTemplateException(string.Format("Failed to retrieve Question templates for Sales Partner [ID={0}].", salesPartnerID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in QuestionTemplateRepository.GetQuestionTemplates while retrieving Question Templates for Sales Partner [ID={0}]: {1}", salesPartnerID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionTemplateException(string.Format("Failed to retrieve Question templates for Sales Partner [ID={0}].", salesPartnerID));
            }

            return templates;
        }


        private QuestionTemplate FillQuestionTemplate(SqlDataReader rdr)
        {
            BankApplication bankApp = (BankApplication)int.Parse(rdr["FileID"].ToString());

            Dictionary<string, AppField> diGF = this.GetAppFields(eGroups.QuestionSettings, bankApp)
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

            QuestionTemplate question = new QuestionTemplate(diGF);

            question.ProductsServices.Value = Validation.if_s(rdr["ProductsServices"]);
            question.BusinessLocation.Value = Validation.if_s(rdr["BusinessLocation"]);
            question.BuildingSize.Value = Validation.if_s(rdr["BuildingSize"]);
            question.Zone.Value = Validation.if_s(rdr["Zone"]);
            question.AverageMonthlyVolume.Value = Validation.if_s(rdr["AverageMonthlyVolume"]);
            question.AverageTicketPerTransaction.Value = Validation.if_s(rdr["AverageTicketPerTransaction"]);
            question.HighestTicketAmount.Value = Validation.if_s(rdr["HighestTicketAmount"]);
            question.VendorName.Value = Validation.if_s(rdr["VendorName"]);
            question.PhoneNumber.Value = Validation.if_s(rdr["PhoneNumber"]);
            question.SalesMethod.Value = Validation.if_s(rdr["SalesMethod"]);
            question.ReturnPolicy.Value = Validation.if_s(rdr["ReturnPolicy"]);
            question.ProcessAMEX.Value = Validation.if_s(rdr["ProcessAMEX"]);
            question.NetworkTransactions.Value = Validation.if_s(rdr["NetworkTransactions"]);
            question.Website.Value = Validation.if_s(rdr["Website"]);
            question.AmexStatement.Value = Validation.if_s(rdr["AmexStatement"]);
            question.ProcessMethod.Value = Validation.if_s(rdr["ProcessMethod"]);
            question.AMEXMID.Value = Validation.if_s(rdr["AMEXMID"]);
            question.BusinessWebsite.Value = Validation.if_s(rdr["BusinessWebsite"]);
            question.ProductSold.Value = Validation.if_s(rdr["ProductSold"]);
            question.ThirdPartySystem.Value = Validation.if_s(rdr["ThirdPartySystem"]);
            question.SystemSoftwareName.Value = Validation.if_s(rdr["SystemSoftwareName"]);
            question.DeliveryTime.Value = Validation.if_s(rdr["DeliveryTime"]);
            question.InternationalSales.Value = Validation.if_s(rdr["InternationalSales"]);
            question.ProductServicesOwner.Value = Validation.if_s(rdr["ProductServicesOwner"]);
            question.ConsumersRequired.Value = Validation.if_s(rdr["ConsumersRequired"]);
            question.FulfillmentHouseRequired.Value = Validation.if_s(rdr["FulfillmentHouseRequired"]);
            question.ThirdPartyVendor.Value = Validation.if_s(rdr["ThirdPartyVendor"]);
            question.AdvertiseProductServices.Value = Validation.if_s(rdr["AdvertiseProductServices"]);
            question.WarrantyGuaranty.Value = Validation.if_s(rdr["WarrantyGuaranty"]);
            question.SeasonalBusiness.Value = Validation.if_s(rdr["SeasonalBusiness"]);
            question.SeasonalMonths.Value = Validation.if_s(rdr["SeasonalMonths"]);
            question.ConsumersDeposit.Value = Validation.if_s(rdr["ConsumersDeposit"]);
            question.FulfilmentHouseName.Value = Validation.if_s(rdr["FulfilmentHouseName"]);
            question.Vendors.Value = Validation.if_s(rdr["Vendors"]);
            question.IRSReporting.Value = Validation.if_s(rdr["IRSReporting"]);

            question.ProductsServices.Display = Validation.if_b(rdr["ProductsServicesDisplay"], false);
            question.BusinessLocation.Display = Validation.if_b(rdr["BusinessLocationDisplay"], false);
            question.BuildingSize.Display = Validation.if_b(rdr["BuildingSizeDisplay"], false);
            question.Zone.Display = Validation.if_b(rdr["ZoneDisplay"], false);
            question.AverageMonthlyVolume.Display = Validation.if_b(rdr["AverageMonthlyVolumeDisplay"], false);
            question.AverageTicketPerTransaction.Display = Validation.if_b(rdr["AverageTicketPerTransactionDisplay"], false);
            question.HighestTicketAmount.Display = Validation.if_b(rdr["HighestTicketAmountDisplay"], false);
            question.VendorName.Display = Validation.if_b(rdr["VendorNameDisplay"], false);
            question.PhoneNumber.Display = Validation.if_b(rdr["PhoneNumberDisplay"], false);
            question.SalesMethod.Display = Validation.if_b(rdr["SalesMethodDisplay"], false);
            question.ReturnPolicy.Display = Validation.if_b(rdr["ReturnPolicyDisplay"], false);
            question.ProcessAMEX.Display = Validation.if_b(rdr["ProcessAMEXDisplay"], false);
            question.NetworkTransactions.Display = Validation.if_b(rdr["NetworkTransactionsDisplay"], false);
            question.Website.Display = Validation.if_b(rdr["WebsiteDisplay"], false);
            question.AmexStatement.Display = Validation.if_b(rdr["AmexStatementDisplay"], false);
            question.ProcessMethod.Display = Validation.if_b(rdr["ProcessMethodDisplay"], false);
            question.AMEXMID.Display = Validation.if_b(rdr["AMEXMIDDisplay"], false);
            question.BusinessWebsite.Display = Validation.if_b(rdr["BusinessWebsiteDisplay"], false);
            question.ProductSold.Display = Validation.if_b(rdr["ProductSoldDisplay"], false);
            question.ThirdPartySystem.Display = Validation.if_b(rdr["ThirdPartySystemDisplay"], false);
            question.SystemSoftwareName.Display = Validation.if_b(rdr["SystemSoftwareNameDisplay"], false);
            question.DeliveryTime.Display = Validation.if_b(rdr["DeliveryTimeDisplay"], false);
            question.InternationalSales.Display = Validation.if_b(rdr["InternationalSalesDisplay"], false);
            question.ProductServicesOwner.Display = Validation.if_b(rdr["ProductServicesOwnerDisplay"], false);
            question.ConsumersRequired.Display = Validation.if_b(rdr["ConsumersRequiredDisplay"], false);
            question.FulfillmentHouseRequired.Display = Validation.if_b(rdr["FulfillmentHouseRequiredDisplay"], false);
            question.ThirdPartyVendor.Display = Validation.if_b(rdr["ThirdPartyVendorDisplay"], false);
            question.AdvertiseProductServices.Display = Validation.if_b(rdr["AdvertiseProductServicesDisplay"], false);
            question.WarrantyGuaranty.Display = Validation.if_b(rdr["WarrantyGuarantyDisplay"], false);
            question.SeasonalBusiness.Display = Validation.if_b(rdr["SeasonalBusinessDisplay"], false);
            question.SeasonalMonths.Display = Validation.if_b(rdr["SeasonalMonthsDisplay"], false);
            question.ConsumersDeposit.Display = Validation.if_b(rdr["ConsumersDepositDisplay"], false);
            question.FulfilmentHouseName.Display = Validation.if_b(rdr["FulfilmentHouseNameDisplay"], false);
            question.Vendors.Display = Validation.if_b(rdr["VendorsDisplay"], false);
            question.IRSReporting.Display = Validation.if_b(rdr["IRSReportingDisplay"], false);

            question.QuestionTemplateID = Validation.if_i(rdr["QuestionTemplateID"], 0);
            question.TemplateName = Validation.if_s(rdr["QuestionTemplateName"]);
            question.BankApplication = bankApp;
            question.SalesPartnerID = int.Parse(rdr["PartnerID"].ToString());


            return question;
        }


    }
}
