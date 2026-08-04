using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Questions;
using Meritus.Common;
using Meritus.GroupFields;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Questions
{
    public class QuestionRepository : AppFieldRepository, IQuestionRepository
    {

        public QuestionRepository()
        {

        }

        public QuestionRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveQuestion(AppQuestion Question)
        {
            try
            {
                this._Log.InfoFormat("Saving App Question [AppID={0}]......", Question.ApplicationID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertAppGroupField", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", Question.ApplicationID);
                    cmd.Parameters.AddWithValue("@TemplateGroupField", Question.GetQuestionsTable());
                    cmd.Parameters.AddWithValue("@UserModified", Question.ApplicationID);

                    //execute insert
                    cmd.ExecuteNonQuery();

                    this._Log.InfoFormat("Application Question [AppID={0}] saved.", Question.ApplicationID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in QuestionRepository.QuestionRepository while saving Application Question {0}: {1}", Question.ApplicationID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionException(string.Format("Failed to save Application Question [ID={0}].", Question.ApplicationID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in QuestionRepository.QuestionRepository while saving Application Question [AppID={0}]: {1}", Question.ApplicationID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionException(string.Format("Failed to save Application Question [AppID={0}].", Question.ApplicationID));
            }
        }

        public AppQuestion GetQuestion(Application app)
        {
            AppQuestion question = null;

            try
            {
                this._Log.InfoFormat("Retrieving Application Question [AppID={0}] from the database......", app.ApplicationID);

                Dictionary<string, AppField> diGF = this.GetAppFields(eGroups.QuestionSettings, app.BankApplication)
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

                question = new AppQuestion(diGF, this._Log);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectAppGroupFieldQuestion", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", app.ApplicationID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Application Question [AppID={0}]......", app.ApplicationID);

                            FillQuestion(rdr, question);

                            this._Log.InfoFormat("Application Question [AppID={0}] retrieved.", app.ApplicationID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Application Question [AppID={0}] does not exist.", app.ApplicationID);
                        }

                        rdr.Close();
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in QuestionRepository.GetQuestion while retrieving Application Question {0}: {1}", app.ApplicationID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionException(string.Format("Failed to retrieve Application Question [AppID={0}] from database.", app.ApplicationID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in QuestionRepository.GetQuestion while retrieving Application Question {0}: {1}", app.ApplicationID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionException(string.Format("Failed to retrieve Application Question [AppID={0}].", app.ApplicationID));
            }

            return question;
        }

        public AppQuestion GetBankAppQuestion(BankApplication bankApp)
        {
            AppQuestion question = null;

            try
            {
                this._Log.InfoFormat("Retrieving Bank App Question [{0}] from the database......", bankApp);

                Dictionary<string, AppField> diGF = this.GetAppFields(eGroups.QuestionSettings, bankApp)
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

                question = new AppQuestion(diGF);
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in QuestionRepository.GetBankAppQuestion while retrieving Bank App Question {0}: {1}", bankApp, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionException(string.Format("Failed to retrieve Bank App Question [{0}] from database.", bankApp));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in QuestionRepository.GetBankAppQuestion while retrieving Bank App Question {0}: {1}", bankApp, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new QuestionException(string.Format("Failed to retrieve Bank App Question [{0}].", bankApp));
            }

            return question;
        }

        private void FillQuestion(SqlDataReader rdr, AppQuestion question)
        {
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
            question.ApplicationID = Validation.if_i(rdr["AppID"], 0);
            question.StoreFront.Value = Validation.if_s(rdr["StoreFront"], "0");
            question.Internet.Value = Validation.if_s(rdr["Internet"], "0");
            question.MailOrder.Value = Validation.if_s(rdr["MailOrder"], "0");
            question.TeleOrder.Value = Validation.if_s(rdr["TeleOrder"], "0");
            question.Swiped.Value = Validation.if_s(rdr["Swiped"], "0");
            question.ManualEntry.Value = Validation.if_s(rdr["ManualEntry"], "0");
            question.IRSReporting.Value = Validation.if_s(rdr["IRSReporting"]);

        }

    }
}