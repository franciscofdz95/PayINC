using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Text.RegularExpressions;
using PaymentXP.BusinessObjects.Zeus;
using System.Reflection;
using System.Dynamic;
using System.Web.UI.WebControls;

namespace PaymentXP.Facade
{
    public class MerchantFacade
    {
        DataMerchantApp merchantdao = DataAccess.DataMerchantAppDao;

        public static string ACHMerchantStatusChangedCheck(AchMerchant achApp, MerchantApp app)
        {
            string message = string.Empty;

            MerchantApp origApp = app.MerchantAppClone;
            MerchantApp modifiedApp = app;

            AchMerchant origachApp = achApp.AchMerchantClone;
            AchMerchant modifiedachApp = achApp;

            //CU - Approved check
            if (origachApp != null && modifiedachApp != null)
            {
                if (modifiedachApp.MerchantStatusUID.ToUpper() == Constants.QUEUESTATUS_CU_APPROVED && origachApp.MerchantStatusUID.ToUpper() != Constants.QUEUESTATUS_CU_APPROVED)
                {

                    if ((modifiedApp.HighRisk || modifiedApp.InterchangePlus > 0) && modifiedApp.UWOverride == false)
                        message += "Warning! Please select UW Override in order to approve high risk application with interchange plus settings.\n";
                }


                //AB_RECEIVED check
                //Not that Gatewayonly merchants can be moved to AB_RECEIVED from RM Queue there are extra contions to be checked if it is a Gatewayonly.
                if (modifiedachApp.MerchantStatusUID.ToUpper() == Constants.QUEUESTATUS_OP_RECEIVED && origachApp.MerchantStatusUID.ToUpper() != Constants.QUEUESTATUS_OP_RECEIVED)
                {
                    MerchantFacade facade = new MerchantFacade();
                    if (!modifiedApp.Gatewayonly)
                    {
                        if (!MerchantFacade.ExistsACHStatus(app.ID, Constants.QUEUESTATUS_CU_APPROVED))
                            message += "Merchant does not have an approved status.\n";
                    }

                    else if (modifiedApp.Gatewayonly)
                    {
                        Hashtable prms = new Hashtable();
                        prms.Add("@MerchantAppUID", modifiedApp.MerchantAppUID);
                        prms.Add("@history", false);

                        IList<UWConditions> condition = new List<UWConditions>();
                        condition = DataConditions.GetUWConditionsList(prms);
                        if (condition.Count > 0)
                        {
                            message += "Application has conditions. Please clear all pending conditions before changing the status.";
                        }
                    }

                }
            }

            return message;
        }
        //PXP-3246
        public static string MerchantStatusChangedCheck(MerchantApp orig, MerchantApp modified, string UserName)
        {
            string message = string.Empty;
            try
            {
                //CU - Approved check
                if (modified.StatusUID.ToUpper() == Constants.QUEUESTATUS_CU_APPROVED && orig.StatusUID.ToUpper() != Constants.QUEUESTATUS_CU_APPROVED)
                {   //PXP-13080 by Satyajit : bug fix for PXP-12936
                    if (string.IsNullOrWhiteSpace(modified.SicCode))
                        message += "Please enter Non-Visa MCC Code.\n";


                    if ((modified.HighRisk || modified.InterchangePlus > 0) && modified.UWOverride == false)
                        message += "Warning! Please select UW Override in order to approve high risk application with interchange plus settings.\n";
                }

                //CU - Declined check
                if (modified.StatusUID.ToUpper() == Constants.QUEUESTATUS_CU_DECLINED && orig.StatusUID.ToUpper() != Constants.QUEUESTATUS_CU_DECLINED)
                {   
                    if (string.IsNullOrWhiteSpace(modified.SicCode))
                    {
                            message += "Please enter Non-Visa MCC Code.\n";
                        }

                    if (string.IsNullOrWhiteSpace(modified.VisaSicCode))
                    {
                        message += "Please enter Visa MCC Code.\n";
                    }
                }

                //AB_RECEIVED check
                //Not that Gatewayonly merchants can be moved to AB_RECEIVED from RM Queue there are extra contions to be checked if it is a Gatewayonly.
                if (modified.StatusUID.ToUpper() == Constants.QUEUESTATUS_OP_RECEIVED && orig.StatusUID.ToUpper() != Constants.QUEUESTATUS_OP_RECEIVED)
                {
                    MerchantFacade facade = new MerchantFacade();
                    if (!modified.Gatewayonly)
                    {
                        if (facade.CheckMerchantApprovedStatusExists(modified.MerchantAppUID, false) == 0)
                            message += "Merchant does not have an approved status.\n";
                    }

                    else if (modified.Gatewayonly)
                    {
                        Hashtable prms = new Hashtable();
                        prms.Add("@MerchantAppUID", modified.MerchantAppUID);
                        prms.Add("@history", false);

                        IList<UWConditions> condition = new List<UWConditions>();
                        condition = DataConditions.GetUWConditionsList(prms);
                        if (condition.Count > 0)
                        {
                            message += "Application has conditions. Please clear all pending conditions before changing the status.";
                        }
                    }

                }

                //CS - Conduct Welcome Call check
                if (modified.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL && orig.StatusUID.ToUpper() != Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL)
                {
                    EquipmentFacade facade = new EquipmentFacade();
                    Hashtable prms = new Hashtable();
                    prms.Add("@MerchantAppUID", orig.MerchantAppUID);
                    DataSet ds = facade.GetMerchantAppItem(prms);

                    if (ds.Tables[0].Rows.Count == 0)
                        message += "Please setup a terminal for this merchant.\n";
                }

                //DP - Received Check
                if ((modified.StatusUID.ToUpper() == Constants.QUEUESTATUS_DP_RECEIVED_HARDWARE || modified.StatusUID.ToUpper() == Constants.QUEUESTATUS_DP_RECEIVED_SOFTWARE) && (orig.StatusUID.ToUpper() != Constants.QUEUESTATUS_DP_RECEIVED_HARDWARE || orig.StatusUID.ToUpper() != Constants.QUEUESTATUS_DP_RECEIVED_SOFTWARE))
                {
                    if (string.IsNullOrWhiteSpace(modified.SettlePlatformMid))
                        message += "Please enter Backend MID.\n";

                    if (modified.SettlePlatformUID.Trim() == "-1")
                        message += "Please enter Backend Platform.\n";

                    if (string.IsNullOrWhiteSpace(modified.AuthPlatformMid))
                        message += "Please enter Frontend MID.\n";

                    if (modified.AuthPlatformUID.Trim() == "-1")
                        message += "Please enter Frontend Platform.\n";
                }

                //CS - Cancellation - to check if pending cancellation exisits
                if (modified.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_CANCELLATION && orig.StatusUID.ToUpper() != Constants.QUEUESTATUS_MS_CANCELLATION)
                {
                    MerchantFacade facade = new MerchantFacade();
                    //PXP-3246
                    if (facade.CheckRoleExists(UserName) != 0 && (orig.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_ACTIVE || orig.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_INACTIVE))
                    {

                    }
                    else
                    {
                        if (facade.CheckMerchantStatusExists(modified.MerchantAppUID, Constants.QUEUESTATUS_MS_PENDING_CANCELLATION) == 0)
                            message += "Merchant must be put in Pending Cancellation status.\n";
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return message;
        }
        public static bool SendEmail(string strSubject, string strBody, string strBodyHTML, string strFrom, string strTo, string strCC, string strBCC, Hashtable attachments, string MerchantAppUID, string UserName)
        {
            bool perform = false;
            try
            {
                DataCommunication data = DataAccess.DataCommunicationDao;

                if (MerchantAppUID == null || MerchantAppUID == "")
                {
                    MerchantAppUID = "973998B6-FB0C-4938-A569-822EF0FEFA14";
                }
                Communication comm = new Communication();
                comm.From = strFrom;
                comm.To = strTo;
                comm.Cc = strCC;
                comm.Bcc = strBCC;
                comm.Subject = strSubject;
                comm.Body = strBody;
                comm.HTMLBody = strBodyHTML;
                comm.MerchantAppUID = MerchantAppUID;
                comm.IsEmail = true;
                comm.UserUpdated = UserName;
                comm.UserCreated = UserName;

                data.InsertCommunication(comm);

                perform = true;
            }
            catch (Exception exc)
            {
                throw exc;
            }

            return perform;
        }

        public static bool SendEmail(string strSubject, string strBody, string strBodyHTML, string strFrom, string strTo, string strCC, string strBCC, Hashtable attachments, string MerchantAppUID, string UserName, string AgentUID)
        {
            bool perform = false;
            try
            {
                DataCommunication data = DataAccess.DataCommunicationDao;
                if ((MerchantAppUID == null || MerchantAppUID == "") && (AgentUID == null || AgentUID == ""))
                {
                    MerchantAppUID = "973998B6-FB0C-4938-A569-822EF0FEFA14";
                }
                Communication comm = new Communication();
                comm.From = strFrom;
                comm.To = strTo;
                comm.Cc = strCC;
                comm.Bcc = strBCC;
                comm.Subject = strSubject;
                comm.Body = strBody;
                comm.HTMLBody = strBodyHTML;
                comm.MerchantAppUID = MerchantAppUID;
                comm.IsEmail = true;
                comm.UserUpdated = UserName;
                comm.UserCreated = UserName;
                comm.AgentUID = AgentUID;

                data.InsertCommunication(comm);

                perform = true;
            }
            catch (Exception exc)
            {
                throw exc;
            }

            return perform;
        }

        public int CheckMerchantApprovedStatusExists(string MerchantAppUID, bool IsACH)
        {
            return merchantdao.CheckMerchantApprovedStatusExists(MerchantAppUID, IsACH);
        }

        public int CheckMerchantStatusExists(string MerchantAppUID, string StatusUID)
        {
            return merchantdao.CheckMerchantStatusExists(MerchantAppUID, StatusUID);
        }
        //PXP-3246
        public int CheckRoleExists(string UserName)
        {
            return merchantdao.CheckRoleExists(UserName);
        }

        public DataSet GetSicCodes(Hashtable prms)
        {
            return merchantdao.GetSicCodes(prms);
        }
        public DataSet GetQIRVendors(Hashtable prms)
        {
            return merchantdao.GetQIRVendors(prms);
        }

        public DataSet GetMerchantApps(Hashtable prms)
        {
            return merchantdao.GetMerchantApps(prms);
        }

        public DataSet GetMerchantAppsVT(Hashtable prms)
        {
            return merchantdao.GetMerchantAppsVT(prms);
        }

        public DataSet GetMerchantAppsMerchantWebsite(Hashtable prms)
        {
            return merchantdao.GetMerchantAppsMerchantWebsite(prms);

        }

        public int UpdateMerchantUWNotes(string MerchantAppUID, string Notes)
        {
            return merchantdao.UpdateMerchantUWNotes(MerchantAppUID, Notes);

        }

        public void UpdateMerchantAppProcessingFee(MerchantApp app, MerchantProcessingFee MerchantProcessingFee, string userName, string portalUID)
        {
            if (app == null)
                throw new ArgumentNullException("MerchantApp parameter cannot be null.");

            if (MerchantProcessingFee == null)
                throw new ArgumentNullException("MerchantProcessingFee parameter cannot be null.");



            if (!string.IsNullOrEmpty(app.ID))
            {
                //get original merchant processing fees so we can log changes
                MerchantProcessingFee oldProcessingFee = this.GetMerchantAppProcessingFee(app.ID);

                //update merchant processing fees
                merchantdao.UpdateMerchantAppProcessingFee(MerchantProcessingFee, userName);


                Type type = MerchantProcessingFee.GetType();
                PropertyInfo[] props = type.GetProperties();

                for (int i = 0; i < props.Length; i++)
                {
                    UserFacade.LogFormChanges(app.BusinessDBAName, userName, app.MerchantAppUID, Convert.ToInt32(app.ID), portalUID, oldProcessingFee.FindMerchantCardFeeByName(props[i].Name), MerchantProcessingFee.FindMerchantCardFeeByName(props[i].Name), props[i].Name);
                }
            }
            else
            {
                throw new Exception("Invalid ZID for MerchantApp parameter");
            }

        }

        public MerchantProcessingFee GetMerchantAppProcessingFee(string MerchantAppZID)
        {
            return merchantdao.GetMerchantAppProcessingFee(MerchantAppZID);
        }

        public MerchantApp GetMerchantAppZeus(string MerchantAppID)
        {
            return merchantdao.GetMerchantAppZeus(MerchantAppID);
        }
        /// <summary>
        /// PXP-6182 start
        /// </summary>
        /// <param name="MerchantAppUID"></param>
        /// <returns></returns>

        public void UpdateMerchantAppsPurchaseOrOrderProduct(ListControl lstPurchaseProducts, string MerchantAppUID)
        {
            Hashtable prms = null;
            DataMerchantApp data = new DataMerchantApp();
            for (int i = 0; i < lstPurchaseProducts.Items.Count; i++)
            {
                prms = new Hashtable();
                prms.Add("@MerchantAppsUID", MerchantAppUID);
                prms.Add("@PurchaseOrOrderProductUID", lstPurchaseProducts.Items[i].Value);
                prms.Add("@Enabled", lstPurchaseProducts.Items[i].Selected);

                data.UpdateMerchantAppsPurchaseOrOrderProduct(prms);
            }

        }
        /// <summary>
        /// PXP-6182 end
        /// </summary>
        /// <param name="MerchantAppUID"></param>
        /// <returns></returns>
        public MerchantApp GetMerchantAppZeusTransDB(string MerchantAppID, MerchantApp agreement)
        {
            return merchantdao.FillMerchantAppZeusTransDB(MerchantAppID, agreement);
        }

        public MerchantApp GetMerchantApp(string MerchantAppID)
        {
            return merchantdao.GetMerchantApp(MerchantAppID);
        }

        public MerchantApp FillMerchantApp(Hashtable prms)
        {
            return merchantdao.FillMerchantApp(prms);
        }

        public Hashtable GetMerchantAppNewZID(Hashtable prms)
        {
            return merchantdao.GetMerchantAppNewZID(prms);
        }

        public DataSet GetCustomers(Hashtable prms)
        {
            return merchantdao.GetCustomers(prms);
        }

        public IList<GenericListItem> GetMerchantUWNotes(string MerchantAppUID)
        {
            return merchantdao.GetMerchantUWNotes(MerchantAppUID);
        }

        public IList<GenericListItem> GetCustomersGeneric(Hashtable prms)
        {
            return merchantdao.GetCustomersGeneric(prms);
        }

        public Customer GetCustomer(Hashtable prms)
        {
            return merchantdao.GetCustomer(prms);
        }

        public Customer GetCustomerWS(string MerchantID, string MerchantKey, string CustomerID)
        {
            Hashtable prms = new Hashtable();
            Customer cust = null;

            //bool perform = merchantdao.ValidateMerchant(MerchantID, MerchantKey);
            MerchantApp app = merchantdao.GetMerchantApp(Int32.Parse(MerchantID), MerchantKey);
            bool perform = app != null;

            if (perform)
            {
                prms.Add("@MerchantID", MerchantID);
                prms.Add("@CustomerID", CustomerID);

                cust = merchantdao.GetCustomerWS(prms);

                if (cust == null)
                {
                    cust = new Customer();
                    cust.CustomerID = "-1";
                    cust.Response.Success = 3;
                    cust.Response.Message = "Customer does not exists in the system.";
                    perform = false;
                }
                else
                {
                    cust.Response.Success = 1;

                }
            }

            return cust;
        }


        public Customer GetCustomerWS(string zid, string merchantKey, Customer customer)
        {
            string ipAddress = "";

            if (customer != null)
                ipAddress = customer.MerchantIP;

            bool authenticate = UserFacade.AuthenticateMerchant(zid, merchantKey, "GETCUSTOMER", ipAddress);

            Customer cust = null;

            if (authenticate)
            {
                Hashtable prms = new Hashtable();

                prms.Add("@MerchantID", zid);
                prms.Add("@CustomerID", customer.CustomerID);

                cust = merchantdao.GetCustomerWS(prms);

                if (cust == null)
                {
                    cust = new Customer();
                    cust.CustomerID = "-1";
                    cust.Response.Success = 3;
                    cust.Response.Message = "Customer does not exists in the system.";
                }
                else
                {
                    cust.Response.Success = 1;
                }
            }
            else
            {
                cust = new Customer();
                cust.CustomerID = "-1";
                cust.Response.Success = 3;
                cust.Response.Message = "Authentication failed";
            }

            return cust;
        }

        public Customer CustomerCardNumberExists(string MerchantID, string MerchantKey, string CardNumber)
        {
            Hashtable prms = new Hashtable();
            Customer cust = new Customer();

            bool perform = merchantdao.ValidateMerchant(MerchantID, MerchantKey);

            if (perform)
            {
                prms.Add("@MerchantID", MerchantID);
                prms.Add("@CardNumber", CardNumber);

                cust = merchantdao.GetCustomerWS(prms);

                if (cust == null)
                {
                    cust = new Customer();
                    cust.CustomerID = "-1";
                    cust.Response.Success = 3;
                    cust.Response.Message = "Card number does not exists in the system.";
                    perform = false;
                }
                else
                {
                    cust.Response.Success = 1;
                }

            }

            return cust;
        }

        public bool ValidateCustomer(string merchantid, string merchantkey, Customer cust)
        {
            string strError = string.Empty;

            if (merchantid == string.Empty || merchantid == null)
                strError += "Merchant ID is required. ";

            if (merchantkey == string.Empty || merchantkey == null)
                strError += "Merchant Key is required. ";

            if (cust.CustomerID == string.Empty || cust.CustomerID == null)
                strError += "Customer ID is required. ";

            if (cust.CustomerName == string.Empty || cust.CustomerName == null)
                strError += "Customer Name is required. ";

            if (cust.AccountNumber != string.Empty)
                if (cust.AccountNumber.Length > 17)
                    strError += "Account No is too long. ";

            if (cust.AccountNumber != string.Empty && cust.AccountNumber.Substring(0, 1) != "*")
                if (!DataHandler.IsNumeric(cust.AccountNumber))
                    strError += "Account No is a numeric field. ";

            if (cust.RoutingNumber != string.Empty)
            {
                if (cust.RoutingNumber.Length != 9)
                    strError += "RoutingNumber has to be 9 characters. ";
                else
                {
                    if (!DataHandler.IsNumeric(cust.RoutingNumber))
                        strError += "Routing Number is a numeric field. ";
                    else
                    {
                        if (!AchTransaction.ValidateCheckDigit(cust.RoutingNumber))
                            strError += "Invalid Routing Number (Check Digit Error).";
                    }
                }
            }

            // validate credit card here if it exists
            if (CommonUtility.Util.if_s(cust.CardNumber) != "")
            {
                cust.CardNumber = Regex.Replace(cust.CardNumber, @"[^0-9]", "");

                // card entered, now lets see if it's legit.
                if (CreditCardTransaction.ValidateCreditCardNumber(cust.CardNumber) == false)
                {
                    strError += "Invalid Credit Card";
                }
            }

            if (strError != string.Empty)
            {
                cust.Response.Success = 0;
                cust.Response.Message = strError;
                return false;
            }

            return true;
        }

        public bool InsertCustomer(string MerchantID, string MerchantKey, Customer cust)
        {
            string ipAddress = "";

            if (cust != null)
                ipAddress = cust.MerchantIP;

            bool authenticate = UserFacade.AuthenticateMerchant(MerchantID, MerchantKey, "ADDCUSTOMER", ipAddress);

            bool perform = this.ValidateCustomer(MerchantID, MerchantKey, cust);

            if (perform && authenticate)
            {
                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", MerchantID);
                prms.Add("@CustomerID", cust.CustomerID);

                Customer cust2 = merchantdao.GetCustomerWS(prms);

                if (cust2 != null)
                {
                    cust.Response.Success = 3;
                    cust.Response.Message = "Customer ID already exists in the system. Please enter a new Customer ID.";
                    perform = false;
                }
                else
                {
                    perform = merchantdao.InsertCustomer(cust);
                }
            }
            else if (!authenticate)
            {
                cust.Response.Success = 0;
                cust.Response.Message = "Authentication failed";
                perform = false;
            }

            return perform;
        }

        public bool UpdateCustomerWS(string MerchantID, string MerchantKey, Customer cust, Hashtable prms)
        {
            bool perform = false;

            perform = this.ValidateCustomer(MerchantID, MerchantKey, cust);

            if (perform)
                perform = merchantdao.ValidateMerchant(MerchantID, MerchantKey);


            if (perform)
            {
                Hashtable p = new Hashtable();
                p.Add("@MerchantID", MerchantID);
                p.Add("@CustomerID", cust.CustomerID);

                Customer cust2 = merchantdao.GetCustomerWS(p);


                if (cust2 == null)
                {
                    cust.Response.Success = 3;
                    cust.Response.Message = "Customer does not exists in the system.";
                    perform = false;
                }

            }

            if (perform)
                perform = merchantdao.UpdateCustomerWS(cust, prms);

            if (perform)
            {


                DataUser data = DataAccess.DataUserDao;
                try
                {
                    string changes = cust.GetChangedValues();
                    if (!string.IsNullOrEmpty(changes))
                        data.InsertChangeLog(cust.CustomerName, cust.UserUpdated, cust.UID, cust.CustomerID, "Customers", changes, Constants.PORTAL_PAYMENTXP);
                }
                catch { }
            }

            return perform;
        }

        public bool UpdateCustomer(string MerchantID, string MerchantKey, Customer cust)
        {
            string ipAddress = "";

            if (cust != null)
                ipAddress = cust.MerchantIP;

            bool authenticate = UserFacade.AuthenticateMerchant(MerchantID, MerchantKey, "UPDATECUSTOMER", ipAddress);

            bool perform = this.ValidateCustomer(MerchantID, MerchantKey, cust);

            if (perform && authenticate)
            {
                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", MerchantID);
                prms.Add("@CustomerID", cust.CustomerID);

                Customer cust2 = merchantdao.GetCustomerWS(prms);

                if (cust2 == null)
                {
                    cust.Response.Success = 3;
                    cust.Response.Message = "Customer does not exists in the system.";
                    perform = false;
                }
                else
                {
                    perform = merchantdao.UpdateCustomerWS(cust);

                    if (perform)
                    {
                        try
                        {
                            string changes = cust.GetChangedValues();

                            if (!string.IsNullOrEmpty(changes))
                                DataAccess.DataUserDao.InsertChangeLog(cust.CustomerName, cust.UserUpdated, cust.UID, cust.CustomerID, "Customers", changes, Constants.PORTAL_PAYMENTXP);
                        }
                        catch
                        {

                        }
                    }
                }
            }
            else if (!authenticate)
            {
                cust.Response.Success = 0;
                cust.Response.Message = "Authentication failed";
                perform = false;
            }

            return perform;
        }

        public bool InsertCustomer(Customer cust)
        {
            bool perform = merchantdao.InsertCustomer(cust);


            return perform;
        }

        public bool UpdateCustomer(Customer cust)
        {
            bool perform = merchantdao.UpdateCustomer(cust);

            if (perform)
            {
                DataUser data = DataAccess.DataUserDao;
                try
                {
                    string changes = cust.GetChangedValues();
                    if (!string.IsNullOrEmpty(changes))
                    {
                        data.InsertChangeLog(cust.CustomerName, cust.UserUpdated, cust.UID, cust.CustomerID, "Customers", changes, Constants.PORTAL_PAYMENTXP);
                    }
                }
                catch (Exception ex)
                {

                }
            }


            return perform;
        }

        /// <summary>
        /// Checks to see if there are duplicate credit card or checking account
        /// numbers for other clients under the merchant account
        /// </summary>
        /// <param name="prms">Stored procedure parameters</param>
        /// <returns>true, if a duplicate</returns>
        public bool IsDuplicateFinanceAccount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckDuplicateCustomerAccount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return int.Parse(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()).ToString()) > 0;
        }

        public bool UpdateAppStatus(string MerchantAppUID, string StatusUID, string UserName)
        {
            return merchantdao.UpdateAppStatus(MerchantAppUID, StatusUID, UserName);
        }

        public bool UpdateAppStatus(string MerchantAppUID, string StatusUID, string OrigStatusUID, string UserName)
        {
            return merchantdao.UpdateAppStatus(MerchantAppUID, StatusUID, OrigStatusUID, UserName);
        }

        public bool UpdateAchAppStatus(string MerchantAppUID, string StatusUID, string OrigStatusUID, string UserName)
        {
            return merchantdao.UpdateAchAppStatus(MerchantAppUID, StatusUID, OrigStatusUID, UserName);
        }

        public bool UpdateAppAssignTo(string MerchantAppUID, string AssignToUID, string UserName)
        {
            return merchantdao.UpdateAppAssignTo(MerchantAppUID, AssignToUID, UserName);
        }

        public static bool HasValidEncryptedNumber(string encrypted_raw, string encrypted_masked)
        {
            bool perform = true;

            // neither of these can be empty
            if (perform && (string.IsNullOrEmpty(encrypted_raw) || string.IsNullOrEmpty(encrypted_masked)))
            {
                perform = false;
            }

            if (perform && CommonUtility.Util.GetValidAccountNumbers(encrypted_raw) != encrypted_raw)
            {
                perform = false;
            }

            if (perform && CommonUtility.Util.GetValidAccountNumbers(encrypted_masked) != encrypted_masked)
            {
                perform = false;
            }

            // they should never be equal to each other!
            if (perform && (encrypted_masked == encrypted_raw))
            {
                perform = false;
            }

            if (perform
                    && encrypted_raw.Length > 4
                    && CommonUtility.Util.if_s(encrypted_raw) != string.Empty
                    && encrypted_masked.Contains("*")
                    && !encrypted_masked.EndsWith("*")
                    )
            {
                // find last index after asterisks
                int index_start = encrypted_masked.LastIndexOf('*');

                // figure out how many unmasked characters we can compare.
                int char_count = encrypted_masked.Length - (index_start + 1);

                // compare the last non-encrypted with the last of encrypted.
                if (encrypted_masked.Substring(index_start + 1) != encrypted_raw.Substring(encrypted_raw.Length - char_count, char_count))
                {
                    perform = false;
                }
            }

            return perform;
        }


        /// <summary>
        /// if you're on this list, then you must be a member of role SpecialAccess to update these fields.
        /// </summary>
        /// <returns>returns lowercase list</returns>
        public static List<string> GetListSpecialAccess()
        {
            return new List<string>()
            {
                "businesswebsite",
                "merchantsells",
                "businesstaxid",
                "bankname",
                "accountname",
                "routingnumber",
                "accountnumber",
                "businessaddress",
                "businesscity",
                "businessstate",
                "businesszip",
                "businessmailingaddress",
                "businessmailingcity",
                "businessmailingstate",
                "businessmailingzip"
            };

        }


        /// <summary>
        /// does this merchant have this status in it's history?
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <param name="statusuid"></param>
        /// <returns></returns>
        public static bool ExistsStatus(string merchantappuid, string statusuid)
        {
            bool ret = false;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantAppUID", merchantappuid);
            prms.Add("@StatusUID", statusuid);

            DataSet ds = DataMerchantApp.GetInstance().GetMerchantStatusHistory(prms);

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows.Count > 0)
            {
                ret = true;
            }

            return ret;
        }

        /// <summary>
        /// does this merchant have this ACH status in it's history?
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <param name="statusuid"></param>
        /// <returns></returns>
        public static bool ExistsACHStatus(string merchantid, string statusuid)
        {
            bool ret = false;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", merchantid);
            prms.Add("@StatusUID", statusuid);

            DataSet ds = DataAchMerchant.GetInstance().GetAchMerchantStatusHistory(prms);

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows.Count > 0)
            {
                ret = true;
            }

            return ret;
        }

        public int UpdateMerchantApp(MerchantApp agreement)
        {
            return merchantdao.UpdateMerchantApp(agreement, -1);
        }

        public int UpdateMerchantAppPage(MerchantApp agreement, int Page)
        {
            return merchantdao.UpdateMerchantApp(agreement, Page);
        }
        public int SaveMerchantOfficeAccess(MerchantApp agreement)
        {

            return merchantdao.SaveMerchantOfficeAccess(agreement);
        }

        public MerchantAccountFee GetMerchantAccountFee(int zid)
        {
            return merchantdao.GetMerchantAccountFee(zid);
        }
        //PXP-16364:Code Changes:Start 
        public int InsertAllowSalesRiskEvent(Hashtable prms)
        {
            return merchantdao.InsertAllowSalesRiskEvent(prms);
        }
        public DataTable GetAllowSalesRiskEvent(Hashtable prms)
        {
            return merchantdao.GetAllowSalesRiskEvent(prms);
        }
        //PXP-16364:Code Changes:End
        /// <summary>
        /// Updates merchant account fees and logs changes made to account fees
        /// </summary>
        /// <param name="app">merchant app account fees will be applied to</param>
        /// <param name="fee">merchant account fees to update</param>
        /// <param name="userName">user name submitting the merchant account fee changes</param>
        /// <param name="portalUID">portal uid merchant account fee updates is originating from</param>
        public void UpdateMerchantAccountFee(MerchantApp app, MerchantAccountFee fee, string userName, string portalUID)
        {
            if (app == null)
                throw new ArgumentNullException("MerchantApp parameter cannot be null.");

            if (fee == null)
                throw new ArgumentNullException("MerchantAccountFee parameter cannot be null.");

            int zid;

            if (int.TryParse(app.ID, out zid))
            {
                //get original merchant account fees so we can log changes
                MerchantAccountFee oldAccountFee = this.GetMerchantAccountFee(zid);

                //we'll set fees to 0 if we have any fees waived
                fee.SetWaivedFees();

                //update merchant account fees
                merchantdao.UpdateMerchantAccountFee(app.MerchantAppUID, fee);

                //log merchant account fee changes
                UserFacade.LogFormChanges(app.BusinessDBAName, userName, app.MerchantAppUID, zid, portalUID, oldAccountFee, fee);
            }
            else
            {
                throw new Exception("Invalid ZID for MerchantApp parameter");
            }
        }

        public DataTable GetMerchantAccountGroups(int MerchantID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);

            return merchantdao.GetMerchantAccountGroups(prms);
        }


        public void InsertMerchantAccountGroup(MerchantApp agreement, string AccountGroupIDs, string AccountGroupNames, string userName, string portalUID)
        {
            //Get Original Account Groups
            DataTable dt = GetMerchantAccountGroups(Convert.ToInt32(agreement.ID));
            string OldAccountGroups = null;
            foreach (DataRow dr in dt.Rows)
            {
                OldAccountGroups += dr["AccountGroup"].ToString() + ",";
            }
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", Convert.ToInt32(agreement.ID));
            prms.Add("@AccountGroupIDs", AccountGroupIDs);

            merchantdao.InsertMerchantAccountGroup(prms);

            if (!string.Equals(OldAccountGroups, AccountGroupNames))
            {
                DataUser datauser = DataAccess.DataUserDao;
                datauser.InsertChangeLog(agreement.BusinessDBAName, userName, agreement.MerchantAppUID, agreement.ID, "AccountGroup", "OldAccountGroup: ," + OldAccountGroups + ",NewAccountGroups: ," + AccountGroupNames, portalUID);
            }


        }


        /// <summary>
        /// is this the first time this merchantapp hit this status?
        /// </summary>
        /// <param name="MerchantAppUID"></param>
        /// <param name="StatusUID"></param>
        /// <returns></returns>
        public static bool IsFirstInstanceOfStatus(string MerchantAppUID, string StatusUID)
        {
            bool found_once = false;
            bool found_twice = false;

            StatusUID = StatusUID.Trim().ToUpper();

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantAppUID", MerchantAppUID);
            prms.Add("@StatusUID", StatusUID);

            DataSet ds = DataMerchantApp.GetInstance().GetMerchantCCStatusHistory(prms);

            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                if (dt.Rows.Count == 1)
                    found_once = true;

                if (dt.Rows.Count > 1)
                    found_twice = true;
            }

            // found once, and not found twice.
            return found_once && !found_twice;
        }

        /// <summary>
        /// gets single merchant descriptor based on priority. HiskRisk -> General -> Default
        /// </summary>
        /// <param name="ZID"></param>
        /// <param name="defaultvalue"></param>
        /// <returns></returns>
        public static string GetPrioritizedMerchantDescriptor(string ZID, string defaultvalue)
        {
            string final_descriptor = defaultvalue;

            DataSet ds = DataMerchantApp.GetInstance().GetMerchantDescriptors(ZID);

            if (ds != null && ds.Tables.Count > 0)
            {
                string d_highrisk = "";
                string d_general = "";
                string d_default = "";

                // loop through each descritor to find the last type
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string descr = dr["Descriptor"].ToString();

                    MerchantDescriptorTypeID mdt = (MerchantDescriptorTypeID)CommonUtility.Util.if_i(dr["MerchantDescriptorTypeID"].ToString(), (int)MerchantDescriptorTypeID.Default); // default to general descriptor type

                    if (mdt == MerchantDescriptorTypeID.HighRisk)
                    {
                        d_highrisk = descr;
                    }
                    else if (mdt == MerchantDescriptorTypeID.General)
                    {
                        d_general = descr;
                    }
                    else if (mdt == MerchantDescriptorTypeID.Default)
                    {
                        d_default = descr;
                    }
                }


                if (!string.IsNullOrWhiteSpace(d_highrisk))
                {
                    // we value the high risk one first, so if found, then we set it.
                    final_descriptor = d_highrisk;
                }
                else if (!string.IsNullOrWhiteSpace(d_general))
                {
                    // otherwise get the general
                    final_descriptor = d_general;
                }
                else if (!string.IsNullOrWhiteSpace(d_default))
                {
                    // and lastly get the default.
                    final_descriptor = d_default;
                }
            }

            return final_descriptor;
        }

        public static void SaveMerchantCBAssocProgram(CBAssociationProgram association)
        {
            DataRisk.GetInstance().AddMerchantCBAssocProgram(association);
        }

        public static List<dynamic> GetMerchantAccessOfUser(Guid UserUID)
        {
            DataTable dt = DataMerchantApp.GetInstance().GetMerchantAccessHistory(new Hashtable { { "@UserUID", UserUID } });

            List<dynamic> li = new List<dynamic>();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    dynamic item = new ExpandoObject();

                    item.MerchantAppUID = Convert.ToString(dr["MerchantAppUID"]);
                    item.ZID = Convert.ToInt32(dr["ZID"]);
                    item.BusinessDBAName = Convert.ToString(dr["BusinessDBAName"]);
                    item.DateLastAccessed = Convert.ToDateTime(dr["DateLastAccessed"]);

                    li.Add(item);
                }
            }

            return li;
        }

        public static List<dynamic> GetMerchantAccessOfMerchant(Guid MerchantAppUID)
        {
            DataTable dt = DataMerchantApp.GetInstance().GetMerchantAccessHistory(new Hashtable { { "@MerchantAppUID", MerchantAppUID } });

            List<dynamic> li = new List<dynamic>();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    dynamic item = new ExpandoObject();

                    item.UserUID = Convert.ToString(dr["UserUID"]);
                    item.Username = Convert.ToString(dr["Username"]);
                    item.DateLastAccessed = Convert.ToDateTime(dr["DateLastAccessed"]);

                    li.Add(item);
                }
            }

            return li;
        }

        public static int InsertMerchantAccessHistory(Guid UserUID, Guid MerchantAppUID)
        {
            return DataMerchantApp.GetInstance().InsertMerchantAccessHistory(new Hashtable
            {
                {"@MerchantAppUID", MerchantAppUID},
                {"@UserUID", UserUID}
            });
        }

        public static List<MIDModification> GetMIDMigrations()
        {
            DataTable dt = DataMerchantApp.GetInstance().GetMIDMigrations();

            List<MIDModification> li = new List<MIDModification>();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    MIDModification item = new MIDModification();

                    item.ModifiedMerchantKey = dr["NewMerchantKey"].ToString();
                    item.ModifiedMID = dr["NewMID"].ToString();
                    item.ModifiedZID = dr["NewZID"].ToString();
                    item.OriginalMerchantKey = dr["OldMerchantKey"].ToString();
                    item.OriginalMID = dr["OldMID"].ToString();
                    item.OriginalZID = dr["OldZID"].ToString();
                    item.OldAchID = dr["OldAchID"].ToString();
                    item.NewAchID = dr["NewAchID"].ToString();

                    li.Add(item);
                }
            }

            return li;
        }

        public static List<Compliance> GetCRMList()
        {
            DataTable dt = DataCompliance.GetInstance().GetCRMList();

            List<Compliance> li = new List<Compliance>();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Compliance item = new Compliance();
                    item.CRMID = Convert.ToInt32(dr["CRMID"]);
                    item.CRMUID = dr["CRMUID"].ToString();
                    item.CRMName = dr["Name"].ToString();
                    item.CRMType = dr["Type"].ToString();
                    item.StatusUID = dr["StatusUID"].ToString();
                    item.Description = dr["Description"].ToString();
                    if (!dr["CertifiedDate"].ToString().Equals(string.Empty))
                        item.CertifiedDate = Convert.ToDateTime(dr["CertifiedDate"]);
                    item.AcceptTransactions = Convert.ToBoolean(dr["AcceptTransactions"].ToString());
                    item.EnableFlag = Convert.ToBoolean(dr["EnableFlag"].ToString());

                    li.Add(item);
                }
            }

            return li;
        }

        public static Zeus3DEData GetZeus3DEData(int Zid)
        {
            DataTable dt = DataMerchantApp.GetInstance().GetZeus3DEData(new Hashtable { { "@ZID", Zid } });

            Zeus3DEData zeus3deTenantInfo = new Zeus3DEData();

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                zeus3deTenantInfo.HighTicket = CommonUtility.Util.if_dec(dr["HighTicket"].ToString(), 0);
                zeus3deTenantInfo.AvgTicket = CommonUtility.Util.if_dec(dr["AvgTicket"].ToString(), 0);
                zeus3deTenantInfo.ApprovedVolume = CommonUtility.Util.if_dec(dr["ApprovedVolume"].ToString(), 0);
                zeus3deTenantInfo.NDXDay = CommonUtility.Util.if_i(dr["NDXDay"].ToString(), 0);
                zeus3deTenantInfo.AccountType = CommonUtility.Util.if_s(dr["CPCNP"].ToString());
                zeus3deTenantInfo.TotalApprovedVolume = CommonUtility.Util.if_dec(dr["TotalApprovedVolume"].ToString(), 0);
                zeus3deTenantInfo.RiskType = CommonUtility.Util.if_s(dr["RiskType"].ToString());

            }

            return zeus3deTenantInfo;
        }

        public static Zeus3DEStatus GetRecent3DEStatus(int Zid)
        {
            DataTable dt = DataMerchantApp.GetInstance().GetRecent3DEStatus(new Hashtable { { "@ZID", Zid } });

            Zeus3DEStatus zeus3deStatus = new Zeus3DEStatus();

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                zeus3deStatus.Zid = CommonUtility.Util.if_i(dr["zid"].ToString(), 0);
                zeus3deStatus.RequestID = CommonUtility.Util.if_i(dr["3derequestid"].ToString(), 0);
                zeus3deStatus.StatusCode = CommonUtility.Util.if_i(dr["3derequestStatuscode"].ToString(), 0);
                zeus3deStatus.DateCreated = CommonUtility.Util.if_date(dr["datecreated"].ToString(), System.DateTime.Now);
                zeus3deStatus.RunID = CommonUtility.Util.if_i(dr["runid"].ToString(), 0);
                zeus3deStatus.RequestMessage = CommonUtility.Util.if_s(dr["iswaitingfor3de"].ToString());
            }

            return zeus3deStatus;
        }

        //modified by chandra for PXP-2716: to get the aggregate volume fields from response table in the same procedure instead of making 2 DB calls
        public static DataSet GetZeusMultiLinkRefreshLog(int ZID)
        {
            DataSet ds = DataMerchantApp.GetInstance().GetZeusMultiLinkRefreshLog(new Hashtable { { "@ZID", ZID } });


            return ds;
        }
        /******** end of PXP-2716 **************/

        //Added by Koshlendra for PXP-2206: In Zeus if two or more users are editing a ZID at the same time , display a notification message
        /// <summary>
        /// Get the first user detail currently editing for ZID
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <returns>User detail editing ZID</returns>
        public static string GetFirstUserEditingForZID(string merchantappuid)
        {
            string firstUserdetail = string.Empty;
            string userEditingZID = DataMerchantApp.GetInstance().GetUserEditingForZID(merchantappuid);
            if (!string.IsNullOrWhiteSpace(userEditingZID))
            {
                string[] splitUserEditing = userEditingZID.Split(',');
                firstUserdetail = splitUserEditing[0];

            }
            return firstUserdetail;
        }


        /// <summary>
        /// Add user detail currently editing  for ZID
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <param name="userNameEditingZID"></param
        /// <returns></returns>
        public static void AddNewUserEditingForZID(string merchantAppUID, string newUserEditingZID)
        {
            string userEditingZID = DataMerchantApp.GetInstance().GetUserEditingForZID(merchantAppUID);
            if (string.IsNullOrWhiteSpace(userEditingZID))
                userEditingZID = newUserEditingZID;
            else
                userEditingZID = userEditingZID + "," + newUserEditingZID;
            DataMerchantApp.GetInstance().UpdateUserEditingForZID(merchantAppUID, userEditingZID);
        }

        /// <summary>
        /// Remove user detail currently editing  for ZID
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <param name="userNameEditingZID"></param
        /// <returns></returns>
        public static void RemoveUserEditingForZID(string merchantAppUID, string UserEditingZID)
        {
            string userEditingZID = string.Empty;
            string allUserEditingZID = DataMerchantApp.GetInstance().GetUserEditingForZID(merchantAppUID);
            if (!string.IsNullOrWhiteSpace(allUserEditingZID))
            {
                string[] splitUserEditing = allUserEditingZID.Split(',');
                foreach (string user in splitUserEditing)
                {
                    if (user.ToUpper() != UserEditingZID.ToUpper())
                    {
                        if (userEditingZID == string.Empty)
                            userEditingZID = user;
                        else
                            userEditingZID = userEditingZID + "," + user;
                    }

                }

            }
            DataMerchantApp.GetInstance().UpdateUserEditingForZID(merchantAppUID, userEditingZID);
        }

        /// <summary>
        /// Remove user detail currently editing  for ZID on LogOut
        /// </summary>        
        /// <param name="UserEditingZID"></param
        /// <returns></returns>
        public static void RemoveUserEditingForZIDOnLogOut(string UserEditingZID)
        {
            string userEditingZID = string.Empty;
            string appUIDForUserEditing = string.Empty;
            appUIDForUserEditing = DataMerchantApp.GetInstance().GetAppUIDForUserEditing(UserEditingZID);
            if (!string.IsNullOrWhiteSpace(appUIDForUserEditing))
            {
                string[] splitUIDs = appUIDForUserEditing.Split(',');
                foreach (string merchantAppUID in splitUIDs)
                {

                    RemoveUserEditingForZID(merchantAppUID, UserEditingZID);
                }

            }

        }
        /******** End of PXP-2206 **************/

        // Niranjan: PXP-4366 Move hard coded IPs into the Database.
        public DataTable GetWebHostValidIps()
        {
            return merchantdao.GetWebHostValidIps();
        }
        //PXP-8896 abarua//PXP-10067 abarua
        //Method to insert CRMConsentRequestLog
        public int SaveCRMConsentRequestLog(string NMITransID, string CRM, string UserCreated, string RequestData, string ResponseData)
        {
            return merchantdao.SaveCRMConsentRequestLog(NMITransID, CRM, UserCreated, RequestData, ResponseData);
        }
        //PXP-7866  Abarua


        /// <summary>
        /// Fady Massoud 
        /// PXP-16118 Development to ping Konnektive API
        /// </summary>
        /// <param name="CRMUID"></param>
        /// <returns></returns>
        public IEnumerable<long> GetCRMTransIDList(int TableID, string CRMUID)
        {
            return merchantdao.GetCRMTransIDList(TableID, CRMUID);
        }

        /// <summary>
        /// Fady Massoud 
        /// PXP-16118 Development to ping Konnektive API
        /// </summary>
        /// <param name="CRMUID"></param>
        /// <param name="NMITransID"></param>
        /// <param name="IsSuccess"></param>
        /// <param name="HttpStatusCode"></param>
        /// <param name="RequestData"></param>
        /// <param name="ResponseData"></param>
        /// <param name="UserModified"></param>
        /// <returns></returns>
        public bool UpdateCRMConsentLog(int TableID, string CRMUID, long NMITransID, bool IsSuccess, int HttpStatusCode, string RequestData, string ResponseData, string UserModified)
        {
            return merchantdao.UpdateCRMConsentLog(TableID, CRMUID, NMITransID, IsSuccess, HttpStatusCode, RequestData, ResponseData, UserModified);
        }

        //Method to insert NMIMerchantAPIResponse
        public int SaveNMIMerchantAPIResponse(string MerchantID, string APIType, string RequestString, string ResponseString)
        {
            return merchantdao.SaveNMIMerchantAPIResponse(MerchantID, APIType, RequestString, ResponseString);
        }
        //PXP-7866  Abarua
        //Method to insert NMIMerchantAPIResponse
        public int SaveNMIMerchantAPI(MerchantApp app)
        {
            return merchantdao.SaveNMIMerchantAPI(app);
        }

        //For PXP-8896 - Added by abarua
        public string PhoneFormat(string phone_number)
        {
            return CommonUtility.Formatting.phone_format_with_ext(CommonUtility.Formatting.ePhoneFormat.dashes, CommonUtility.Util.GetNumbersFromString(phone_number));
        }

        //Added by Koshlendra for PXP-9145:Ability to generate and review High Risk Merchant registration request for Mastercardconnect start 
        /// <summary>
        /// Get the MasterMRP Merchant ID for same MLE
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <returns>ZID which have MasterMRP true</returns>
        public  string GetMasterMRPZIDForSameMLEandTaxID(string merchatAppID, string businessTaxID, bool masterVIRPChecked = false)
        {
            string masterMRPZID = string.Empty;
            Hashtable prms = new Hashtable();
            DataMerchantApp data = new DataMerchantApp();
            prms.Add("@MerchantAppID", Convert.ToInt32(merchatAppID));
            prms.Add("@BusinessTaxID", businessTaxID); 
            prms.Add("@MasterVIRPChecked", masterVIRPChecked);
            masterMRPZID = merchantdao.GetMasterMRPZIDForSameMLEandTaxID(prms); 

            return masterMRPZID;
        } 
        //Start Code added for PXP-15978
        public int UpdateMerchantAppPXP(MerchantApp agreement)
        {
            return merchantdao.UpdateMerchantAppPXP(agreement);
        }
        //End Code added for PXP-15978
        public void UpdateCBXcaliberMID_ByUser(Hashtable prms)
        {
            merchantdao.UpdateCBXcaliberMID_ByUser(prms);
        }

        public bool HasSpecificRole(string roleID, IDictionary<string, UserRole> roles)
        {
            bool _exist = false;
            foreach (var _item in roles)
            {
                if (_item.Value.RoleID.ToUpper() == roleID) //  Role ID
                {
                    _exist = true;
                    break;
                }
            }
            return _exist;
        }

        //Ani DM-5044
        public static Dictionary<string, string> GetSecretKeyList() 
        {
            CommonUtility.Crypto crypto = new CommonUtility.Crypto();
            DataTable dt = DataMerchantApp.GetInstance().GetSecretKeys();

            Dictionary<string, string> di = new Dictionary<string, string>();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    di.Add(dr["FrontendGateway"].ToString(), crypto.Decrypt(dr["SecretKey"].ToString()).ToUpper());
                }
            }

            return di;
        }
        public bool UpdateUserEmailAsMerchant(string UserName, string HookTableKeyUID)
        {
            return merchantdao.UpdateUserEmailAsMerchant(UserName, HookTableKeyUID);
        }

        //Ani: DM-5755
        public bool UpdateVendorMerchants(int vendorID, string merchantID)
        {
            return merchantdao.UpdateVendorMerchants(vendorID, merchantID);
        }
    }
}
