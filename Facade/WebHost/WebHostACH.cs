using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Logging;
using PaymentXP.DataObjects;
using System.Linq;

namespace PaymentXP.Facade
{
    public class WebHostACH : WebHost
    {
        public static ILogging Log = new Log();
        private MIDModification CurrentMID;

        public WebHostACH()
        {

        }

        public WebHostACH(string reqId)
        {
            this._RequestID = reqId;
        }

        public override object ParseRequest(HttpRequest request)
        {
            AchTransaction trxInfo = new AchTransaction();
            AchTransactionFacade facade = new AchTransactionFacade();
            string req = string.Empty;
            try
            {
                string transType = null;

                if (request != null)
                {
                     req = WebHost.MaskTransData(request.Form);

                    if (string.IsNullOrEmpty(req))
                        req = WebHost.MaskTransData(request.QueryString);

                    Log.InfoFormat("[{0}] Parsing ACH request: {1}", this._RequestID, req);

                    transType = request["TransactionType"];
                    if (transType != null)
                        transType = transType.ToUpper();

                    Log.InfoFormat("[{0}] Transaction type: {1}", this._RequestID, transType);

                    if (transType != null)
                    {
                        bool validTransType = true;

                        switch (transType)
                        {
                            case "ACHDEBIT":
                                trxInfo.TransactionType = TransactionType.Sale;
                                break;
                            case "ADDCUSTOMERACHDEBIT":
                                trxInfo.TransactionType = TransactionType.ACHDebitAddCustomer;
                                break;
                            case "ACHCREDIT":
                                trxInfo.TransactionType = TransactionType.Refund;
                                break;
                            case "ADDCUSTOMERACHCREDIT":
                                trxInfo.TransactionType = TransactionType.ACHCreditAddCustomer;
                                break;
                            case "ACHREFUND":
                                trxInfo.TransactionType = TransactionType.ACHRefund;
                                break;
                            case "ACHVOID":
                                trxInfo.TransactionType = TransactionType.ACHVoid;
                                break;
                            case "GETACHTRANSACTION":
                                trxInfo.TransactionType = TransactionType.GetACHTransaction;
                                break;
                            case "CREDITCARDHOSTED":
                                trxInfo.TransactionType = TransactionType.Sale; //Do not remove - Mark Nguyen
                                break;
                            case "ACHRECURRINGDEBITINSERT":
                                trxInfo.TransactionType = TransactionType.ACHRecurringDebitInsert;
                                break;
                            case "ACHRECURRINGDEBITUPDATE":
                                trxInfo.TransactionType = TransactionType.ACHRecurringDebitUpdate;
                                break;
                            case "ACHREBILL":
                                trxInfo.TransactionType = TransactionType.Sale;
                                trxInfo.OriginID = 32; //Origin ID 32 is Webhost ACH Rebill
                                break;
                            case "ACHRELEASE":
                                trxInfo.TransactionType = TransactionType.ACHRelease;
                                break;
                            default:
                                validTransType = false;
                                break;

                        }

                        if (validTransType)
                        {
                            //eluxa 2015/06/10: setting the SendEmail property to true by default since WH does not
                            //have a checkbox for sending email to the customer. some background history - ach receipt
                            //configuration has not been working for sending receipts to customers on WebHost since
                            //2013/06. reason being is that we created a new schema for receipt configuration for CC
                            //only but did not incorporate it to ACH. we later incorportated the new receipt schema
                            //into ACH and got customer receipts working only for ACH on PXP but did not refactor it
                            //into WebHost until merchant brought it to our attention. see ticket #318656 for mo details
                            trxInfo.SendEmail = true;

                            if (trxInfo.TransactionType == TransactionType.ACHRecurringDebitUpdate)
                            {
                                string merchantId = CommonUtility.Util.if_s(request["MerchantID"]);
                                long recurId = CommonUtility.Util.if_l(request["RecurID"], 0);
                                string merchantkey = CommonUtility.Util.if_s(request["MerchantKey"]);


                                //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
                                MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(merchantId) && mm.OriginalMerchantKey.ToUpper().Equals(merchantkey.ToUpper())).FirstOrDefault();
                                if (CurrentMID != null)
                                {
                                    merchantId = CurrentMID.ModifiedZID;
                                }

                                Log.InfoFormat("[{0}] Retrieving ACH Recur ID [{1}] for ZID [{2}]......", this._RequestID, recurId, merchantId);

                                AchTransaction objACH = DataAchTransaction.GetInstance().GetRecurringAchTransaction(merchantId, recurId);

                                if (objACH == null)
                                {
                                    Log.ErrorFormat("[{0}] Invalid ACH Recur ID [{1}]", this._RequestID, recurId);
                                    throw new Exception("Invalid RecurID");
                                }


                                trxInfo.MerchantID = CommonUtility.Util.if_s(request["MerchantID"], null);
                                trxInfo.RecurID = CommonUtility.Util.if_l(request["RecurID"], 0);
                                trxInfo.MerchantKey = CommonUtility.Util.if_s(request["MerchantKey"]);
                                trxInfo.CustomerName = CommonUtility.Util.if_s(request["CustomerName"], objACH.CustomerName);
                                trxInfo.ReferenceNumber = CommonUtility.Util.if_s(request["ReferenceNumber"], objACH.ReferenceNumber);
                                trxInfo.TransactionResponse.ReferenceNumber = CommonUtility.Util.if_s(request["ReferenceNumber"], objACH.TransactionResponse.ReferenceNumber);
                                trxInfo.TransactionResponse.Amount = CommonUtility.Util.if_dec(request["Amount"], objACH.TransactionResponse.Amount);
                                trxInfo.TransactionResponse.TransID = CommonUtility.Util.if_s(request["TransID"], objACH.TransactionResponse.TransID);

                                trxInfo.Amount = CommonUtility.Util.if_dec(request["Amount"], objACH.Amount);
                                trxInfo.RoutingNumber = CommonUtility.Util.if_s(request["RoutingNumber"], objACH.RoutingNumber);
                                trxInfo.AccountNumber = CommonUtility.Util.if_s(request["AccountNumber"], objACH.AccountNumber);
                                trxInfo.AccountName = CommonUtility.Util.if_s(request["AccountName"], objACH.AccountName);
                                trxInfo.BankAccountType = (BankAccountType)(CommonUtility.Util.if_i(request["BankAccountType"], (int)objACH.BankAccountType));
                                trxInfo.Description = CommonUtility.Util.if_s(request["Description"], objACH.Description);
                                trxInfo.CheckNumber = CommonUtility.Util.if_s(request["CheckNumber"], objACH.CheckNumber);
                                trxInfo.CheckType = (CheckType)(CommonUtility.Util.if_i(request["ACHCheckType"], (int)objACH.CheckType));

                                trxInfo.CustomerID = CommonUtility.Util.if_s(request["CustomerID"], objACH.CustomerID);

                                trxInfo.TransID = trxInfo.RecurID; // for some reason, the update SP uses the transid param when updating.

                                trxInfo.Schedule = objACH.Schedule;

                                string pToken = CommonUtility.Util.if_s(request["Token"], null);

                                if (!string.IsNullOrEmpty(pToken))
                                {
                                    Token token = null;

                                    Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from memory......", this._RequestID, pToken);

                                    token = DataToken.GetTokenFromMemory(pToken);

                                    if (token == null)
                                    {
                                        Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from database......", this._RequestID, pToken);

                                        // token not pulled from memory. fetch from database.
                                        token = DataToken.SelectToken(pToken);

                                        if (token != null)
                                        {
                                            Log.InfoFormat("[{0}] Token ID [{1}] retrieved from database.", this._RequestID, pToken);
                                            DataToken.GetTokens().Add(token.TokenUID, token);
                                        }
                                        else
                                        {
                                            Log.ErrorFormat("[{0}] Cannot find Token ID [{1}].", this._RequestID, pToken);
                                        }
                                    }

                                    if (token != null && token.IsValid && trxInfo.MerchantID.Trim() == token.MerchantID.ToString())
                                    {
                                        trxInfo.Token = token;

                                        trxInfo.AccountNumber = token.AccountNumber;
                                        trxInfo.RoutingNumber = token.RoutingNumber;

                                        Log.InfoFormat("[{0}] Bank account information assigned from Token ID [{1}].", this._RequestID, pToken);
                                    }
                                    else
                                    {
                                        // ERROR!!!!!!
                                        Log.ErrorFormat("[{0}] Specified Token ID [{1}] is not valid or merchant does not have access to token.", this._RequestID, pToken);
                                        trxInfo.StatusName = "3";
                                    }
                                }

                                trxInfo.BillingFirstName = CommonUtility.Util.if_s(request["BillingNameFirst"], objACH.BillingFirstName);
                                trxInfo.BillingLastName = CommonUtility.Util.if_s(request["BillingNameLast"], objACH.BillingLastName);
                                trxInfo.BillingAddress = CommonUtility.Util.if_s(request["BillingAddress"], objACH.BillingAddress);
                                trxInfo.BillingZip = CommonUtility.Util.if_s(request["BillingZipCode"], objACH.BillingZip);
                                trxInfo.BillingCity = CommonUtility.Util.if_s(request["BillingCity"], objACH.BillingCity);
                                trxInfo.BillingState = CommonUtility.Util.if_s(request["BillingState"], objACH.BillingState);
                                trxInfo.BillingEmail = CommonUtility.Util.if_s(request["EmailAddress"], objACH.BillingEmail);
                                trxInfo.BillingPhone = CommonUtility.Util.if_s(request["PhoneNumber"], objACH.BillingPhone);
                                trxInfo.BillingCountry = CommonUtility.Util.if_s(request["BillingCountry"], objACH.BillingCountry);
                                trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress1"], objACH.ShippingAddress);
                                trxInfo.ShippingAddress2 = CommonUtility.Util.if_s(request["ShippingAddress2"], objACH.ShippingAddress2);
                                trxInfo.ShippingCity = CommonUtility.Util.if_s(request["ShippingCity"], objACH.ShippingCity);
                                trxInfo.ShippingState = CommonUtility.Util.if_s(request["ShippingState"], objACH.ShippingState);
                                trxInfo.ShippingZip = CommonUtility.Util.if_s(request["ShippingZipCode"], objACH.ShippingZip);
                                trxInfo.ShippingCountry = CommonUtility.Util.if_s(request["ShippingCountry"], objACH.ShippingCountry);
                                trxInfo.CustomerIP = CommonUtility.Util.if_s(request["ClientIPAddress"], objACH.CustomerIP);
                                trxInfo.CustomInfo1 = CommonUtility.Util.if_s(request["CustomInfo1"], objACH.CustomInfo1);
                                trxInfo.CustomInfo2 = CommonUtility.Util.if_s(request["CustomInfo2"], objACH.CustomInfo2);
                                trxInfo.CustomInfo3 = CommonUtility.Util.if_s(request["CustomInfo3"], objACH.CustomInfo3);
                                trxInfo.CustomInfo4 = CommonUtility.Util.if_s(request["CustomInfo4"], objACH.CustomInfo4);
                                trxInfo.CustomInfo5 = CommonUtility.Util.if_s(request["CustomInfo5"], objACH.CustomInfo5);
                                trxInfo.CustomInfo6 = CommonUtility.Util.if_s(request["CustomInfo6"], objACH.CustomInfo6);
                                trxInfo.CustomInfo7 = CommonUtility.Util.if_s(request["CustomInfo7"], objACH.CustomInfo7);
                                trxInfo.CustomInfo8 = CommonUtility.Util.if_s(request["CustomInfo8"], objACH.CustomInfo8);
                                trxInfo.CustomInfo9 = CommonUtility.Util.if_s(request["CustomInfo9"], objACH.CustomInfo9);
                                trxInfo.CustomInfo10 = CommonUtility.Util.if_s(request["CustomInfo10"], objACH.CustomInfo10);
                                trxInfo.CustomInfo11 = CommonUtility.Util.if_s(request["CustomInfo11"], objACH.CustomInfo11);
                                trxInfo.CustomInfo12 = CommonUtility.Util.if_s(request["CustomInfo12"], objACH.CustomInfo12);
                                trxInfo.CustomInfo13 = CommonUtility.Util.if_s(request["CustomInfo13"], objACH.CustomInfo13);
                                trxInfo.CustomInfo14 = CommonUtility.Util.if_s(request["CustomInfo14"], objACH.CustomInfo14);
                                trxInfo.CustomInfo15 = CommonUtility.Util.if_s(request["CustomInfo15"], objACH.CustomInfo15);
                                trxInfo.CustomInfo16 = CommonUtility.Util.if_s(request["CustomInfo16"], objACH.CustomInfo16);
                                trxInfo.CustomInfo17 = CommonUtility.Util.if_s(request["CustomInfo17"], objACH.CustomInfo17);
                                trxInfo.CustomInfo18 = CommonUtility.Util.if_s(request["CustomInfo18"], objACH.CustomInfo18);
                                trxInfo.CustomInfo19 = CommonUtility.Util.if_s(request["CustomInfo19"], objACH.CustomInfo19);
                                trxInfo.CustomInfo20 = CommonUtility.Util.if_s(request["CustomInfo20"], objACH.CustomInfo20);

                                trxInfo.OriginID = 30;


                                if (trxInfo.Schedule != null)
                                {

                                    // existing schedule

                                    if (!string.IsNullOrWhiteSpace(request["StartDate"]))
                                    {
                                        trxInfo.Schedule.StartDate = this.GetWHDate("StartDate");
                                    }

                                    if (!string.IsNullOrWhiteSpace(request["EndDate"]))
                                    {
                                        trxInfo.Schedule.EndDate = this.GetWHDate("EndDate");
                                    }

                                    if (!string.IsNullOrWhiteSpace(request["OccurenceOption"]))
                                    {
                                        trxInfo.Schedule.OccurenceOption = (OccurenceOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["OccurenceOption"], 0, 2), (int)objACH.Schedule.OccurenceOption);
                                    }

                                    // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                                    //             to be compatible the webhost will accept both as parameters
                                    if (!string.IsNullOrWhiteSpace(request["MontlyOption"]))
                                    {
                                        trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MontlyOption"], 0, 2), (int)objACH.Schedule.MontlyOption);
                                    }

                                    if (trxInfo.Schedule.MontlyOption == MontlyOptions.None && !string.IsNullOrWhiteSpace(request["MonthlyOption"]))
                                    {
                                        trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthlyOption"], 0, 2), (int)objACH.Schedule.MontlyOption);
                                    }

                                    if (!string.IsNullOrWhiteSpace(request["WeekOption"]))
                                    {
                                        trxInfo.Schedule.WeekOption = (WeekOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekOption"], 0, 5), (int)objACH.Schedule.WeekOption);
                                    }

                                    if (!string.IsNullOrWhiteSpace(request["WeekdayOption"]))
                                    {
                                        trxInfo.Schedule.WeekdayOption = (WeekdayOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekdayOption"], 0, 7), (int)objACH.Schedule.WeekdayOption);
                                    }

                                    if (!string.IsNullOrWhiteSpace(request["MonthOfYearOption"]))
                                    {
                                        trxInfo.Schedule.MonthOfYearOption = (MonthOfYearOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthOfYearOption"], 0, 12), (int)objACH.Schedule.MonthOfYearOption);
                                    }

                                    if (!string.IsNullOrWhiteSpace(request["DayOfMonthOption"]))
                                    {
                                        trxInfo.Schedule.DayOfMonthOption = (DayOfMonthOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["DayOfMonthOption"], 0, 31), (int)objACH.Schedule.DayOfMonthOption);
                                    }

                                    if (!string.IsNullOrWhiteSpace(request["IsEnabled"]))
                                    {
                                        trxInfo.Schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], objACH.Schedule.IsEnabled);
                                    }

                                    trxInfo.NextProcessDate = objACH.Schedule.StartDate;

                                }

                            }
                            else
                            {
                                Log.InfoFormat("[{0}] Parsing for '{1}'......", this._RequestID, transType);

                                // insert
                                trxInfo.MerchantID = CommonUtility.Util.if_s(request["MerchantID"]);
                                trxInfo.MerchantKey = CommonUtility.Util.if_s(request["MerchantKey"]);
                                trxInfo.ReferenceNumber = CommonUtility.Util.if_s(request["ReferenceNumber"]);
                                trxInfo.TransactionResponse.ReferenceNumber = CommonUtility.Util.if_s(request["ReferenceNumber"]);
                                trxInfo.TransactionResponse.Amount = WebHostFacade.GetDecimalValue(request["Amount"]);

                                trxInfo.TransactionResponse.TransID = CommonUtility.Util.if_s(request["TransID"]);
                                trxInfo.TransID = WebHostFacade.GetLongValue(request["TransID"]);

                                trxInfo.Amount = WebHostFacade.GetDecimalValue(request["Amount"]);
                                trxInfo.RoutingNumber = CommonUtility.Util.if_s(request["RoutingNumber"]);
                                trxInfo.AccountNumber = CommonUtility.Util.if_s(request["AccountNumber"]);
                                trxInfo.AccountName = CommonUtility.Util.if_s(request["AccountName"]);
                                trxInfo.BankAccountType = (BankAccountType)WebHostFacade.GetIntValue(request["BankAccountType"]);
                                trxInfo.Description = CommonUtility.Util.if_s(request["Description"]);
                                trxInfo.CheckNumber = CommonUtility.Util.if_s(request["CheckNumber"]);
                                trxInfo.CheckType = (CheckType)WebHostFacade.GetIntValue(request["ACHCheckType"]);
                                trxInfo.NextProcessDate = DataHandler.ParseMMDDYYDate(request["ProcessDate"]);
                                trxInfo.CustomerID = CommonUtility.Util.if_s(request["CustomerID"]);

                                string pToken = CommonUtility.Util.if_s(request["Token"], null);

                                if (!string.IsNullOrEmpty(pToken))
                                {
                                    Token token = null;

                                    Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from memory......", this._RequestID, pToken);

                                    token = DataToken.GetTokenFromMemory(pToken);

                                    if (token == null)
                                    {
                                        Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from database......", this._RequestID, pToken);

                                        // token not pulled from memory. fetch from database.
                                        token = DataToken.SelectToken(pToken);

                                        if (token != null)
                                        {
                                            Log.InfoFormat("[{0}] Token ID [{1}] retrieved from database.", this._RequestID, pToken);
                                            DataToken.GetTokens().Add(token.TokenUID, token);
                                        }
                                        else
                                        {
                                            Log.ErrorFormat("[{0}] Cannot find Token ID [{1}].", this._RequestID, pToken);
                                        }
                                    }

                                    if (token != null && token.IsValid && trxInfo.MerchantID.Trim() == token.MerchantID.ToString())
                                    {
                                        trxInfo.Token = token;

                                        trxInfo.AccountNumber = token.AccountNumber;
                                        trxInfo.RoutingNumber = token.RoutingNumber;

                                        Log.InfoFormat("[{0}] Bank account information assigned from Token ID [{1}].", this._RequestID, pToken);
                                    }
                                    else
                                    {
                                        // ERROR!!!!!!
                                        Log.ErrorFormat("[{0}] Specified Token ID [{1}] is not valid or merchant does not have access to token.", this._RequestID, pToken);
                                        trxInfo.StatusName = "3";
                                    }
                                }

                                trxInfo.BillingFirstName = CommonUtility.Util.if_s(request["BillingNameFirst"]);
                                trxInfo.BillingLastName = CommonUtility.Util.if_s(request["BillingNameLast"]);
                                trxInfo.BillingAddress = CommonUtility.Util.if_s(request["BillingAddress"]);
                                trxInfo.BillingZip = CommonUtility.Util.if_s(request["BillingZipCode"]);
                                trxInfo.BillingCity = CommonUtility.Util.if_s(request["BillingCity"]);
                                trxInfo.BillingState = CommonUtility.Util.if_s(request["BillingState"]);
                                trxInfo.BillingEmail = CommonUtility.Util.if_s(request["EmailAddress"]);
                                trxInfo.BillingPhone = CommonUtility.Util.if_s(request["PhoneNumber"]);
                                trxInfo.BillingCountry = CommonUtility.Util.if_s(request["BillingCountry"]);
                                trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress1"]);
                                trxInfo.ShippingAddress2 = CommonUtility.Util.if_s(request["ShippingAddress2"]);
                                trxInfo.ShippingCity = CommonUtility.Util.if_s(request["ShippingCity"]);
                                trxInfo.ShippingState = CommonUtility.Util.if_s(request["ShippingState"]);
                                trxInfo.ShippingZip = CommonUtility.Util.if_s(request["ShippingZipCode"]);
                                trxInfo.ShippingCountry = CommonUtility.Util.if_s(request["ShippingCountry"]);
                                trxInfo.CustomerIP = CommonUtility.Util.if_s(request["ClientIPAddress"]);
                                trxInfo.CustomInfo1 = CommonUtility.Util.if_s(request["CustomInfo1"]);
                                trxInfo.CustomInfo2 = CommonUtility.Util.if_s(request["CustomInfo2"]);
                                trxInfo.CustomInfo3 = CommonUtility.Util.if_s(request["CustomInfo3"]);
                                trxInfo.CustomInfo4 = CommonUtility.Util.if_s(request["CustomInfo4"]);
                                trxInfo.CustomInfo5 = CommonUtility.Util.if_s(request["CustomInfo5"]);
                                trxInfo.CustomInfo6 = CommonUtility.Util.if_s(request["CustomInfo6"]);
                                trxInfo.CustomInfo7 = CommonUtility.Util.if_s(request["CustomInfo7"]);
                                trxInfo.CustomInfo8 = CommonUtility.Util.if_s(request["CustomInfo8"]);
                                trxInfo.CustomInfo9 = CommonUtility.Util.if_s(request["CustomInfo9"]);
                                trxInfo.CustomInfo10 = CommonUtility.Util.if_s(request["CustomInfo10"]);
                                trxInfo.CustomInfo11 = CommonUtility.Util.if_s(request["CustomInfo11"]);
                                trxInfo.CustomInfo12 = CommonUtility.Util.if_s(request["CustomInfo12"]);
                                trxInfo.CustomInfo13 = CommonUtility.Util.if_s(request["CustomInfo13"]);
                                trxInfo.CustomInfo14 = CommonUtility.Util.if_s(request["CustomInfo14"]);
                                trxInfo.CustomInfo15 = CommonUtility.Util.if_s(request["CustomInfo15"]);
                                trxInfo.CustomInfo16 = CommonUtility.Util.if_s(request["CustomInfo16"]);
                                trxInfo.CustomInfo17 = CommonUtility.Util.if_s(request["CustomInfo17"]);
                                trxInfo.CustomInfo18 = CommonUtility.Util.if_s(request["CustomInfo18"]);
                                trxInfo.CustomInfo19 = CommonUtility.Util.if_s(request["CustomInfo19"]);
                                trxInfo.CustomInfo20 = CommonUtility.Util.if_s(request["CustomInfo20"]);

                                //only set the OriginID to 30 (Web Host) if the Origin ID is not 
                                //already set to 32 (Web Host ACH Rebill)
                                if (trxInfo.OriginID != 32)
                                    trxInfo.OriginID = 30;

                                if (request["CreditAmount"] != null)
                                {
                                    trxInfo.Amount = WebHostFacade.GetDecimalValue(request["CreditAmount"]);
                                }


                                #region " set schedule date here "

                                Schedule schedule = new Schedule();

                                schedule.StartDate = this.GetWHDate("StartDate");

                                schedule.EndDate = this.GetWHDate("EndDate");

                                schedule.OccurenceOption = (OccurenceOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["OccurenceOption"]), 0, 2);

                                // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                                //             to be compatible the webhost will accept both as parameters
                                schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MontlyOption"]), 0, 2);

                                if (schedule.MontlyOption == MontlyOptions.None)
                                    schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthlyOption"]), 0, 2);


                                schedule.WeekOption = (WeekOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekOption"]), 0, 5);
                                schedule.WeekdayOption = (WeekdayOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekdayOption"]), 0, 7);
                                schedule.MonthOfYearOption = (MonthOfYearOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthOfYearOption"]), 0, 12);
                                schedule.DayOfMonthOption = (DayOfMonthOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["DayOfMonthOption"]), 0, 31);

                                schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], true);

                                #endregion

                                trxInfo.Schedule = schedule;

                                // when adding a recurring ach, you don't need to pass in the next process date, we will assume it to be the start date.
                                if (string.IsNullOrEmpty(trxInfo.NextProcessDate) && !string.IsNullOrEmpty(trxInfo.Schedule.StartDate))
                                {
                                    trxInfo.NextProcessDate = trxInfo.Schedule.StartDate;
                                }
                            }
                        }
                        else
                        {
                            Log.ErrorFormat("[{0}] Invalid ACH transaction type.", this._RequestID);
                        }
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] No ACH transaction provided.", this._RequestID);
                    }
                    //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
                    try
                    {
                        
                        facade.InsertTransactionRequestResponse(this._RequestID, CommonUtility.Util.if_s(request["MerchantID"]), req);
                    }
                    catch (Exception)
                    {

                    }
                }
                else
                {
                    Log.ErrorFormat("[{0}] ACH Request is null. How?", this._RequestID);
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostACH.ParseRequest: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);
                trxInfo.StatusName = "3";  // Error Parsing Parameters
                //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
                try
                {

                    facade.InsertTransactionRequestResponse(this._RequestID, CommonUtility.Util.if_s(request["MerchantID"]), req);
                }
                catch (Exception)
                {

                }

                try
                {
                    facade.UpdateTransactionRequestResponse(this._RequestID, "", "PostedDate=" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + "&StatusID=5&ResponseMessage=ERROR PARSING PARAMETERS");
                }
                catch (Exception)
                {

                }

            }

            return trxInfo;
        }

        public override string ExecuteTransaction(Transaction request)
        {
            string response = string.Empty;

            ResponseACH responseACH = null;

            Log.InfoFormat("[{0}] Serializing ACH request......", this._RequestID);

            AchTransactionFacade facade = new AchTransactionFacade(this._RequestID);
            AchTransaction trxInfo = (AchTransaction)request;

            //Modify the ZID and Merchnat Key for Wells to woodforest Migration. 
            //This method checks if there is a record on MID Migration table.
            trxInfo = ModifyforMIDMigration(trxInfo);

            if (trxInfo != null)
            {
                TransactionType tType = trxInfo.TransactionType;

                Log.InfoFormat("[{0}] Executing {1}......", this._RequestID, trxInfo.TransTypeID);

                //only set the OriginID to 30 (Web Host) if the Origin ID is not 
                //already set to 32 (Web Host ACH Rebill)
                if (trxInfo.OriginID != 32)
                    trxInfo.OriginID = 30;

                try
                {
                    long original_transid = 0;

                    switch (trxInfo.TransactionType)
                    {
                        case TransactionType.Sale:
                        case TransactionType.Refund:
                            facade.AddTransaction(trxInfo);
                            break;

                        case TransactionType.ACHCreditAddCustomer:
                        case TransactionType.ACHDebitAddCustomer:

                            if (trxInfo.TransactionType == TransactionType.ACHDebitAddCustomer)
                                trxInfo.TransactionType = TransactionType.Sale;
                            else
                                trxInfo.TransactionType = TransactionType.Refund;

                            //trxInfo.OriginID = 27;
                            trxInfo.BankAccountType = BankAccountType.Checking;
                            trxInfo.TransactionResponse.Amount = trxInfo.Amount;

                            facade.AddCustomerACH(trxInfo);

                            break;

                        case TransactionType.ACHRefund:

                            trxInfo.TransactionType = TransactionType.None; // why do we set it to none?

                            original_transid = trxInfo.TransID;
                            trxInfo.TransactionResponse.Amount = trxInfo.Amount;
                            facade.CreditTransactionWS(trxInfo);

                            break;

                        case TransactionType.ACHVoid:

                            trxInfo.TransactionType = TransactionType.None;// why do we set it to none?

                            original_transid = trxInfo.TransID;
                            facade.VoidTransaction(trxInfo);

                            break;

                        case TransactionType.GetACHTransaction:

                            trxInfo = facade.GetACHTransaction(trxInfo);

                            break;

                        case TransactionType.ACHRecurringDebitInsert:

                            if (CommonUtility.Util.if_l(trxInfo.TransactionResponse.TransID, 0) > 0)
                            {
                                // try and pull account and routing from previous ach transaction
                                this.GetAccountRoutingFromPreviousTrans(trxInfo, Convert.ToInt64(trxInfo.TransactionResponse.TransID));
                            }

                            facade.AddRecurringTransaction(trxInfo);

                            break;

                        case TransactionType.ACHRecurringDebitUpdate:

                            if (CommonUtility.Util.if_l(trxInfo.TransactionResponse.TransID, 0) > 0)
                            {
                                // try and pull account and routing from previous ach transaction
                                this.GetAccountRoutingFromPreviousTrans(trxInfo, Convert.ToInt64(trxInfo.TransactionResponse.TransID));
                            }

                            facade.UpdateRecurringTransaction(trxInfo);

                            break;

                        case TransactionType.ACHRelease:

                            bool authenticated = UserFacade.AuthenticateMerchant(trxInfo.MerchantID, trxInfo.MerchantKey, "ACHRELEASE", trxInfo.MerchantIP);

                            AchTransaction trans = facade.GetAchTransaction(trxInfo.MerchantID, trxInfo.TransID);
                            trxInfo.TransactionResponse = new ResponseACH();

                            if (trans != null)
                            {
                                trans.ReleasedBy = CommonUtility.Util.if_i(trxInfo.ReleasedBy, 0);

                                original_transid = trxInfo.TransID;

                                if (facade.ReleaseTransaction(trans))
                                {
                                    trxInfo.TransactionResponse.Success = 1;
                                    trxInfo.TransactionResponse.Message = "APPROVED";
                                }
                                else
                                {
                                    //release failed
                                    trxInfo.TransactionResponse.Success = 3;
                                    trxInfo.TransactionResponse.Message = "TRANSACTION RELEASE FAILED";
                                }
                            }
                            else
                            {
                                //trans does not exist
                                trxInfo.TransactionResponse.Success = 3;
                                trxInfo.TransactionResponse.Message = "TRANSACTION NOT FOUND";
                            }

                            break;
                    }

                    if (trxInfo.TransactionResponse.Success == 1) //good transaction
                    {
                        trxInfo.TransactionResponse.Amount = trxInfo.Amount;

                        AchTransaction t = null;

                        if (original_transid == 0)
                        {
                            t = trxInfo;
                        }
                        else
                        {
                            t = DataAccess.DataAchTransactionDao.GetAchTransaction(trxInfo.MerchantID, original_transid);
                        }

                        trxInfo.TransactionResponse.CustomerID = t.CustomerID;
                        trxInfo.TransactionResponse.CustomerName = t.CustomerName;
                        trxInfo.TransactionResponse.BillingFirstName = t.BillingFirstName;
                        trxInfo.TransactionResponse.BillingLastName = t.BillingLastName;
                        trxInfo.TransactionResponse.BillingAddress = t.BillingAddress;
                        trxInfo.TransactionResponse.BillingCity = t.BillingCity;
                        trxInfo.TransactionResponse.BillingState = t.BillingState;
                        trxInfo.TransactionResponse.BillingZip = t.BillingZip;
                        trxInfo.TransactionResponse.BillingCountry = t.BillingCountry;
                        trxInfo.TransactionResponse.BillingPhone = t.BillingPhone;
                        trxInfo.TransactionResponse.BillingFax = t.BillingFax;
                        trxInfo.TransactionResponse.BillingEmail = t.BillingEmail;
                        trxInfo.TransactionResponse.RoutingNumber = t.RoutingNumber;
                        trxInfo.TransactionResponse.AccountNumber = DataLayer.Right("    " + t.AccountNumber, 4);

                        trxInfo.TransactionResponse.ReferenceNumber = t.ReferenceNumber;

                        trxInfo.TransactionResponse.CustomInfo1 = t.CustomInfo1;
                        trxInfo.TransactionResponse.CustomInfo2 = t.CustomInfo2;
                        trxInfo.TransactionResponse.CustomInfo3 = t.CustomInfo3;
                        trxInfo.TransactionResponse.CustomInfo4 = t.CustomInfo4;
                        trxInfo.TransactionResponse.CustomInfo5 = t.CustomInfo5;
                        trxInfo.TransactionResponse.CustomInfo6 = t.CustomInfo6;
                        trxInfo.TransactionResponse.CustomInfo7 = t.CustomInfo7;
                        trxInfo.TransactionResponse.CustomInfo8 = t.CustomInfo8;
                        trxInfo.TransactionResponse.CustomInfo9 = t.CustomInfo9;
                        trxInfo.TransactionResponse.CustomInfo10 = t.CustomInfo10;
                        trxInfo.TransactionResponse.CustomInfo11 = t.CustomInfo11;
                        trxInfo.TransactionResponse.CustomInfo12 = t.CustomInfo12;
                        trxInfo.TransactionResponse.CustomInfo13 = t.CustomInfo13;
                        trxInfo.TransactionResponse.CustomInfo14 = t.CustomInfo14;
                        trxInfo.TransactionResponse.CustomInfo15 = t.CustomInfo15;
                        trxInfo.TransactionResponse.CustomInfo16 = t.CustomInfo16;
                        trxInfo.TransactionResponse.CustomInfo17 = t.CustomInfo17;
                        trxInfo.TransactionResponse.CustomInfo18 = t.CustomInfo18;
                        trxInfo.TransactionResponse.CustomInfo19 = t.CustomInfo19;
                        trxInfo.TransactionResponse.CustomInfo20 = t.CustomInfo20;

                    }

                    responseACH = trxInfo.TransactionResponse;

                    if (tType == TransactionType.GetACHTransaction)
                    {
                        response = responseACH.GetTransactionResponse();
                    }
                    else if (tType == TransactionType.ACHRecurringDebitInsert || tType == TransactionType.ACHRecurringDebitUpdate)
                    {
                        response = responseACH.GetTransactionResponseRecurring();
                    }
                    else
                    {
                        response = responseACH.ToString();
                    }

                    Log.InfoFormat("[{0}] {1} response: {2}", this._RequestID, trxInfo.TransTypeID, response);
                    //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
                    try
                    {
                        facade.UpdateTransactionRequestResponse(this._RequestID, Convert.ToString(trxInfo.TransID), response);
                    }
                    catch (Exception)
                    {

                    }
                }
                catch (Exception ex)
                {
                    Log.ErrorFormat("[{0}] A {1} was thrown in WebHostACH.ExecuteTransaction: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                    Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                    responseACH = new ResponseACH();
                    response = responseACH.ToString();
                    //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
                    try
                    {
                        facade.UpdateTransactionRequestResponse(this._RequestID, Convert.ToString(trxInfo.TransID), response);
                    }
                    catch (Exception)
                    {

                    }
                }
            }
            else
            {
                Log.ErrorFormat("[{0}] Failed to serialize ACH Request", this._RequestID);
            }

            return response;
        }

        private AchTransaction ModifyforMIDMigration(AchTransaction trxInfo)
        {
            try
            {
                bool Overwritevalues = true;
                AchTransactionFacade facade = new AchTransactionFacade();

                //This is for Backward compatability.
                switch (trxInfo.TransactionType)
                {
                    case TransactionType.Sale:
                    case TransactionType.ACHVoid:
                    case TransactionType.ACHRefund:
                    case TransactionType.GetACHTransaction:

                        AchTransaction transvalidate = facade.GetACHTransaction(trxInfo);
                        //Check if the Transaction is from the Original ZID in that case we should not overwrite the values
                        if (transvalidate.TransID > 0)
                        {
                            //We found the transaction on the old ZID.
                            Overwritevalues = false;
                        }
                        break;

                    default:
                        Overwritevalues = true;
                        break;

                }
                //Modify the Merchantkey and ZID, if you find a match on the ZID and merchant key on the request which came in.
                this.CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(trxInfo.MerchantID) && mm.OriginalMerchantKey.ToUpper().Equals(trxInfo.MerchantKey.ToUpper())).FirstOrDefault();
                if (CurrentMID != null && Overwritevalues)
                {
                    trxInfo.MerchantKey = CurrentMID.ModifiedMerchantKey;
                    trxInfo.MerchantID = CurrentMID.ModifiedZID;
                }

                return trxInfo;
            }

            catch
            {
                //there shouldn't be an exception within the try block.
                //i'm just playing it safe and suppressing the exception
                //so we don;t break production code. we'll return an
                //empty string if this method can't find an ip address
                //or if for some unforeseen reason the try throws an exception
            }

            return trxInfo;
        }
        /// <summary>
        /// works on previous ach debit
        /// </summary>
        /// <param name="trxInfo"></param>
        /// <param name="transid"></param>
        /// <returns></returns>
        private void GetAccountRoutingFromPreviousTrans(AchTransaction trxInfo, long transid)
        {
            if (transid > 0)
            {
                // trans id was passed in, so lets try and pull the account and routing for that transid
                AchTransaction tempACH = DataAchTransaction.GetInstance().GetAchTransaction(trxInfo.MerchantID, transid);

                if (tempACH != null && tempACH.TransID > 0 && tempACH.TransactionType == TransactionType.Sale)
                {
                    trxInfo.AccountNumber = tempACH.AccountNumber;
                    trxInfo.RoutingNumber = tempACH.RoutingNumber;
                }
            }
        }
    }
}
