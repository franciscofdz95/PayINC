using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class NashvilleServerObjectV4 : BaseNashvilleServerObject
    {
        public NashvilleServerObjectV4() : base()
        {
            //Initialize version specific here if required            
        }

        protected override string Version { get { return "V4"; } }

        private DateTime torTimestamp;

        // SendReceiveTransaction Version 4 (V4) 
        override protected bool SendReceiveTransaction(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string msgType = m_Nashvilleutil.GetMsgType(iProcesscode);

            this.strResponse = string.Empty;

            long m_transID = inputInfo.TransID;

            int platformPostId = inputInfo.Merchant.AuthPlatform.PlatformPostID;

            if (!_PlatformTimeout.ContainsKey(platformPostId))
            {
                lock (_PlatformTimeout)
                {
                    _PlatformTimeout.Add(platformPostId, 0);
                }
            }

            try
            {
                NashvilleLogger.LogEvent("start InitializeInput(iProcesscode) " + Version);

                //inject this?
                if (m_inputInfo.IsStoredCredentialEnabled)
                {
                    NashvilleLogger.LogEvent("start InitializeInputStoredCredentials");
                    InitializeInputStoredCredentials(iProcesscode);
                }
                else
                {
                    NashvilleLogger.LogEvent("start InitializeInput COF Disabled");
                    InitializeInput(iProcesscode);
                }

                NashvilleLogger.LogEvent("finish InitializeInput(iProcesscode)");

                //Log the request fields sent to FDR
                FDRStore objFDRStoreRequest = new FDRStore(this, inputInfo);

                if (bValidData)
                {
                    CreateRequestFormat(msgType);

                    string remoteUrl = inputInfo.Merchant.AuthPlatform.PostAddress;

                    RemServerObject remServerObject = null;

                    try
                    {
                        NashvilleLogger.LogEvent("NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " before call to remServerObject");

                        if (remoteUrl.StartsWith("TCP"))
                            remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), remoteUrl);
                        else
                            remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), remoteUrl);

                        NashvilleLogger.LogEvent("NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " after call to remServerObject");

                    }
                    catch (Exception exc)
                    {
                        string error = "NashvilleServerObject" + Version + ".SendReceiveTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;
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

                    if (iProcesscode == TransTypeID.CCVoid ||
                        iProcesscode == TransTypeID.CCCreditReversal)
                    {
                        NashvilleLogger.LogEvent(string.Format("Original Trans ID: [{0}], Trans ID: [{3}] - Sending {2} to '{1}'......", inputInfo.OriginalTransID, remoteUrl, iProcesscode, inputInfo.TransID));
                        NashvilleLogger.LogEvent("NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " before call to remServerObject.SendRecvTransactionStatus()");
                        response = remServerObject.SendRecvTransactionStatus(inputInfo.OriginalTransID, req);
                        NashvilleLogger.LogEvent("NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " after call to remServerObject.SendRecvTransactionStatus()");
                        reqId = inputInfo.OriginalTransID;
                    }
                    else
                    {
                        NashvilleLogger.LogEvent(string.Format("Trans ID [{0}] - Sending auth to '{1}'......", inputInfo.TransID, remoteUrl));
                        NashvilleLogger.LogEvent("NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " before call to remServerObject.SendRecvTransactionStatus()");
                        response = remServerObject.SendRecvTransactionStatus(inputInfo.TransID, req);
                        NashvilleLogger.LogEvent("NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " after call to remServerObject.SendRecvTransactionStatus()");
                        reqId = inputInfo.TransID;
                    }

                    NashvilleLogger.LogEvent(string.Format("Trans ID [{0}] - Response Status: {1}", m_transID, response.Status.ToString()));
                    torTimestamp = DateTime.UtcNow;

                    //DM-1243 Process previous timeout handling if Reversals are not enabled
                    if (Constants.TOR_ENABLED)
                    {
                        NashvilleLogger.LogEvent(string.Format("Trans ID [{0}] - Timeout Reversal is enabled.", m_transID));
                    }
                    else
                    {
                        if (response.Status == NashvilleResponseStatus.NashvilleReceiveTimeout
                            || response.Status == NashvilleResponseStatus.NashvilleSendTimeout)
                        {
                            for (int attempt = 1; attempt <= ResendAttempts; attempt++)
                            {
                                NashvilleLogger.LogEvent(string.Format("Trans ID [{0}]: Attempt {2} - Retrieving response from '{1}'......", m_transID, remoteUrl, attempt));

                                response = remServerObject.RetrieveNashvilleResponse(reqId, attempt);

                                NashvilleLogger.LogEvent(string.Format("Trans ID [{0}]: Attempt {2} - Response Status: {1}", m_transID, response.Status.ToString(), attempt));

                                if (response.Status == NashvilleResponseStatus.Success)
                                {
                                    this.cTransResponse = response.Response;
                                    break;
                                }
                            }
                        }
                    }

                    if (response.Status == NashvilleResponseStatus.Success)
                    {
                        this.cTransResponse = response.Response;

                        _PlatformTimeout[platformPostId] = 0;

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

                            string tableSDResponse = string.Empty;
                            try
                            {
                                NashvilleLogger.LogEvent("Logging for FDRStore insert started..");

                                //Log the response fields sent to FDR
                                FDRStore objFDRResponse = new FDRStore(this, inputInfo);
                                LogFDRStore(objFDRStoreRequest, objFDRResponse);

                                tableSDResponse = objFDRResponse.TableSDData;
                                //When we recieve the values for TableMC we recieved a special caracter but we replece it
                                //for visible caracter | and then we could split the information.
                                inputInfo.TableMCResponse = string.IsNullOrEmpty(this.m_DE_063TableMCData) ? String.Empty : m_DE_063TableMCData.Replace("", "|"); //DM-3762
                            }
                            catch (Exception ex)
                            {
                                NashvilleLogger.LogEvent(string.Format("Logging FDRStore to DB Failed for TransID [{0}] of MID [{1}] : exception [{2}].", m_transID.ToString(), inputInfo.Merchant.SettlePlatformMid, ex.Message));
                            }

                            //DM-3320 Save Tag AR Response
                            if (!string.IsNullOrEmpty(tableSDResponse))
                            {
                                m_inputInfo.AssocResponseCode = TableSD.GetTagValue(tableSDResponse, "AR", 4);
                            }

                            if (m_inputInfo.Merchant.IsPartialAuthEnabled && this.DE_039ResponseCode == Constant.RESULT_INSUFFICIENT_FUNDS.ToString())
                            {
                                this.strResponse = CreateResponseFormat(Constant.RESULT_INSUFFICIENT_FUNDS, true);

                                decimal tmp;
                                if (decimal.TryParse(this.DE_004TransactionAmt, out tmp))
                                {
                                    m_inputInfo.PartialAuthAmount = tmp / 100;
                                }


                                return false;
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
                        //DM-1371
                        if (Constants.TOR_ENABLED)
                        {
                            this.strResponse = CreateResponseFormat(Constant.RESULT_TIMEOUT, false);
                            NashvilleLogger.LogEvent("Timeout threshold exceeded, starting Reversal Transactions process");

                            Thread thread = new Thread(() => ExecuteReversalTransactions(iProcesscode, inputInfo));
                            thread.Start();

                            return false;
                        }
                        else
                        {
                            _PlatformTimeout[platformPostId]++;
                            this.strResponse = CreateResponseFormat(Constant.RESULT_TIMEOUT, false);
                            if (_PlatformTimeout[platformPostId] >= 3)
                            {
                                _PlatformTimeout[platformPostId] = 0;
                                this.SetPostAddressActive(platformPostId, false);
                                NashvilleLogger.LogEvent("Timeout threshold exceeded on platform post " + platformPostId);
                            }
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
                string error = "NashvilleServerObject" + Version + ".SendReceiveTransaction -> TransID: " + m_transID + "  Web Exception: " + ex.Message + " - " + ex.StackTrace;

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("Nashville SERVER OBJECT - Web Exception", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                _PlatformTimeout[platformPostId]++;

                if (_PlatformTimeout[platformPostId] >= 3)
                {
                    _PlatformTimeout[platformPostId] = 0;
                    this.SetPostAddressActive(platformPostId, false);
                    NashvilleLogger.LogEvent(string.Format("Platform Post ID [{0}] disabled on WebException.", platformPostId));
                }

                this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

            }
            catch (RemotingException ex)
            {
                //this exception occurs when we can't contact the remoting service. the remoting service could either be shutdown
                //or not responding.
                string error = "NashvilleServerObject" + Version + ".SendReceiveTransaction -> TransID: " + m_transID + " ->  Remoting Exception: " + ex.Message + " - " + ex.StackTrace;

                this.SetPostAddressActive(platformPostId, false);

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("Nashville SERVER OBJECT - Remoting Exception", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);
            }
            catch (Exception exc)
            {
                string error = "NashvilleServerObject" + Version + ".SendReceiveTransaction -> TransID: " + m_transID + "  -> [" + exc.GetType().ToString().ToUpper() + "] " + exc.Message + " - " + exc.StackTrace;

                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                _PlatformTimeout[platformPostId]++;

                if (_PlatformTimeout[platformPostId] >= 3)
                {
                    _PlatformTimeout[platformPostId] = 0;

                    this.SetPostAddressActive(platformPostId, false);

                    NashvilleLogger.LogEvent(string.Format("Platform Post ID [{0}] disabled on {1}.", platformPostId, exc.GetType().ToString().ToUpper()));
                }

                this.strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);
            }


            return false;
        }

        //DM-1371
        private bool SendReversal(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            //Check if we have waited at least 35 seconds 
            while ((DateTime.UtcNow - torTimestamp) <= TimeSpan.FromMilliseconds(Constants.TOR_TIME_TO_WAIT))
            {
                Thread.Sleep(TimeSpan.FromSeconds(1.0));
            }
            NashvilleLogger.LogEvent("(Reversal) Reversal Transaction waiting period end");

            string msgType = "0400";

            long m_transID = inputInfo.TransID;

            try
            {
                NashvilleLogger.LogEvent("(Reversal) start InitializeInput(iProcesscode) " + Version);

                //inject this?
                if (m_inputInfo.IsStoredCredentialEnabled)
                {
                    NashvilleLogger.LogEvent("(Reversal) start InitializeInputStoredCredentials");
                    InitializeInputStoredCredentials(iProcesscode, true);
                }
                else
                {
                    NashvilleLogger.LogEvent("(Reversal) start InitializeInput COF Disabled");
                    InitializeInput(iProcesscode, true);
                }

                NashvilleLogger.LogEvent("(Reversal) finish InitializeInput(iProcesscode)");

                //Log the request fields sent to FDR
                FDRStore objFDRStoreRequest = new FDRStore(this, inputInfo);

                if (bValidData)
                {
                    CreateRequestFormat(msgType);

                    string remoteUrl = inputInfo.Merchant.AuthPlatform.PostAddress;

                    RemServerObject remServerObject = null;

                    try
                    {
                        NashvilleLogger.LogEvent("(Reversal) NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " before call to remServerObject");

                        if (remoteUrl.StartsWith("TCP"))
                            remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), remoteUrl);
                        else
                            remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), remoteUrl);

                        NashvilleLogger.LogEvent("(Reversal) NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " after call to remServerObject");

                    }
                    catch (Exception exc)
                    {
                        string error = "(Reversal) NashvilleServerObject" + Version + ".SendReceiveTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;
                        NashvilleLogger.LogEvent(error);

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

                    //code changes by Chandra for PXP-8872 (Write request response payloads for FDR Nashville to log file)
                    try
                    {
                        m_request = BitConverter.ToString(MaskRequest(msgType)).Replace("-", " ");
                        NashvilleLogger.LogEvent(string.Format("(Reversal) Request string for TransID [{0}] of MID [{1}] is [{2}]: ", inputInfo.TransID, inputInfo.Merchant.SettlePlatformMid, m_request));
                    }
                    catch
                    {
                        NashvilleLogger.LogEvent(string.Format("(Reversal) Masking the Request string failed for TransID [{0}] of MID [{1}].", inputInfo.TransID, inputInfo.Merchant.SettlePlatformMid));
                    }

                    NashvilleLogger.LogEvent(string.Format("(Reversal) Trans ID [{0}] - Sending auth to '{1}'......", inputInfo.TransID, remoteUrl));
                    NashvilleLogger.LogEvent("(Reversal) NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " before call to remServerObject.SendRecvTransactionStatus()");
                    Random r = new Random();
                    //long tmpTransId = r.Next(2000000000, int.MaxValue);
                    response = remServerObject.SendReversalTransaction(m_transID, req);
                    NashvilleLogger.LogEvent("(Reversal) NashvilleServerObject" + Version + ".cs -> " + inputInfo.TransID + " after call to remServerObject.SendRecvTransactionStatus()");

                    NashvilleLogger.LogEvent(string.Format("(Reversal) Trans ID [{0}] - Response Status: {1}", m_transID, response.Status.ToString()));
                    torTimestamp = DateTime.UtcNow;
                    NashvilleLogger.LogEvent(string.Format("(Reversal) TOR Timestamp " + torTimestamp.ToLongTimeString()));

                    //Do we need to retry getting response for Reversals?
                    //if (response.Status == NashvilleResponseStatus.NashvilleReceiveTimeout || response.Status == NashvilleResponseStatus.NashvilleSendTimeout)
                    //{
                    //    for (int attempt = 1; attempt <= ResendAttempts; attempt++)
                    //    {
                    //        NashvilleLogger.LogEvent(string.Format("(Reversal) Trans ID [{0}]: Attempt {2} - Retrieving response from '{1}'......", m_transID, remoteUrl, attempt));

                    //        response = remServerObject.RetrieveNashvilleReversalResponse(m_transID, attempt);

                    //        NashvilleLogger.LogEvent(string.Format("(Reversal) Trans ID [{0}]: Attempt {2} - Response Status: {1}", m_transID, response.Status.ToString(), attempt));

                    //        if (response.Status == NashvilleResponseStatus.Success)
                    //        {
                    //            break;
                    //        }
                    //    }
                    //}

                    if (response.Status == NashvilleResponseStatus.Success)
                    {
                        NashvilleLogger.LogEvent("(Reversal) Successful Reversal Transaction received");

                        int _responseLen = response.Response.Length - 1;

                        NashvilleLogger.LogEvent("(Reversal) response length: " + responseLen);

                        if (_responseLen > 0 && setTransactionMsgResponse('R'))
                        {
                            //code changes by Chandra for PXP-8873 (Log all raw auth request/response payloads in the database)
                            try
                            {
                                //log the response to the database table to avoid searching on the server for any transaction
                                string res = string.Empty;

                                if (response.Response != null)
                                    res = BitConverter.ToString(response.Response).Replace("-", " ");

                                NashvilleLogger.LogEvent(string.Format("(Reversal) Logging the Response for TransID [{0}] of MID [{1}]: [{2}].", m_transID.ToString(), inputInfo.Merchant.SettlePlatformMid, res));
                            }
                            catch (Exception ex)
                            {
                                NashvilleLogger.LogEvent(string.Format("(Reversal) Logging Raw Request and Response to DB Failed for TransID [{0}] of MID [{1}] : exception [{2}].", m_transID.ToString(), inputInfo.Merchant.SettlePlatformMid, ex.Message));
                            }

                            //Do we need to log the response fields on FDR?
                            //try
                            //{
                            //    NashvilleLogger.LogEvent("(Reversal) Logging for FDRStore insert started..");

                            //    FDRStore objFDRResponse = new FDRStore(this, inputInfo);
                            //    LogFDRStore(objFDRStoreRequest, objFDRResponse);
                            //}

                            //catch (Exception ex)
                            //{
                            //    NashvilleLogger.LogEvent(string.Format("(Reversal) Logging FDRStore to DB Failed for TransID [{0}] of MID [{1}] : exception [{2}].", m_transID.ToString(), inputInfo.Merchant.SettlePlatformMid, ex.Message));
                            //}

                            if (ValidateReversalResponse22(response.Response))
                                return true;
                            else
                                return false;
                        }
                    }
                    else if (response.Status == NashvilleResponseStatus.GatewayDisconnected)
                    {
                        int platformPostId = inputInfo.Merchant.AuthPlatform.PlatformPostID;
                        NashvilleLogger.LogEvent("(Reversal) Nashville SERVER OBJECT - Gateway Socket Disconnected. Platform Post ID " + platformPostId + " disconnected.");
                    }
                    else
                    {
                        // might be a possible possible timeout?                        
                        NashvilleLogger.LogEvent("(Reversal) Timeout threshold exceeded for Reversal Transaction attempt");
                    }

                }
                else
                {
                    NashvilleLogger.LogEvent("(Reversal) Invalid input data");
                    return false;
                }
            }
            catch (WebException ex)
            {
                //webexception occurs when the remoting service shutdowns our connection. we'll treat this exception as a timeout
                string error = "(Reversal) NashvilleServerObject" + Version + ".SendReversal -> TransID: " + m_transID + "  Web Exception: " + ex.Message + " - " + ex.StackTrace;

                NashvilleLogger.LogEvent(error);
            }
            catch (RemotingException ex)
            {
                //this exception occurs when we can't contact the remoting service. the remoting service could either be shutdown
                //or not responding.
                string error = "(Reversal) NashvilleServerObject" + Version + ".SendReversal -> TransID: " + m_transID + " ->  Remoting Exception: " + ex.Message + " - " + ex.StackTrace;

                NashvilleLogger.LogEvent(error);
            }
            catch (Exception exc)
            {
                string error = "(Reversal) NashvilleServerObject" + Version + ".SendReversal -> TransID: " + m_transID + "  -> [" + exc.GetType().ToString().ToUpper() + "] " + exc.Message + " - " + exc.StackTrace;

                NashvilleLogger.LogEvent(error);
            }

            return false;
        }

        private bool ValidateReversalResponse22(byte[] responseBytes)
        {
            //Response code 22 applies only for E-Commerce Debit?
            //bool result = false;

            //var nashville = BaseNashvilleServerObject.GetVersionOrDefault();
            //nashville.TransactionResponse = responseBytes;
            //nashville.setTransactionMsgResponse('D');

            //if (this.m_inputInfo.IsOnlineRefundAuth || nashville.DE_039ResponseCode == "22") 
            //    result = true;            

            return true;
        }

        //DM-1371
        private void ExecuteReversalTransactions(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            for (int i = 1; i <= Constants.TOR_RESEND_ATTEMPTS; i++)
            {
                NashvilleLogger.LogEvent("(Reversal) Reversal Transaction attempt " + i.ToString());

                if (SendReversal(iProcesscode, inputInfo))
                    break;
            }
        }

        override protected void InitializeInput(TransTypeID itransType, bool isTimeoutReversal = false)
        {
            InitializeInputNormalFlow(itransType, isTimeoutReversal);
        }

        /// <summary>
        /// Initialize Input for IsStoredCredentialEnabled = false
        /// </summary>
        /// <param name="itransType"></param>
        protected void InitializeInputNormalFlow(TransTypeID itransType, bool isTimeoutReversal = false)
        {
            try
            {
                FlowMaker flow = FlowMaker.GetFlowInstance(m_inputInfo, itransType);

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
                        DE_003ProcessingCode = flow.Get_DE_003ProcessingCode();
                        DE_004TransactionAmt = m_inputInfo.Amount.ToString();
                        DE_011SystemsTraceAuditNum = Get_DE_011SystemsTraceAuditNum(m_inputInfo, itransType);
                        DE_012TransmissionLocalDateNTime = DateTime.Now.ToString("hhmmss");
                        DE_013DateLocalTrans = DateTime.Now.ToString("MMdd");

                        //Code changes by Chandra for PXP-12931
                        DE_018MerchantType = MCC;

                        DE_041CardAcceptorTerminalID = m_inputInfo.Merchant.TID.PadLeft(8, '0');

                        // this field is composed of fields 11 and 41 therefore must be set after fields 11 and 41 have been set!
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 4) + DE_041CardAcceptorTerminalID.Substring(DE_041CardAcceptorTerminalID.Length - 2) + DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 6);

                        if (!string.IsNullOrEmpty(flow.Get_DE_038AuthCode()))
                            DE_038AuthCode = flow.Get_DE_038AuthCode();

                        DE_042CardAcceptorMerchantID = m_inputInfo.Merchant.AuthPlatformMid;
                       
                        //added by chandra for PXP-9740 and PXP-9741
                        field43 = BuildField043Request();
                        NashvilleLogger.LogEvent(" field43: " + field43);
                        if (!string.IsNullOrEmpty(field43))
                            DE_043CardAcceptorNameNLocWithSpace = field43;

                        DE_059MerchantZipCodeStr = m_inputInfo.Merchant.BusinessZip;

                        #endregion

                        #region " Conditional Fields "

                        DE_014ExpirationDate = m_inputInfo.CardExpDateMMYY;
                        DE_024NetworkIntID = "001";

                        DE_007TransmissionDateNTimeDT = DateTime.UtcNow;
                        m_inputInfo.TransmissionDate = DE_007TransmissionDateNTimeDT;
                        DE_049TransCurrencyCode = "840";  // USA                             

                        #endregion

                        #region " Optional Fields "

                        DE_022POSEntryMode = this.GetField022POSEntryModeNormalFlow(m_inputInfo, itransType); //DM-3240
                        m_inputInfo.POSEntryMode = DE_022POSEntryMode;
                        NashvilleLogger.LogEvent(" DE_022POSEntryMode: " + DE_022POSEntryMode);
                        if (string.IsNullOrEmpty(m_inputInfo.TrackData2)) // do not require AVS for Retail swipe transactions                        
                        {
                            if (!(itransType.Equals(TransTypeID.CCCreditReversal) && m_inputInfo.IsOnlineRefundAuth) && (!string.IsNullOrEmpty(m_inputInfo.BillingAddress) && !string.IsNullOrEmpty(m_inputInfo.BillingZip)))
                            {
                                DE_048AdditionalPrivateData = SetVarDataElement(SetAVSField_DE_048AdditionalPrivateData(m_inputInfo.BillingAddress, m_inputInfo.BillingZip), "");
                            }
                        }
                        else
                        {
                            DE_035Track2DataStr = m_inputInfo.TrackData2;
                        }
                        NashvilleLogger.LogEvent(" DE_048AdditionalPrivateData: " + DE_048AdditionalPrivateData);
                        if (isTimeoutReversal)
                            DE_063AdditionalPrivateData = null;
                        else
                            DE_063AdditionalPrivateData = this.BuildField063RequestNormalFlow(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);
                        NashvilleLogger.LogEvent(" DE_063AdditionalPrivateData: " + DE_063AdditionalPrivateData);
                        DE_060AdditionalPOSInfo = flow.Get_DE_060AdditionalPOSInfo();
                        NashvilleLogger.LogEvent(" DE_060AdditionalPOSInfo: " + DE_060AdditionalPOSInfo);
                        DE_025POSConditionCode = flow.Get_DE_025POSConditionCode(DE_022POSEntryMode);
                        NashvilleLogger.LogEvent(" DE_025POSConditionCode: " + DE_025POSConditionCode);
                        m_inputInfo.POSConditionCode = DE_025POSConditionCode;
                        #endregion

                        break;

                    case TransTypeID.CCVoid:

                        #region " Mandatory Fields "

                        DE_002PrimaryAccountNumStr = m_inputInfo.CardNumber;

                        DE_003ProcessingCode = "000000";

                        DE_004TransactionAmt = m_inputInfo.Amount.ToString();
                        DE_011SystemsTraceAuditNum = Get_DE_011SystemsTraceAuditNum(m_inputInfo, itransType);  // Nashville ISO8583 Specs pg.4-9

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
                        m_inputInfo.TransmissionDate = DE_007TransmissionDateNTimeDT;
                        //DE_032AcquiringIDStr = "000000000012";

                        //added by chandra for PXP-9740 and PXP-9741
                        field43 = BuildField043Request();
                        if (!string.IsNullOrEmpty(field43))
                            DE_043CardAcceptorNameNLocWithSpace = field43;
                        #endregion

                        #region " Optional Fields "

                        if (m_inputInfo.POSEntryMode != null && m_inputInfo.POSEntryMode.Length == 4)
                        {
                            DE_022POSEntryMode = m_inputInfo.POSEntryMode.Substring(1, 3);
                        }

                        //DM-3154 Make same as Auth request
                        if (isTimeoutReversal)
                            DE_063AdditionalPrivateData = null;
                        else
                            DE_063AdditionalPrivateData = this.BuildField063RequestNormalFlow(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);
                        DE_060AdditionalPOSInfo = flow.Get_DE_060AdditionalPOSInfo();

                        //DM-3154 Bit 25 same as Auth request
                        DE_025POSConditionCode = flow.Get_DE_025POSConditionCode(DE_022POSEntryMode);
                        m_inputInfo.POSConditionCode = DE_025POSConditionCode;

                        #endregion
                        break;

                    case TransTypeID.CCCommTest:

                        MessageType = NashvilleConstant.MESSAGE_TYPE_NETWORK_MANAGEMENT_REQUEST;

                        #region " Mandatory Fields "

                        Random r = new Random();

                        m_inputInfo.TransID = r.Next(100000, 999999);
                        DE_011SystemsTraceAuditNum = Get_DE_011SystemsTraceAuditNum(m_inputInfo, itransType);
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum;
                        DE_070NetworkManagementInfoCode = NashvilleConstant.NETWORK_MANAGEMENT_INFORMATION_CODE;

                        #endregion

                        #region " Conditional Fields "

                        // NONE

                        #endregion

                        #region " Optional Fields "
                        //convert the date time to universal date time
                        DE_007TransmissionDateNTimeDT = DateTime.UtcNow;
                        m_inputInfo.TransmissionDate = DE_007TransmissionDateNTimeDT;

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
                NashvilleLogger.LogError("InitializeInputNormalFlow: InitializeInput --> " + itransType + " --> " + ex.Message + " StackTrace: " + ex.StackTrace + " source: " + ex.Source);
                bValidData = false;
            }
        }

        /// <summary>
        /// Initialize imput for IsStoredCredentialEnabled = true
        /// </summary>
        /// <param name="itransType"></param>
        protected void InitializeInputStoredCredentials(TransTypeID itransType, bool isTimeoutReversal = false)
        {
            try
            {
                FlowMaker flow = FlowMaker.GetFlowInstance(m_inputInfo, itransType);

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
                        DE_003ProcessingCode = flow.Get_DE_003ProcessingCode();
                        DE_004TransactionAmt = m_inputInfo.Amount.ToString();
                        DE_011SystemsTraceAuditNum = Get_DE_011SystemsTraceAuditNum(m_inputInfo, itransType);
                        DE_012TransmissionLocalDateNTime = DateTime.Now.ToString("hhmmss");
                        DE_013DateLocalTrans = DateTime.Now.ToString("MMdd");

                        //Code changes by Chandra for PXP-12931
                        DE_018MerchantType = MCC;

                        DE_041CardAcceptorTerminalID = m_inputInfo.Merchant.TID.PadLeft(8, '0');

                        // this field is composed of fields 11 and 41 therefore must be set after fields 11 and 41 have been set!
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 4) + DE_041CardAcceptorTerminalID.Substring(DE_041CardAcceptorTerminalID.Length - 2) + DE_011SystemsTraceAuditNum.Substring(DE_011SystemsTraceAuditNum.Length - 6);

                        if (!string.IsNullOrEmpty(flow.Get_DE_038AuthCode()))
                            DE_038AuthCode = flow.Get_DE_038AuthCode();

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
                        m_inputInfo.TransmissionDate = DE_007TransmissionDateNTimeDT;
                        DE_049TransCurrencyCode = "840";  // USA                             

                        #endregion
                        NashvilleLogger.LogEvent(" Optional Fields: itransType: " + itransType);
                        #region " Optional Fields "
                        if (itransType == TransTypeID.CCReturn)
                        {
                            if (!string.IsNullOrEmpty(m_inputInfo.POSEntryMode))
                            {
                                string fourDigitPOSEntryMode = m_inputInfo.POSEntryMode.Trim();
                                if (fourDigitPOSEntryMode.Length == 4)
                                    DE_022POSEntryMode = fourDigitPOSEntryMode.Substring(1, 3);
                            }
                        }
                        else
                        {
                            DE_022POSEntryMode = GetField022POSEntryModeStoredCredentials(m_inputInfo, itransType);
                            m_inputInfo.POSEntryMode = DE_022POSEntryMode;
                        }
                        NashvilleLogger.LogEvent(" Optional Fields: DE_022POSEntryMode: " + DE_022POSEntryMode);
                        if (string.IsNullOrEmpty(m_inputInfo.TrackData2)) // do not require AVS for Retail swipe transactions                        
                        {
                            if (!(itransType.Equals(TransTypeID.CCCreditReversal) && m_inputInfo.IsOnlineRefundAuth) && (!string.IsNullOrEmpty(m_inputInfo.BillingAddress) && !string.IsNullOrEmpty(m_inputInfo.BillingZip)))
                            {
                                DE_048AdditionalPrivateData = SetVarDataElement(SetAVSField_DE_048AdditionalPrivateData(m_inputInfo.BillingAddress, m_inputInfo.BillingZip), "");
                            }
                        }
                        else
                        {
                            DE_035Track2DataStr = m_inputInfo.TrackData2;
                        }
                        NashvilleLogger.LogEvent(" DE_048AdditionalPrivateData: " + DE_048AdditionalPrivateData);
                        if (isTimeoutReversal)
                            DE_063AdditionalPrivateData = null;
                        else
                            DE_063AdditionalPrivateData = this.BuildField063Request(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);

                        //DM-4164  Send POS Entry 10, When Tag FI = C102, C103
                        List<string> postEntryCode10 = new List<string> { "C102", "C103", "M102", "M103", "M208" };
                        if (postEntryCode10.Contains(m_inputInfo.MCTxnInitiatedIndicator))
                        {
                            DE_022POSEntryMode = "102";
                            m_inputInfo.POSEntryMode = DE_022POSEntryMode;  // Saved as POSEntryMode = "0102"
                        }
                        DE_060AdditionalPOSInfo = flow.Get_DE_060AdditionalPOSInfo();
                        NashvilleLogger.LogEvent("Get_DE_060AdditionalPOSInfo: " + DE_060AdditionalPOSInfo);
                        DE_025POSConditionCode = this.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.IsMITSubsequent, this.m_inputInfo.Amount, this.m_inputInfo);
                        NashvilleLogger.LogEvent("GetField025POSConditionCode: " + DE_025POSConditionCode);
                        m_inputInfo.POSConditionCode = DE_025POSConditionCode;
                        #endregion

                        break;

                    case TransTypeID.CCVoid:

                        #region " Mandatory Fields "

                        DE_002PrimaryAccountNumStr = m_inputInfo.CardNumber;

                        DE_003ProcessingCode = flow.Get_DE_003ProcessingCode();

                        DE_004TransactionAmt = m_inputInfo.Amount.ToString();
                        DE_011SystemsTraceAuditNum = Get_DE_011SystemsTraceAuditNum(m_inputInfo, itransType);  // Nashville ISO8583 Specs pg.4-9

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
                        m_inputInfo.TransmissionDate = DE_007TransmissionDateNTimeDT;

                        //added by chandra for PXP-9740 and PXP-9741
                        field43 = BuildField043Request();
                        if (!string.IsNullOrEmpty(field43))
                            DE_043CardAcceptorNameNLocWithSpace = field43;
                        #endregion

                        #region " Optional Fields "

                        if (m_inputInfo.POSEntryMode != null && m_inputInfo.POSEntryMode.Length == 4)
                        {
                            DE_022POSEntryMode = m_inputInfo.POSEntryMode.Substring(1, 3);
                        }

                        //DM-3154 Make same as Auth request
                        if (isTimeoutReversal)
                            DE_063AdditionalPrivateData = null;
                        else
                            DE_063AdditionalPrivateData = this.BuildField063Request(m_inputInfo.Merchant.Classification, DE_022POSEntryMode);
                        
                        DE_060AdditionalPOSInfo = flow.Get_DE_060AdditionalPOSInfo();

                        //DM-3154 Bit 25 same as Auth request
                        DE_025POSConditionCode = this.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsOrgRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.IsOrgMITSubsequent, this.m_inputInfo.Amount, this.m_inputInfo);
                        m_inputInfo.POSConditionCode = DE_025POSConditionCode;

                        #endregion
                        break;

                    case TransTypeID.CCCommTest:

                        MessageType = NashvilleConstant.MESSAGE_TYPE_NETWORK_MANAGEMENT_REQUEST;

                        #region " Mandatory Fields "

                        Random r = new Random();

                        m_inputInfo.TransID = r.Next(100000, 999999);
                        DE_011SystemsTraceAuditNum = Get_DE_011SystemsTraceAuditNum(m_inputInfo, itransType);
                        DE_037RetrievalRefNum = DE_011SystemsTraceAuditNum;
                        DE_070NetworkManagementInfoCode = NashvilleConstant.NETWORK_MANAGEMENT_INFORMATION_CODE;

                        #endregion

                        #region " Conditional Fields "

                        // NONE

                        #endregion

                        #region " Optional Fields "
                        //convert the date time to universal date time
                        DE_007TransmissionDateNTimeDT = DateTime.UtcNow;
                        m_inputInfo.TransmissionDate = DE_007TransmissionDateNTimeDT;

                        #endregion

                        break;
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogError("InitializeInputStoredCredentials: InitializeInput --> " + itransType + " --> " + ex.Message + " StackTrace: " + ex.StackTrace + " source: " + ex.Source);
                bValidData = false;
            }
        }

        #region Build Tables support for Stored Credentials (COF)
        private string GetField025POSConditionCode(string classification, CardType cardType, string entryMode, string sourceApp, bool isRecurring, bool isPrepaidCard, bool isRecurringSubSequent, decimal trxAmount, CreditCardTransaction m_inputInfo)
        {
            bool isMasterCard = Constants.lstMasterCard.Contains(cardType);
            bool isAmex = cardType.Equals(CardType.CT_307_AMEX_03_15);
            bool isDiscover = cardType.Equals(CardType.CT_302_Discover_06_16);
            bool isVisa = cardType.Equals(CardType.CT_306_VISA_04_16);
            bool isNotCCReturn = !m_inputInfo.TransTypeID.Equals(TransTypeID.CCReturn);

            switch (classification)
            {
                case Constants.CLASSIFICATION_RETAIL:             // RETAIL

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            if (entryMode == "0902")  // Swiped: Normal Presentment (i.e., customer is present with card)
                                return "00";
                            else
                                return "71";          // Card Present — Magnetic Stripe Cannot be Read   

                        case CardType.CT_310_Diners_03_14:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_307_AMEX_03_15:

                            if (entryMode == "0902")
                                return "00";
                            else
                                return "00";


                        default:
                            return "08";  // mail/phone order
                    }

                case Constants.CLASSIFICATION_MOTO:  // MOTO
                    if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                        || isRecurring) && !isPrepaidCard)
                    {
                        //1. For All card types if amount os 0 then Bit 025 = 52
                        if (trxAmount == 0)
                            return "52";
                        //2. Master Card and AMEX Recurring MIT Bit 025 = 04
                        //3. All MITSubsequest transactions Bit 025 = 04
                        else if ((isRecurringSubSequent || (isMasterCard && trxAmount > 0)) && isNotCCReturn)
                            return "04";
                        else
                            return "08";
                    }
                    //1. For all card type and Recurring first transaction if amount = 0 then Bit025 = 52
                    else if (trxAmount == 0)
                    {
                        return "52";
                    }
                    else if ((isAmex || isMasterCard) && m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) 
                        && trxAmount > 0 && isNotCCReturn)
                    {
                        return "04";
                    }
                    else if (isDiscover && trxAmount == 0)
                        return "52";
                    else
                    {
                        return "08";  // moto
                    }


                case Constants.CLASSIFICATION_ECOMM:   // (ECOMMERCE)
                    string bit25Value = string.Empty;
                    if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                        || isRecurring) && !isPrepaidCard)
                    {
                        //1. For all card type and Recurring first transaction if amount = 0 then Bit025 = 52 
                        if (trxAmount == 0)
                            bit25Value = "52";

                        //2. Master Card and AMEX Recurring MIT Bit 025 = 04
                        //3. All MITSubsequest transactions Bit 025 = 04
                        else if ((isRecurringSubSequent || isAmex || isMasterCard) && isNotCCReturn)
                            bit25Value = "04";


                        //4. For Ecomm if Transaction amount > 0  then Bit 025 = 59
                        //5. For EComm if Visa card Bit 025 = 59
                        else if (trxAmount > 0 || isVisa)
                            bit25Value = "59";  // ecommerce 

                        //6. For EComm if Discover card Bit 025 = 08
                        else if (trxAmount > 0 || isDiscover)
                            bit25Value = "08";  // ecommerce 

                        //else if ((cardType.Equals(CardType.CT_307_AMEX_03_15) || cardType.Equals(CardType.CT_305_MasterCard_05_16)
                        //||cardType.Equals(CardType.CT_315_MasterCard_07_16)||cardType.Equals(CardType.CT_305_MasterCard_36_16))&& trxAmount>0 )
                        //    bit25Value = "04";  // ecommerce 
                    }
                    //1. For all card type and Recurring first transaction if amount = 0 then Bit025 = 52
                    else if (trxAmount == 0)
                    {
                        bit25Value = "52";
                    }
                    else if ((isAmex || isMasterCard) && m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && trxAmount > 0 && isNotCCReturn)
                    {
                        return "04";
                    }
                    else if (isDiscover)
                    {
                        //Discover Ecomm: The transaction amounts are different. For any $0.0 transaction that has AVS,the Bit 25 should be 52.
                        // For Ecommerce DS, the bit 25 should be 59 when transaction amount is > $0.0.
                        if (trxAmount > 0)
                            bit25Value = "59";
                        else
                            bit25Value = "52";  // ecommerce 

                    }
                    else
                        bit25Value = "59";  // ecommerce 

                    return bit25Value;
            }
            return null;
        }

        protected byte[] BuildTable49(string entryMode)
        {
            //4166 alamadrid
            switch (m_inputInfo.Merchant.Classification)
            {
                case Constants.CLASSIFICATION_ECOMM:
                case Constants.CLASSIFICATION_MOTO:
                    if (m_inputInfo.InitiatedBy.ToUpper().Equals(Constants.SC_INITIATEDBY_MERCHANT))
                        return null;
                    break;
                case Constants.CLASSIFICATION_RETAIL:
                    if (entryMode == "0902")  //swiped
                        return null;
                    break;
            }
            //end
            if (m_inputInfo.CardType != CardType.CT_302_Discover_06_16 ||
                m_inputInfo.StoredCredentialsIndicator != Constants.SC_STOREDCREDENTIALINDICATOR_STORED)
            {
                byte[] data = new byte[9];

                int index = 0;

                data[index++] = 0x00;  // length (BCD)  : 0
                data[index++] = 0x07;  // length (BCD)  : 7
                data[index++] = 0x34;  // table id (HEX): 4
                data[index++] = 0x39;  // table id (HEX): 9

                if (string.IsNullOrEmpty(m_inputInfo.CardCVV2))
                {
                    List<CardType> lstCardTypes = new List<CardType>() {
                            CardType.CT_306_VISA_04_16, // DM-1256 PaymentXP 2.0 - CoF, Table 49 should not be present for Visa card COF for MOTO/EComm (8,11,13,18)
                            CardType.CT_307_AMEX_03_15, // AMEX only supports present '1'
                            CardType.CT_305_MasterCard_05_16,
                            CardType.CT_305_MasterCard_36_16,
                            CardType.CT_315_MasterCard_07_16
                        };

                    if (lstCardTypes.Contains(m_inputInfo.CardType))
                        return null;

                    data[index++] = 0x30;  // not provided
                                           //data[index++] = 0x39;  // Cardholder states that the card has no value imprint (visa; discover)
                }
                else
                {
                    data[index++] = 0x31;  // present
                }

                string cvv = m_inputInfo.CardCVV2.PadLeft(4, ' ');

                byte[] cvvBuffer = m_Nashvilleutil.String2ByteArray(cvv);

                for (int i = 0; i < cvvBuffer.Length; i++)
                    data[index++] = cvvBuffer[i];

                NashvilleLogger.LogEvent("Table 49: " + Encoding.ASCII.GetString(data));

                return data;
            }
            else return null;
        }

        override protected byte[] BuildTable14()
        {
            byte[] data = null;

            int index = 0;
            List<GenericListItem> lastResponseTransData = new List<GenericListItem>();
            bool IsVoid = m_inputInfo.TransTypeID == TransTypeID.CCVoid;
            bool isValidBillingMehod = IsValidBillingMethod(m_inputInfo.BillingMethod.ToUpper());

            if (IsVoid)
                lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID); //DM-3234 Emanuel
            else if (isValidBillingMehod)
                lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.TransID, m_inputInfo.InitialTransactionID); //DM-3869 Emanuel

            bool isValidRespData = IsValidResponseTransData(lastResponseTransData);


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



                    if (IsVoid && isValidRespData)
                    {
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // I have assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                    {
                        data[index++] = 0x59;  // ACI -> Y
                    }

                    if (m_inputInfo.IsUnscheduledSubsequent || m_inputInfo.IsMITSubsequent)
                    {
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    //SC-Reversal Only
                    //Removed IsRecurring 
                    else if ((IsVoid || isValidBillingMehod) && isValidRespData)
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
                    if (IsVoid && isValidRespData)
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
                    if (IsVoid && isValidRespData)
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

                    #region ACI
                    if (IsVoid && isValidRespData)
                    {
                        // 0x41 - ACI -> A
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // I have assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                    {
                        data[index++] = 0x59;  // ACI -> Y
                    }
                    #endregion

                    #region BankNET Date and BankNET Reference 
                    if (isValidBillingMehod || IsVoid || m_inputInfo.IsMITSubsequent)
                    {
                        string bankNetDate = string.Empty;
                        string bankNetRef = string.Empty;

                        if (!isValidRespData)
                        {
                            if(!string.IsNullOrEmpty(m_inputInfo.InitialTransactionID) && m_inputInfo.InitialTransactionID.Length > 4)
                                bankNetDate = m_inputInfo.InitialTransactionID.Trim().Substring(0, 4);

                            bankNetRef = GetBankNetRef(m_inputInfo.InitialTransactionID);
                        }
                        else
                        {
                            bankNetDate = GetBankNetDate(lastResponseTransData[0].ItemValue);
                            bankNetRef = lastResponseTransData[0].ItemValue.ToString().Substring(5, 9).Trim();
                        }

                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetDate); // BankNet Date
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetRef); // BankNet Ref
                    }
                    else
                    {
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>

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
                    #endregion

                    #region Filler
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    data[index++] = 0x20;  // Filler       -> <SPACE>
                    #endregion

                    #region CVC Error Code
                    if (m_inputInfo.Merchant.Classification.Equals("00") && IsVoid && isValidRespData)
                    {
                        string cvcError = lastResponseTransData[0].ItemValue.ToString().Substring(16, 1).Trim();
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, cvcError); //CVC Error 
                    }
                    else
                    {
                        data[index++] = 0x20;  // CVC Error    -> <SPACE>
                    }
                    #endregion

                    #region POS Entry Mode Change
                    data[index++] = 0x20;  // POS Entry    -> <SPACE>
                    #endregion

                    #region Transaction Edit Error Code
                    if (m_inputInfo.Merchant.Classification.Equals("00") && IsVoid && isValidRespData)
                    {
                        string transEditError = lastResponseTransData[0].ItemValue.ToString().Substring(18, 1).Trim();
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, transEditError); //  Trans Edit Er
                    }
                    else
                    {
                        data[index++] = 0x20;  // Trans Edit Er-> <SPACE>
                    }
                    #endregion

                    #region Market Specific DataIndicator and Filler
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
                    #endregion

                    #region Total Authorization Amount
                    if (IsVoid && isValidRespData)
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
                    if (m_inputInfo.IsMITSubsequent || m_inputInfo.IsCITSubsequent)
                    {
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    else if (IsVoid && isValidRespData)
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
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    data[index++] = 0x20;  // Filler  -> <SPACE>
                    if (IsVoid && isValidRespData)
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
                    if ((isValidBillingMehod || IsVoid) && isValidRespData)
                    {
                        string nrid = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, nrid); //Per the discussion with FDR - NRID is equivalent to transID
                    }
                    else if (m_inputInfo.IsMITSubsequent)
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
                    if (IsVoid && isValidRespData)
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
                    if (IsVoid && isValidRespData)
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
            string arrayByteString = data == null ? string.Empty : Encoding.UTF8.GetString(data).Replace("\0", string.Empty);
            NashvilleLogger.LogEvent("Table 14 value: " + arrayByteString);

            return data;
        }

        /// <summary>
        /// Validation of lastResponseTransData object
        /// </summary>
        /// <param name="lastResponseTransData">lastResponseTransData</param>
        /// <returns></returns>
        protected bool IsValidResponseTransData(List<GenericListItem> lastResponseTransData)
        {
            if (lastResponseTransData != null && lastResponseTransData.Count > 0 && lastResponseTransData[0].ItemValue.Length > 0)
                return true;
            return false;
        }

        /// <summary>
        /// Validation of Billing Method
        /// </summary>
        /// <param name="billingMethod">Billing Method</param>
        /// <returns></returns>
        protected bool IsValidBillingMethod(string billingMethod)
        {
            if (billingMethod.Equals(Constants.BILLINGMETHOD_RECURRING) || billingMethod.Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))
                return true;
            return false;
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
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel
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

                    if (m_inputInfo.IsUnscheduledSubsequent || m_inputInfo.IsMITSubsequent)
                    {
                        //string lastResponseTransID = m_Nashvilleutil.GetLastResponseTransID(Convert.ToInt32(m_inputInfo.MerchantID), m_inputInfo.CardNumber, m_inputInfo.CardExpDateMMYY);// m_inputInfo.ResponseTransID;
                        //index = m_Nashvilleutil.FormulateStringToByte(data, index, lastResponseTransID);

                        index = m_Nashvilleutil.FormulateStringToByte(data, index, m_inputInfo.InitialTransactionID);
                    }
                    //SC-Reversal Only
                    else if ((m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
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
                    if ((m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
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
                    if ((m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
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
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel

                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // Ani assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else if (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal)
                    {
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // Ani assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                    {
                        data[index++] = 0x59;  // ACI -> Y
                    }

                    //SC-Reversal Only
                    if ((m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string bankNetDate = GetBankNetDate(lastResponseTransData[0].ItemValue);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetDate); // BankNet Date
                    }
                    else
                    {
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                        data[index++] = 0x20;  // BankNet Date -> <SPACE>
                    }

                    if ((m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.IsMITSubsequent) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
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

                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid || m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal)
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
                    if (m_inputInfo.IsMITSubsequent)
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
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel

                        string nrid = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, nrid); //Per the discussion with FDR - NRID is equivalent to transID
                    }
                    else if (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal)
                    {
                        string nrid = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, nrid); //Per the discussion with FDR - NRID is equivalent to transID
                    }
                    else if (m_inputInfo.IsMITSubsequent)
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
                    if ((m_inputInfo.TransTypeID == TransTypeID.CCVoid) || (m_inputInfo.TransTypeID == TransTypeID.CCCreditReversal))
                    {
                        string leftpaddedAuthAmount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, leftpaddedAuthAmount); // First Auth Amt // Total Authorized Amount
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
            bool isRecurring = m_inputInfo.IsRecurring;
            bool isMITSubsequent = m_inputInfo.IsMITSubsequent;

            if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
            {
                isRecurring = m_inputInfo.IsOrgRecurring;
                isMITSubsequent = m_inputInfo.IsOrgMITSubsequent;
            }

            switch (applicationType)
            {
                case Constants.CLASSIFICATION_RETAIL:  // RETAIL

                    // does not apply to retail merchants
                    // omit this field

                    return null;

                case Constants.CLASSIFICATION_MOTO:  // MOTO

                    //Ani:Start:SC
                    switch (m_inputInfo.CardType)
                    {
                        //DM-4056 Removed Table 60 for Discover
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:

                            byte[] data = new byte[6];

                            int index = 0;

                            data[index++] = 0x00;  // length   : 0
                            data[index++] = 0x04;  // length   : 4
                            data[index++] = 0x36;  // table id : 6
                            data[index++] = 0x30;  // table id : 0

                            if (((!string.IsNullOrWhiteSpace(this.m_inputInfo.SourceApp) && RecurringSources.Contains(this.m_inputInfo.SourceApp.Trim().ToUpper()))
                                || isRecurring) && !this.m_inputInfo.IsPrepaidCard)
                            {
                                switch (m_inputInfo.CardType)
                                {
                                    //DM-4056 Removed Table 60 for Discover
                                    case CardType.CT_306_VISA_04_16:
                                    case CardType.CT_307_AMEX_03_15:    //DM-960

                                        if (isMITSubsequent)
                                        {
                                            data[index++] = 0x30;  // recurring/rebill: 0
                                            data[index++] = 0x32;  // recurring/rebill: 2  
                                        }
                                        else
                                        {
                                            if (m_inputInfo.CardType == CardType.CT_306_VISA_04_16)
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
                                //DM-960
                                List<CardType> mcList = new List<CardType>() {
                                    CardType.CT_305_MasterCard_05_16,
                                    CardType.CT_315_MasterCard_07_16,
                                    CardType.CT_305_MasterCard_36_16,
                                    CardType.CT_307_AMEX_03_15
                                };

                                //per re-cert 1. MC and AMEX 2. non COF 3.Initial Recurring Transaction must have table 60
                                if (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING)
                                    && mcList.Contains(m_inputInfo.CardType)
                                    && m_inputInfo.Amount > 0)
                                {
                                    data[index++] = 0x30;  // ecommerce: 0
                                    data[index++] = 0x32;  // ecommerce: 2

                                    NashvilleLogger.LogEvent("Table 60 for AMEX - MOTO: " + Encoding.ASCII.GetString(data));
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

                case Constants.CLASSIFICATION_ECOMM: // ECOMMERCE

                    switch (m_inputInfo.CardType)
                    {
                        case CardType.CT_305_MasterCard_05_16: //DM-4072 Emanuel
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15: //DM-4036 Emanuel
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_310_Diners_03_14:

                            byte[] data = new byte[6];

                            int index = 0;

                            data[index++] = 0x00;  // length   : 0
                            data[index++] = 0x04;  // length   : 4
                            data[index++] = 0x36;  // table id : 6
                            data[index++] = 0x30;  // table id : 0


                            if (((!string.IsNullOrWhiteSpace(sourceApp) && RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !this.m_inputInfo.IsPrepaidCard)
                            {
                                if (isMITSubsequent)
                                {
                                    data[index++] = 0x30;  // recurring/rebill: 0
                                    if (Constant.Discover_Dinners_JCB_CardTypes.Contains(m_inputInfo.CardType))
                                        data[index++] = 0x37;  // recurring/rebill: 7
                                    else
                                        data[index++] = 0x32;  // recurring/rebill: 2  
                                }

                                else
                                {
                                    data[index++] = 0x30;  // ecommerce: 0
                                    data[index++] = 0x37;  // ecommerce: 7  
                                }
                            }
                            else
                            {
                                //DM-960
                                List<CardType> mcList = new List<CardType>() {
                                    CardType.CT_305_MasterCard_05_16,
                                    CardType.CT_315_MasterCard_07_16,
                                    CardType.CT_305_MasterCard_36_16,
                                    CardType.CT_307_AMEX_03_15
                                };

                                if (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING)
                                    && mcList.Contains(m_inputInfo.CardType)
                                    && m_inputInfo.Amount > 0)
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
            return null;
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

                    tables.Add(this.BuildTable14());
                    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                    //Ani: Table 49 should not be present for Visa card COF.

                    // Need to revisit 
                    // For In House Recurring Rule
                    //For all card types other than Discover

                    //if (m_inputInfo.CardType != CardType.CT_302_Discover_06_16)
                    tables.Add(this.BuildTable49(entryMode));    // "X"
                                                                 //For Discover Used/Subsequent
                                                                 //else if (m_inputInfo.StoredCredentialsIndicator != Constants.SC_STOREDCREDENTIALINDICATOR_STORED)
                                                                 //    tables.Add(this.BuildTable49(applicationType, entryMode));    // "X"                

                    //DM-89 Send Table 55
                    List<CardType> lstVisaMasterCard = new List<CardType>() {
                                CardType.CT_305_MasterCard_05_16,
                                CardType.CT_315_MasterCard_07_16,
                                CardType.CT_305_MasterCard_36_16,
                                CardType.CT_306_VISA_04_16
                            };

                    if (lstVisaMasterCard.Contains(m_inputInfo.CardType))
                    {
                        tables.Add(this.BuildTable55());
                    }

                    var table60 = this.BuildTable60(applicationType, this.m_inputInfo.SourceApp);
                    string table60String = table60 == null ? "" : Encoding.ASCII.GetString(table60);
                    NashvilleLogger.LogEvent("Table 60: " + table60String);

                    tables.Add(table60);
                    tables.Add(this.BuildTable69());
                    tables.Add(this.BuildTableDS());
                    tables.Add(this.BuildTableVI());
                    tables.Add(this.BuildTableMC());

                    #region TableSD

                    if (m_inputInfo.IsOnlineRefundAuth)
                    {
                        tables.Add(this.BuildTableSDForVPR());
                    }
                    else
                    {
                        tables.Add(this.BuildTableSD());
                    }

                    #endregion

                    //DM-1392 Partial Auth
                    if (m_inputInfo.Merchant.Classification == Constants.CLASSIFICATION_RETAIL
                        && m_inputInfo.Merchant.IsPartialAuthEnabled
                        && m_inputInfo.Amount > 0)  //DM-2981
                    {
                        tables.Add(this.BuildTable68());
                    }

                    break;

                case TransTypeID.CCVoid:

                    tables.Add(this.BuildTable14());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"

                    var buildT60 = this.BuildTable60(applicationType, this.m_inputInfo.SourceApp);
                    string btable60String = buildT60 == null ? string.Empty : Encoding.ASCII.GetString(buildT60);

                    tables.Add(buildT60);

                    NashvilleLogger.LogEvent("Table 60: " + btable60String);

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
            NashvilleLogger.LogEvent("**************Begin Build Table DS*************");
            switch (m_inputInfo.CardType)
            {
                case CardType.CT_302_Discover_06_16:
                case CardType.CT_310_Diners_03_14:
                case CardType.CT_309_JCB_03_16:
                    byte[] data;

                    NashvilleLogger.LogEvent(@"Is Stored Credential Enabled: " + m_inputInfo.IsStoredCredentialEnabled +
                                            "\nIs Recurring: " + m_inputInfo.IsRecurring +
                                            "\nIs MIT Subsequent: " + m_inputInfo.IsMITSubsequent);

                    // Need to revisit at re-certification after Sep. 2021
                    //Ani Start
                    if (m_inputInfo.IsRecurring && m_inputInfo.IsMITSubsequent)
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
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel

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

                    var arrayByteString = Encoding.UTF8.GetString(data);
                    NashvilleLogger.LogEvent("TableDS value: " + arrayByteString);

                    return data;
                default:
                    NashvilleLogger.LogEvent("**************End Build Table DS*************");
                    return null;
            }
        }

        override protected byte[] BuildTableSD()
        {
            TableSDBase tmpTableSD = new TableSD();
            tmpTableSD = new TagEI(tmpTableSD, m_inputInfo);
            tmpTableSD = new TagPF(tmpTableSD, m_inputInfo);
            tmpTableSD = new TagFI(tmpTableSD, m_inputInfo, m_Nashvilleutil); //DM-2526 Javier
            tmpTableSD = new TagVC(tmpTableSD, m_inputInfo);    //DM-4165 Moved below to validate for Tag FI 
            tmpTableSD = new TagAR(tmpTableSD, m_inputInfo); //DM-2542 Javier
            tmpTableSD = new TagMR(tmpTableSD, m_inputInfo, m_Nashvilleutil); //DM-4201

            List<byte> tmpData = tmpTableSD.GetData();
            int tmpLength = tmpTableSD.GetLength();

            //check if any tag was added
            if (tmpLength > 2)
            {
                tmpData.Insert(0, 0x00);
                tmpData.Insert(1, tmpTableSD.GetBCD(tmpLength));

                NashvilleLogger.LogEvent(tmpTableSD.GetDescription());

                return tmpData.ToArray();
            }
            else
            {
                return null;
            }
        }

        #endregion

        protected byte[] BuildTableSDForVPR()
        {
            TableSDBase tmpTableSD = new TableSD();
            tmpTableSD = new TagOR(tmpTableSD, m_inputInfo);
            tmpTableSD = new TagPF(tmpTableSD, m_inputInfo);

            List<byte> tmpData = tmpTableSD.GetData();
            int tmpLength = tmpTableSD.GetLength();

            //check if any tag was added
            if (tmpLength > 2)
            {
                tmpData.Insert(0, 0x00);
                tmpData.Insert(1, tmpTableSD.GetBCD(tmpLength));

                NashvilleLogger.LogEvent(tmpTableSD.GetDescription());

                return tmpData.ToArray();
            }
            else
            {
                return null;
            }
        }

        #region Build Tables support for Normal Flow
        private byte[] BuildTable14NormalFlow()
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
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // I have assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                        data[index++] = 0x59;  // ACI -> Y

                    //SC-Reversal Only
                    //Removed IsRecurring 
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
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
                    lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel

                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        //data[index++] = 0x41;  // ACI -> A

                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // I have assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                    }
                    else
                    {
                        data[index++] = 0x59;  // ACI -> Y
                    }

                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        if (lastResponseTransData != null && lastResponseTransData.Count > 0)
                        {
                            string bankNetDate = GetBankNetDate(lastResponseTransData[0].ItemValue);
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

                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)  //||  m_inputInfo.IsMITSubsequent 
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

                    if (m_inputInfo.Merchant.Classification.Equals(Constants.CLASSIFICATION_RETAIL) && (m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        string cvcError = lastResponseTransData[0].ItemValue.ToString().Substring(16, 1);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, cvcError); //CVC Error 
                    }
                    else
                    {
                        data[index++] = 0x20;  // CVC Error    -> <SPACE>
                    }

                    data[index++] = 0x20;  // POS Entry    -> <SPACE>

                    if ((m_inputInfo.Merchant.Classification.Equals(Constants.CLASSIFICATION_RETAIL) && m_inputInfo.TransTypeID == TransTypeID.CCVoid))
                    {
                        string transEditError = lastResponseTransData[0].ItemValue.ToString().Substring(18, 1);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, transEditError); //  Trans Edit Er
                    }
                    else
                    {
                        data[index++] = 0x20;  // Trans Edit Er-> <SPACE>
                    }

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
                    if (m_inputInfo.TransTypeID.Equals(TransTypeID.CCVoid))
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel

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
                    if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
                    {
                        lastResponseTransData.Clear();
                        lastResponseTransData = m_Nashvilleutil.GetLastResponseTransData(m_inputInfo.OriginalTransID);//DM-3234 Emanuel

                        string nrid = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, nrid); //Per the discussion with FDR - NRID is equivalent to transID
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

            string arrayByteString = data == null ? string.Empty : Encoding.UTF8.GetString(data).Replace("\0", string.Empty);
            NashvilleLogger.LogEvent("Table 14 value: " + arrayByteString);

            return data;
        }

        private byte[] BuildTable14CreditCardCreditReversalNormalFlow()
        {
            byte[] data = new byte[50];
            CardType cardType = m_inputInfo.CardType;
            int index = 0;
            List<GenericListItem> lastResponseTransData = m_Nashvilleutil.GetOrgTransData(m_inputInfo.OriginalTransID);

            #region Initial 4
            data[index++] = 0x00;  // length (BCD)  : 0
            data[index++] = 0x48;  // length (BCD)  : 48
            data[index++] = 0x31;  // table id (HEX): 1
            data[index++] = 0x34;  // table id (HEX): 4
            #endregion

            if (lastResponseTransData != null && lastResponseTransData.Count > 0 && !cardType.Equals(CardType.CT_307_AMEX_03_15))
            {
                #region ACI 1 length
                switch (cardType)
                {
                    case CardType.CT_306_VISA_04_16:
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_315_MasterCard_07_16:
                    case CardType.CT_305_MasterCard_36_16:
                        string aci = lastResponseTransData[0].ItemValue.ToString().Substring(0, 1); // Ani assigned Table14Response to ItemValue
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, aci);
                        break;
                    case CardType.CT_302_Discover_06_16:
                    case CardType.CT_310_Diners_03_14:
                    case CardType.CT_309_JCB_03_16:
                        data[index++] = 0x58;  // ACI -> X
                        break;
                }
                #endregion

                #region Tran ID 15 length or BankNet (BankDate 4, BankRef 9) 13 length
                switch (cardType)
                {
                    case CardType.CT_306_VISA_04_16:
                    case CardType.CT_302_Discover_06_16:
                    case CardType.CT_310_Diners_03_14:
                    case CardType.CT_309_JCB_03_16:
                        //Tran ID
                        string transID = lastResponseTransData[0].ItemValue.ToString().Substring(1, 15);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, transID);
                        break;
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_315_MasterCard_07_16:
                    case CardType.CT_305_MasterCard_36_16:
                        //BankNETDate
                        string bankNetDate = GetBankNetDate(lastResponseTransData[0].ItemValue);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetDate);

                        //BankNETRef
                        string bankNetRef;
                        if (lastResponseTransData.Count.Equals(0))
                            bankNetRef = m_inputInfo.InitialTransactionID.Trim().Substring(4, 9);
                        else
                            bankNetRef = lastResponseTransData[0].ItemValue.ToString().Substring(5, 9).Trim();

                        index = m_Nashvilleutil.FormulateStringToByte(data, index, bankNetRef);
                        break;
                }
                #endregion

                #region Validation code 4 plus 2 spaces or 20 spaces
                switch (cardType)
                {
                    case CardType.CT_306_VISA_04_16:
                        //Validation Code
                        string validationCode = lastResponseTransData[0].ItemValue.ToString().Substring(16, 4);
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, validationCode);
                        data[index++] = 0x20;  // Filler (Market Specific Data Indicator) -> <SPACE>
                        data[index++] = 0x20;  // Filler (RPS)-> <SPACE>

                        break;
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_315_MasterCard_07_16:
                    case CardType.CT_305_MasterCard_36_16:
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
                        break;
                    case CardType.CT_302_Discover_06_16:
                    case CardType.CT_310_Diners_03_14:
                    case CardType.CT_309_JCB_03_16:
                        data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                        data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                        data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                        data[index++] = 0x20;  // Filler (Validation Code) -> <SPACE>
                        data[index++] = 0x20;  // Filler (Market Specific Data Indicator) -> <SPACE>
                        data[index++] = 0x20;  // Filler (RPS)-> <SPACE>
                        break;
                }
                #endregion

                string amount = CommonUtility.Validation.LeftPadding(lastResponseTransData[0].ItemText, 12, "0");

                #region First Auth Amount 12
                switch (cardType)
                {
                    case CardType.CT_306_VISA_04_16:
                    case CardType.CT_302_Discover_06_16:
                    case CardType.CT_310_Diners_03_14:
                    case CardType.CT_309_JCB_03_16:
                        index = m_Nashvilleutil.FormulateStringToByte(data, index, amount); // First Auth Amt
                        break;
                }
                #endregion

                #region Total amount 12
                m_Nashvilleutil.FormulateStringToByte(data, index, amount); // Total Auth Amt
                #endregion
            }
            else
            {
                data[index++] = 0x58;  // AMEX Indicator -> X                    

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
            }

            return data;
        }

        private byte[] BuildTable49NormalFlow(string applicationType, string entryMode)
        {
            if (applicationType == "00" && entryMode == "0902")  // retail and swiped
            {
                // do don't anything
                return null;
            }
            else
            {
                byte[] data = new byte[9];

                int index = 0;

                data[index++] = 0x00;  // length (BCD)  : 0
                data[index++] = 0x07;  // length (BCD)  : 7
                data[index++] = 0x34;  // table id (HEX): 4
                data[index++] = 0x39;  // table id (HEX): 9

                if (string.IsNullOrEmpty(m_inputInfo.CardCVV2))
                {
                    if (m_inputInfo.CardType == CardType.CT_307_AMEX_03_15)  // AMEX only supports present '1'
                        return null;

                    if (m_inputInfo.CardType == CardType.CT_305_MasterCard_05_16 || m_inputInfo.CardType == CardType.CT_305_MasterCard_36_16 || m_inputInfo.CardType == CardType.CT_315_MasterCard_07_16)
                        return null;

                    data[index++] = 0x30;  // not provided
                    //data[index++] = 0x39;  // Cardholder states that the card has no value imprint (visa; discover)
                }
                else
                {
                    data[index++] = 0x31;  // present
                }

                string cvv = m_inputInfo.CardCVV2.PadLeft(4, ' ');

                byte[] cvvBuffer = m_Nashvilleutil.String2ByteArray(cvv);

                for (int i = 0; i < cvvBuffer.Length; i++)
                    data[index++] = cvvBuffer[i];

                NashvilleLogger.LogEvent("Table 49: " + Encoding.ASCII.GetString(data));

                return data;
            }
        }

        private byte[] BuildTable60NormalFlow(string applicationType, string sourceApp)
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
                                if (m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING)
                                    && (m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_05_16) || m_inputInfo.CardType.Equals(CardType.CT_315_MasterCard_07_16)
                                    || m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_36_16) || m_inputInfo.CardType.Equals(CardType.CT_307_AMEX_03_15)) && m_inputInfo.Amount > 0)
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

        private byte[] BuildField063RequestNormalFlow(string applicationType, string entryMode)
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

                    tables.Add(this.BuildTable14NormalFlow());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                    //Ani: Table 49 should not be present for Visa card COF.
                    //if (m_inputInfo.IsStoredCredentialEnabled)
                    //{
                    // Need to revisit 
                    // For In House Recurring Rule
                    if (!m_inputInfo.IsMITSubsequent && !m_inputInfo.IsUnscheduledSubsequent)
                    {
                        tables.Add(this.BuildTable49NormalFlow(applicationType, entryMode));    // "X"
                    }


                    //}
                    //else
                    //    tables.Add(this.BuildTable49(applicationType, entryMode));    // "X"

                    //Ani: End

                    //DM-89 Send Table 55
                    List<CardType> lstVisaMasterCard = new List<CardType>() {
                                CardType.CT_305_MasterCard_05_16,
                                CardType.CT_315_MasterCard_07_16,
                                CardType.CT_305_MasterCard_36_16,
                                CardType.CT_306_VISA_04_16
                            };

                    if (lstVisaMasterCard.Contains(m_inputInfo.CardType))
                    {
                        tables.Add(this.BuildTable55());
                    }

                    if (m_inputInfo.IsOnlineRefundAuth)
                    {
                        tables.Add(this.BuildTableSDForVPR());
                    }
                    else
                    {
                        tables.Add(this.BuildTableSDNormalFlow());
                    }

                    //For Industry = MOTO; Card = Master Card; TransType = MIT do not pass table 60 (Ref: Paysafe_COF_DM_Auth_Analysis_Report_090419_Report_952019_171635585.xlsx)
                    //if (!((m_inputInfo.IsStoredCredentialEnabled && m_inputInfo.IsMIT
                    //    && (m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_05_16)
                    //    || m_inputInfo.CardType.Equals(CardType.CT_305_MasterCard_36_16)
                    //    || m_inputInfo.CardType.Equals(CardType.CT_315_MasterCard_07_16)))
                    //    && applicationType.Equals("08")))
                    //{
                    //    tables.Add(this.BuildTable60(applicationType, this.m_inputInfo.SourceApp));
                    //}
                    tables.Add(this.BuildTable60NormalFlow(applicationType, this.m_inputInfo.SourceApp));
                    tables.Add(this.BuildTable69());
                    tables.Add(this.BuildTableDSNormalFlow());
                    tables.Add(this.BuildTableVI());
                    tables.Add(this.BuildTableMC());

                    //DM-1392 Partial Auth
                    if (m_inputInfo.Merchant.Classification == Constants.CLASSIFICATION_RETAIL
                        && m_inputInfo.Merchant.IsPartialAuthEnabled
                        && m_inputInfo.Amount > 0)  //DM-2981
                    {
                        tables.Add(this.BuildTable68());
                    }

                    break;

                case TransTypeID.CCVoid:

                    tables.Add(this.BuildTable14NormalFlow());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                    tables.Add(this.BuildTable60NormalFlow(applicationType, this.m_inputInfo.SourceApp));

                    //Need to check about Discover  - As we did not test Full Auth Reversal for Discover. Testcase #59 & 59a
                    break;

                //Ani:Start:VPR
                case TransTypeID.CCCreditReversal:
                    if (m_inputInfo.IsOnlineRefundAuth)
                    {
                        tables.Add(this.BuildTable14CreditCardCreditReversalNormalFlow());    // "N" "010077123107571" "IV  "_" "_" "000000000000" "000000000000"
                        tables.Add(this.BuildTable60NormalFlow(applicationType, this.m_inputInfo.SourceApp));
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

        private byte[] BuildTableDSNormalFlow()
        {
            switch (m_inputInfo.CardType)
            {
                case CardType.CT_302_Discover_06_16:
                case CardType.CT_310_Diners_03_14:
                case CardType.CT_309_JCB_03_16:
                    byte[] data;

                    // Need to revisit at re-certification after Sep. 2021
                    //Ani Start
                    //DM-1243 TOR applies also for non CoF

                    data = new byte[4];

                    int index = 0;

                    data[index++] = 0x00;
                    data[index++] = 0x02;
                    data[index++] = 0x44;
                    data[index++] = 0x53;

                    return data;
                default:

                    return null;
            }
        }

        private byte[] BuildTableSDNormalFlow()
        {
            TableSDBase tmpTableSD = new TableSD();
            //for non-CoF we do not require tags VC or EI?
            //tmpTableSD = new TagVC(tmpTableSD, m_inputInfo);
            //tmpTableSD = new TagEI(tmpTableSD, m_inputInfo);
            tmpTableSD = new TagPF(tmpTableSD, m_inputInfo);
            tmpTableSD = new TagAR(tmpTableSD, m_inputInfo); //DM-2542 Javier

            List<byte> tmpData = tmpTableSD.GetData();
            int tmpLength = tmpTableSD.GetLength();

            //check if any tag was added
            if (tmpLength > 2)
            {
                tmpData.Insert(0, 0x00);
                tmpData.Insert(1, tmpTableSD.GetBCD(tmpLength));

                NashvilleLogger.LogEvent(tmpTableSD.GetDescription());

                return tmpData.ToArray();
            }
            else
            {
                return null;
            }
        }
        #endregion

        private string GetField022POSEntryModeNormalFlow(CreditCardTransaction m_inputInfo, TransTypeID itransType)
        {
            string resultDE_022POSEntryMode = string.Empty;

            switch (m_inputInfo.Merchant.Classification)
            {
                case Constants.CLASSIFICATION_RETAIL:

                    if (m_inputInfo.EntryMode == Constants.ENTRYMODE_SWIPE)
                        resultDE_022POSEntryMode = "902";
                    else
                        resultDE_022POSEntryMode = "012";  // keyed
                    break;

                case Constants.CLASSIFICATION_ECOMM:
                        resultDE_022POSEntryMode = "012"; //DM-4637 & DM-4951 Emanuel
                    break;
                case Constants.CLASSIFICATION_MOTO:

                    resultDE_022POSEntryMode = "012";
                    break;
            }

            return resultDE_022POSEntryMode;
        }

        private string GetField022POSEntryModeStoredCredentials(CreditCardTransaction m_inputInfo, TransTypeID itransType)
        {
            string resultDE_022POSEntryMode = string.Empty;

            //DM-1095 - PaymentXP 2.0 - CoF, MasterCard - COF CIT transaction for Ecomm - recurring amount is 0 (test case 26)
            //DM-1094 - PaymentXP 2.0 - CoF, MasterCard - COF CIT transaction for Ecomm - amount is 0(test case 23)
            //DM-1092 - PaymentXP 2.0 - CoF, MasterCard - COF CIT transaction for Ecomm (test case 21)
            switch (m_inputInfo.Merchant.Classification)
            {
                case Constants.CLASSIFICATION_ECOMM:
                case Constants.CLASSIFICATION_MOTO:

                    bool isStored = (m_inputInfo.StoredCredentialsIndicator.ToUpper() == Constants.SC_STOREDCREDENTIALINDICATOR_STORED);
                    bool isUsed = (m_inputInfo.StoredCredentialsIndicator.ToUpper() == Constants.SC_STOREDCREDENTIALINDICATOR_USED);
                    bool isSubsequent = (m_inputInfo.IsCITSubsequent || m_inputInfo.IsMITSubsequent || m_inputInfo.IsUnscheduledSubsequent);
                    bool isCITSubsequent = (m_inputInfo.IsCITSubsequent);
                    bool isRecurring = (m_inputInfo.IsRecurring);

                    switch (m_inputInfo.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            if (isStored)
                            {
                                //When Visa & Tag VC = 1, Send POS Entry = 01
                                resultDE_022POSEntryMode = "012";
                            }
                            else if (isUsed && isSubsequent)
                            {
                                //When Visa & Tag VC is present, Send POS Entry = 10
                                resultDE_022POSEntryMode = "102";
                            }
                            break;

                        case CardType.CT_307_AMEX_03_15:

                            if (isStored)
                            {
                                resultDE_022POSEntryMode = "012";
                            }
                            else if (isUsed && isSubsequent)
                            {
                                //When Amex & Tag VC is present (4) and storeccredential = Used, Send POS Entry = 10|
                                resultDE_022POSEntryMode = "102";
                            }
                            break;

                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_310_Diners_03_14:

                            if (isStored)
                            {
                                resultDE_022POSEntryMode = "012";
                            }
                            else if (isUsed && (isRecurring || isSubsequent))
                            {
                                //When Discover & IsRecurring = 1, Send POS Entry = 10
                                //OR
                                //When Discover & CITSubsequent = 1, Send POS Entry = 10
                                resultDE_022POSEntryMode = "102";
                            }
                            break;

                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_15_16:
                        case CardType.CT_305_MasterCard_36_16:

                            if (isStored)
                            {
                                resultDE_022POSEntryMode = "012";
                            }
                            else if (isUsed && (isRecurring || isSubsequent))
                            {
                                //When Mastercard &IsRecurring = 1, Send POS Entry = 10
                                //OR
                                //When Mastercard & Tag FI = M102; M103, OR M208 Send POS Entry = 10
                                resultDE_022POSEntryMode = "102";
                            }
                            break;
                    }

                    break;
            }

            return resultDE_022POSEntryMode;
        }
        //DM-3920 by Gabriel Gonzalez
        private string Get_DE_011SystemsTraceAuditNum(CreditCardTransaction m_inputInfo, TransTypeID itransType)
        {
            switch (itransType)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:
                case TransTypeID.CCReturn:
                case TransTypeID.CCReturnBlind:
                case TransTypeID.CCCommTest:
                    return m_inputInfo.TransID.ToString();
                case TransTypeID.CCCreditReversal:
                case TransTypeID.CCVoid:
                    return m_inputInfo.OriginalTransID.ToString();
                default:
                    return string.Empty;
            }
        }

        private string GetBankNetDate(string itemValue)
        {
            string result = "    "; //Space filled value for MC USA

            if (!string.IsNullOrEmpty(itemValue) && itemValue.Length > 4)
            {
                result = itemValue.Substring(1, 4);
            }

            return result;
        }

        private string GetBankNetRef(string itemValue)
        {
            string result = string.Empty; //Space filled value for MC USA

            if (!string.IsNullOrEmpty(itemValue) && itemValue.Length > 9)
            {
                result = itemValue.Trim().Substring(4, 9);
            }

            return result;
        }
    }
}
