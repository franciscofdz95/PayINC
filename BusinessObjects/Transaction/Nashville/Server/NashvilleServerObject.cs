using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using CommonUtility;
using System.Data.SqlClient;
using CommonUtility.Logging;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// Summary description for BuyPassServerObject.
    /// This is currently Version 3 (V3)
    /// </summary>
    public class NashvilleServerObject : BaseNashvilleServerObject
    {
        public NashvilleServerObject() : base()
        {
            //Initialize version specific here
        }

        protected override string Version { get { return "V3"; } }

        protected override bool SendReceiveTransaction(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            return SendReceiveTransactionV3(iProcesscode, inputInfo);
        }

        private bool SendReceiveTransactionV3(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string msgType = m_Nashvilleutil.GetMsgType(iProcesscode);

            this.strResponse = string.Empty;

            long m_transID = inputInfo.TransID;

            int platformPostId = inputInfo.Merchant.AuthPlatform.PlatformPostID;

            if (!_PlatformTimeout.ContainsKey(platformPostId))
            {
                lock (NashvilleServerObject._PlatformTimeout)
                {
                    NashvilleServerObject._PlatformTimeout.Add(platformPostId, 0);
                }
            }

            try
            {
                NashvilleLogger.LogEvent("start InitializeInput(iProcesscode) " + Version);
                InitializeInput(iProcesscode);
                NashvilleLogger.LogEvent("finish InitializeInput(iProcesscode)");

                //Log the request fields sent to FDR
                FDRStore objFDRStoreRequest = new FDRStore(this, inputInfo);

                if (NashvilleServerObject.bValidData)
                {
                    CreateRequestFormat(msgType);

                    string remoteUrl = inputInfo.Merchant.AuthPlatform.PostAddress;

                    RemServerObject remServerObject = null;

                    try
                    {
                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID + " before call to remServerObject");

                        if (remoteUrl.StartsWith("TCP"))
                            remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), remoteUrl);
                        else
                            remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), remoteUrl);

                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID + " after call to remServerObject");

                    }
                    catch (Exception exc)
                    {
                        string error = "NashvilleServerObject.SendReceiveTransactionV3 -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;
                        NashvilleLogger.LogEvent(error);
                        NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                        this.SetPostAddressActive(platformPostId, false);

                        this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

                        return false;
                    }

                    //need to create a new byte array for the request because the global 
                    //cTransRequest array always gets set to a max size of 1024 and we only
                    //want to send a req with the actual size of the req. if we don't do this
                    //then first data will fail to respond because they don't like having
                    //byte arrays with a 0 value for each trailing index after the actual req size
                    byte[] req = new byte[this.requestLen];
                    Buffer.BlockCopy(this.cTransRequest, 0, req, 0, req.Length);

                    INashvilleResponse response;
                    long reqId;

                    //code changes by Chandra for PXP-8872 (Write request response payloads for FDR Nashville to log file)
                    try
                    {
                        m_request = BitConverter.ToString(MaskRequest(msgType)).Replace("-", " ");
                        NashvilleLogger.LogEvent(string.Format("Request string for TransID [{0}] of MID [{1}] is [{2}]: ", inputInfo.TransID, inputInfo.Merchant.SettlePlatformMid, m_request));
                    }
                    catch
                    {
                        NashvilleLogger.LogEvent(string.Format("Masking the Request string failed for TransID [{0}] of MID [{1}].", inputInfo.TransID, inputInfo.Merchant.SettlePlatformMid));
                    }

                    if (iProcesscode == TransTypeID.CCAuthorizePartial || iProcesscode == TransTypeID.CCVoid)
                    {
                        NashvilleLogger.LogEvent(string.Format("Original Trans ID: [{0}], Trans ID: [{3}] - Sending {2} to '{1}'......", inputInfo.OriginalTransID, remoteUrl, iProcesscode, inputInfo.TransID));
                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID + " before call to remServerObject.SendRecvTransactionStatus()");
                        response = remServerObject.SendRecvTransactionStatus(inputInfo.OriginalTransID, req);
                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID + " after call to remServerObject.SendRecvTransactionStatus()");
                        reqId = inputInfo.OriginalTransID;
                    }
                    else
                    {
                        NashvilleLogger.LogEvent(string.Format("Trans ID [{0}] - Sending auth to '{1}'......", inputInfo.TransID, remoteUrl));
                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID + " before call to remServerObject.SendRecvTransactionStatus()");
                        response = remServerObject.SendRecvTransactionStatus(inputInfo.TransID, req);
                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID + " after call to remServerObject.SendRecvTransactionStatus()");
                        reqId = inputInfo.TransID;
                    }

                    NashvilleLogger.LogEvent(string.Format("Trans ID [{0}] - Response Status: {1}", m_transID, response.Status.ToString()));

                    if (response.Status == NashvilleResponseStatus.NashvilleReceiveTimeout
                            || response.Status == NashvilleResponseStatus.NashvilleSendTimeout)
                    {
                        for (int attempt = 1; attempt <= NashvilleServerObject.ResendAttempts; attempt++)
                        {
                            NashvilleLogger.LogEvent(string.Format("Trans ID [{0}]: Attempt {2} - Retrieving response from '{1}'......", m_transID, remoteUrl, attempt));

                            response = remServerObject.RetrieveNashvilleResponse(reqId, attempt);

                            NashvilleLogger.LogEvent(string.Format("Trans ID [{0}]: Attempt {2} - Response Status: {1}", m_transID, remoteUrl, attempt));

                            if (response.Status == NashvilleResponseStatus.Success)
                            {
                                this.cTransResponse = response.Response;
                                break;
                            }
                        }
                    }

                    if (response.Status == NashvilleResponseStatus.Success)
                    {
                        this.cTransResponse = response.Response;

                        NashvilleServerObject._PlatformTimeout[platformPostId] = 0;

                        this.responseLen = cTransResponse.Length - 1;

                        NashvilleLogger.LogEvent("response length: " + responseLen);

                        if (this.responseLen > 0 && setTransactionMsgResponse('R'))
                        {
                            //code changes by Chandra for PXP-8873 (Log all raw auth request/response payloads in the database)
                            try
                            {
                                //log the response to the database table to avoid searching on the server for any transaction
                                string res = string.Empty;

                                if (cTransResponse != null)
                                    res = BitConverter.ToString(cTransResponse).Replace("-", " ");

                                NashvilleLogger.LogEvent(string.Format("Logging the Response for TransID [{0}] of MID [{1}]: [{2}].", m_transID.ToString(), inputInfo.Merchant.SettlePlatformMid, res));
                                NashvilleLogger.LogEvent(string.Format("Commented code for LogCCTransactionRAWLog({0}, m_request, res, inputInfo.MerchantID)", m_transID.ToString()));
                            }
                            catch (Exception ex)
                            {
                                NashvilleLogger.LogEvent(string.Format("Logging Raw Request and Response to DB Failed for TransID [{0}] of MID [{1}] : exception [{2}].", m_transID.ToString(), inputInfo.Merchant.SettlePlatformMid, ex.Message));
                            }

                            try
                            {
                                NashvilleLogger.LogEvent("Logging for FDRStore insert started..");

                                //Log the response fields sent to FDR
                                FDRStore objFDRResponse = new FDRStore(this, inputInfo);
                                LogFDRStore(objFDRStoreRequest, objFDRResponse);
                            }

                            catch (Exception ex)
                            {
                                NashvilleLogger.LogEvent(string.Format("Logging FDRStore to DB Failed for TransID [{0}] of MID [{1}] : exception [{2}].", m_transID.ToString(), inputInfo.Merchant.SettlePlatformMid, ex.Message));
                            }
                            return true;
                        }

                        this.strResponse = CreateResponseFormat(Constant.RESULT_INVALID_RESPONSE_DATA, false);
                    }
                    else if (response.Status == NashvilleResponseStatus.GatewayDisconnected)
                    {
                        this.SetPostAddressActive(platformPostId, false);

                        NashvilleEmail.SendEmail("Nashville SERVER OBJECT - Gateway Socket Disconnected", "Platform Post ID " + platformPostId + " disconnected.", Processor.NotifyFromEmail, Processor.NotifyToEmail);
                    }
                    else
                    {
                        // might be a possible possible timeout? 
                        NashvilleServerObject._PlatformTimeout[platformPostId]++;

                        this.strResponse = CreateResponseFormat(Constant.RESULT_TIMEOUT, false);

                        if (NashvilleServerObject._PlatformTimeout[platformPostId] >= 3)
                        {
                            NashvilleServerObject._PlatformTimeout[platformPostId] = 0;
                            this.SetPostAddressActive(platformPostId, false);
                            NashvilleLogger.LogEvent("Timeout threshold exceeded on platform post " + platformPostId);
                        }
                    }

                }
                else
                {
                    this.strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);
                }
            }
            catch (WebException ex)
            {
                //webexception occurs when the remoting service shutdowns our connection. we'll treat this exception as a timeout
                string error = "NashvilleServerObject.SendReceiveTransactionV3 -> TransID: " + m_transID + "  Web Exception: " + ex.Message + " - " + ex.StackTrace;

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("Nashville SERVER OBJECT - Web Exception", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                NashvilleServerObject._PlatformTimeout[platformPostId]++;

                if (NashvilleServerObject._PlatformTimeout[platformPostId] >= 3)
                {
                    NashvilleServerObject._PlatformTimeout[platformPostId] = 0;
                    this.SetPostAddressActive(platformPostId, false);
                    NashvilleLogger.LogEvent(string.Format("Platform Post ID [{0}] disabled on WebException.", platformPostId));
                }

                this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

            }
            catch (RemotingException ex)
            {
                //this exception occurs when we can't contact the remoting service. the remoting service could either be shutdown
                //or not responding.
                string error = "NashvilleServerObject.SendReceiveTransactionV3 -> TransID: " + m_transID + " ->  Remoting Exception: " + ex.Message + " - " + ex.StackTrace;

                this.SetPostAddressActive(platformPostId, false);

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("Nashville SERVER OBJECT - Remoting Exception", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);
            }
            catch (Exception exc)
            {
                string error = "NashvilleServerObject.SendReceiveTransactionV3 -> TransID: " + m_transID + "  -> [" + exc.GetType().ToString().ToUpper() + "] " + exc.Message + " - " + exc.StackTrace;

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                NashvilleServerObject._PlatformTimeout[platformPostId]++;

                if (NashvilleServerObject._PlatformTimeout[platformPostId] >= 3)
                {
                    NashvilleServerObject._PlatformTimeout[platformPostId] = 0;

                    this.SetPostAddressActive(platformPostId, false);

                    NashvilleLogger.LogEvent(string.Format("Platform Post ID [{0}] disabled on {1}.", platformPostId, exc.GetType().ToString().ToUpper()));
                }

                this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);
            }

            return false;
        }

        override protected void InitializeInput(TransTypeID itransType, bool isTimeoutReversal = false)
        {
            try
            {
                #region " Testing "

                //if ((m_inputInfo.MarketSegment.ToLower().IndexOf("retail") >= 0)
                //    || (m_inputInfo.ReferenceNumber.ToLower().IndexOf("retail") >= 0))
                //{
                //    // retail test
                //    m_inputInfo.Merchant.Classification = "00";
                //    m_inputInfo.Merchant.SicCode = "5993";
                //    m_inputInfo.Merchant.TID = "1580750";
                //    m_inputInfo.Merchant.AuthPlatformMid = "510159390101921";

                //    //Org
                //    //m_inputInfo.Merchant.SicCode = "5941";
                //    //m_inputInfo.Merchant.TID = "1005439";
                //    //m_inputInfo.Merchant.AuthPlatformMid = "510159390100238";
                //}

                //For Recurring Ruls testing
                //if ((m_inputInfo.MarketSegment.ToLower().IndexOf("ecommerce") >= 0)
                //   || (m_inputInfo.ReferenceNumber.ToLower().IndexOf("ecommerce") >= 0))
                //{
                //    // ecommerce test
                //    m_inputInfo.Merchant.Classification = "59";
                //    m_inputInfo.Merchant.SicCode = "5968";
                //    m_inputInfo.Merchant.TID = "1461759";
                //    m_inputInfo.Merchant.AuthPlatformMid = "000846649064884";
                //}

                //if ((m_inputInfo.MarketSegment.ToLower().IndexOf("ecommerce") >= 0)
                //    || (m_inputInfo.ReferenceNumber.ToLower().IndexOf("ecommerce") >= 0))
                //{
                //    // ecommerce test
                //    m_inputInfo.Merchant.Classification = "59";
                //    m_inputInfo.Merchant.SicCode = "5968";
                //    m_inputInfo.Merchant.TID = "1582732";
                //    m_inputInfo.Merchant.AuthPlatformMid = "000318000000323";
                //    //m_inputInfo.Merchant.AuthPlatformMid = "5482984000908774";

                //    //Org
                //    //m_inputInfo.Merchant.SicCode = "5964";
                //    //m_inputInfo.Merchant.TID = "1005440";
                //    //m_inputInfo.Merchant.AuthPlatformMid = "510159390700300";
                //}

                //if ((m_inputInfo.MarketSegment.ToLower().IndexOf("moto") >= 0)
                //    || (m_inputInfo.ReferenceNumber.ToLower().IndexOf("moto") >= 0))
                //{
                //    // moto test
                //    m_inputInfo.Merchant.Classification = "08";
                //    m_inputInfo.Merchant.SicCode = "6300";
                //    m_inputInfo.Merchant.TID = "1582735";
                //    m_inputInfo.Merchant.AuthPlatformMid = "000318000000325";
                //    // m_inputInfo.Merchant.AuthPlatformMid = "5482984000708646";

                //    //Org
                //    //m_inputInfo.Merchant.SicCode = "5968";
                //    //m_inputInfo.Merchant.TID = "1005441";
                //    //m_inputInfo.Merchant.AuthPlatformMid = "510159390101921";
                //}
                #endregion

                string field43 = string.Empty;
                string MCC = m_inputInfo.Merchant.SicCode;

                if (m_inputInfo.CardType == CardType.CT_306_VISA_04_16)
                    MCC = m_inputInfo.Merchant.VisaSicCode;

                switch (itransType)
                {
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:
                    case TransTypeID.CCReturn:
                    case TransTypeID.CCCreditReversal:
                    case TransTypeID.CCReturnBlind:

                        #region " Mandatory Fields "

                        DE_002PrimaryAccountNumStr = m_inputInfo.CardNumber;

                        //check to see if this is a recurring or rebill transaction, if it's either a 
                        //recurring or rebill then we'll just set the processing code for nashville
                        //according the nashville 8583 specs see page Bitmap 3 - Processing Code
                        if (((!string.IsNullOrWhiteSpace(this.m_inputInfo.SourceApp) && RecurringSources.Contains(this.m_inputInfo.SourceApp.Trim().ToUpper()))
                            || this.m_inputInfo.IsRecurring) && !this.m_inputInfo.IsPrepaidCard)
                        {
                            if (m_inputInfo.IsStoredCredentialEnabled)
                            {
                                if ((this.m_inputInfo.IsMITSubsequent))
                                    DE_003ProcessingCode = "500000";
                                else if (this.m_inputInfo.Amount > 0 && (m_inputInfo.CardType == CardType.CT_307_AMEX_03_15 || m_inputInfo.CardType == CardType.CT_305_MasterCard_05_16
                                    || m_inputInfo.CardType == CardType.CT_315_MasterCard_07_16 || m_inputInfo.CardType == CardType.CT_305_MasterCard_36_16))
                                    DE_003ProcessingCode = "500000";

                                else
                                    DE_003ProcessingCode = "000000";
                            }
                            else
                                DE_003ProcessingCode = "500000";
                        }
                        else if (m_inputInfo.IsOnlineRefundAuth)
                            DE_003ProcessingCode = "200000";
                        else
                        {
                            //8.11.5.   Recurring Transactions 
                            if ((m_inputInfo.CardType == CardType.CT_307_AMEX_03_15 || m_inputInfo.CardType == CardType.CT_305_MasterCard_05_16 || m_inputInfo.CardType == CardType.CT_315_MasterCard_07_16
                                || m_inputInfo.CardType == CardType.CT_305_MasterCard_36_16) && m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && m_inputInfo.Amount > 0)
                            {
                                DE_003ProcessingCode = "500000";
                            }
                            else
                            {
                                DE_003ProcessingCode = "000000";
                            }
                        }

                        DE_004TransactionAmt = m_inputInfo.Amount.ToString();
                        DE_011SystemsTraceAuditNum = m_inputInfo.TransID.ToString();

                        DE_012TransmissionLocalDateNTime = DateTime.Now.ToString("hhmmss");
                        DE_013DateLocalTrans = DateTime.Now.ToString("MMdd");

                        //Code changes by Chandra for PXP-12931
                        DE_018MerchantType = MCC;

                        DE_041CardAcceptorTerminalID = m_inputInfo.Merchant.TID.PadLeft(8, '0');

                        // this field is composed of fields 11 and 41 therefore must be set after fields 11 and 41 have been set!
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 4) + DE_041CardAcceptorTerminalID.Substring(DE_041CardAcceptorTerminalID.Length - 2) + DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 6);

                        if (itransType.Equals(TransTypeID.CCCreditReversal) && m_inputInfo.IsOnlineRefundAuth)
                        {
                            DE_038AuthCode = m_inputInfo.AuthCode;
                        }

                        DE_042CardAcceptorMerchantID = m_inputInfo.Merchant.AuthPlatformMid;

                        //added by chandra for PXP-9740 and PXP-9741
                        field43 = BuildField043Request();
                        if (!string.IsNullOrEmpty(field43))
                            DE_043CardAcceptorNameNLocWithSpace = field43;

                        DE_059MerchantZipCodeStr = m_inputInfo.Merchant.BusinessZip;

                        #endregion

                        #region " Conditional Fields "

                        DE_014ExpirationDate = m_inputInfo.CardExpDateMMYY;
                        DE_024NetworkIntID = "001";

                        DE_007TransmissionDateNTimeDT = DateTime.UtcNow;
                        DE_049TransCurrencyCode = "840";  // USA                             

                        #endregion

                        #region " Optional Fields "

                        //DE_031AcquirerReferenceDataStr = "1";

                        //Ani: START: Ref - 5.4.11.   Bitmap 22 — POS Entry Mode+ PIN Capability 
                        if (m_inputInfo.IsStoredCredentialEnabled)
                        {
                            if (m_inputInfo.CardType == CardType.CT_307_AMEX_03_15)
                                DE_022POSEntryMode = "092";
                            if (m_inputInfo.CardType == CardType.CT_302_Discover_06_16)
                                DE_022POSEntryMode = "820";
                        }
                        //Ani: END : SC

                        if (string.IsNullOrEmpty(m_inputInfo.TrackData2)) // do not require AVS for Retail swipe transactions                        
                        {
                            if (itransType.Equals(TransTypeID.CCCreditReversal) && m_inputInfo.EntryModeOriginal == 301)
                            {
                                DE_022POSEntryMode = "902";
                            }
                            else
                            {
                                DE_022POSEntryMode = "012";  // keyed        
                            }
                            //Ani: Stored Credentials
                            if (m_inputInfo.IsStoredCredentialEnabled)
                            {
                                if (m_inputInfo.Merchant.Classification == Constants.CLASSIFICATION_ECOMM && (m_inputInfo.CardType == CardType.CT_305_MasterCard_05_16
                                    || m_inputInfo.CardType == CardType.CT_315_MasterCard_07_16 || m_inputInfo.CardType == CardType.CT_305_MasterCard_36_16)) // As per FDR  - Applicable for MOTO & EComm only!!!
                                    DE_022POSEntryMode = "102";
                            }
                            //Ani: End
                            if (!(itransType.Equals(TransTypeID.CCCreditReversal) && m_inputInfo.IsOnlineRefundAuth) && (!string.IsNullOrEmpty(m_inputInfo.BillingAddress) && !string.IsNullOrEmpty(m_inputInfo.BillingZip)))
                            {
                                DE_048AdditionalPrivateData = SetVarDataElement(SetAVSField_DE_048AdditionalPrivateData(m_inputInfo.BillingAddress, m_inputInfo.BillingZip), "");
                            }

                            //Sravan
                            if (m_inputInfo.IsStoredCredentialEnabled)
                            {
                                if (m_inputInfo.IsCITSubsequent || m_inputInfo.IsMITSubsequent || m_inputInfo.IsUnscheduledSubsequent)
                                {
                                    DE_022POSEntryMode = "102";
                                }
                            }
                            //END:Sravan
                        }
                        else
                        {
                            DE_035Track2DataStr = m_inputInfo.TrackData2;
                            DE_022POSEntryMode = "902";
                            //Sravan
                            if (m_inputInfo.IsStoredCredentialEnabled)
                            {
                                if (m_inputInfo.IsCITSubsequent || m_inputInfo.IsMITSubsequent || m_inputInfo.IsUnscheduledSubsequent)
                                {
                                    DE_022POSEntryMode = "102";
                                }
                            }
                            //End:Sravan
                        }

                        DE_063AdditionalPrivateData = this.BuildField063Request(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);

                        if (m_inputInfo.Merchant.Classification == "00")  // applicable to retail only!!!
                        {
                            DE_060AdditionalPOSInfo = "42";

                            if (m_inputInfo.IsStoredCredentialEnabled)
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.IsMITSubsequent, this.m_inputInfo.Amount, this.m_inputInfo);
                            else if (m_inputInfo.IsOnlineRefundAuth)
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, itransType, this.m_inputInfo.IsOnlineRefundAuth);
                            else
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.Amount, this.m_inputInfo);
                            //DE_022POSEntryMode = "902"; // swipe: even though trans is keyed this field needs to be swiped because pos entry for can only be 1 for both swipe/keyed.                            
                        }
                        else  // moto and ecommerce
                        {
                            DE_060AdditionalPOSInfo = "01";

                            if (m_inputInfo.IsStoredCredentialEnabled)
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.IsMITSubsequent, this.m_inputInfo.Amount, this.m_inputInfo);
                            else if (m_inputInfo.IsOnlineRefundAuth)
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, itransType, this.m_inputInfo.IsOnlineRefundAuth);

                            else
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.Amount, this.m_inputInfo);
                        }

                        #endregion

                        break;

                    case TransTypeID.CCAuthorizePartial:

                        #region " Mandatory Fields "

                        DE_002PrimaryAccountNumStr = m_inputInfo.CardNumber;

                        // ProcessingCode = 200000 is for partial reversal
                        DE_003ProcessingCode = "200000";

                        if (m_inputInfo.Amount == m_inputInfo.OriginalAmount)
                            DE_003ProcessingCode = "000000";

                        DE_004TransactionAmt = m_inputInfo.Amount.ToString();
                        DE_011SystemsTraceAuditNum = m_inputInfo.OriginalTransID.ToString();  // Nashville ISO8583 Specs pg.4-9

                        //Code changes by Chandra for PXP-12931
                        DE_018MerchantType = MCC;

                        DE_038AuthCode = m_inputInfo.AuthCode;

                        DE_041CardAcceptorTerminalID = m_inputInfo.Merchant.TID.PadLeft(8, '0');

                        // this field is composed of fields 11 and 41 therefore must be set after fields 11 and 41 have been set!
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 4) + DE_041CardAcceptorTerminalID.Substring(DE_041CardAcceptorTerminalID.Length - 2) + DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 6);
                        DE_042CardAcceptorMerchantID = m_inputInfo.Merchant.AuthPlatformMid;
                        DE_059MerchantZipCodeStr = m_inputInfo.Merchant.BusinessZip;

                        #endregion

                        #region " Conditional Fields "

                        DE_014ExpirationDate = m_inputInfo.CardExpDateMMYY;
                        DE_024NetworkIntID = "001";
                        DE_049TransCurrencyCode = "840";  // USA

                        DE_007TransmissionDateNTimeDT = DateTime.UtcNow;

                        #endregion

                        #region " Optional Fields "

                        if (m_inputInfo.Merchant.Classification == "00")  // applicable to retail only!!!
                        {
                            if (m_inputInfo.EntryModeOriginal == 301)
                                DE_022POSEntryMode = "902";
                            else
                                DE_022POSEntryMode = "012";

                            DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.Amount, this.m_inputInfo);
                            DE_063AdditionalPrivateData = this.BuildField063Request(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);

                            if (m_inputInfo.CardType == CardType.CT_306_VISA_04_16)  // override for VISA per specs (visa only special case)
                                DE_025POSConditionCode = "00";
                        }
                        else
                        {
                            DE_022POSEntryMode = "012";
                            DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.Amount, this.m_inputInfo);
                            DE_063AdditionalPrivateData = this.BuildField063Request(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);
                        }

                        #endregion
                        break;

                    case TransTypeID.CCVoid:

                        #region " Mandatory Fields "

                        DE_002PrimaryAccountNumStr = m_inputInfo.CardNumber;

                        DE_003ProcessingCode = "000000";

                        DE_004TransactionAmt = m_inputInfo.Amount.ToString();
                        DE_011SystemsTraceAuditNum = m_inputInfo.OriginalTransID.ToString();  // Nashville ISO8583 Specs pg.4-9

                        //Code changes by Chandra for PXP-12931
                        DE_018MerchantType = MCC;

                        DE_038AuthCode = m_inputInfo.AuthCode;

                        DE_041CardAcceptorTerminalID = m_inputInfo.Merchant.TID.PadLeft(8, '0');

                        // this field is composed of fields 11 and 41 therefore must be set after fields 11 and 41 have been set!
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 4) + DE_041CardAcceptorTerminalID.Substring(DE_041CardAcceptorTerminalID.Length - 2) + DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 6);
                        DE_042CardAcceptorMerchantID = m_inputInfo.Merchant.AuthPlatformMid;
                        DE_059MerchantZipCodeStr = m_inputInfo.Merchant.BusinessZip;

                        #endregion

                        #region " Conditional Fields "

                        DE_014ExpirationDate = m_inputInfo.CardExpDateMMYY;
                        DE_024NetworkIntID = "001";
                        DE_049TransCurrencyCode = "840";  // USA

                        DE_007TransmissionDateNTimeDT = DateTime.UtcNow;
                        //DE_032AcquiringIDStr = "000000000012";

                        //added by chandra for PXP-9740 and PXP-9741
                        field43 = BuildField043Request();
                        if (!string.IsNullOrEmpty(field43))
                            DE_043CardAcceptorNameNLocWithSpace = field43;
                        #endregion

                        #region " Optional Fields "

                        if (m_inputInfo.Merchant.Classification == "00")  // applicable to retail only!!!
                        {
                            DE_060AdditionalPOSInfo = "42";

                            if (m_inputInfo.EntryModeOriginal == 301)
                                DE_022POSEntryMode = "902";
                            else if (string.IsNullOrEmpty(m_inputInfo.TrackData2)) // do not require AVS for Retail swipe transactions                        
                            {
                                DE_022POSEntryMode = "012";
                            }
                            else
                                DE_022POSEntryMode = "902";

                            if (m_inputInfo.TransTypeID.Equals(TransTypeID.CCVoid))
                            {
                                if ((!m_inputInfo.IsStoredCredentialEnabled) && m_inputInfo.EntryMode == 301)
                                    DE_022POSEntryMode = "902";
                                else
                                    DE_022POSEntryMode = "012";  // keyed                             
                            }

                            if (m_inputInfo.IsStoredCredentialEnabled)
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.IsMITSubsequent, this.m_inputInfo.Amount, this.m_inputInfo);
                            else
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.Amount, this.m_inputInfo);
                            DE_063AdditionalPrivateData = this.BuildField063Request(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);

                            if (m_inputInfo.CardType == CardType.CT_306_VISA_04_16)  // override for VISA per specs (visa only special case)
                                DE_025POSConditionCode = "00";
                        }
                        else    // moto and ecommerce
                        {
                            DE_060AdditionalPOSInfo = "01";

                            //Ani: Stored Credentials
                            if (m_inputInfo.IsStoredCredentialEnabled)
                            {
                                if (m_inputInfo.Merchant.Classification == "08" || m_inputInfo.Merchant.Classification == "59") // As per FDR  - Applicable for MOTO & EComm only!!!
                                    DE_022POSEntryMode = "102";
                            }
                            //Ani: End
                            else
                                DE_022POSEntryMode = "012";

                            if (m_inputInfo.IsStoredCredentialEnabled)
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.IsMITSubsequent, this.m_inputInfo.Amount, this.m_inputInfo);
                            else
                                DE_025POSConditionCode = m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.Amount, this.m_inputInfo);
                            DE_063AdditionalPrivateData = this.BuildField063Request(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);

                            //Ani: Start: SC: Commented below code as per the FDR SC - Reversal 
                            //if (!m_inputInfo.IsStoredCredentialEnabled)
                            //{
                            //    if (m_inputInfo.CardType == CardType.CT_306_VISA_04_16)  // override for VISA per specs (visa only special case)
                            //        DE_025POSConditionCode = "00";
                            //}
                            //Ani: End: SC:
                        }

                        #endregion
                        break;

                    case TransTypeID.CCCommTest:

                        MessageType = NashvilleConstant.MESSAGE_TYPE_NETWORK_MANAGEMENT_REQUEST;

                        #region " Mandatory Fields "

                        Random r = new Random();

                        m_inputInfo.TransID = r.Next(100000, 999999);
                        DE_011SystemsTraceAuditNum = m_inputInfo.TransID.ToString();
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum;
                        DE_070NetworkManagementInfoCode = NashvilleConstant.NETWORK_MANAGEMENT_INFORMATION_CODE;

                        #endregion

                        #region " Conditional Fields "

                        // NONE

                        #endregion

                        #region " Optional Fields "
                        //convert the date time to universal date time
                        DE_007TransmissionDateNTimeDT = DateTime.UtcNow;

                        #endregion

                        #region " test 0800 trans that works 2010-02-09, 2010-02-24 "
                        /*
                        cTransRequest = new byte[38];
                        cTransRequest[0] = 0x02;
                        cTransRequest[1] = 0x46;
                        cTransRequest[2] = 0x44;
                        cTransRequest[3] = 0x02;

                        //message length
                        cTransRequest[4] = 0x00;
                        cTransRequest[5] = 0x1c;

                        // message length count starts here
                        // mti
                        cTransRequest[6] = 0x08;
                        cTransRequest[7] = 0x00;

                        // first 8
                        cTransRequest[8] = 0x82;
                        cTransRequest[9] = 0x20;
                        cTransRequest[10] = 0x0;
                        cTransRequest[11] = 0x0;
                        cTransRequest[12] = 0x0;
                        cTransRequest[13] = 0x0;                        
                        cTransRequest[14] = 0x0;
                        cTransRequest[15] = 0x0;

                        // second 8
                        cTransRequest[16] = 0x04;
                        cTransRequest[17] = 0x0;
                        cTransRequest[18] = 0x0;
                        cTransRequest[19] = 0x0;
                        cTransRequest[20] = 0x0;
                        cTransRequest[21] = 0x0;
                        cTransRequest[22] = 0x0;
                        cTransRequest[23] = 0x0;

                        cTransRequest[24] = 0x08;
                        cTransRequest[25] = 0x26;
                        cTransRequest[26] = 0x09;
                        cTransRequest[27] = 0x32;
                        cTransRequest[28] = 0x24;

                        cTransRequest[29] = 0x00;
                        cTransRequest[30] = 0x00;
                        cTransRequest[31] = 0x01;

                        cTransRequest[32] = 0x03;
                        cTransRequest[33] = 0x01;
                        // message length count ends here

                        // trailer
                        cTransRequest[34] = 0x03;
                        cTransRequest[35] = 0x46;
                        cTransRequest[36] = 0x44;
                        cTransRequest[37] = 0x03;

                        requestLen = cTransRequest.Length;
                        */
                        #endregion

                        break;
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogError("InitializeInput --> " + itransType + " --> " + ex.Message);
                bValidData = false;
            }
        }

        override protected byte[] BuildTable14()
        {
            byte[] data = null;

            int index = 0;
            List<GenericListItem> lastResponseTransData = new List<GenericListItem>();

            switch (m_inputInfo.CardType)
            {
                case CardType.CT_306_VISA_04_16:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0
                    data[index++] = 0x48;  // length (BCD)  : 48
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4
                                           //SC-Reversal Only
                                           //Removed IsRecurring 
                                           // Per Recert COF We Just need to send InitialTransID from the Initial-Recurring Transaction's Response received rest all the fields like ACI, ValidationCode, Amountetc. will be from Request.
                                           //(m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) || m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))) ||
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {

                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // I have assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                        data[index++] = 0x59;  // ACI -> Y
                    if (m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.IsUnscheduledSubsequent || m_inputInfo.IsMITSubsequent))
                    {
                        //string lastResponseTransID = m_Nashvilleutil.GetLastResponseTransID(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);// m_inputInfo.ResponseTransID;
                        //index = m_Nashvilleutil.FormulateStringToByte(data, index, lastResponseTransID);

                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    //SC-Reversal Only
                    //Removed IsRecurring 
                    else if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) || m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))) || (m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        string transID = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, transID); // I have assigned Table14Response to ItemValue
                    }
                    else
                    {
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                    }
                    //SC-Reversal Only
                    //Removed IsRecurring 
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        string validationCode = lastResponseTransData[0].ItemValue.ToString().Substring(16, 4);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, validationCode); // I have assigned Table14Response to ItemValue
                    }
                    else
                    {
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                    }
                    //Ani: MSDI should be B for all recurring transactions
                    if (m_inputInfo.IsRecurring && m_inputInfo.IsMITSubsequent)
                        data[index++] = 0x42;  // Market Specific Data Indicator -> <B>
                    else
                        data[index++] = 0x20;  // Market Specific Data Indicator -> <SPACE>
                    data[index++] = 0x20;  // RPS -> <SPACE>
                                           //SC-Reversal Only
                                           //Removed IsRecurring 
                    if ((m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        string rightpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, rightpaddedAuthAmount); // First Auth Amt
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, rightpaddedAuthAmount); // Total Auth Amt
                    }
                    else
                    {
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0

                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                    }
                    #endregion

                    break;

                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_315_MasterCard_07_16:
                case CardType.CT_305_MasterCard_36_16:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0
                    data[index++] = 0x48;  // length (BCD)  : 48
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4

                    lastResponseTransData.Clear();
                    lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);

                    //SC-Reversal Only
                    //Removed IsRecurring
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        //data[index++] = 0x41;  // ACI -> A

                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // I have assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                        data[index++] = 0x59;  // ACI -> Y
                                               //SC-Reversal Only
                                               //Removed IsRecurring
                                               //Added IsMITSubsequent for Inhouse Recurring Rule certification
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) || m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))) || (m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMITSubsequent))
                    {
                        if (lastResponseTransData != null && lastResponseTransData.Count > 0)
                        {
                            string bankNetDate = lastResponseTransData[0].ItemValue.ToString().Substring(1, 4);
                            index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetDate); // BankNet Date
                        }
                        //Else set to default
                        else
                        {
                            data[index++] = 0x20;  // BankNet Date -> <SPACE>
                            data[index++] = 0x20;  // BankNet Date -> <SPACE>
                            data[index++] = 0x20;  // BankNet Date -> <SPACE>
                            data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        }

                    }
                    else
                    {
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                    }
                    //SC-Reversal Only
                    //Removed IsRecurring
                    //Added IsMITSubsequent for Inhouse Recurring Rule certification
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) || m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))) || (m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMITSubsequent))  //||  m_inputInfo.IsMITSubsequent 
                    {
                        string bankNetRef = string.Empty;
                        if (lastResponseTransData.Count.Equals(0))
                            bankNetRef = m_inputInfo.InitialTransactionID.Trim().Substring(4, 9);
                        else
                            bankNetRef = lastResponseTransData[0].ItemValue.ToString().Substring(5, 9).Trim();
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetRef); // BankNet Ref
                    }

                    else
                    {
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                    }
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    if (m_inputInfo.Merchant.Classification.Equals("00") && (m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        string cvcError = lastResponseTransData[0].ItemValue.ToString().Substring(16, 1).Trim();
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, cvcError); //CVC Error 
                    }
                    else
                        data[index++] = 0x20;  // CVC Error    -> <SPACE>
                    data[index++] = 0x20;  // POS Entry    -> <SPACE>
                    if ((m_inputInfo.Merchant.Classification.Equals("00") && m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        string transEditError = lastResponseTransData[0].ItemValue.ToString().Substring(18, 1).Trim();
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, transEditError); //  Trans Edit Er
                    }
                    else
                        data[index++] = 0x20;  // Trans Edit Er-> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Market Spec  -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>                                                            
                                           //SC-Reversal Only
                                           //Removed IsRecurring
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        string rightpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, rightpaddedAuthAmount); // Total Authorized Amount
                    }
                    else
                    {
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                    }
                    #endregion

                    break;

                case CardType.CT_307_AMEX_03_15:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0
                    data[index++] = 0x48;  // length (BCD)  : 48
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4
                    data[index++] = 0x58;  // AMEX Indicator -> X
                    if (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMITSubsequent)
                    {
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    else if (m_inputInfo.TransTypeID.Equals(TransTypeID.CCVoid))
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);

                        string transID = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, transID); // I have assigned Table14Response to ItemValue
                    }
                    else
                    {
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                    }
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    if (m_inputInfo.TransTypeID.Equals(TransTypeID.CCVoid))
                    {
                        string posData = lastResponseTransData[0].ItemValue.ToString().Substring(22, 12);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, posData); // I have assigned Table14Response to ItemValue
                    }
                    else
                    {
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                        data[index++] = 0x20;  // POS Data -> <SPACE>
                    }
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>

                    #endregion

                    break;

                case CardType.CT_302_Discover_06_16:
                case CardType.CT_310_Diners_03_14:
                case CardType.CT_309_JCB_03_16:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0
                    data[index++] = 0x48;  // length (BCD)  : 48
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4
                    data[index++] = 0x58;  // ACI -> X
                                           //SC-Reversal Only
                                           //Removed IsRecurring
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) || m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))) || (m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);

                        string nrid = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, nrid); //Per the discussion with FDR - NRID is equivalent to transID
                    }
                    else if (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMITSubsequent)
                    {
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    else
                    {
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                    }
                    data[index++] = 0x20;  // Filler -> <SPACE>
                    data[index++] = 0x20;  // Filler -> <SPACE>
                    data[index++] = 0x20;  // Filler -> <SPACE>
                    data[index++] = 0x20;  // Filler -> <SPACE>
                    data[index++] = 0x20;  // Filler -> <SPACE>
                    data[index++] = 0x20;  // Filler -> <SPACE>
                    if (m_inputInfo.TransTypeID.Equals(TransTypeID.CCVoid))
                    {
                        string leftpaddedFirstAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, leftpaddedFirstAuthAmount); // First Authorized Amount
                    }
                    else
                    {
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                    }
                    //SC-Reversal Only
                    //Removed IsRecurring
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        string leftpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, leftpaddedAuthAmount); // Total Authorized Amount
                    }
                    else
                    {
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                    }
                    #endregion

                    break;

                default:

                    data = null;

                    break;
            }

            return data;
        }

        override protected byte[] BuildTable14CreditCardCreditReversal()
        {
            byte[] data = null;

            int index = 0;
            List<GenericListItem> lastResponseTransData = new List<GenericListItem>();
            if (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal)
            {
                lastResponseTransData.Clear();
                lastResponseTransData = m_Nashvilleutil.GetOrgTransData(m_inputInfo.OriginalTransID);
            }

            switch (m_inputInfo.CardType)
            {
                case CardType.CT_306_VISA_04_16:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0
                    data[index++] = 0x48;  // length (BCD)  : 48
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4
                    //SC-Reversal Only
                    if (m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {

                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // Ani assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else if (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal)
                    {
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // Ani assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                        data[index++] = 0x59;  // ACI -> Y
                    if (m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.IsUnscheduledSubsequent || m_inputInfo.IsMITSubsequent))
                    {
                        //string lastResponseTransID = m_Nashvilleutil.GetLastResponseTransID(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);// m_inputInfo.ResponseTransID;
                        //index = m_Nashvilleutil.FormulateStringToByte(data, index, lastResponseTransID);

                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    //SC-Reversal Only
                    else if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid)) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string transID = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, transID); // I have assigned Table14Response to ItemValue
                    }
                    else
                    {
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                    }
                    //SC-Reversal Only
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid)) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {

                        string validationCode = lastResponseTransData[0].ItemValue.ToString().Substring(16, 4);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, validationCode); // I have assigned Table14Response to ItemValue
                    }
                    else
                    {
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                        data[index++] = 0x20;  // Validation Code -> <SPACE>
                    }
                    //Ani: MSDI should be B for all recurring transactions
                    if (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsRecurring && m_inputInfo.IsMITSubsequent)
                        data[index++] = 0x42;  // Market Specific Data Indicator -> <B>
                    else
                        data[index++] = 0x20;  // Market Specific Data Indicator -> <SPACE>
                    data[index++] = 0x20;  // RPS -> <SPACE>
                    //SC-Reversal Only
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid)) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string rightpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, rightpaddedAuthAmount); // First Auth Amt
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, rightpaddedAuthAmount); // Total Auth Amt
                    }
                    else
                    {
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0

                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                    }
                    #endregion

                    break;

                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_315_MasterCard_07_16:
                case CardType.CT_305_MasterCard_36_16:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0
                    data[index++] = 0x48;  // length (BCD)  : 48
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4
                    //SC-Reversal Only
                    if (m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);
                        //data[index++] = 0x41;  // ACI -> A

                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // Ani assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else if (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal)
                    {
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // Ani assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                        data[index++] = 0x59;  // ACI -> Y
                    //SC-Reversal Only
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid)) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string bankNetDate = lastResponseTransData[0].ItemValue.ToString().Substring(1, 4);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetDate); // BankNet Date
                    }
                    else
                    {
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                    }
                    //SC-Reversal Only
                    if ((m_inputInfo.IsStoredCredentialEnabled && ((m_inputInfo.TransTypeID == TransTypeID.CCVoid) || m_inputInfo.IsMITSubsequent)) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string bankNetRef = string.Empty;
                        if (lastResponseTransData.Count.Equals(0))
                            bankNetRef = m_inputInfo.InitialTransactionID.Trim().Substring(4, 9);
                        else
                            bankNetRef = lastResponseTransData[0].ItemValue.ToString().Substring(5, 9).Trim();
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetRef); // BankNet Ref
                    }

                    else
                    {
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                        data[index++] = 0x20;  // BankNet Ref  -> <SPACE>
                    }
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // CVC Error    -> <SPACE>
                    data[index++] = 0x20;  // POS Entry    -> <SPACE>
                    data[index++] = 0x20;  // Trans Edit Er-> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Market Spec  -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>                                                            
                    //SC-Reversal Only
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid)) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string rightpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, rightpaddedAuthAmount); // Total Authorized Amount


                    }
                    else
                    {
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                    }
                    #endregion

                    break;

                case CardType.CT_307_AMEX_03_15:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0
                    data[index++] = 0x48;  // length (BCD)  : 48
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4
                    data[index++] = 0x58;  // AMEX Indicator -> X
                    if (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMITSubsequent)
                    {
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    else
                    {
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                    }
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // POS Data -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>

                    #endregion

                    break;

                case CardType.CT_302_Discover_06_16:
                case CardType.CT_310_Diners_03_14:
                case CardType.CT_309_JCB_03_16:

                    data = new byte[50];

                    #region " data "

                    data[index++] = 0x00;  // length (BCD)  : 0  //Length Attribute -> Length of data to follow —  (Appears at beginning of field 63, not at beginning of each table) 
                    data[index++] = 0x48;  // length (BCD)  : 48 //Table Length -> 00 48 —  Length of data in this table 
                    data[index++] = 0x31;  // table id (HEX): 1
                    data[index++] = 0x34;  // table id (HEX): 4
                    data[index++] = 0x58;  // ACI -> X
                    //SC-Reversal Only
                    if (m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);

                        string nrid = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, nrid); //Per the discussion with FDR - NRID is equivalent to transID
                    }
                    else if (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal)
                    {
                        string nrid = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, nrid); //Per the discussion with FDR - NRID is equivalent to transID
                    }
                    else if (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMITSubsequent)
                    {
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    else
                    {
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                        data[index++] = 0x20;  // Tran ID -> <SPACE>
                    }
                    data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                    data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                    data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                    data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                    data[index++] = 0x20;  // Filler (Market Specific Data Indicator) -> <SPACE>
                    data[index++] = 0x20;  // Filler (RPS)-> <SPACE>

                    //SC-Reversal Only
                    if ((m_inputInfo.IsStoredCredentialEnabled && (m_inputInfo.TransTypeID == TransTypeID.CCVoid)) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string leftpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, leftpaddedAuthAmount); // First Auth Amt
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, leftpaddedAuthAmount); // Total Authorized Amount
                    }
                    else
                    {

                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0
                        data[index++] = 0x30;  // First Authorized Amount -> 0

                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                        data[index++] = 0x30;  // Total Authorized Amount -> 0
                    }
                    #endregion

                    break;

                default:

                    data = null;

                    break;
            }

            return data;
        }

        override protected byte[] BuildTable60(string applicationType, string sourceApp)
        {
            switch (applicationType)
            {
                case "00":  // RETAIL

                    // does not apply to retail merchants
                    // omit this field

                    return null;

                case "08":  // MOTO

                    //Ani:Start:SC
                    switch (m_inputInfo.CardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_310_Diners_03_14:

                            byte[] data = new byte[6];

                            int index = 0;

                            data[index++] = 0x00;  // length   : 0
                            data[index++] = 0x04;  // length   : 4
                            data[index++] = 0x36;  // table id : 6
                            data[index++] = 0x30;  // table id : 0

                            if (((!string.IsNullOrWhiteSpace(this.m_inputInfo.SourceApp) && RecurringSources.Contains(this.m_inputInfo.SourceApp.Trim().ToUpper()))
                                || this.m_inputInfo.IsRecurring) && !this.m_inputInfo.IsPrepaidCard)
                            {
                                switch (m_inputInfo.CardType)
                                {
                                    case CardType.CT_306_VISA_04_16:
                                    case CardType.CT_302_Discover_06_16:
                                    case CardType.CT_309_JCB_03_16:
                                    //case CardType.CT_307_AMEX_03_15:
                                    case CardType.CT_310_Diners_03_14:
                                        if (this.m_inputInfo.IsMITSubsequent)
                                        {
                                            data[index++] = 0x30;  // recurring/rebill: 0
                                            data[index++] = 0x32;  // recurring/rebill: 2  
                                        }
                                        else
                                        {
                                            if (m_inputInfo.CardType == CardType.CT_306_VISA_04_16 || m_inputInfo.CardType == CardType.CT_302_Discover_06_16)
                                                return null;
                                            else
                                            {
                                                data[index++] = 0x30;  // ecommerce: 0
                                                data[index++] = 0x32;  // ecommerce: 2 
                                            }
                                        }
                                        break;

                                    default:
                                        data[index++] = 0x30;  // ecommerce: 0
                                        data[index++] = 0x32;  // ecommerce: 2  
                                        break;
                                }
                            }
                            else
                            {
                                //per re-cert 1. MC and AMEX 2. non COF 3.Initial Recurring Transaction must have table 60
                                if (!m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING)
                                    && (m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_05_16) || m_inputInfo.CardType.Equals(CardType.CT_315_MasterCard_07_16)
                                    || m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_36_16) || m_inputInfo.CardType.Equals(CardType.CT_307_AMEX_03_15)) && m_inputInfo.Amount > 0)
                                {
                                    data[index++] = 0x30;  // ecommerce: 0
                                    data[index++] = 0x32;  // ecommerce: 2  
                                }
                                else if (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.CardType.Equals(CardType.CT_307_AMEX_03_15)
                                        && m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING))
                                {
                                    data[index++] = 0x30;  // ecommerce: 0
                                    data[index++] = 0x32;  // ecommerce: 2  
                                }
                                else
                                {
                                    // For all the industries other than recurring and recurring sub Table 60 is not required.
                                    return null;
                                }

                            }

                            return data;

                        default:

                            return null;
                    }
                //Ani:End:SC

                default: // ECOMMERCE and ALL OTHERS

                    switch (m_inputInfo.CardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_310_Diners_03_14:

                            byte[] data = new byte[6];

                            int index = 0;

                            data[index++] = 0x00;  // length   : 0
                            data[index++] = 0x04;  // length   : 4
                            data[index++] = 0x36;  // table id : 6
                            data[index++] = 0x30;  // table id : 0

                            if (((!string.IsNullOrWhiteSpace(this.m_inputInfo.SourceApp) && RecurringSources.Contains(this.m_inputInfo.SourceApp.Trim().ToUpper()))
                                || this.m_inputInfo.IsRecurring) && !this.m_inputInfo.IsPrepaidCard)
                            {
                                switch (m_inputInfo.CardType)
                                {
                                    case CardType.CT_306_VISA_04_16:
                                    case CardType.CT_302_Discover_06_16:
                                    case CardType.CT_309_JCB_03_16:
                                    case CardType.CT_310_Diners_03_14:
                                        //Ani: Start: SC 
                                        if (this.m_inputInfo.IsMITSubsequent)
                                        {

                                            data[index++] = 0x30;  // recurring/rebill: 0
                                            data[index++] = 0x32;  // recurring/rebill: 2  
                                        }
                                        else
                                        {
                                            data[index++] = 0x30;  // ecommerce: 0
                                            data[index++] = 0x37;  // ecommerce: 7  
                                        }
                                        break;
                                    //For Amex and MC  Recurring and Recurring Sub will be 07
                                    default:
                                        data[index++] = 0x30;  // ecommerce: 0
                                        data[index++] = 0x37;  // ecommerce: 7  
                                        break;
                                        //Ani: End: SC
                                }
                            }
                            else
                            {
                                if (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && (m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_05_16)
                                    || m_inputInfo.CardType.Equals(CardType.CT_315_MasterCard_07_16) || m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_36_16)) && m_inputInfo.Amount > 0)
                                {
                                    data[index++] = 0x30;  // recurring/rebill: 0
                                    data[index++] = 0x32;  // recurring/rebill: 2  
                                }
                                else
                                {
                                    data[index++] = 0x30;  // ecommerce: 0
                                    data[index++] = 0x37;  // ecommerce: 7    
                                }
                            }

                            return data;

                        default:

                            return null;
                    }
            }
        }

        override protected byte[] BuildField063Request(string applicationType, string entryMode)
        {
            // build table49
            Field063Tables tables = new Field063Tables();
            tables.Init();


            switch (m_inputInfo.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:
                case TransTypeID.CCReturn:
                case TransTypeID.CCReturnBlind:

                    tables.Add(this.BuildTable14());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                    //Ani: Table 49 should not be present for Visa card COF.
                    //if (m_inputInfo.IsStoredCredentialEnabled)
                    //{
                    // Need to revisit 
                    // For In House Recurring Rule
                    if (m_inputInfo.IsStoredCredentialEnabled)
                    {
                        //For all card types other than Discover
                        if (m_inputInfo.CardType != CardType.CT_302_Discover_06_16)
                            tables.Add(this.BuildTable49(applicationType, entryMode));    // "X"
                                                                                          //For Discover Used/Subsequent
                        else if (m_inputInfo.StoredCredentialsIndicator != Constants.SC_STOREDCREDENTIALINDICATOR_STORED)
                            tables.Add(this.BuildTable49(applicationType, entryMode));    // "X"
                    }
                    //For normal sales and ISRecurring  = 1
                    else if (!m_inputInfo.IsMITSubsequent && !m_inputInfo.IsUnscheduledSubsequent)
                    {
                        tables.Add(this.BuildTable49(applicationType, entryMode));    // "X"
                    }


                    //}
                    //else
                    //    tables.Add(this.BuildTable49(applicationType, entryMode));    // "X"

                    //Ani: End

                    //if we're sending a recurring transaction then set the merchant advice code flag to 1
                    //so if the recurring transaction declined, we can get more details about the decline
                    //from visa or MC.
                    //if (!string.IsNullOrWhiteSpace(this.m_inputInfo.SourceApp) && RecurringSources.Contains(this.m_inputInfo.SourceApp.Trim().ToUpper()))
                    //{
                    //    if (m_inputInfo.CardType == CardType.CT_305_MasterCard_05_16
                    //        || m_inputInfo.CardType == CardType.CT_305_MasterCard_36_16
                    //        || m_inputInfo.CardType == CardType.CT_306_VISA_04_16)
                    //    {
                    //        tables.Add(this.BuildTable55());
                    //    }
                    //}

                    //For Industry = MOTO; Card = Master Card; TransType = MIT do not pass table 60 (Ref: Paysafe_COF_DM_Auth_Analysis_Report_090419_Report_952019_171635585.xlsx)
                    //if (!((m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMIT
                    //    && (m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_05_16)
                    //    || m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_36_16)
                    //    || m_inputInfo.CardType.Equals(CardType.CT_315_MasterCard_07_16)))
                    //    && applicationType.Equals("08")))
                    //{
                    //    tables.Add(this.BuildTable60(applicationType, this.m_inputInfo.SourceApp));
                    //}
                    tables.Add(this.BuildTable60(applicationType, this.m_inputInfo.SourceApp));
                    tables.Add(this.BuildTable69());
                    tables.Add(this.BuildTableDS());
                    tables.Add(this.BuildTableVI());
                    tables.Add(this.BuildTableMC());

                    //Sravan
                    if (m_inputInfo.IsStoredCredentialEnabled)
                    {
                        if (m_inputInfo.CustomerID != null && m_inputInfo.IsRecurring != null)
                        {

                            if (m_inputInfo.CardType == CardType.CT_305_MasterCard_05_16
                               || m_inputInfo.CardType == CardType.CT_305_MasterCard_36_16)
                            {
                                if (m_inputInfo.IsMITSubsequent || m_inputInfo.IsCITSubsequent)
                                    tables.Add(this.BuildTableSD());
                            }
                            else
                            {
                                tables.Add(this.BuildTableSD());
                            }
                        }
                    }
                    //END:Sravan

                    if (m_inputInfo.IsOnlineRefundAuth)
                    {
                        tables.Add(this.BuildTableSDForVPR());
                    }

                    break;

                case TransTypeID.CCAuthorizePartial:

                    tables.Add(this.BuildTable14PartialReversal());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                    tables.Add(this.BuildTable60PartialReversal(applicationType));

                    // table 69 Visa TPP/ID not applicable to reversals.

                    break;

                case TransTypeID.CCVoid:

                    tables.Add(this.BuildTable14());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                    tables.Add(this.BuildTable60(applicationType, this.m_inputInfo.SourceApp));

                    //Need to check about Discover  - As we did not test Full Auth Reversal for Discover. Testcase #59 & 59a
                    break;

                //Ani:Start:VPR
                case TransTypeID.CCCreditReversal:
                    if (m_inputInfo.IsOnlineRefundAuth)
                    {
                        tables.Add(this.BuildTable14CreditCardCreditReversal());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                        tables.Add(this.BuildTable60(applicationType, this.m_inputInfo.SourceApp));
                        tables.Add(this.BuildTableSDForVPR());
                    }
                    break;
                //Ani:End:VPR

                default:

                    break;
            }

            byte[] field063 = tables.Build();

            return field063;
        }

        override protected byte[] BuildTableDS()
        {
            switch (m_inputInfo.CardType)
            {
                case CardType.CT_302_Discover_06_16:
                case CardType.CT_310_Diners_03_14:
                case CardType.CT_309_JCB_03_16:
                    byte[] data;

                    // Need to revisit at re-certification after Sep. 2021
                    //Ani Start
                    if (m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsRecurring && m_inputInfo.IsMITSubsequent)
                    {
                        data = new byte[40];
                        List<GenericListItem> lastResponseTransData = new List<GenericListItem>();

                        int index = 0;

                        data[index++] = 0x00;
                        data[index++] = 0x38;
                        data[index++] = 0x44;
                        data[index++] = 0x53;

                        //FID 10
                        data[index++] = 0x31;
                        data[index++] = 0x30;

                        string FormatedInitialTransID = CommonUtility.Validation.LeftPadding(m_inputInfo.InitialTransactionID, 15, "0");

                        index = m_Nashvilleutil.FormulateStringToByte(data, index, FormatedInitialTransID);
                        //Separator
                        data[index++] = 0x1C;


                        //FID 16
                        data[index++] = 0x31;
                        data[index++] = 0x36;
                        data[index++] = 0x52;  // Discover Cardholder Transaction Type -> <R> -> Recurring Payment
                        //Separator
                        data[index++] = 0x1C;


                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);

                        string rightpaddedAuthAmount = CommonUtility.Validation.LeftPadding("0", 12, "0"); //default Amount, should be 12 digits.
                        if (lastResponseTransData != null && lastResponseTransData.Count > 0)
                            rightpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");

                        //FID 17
                        data[index++] = 0x31;
                        data[index++] = 0x37;
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, rightpaddedAuthAmount); // First Auth Amt

                        //Ani End
                    }
                    else
                    {
                        data = new byte[4];

                        int index = 0;

                        data[index++] = 0x00;
                        data[index++] = 0x02;
                        data[index++] = 0x44;
                        data[index++] = 0x53;
                    }
                    return data;
                default:

                    return null;
            }
        }

        override protected byte[] BuildTableSD()
        {
            byte[] data = null;
            int index = 0;

            if (m_inputInfo.IsCIT)
            {

                switch (m_inputInfo.CardType)
                {

                    case CardType.CT_306_VISA_04_16:

                        data = new byte[10];
                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x46; // CIT Visa F
                        return data;

                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:

                        data = new byte[10];
                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        //data[index++] = 0x30; // CIT Subsequent MC 3
                        // data[index++] = 0x33; // CIT Subsequent MC 3
                        return data;

                    default:

                        return null;
                }
            }
            if (m_inputInfo.IsUnscheduledSubsequent)
            {

                switch (m_inputInfo.CardType)
                {

                    case CardType.CT_306_VISA_04_16:

                        data = new byte[10];

                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x31; //Unscheduled Subsequent 1

                        return data;
                    default:
                        return null;
                }
            }
            if (m_inputInfo.IsCITSubsequent)
            {

                switch (m_inputInfo.CardType)
                {

                    case CardType.CT_306_VISA_04_16:

                        data = new byte[10];

                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        //if (m_inputInfo.Merchant.Classification.Equals("00"))
                        //    data[index++] = 0x46; // CIT Visa F
                        //if(m_inputInfo.IsUnscheduled)
                        //    data[index++] = 0x31; //Unscheduled Subsequent 1
                        //else
                        data[index++] = 0x32; // CIT Subsequent Visa 2

                        return data;

                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:

                        data = new byte[10];

                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x33; // CIT Subsequent MC 3

                        return data;

                    default:
                        return null;
                }
            }
            if (m_inputInfo.IsMIT)
            {

                switch (m_inputInfo.CardType)
                {

                    case CardType.CT_306_VISA_04_16:

                        data = new byte[10];
                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x46; // MIT F
                        return data;

                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:

                        data = new byte[10];
                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        //data[index++] = 0x33; // MIT Subsequent MC 3
                        // data[index++] = 0x33; // MIT Subsequent MC 3
                        return data;

                    case CardType.CT_307_AMEX_03_15:

                        data = new byte[10];

                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x34; // MIT Subsequent Amex 4

                        return data;

                    default:

                        return null;
                }
            }

            if (m_inputInfo.IsMITSubsequent)
            {

                switch (m_inputInfo.CardType)
                {

                    case CardType.CT_306_VISA_04_16:

                        data = new byte[17];

                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x15; //Length 15
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x31; // MIT Subsequent Visa 1

                        data[index++] = 0x45; // E
                        data[index++] = 0x49; // I
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x32; // Length  
                        data[index++] = 0x32; // MIT Subsequent Visa 2
                        data[index++] = 0x32; // MIT Subsequent Visa 2

                        return data;

                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:

                        data = new byte[10];

                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x33; // MIT Subsequent MC 3

                        return data;

                    case CardType.CT_307_AMEX_03_15:

                        data = new byte[10];

                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x56; // V
                        data[index++] = 0x43; // C
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x34; // MIT Subsequent Amex 4

                        return data;

                    default:

                        return null;
                }
            }

            return null;
        }

        //Older Versions
        private bool SendReceiveTransactionV1(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string msgType = m_Nashvilleutil.GetMsgType(iProcesscode);

            strResponse = string.Empty;

            try
            {
                NashvilleLogger.LogEvent("start InitializeInput(iProcesscode)");
                InitializeInput(iProcesscode);
                NashvilleLogger.LogEvent("finish InitializeInput(iProcesscode)");

                if (NashvilleServerObject.bValidData)
                {

                    CreateRequestFormat(msgType);

                    string CLIENT_URL = inputInfo.Merchant.AuthPlatform.PostAddress;

                    RemServerObject remServerObject = null;

                    try
                    {
                        //CLIENT_URL = "http://10.10.80.92/Nashville2/NashvilleRemotingHost.rem";
                        //CLIENT_URL = "http://10.10.82.91/Nashville/NashvilleRemotingHost.rem";

                        if (CLIENT_URL.StartsWith("TCP"))
                            remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), CLIENT_URL);
                        else
                            remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), CLIENT_URL);

                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID.ToString() + " after call to remServerObject");

                    }
                    catch (Exception exc)
                    {
                        string error = "NashvilleServerObject.SendReceiveTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;
                        NashvilleLogger.LogEvent(error);
                        NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                        this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false);

                        strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

                        return false;
                    }

                    if (!remServerObject.SendRequest(inputInfo.TransID, cTransRequest, requestLen))
                    {
                        strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);

                        this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false);

                        return false;
                    }
                    else
                    {

                        if (iProcesscode == TransTypeID.CCAuthorizePartial || iProcesscode == TransTypeID.CCVoid)
                            cTransResponse = remServerObject.GetResponse(inputInfo.OriginalTransID);
                        else
                            cTransResponse = remServerObject.GetResponse(inputInfo.TransID);

                        if (cTransResponse == null)
                        {
                            // might be a possible possible timeout? 
                            _TimeoutCount++;

                            strResponse = CreateResponseFormat(Constant.RESULT_TIMEOUT, false);

                            if (_TimeoutCount >= 3)
                            {
                                _TimeoutCount = 0;
                                this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false);
                                NashvilleLogger.LogEvent("SendReceiveTransaction() : cTransResponse == null");
                            }

                            return false;
                        }
                        else
                        {
                            _TimeoutCount = 0;

                            responseLen = cTransResponse.Length - 1;

                            NashvilleLogger.LogEvent("response length: " + responseLen);

                            if (responseLen > 0)
                            {
                                if (!setTransactionMsgResponse('R'))
                                {
                                    strResponse = CreateResponseFormat(Constant.RESULT_INVALID_RESPONSE_DATA, false);
                                    return false;
                                }

                                return true;
                            }
                            else
                            {
                                strResponse = CreateResponseFormat(Constant.RESULT_INVALID_RESPONSE_DATA, false);
                                return false;
                            }
                        }
                    }
                }
                else
                {
                    strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);
                    return false;
                }
            }
            catch (Exception exc)
            {
                string error = "NashvilleServerObject.SendReceiveTransaction -> " + exc.Message + " - " + exc.StackTrace;

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

                return false;
            }
        }

        private bool SendReceiveTransactionV2(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string msgType = m_Nashvilleutil.GetMsgType(iProcesscode);

            this.strResponse = string.Empty;

            try
            {
                NashvilleLogger.LogEvent("start InitializeInput(iProcesscode)");
                InitializeInput(iProcesscode);
                NashvilleLogger.LogEvent("finish InitializeInput(iProcesscode)");

                if (NashvilleServerObject.bValidData)
                {
                    CreateRequestFormat(msgType);

                    string remoteUrl = inputInfo.Merchant.AuthPlatform.PostAddress;

                    RemServerObject remServerObject = null;

                    try
                    {
                        //remoteUrl = "http://10.10.80.92/Nashville/NashvilleRemotingHost.rem";
                        //remoteUrl = "http://10.10.80.92/Nashville2/NashvilleRemotingHost.rem";

                        if (remoteUrl.StartsWith("TCP"))
                            remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), remoteUrl);
                        else
                            remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), remoteUrl);

                        NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + inputInfo.TransID + " after call to remServerObject");

                    }
                    catch (Exception exc)
                    {
                        string error = "NashvilleServerObject.SendReceiveTransactionV2 -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;
                        NashvilleLogger.LogEvent(error);
                        NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                        this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false);

                        this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

                        return false;
                    }

                    //need to create a new byte array for the request because the global 
                    //cTransRequest array always gets set to a max size of 1024 and we only
                    //want to send a req with the actual size of the req. if we don't do this
                    //then first data will fail to respond because they don't like having
                    //byte arrays with a 0 value for each trailing index after the actual req size
                    byte[] req = new byte[this.requestLen];
                    Buffer.BlockCopy(this.cTransRequest, 0, req, 0, req.Length);

                    if (iProcesscode == TransTypeID.CCAuthorizePartial || iProcesscode == TransTypeID.CCVoid)
                        this.cTransResponse = remServerObject.SendRecvTransaction(inputInfo.OriginalTransID, req);
                    else
                        this.cTransResponse = remServerObject.SendRecvTransaction(inputInfo.TransID, req);

                    if (this.cTransResponse == null)
                    {
                        // might be a possible possible timeout? 
                        NashvilleServerObject._TimeoutCount++;

                        this.strResponse = CreateResponseFormat(Constant.RESULT_TIMEOUT, false);

                        if (NashvilleServerObject._TimeoutCount >= 3)
                        {
                            NashvilleServerObject._TimeoutCount = 0;
                            this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false);
                            NashvilleLogger.LogEvent("SendReceiveTransactionV2() : cTransResponse == null");
                        }
                    }
                    else
                    {
                        NashvilleServerObject._TimeoutCount = 0;

                        this.responseLen = cTransResponse.Length - 1;

                        NashvilleLogger.LogEvent("response length: " + responseLen);

                        if (this.responseLen > 0 && setTransactionMsgResponse('R'))
                        {
                            return true;
                        }

                        this.strResponse = CreateResponseFormat(Constant.RESULT_INVALID_RESPONSE_DATA, false);
                    }

                }
                else
                {
                    this.strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);
                }
            }
            catch (Exception exc)
            {
                string error = "NashvilleServerObject.SendReceiveTransactionV2 -> " + exc.Message + " - " + exc.StackTrace;

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);
            }

            return false;
        }
    }
}
