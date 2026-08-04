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
    public class ApplicationRepository : IApplicationRepository
    {

        protected ILogging _Log = new Log();

        public ApplicationRepository()
        {

        }

        public ApplicationRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveApp(Application app)
        {
            try
            {
                this._Log.InfoFormat("Saving Application '{0}'......", app.ApplicationID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", app.ApplicationID);
                    cmd.Parameters.AddWithValue("@FileID", app.BankApplication.GetHashCode());
                    cmd.Parameters.AddWithValue("@AppTemplateID", app.AppTemplateID);
                    cmd.Parameters.AddWithValue("@AccountName", app.AccountName);
                    cmd.Parameters.AddWithValue("@AccountNumber", app.AccountNumber);
                    cmd.Parameters.AddWithValue("@ActivationCode", app.ActivationCode);
                    cmd.Parameters.AddWithValue("@BankAccountType", app.BankAccountType);
                    cmd.Parameters.AddWithValue("@BankAddress", app.BankAddress);
                    cmd.Parameters.AddWithValue("@BankCityStateZip", app.BankCityStateZip);
                    cmd.Parameters.AddWithValue("@BankName", app.BankName);
                    cmd.Parameters.AddWithValue("@BankPhone", app.BankPhone);
                    cmd.Parameters.AddWithValue("@BusinessAddress", app.BusinessAddress);
                    cmd.Parameters.AddWithValue("@BusinessAddress2", app.BusinessAddress2);
                    cmd.Parameters.AddWithValue("@BusinessCity", app.BusinessCity);
                    cmd.Parameters.AddWithValue("@BusinessContact", app.BusinessContact);
                    cmd.Parameters.AddWithValue("@BusinessDBAName", app.BusinessDBAName);
                    cmd.Parameters.AddWithValue("@BusinessDBAPhone", app.BusinessDBAPhone);
                    cmd.Parameters.AddWithValue("@BusinessEmailAddress", app.BusinessEmailAddress);
                    cmd.Parameters.AddWithValue("@BusinessLegalName", app.BusinessLegalName);
                    cmd.Parameters.AddWithValue("@BusinessMailingAddress", app.BusinessMailingAddress);
                    cmd.Parameters.AddWithValue("@BusinessMailingAddress2", app.BusinessMailingAddress2);
                    cmd.Parameters.AddWithValue("@BusinessMailingCity", app.BusinessMailingCity);
                    cmd.Parameters.AddWithValue("@BusinessMailingZip", app.BusinessMailingZip);
                    cmd.Parameters.AddWithValue("@BusinessMailingState", app.BusinessMailingState);
                    cmd.Parameters.AddWithValue("@BusinessOwnershipType", app.OwnershipType.GetHashCode());
                    cmd.Parameters.AddWithValue("@BusinessPhone", app.BusinessPhone);
                    cmd.Parameters.AddWithValue("@BusinessStartDate", app.BusinessStartDate.DBNullDate()); 
                    cmd.Parameters.AddWithValue("@BusinessState", app.BusinessState);
                    cmd.Parameters.AddWithValue("@BusinessTaxID", app.BusinessTaxID);
                    cmd.Parameters.AddWithValue("@BusinessZip", app.BusinessZip);
                    cmd.Parameters.AddWithValue("@CustomerServicePhone", app.CustomerServicePhone);
                    cmd.Parameters.AddWithValue("@Descriptor", app.Descriptor);
                    cmd.Parameters.AddWithValue("@Guarantor", app.Guarantor);
                    cmd.Parameters.AddWithValue("@IPAddress", app.IPAddress);
                    cmd.Parameters.AddWithValue("@IsAgree", app.IsAgree);
                    cmd.Parameters.AddWithValue("@IsGuaranty", app.IsGuaranty);
                    cmd.Parameters.AddWithValue("@LeadID", app.LeadID);
                    cmd.Parameters.AddWithValue("@TestMode", app.TestMode);
                    cmd.Parameters.AddWithValue("@RoutingNumber", app.RoutingNumber);
                    cmd.Parameters.AddWithValue("@LastStep",(ApplicationStep)app.Step);

                    if (app.Fee != null)
                    {
                        cmd.Parameters.AddWithValue("@PricingTypeID", app.Fee.Pricing.GetHashCode());
                        cmd.Parameters.AddWithValue("@IsACH", app.Fee.IncludeACHFees);
                    }

                    cmd.CommandText = "sp_AXP_InsertApp";

                    if (app.ApplicationID <= 0)
                    {
                        //generate pin since we're inserting a new app
                        //HARD CODE PIN FOR TESTING PURPOSES
                        app.Pin = "1234";//Generator.GetPIN(4);

                        cmd.Parameters.AddWithValue("@Pin", app.GetPin());
                        cmd.Parameters.AddWithValue("@PinAttempt", app.PinAttempts);

                        //insert application
                        this._Log.InfoFormat("Inserting a new Application......");

                        //output and assign app id
                        app.ApplicationID = int.Parse(cmd.ExecuteScalar().ToString());

                        app.Fee.ApplicationID = app.ApplicationID;
                        app.Equipment.ApplicationID = app.ApplicationID;
                        app.Question.ApplicationID = app.ApplicationID;

                        this._Log.InfoFormat("Application added and assigned [ID={0}].", app.ApplicationID);
                    }
                    else
                    {
                        //update application
                        this._Log.InfoFormat("Updating Application with [ID={0}]......", app.ApplicationID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("Application with [ID={0}] is updated.", app.ApplicationID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in ApplicationRepository.SaveApp while saving Application {0}: {1}", app.ApplicationID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to save application with [ID={0}].", app.ApplicationID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in ApplicationRepository.SaveApp while saving Application {0}: {1}", app.ApplicationID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to save application with [ID={0}].", app.ApplicationID));
            }
        }

        public Application GetApplication(int appID)
        {
            Application app = null;

            try
            {
                this._Log.InfoFormat("Retrieving Application with [ID={0}] from the database......", appID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectApp", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", appID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Application with [ID={0}]......", appID);

                            app = this.FillApp(rdr);

                            this._Log.InfoFormat("Application [ID={0}] retrieved.", appID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Application [ID={0}] does not exist.", appID);
                        }
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in ApplicationRepository.GetApplication while retrieving Application {0}: {1}", appID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to retrieve application [ID={0}] from database.", appID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in ApplicationRepository.GetApplication while retrieving Application {0}: {1}", appID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to retrieve application [ID={0}].", appID));
            }


            return app;
        }

        public IEnumerable<Application> GetApplications(int salesPartnerID, int appTemplateID)
        {
            List<Application> applications = new List<Application>();

            try
            {
                this._Log.InfoFormat("Retrieving Application for Sales Partner [ID={0}] and App Template [ID={1}] from the database......", salesPartnerID, appTemplateID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchApp", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SalesPartnerID", salesPartnerID);

                    if(appTemplateID > 0)
                        cmd.Parameters.AddWithValue("@AppTemplateID", appTemplateID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Application app = this.FillApp(rdr);
                            applications.Add(app);

                            this._Log.DebugFormat("Application [ID={0}] loaded for Sales Partner [ID={1}] and App Template [ID={2}].", app.ApplicationID, salesPartnerID, appTemplateID);
                        }
                    }

                    this._Log.InfoFormat("{0} Applications are retrieved for Sales Partner [ID={1}] and App Template [ID={2}].", applications.Count, salesPartnerID, appTemplateID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in ApplicationRepository.GetApplications while retrieving Applications for Sales Partner [ID={0}] and App Template [ID={1}]: {2}", salesPartnerID, appTemplateID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to retrieve applications for Sales Partner [ID={0}] and App Template [ID={1}].", salesPartnerID, appTemplateID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {3} was thrown in ApplicationRepository.GetApplications while retrieving Applications for Sales Partner [ID={0}] and App Template [ID={1}]: {2}", salesPartnerID, appTemplateID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to retrieve applications for Sales Partner [ID={0}] and App Template [ID={1}].", salesPartnerID, appTemplateID));
            }

            return applications;
        }

        protected Application FillApp(SqlDataReader rdr)
        {
            BankApplication appType = (BankApplication)int.Parse(rdr["FileID"].ToString());
            Application app = Application.CreateNewApp(appType);

            app.BankApplication = appType;
            app.ApplicationID = int.Parse(rdr["AppID"].ToString());
            app.AppTemplateID = int.Parse(rdr["AppTemplateID"].ToString());
            app.AccountName = rdr["AccountName"].ToString();
            app.AccountNumber = rdr["AccountNumber"].ToString();
            app.ActivationCode = rdr["ActivationCode"].ToString();
            app.BankAccountType = Validation.if_i(rdr["BankAccountType"].ToString(), 0);
            app.BankAddress = rdr["BankAddress"].ToString();
            app.BankCityStateZip = rdr["BankCityStateZip"].ToString();
            app.BankName = rdr["BankName"].ToString();
            app.BankPhone = rdr["BankPhone"].ToString();
            app.BusinessAddress = rdr["BusinessAddress"].ToString();
            app.BusinessAddress2 = rdr["BusinessAddress2"].ToString();
            app.BusinessCity = rdr["BusinessCity"].ToString();
            app.BusinessContact = rdr["BusinessContact"].ToString();
            app.BusinessDBAName = rdr["BusinessDBAName"].ToString();
            app.BusinessDBAPhone = rdr["BusinessDBAPhone"].ToString();
            app.BusinessEmailAddress = rdr["BusinessEmailAddress"].ToString();
            app.BusinessLegalName = rdr["BusinessLegalName"].ToString();
            app.BusinessMailingAddress = rdr["BusinessMailingAddress"].ToString();
            app.BusinessMailingAddress2 = rdr["BusinessMailingAddress2"].ToString();
            app.BusinessMailingCity = rdr["BusinessMailingCity"].ToString();
            app.BusinessMailingZip = rdr["BusinessMailingZip"].ToString();
            app.BusinessMailingState = rdr["BusinessMailingState"].ToString();
            app.OwnershipType = (BusinessOwnerShipType)Validation.if_i(rdr["OwnershipTypeID"].ToString(), 0);
            app.BusinessPhone = rdr["BusinessPhone"].ToString();
            app.BusinessStartDate = Validation.if_d(rdr["BusinessStartDate"]);
            app.BusinessState = rdr["BusinessState"].ToString();
            app.BusinessTaxID = rdr["BusinessTaxID"].ToString();
            app.BusinessZip = rdr["BusinessZip"].ToString();
            app.CustomerServicePhone = rdr["CustomerServicePhone"].ToString();
            app.Descriptor = rdr["Descriptor"].ToString();
            app.Guarantor = rdr["Guarantor"].ToString();
            app.IPAddress = rdr["IPAddress"].ToString();
            app.IsAgree = Validation.if_b(rdr["IsAgree"].ToString(), false);
            app.IsGuaranty = Validation.if_b(rdr["IsGuaranty"].ToString(), false);
            app.LeadID = Validation.if_i(rdr["LeadID"].ToString(), 0);
            app.RoutingNumber = rdr["RoutingNumber"].ToString();
            app.SalesPartnerID = Validation.if_i(rdr["PartnerID"].ToString(), 0);
            app.PinAttempts = Validation.if_i(rdr["PinAttempt"].ToString(), 0);
            app.Pin = rdr["Pin"].ToString();
            app.TestMode = Validation.if_b(rdr["TestMode"].ToString(),true);
            app.ZID = Validation.if_i(rdr["ZID"].ToString(), 0);

            Guid g;

            if (Guid.TryParse(rdr["DocuSignTemplateUID"].ToString(), out g))
                app.DocuSignTemplateUID = g;

            return app;
        }

        public void SaveApptoZeus(Application app)
        {
            try
            {
                this._Log.InfoFormat("Saving Application as Merchant '{0}'......", app.ApplicationID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", app.ApplicationID);

                    SqlParameter prm = new SqlParameter("@MerchantID", SqlDbType.Int);
                    prm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(prm);

                    cmd.CommandText = "sp_ImportApptoZeusMerchant";

                    //insert application as Zeus merchant
                    this._Log.InfoFormat("Inserting a new merchant from Application......");

                    
                    //execute insert
                    cmd.ExecuteNonQuery();

                    //output and assign merchant id
                    app.ZID = int.Parse(cmd.Parameters["@MerchantID"].Value.ToString());

                    this._Log.InfoFormat("Merchant added to zeus and assigned [ID={0}].", app.ZID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in ApplicationRepository.SaveApptoZeus while saving Application as Merchant {0}: {1}", app.ApplicationID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to save application as Merchant with [ID={0}].", app.ApplicationID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in ApplicationRepository.SaveApptoZeus while saving Application as Merchant {0}: {1}", app.ApplicationID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppException(string.Format("Failed to save application as Merchant with [ID={0}].", app.ApplicationID));
            }
        }


    }
}
