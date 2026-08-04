using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data.SqlClient;
using System.Diagnostics;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.IO;
using System.Configuration;
using PaymentXP.BusinessObjects.Logging;

namespace PaymentXP.Facade
{
    public class AchTransactionFacade
    {
        public static ILogging Log = new Log();
        private string _RequestID = string.Empty;

        DataAchTransaction transactiondao = DataAccess.DataAchTransactionDao;
        DataMerchantApp merchantdao = DataAccess.DataMerchantAppDao;
      
        private const string ACH_SUSPEND_MSG = "We apologize for any inconvenience, but we are unable to accept your ACH/Check payment at this time. Please contact Customer Service at 877 676-1546 and select option 5 for more information.";

        public AchTransactionFacade()
        {

        }

        public AchTransactionFacade(string reqId)
        {
            this._RequestID = reqId;
        }

        public AchTransaction GetACHTransaction(AchTransaction ach)
        {
            Log.InfoFormat("[{0}] Retrieving ACH transaction......", this._RequestID);
            Log.InfoFormat("[{0}] Authenticating ZID [{1}]......", this._RequestID, ach.MerchantID);

            AchTransaction trans = new AchTransaction();
            ach.Merchant = merchantdao.GetMerchantApp(Int32.Parse(ach.MerchantID), ach.MerchantKey);

            bool perform = ach.Merchant != null;

            merchantdao.LogMerchantAuth(ach.MerchantID, ach.MerchantKey, ach.MerchantIP, ach.OriginID.ToString(), perform);

            Log.InfoFormat("[{0}] ZID [{1}] Authenticated: {2}", this._RequestID, ach.MerchantID, perform);

            if (perform)
            {
                Log.InfoFormat("[{0}] Retrieving ACH Trans [ID={1}], [RefNumber={2}]......", this._RequestID, ach.TransID, ach.ReferenceNumber);

                if (ach.TransID > 0)
                {
                    trans = transactiondao.GetAchTransaction(ach.MerchantID, ach.TransID);
                }
                else if (!string.IsNullOrWhiteSpace(ach.ReferenceNumber))
                {
                    Hashtable prms = new Hashtable();
                    prms.Add("@MerchantID", ach.MerchantID);
                    prms.Add("@RefID", ach.ReferenceNumber);

                    trans = transactiondao.FillACHTransaction(prms);
                }
            }

            if (trans != null)
            {
                Log.InfoFormat("[{0}] ACH Trans [ID={1}] retrieved.", this._RequestID, trans.TransID);

                trans.TransactionResponse.Success = 1;
                trans.TransactionResponse.TransID = trans.TransID.ToString();
                trans.TransactionResponse.CustomerName = trans.CustomerName;
                trans.TransactionResponse.CustomerID = trans.CustomerID;
                trans.TransactionResponse.BillingFirstName = trans.BillingFirstName;
                trans.TransactionResponse.BillingLastName = trans.BillingLastName;
                trans.TransactionResponse.BillingAddress = trans.BillingAddress;
                trans.TransactionResponse.BillingCity = trans.BillingCity;
                trans.TransactionResponse.BillingState = trans.BillingState;
                trans.TransactionResponse.BillingZip = trans.BillingZip;
                trans.TransactionResponse.BillingCountry = trans.BillingCountry;
                trans.TransactionResponse.BillingPhone = trans.BillingPhone;
                trans.TransactionResponse.BillingFax = trans.BillingFax;
                trans.TransactionResponse.BillingEmail = trans.BillingEmail;
                trans.TransactionResponse.AccountNumber = DataLayer.Right("    " + trans.AccountNumber, 4);
                trans.TransactionResponse.RoutingNumber = trans.RoutingNumber;
                trans.TransactionResponse.Amount = trans.Amount;

                trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;

                trans.TransactionResponse.CustomInfo1 = trans.CustomInfo1;
                trans.TransactionResponse.CustomInfo2 = trans.CustomInfo2;
                trans.TransactionResponse.CustomInfo3 = trans.CustomInfo3;
                trans.TransactionResponse.CustomInfo4 = trans.CustomInfo4;
                trans.TransactionResponse.CustomInfo5 = trans.CustomInfo5;
                trans.TransactionResponse.CustomInfo6 = trans.CustomInfo6;
                trans.TransactionResponse.CustomInfo7 = trans.CustomInfo7;
                trans.TransactionResponse.CustomInfo8 = trans.CustomInfo8;
                trans.TransactionResponse.CustomInfo9 = trans.CustomInfo9;
                trans.TransactionResponse.CustomInfo10 = trans.CustomInfo10;
                trans.TransactionResponse.CustomInfo11 = trans.CustomInfo11;
                trans.TransactionResponse.CustomInfo12 = trans.CustomInfo12;
                trans.TransactionResponse.CustomInfo13 = trans.CustomInfo13;
                trans.TransactionResponse.CustomInfo14 = trans.CustomInfo14;
                trans.TransactionResponse.CustomInfo15 = trans.CustomInfo15;
                trans.TransactionResponse.CustomInfo16 = trans.CustomInfo16;
                trans.TransactionResponse.CustomInfo17 = trans.CustomInfo17;
                trans.TransactionResponse.CustomInfo18 = trans.CustomInfo18;
                trans.TransactionResponse.CustomInfo19 = trans.CustomInfo19;
                trans.TransactionResponse.CustomInfo20 = trans.CustomInfo20;
                trans.TransactionResponse.TransStatusID = trans.StatusID;
                trans.TransactionResponse.VoidDate = trans.VoidDate;
                trans.TransactionResponse.TransTypeID = trans.TransTypeID;

                Log.InfoFormat("[{0}] ACH Trans [ID={1}] actions available: '{2}'", this._RequestID, trans.TransID, trans.Action);

                if (trans.Action.Trim().Length > 5)
                {
                    trans.TransactionResponse.Action = "";
                    Log.InfoFormat("[{0}] ACH Trans [ID={1}] actions set to ''", this._RequestID, trans.TransID);
                }
                else
                {
                    trans.TransactionResponse.Action = trans.Action.Replace("P", "");
                }
            }
            else
            {
                Log.ErrorFormat("[{0}] Unable to retrieve ACH transaction: Transaction does not exist.", this._RequestID);

                trans = new AchTransaction();
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = "TRANSACTION DOES NOT EXISTS";
            }

            return trans;
        }

        public DataSet GetTransactionSummaryDS(Hashtable prms)
        {
            return transactiondao.GetTransactionSummaryDS(prms);
        }

        public DataSet GetTransactionSummary2DS(Hashtable prms)
        {
            return transactiondao.GetTransactionSummary2DS(prms);
        }

        public bool AddTransactionResubmit(AchTransaction trans)
        {
            bool perform = transactiondao.AddTransactionResubmit(trans);

            return perform;
        }

        public bool AddTransactionResubmit(ref long NewTransID, long OrigTransID)
        {
            return transactiondao.AddTransactionResubmit(ref NewTransID, OrigTransID);
        }

        public bool AddTransactionCredit(AchTransaction trans)
        {
            bool perform = transactiondao.AddTransactionCredit(trans);

            if (perform)
            {
                transactiondao.AddTransactionDetails(trans);
                EmailReceipts(trans); //email receipt for successful transactions
            }

            return perform;
        }

        public bool VoidTransaction(long TransID)
        {
            return transactiondao.VoidTransaction(TransID);
        }

        public ACHTransactionWS GetTransactionWS(ACHTransactionWS trans)
        {
            Hashtable prms = new Hashtable();



            bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);
            ACHTransactionWS check = transactiondao.GetAchTransactionWS(trans.MerchantID, trans.TransID);

            if (check != null && check.ReturnID > 0)
            {

                AchReturn rtn = transactiondao.GetAchReturn(check.MerchantID, check.ReturnID);

                if (rtn != null)
                {
                    check.ReturnReasonCode = rtn.ReasonCode;
                    check.ReturnReasonDesc = rtn.ReasonDesc;
                    check.ReturnDate = rtn.ReturnDate;
                }
            }

            return check;


        }

        public bool VoidCreditCheck(AchTransaction trans)
        {
            Hashtable prms = new Hashtable();

            bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);

            if (perform)
            {
                AchTransaction t = transactiondao.GetAchTransaction(trans.MerchantID, trans.TransID);

                if (t != null)
                {
                    if (t.Action.Trim() == "C" || t.Action.Trim() == "V")
                    {
                        trans.TransactionResponse.Success = 1;
                        trans.TransactionResponse.Status = t.Action.Trim();
                        perform = true;
                    }
                    else
                    {
                        trans.TransactionResponse.Success = 3;
                        trans.TransactionResponse.Message = "CANNOT VOID OR CREDIT TRANSACTION.";
                        perform = false;
                    }
                }
                else
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "CANNOT FIND TRANSACTION.";
                    perform = false;
                }
            }

            return perform;

        }

        public bool UpdateRecurringStatus(long TransID, bool IsEnbled)
        {
            return transactiondao.UpdateRecurringStatus(TransID, IsEnbled);
        }

        public AchTransaction GetRecurringAchTransaction(string MerchantID, long RecurID)
        {
            return transactiondao.GetRecurringAchTransaction(MerchantID, RecurID);
        }

        public IList<AchTransaction> GetRecurringAchTransactions(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetRecurringAchTransactions(MerchantID, prms);
        }

        public IList<GenericListItem> GetReturnReasons(Hashtable prms)
        {
            return transactiondao.GetReturnReasons(prms);
        }

        public IList<GenericListItem> GetStatus(Hashtable prms)
        {
            return transactiondao.GetStatus(prms);
        }

        public DataSet GetRecurringAchTransactionsDS(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetRecurringAchTransactionsDS(MerchantID, prms);
        }

        public AchTransaction GetAchTransaction(string MerchantID, long TransID)
        {
            return transactiondao.GetAchTransaction(MerchantID, TransID);
        }

        public AchReturn GetAchReturn(string MerchantID, long ReturnID)
        {
            return transactiondao.GetAchReturn(MerchantID, ReturnID);
        }

        public AchPresetTransaction GetAchPreset(string MerchantID, long WalletID)
        {
            return transactiondao.GetAchPreset(MerchantID, WalletID);
        }

        public DataSet GetAchTransactions(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetAchTransactions(MerchantID, prms);
        }

        public DataSet GetAchJournals(int AchID, Hashtable prms)
        {
            return transactiondao.GetAchJournals(AchID, prms);
        }

        public DataSet GetAchPresets(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetAchPresets(MerchantID, prms);
        }

        public DataSet GetAchPresetHistory(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetAchPresetHistory(MerchantID, prms);
        }

        public DataSet GetPendingAchPresets(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetPendingAchPresets(MerchantID, prms);
        }

        public DataSet GetAchReturns(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetAchReturns(MerchantID, prms);
        }

        public DataSet GetAchBatches(Hashtable prms)
        {
            return transactiondao.GetAchBatches(prms);
        }

        public bool CreditTransactionWS(AchTransaction trans)
        {
            Log.InfoFormat("[{0}] Authenticating ZID [{1}]......", this._RequestID, trans.MerchantID);

            //bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);
            trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
            bool perform = trans.Merchant != null;

            merchantdao.LogMerchantAuth(trans.MerchantID, trans.MerchantKey, trans.MerchantIP, trans.OriginID.ToString(), perform);

            Log.InfoFormat("[{0}] ZID [{1}] Authenticated: {2}", this._RequestID, trans.MerchantID, perform);

            if (!perform)
            {
                trans.TransactionResponse.Success = 0;
                trans.TransactionResponse.Message = "INVALID MERCHANT ID OR KEY";
            }
            else
            {
                Log.InfoFormat("[{0}] Issuing ACH Refund......", this._RequestID);

                perform = transactiondao.CreditTransactionWS(trans);

                Log.InfoFormat("[{0}] ACH Refund [TransID={1}] issued: {2}", this._RequestID, trans.TransID, perform);

                if (perform)
                {
                    EmailReceipts(trans);
                }
            }

            return perform;
        }

        public bool AddTransaction(AchTransaction trans)
        {
            Log.InfoFormat("[{0}] Authenticating ZID [{1}]......", this._RequestID, trans.MerchantID);

            int zid = Int32.Parse(trans.MerchantID);
            trans.Merchant = merchantdao.GetMerchantApp(zid, trans.MerchantKey);

            bool perform = trans.Merchant != null;

            merchantdao.LogMerchantAuth(trans.MerchantID, trans.MerchantKey, trans.MerchantIP, trans.OriginID.ToString(), perform);

            Log.InfoFormat("[{0}] ZID [{1}] Authenticated: {2}", this._RequestID, trans.MerchantID, perform);

            if (perform && trans.OriginID == 32)
                perform = InitACHRebillTransaction(trans);
            
            if (perform)
            {
                perform = ACHGatewayEnabled(trans);

                if (perform)
                {
                    Log.InfoFormat("[{0}] Validating ACH transaction......", this._RequestID);
                    //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions start
                  trans.Merchant= UpdateShippingInfotoApp(trans.Merchant);
                  //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions end

                    perform = trans.Validate();
                }
            }

            Log.InfoFormat("[{0}] ACH transaction valid: {1}", this._RequestID, perform);

            if (perform)
            {
                //Check if customer exists
                if (trans.CustomerID != null)
                {
                  if (trans.CustomerID.Trim() != string.Empty)
                    {
                        Log.InfoFormat("[{0}] Retrieving Customer ID [{1}]......", this._RequestID, trans.CustomerID);

                        Hashtable prms = new Hashtable();
                        prms.Add("@MerchantAppUID", trans.MerchantUID);
                        prms.Add("@CustomerID", trans.CustomerID.Trim());

                        Customer cust = merchantdao.GetCustomer(prms);

                        if (cust != null)
                        {
                            Log.InfoFormat("[{0}] Customer ID [{1}] retrieved.", this._RequestID, trans.CustomerID);

                            if (trans.AccountNumber.Contains("*"))
                            {
                                trans.AccountNumber = cust.AccountNumber;
                                Log.InfoFormat("[{0}] Account number from Customer ID [{1}] assigned to transaction.", this._RequestID, trans.CustomerID);
                            }

                            perform = true;
                        }
                        else
                        {
                            Log.ErrorFormat("[{0}] Customer ID [{1}] does not exist.", this._RequestID, trans.CustomerID);

                            trans.TransactionResponse.Success = 3;
                            trans.TransactionResponse.Message = "CUSTOMERID DOES NOT EXISTS";
                            perform = false;
                        }
                    }
                }
            }

            if (perform)
            {
                Log.InfoFormat("[{0}] Validating account number......", this._RequestID);

                if (CommonUtility.Util.GetNumbersFromString(trans.AccountNumber) != trans.AccountNumber)
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "INVALID ACCOUNT NUMBER";

                    perform = false;
                }

                Log.ErrorFormat("[{0}] Account number valid: {1}", this._RequestID, perform);
            }

            if (perform)
            {
                switch (trans.TransTypeID)
                {
                    case TransTypeID.ACHCheckingCredit:
                    case TransTypeID.ACHSavingsCredit:

                        if (!trans.Merchant.AllowCredits)
                        {
                            Log.ErrorFormat("[{0}] ZID [{1}] is not configured to issue ACH credits", this._RequestID, zid);

                            trans.TransactionResponse.Success = 3;
                            trans.TransactionResponse.Message = "CREDITS NOT ALLOWED.";
                            perform = false;
                        }

                        break;

                    case TransTypeID.ACHCheckingDebit:
                    case TransTypeID.ACHSavingsDebit:
                    case TransTypeID.ACHCheckingPreAuth:
                    case TransTypeID.ACHSavingsPreAuth:

                        if (!trans.Merchant.AllowSales)
                        {
                            Log.ErrorFormat("[{0}] ZID [{1}] is not configured to process ACH debits", this._RequestID, zid);

                            trans.TransactionResponse.Success = 3;
                            trans.TransactionResponse.Message = "SALES NOT ALLOWED.";
                            perform = false;
                        }

                        break;
                }
            }

            if (perform)
            {
                Log.InfoFormat("[{0}] Adding ACH transaction......", this._RequestID);

                perform = transactiondao.AddTransaction(trans);

                if (perform)
                {
                    Log.InfoFormat("[{0}] ACH transaction [ID={1}] added", this._RequestID, trans.TransID);

                    bool filterHit = false;

                    if (trans.Merchant.ACHGuardOn && trans.Merchant.ACHRuleSets.Count > 0)
                    {
                        //execute ACH Guard filters
                        filterHit = ExecuteACHGuardRules(trans);

                        Log.InfoFormat("[{0}] Logging ACH Guard responses.....", this._RequestID);

                        //write the filters that hit for ACH Guard
                        DataCreditCardTransaction.GetInstance().LogFraudXPResponse(trans);

                        Log.InfoFormat("[{0}] Adding ACH Guard transaction.....", this._RequestID);

                        //write to FraudXPTransactions
                        DataCreditCardTransaction.GetInstance().AddFraudXPTransaction(trans, FraudXPEmailTo.NONE, 0, FraudXPPaymentType.ACH, false, !filterHit);

                        Log.InfoFormat("[{0}] ACH Guard filter hit: {1}", this._RequestID, filterHit);
                    }

                    Log.InfoFormat("[{0}] Adding transaction details......", this._RequestID);

                    transactiondao.AddTransactionDetails(trans);

                    //do not send a receipt if the ACH transaction was decline or placed in review by ACH Guard
                    if (!filterHit)
                    {
                        EmailReceipts(trans); //email receipt for successful transactions
                    }

                    Log.InfoFormat("[{0}] ACH transaction [ID={1}] processing complete.", this._RequestID, trans.TransID);
                }
            }

            return perform;
        }

        private bool ExistsInMBWhiteList(int zid)
        {
            bool ret = false;
            try
            {
                foreach (string str in CommonUtility.Util.Explode(CommonUtility.Util.if_s(ConfigurationManager.AppSettings["ZID_LIST_MicroBilt"]), new char[] { ',' }))
                {
                    int myzid = CommonUtility.Util.if_i(str, 0);

                    if (myzid > 0 && zid == myzid)
                    {
                        ret = true;
                        break;
                    }
                }
            }
            catch
            {
                ret = false;
            }

            return ret;
        }

        public void EmailReceipts(AchTransaction trans)
        {
            try
            {
                Log.InfoFormat("[{0}] Processing ACH email receipts for ACH trans [ID={1}]......", this._RequestID, trans.TransID);

                int MerchantID = int.Parse(trans.MerchantID);

                Log.InfoFormat("[{0}] Retrieving receipt configuration ZID [{1}]......", this._RequestID, trans.MerchantID);

                ReceiptConfiguration receiptConfiguration = DataReceiptConfiguration.GetActiveReceiptConfiguration(MerchantID);

                bool enabledCopyToCustomer = false;
                bool enabledCopyToMerchant = false;

                if (receiptConfiguration != null)
                {
                    Log.InfoFormat("[{0}] Receipt configuration [ID={1}] retrieved.", this._RequestID, receiptConfiguration.ReceiptConfigurationID);

                    enabledCopyToCustomer = (receiptConfiguration != null) ? receiptConfiguration.EnableCopyToCustomer : false;
                    enabledCopyToMerchant = (receiptConfiguration != null) ? receiptConfiguration.EnableCopyToMerchant : false;

                    Log.InfoFormat("[{0}] Enable ACH Receipt for Merchant: {1}", this._RequestID, enabledCopyToMerchant);
                    Log.InfoFormat("[{0}] Enable ACH Receipt for Customer: {1}", this._RequestID, enabledCopyToCustomer);

                    if ((trans.TransTypeID == TransTypeID.ACHSavingsDebit || trans.TransTypeID == TransTypeID.ACHCheckingDebit) && trans.StatusID == 4) //closed status and debit transtype
                    {
                        enabledCopyToCustomer = receiptConfiguration.EnableCreditToCustomer;
                        enabledCopyToMerchant = receiptConfiguration.EnableCreditToMerchant;

                        Log.InfoFormat("[{0}] Enable Credit ACH Receipt for Merchant: {1}", this._RequestID, receiptConfiguration.EnableCreditToMerchant);
                        Log.InfoFormat("[{0}] Enable Credit ACH Receipt for Customer: {1}", this._RequestID, receiptConfiguration.EnableCreditToCustomer);

                    }
                    else if (!string.IsNullOrWhiteSpace(trans.VoidDate))
                    {
                        enabledCopyToCustomer = false;//receiptConfiguration.EnableVoidToCustomer;
                        enabledCopyToMerchant = false;//receiptConfiguration.EnableVoidToMerchant;

                        Log.InfoFormat("[{0}] Disabled Copy to Customer and Merchant for Void ACH transaction", this._RequestID);

                    }
                    else if (trans.StatusID == 19) //decline status
                    {
                        enabledCopyToCustomer = receiptConfiguration.EnableDeclinedToCustomer;
                        enabledCopyToMerchant = receiptConfiguration.EnableDeclinedToMerchant;

                        Log.InfoFormat("[{0}] Enable Declined ACH Receipt for Merchant: {1}", this._RequestID, receiptConfiguration.EnableDeclinedToMerchant);
                        Log.InfoFormat("[{0}] Enable Declined ACH Receipt for Customer: {1}", this._RequestID, receiptConfiguration.EnableDeclinedToCustomer);
                    }
                }

                bool isValidEmail = CommonUtility.Util.IsValidEmail(trans.SendUserEmail.Trim());

                string MerchantDBA = string.Empty;

                if (trans.Merchant != null)
                    MerchantDBA = string.IsNullOrWhiteSpace(trans.Merchant.BusinessDBAName) ? string.Empty : trans.Merchant.BusinessDBAName + " | ";

                //if (trans.SendEmail || trans.Merchant.ReceiptEmailCustomer || trans.Merchant.ReceiptEmailMerchant || trans.SendUserEmail.Trim().Length > 0) //determine if need to send email
                if (trans.SendEmail || enabledCopyToCustomer || enabledCopyToMerchant || isValidEmail) //determine if need to send email
                {
                    AchTransaction ach = GetAchTransaction(trans.MerchantID, trans.TransID);

                    string from = Constants.GLOBAL_EMAIL_FROM_ADDRESS;

                    if (trans.Merchant != null && trans.Merchant.PrivateLabelUID.ToUpper() == "FB6636ED-3131-43C0-B1F5-8EE03BF67011")
                    {
                        from = trans.Merchant.PLEmail;

                        Log.InfoFormat("[{0}] Private labeled from email set to '{1}'", this._RequestID, from);
                    }

                    string refNum = string.Empty;

                    if (!string.IsNullOrWhiteSpace(ach.ReferenceNumber))
                    {
                        refNum = ", Ref #: " + ach.ReferenceNumber.Trim();
                    }

                    string subject = string.Format("{0}Payment Receipt #{1}{2}", MerchantDBA, ach.TransID, refNum);

                    //Email receipt to customer
                    //if ((trans.SendEmail || trans.Merchant.ReceiptEmailCustomer) && !string.IsNullOrEmpty(trans.Email))
                    if ((trans.SendEmail && enabledCopyToCustomer) && CommonUtility.Util.IsValidEmail(trans.BillingEmail))
                    {
                        Log.InfoFormat("[{0}] Generating customer receipt email to '{1}'", this._RequestID, trans.BillingEmail);

                        string html = GetReceipt(trans.Merchant, ach);

                        Log.InfoFormat("[{0}] Customer receipt email generated, sending email to '{1}'", this._RequestID, trans.BillingEmail);

                        MerchantFacade.SendEmail(subject, "", html, from, trans.BillingEmail, "", "", new Hashtable(), trans.Merchant.MerchantAppUID, "Admin");

                        Log.InfoFormat("[{0}] Customer receipt email sent to customer at '{1}'", this._RequestID, trans.BillingEmail);
                    }

                    //Email receipt to merchant
                    //if (trans.Merchant.ReceiptEmailMerchant && !string.IsNullOrEmpty(trans.Merchant.BusinessEmailAddress))
                    if (receiptConfiguration != null && enabledCopyToMerchant)
                    {
                        Log.InfoFormat("[{0}] Generating merchant receipt email to '{1}'", this._RequestID, receiptConfiguration.MerchantEmailCsvTo);

                        string html = GetReceipt(trans.Merchant, ach);

                        Log.InfoFormat("[{0}] Merchant receipt email generated, sending email to '{1}'", this._RequestID, receiptConfiguration.MerchantEmailCsvTo);

                        MerchantFacade.SendEmail(subject, "", 
                                                html,  
                                                receiptConfiguration.MerchantEmailCsvFrom,
                                                receiptConfiguration.MerchantEmailCsvTo,
                                                receiptConfiguration.MerchantEmailCsvCc,
                                                receiptConfiguration.MerchantEmailCsvBcc, 
                                                new Hashtable(), 
                                                trans.Merchant.MerchantAppUID, 
                                                "Admin");

                        Log.InfoFormat("[{0}] Merchant receipt email sent to merchant at '{1}'", this._RequestID, receiptConfiguration.MerchantEmailCsvTo);
                    }

                    //Email receipt to user
                    if (isValidEmail)
                    {
                        Log.InfoFormat("[{0}] Generating user receipt email to '{1}'", this._RequestID, trans.SendUserEmail);

                        string html = GetReceipt(trans.Merchant, ach);

                        Log.InfoFormat("[{0}] User receipt email generated, sending email to '{1}'", this._RequestID, trans.SendUserEmail);

                        MerchantFacade.SendEmail(subject, "", html, from, trans.SendUserEmail, "", "", new Hashtable(), trans.Merchant.MerchantAppUID, "Admin");

                        Log.InfoFormat("[{0}] User receipt email sent to user at '{1}'", this._RequestID, trans.SendUserEmail);
                    }
                }
            }
            catch(Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} has occurred while sending an email receipt: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);
            }

        }

        public string GetReceipt(MerchantApp app, AchTransaction tran)
        {
            string html = string.Empty;

            try
            {
                string templateName = string.Empty;

                switch (tran.TransTypeID)
                {                      
                    case TransTypeID.ACHCheckingDebit:
                    case TransTypeID.ACHSavingsDebit:                    
                        templateName = "ACHReceiptTemplate_V1";
                        break;
                    case TransTypeID.ACHCheckingCredit:
                    case TransTypeID.ACHSavingsCredit:
                        templateName = "ACHReceiptTemplateCredit";
                        break;
                    default:
                        templateName = "ACHReceiptTemplate_V1";
                        break;
                }

                Log.InfoFormat("[{0}] Retrieving email template '{2}' for ACH trans[ID={1}]......", this._RequestID, tran.TransID, templateName);
                
                MPSEmailTemplate Template = DataMPSEmailTemplate.Instance.GetTemplate(templateName);

                Log.InfoFormat("[{0}] Creating email content......", this._RequestID);

                html = string.Format(Template.Content,
                                    app.BusinessDBAName,
                                    app.BusinessAddress,
                                    string.Concat(app.BusinessCity, ", ", app.BusinessState, " ", app.BusinessZip),
                                    app.CustomerServicePhone,                    
                                    tran.PostedDate.ToString("MM/dd/yyyy hh:mm:ss tt"),
                                    tran.NextProcessDate,
                                    tran.GetShortTransTypeDesc(),
                                    tran.TransID.ToString(),
                                    tran.BankAccountType.ToString(),
                                    string.Concat("********", CommonFunctions.Right(tran.MaskedAccountNumber, 4)),
                                    tran.RoutingNumber,
                                    tran.AccountName,
                                    tran.Amount.ToString("c"),
                                    tran.ReferenceNumber,
                                    tran.PurchaseCode                                    
                                    );

                Log.InfoFormat("[{0}] Email content created", this._RequestID);
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} has occurred while creating email receipt: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);
            }

            return html;
        }

        public bool AddPreset(AchPresetTransaction trans)
        {

            bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);

            if (perform)
            {
                //Check if customer exists
                if (trans.CustomerID.Trim() != string.Empty)
                {
                    Hashtable prms = new Hashtable();
                    prms.Add("@MerchantAppUID", trans.MerchantUID);
                    prms.Add("@CustomerID", trans.CustomerID.Trim());

                    Customer cust = merchantdao.GetCustomer(prms);

                    if (cust != null)
                    {
                        perform = true;
                    }
                    else
                    {
                        trans.TransactionResponse.Success = 3;
                        trans.TransactionResponse.Message = "CUSTOMERID DOES NOT EXISTS.";
                        perform = false;
                    }
                }
            }

            if (perform)
            {
                perform = ACHGatewayEnabled(trans);

                if (perform)
                perform = trans.Validate();
            }

            if (perform)
            {
                perform = transactiondao.AddPreset(trans);
            }

            return perform;
        }

        public bool ProcessPreset(AchPresetTransaction trans)
        {

            Hashtable prms = new Hashtable();

            bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);


            if (perform)
            {
                prms.Add("@MerchantID", trans.MerchantID);
                SqlDataReader dr = merchantdao.GetMerchantAchID(prms);

                if (dr.Read())
                {
                    trans.AchID = DataLayer.Field2Int(dr["AchID"]);
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "CANNOT FIND MERCHANT.";
                    perform = false;
                }
                dr.Close();
            }

            if (perform)
            {
                AchPresetTransaction preset = transactiondao.GetAchPreset(trans.MerchantID, trans.TransID);

                if (preset != null)
                {
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "CANNOT FIND PRESET ID.";
                    perform = false;
                }

            }

            if (perform)
            {
                perform = transactiondao.UpdatePresetAmount(trans);

                if (perform)
                {
                    perform = transactiondao.ProcessWalletWS(trans);

                    if (!perform)
                    {
                        trans.TransactionResponse.Success = 3;
                        trans.TransactionResponse.Message = "FAILED TO PROCESS PRESET.";
                    }
                }
                else
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "FAILED TO UPDATE PRESET AMOUNT.";
                }

            }

            return perform;
        }

        public bool AddCustomerACH(AchTransaction trans)
        {

            Hashtable prms = new Hashtable();
           
            trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
            bool perform = trans.Merchant != null;

            merchantdao.LogMerchantAuth(trans.MerchantID, trans.MerchantKey, trans.MerchantIP, trans.OriginID.ToString(), perform);

            //perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);
            perform = ACHGatewayEnabled(trans);

            if (perform)
            {
                prms.Add("@MerchantID", trans.MerchantID);
                prms.Add("@CustomerID", trans.CustomerID);

                Customer cust = merchantdao.GetCustomer(prms);

                if (cust == null)
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "CUSTOMERID DOES NOT EXISTS.";
                    perform = false;
                }

                if (perform && string.IsNullOrWhiteSpace(cust.AccountNumber))
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "ACCOUNT NUMBER IS EMPTY.";
                    perform = false;
                }

                if (perform && string.IsNullOrWhiteSpace(cust.RoutingNumber))
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "ROUTING NUMBER IS EMPTY.";
                    perform = false;
                }
            }

            // i know what you're thinking.. why not just call trans.Validate()? that performs useful checking on the amount as well.
            // but it will always return false because it will not have valid routing and account information.. because we do that
            // on the SP level. so for now, we'll just validate the amount.
            if (perform && trans.Amount < 0)
            {
                trans.TransactionResponse.Success = 0;
                trans.TransactionResponse.Message = "AMOUNT MUST BE GREATER THAN $0.00.";
                perform = false;
            }

            if (perform)
            {
                perform = transactiondao.AddCustomerACH(trans);
            }

            if (perform)
            {
                transactiondao.AddTransactionDetails(trans);
                EmailReceipts(trans); //email receipt for successful transactions
            }

            return perform;

        }

        public bool AddCustomerFee(AchTransaction trans)
        {

            Hashtable prms = new Hashtable();

            bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);

            if (perform)
            {
                prms.Add("@MerchantID", trans.MerchantID);
                prms.Add("@CustomerID", trans.CustomerID);

                Customer cust = merchantdao.GetCustomer(prms);


                if (cust == null)
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "CUSTOMERID DOES NOT EXISTS.";
                    perform = false;
                }

            }

            if (perform)
            {
                perform = transactiondao.AddCustomerFee(trans);
            }

            return perform;

        }

        public bool VoidTransaction(AchTransaction trans)
        {

            Hashtable prms = new Hashtable();
            AchTransaction t = null;

            //bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);
            trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
            bool perform = trans.Merchant != null;

            merchantdao.LogMerchantAuth(trans.MerchantID, trans.MerchantKey, trans.MerchantIP, trans.OriginID.ToString(), perform);

            if (perform)
            {
                t = transactiondao.GetAchTransaction(trans.MerchantID, trans.TransID);

                if (t != null)
                {
                    if (t.StatusID == 0 || t.StatusID == 33)
                    {
                        perform = true;
                    }
                    else
                    {
                        trans.TransactionResponse.Success = 3;
                        trans.TransactionResponse.Amount = t.Amount;
                        trans.TransactionResponse.TransID = t.TransID.ToString();
                        trans.TransactionResponse.ReferenceNumber = t.ReferenceNumber;
                        trans.TransactionResponse.Message = "CANNOT VOID TRANSACTION.";
                        perform = false;
                    }
                }
                else
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "CANNOT FIND TRANSACTION.";
                    perform = false;
                }
            }

            if (perform)
            {

                trans.TransactionResponse.Amount = t.Amount;
                trans.TransactionResponse.TransID = t.TransID.ToString();
                trans.TransactionResponse.ReferenceNumber = t.ReferenceNumber;

                perform = transactiondao.VoidTransaction(trans.TransID);

                if (perform)
                {
                    trans.TransactionResponse.Success = 1;

                }
                else
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "CANNOT VOID TRANSACTION.";
                }
            }

            return perform;
        }

        public bool UpdateRecurringTransaction(AchTransaction trans)
        {

            //bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);
            trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
            bool perform = trans.Merchant != null;

            merchantdao.LogMerchantAuth(trans.MerchantID, trans.MerchantKey, trans.MerchantIP, trans.OriginID.ToString(), perform);

            if (perform)
            {
                perform = ACHGatewayEnabled(trans);

                if (perform)
                perform = trans.Validate();
            }

            if (perform)
            {
                perform = trans.Schedule.SetSchedulePayment();

                trans.TransactionResponse.Message = trans.Schedule.Message;

                if (perform)
                    trans.TransactionResponse.ScheduleDescription = "Start Date: " + trans.Schedule.StartDate + " - " + trans.Schedule.ScheduleDescription;

            }

            if (perform)
            {
                perform = transactiondao.UpdateRecurringTransaction(trans);

                if (perform)
                {

                    DataUser data = DataAccess.DataUserDao;
                    try
                    {
                        string differences = trans.GetChangedValues();

                        if (!string.IsNullOrEmpty(differences))
                        {
                            data.InsertChangeLog(trans.Merchant.BusinessDBAName, trans.UserUpdated, null, Convert.ToInt32(trans.TransID), "RecurringACH", differences, Constants.PORTAL_PAYMENTXP);
                        }
                    }
                    catch { }
                }
            }

            return perform;
        }

        public bool AddRecurringTransaction(AchTransaction trans)
        {
            //bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);
            trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
            bool perform = trans.Merchant != null;

            merchantdao.LogMerchantAuth(trans.MerchantID, trans.MerchantKey, trans.MerchantIP, trans.OriginID.ToString(), perform);

            if (perform)
            {
                //Check if customer exists
                if (trans.CustomerID.Trim() != string.Empty)
                {
                    Hashtable prms = new Hashtable();
                    prms.Add("@MerchantAppUID", trans.MerchantUID);
                    prms.Add("@CustomerID", trans.CustomerID.Trim());

                    Customer cust = merchantdao.GetCustomer(prms);

                    if (cust != null)
                    {
                        if (trans.AccountNumber.Trim() == "" && trans.RoutingNumber.Trim() == "")
                        {
                            //apply the account and routing number from the customer valut if no
                            //bank info is not provided
                            trans.AccountNumber = cust.AccountNumber;
                            trans.RoutingNumber = cust.RoutingNumber;
                        }
                    }
                    else
                    {
                        trans.TransactionResponse.Success = 3;
                        trans.TransactionResponse.Message = "CUSTOMERID DOES NOT EXISTS.";
                        perform = false;
                    }
                }
            }

            if (perform)
            {
                perform = ACHGatewayEnabled(trans);

                if (perform)
                perform = trans.Validate();
            }

            if (perform)
            {
                if (CommonUtility.Util.GetNumbersFromString(trans.AccountNumber) != trans.AccountNumber)
                {
                    trans.TransactionResponse.Success = 3;
                    trans.TransactionResponse.Message = "INVALID ACCOUNT NUMBER";

                    perform = false;
                }
            }

            if (perform)
            {
                if (trans.Schedule.IsEnabled)
                {
                    perform = trans.Schedule.SetSchedulePayment();

                    trans.TransactionResponse.Message = trans.Schedule.Message;

                    if (perform)
                        trans.TransactionResponse.ScheduleDescription = "Start Date: " + trans.Schedule.StartDate + " - " + trans.Schedule.ScheduleDescription;
                }
            }

            if (perform)
            {
                perform = transactiondao.AddRecurringTransaction(trans);
            }

            return perform;
        }

        public bool UpdatePreset(AchPresetTransaction trans)
        {

            //bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);
            trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
            bool perform = trans.Merchant != null;


            if (perform)
            {
                perform = ACHGatewayEnabled(trans);

                if (perform)
                perform = trans.Validate();
            }

            if (perform)
            {
                perform = transactiondao.UpdatePreset(trans);
            }

            return perform;
        }

        public int ProcessWallet(Hashtable prms)
        {
            return transactiondao.ProcessWallet(prms);
        }

        public bool UpdatePresetAmount(AchPresetTransaction trans)
        {

            //bool perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey);

            //if (perform)
            //{
            //    perform = trans.Validate();
            //}

            //if (perform)
            //{
            //    perform = transactiondao.UpdatePresetAmount(trans);
            //}

            return transactiondao.UpdatePresetAmount(trans);
        }

        private bool InitACHRebillTransaction(AchTransaction trans)
        {
            Log.InfoFormat("[{0}] Initiating ACH Rebill......", this._RequestID);

            AchTransaction origTrans = this.GetACHTransaction(trans);

            //assign relevant properties from original ach transaction
            //to the new ACH Rebill transaction
            if (origTrans != null)
            {
                Log.InfoFormat("[{0}] Rebill original transaction type: {1}", this._RequestID, origTrans.TransTypeID);

                switch (origTrans.TransTypeID)
                {
                    case TransTypeID.ACHCheckingDebit:
                    case TransTypeID.ACHSavingsDebit:
                        break;

                    case TransTypeID.ACHCheckingCredit:
                    case TransTypeID.ACHSavingsCredit:

                        //only allow ACH Recredit if merchant has blind credits enabled
                        //otherwise return an invalid transaction
                        if (!trans.Merchant.AllowBlindCredits)
                        {
                            Log.ErrorFormat("[{0}] INVALID TRANSACTION: ORIGINAL TRANSACTION MUST BE OF TYPE DEBIT", this._RequestID);

                            trans.TransactionResponse.TransStatusID = Constant.RESULT_INVALID_TRANSACTION;
                            trans.TransactionResponse.Message = "INVALID TRANSACTION: ORIGINAL TRANSACTION MUST BE OF TYPE DEBIT";
                            return false;
                        }

                        break;

                    default:

                        Log.ErrorFormat("[{0}] INVALID TRANSACTION: DEBIT TRANSACTION REQUIRED", this._RequestID);
                        trans.TransactionResponse.TransStatusID = Constant.RESULT_INVALID_TRANSACTION;
                        trans.TransactionResponse.Message = "INVALID TRANSACTION: DEBIT TRANSACTION REQUIRED";

                        return false;
                }

                trans.OriginalAmount = origTrans.Amount;
                trans.RoutingNumber = origTrans.RoutingNumber;
                trans.AccountNumber = origTrans.AccountNumber;
                trans.BankAccountType = origTrans.BankAccountType;
                trans.AccountName = origTrans.AccountName;
                trans.TransTypeID = origTrans.TransTypeID;

                ////check to see if trans merchant id and mercant key match
                //if (trans.BankAccountType == BankAccountType.Checking)
                //{
                //    trans.TransTypeID = TransTypeID.ACHCheckingDebit;
                //}
                //else if (trans.BankAccountType == BankAccountType.Checking)
                //{
                //    trans.TransTypeID = TransTypeID.ACHSavingsDebit;
                //}

                //copy billing and shipping info
                trans.BillingAddress = origTrans.BillingAddress;
                trans.BillingCity = origTrans.BillingCity;
                trans.BillingCountry = origTrans.BillingCountry;
                trans.BillingEmail = origTrans.BillingEmail;
                trans.BillingFax = origTrans.BillingFax;
                trans.BillingFirstName = origTrans.BillingFirstName;
                trans.BillingLastName = origTrans.BillingLastName;
                trans.BillingPhone = origTrans.BillingPhone;
                trans.BillingState = origTrans.BillingState;
                trans.BillingZip = origTrans.BillingZip;

                trans.ShippingAddress = origTrans.ShippingAddress;
                trans.ShippingAddress2 = origTrans.ShippingAddress2;
                trans.ShippingCity = origTrans.ShippingCity;
                trans.ShippingCountry = origTrans.ShippingCountry;
                trans.ShippingFirstName = origTrans.ShippingFirstName;
                trans.ShippingLastName = origTrans.ShippingLastName;
                trans.ShippingState = origTrans.ShippingState;
                trans.ShippingZip = origTrans.ShippingZip;

                Log.InfoFormat("[{0}] Rebill transaction properties set.", this._RequestID);

                return true;
            }
            else
            {
                Log.ErrorFormat("[{0}] Invalid transaction, no original transaction found.", this._RequestID);

                trans.TransactionResponse.TransStatusID = Constant.RESULT_INVALID_TRANSACTION;
                trans.TransactionResponse.Message = "INVALID TRANSACTION";
            }

            return false;
        }

        public bool ReleaseTransaction(AchTransaction trans)
        {
            bool ret = false;

            if (trans != null
                && (trans.TransTypeID == TransTypeID.ACHCheckingDebit || trans.TransTypeID == TransTypeID.ACHSavingsDebit)
                && trans.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_REVIEW
                )
            {
                trans.ReleaseDate = DateTime.Now;

                // do we want to make this a little more generic?
                ret = DataAchTransaction.GetInstance().UpdateTransactionRelease(trans);

                ret = DataCreditCardTransaction.GetInstance().AddFraudXPTransaction(trans, FraudXPEmailTo.NONE, 0, FraudXPPaymentType.ACH);

                //at some point we'll need to add notifications for ach transactions that have been released. the code should go here
            }

            return ret;
        }

        private bool ExecuteACHGuardRules(AchTransaction trans)
        {
            Log.InfoFormat("[{0}] Executing ACH Guard for trans [ID={1}]......", this._RequestID, trans.TransID);

            MicroBiltFacade mbf = new MicroBiltFacade();
            bool fxpDetected = false;

            try
            {
                //process rule sets
                foreach (FXPRuleSet fxpRuleSet in trans.Merchant.ACHRuleSets)
                {
                    //execute rules within rule set
                    foreach (FXPRule fxpRule in fxpRuleSet.FXPRules)
                    {
                        //time the filter check
                        Stopwatch stopWatch = new Stopwatch();
                        stopWatch.Start();

                        Log.InfoFormat("[{0}] Executing {1}......", this._RequestID, fxpRule.Filter);

                        switch (fxpRule.Filter)
                        {
                            case FilterType.ACHRiskLevel:

                                Log.InfoFormat("[{0}] Processing Microbilt request......", this._RequestID);

                                MBResponse mbresp = mbf.ProcessRequest(trans);

                                if (mbresp != null)
                                {
                                    Log.InfoFormat("[{0}] Microbilt response decision: {1}", this._RequestID, mbresp.TransDecision);

                                    if (mbresp.TransDecision == Decision.Decline)
                                    {
                                        Log.InfoFormat("[{0}] ACH Transaction Declined by ACHRiskLevel filter", this._RequestID);

                                        fxpRule.FilterHit = true;
                                        fxpDetected = true;
                                    }
                                }

                                break;
                        }

                        stopWatch.Stop();

                        Log.InfoFormat("[{0}] {1} executed in {2} ms", this._RequestID, fxpRule.Filter, stopWatch.ElapsedMilliseconds);

                        fxpRule.FilterDelay = stopWatch.ElapsedMilliseconds;
                    }

                    //if the statusID (Success) is already set to Decline (19), then do not override the status
                    //if we have multiple filters that hit. Decline has highest precedence
                    if (fxpRuleSet.FilterHit && trans.TransactionResponse.Success != 19)
                    {
                        transactiondao.SuspendTransaction(trans.TransID, fxpRuleSet.Action, int.Parse(trans.MerchantID));
                        trans.TransactionResponse.Message = ACH_SUSPEND_MSG;
                        trans.TransactionResponse.Success = fxpRuleSet.Action;
                        trans.ResponseMsg = ACH_SUSPEND_MSG;

                        Log.InfoFormat("[{0}] ACH Transaction Trans [ID={1}] set to declined", this._RequestID, trans.TransID);
                    }
                }
            }
            catch(Exception ex)
            {
                //swallow exception to ensure processing mb request does not affect ach trans processing

                Log.ErrorFormat("[{0}] A {1} exception has occurred while executing ACH Guard rules: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);
            }

            return fxpDetected;
        }

        public bool VoidTransaction(long tranid, string zid)
        {
            AchTransaction trans = transactiondao.GetAchTransaction(zid, Convert.ToInt64(tranid));

            bool perform = transactiondao.VoidTransaction(tranid);

            if (perform)
            {
                trans.VoidDate = DateTime.Today.ToString();
                trans.Merchant = DataAccess.DataMerchantAppDao.GetMerchantApp(Int32.Parse(trans.MerchantID));

                EmailReceipts(trans); //email receipt for successful transactions
            }

            return perform;
        }

        public bool ACHGatewayEnabled( AchTransaction trans )
        {
            bool ret = true;

            DataAchMerchant achmerchantdao = new DataAchMerchant();
            AchMerchant achMerchant = achmerchantdao.GetAchMerchant(Convert.ToInt32(trans.Merchant.ID));

            string statusuid = achMerchant.MerchantStatusUID.ToUpper();

            //by Chandra for the story PXP-10025 & PXP-12736
            if (!trans.Merchant.GatewayAllowACH || !achMerchant.Active ||
                !(statusuid == Constants.QUEUESTATUS_MS_RECEIVED || statusuid == Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL || statusuid == Constants.QUEUESTATUS_MS_ACTIVE)
                )
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = "ACH PROCESSING DISABLED FOR MERCHANT.";
                ret = false;
            }
            

            return ret;
        }

        // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 07-11-2017 start                   
        /// <summary>
        ///PXP-3237- Insert Batchfile upload detail
        /// </summary>
        /// <param name="fi"></param>
        /// <returns></returns>
        public long InsertBatchFileUploadDetail(string fileName, string merchantID, string fileType, decimal totalAmount, int transCount, string uploadedBy)
        {            
            try
            {
                DataAchTransaction data = new DataAchTransaction();
                ArrayList prms = new ArrayList();
                SqlParameter prm = new SqlParameter("@BatchFileUploadDetailID", -1);
                prm.Direction = ParameterDirection.Output;
                prms.Add(prm);
                prms.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(merchantID)));
                prms.Add(new SqlParameter("@FileName", fileName));
                prms.Add(new SqlParameter("@FileType", fileType));
                prms.Add(new SqlParameter("@TotalAmount", totalAmount));
                prms.Add(new SqlParameter("@TransactionCount", transCount));                
                prms.Add(new SqlParameter("@UploadBy", uploadedBy));
                prms.Add(new SqlParameter("@UploadDate", DateTime.Now));

                return data.InsertBatchFileUploadDetail(prms);


            }
            catch (Exception ex)
            {
                return 0;
            }
                       
            
        }
        
        /// <summary>
        /// PXP-3237Check duplicate batch  file while Executing batch
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="totalAmount"></param>
        /// <param name="totalCount"></param>
        /// <param name="MerchantId"></param>
        /// <returns></returns>
        /// PXP-4051 Code updated for check duplicate file with MerchantID criteria by koshlendra     
        public bool CheckforDuplicateBatchFile(string fileName, decimal totalAmount, int totalCount, int merchantID)
        {
            string strError = string.Empty;
            bool perform = false;
            try
            {
                DataAchTransaction data = new DataAchTransaction();
                Hashtable prms = new Hashtable();
                prms.Add("@FileName", fileName);
                prms.Add("@FileTotal", totalAmount);
                prms.Add("@TransactionCount", totalCount);
                prms.Add("@MerchantID",merchantID);
                DataSet ds = data.GetBatchFileLog(prms);
                if (ds.Tables[0].Rows.Count > 0)
                    perform = true;
                else
                    perform = false;
                data = null;
            }
            catch (Exception exc)
            {


                perform = false;
            }

            return perform;
            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 07-11-2017 end
        }

        /// <summary>
        /// PXP-3237Check duplicate batch file while uploading
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="totalAmount"></param>
        /// <param name="totalCount"></param>      
        /// <param name="MerchantId"></param>
        /// <returns></returns>
        /// PXP-4051 Code updated for check duplicate file with MerchantID criteria by koshlendra     
        public bool CheckforDuplicateFile(string fileName, decimal totalAmount, int totalCount, int merchantID)
        {
            string strError = string.Empty;
            bool perform = false;
            try
            {
                DataAchTransaction data = new DataAchTransaction();
                Hashtable prms = new Hashtable();
                prms.Add("@FileName", fileName);
                prms.Add("@TotalAmount", totalAmount);
                prms.Add("@TransactionCount", totalCount);
                prms.Add("@MerchantID", merchantID);
                DataSet ds = data.GetBatchFileDetail(prms);
                if (ds.Tables[0].Rows.Count > 0)
                    perform = true;
                else
                    perform = false;
                data = null;
            }
            catch (Exception exc)
            {


                perform = false;
            }

            return perform;
            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 07-11-2017 end
        }

        //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions start
        private MerchantApp UpdateShippingInfotoApp(MerchantApp mapp)
        {

            int MerchantID = int.Parse(mapp.ID);

            List<GatewayPageItem> li = null;
            li = DataGatewayPage.GetGatewayPageItem(MerchantID, eGatewayPage.CustomerHostedPage, eGatewayPageFieldCategory.ShippingAddress);

            if (li != null && li.Count > 0)
            {
                foreach (GatewayPageItem item in li)
                {
                    if (item.PropertyName == "ShippingAddress")
                        mapp.RequiredShippingAddress = item.IsRequire;


                    if (item.PropertyName == "ShippingCity")
                        mapp.RequiredShippingCity = item.IsRequire;

                    if (item.PropertyName == "ShippingState")
                        mapp.RequiredShippingState = item.IsRequire;

                    if (item.PropertyName == "ShippingZip")
                        mapp.RequiredShippingZip = item.IsRequire;

                    if (item.PropertyName == "ShippingCountry")
                        mapp.RequiredShippingCountry = item.IsRequire;


                }


            }
            return mapp;
        }
        //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions end

        //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
        public void InsertTransactionRequestResponse(string RequestID, string MerchantID, string RequestString)
        {
            try
            {
                DataAchTransaction transactiondao = DataAccess.DataAchTransactionDao;
                transactiondao.InsertTransactionRequestResponseData(RequestID, MerchantID, RequestString);
            }
            catch (SqlException exc)
            {
                throw exc;
            }


        }
        //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
        public void UpdateTransactionRequestResponse(string RequestID, string TransID, string ResponseString)
        {
            try
            {
                DataAchTransaction transactiondao = DataAccess.DataAchTransactionDao;
                transactiondao.UpdateTransactionRequestResponseData(RequestID, TransID, ResponseString);
            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }

    }
}
