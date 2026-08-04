using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.ServiceModel;
using System.Threading;
using System.Collections.Generic;

using System.Runtime.Remoting;


namespace PaymentXP.BusinessObjects.FDR
{
    
    /// <summary>
    /// Summary description for BuyPassServerObject.
    /// </summary>
    public class FDRServerObject : DataElement
    {
        //Socket socClient;  
        CreditCardTransaction m_inputInfo = null;
        ResponseCC result = null;
        FDRUtil m_FDRutil = new FDRUtil();        

        string strResponse = "";

        
        static readonly object reqLock = new object();

        private static int _TimeoutCount = 0;

        Dictionary<BitNum, byte[]> requestMap = new Dictionary<BitNum, byte[]>();
        Dictionary<BitNum, bool> ConvertMap = new Dictionary<BitNum, bool>();

        public FDRServerObject()
        {
            try
            {
                for (int i = 1; i < 129; i++)
                {
                    BitNum flag = (BitNum)i;
                    ConvertMap[flag] = false;
                }
                //   ConvertMap[BitNum.Track2Data] = true;               //field 35
                ConvertMap[BitNum.RetrievalRefNum] = true;          //field 37
                ConvertMap[BitNum.AuthCode] = true;                 //field 38
                ConvertMap[BitNum.ResponseCode] = true;             //field 39
                ConvertMap[BitNum.CardAcceptorTerminalID] = true;   //field 41
                ConvertMap[BitNum.CardAcceptorIDCode] = true;       //field 42
                ConvertMap[BitNum.CardAcceptorNameNLoc] = true;     //field 43
                ConvertMap[BitNum.AdditionalResponseData] = true;   //field 44
                ConvertMap[BitNum.Track1Data] = true;               //field 45
                ConvertMap[BitNum.AdditionalPrivateData] = true;   //field 48
                ConvertMap[BitNum.PINData] = true;                  //field 52             
                ConvertMap[BitNum.AdditionalAmt] = true;            //field 54
                ConvertMap[BitNum.CustomPaymentService] = true;     //field 62
                ConvertMap[BitNum.NetworkManagementInfoCode] = true;//field 70
                ConvertMap[BitNum.AccountInfo1] = true;             //field 102     
                ConvertMap[BitNum.AVSCheckAuthData] = true;         //field 123   
                ConvertMap[BitNum.IssuerTraceData] = true;          //field 126 

                ConvertMap[BitNum.UnknownBit60] = true;          //field 60

                // Amit Patne 12/14/2017
                // PXP-2984 TLS1.2:  Bank Jobs
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception ex)
            { 
            
            }
        }

        public string SendRequest(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string strReturn = "";

            m_inputInfo = inputInfo;  //keep original data
            Init();

            if (!SendReceiveTransaction(iProcesscode, inputInfo))
                strReturn = strResponse;
            else
                strReturn = CreateResponseFormat(Constant.RESULT_SUCCESS, true);

            return strReturn;
            //Random r = new Random();
            //return "FDR_AuthorizationCode=" + r.Next(10000, 99999) + "&FDR_ResponseCode=00&FDR_ResponseMessage=APPROVED OR COMPLETED SUCCESSFULLY&FDR_AVSResponseCode=X&FDR_AVSResponseMsg=ADDRESS AND ZIP MATCH&FDR_CVV2ResponseCode=U&FDR_CVV2ResponseMsg=CVV MATCH";
        }

        #region " private variable "
        private byte[] cTransRequest = new byte[FDRConstant.MAX_SIZE];
        private byte[] cTransResponse = new byte[FDRConstant.MAX_SIZE];
        private int requestLen = 0;
        private int responseLen = 0;
        private int ResponseBytePointer; // = 19;	//	the first data char indicates only first 8 bytes are set (11+8)
        //private int timeout = int.Parse(Util.GetConfigValue(filePath,"timeout")) * 1000;      
        private static string filePath = Util.GetConfigFilePath("FDRConfig");
        #endregion

        #region " private function "

        private byte[] ExtractArrayElements(byte[] array, int start, int end, int len)
        {
            byte[] temp = new byte[len];
            int count = 0;
            for (int i = start; i < end + 1; i++)
            {
                temp[count] = array[i];
                count++;
            }

            return temp;
        }

        private bool SendReceiveTransaction(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string msgType = m_FDRutil.GetMsgType(iProcesscode);
            strResponse = "";
            
            try
            {
                FDRLogger.LogEvent("start InitializeInput(iProcesscode)");
                InitializeInput(iProcesscode);
                FDRLogger.LogEvent("finish InitializeInput(iProcesscode)");

                // test return false;
                if (FDRServerObject.bValidData)
                {
                    if (!MandatoryFieldCheck(iProcesscode))
                    {
                        strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);
                        return false;
                    }

                    CreateRequestFormat(msgType);

                    string CLIENT_URL = inputInfo.Merchant.AuthPlatform.PostAddress;

                    /* Windows Service Hosting of remote objects */
                    RemServerObject remServerObject = null;

                    try
                    {
                        //CLIENT_URL = "http://10.10.82.92/Omaha/FDRRemotingHost.rem";
                        //CLIENT_URL = "http://10.10.80.91/Omaha/FDRRemotingHost.rem";

                        //calls legacy remoting service
                        if (CLIENT_URL.StartsWith("TCP"))
                            remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), CLIENT_URL);
                        else
                            remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), CLIENT_URL);

                    }
                    catch (Exception exc)
                    {
                        string error = "FDRServerObject.SendReceiveTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;
                        FDRLogger.LogEvent(error);
                        FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                        this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false, "A");

                        strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

                        return false;
                    }

                    if (!remServerObject.SendRequest(inputInfo.TransID, cTransRequest, requestLen))
                    {
                        strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);

                        this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false, "B");

                        return false;
                    }
                    else
                    {
                        cTransResponse = remServerObject.GetResponse(inputInfo.TransID);

                        if (cTransResponse == null)
                        {
                            // possible timeout?
                            _TimeoutCount++;
                      
                            strResponse = CreateResponseFormat(Constant.RESULT_TIMEOUT, false);

                            if (_TimeoutCount >= 3)
                            {
                                _TimeoutCount = 0;

                                FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", "AUTH TIMEOUT", Processor.NotifyFromEmail, Processor.NotifyToEmail);

                                this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false, "C");
                            }

                            return false;
                        }
                        else
                        {
                            _TimeoutCount = 0;

                            responseLen = cTransResponse.Length - 1;

                            FDRLogger.LogEvent("response length: " + responseLen);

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
                    // invalid data
                    strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);
                    return false;
                }
            }
            catch (Exception exc)
            {
                string error = "FDRServerObject.SendReceiveTransaction -> " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
                
                return false;
            }
        }

        private bool SendReceiveTransactionV2(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string msgType = m_FDRutil.GetMsgType(iProcesscode);
            this.strResponse = "";

            try
            {
                FDRLogger.LogEvent("start InitializeInput(iProcesscode)");
                InitializeInput(iProcesscode);
                FDRLogger.LogEvent("finish InitializeInput(iProcesscode)");

                // test return false;
                if (FDRServerObject.bValidData)
                {
                    if (!MandatoryFieldCheck(iProcesscode))
                    {
                        this.strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);
                        return false;
                    }

                    CreateRequestFormat(msgType);

                    string remoteUrl = inputInfo.Merchant.AuthPlatform.PostAddress;

                    /* Windows Service Hosting of remote objects */
                    RemServerObject remServerObject = null;

                    try
                    {
                        //remoteUrl = "http://10.10.82.91/Nashville/NashvilleRemotingHost.rem";
                        //remoteUrl = "http://10.10.82.92/wcfomaha/omahagateway.svc";

                        //if (!string.IsNullOrWhiteSpace(inputInfo.PostAuthOverrideURL))
                        //{
                        //    remoteUrl = inputInfo.PostAuthOverrideURL;
                        //}

                        //calls legacy remoting service
                        if (remoteUrl.StartsWith("TCP"))
                            remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), remoteUrl);
                        else
                            remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), remoteUrl);

                    }
                    catch (Exception exc)
                    {
                        string error = "FDRServerObject.SendReceiveTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;
                        FDRLogger.LogEvent(error);
                        FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                        this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false, "A");

                        strResponse = CreateResponseFormat(Constant.RESULT_SYSTEM_ERROR, false);

                        return false;
                    }

                    //need to create a new byte array for the request because the global 
                    //cTransRequest array always gets set to a max size of 1024 and we only
                    //want to send a req with the actual size of the req. if we don't do this
                    //then first data will fail to respond because they don't like having
                    //byte arrays with a 0 value for each trailing index after the actual req size
                    byte[] req = new byte[this.requestLen];
                    Buffer.BlockCopy(this.cTransRequest, 0, req, 0, req.Length);

                    this.cTransResponse = remServerObject.SendRecvTransaction(inputInfo.TransID, req);

                    if (this.cTransResponse == null)
                    {
                        // possible timeout?
                        FDRServerObject._TimeoutCount++;

                        this.strResponse = CreateResponseFormat(Constant.RESULT_TIMEOUT, false);

                        if (FDRServerObject._TimeoutCount >= 3)
                        {
                            FDRServerObject._TimeoutCount = 0;

                            FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", "AUTH TIMEOUT", Processor.NotifyFromEmail, Processor.NotifyToEmail);

                            this.SetPostAddressActive(inputInfo.Merchant.AuthPlatform.PlatformPostID, false, "C");
                        }
                    }
                    else
                    {
                        FDRServerObject._TimeoutCount = 0;
                        this.responseLen = cTransResponse.Length - 1;

                        FDRLogger.LogEvent("response length: " + this.responseLen);

                        if (this.responseLen > 0 && setTransactionMsgResponse('R'))
                        {
                            return true;
                        }
                        
                        this.strResponse = CreateResponseFormat(Constant.RESULT_INVALID_RESPONSE_DATA, false);
                    }
                }
                else
                {
                    // invalid data
                    this.strResponse = CreateResponseFormat(Constant.RESULT_INVALID_INPUT_DATA, false);
                }
            }
            catch (Exception exc)
            {
                string error = "FDRServerObject.SendReceiveTransaction -> " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }

            return false;
        }

        private long GetTransID(long transID)
        {
            FDRLogger.LogEvent("FDRServerObject.GetTransID(): transID = " + transID.ToString());
            //bit #11
            long returnTransID = transID;

            try
            {
                string strTraceNum = transID.ToString();

                if (strTraceNum == "0") // 
                    strTraceNum = transID.ToString();

                if ((strTraceNum.Length) < 6)
                    strTraceNum = strTraceNum.PadLeft(6, '0');
                else
                    if ((transID.ToString().Length) > 6)
                        strTraceNum = strTraceNum.Substring(transID.ToString().Length - 6, 6);

                returnTransID = long.Parse(strTraceNum);

                FDRLogger.LogEvent("FDRServerObject.GetTransID(): returnTransID = " + returnTransID.ToString());
            }
            catch
            {
                FDRLogger.LogEvent("FDRServerObject.GetTransID(): ERROR! returnTransID = " + returnTransID.ToString());
                returnTransID = transID;
            }

            return returnTransID;
        }

        private void CreateRequestFormat(string msgType)
        {
            try
            {
                Monitor.Enter(reqLock);

                InitalizeBitPattern(msgType);
                FDRLogger.LogEvent("******************************************************************************************************");
                FDRLogger.LogEvent("TransID: " + m_inputInfo.TransID + ";  MsgType:" + msgType + "; ProcessCode:" + ProcessingCode);
                SetBitMap();
                //FDRLogger.LogBitMap(requestLen,cTransRequest);			//PCI compliance 
            }
            catch (Exception ex)
            {
                FDRLogger.LogError("CreateRequestFormat --> " + msgType + " --> " + ex.Message);
            }
            finally
            {
                Monitor.Exit(reqLock);
            }
        }

        private string CreateResponseFormat(int iResultCode, bool fromProcessor)
        {
            string strReturn = "";
            string strAVSResponseCode = "";
            string strAVSResponseMsg = "";
            string strCVV2ResponseCode = "";
            string strCVV2ResponseMsg = "";

            if (!fromProcessor)
            {
                switch (iResultCode)
                {
                    case Constant.RESULT_INVALID_INPUT_DATA:
                        strReturn = "FDR_AuthorizationCode=";
                        strReturn += "&FDR_ResponseCode=" + Constant.RESULT_INVALID_INPUT_DATA;
                        strReturn += "&FDR_ResponseMessage=" + Constant.RESULTMSG_INVALID_INPUT_DATA;
                        break;

                    case Constant.RESULT_INVALID_RESPONSE_DATA:
                        strReturn = "FDR_AuthorizationCode=";
                        strReturn += "&FDR_ResponseCode=" + Constant.RESULT_INVALID_RESPONSE_DATA;
                        strReturn += "&FDR_ResponseMessage=" + Constant.RESULTMSG_INVALID_RESPONSE_DATA;
                        break;

                    case Constant.RESULT_TIMEOUT:
                        strReturn = "FDR_AuthorizationCode=";
                        strReturn += "&FDR_ResponseCode=" + Constant.RESULT_TIMEOUT;
                        strReturn += "&FDR_ResponseMessage=" + Constant.RESULTMSG_TIMEOUT;
                        break;

                    case Constant.RESULT_SYSTEM_ERROR:
                        strReturn = "FDR_AuthorizationCode=";
                        strReturn += "&FDR_ResponseCode=" + Constant.RESULT_SYSTEM_ERROR;
                        strReturn += "&FDR_ResponseMessage=" + Constant.RESULTMSG_SYSTEM_ERROR;
                        break;
                }
            }
            else
            {
                switch (iResultCode)
                {
                    case Constant.RESULT_SUCCESS:
                        if (m_Var_AdditionalResponseData.Name != "" && m_Var_AdditionalResponseData.Name.Length > 2)
                        {
                            strAVSResponseCode = m_Var_AdditionalResponseData.Name.Substring(2, 1);
                            strAVSResponseMsg = Util.GetConfigValue(filePath, "AVS_" + strAVSResponseCode);
                        }
                        if (m_Var_AdditionalResponseData.Name != "" && m_Var_AdditionalResponseData.Name.Length > 6)
                        {
                            strCVV2ResponseCode = m_Var_AdditionalResponseData.Name.Substring(6, 1);
                            strCVV2ResponseMsg = Util.GetConfigValue(filePath, "CVV_" + strCVV2ResponseCode);
                        }
                        strReturn = "FDR_AuthorizationCode=" + m_AuthorizationIdentificationResponse;
                        strReturn += "&FDR_ResponseCode=" + m_ResponseCode;
                        strReturn += "&FDR_ResponseMessage=" + Util.GetConfigValue(filePath, m_ResponseCode);

                        int size;
                        int.TryParse(m_Var_AdditionalPrivateData.Size, out size);

                        if (size > 0)
                        {
                            if (size == 14)    //issuer phone number
                                strReturn += " (" + m_Var_AdditionalPrivateData.Name.ToString() + ")";
                        }

                        strReturn += "&FDR_AVSResponseCode=" + strAVSResponseCode;
                        strReturn += "&FDR_AVSResponseMsg=" + strAVSResponseMsg;
                        strReturn += "&FDR_CVV2ResponseCode=" + strCVV2ResponseCode;
                        strReturn += "&FDR_CVV2ResponseMsg=" + strCVV2ResponseMsg;

                        int.TryParse(m_Var_CustomPaymentService.Size, out size);

                        if (size > 0)
                        {
                            strReturn += "&FDR_AuthCharID=" + m_Var_CustomPaymentService.Name.Substring(0, 1).ToString();
                            strReturn += "&FDR_ResponseTransID=";
                            if (size > 15) //position 2-16
                                strReturn += m_Var_CustomPaymentService.Name.Substring(1, 15).ToString();

                            strReturn += "&FDR_ValidationCode=";
                            if (size > 18) //position 17-20
                                strReturn += m_Var_CustomPaymentService.Name.Substring(16, 4).ToString();

                            strReturn += "&FDR_MarketSpecData=";
                            if (size > 20) //position 21
                                strReturn += m_Var_CustomPaymentService.Name.Substring(20, 1).ToString();

                            strReturn += "&CardLevelResults=";
                            if (size >= 25) //position 24-25
                                strReturn += m_Var_CustomPaymentService.Name.Substring(23, 2).ToString();
                        }
                        else
                        {
                            strReturn += "&FDR_AuthCharID=&FDR_ResponseTransID=&FDR_ValidationCode=&FDR_MarketSpecData=&CardLevelResults=";
                        }

                       break;

                    default:
                        strReturn = "ResultID=" + Constant.RESULT_PROVIDER_DENIAL;
                        strReturn = "&FDR_AuthorizationCode=";
                        strReturn += "&FDR_ResponseCode=" + m_ResponseCode;
                        strReturn += "&FDR_ResponseMessage=" + Util.GetConfigValue(filePath, m_ResponseCode);
                        break;
                }
            }
            return strReturn;
        }

        private void Init()
        {
            strResponse = "";
            bResponse = false;
            InitializeDataElements();
            bValidData = true;
        }

        public int ResponsePointer
        {
            get { return this.ResponseBytePointer; }
        }

        private void InitializeInput(TransTypeID itransType)
        {
            string strOrigData = "";
            string strTraceNum = "";
            string strOldTraceNum = "";
            double dAmount = 0;

            try
            {
                long transId = m_inputInfo.TransID;

                //bit #2
                if (m_inputInfo.CardNumber != "") PrimaryAccountNumStrVal = m_inputInfo.CardNumber;

                //bit #4
                if (itransType == TransTypeID.CCVoid)
                {
                    strOldTraceNum = m_inputInfo.OriginalTransID.ToString();

                    //dAmount = doublm_inputInfo.OriginalTransID.e.Parse(m_inputInfo.OriginalAmount.ToString()) * 100;
                    dAmount = double.Parse(m_inputInfo.Amount.ToString()) * 100;
                }
                else
                {
                    dAmount = double.Parse(m_inputInfo.Amount.ToString()) * 100;
                }
                TransactionAmt = dAmount.ToString().PadLeft(12, '0');

                //bit #11
                //the whole purpose of mod-ing is so that we don't get a trace
                //number of 0, otherwise the transaction will fail on omaha.
                //if the transid is greater than 0 and the mod results equals
                //0 then we'll just assign the transid with the 6 most significant
                //digits because the trace number cannot be greater than 6 digits
                if (transId > 0 && transId % 1000000 == 0)
                    transId = long.Parse(transId.ToString().Substring(0, 6));

                strTraceNum = transId.ToString();

                //an auth reversal on a transaction decline will cause the trans id to be 0
                //since we can't send a trace number of 0, we'll need to generate a trace
                //number from datetime.now
                if (strTraceNum == "0")
                {
                    strTraceNum = DateTime.Now.ToString("yy").Substring(1, 1) + String.Format("{0,3:000}", DateTime.Now.DayOfYear) + DateTime.Now.ToString("ss");

                    //this is scary, but I can't remove it because it will break the auth reversal
                    m_inputInfo.TransID = long.Parse(strTraceNum);
                }                    

                if ((strTraceNum.Length) < 6)
                    strTraceNum = strTraceNum.PadLeft(6, '0');
                else if (strTraceNum.Length > 6)
                    strTraceNum = strTraceNum.Substring(strTraceNum.Length - 6, 6);

                SystemsTraceAuditNum = strTraceNum;

                //bit #14
                //if (m_inputInfo.CardExpDateMMYY != "") ExpirationDate = m_inputInfo.CardExpDateMMYY;
                if (m_inputInfo.CardExpDateMMYY != "") ExpirationDate = m_inputInfo.CardExpDateMMYY.Substring(2, 2) + m_inputInfo.CardExpDateMMYY.Substring(0, 2);
                //bit #18 
                MerchantType = m_inputInfo.Merchant.SicCode;
                //bit #19 
                AcquiringICCode = m_inputInfo.Currency.PadLeft(4, '0'); // "840";
                //bit #22  -POSEntryMode				 
                if (m_inputInfo.TrackData1 != "")
                    POSEntryMode = FDRConstant.POS_EntryMode_Track1;
                else if (m_inputInfo.TrackData2 != "")
                    POSEntryMode = FDRConstant.POS_EntryMode_Track2;
                else
                    POSEntryMode = FDRConstant.POS_EntryMode_Manual;
                //bit #25

                if (string.IsNullOrEmpty(m_inputInfo.Merchant.Classification) || m_inputInfo.EntryMode == Constants.ENTRYMODE_SWIPE)
                    POSConditionCode = "00";
                else
                    POSConditionCode = m_inputInfo.Merchant.Classification;
                    

                if (POSConditionCode == "59" || POSConditionCode == "08")  // set field 60 for moto/ecommerce
                {
                    UnknownBit060StrVal = "00              06";
                }

                //if (m_inputInfo.EntryMode == Constants.ENTRYMODE_SWIPE)
                //    POSConditionCode = "00";
                //else
                //    POSConditionCode = "08";

                

                //bit #35
                if (m_inputInfo.TrackData2 != "") Track2DataStrVal = m_inputInfo.TrackData2;
                //bit #37	- Format YDOYssTraceAuditNum - where, DOY is day of the year			 
                RetrievalRefNum = DateTime.Now.ToString("yy").Substring(1, 1) + String.Format("{0,3:000}", DateTime.Now.DayOfYear)
                    + DateTime.Now.ToString("ss") + strTraceNum;
                RetrievalRefNum = RetrievalRefNum.PadLeft(12, '0');
                //bit #42
                CardAcceptorIDCode = m_inputInfo.Merchant.AuthPlatformMid.PadRight(16, ' ');
                //bit #45
                if (m_inputInfo.TrackData1 != "") Track1DataStrVal = m_inputInfo.TrackData1;

                switch (itransType)
                {
                    //Credit Authorization/Charge

                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:

                        if (itransType == TransTypeID.CCCharge)
                            ProcessingCode = FDRConstant.PROCESS_CODE_AUTHTICKET;
                        else
                            ProcessingCode = FDRConstant.PROCESS_CODE_AUTH;

                        MessageType = FDRConstant.MESSAGE_TYPE_AUTH_REQUEST;



                        //AVSCheckAuthDataStrVal =  m_FDRutil.GetAVSCheckAuthData(m_inputInfo.BillingAddress, m_inputInfo.BillingZip);                        
                        //AVSCheckAuthData = DataElement.CheckAVSAuthData(m_inputInfo.BillingAddress, m_inputInfo.BillingZip);
                        this.SetAVSCheckAuthData(m_inputInfo.BillingAddress, m_inputInfo.BillingZip);
                        IssuerTraceDataStrVal = m_FDRutil.GetCVV2Data(m_inputInfo.CardCVV2);

                        //if (m_inputInfo.RecurringPaymentID > 0)
                        //    CustomPaymentServiceStrVal = "R"; 

                        if(m_inputInfo.CardType == CardType.CT_306_VISA_04_16)
                            CustomPaymentServiceStrVal = "Y";

                        break;

                    //Credit Void
                    case TransTypeID.CCVoid:

                        MessageType = FDRConstant.MESSAGE_TYPE_REVERSAL_ADVICE_REQUEST;
                        ProcessingCode = FDRConstant.PROCESS_CODE_VOID;

                        //bit #39
                        //ResponseCode = "00"; // bit #39, Response code is required to set to "00" for 0400 request

                        //strOrigData = FDRConstant.MESSAGE_TYPE_FINANCIAL_TRANSACTION_REQUEST + strOldTraceNum + m_TransmissionDateNTime;    
                    
                        //bit #38
                        AuthCode = m_inputInfo.AuthCode;                        

                        ////strOrigData = FDRConstant.MESSAGE_TYPE_FINANCIAL_TRANSACTION_REQUEST + strOldTraceNum + m_TransmissionDateNTime;
                        strOrigData = FDRConstant.MESSAGE_TYPE_AUTH_REQUEST + strOldTraceNum + m_TransmissionDateNTime;

                        //bit #90
                        OriginalDataElement = strOrigData.PadRight(42, '0');

                        break;


                    //NetworkManagement
                    case TransTypeID.CCCommTest:

                        MessageType = FDRConstant.MESSAGE_TYPE_NETWORK_MANAGEMENT_REQUEST;
                        ProcessingCode = FDRConstant.PROCESS_CODE_NETWORKMANAGEMENT;
                        NetworkManagementInfoCode = FDRConstant.NETWORK_MANAGEMENT_INFORMATION_CODE;

                        break;

                }
            }
            catch (Exception ex)
            {
                FDRLogger.LogError("InitializeInput --> " + itransType + " --> " + ex.Message);
                FDRServerObject.bValidData = false;
            }
        }

        private void InitalizeBitPattern(string sMsgType)
        {
            try
            {
                for (int i = 0; i < FDRConstant.MAX_SIZE; i++)
                {
                    cTransRequest[i] = 0x00;
                }
                int iLength = 0;

                //2 bytes for Message Length
                cTransRequest[iLength++] = 0x00;
                cTransRequest[iLength++] = 0x00;

                //4 bytes for Message Type
                byte[] msgType = m_FDRutil.String2ByteArray(sMsgType);
                //convert to EBCDIC code
                byte[] ibmBytes = m_FDRutil.ConvertToIBMbyte(msgType);
                for (int i = 0; i < ibmBytes.Length; i++)
                    cTransRequest[iLength++] = ibmBytes[i];

                cTransRequest[iLength++] = 0x02; //to indicate text format code
                cTransRequest[iLength++] = 0x00;
                cTransRequest[iLength++] = 0x00;
                cTransRequest[iLength++] = 0x00;

                //Assume, we always set data in 16 bytes
                cTransRequest[iLength++] = 0x80;		//1000 0000  Set Secondary BitMap			
                //Other 15 bytes for message bitmap are already initalized to 0x00, see above
            }
            catch (Exception ex)
            {
                FDRLogger.LogError("InitalizeBitPattern --> " + sMsgType + " --> " + ex.Message);
            }
        }

        private bool IsPrimaryAccountNumNull()
        {
            if (PrimaryAccountNum.Name.Length > 0 || Track1Data.Name.Length > 0 || Track2Data.Name.Length > 0)
                return false;
            else
                return true;
        }

        private bool MandatoryFieldCheck(TransTypeID iTransType)
        {
            bValidData = true;

            if (TransmissionDateNTime.Length == 0 || SystemsTraceAuditNum.Length == 0 || CardAcceptorIDCode.Length == 0)
            {
                FDRLogger.LogEvent(FDRConstant.logerrMandatory);
                FDRLogger.LogBlankMandatoryField(TransmissionDateNTime, BitNum.TransmissionDateNTime);
                FDRLogger.LogBlankMandatoryField(SystemsTraceAuditNum, BitNum.SystemsTraceAuditNum);
                FDRLogger.LogBlankMandatoryField(CardAcceptorIDCode, BitNum.CardAcceptorIDCode);
                bValidData = false;
            }
            else
            {
                switch (iTransType)
                {
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:

                        if (IsPrimaryAccountNumNull() || ProcessingCode.Length == 0 || TransactionAmt.Length == 0 || MerchantType.Length == 0 || RetrievalRefNum.Length == 0)
                        {
                            FDRLogger.LogEvent(FDRConstant.logerrMandatory);
                            FDRLogger.LogBlankMandatoryField(PrimaryAccountNum.Name, BitNum.PrimaryAccountNum);
                            FDRLogger.LogBlankMandatoryField(ProcessingCode, BitNum.ProcessingCode);
                            FDRLogger.LogBlankMandatoryField(TransactionAmt, BitNum.TransactionAmt);
                            FDRLogger.LogBlankMandatoryField(MerchantType, BitNum.MerchantType);
                            FDRLogger.LogBlankMandatoryField(RetrievalRefNum, BitNum.RetrievalRefNum);
                            bValidData = false;
                        }

                        break;

                    case TransTypeID.CCCommTest:

                        if (NetworkManagementInfoCode.Length == 0)
                        {
                            FDRLogger.LogEvent(FDRConstant.logerrMandatory);
                            FDRLogger.LogBlankMandatoryField(NetworkManagementInfoCode, BitNum.NetworkManagementInfoCode);
                            bValidData = false;
                        }

                        break;
                }
            }

            return bValidData;
        }

        private void SetBit(int index, string strdata, byte setbit, BitNum bitnum)
        {
            if (strdata.Length > 0)
            {
                cTransRequest[index] |= setbit;

                byte[] request = null;
                byte[] converteddata = null;
                bool flag = ConvertMap[bitnum];

                if (flag)
                {
                    request = m_FDRutil.String2ByteArray(strdata);
                    converteddata = m_FDRutil.ConvertToIBMbyte(request);
                }
                else
                {
                    request = m_FDRutil.GetPackedByte(strdata);
                    converteddata = request;
                }

                requestMap[bitnum] = converteddata;

                FDRLogger.LogInputDataElements(bitnum, strdata);
            }
        }

        private void SetBit(int index, VarDataElement strdata, byte setbit, BitNum bitnum)
        {
            if (strdata.Name.Length > 0)
            {
                cTransRequest[index] |= setbit;

                int countLength = strdata.Name.Length;
                byte[] converteddata = null;
                byte[] request = null;
                bool flag = ConvertMap[bitnum];

                if (flag)
                {
                    request = m_FDRutil.String2ByteArray(strdata.Name);
                    converteddata = m_FDRutil.ConvertToIBMbyte(request);
                }
                else
                {
                    if ((int)bitnum == (int)BitNum.Track2Data) //track2data                    
                        request = m_FDRutil.GetPackedByteForEqual(strdata.Name);
                    else
                        request = m_FDRutil.GetPackedByte(strdata.Name);

                    converteddata = request;
                }

                byte[] dataPlus = new byte[converteddata.Length + 1];
                dataPlus[0] = (byte)countLength;

                for (int i = 1; i < dataPlus.Length; i++)
                {
                    dataPlus[i] = converteddata[i - 1];
                }

                requestMap[bitnum] = dataPlus;

                FDRLogger.LogInputDataElements(bitnum, strdata.Name, strdata.Size);
            }
        }

        private void SetBitMap()
        {
            try
            {
                //	Monitor.Enter(reqLock);					 
                FDRLogger.LogEvent(Convert.ToString((int)BitNum.SecondaryBitMap) + ", " + DataElementsName[(int)BitNum.SecondaryBitMap] + " is set");
                //********************Index 10 [bit 1 - 8] ************************		
                SetBit(FDRConstant.MsgByte1, PrimaryAccountNum, 0x40, BitNum.PrimaryAccountNum);		//bit #2 0100 0000                
                SetBit(FDRConstant.MsgByte1, ProcessingCode, 0x20, BitNum.ProcessingCode);			//bit #3 0010 0000
                SetBit(FDRConstant.MsgByte1, TransactionAmt, 0x10, BitNum.TransactionAmt);			//bit #4 0001 0000
                SetBit(FDRConstant.MsgByte1, TransmissionDateNTime, 0x02, BitNum.TransmissionDateNTime);	//bit #7 0000 0010

                //********************Index 11 [bit 9 - 16] ************************
                SetBit(FDRConstant.MsgByte2, SystemsTraceAuditNum, 0x20, BitNum.SystemsTraceAuditNum);	//bit #11 0010 0000	 			 
                SetBit(FDRConstant.MsgByte2, ExpirationDate, 0x04, BitNum.ExpirationDate);			//bit #14 0000 0100 

                //********************Index 12 [bit 17 - 24] ************************
                SetBit(FDRConstant.MsgByte3, MerchantType, 0x40, BitNum.MerchantType);			//bit #18 0100 0000	
                SetBit(FDRConstant.MsgByte3, AcquiringICCode, 0x20, BitNum.AcquiringICCode);			//bit #19 0010 0000
                SetBit(FDRConstant.MsgByte3, POSEntryMode, 0x04, BitNum.POSEntryMode);			//bit #22 0000 0100
                //SetBit(FDRConstant.MsgByte3,  CardSeqNum,			0x02,  BitNum.CardSeqNum);				//bit #23 0000 0010

                //********************Index 13 [bit 25 - 32] ************************
                SetBit(FDRConstant.MsgByte4, POSConditionCode, 0x80, BitNum.POSConditionCode);		//bit #25 0001 0000			

                //********************Index 14 [bit 33 - 40] ************************
                SetBit(FDRConstant.MsgByte5, Track2Data, 0x20, BitNum.Track2Data);				//bit #35 0010 0000	
                SetBit(FDRConstant.MsgByte5, RetrievalRefNum, 0x08, BitNum.RetrievalRefNum);			//bit #37 0000 1000
                SetBit(FDRConstant.MsgByte5, AuthCode, 0x04, BitNum.AuthCode);				//bit #38 0000 0100
                SetBit(FDRConstant.MsgByte5, ResponseCode, 0x02, BitNum.ResponseCode);			//bit #39 0000 0010 

                //********************Index 15 [bit 41 - 48] ************************
                SetBit(FDRConstant.MsgByte6, CardAcceptorTerminalID, 0x80, BitNum.CardAcceptorTerminalID);	//bit #41 1000 0000	
                SetBit(FDRConstant.MsgByte6, CardAcceptorIDCode, 0x40, BitNum.CardAcceptorIDCode);		//bit #42 0100 0000
                SetBit(FDRConstant.MsgByte6, CardAcceptorNameNLoc, 0x20, BitNum.CardAcceptorNameNLoc);	//bit #43 0010 0000
                SetBit(FDRConstant.MsgByte6, Track1Data, 0x08, BitNum.Track1Data);				//bit #45 0000 1000			 

                //********************Index 16 [bit 49 - 56] ************************//	 	 
                //None	

                //********************Index 17 [bit 57 - 64] ************************
                //57
                //58
                //59
                //60
                SetBit(FDRConstant.MsgByte8, UnknownBit060, 0x10, BitNum.UnknownBit60);                
                //61
                SetBit(FDRConstant.MsgByte8, CustomPaymentService, 0x04, BitNum.CustomPaymentService);			//bit #62 0000 1000
                //63
                //64

                //********************Index 18 [bit 65 - 72] ************************
                SetBit(FDRConstant.MsgByte9, NetworkManagementInfoCode, 0x04, BitNum.NetworkManagementInfoCode);	//bit #70 0000 0100

                //********************Index 19 [bit 73 - 80] ************************
                //None

                //********************Index 20 [bit 81 - 88] ************************
                //None

                //********************Index 21 [bit 89 - 96] ************************
                SetBit(FDRConstant.MsgByte12, OriginalDataElement, 0x40, BitNum.OriginalDataElement);		//bit #90 0100 0000

                //********************Index 22 [bit 97 - 104] ************************
                //None

                //********************Index 23 [bit 105 - 112] ************************
                SetBit(FDRConstant.MsgByte14, LoyaltyData, 0x40, BitNum.LoyaltyData);				//bit #106 0100 0000
                SetBit(FDRConstant.MsgByte14, AdditionalLoyaltyData1, 0x20, BitNum.AdditionalLoyaltyData1);	//bit #107 0010 0000
                SetBit(FDRConstant.MsgByte14, AdditionalLoyaltyData2, 0x10, BitNum.AdditionalLoyaltyData2);	//bit #108 0001 0000
                SetBit(FDRConstant.MsgByte14, AdditionalLoyaltyData3, 0x08, BitNum.AdditionalLoyaltyData3);	//bit #109 0000 1000

                //********************Index 24 [bit 113 - 120] ************************
                //None

                //********************Index 25 [bit 121 - 128] ************************
                SetBit(FDRConstant.MsgByte16, AVSCheckAuthData, 0x20, BitNum.AVSCheckAuthData);		//bit #123 0010 0000
                SetBit(FDRConstant.MsgByte16, SupportingInformation, 0x08, BitNum.SupportingInformation);	//bit #125 0010 0000
                SetBit(FDRConstant.MsgByte16, IssuerTraceData, 0x04, BitNum.IssuerTraceData);			//bit #126 0000 0100
                SetBit(FDRConstant.MsgByte16, AcquirerTraceData, 0x02, BitNum.AcquirerTraceData);		//bit #127 0000 0010	

                int TransDataLength = 0;



                for (int i = 1; i < 129; i++)
                {
                    BitNum Current = (BitNum)i;

                    if (requestMap.ContainsKey(Current))
                    {
                        TransDataLength += requestMap[Current].Length;
                    }
                }

                byte[] transData = new byte[TransDataLength];
                int addIndex = 0;
                for (int i = 1; i < 129; i++)
                {
                    BitNum Current = (BitNum)i;

                    if (requestMap.ContainsKey(Current))
                    {
                        byte[] pointedByte = requestMap[Current];
                        int byteSize = pointedByte.Length;

                        for (int j = 0; j < byteSize; j++)
                        {
                            transData[addIndex + j] = pointedByte[j];
                        }

                        addIndex += byteSize;
                    }
                }

                for (int i = 0; i < transData.Length; i++)
                    cTransRequest[FDRConstant.MsgByteData + i] = transData[i];

                SetTransactionLength();

                cTransRequest[0] = (byte)(requestLen / 256);
                cTransRequest[1] = (byte)(requestLen % 256);
                //requestLen += FDRConstant.MessageLen + 1;	


                //byte[] m = null;
                //byte[] n = null;   

                //cTransRequest
            }
            catch (Exception ex)
            {
                FDRLogger.LogEvent("SetbitMap string--> " + ex.Message);
            }
            finally
            {
                //Monitor.Exit(reqLock);
            }
        }

        private void setFieldResponse(int index, ref string strdata, DESize length, byte checkbit, BitNum bitnum)
        {
            try
            {
                if ((cTransResponse[index] & checkbit) == checkbit)
                {
                    int iLength = (int)length;
                    bool flag = ConvertMap[bitnum];
                    byte[] data = null;

                    if (!flag) //unpacked
                    {
                        int lenOfPackedData = iLength / 2;
                        data = new byte[lenOfPackedData];
                        for (int i = 0; i < lenOfPackedData; i++)
                        {
                            data[i] = cTransResponse[ResponseBytePointer + i];
                        }
                        strdata = m_FDRutil.unPackedByte(data);
                        ResponseBytePointer += lenOfPackedData;
                    }
                    else //convert from EBCDIC code to ASCII code 
                    {
                        byte[] msBytes = null;
                        data = new byte[iLength];
                        for (int i = 0; i < iLength; i++)
                        {
                            data[i] = cTransResponse[ResponseBytePointer + i];
                        }
                        msBytes = m_FDRutil.ConvertToMSByte(data);
                        strdata = m_FDRutil.ByteArray2String(iLength, msBytes);
                        ResponseBytePointer += iLength;
                    }

                    if (bitnum == BitNum.ResponseCode)
                        FDRLogger.LogInputDataElements(bitnum, (strdata + ": " + Util.GetConfigValue(filePath, m_ResponseCode)));
                    else
                        FDRLogger.LogInputDataElements(bitnum, strdata);
                }
            }
            catch (Exception ex)
            {
                FDRLogger.LogEvent("setFieldResponse string--> " + bitnum + "-->" + ex.Message);
            }
        }

        private void setFieldResponse(int index, ref VarDataElement strdata, byte checkbit, BitNum bitnum, Format VarLen)
        {
            try
            {
                if ((cTransResponse[index] & checkbit) == checkbit)
                {
                    byte[] data = null;
                    bool flag = ConvertMap[bitnum];
                    if (!flag) //unpacked
                    {
                        int lenOfPackedData = 0;

                        if (cTransResponse[ResponseBytePointer] % 2 == 1)
                            lenOfPackedData = cTransResponse[ResponseBytePointer] / 2 + 1;
                        else
                            lenOfPackedData = cTransResponse[ResponseBytePointer] / 2;

                        data = new byte[lenOfPackedData];
                        for (int i = 0; i < lenOfPackedData; i++)
                        {
                            data[i] = cTransResponse[ResponseBytePointer + 1 + i];
                        }
                        strdata.Name = m_FDRutil.unPackedByte(data);
                        strdata.Size = strdata.Name.Length.ToString();
                        ResponseBytePointer += lenOfPackedData + 1;
                    }
                    else //convert from EBCDIC code to ASCII code 
                    {
                        int lengthOfData = cTransResponse[ResponseBytePointer];

                        data = new byte[lengthOfData];
                        for (int i = 0; i < lengthOfData; i++)
                        {
                            data[i] = cTransResponse[ResponseBytePointer + 1 + i];
                        }
                        byte[] msBytes = null;
                        msBytes = m_FDRutil.ConvertToMSByte(data);
                        strdata.Name = m_FDRutil.ByteArray2String(lengthOfData, msBytes);
                        strdata.Size = strdata.Name.Length.ToString();
                        ResponseBytePointer += lengthOfData + 1;
                    }
                    FDRLogger.LogInputDataElements(bitnum, strdata.Name, strdata.Size);
                }
            }
            catch (Exception ex)
            {
                FDRLogger.LogEvent("setFieldResponse VarDataElement--> " + bitnum + ex.Message);
            }
        }

        private void setFieldResponseErr(int index, byte checkbit, BitNum bitnum)
        {
            try
            {
                if ((cTransResponse[index] & checkbit) == checkbit)
                {
                    FDRLogger.LogEvent("Error: bit " + Convert.ToString(bitnum) + "is toggled on ???");
                }
            }
            catch (Exception ex)
            {
                FDRLogger.LogEvent("setFieldResponseErr --> " + ex.Message);
            }
        }

        internal string ResponseSystemTraceAudit
        {
            get { return m_SystemsTraceAuditNum; }
        }

        internal bool setTransactionMsgResponse(char type)
        {
            try
            {
                Monitor.Enter(reqLock);

                FDRLogger.LogEvent("************************************************************************");
                if (!type.Equals('D'))
                    FDRLogger.LogEvent("TransID: " + m_inputInfo.TransID + ", Data Received at:" + DateTime.Now.ToString() + responseLen.ToString() + " bytes - type: " + type);
                else
                    FDRLogger.LogEvent("TransID: " + type.ToString() + ", Data Received at:" + DateTime.Now.ToString() + responseLen.ToString() + " bytes");

                bResponse = true;
                bool bUsingSecondaryBitMap = false;

                ResponseBytePointer = 18;	//	the first data char indicates only first 8 bytes are set (10+8)				 	

                InitializeDataElements();

                //Check for Secondary Bit Map	//bit #1 1000 0000	
                byte checkbit = 0x80;

                if ((cTransResponse[FDRConstant.MsgByte1] & checkbit) == checkbit)
                {
                    bUsingSecondaryBitMap = true;
                    //Secondary Bitmap is true. So, we have all 16 bytes set	
                    ResponseBytePointer += 8;	//	shift to the first char... 
                }

                //********************Index 10 [bit 1 - 8] ************************
                //bit #2 0100 0000 
                setFieldResponse(FDRConstant.MsgByte1, ref m_Var_PrimaryAccountNum, 0x40, BitNum.PrimaryAccountNum, Format.LLVAR);
                //bit #3 0010 0000
                setFieldResponse(FDRConstant.MsgByte1, ref m_ProcessingCode, DESize.ProcessingCode, 0x20, BitNum.ProcessingCode);
                //bit #4 0001 0000
                setFieldResponse(FDRConstant.MsgByte1, ref m_TransactionAmt, DESize.Amount, 0x10, BitNum.TransactionAmt);
                //bit #5 0000 1000		 		 			
                setFieldResponseErr(FDRConstant.MsgByte1, 0x08, BitNum.UnknownBit5);
                //bit #6 0000 0100		 	
                setFieldResponseErr(FDRConstant.MsgByte1, 0x04, BitNum.UnknownBit6);
                //bit #7 0000 0010
                setFieldResponse(FDRConstant.MsgByte1, ref m_TransmissionDateNTime, DESize.TransmissionDateNTime, 0x02, BitNum.TransmissionDateNTime);
                //bit #8 0000 0001		 		
                setFieldResponseErr(FDRConstant.MsgByte1, 0x01, BitNum.UnknownBit8);

                //********************Index 11 [bit 9 - 16] ************************
                //bit #9 1000 0000		 
                setFieldResponseErr(FDRConstant.MsgByte2, 0x80, BitNum.UnknownBit9);
                //bit #10 0100 0000		 
                setFieldResponseErr(FDRConstant.MsgByte2, 0x40, BitNum.UnknownBit10);
                //bit #11 0010 0000	
                setFieldResponse(FDRConstant.MsgByte2, ref m_SystemsTraceAuditNum, DESize.SystemsTraceAuditNum, 0x20, BitNum.SystemsTraceAuditNum);

                //bit #12 0001 0000
                setFieldResponseErr(FDRConstant.MsgByte2, 0x10, BitNum.UnknownBit12);
                //bit #13 0000 1000
                setFieldResponseErr(FDRConstant.MsgByte2, 0x08, BitNum.UnknownBit13);
                //bit #14 0000 0100
                setFieldResponse(FDRConstant.MsgByte2, ref m_ExpirationDate, DESize.ExpirationDate, 0x04, BitNum.ExpirationDate);
                //bit #15 0000 0010
                //setFieldResponseErr(FDRConstant.MsgByte2, 0x02, BitNum.UnknownBit15);
                setFieldResponse(FDRConstant.MsgByte2, ref m_SettlementDate, DESize.SettlementDate, 0x02, BitNum.SettlementDate);
                //bit #16 0000 0001		 
                setFieldResponseErr(FDRConstant.MsgByte2, 0x01, BitNum.UnknownBit16);

                //********************Index 12 [bit 17 - 24] ************************
                //bit #17 1000 0000		 
                setFieldResponseErr(FDRConstant.MsgByte3, 0x80, BitNum.UnknownBit17);
                //bit #18 0100 0000	
                setFieldResponse(FDRConstant.MsgByte3, ref m_MerchantType, DESize.MerchantType, 0x40, BitNum.MerchantType);
                //bit #19 0010 0000
                setFieldResponse(FDRConstant.MsgByte3, ref m_AcquiringICCode, DESize.AcquiringICCode, 0x20, BitNum.AcquiringICCode);
                //bit #20 0001 0000		  
                setFieldResponseErr(FDRConstant.MsgByte3, 0x10, BitNum.UnknownBit20);
                //bit #21 0000 1000		 
                setFieldResponseErr(FDRConstant.MsgByte3, 0x08, BitNum.UnknownBit21);
                //bit #22 0000 0100
                setFieldResponse(FDRConstant.MsgByte3, ref m_POSEntryMode, DESize.POSEntryMode, 0x04, BitNum.POSEntryMode);
                //bit #23 0000 0010
                setFieldResponseErr(FDRConstant.MsgByte3, 0x02, BitNum.UnknownBit23);
                //setFieldResponse(FDRConstant.MsgByte3, ref m_CardSeqNum, DESize.CardSeqNum, 0x02, BitNum.CardSeqNum);
                //bit #24 0000 0001		  
                setFieldResponseErr(FDRConstant.MsgByte3, 0x01, BitNum.UnknownBit24);
               
                //********************Index 13 [bit 25 - 32] ************************
                //bit #25 1000 0000		 
                setFieldResponse(FDRConstant.MsgByte4, ref m_POSConditionCode, DESize.POSConditionCode, 0x80, BitNum.POSConditionCode);
                //bit #26 0100 0000		 
                setFieldResponseErr(FDRConstant.MsgByte4, 0x40, BitNum.UnknownBit26);
                //bit #27 0010 0000		 
                setFieldResponseErr(FDRConstant.MsgByte4, 0x20, BitNum.UnknownBit27);
                //bit #28 0001 0000	
                setFieldResponseErr(FDRConstant.MsgByte4, 0x10, BitNum.UnknownBit28);
                //bit #29 0000 1000		 
                setFieldResponseErr(FDRConstant.MsgByte4, 0x08, BitNum.UnknownBit29);
                //bit #30 0000 0100		 
                setFieldResponseErr(FDRConstant.MsgByte4, 0x04, BitNum.UnknownBit30);
                //bit #31 0000 0010		 
                setFieldResponseErr(FDRConstant.MsgByte4, 0x02, BitNum.UnknownBit31);
                //bit #32 0000 0001
                setFieldResponseErr(FDRConstant.MsgByte4, 0x01, BitNum.UnknownBit32);

                //********************Index 14 [bit 33 - 40] ************************
                //bit #33 1000 0000		 
                setFieldResponseErr(FDRConstant.MsgByte5, 0x80, BitNum.UnknownBit33);
                //bit #34 0100 0000		 
                setFieldResponseErr(FDRConstant.MsgByte5, 0x40, BitNum.UnknownBit34);
                //bit #35 0010 0000
                setFieldResponse(FDRConstant.MsgByte5, ref m_Var_Track2Data, 0x20, BitNum.Track2Data, Format.LLVAR);
                //bit #36 0001 0000		 
                setFieldResponseErr(FDRConstant.MsgByte5, 0x10, BitNum.UnknownBit36);
                //bit #37 0000 1000
                setFieldResponse(FDRConstant.MsgByte5, ref m_RetrievalRefNum, DESize.RetrievalRefNum, 0x08, BitNum.RetrievalRefNum);
                //bit #38 0000 0100
                setFieldResponse(FDRConstant.MsgByte5, ref m_AuthorizationIdentificationResponse, DESize.AuthCode, 0x04, BitNum.AuthCode);
                //bit #39 0000 0010
                setFieldResponse(FDRConstant.MsgByte5, ref m_ResponseCode, DESize.ResponseCode, 0x02, BitNum.ResponseCode);
                //bit #40 0000 0001
                setFieldResponseErr(FDRConstant.MsgByte5, 0x01, BitNum.UnknownBit40);

                //********************Index 15 [bit 41 - 48] ************************
                //bit #41 1000 0000	
                setFieldResponse(FDRConstant.MsgByte6, ref m_CardAcceptorTerminalIdentification, DESize.CardAcceptorTerminalID, 0x80, BitNum.CardAcceptorTerminalID);
                //bit #42 0100 0000
                setFieldResponse(FDRConstant.MsgByte6, ref m_CardAcceptorIdentificationCode, DESize.CardAcceptorIDCode, 0x40, BitNum.CardAcceptorIDCode);
                //bit #43 0010 0000
                setFieldResponse(FDRConstant.MsgByte6, ref m_CardAcceptorNameNLoc, DESize.CardAcceptorNameNLoc, 0x20, BitNum.CardAcceptorNameNLoc);
                //bit #44 0001 0000
                setFieldResponse(FDRConstant.MsgByte6, ref m_Var_AdditionalResponseData, 0x10, BitNum.AdditionalResponseData, Format.LLVAR);
                //bit #45 0000 1000
                setFieldResponse(FDRConstant.MsgByte6, ref m_Var_Track1Data, 0x08, BitNum.Track1Data, Format.LLVAR);
                //bit #46 0000 0100		 
                setFieldResponseErr(FDRConstant.MsgByte6, 0x04, BitNum.UnknownBit46);
                //bit #47 0000 0010		 
                setFieldResponseErr(FDRConstant.MsgByte6, 0x02, BitNum.UnknownBit47);
                //bit #48 0000 0001	
                setFieldResponse(FDRConstant.MsgByte6, ref m_Var_AdditionalPrivateData, 0x01, BitNum.AdditionalPrivateData, Format.LLLVAR);

                //********************Index 16 [bit 49 - 56] ************************
                //bit #49 1000 0000
                setFieldResponseErr(FDRConstant.MsgByte7, 0x80, BitNum.UnknownBit49);
                //bit #50 0100 0000
                setFieldResponseErr(FDRConstant.MsgByte7, 0x40, BitNum.UnknownBit50);
                //bit #51 0010 0000		  
                setFieldResponseErr(FDRConstant.MsgByte7, 0x20, BitNum.UnknownBit51);
                //bit #52 0001 0000
                setFieldResponse(FDRConstant.MsgByte7, ref m_PINData, DESize.PINData, 0x10, BitNum.PINData);
                //bit #53 0000 1000		
                setFieldResponseErr(FDRConstant.MsgByte7, 0x08, BitNum.UnknownBit53);
                //setFieldResponse(FDRConstant.MsgByte7, ref m_SecurityForPIN, DESize.SecurityForPIN, 0x08, BitNum.SecurityForPIN);
                //bit #54 0000 0100
                setFieldResponse(FDRConstant.MsgByte7, ref m_Var_AdditionalAmts, 0x04, BitNum.AdditionalAmt, Format.LLLVAR);
                //bit #55 0000 0010		 
                setFieldResponseErr(FDRConstant.MsgByte7, 0x02, BitNum.UnknownBit55);
                //bit #56 0000 0001		 
                setFieldResponseErr(FDRConstant.MsgByte7, 0x01, BitNum.UnknownBit56);

                //********************Index 17 [bit 57 - 64] ************************
                //bit #57 1000 0000		 
                setFieldResponseErr(FDRConstant.MsgByte8, 0x80, BitNum.UnknownBit57);
                //bit #58 0100 0000
                setFieldResponseErr(FDRConstant.MsgByte8, 0x40, BitNum.UnknownBit58);
                //bit #59 0010 0000
                setFieldResponseErr(FDRConstant.MsgByte8, 0x20, BitNum.UnknownBit59);
                //bit #60 0001 0000
                setFieldResponse(FDRConstant.MsgByte8, ref m_Var_UnknownBit060, 0x10, BitNum.UnknownBit60, Format.LLVAR);
                //bit #61 0000 1000
                setFieldResponseErr(FDRConstant.MsgByte8, 0x08, BitNum.UnknownBit61);
                //bit #62 0000 0100		 
                setFieldResponse(FDRConstant.MsgByte8, ref m_Var_CustomPaymentService, 0x04, BitNum.CustomPaymentService, Format.LLVAR);
                //bit #63 0000 0010		 
                setFieldResponseErr(FDRConstant.MsgByte8, 0x02, BitNum.UnknownBit63);
                //bit #64 0000 0001		 
                setFieldResponseErr(FDRConstant.MsgByte8, 0x01, BitNum.UnknownBit64);

                //********************Index 18 [bit 65 - 72] ************************
                if (bUsingSecondaryBitMap)
                {
                    //bit #65 1000 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte9, 0x80, BitNum.UnknownBit65);
                    //bit #66 0100 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte9, 0x40, BitNum.UnknownBit66);
                    //bit #67 0010 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte9, 0x20, BitNum.UnknownBit67);
                    //bit #68 0001 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte9, 0x10, BitNum.UnknownBit68);
                    //bit #69 0000 1000		  
                    setFieldResponseErr(FDRConstant.MsgByte9, 0x08, BitNum.UnknownBit69);
                    //bit #70 0000 0100
                    setFieldResponse(FDRConstant.MsgByte9, ref  m_NetworkManagementInfoCode, DESize.NetworkManagementInfoCode, 0x04, BitNum.NetworkManagementInfoCode);
                    //bit #71 0000 0010		 
                    setFieldResponseErr(FDRConstant.MsgByte9, 0x02, BitNum.UnknownBit71);
                    //bit #72 0000 0001		 
                    setFieldResponseErr(FDRConstant.MsgByte9, 0x01, BitNum.UnknownBit72);

                    //*****************Index 19 [bit 73 - 80] ************************
                    //bit #73 1000 0001		 
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x80, BitNum.UnknownBit73);
                    //bit #74 0100 0000
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x40, BitNum.UnknownBit74);
                    //bit #75 0010 0000
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x20, BitNum.UnknownBit75);
                    //bit #76 0001 0000
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x10, BitNum.UnknownBit76);
                    //bit #77 0000 1000
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x08, BitNum.UnknownBit77);
                    //bit #78 0000 0100
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x04, BitNum.UnknownBit78);
                    //bit #79 0000 0010
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x02, BitNum.UnknownBit79);
                    //bit #80 0000 0001
                    setFieldResponseErr(FDRConstant.MsgByte10, 0x01, BitNum.UnknownBit80);

                    //*****************Index 20 [bit 81 - 88] ************************
                    //bit #81 1000 0000
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x80, BitNum.UnknownBit81);
                    //bit #82 0100 0000
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x40, BitNum.UnknownBit82);
                    //bit #83 0010 0000
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x20, BitNum.UnknownBit83);
                    //bit #84 0001 0000
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x10, BitNum.UnknownBit84);
                    //bit #85 0000 1000
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x08, BitNum.UnknownBit85);
                    //bit #86 0000 0100
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x04, BitNum.UnknownBit86);
                    //bit #87 0000 0010
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x02, BitNum.UnknownBit87);
                    //bit #88 0000 0001
                    setFieldResponseErr(FDRConstant.MsgByte11, 0x01, BitNum.UnknownBit88);

                    //*****************Index 21 [bit 89 - 96] ************************
                    //bit #89 1000 0000
                    setFieldResponseErr(FDRConstant.MsgByte12, 0x80, BitNum.UnknownBit89);
                    //bit #90 0100 0000                    
                    setFieldResponse(FDRConstant.MsgByte12, ref m_OriginalDataElement, DESize.OriginalDataElement, 0x40, BitNum.OriginalDataElement);
                    //bit #91 0010 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte12, 0x20, BitNum.UnknownBit91);
                    //bit #92 0001 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte12, 0x10, BitNum.UnknownBit92);
                    //bit #93 0000 1000		 
                    setFieldResponseErr(FDRConstant.MsgByte12, 0x08, BitNum.UnknownBit93);
                    //bit #94 0000 0100	 
                    setFieldResponseErr(FDRConstant.MsgByte12, 0x04, BitNum.UnknownBit94);
                    //bit #95 0000 0010		 
                    setFieldResponseErr(FDRConstant.MsgByte12, 0x02, BitNum.UnknownBit95);
                    //bit #96 0000 0001
                    setFieldResponseErr(FDRConstant.MsgByte12, 0x01, BitNum.UnknownBit96);

                    //*****************Index 22 [bit 97 - 104] ************************
                    //bit #97 1000 0000
                    setFieldResponseErr(FDRConstant.MsgByte13, 0x80, BitNum.UnknownBit97);
                    //bit #98 0100 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte13, 0x40, BitNum.UnknownBit98);
                    //bit #99 0010 0000
                    setFieldResponseErr(FDRConstant.MsgByte13, 0x20, BitNum.UnknownBit99);
                    //bit #100 0001 0000
                    setFieldResponseErr(FDRConstant.MsgByte13, 0x10, BitNum.UnknownBit100);
                    //bit #101 0000 1000	 
                    setFieldResponseErr(FDRConstant.MsgByte13, 0x08, BitNum.UnknownBit101);
                    //bit #102 0000 0100		 
                    setFieldResponse(FDRConstant.MsgByte13, ref m_Var_AccountInfo1, 0x04, BitNum.AccountInfo1, Format.LLLVAR);
                    //bit #103 0000 0010		 
                    setFieldResponseErr(FDRConstant.MsgByte13, 0x02, BitNum.UnknownBit103);
                    //bit #104 0000 0001		 
                    setFieldResponseErr(FDRConstant.MsgByte13, 0x01, BitNum.UnknownBit104);

                    //*****************Index 23 [bit 105 - 112] ************************
                    //bit #105 1000 0000
                    setFieldResponseErr(FDRConstant.MsgByte14, 0x80, BitNum.UnknownBit105);
                    //bit #106 0100 0000	 
                    setFieldResponse(FDRConstant.MsgByte14, ref m_Var_LoyaltyData, 0x40, BitNum.LoyaltyData, Format.LLLVAR);
                    //bit #107 0010 0000		 
                    setFieldResponse(FDRConstant.MsgByte14, ref m_Var_AdditionalLoyaltyData1, 0x20, BitNum.AdditionalLoyaltyData1, Format.LLLVAR);
                    //bit #108 0001 0000		 
                    setFieldResponse(FDRConstant.MsgByte14, ref m_Var_AdditionalLoyaltyData2, 0x10, BitNum.AdditionalLoyaltyData2, Format.LLLVAR);
                    //bit #109 0000 1000		  
                    setFieldResponse(FDRConstant.MsgByte14, ref m_Var_AdditionalLoyaltyData3, 0x08, BitNum.AdditionalLoyaltyData3, Format.LLLVAR);
                    //bit #110 0000 0100		 
                    setFieldResponseErr(FDRConstant.MsgByte14, 0x04, BitNum.UnknownBit110);
                    //bit #111 0000 0010
                    setFieldResponseErr(FDRConstant.MsgByte14, 0x02, BitNum.UnknownBit111);
                    //bit #112 0000 0001		 
                    setFieldResponseErr(FDRConstant.MsgByte14, 0x01, BitNum.UnknownBit112);

                    //*****************Index 24 [bit 113 - 120] ************************
                    //bit #113 1000 0000		  
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x80, BitNum.UnknownBit113);
                    //bit #114 0100 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x40, BitNum.UnknownBit114);
                    //bit #115 0010 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x20, BitNum.UnknownBit115);
                    //bit #116 0001 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x10, BitNum.UnknownBit116);
                    //bit #117 0000 1000		 
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x08, BitNum.UnknownBit117);
                    //bit #118 0000 0100		  
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x04, BitNum.UnknownBit118);
                    //bit #119 0000 0010		 
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x02, BitNum.UnknownBit119);
                    //bit #120 0000 0001
                    setFieldResponseErr(FDRConstant.MsgByte15, 0x01, BitNum.UnknownBit120);
                    //setFieldResponse(FDRConstant.MsgByte15, ref m_ThirdPartyProcessorData, DESize.ThirdPartyProcessorData, 0x01, BitNum.ThirdPartyProcessorData);

                    //*****************Index 25 [bit 121 - 128] ************************
                    //bit #121 1000 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte16, 0x80, BitNum.UnknownBit121);
                    //bit #122 0100 0000		 
                    setFieldResponseErr(FDRConstant.MsgByte16, 0x40, BitNum.UnknownBit122);
                    //bit #123 0010 0000
                    setFieldResponse(FDRConstant.MsgByte16, ref m_Var_AVSCheckAuthData, 0x20, BitNum.AVSCheckAuthData, Format.LLLVAR);
                    //bit #124 0001 0000
                    setFieldResponseErr(FDRConstant.MsgByte16, 0x10, BitNum.UnknownBit124);
                    //bit #125 0000 1000
                    setFieldResponse(FDRConstant.MsgByte16, ref m_Var_SupportingInformation, 0x08, BitNum.SupportingInformation, Format.LLVAR);
                    //bit #126 0000 0100
                    setFieldResponse(FDRConstant.MsgByte16, ref m_Var_IssuerTraceData, 0x04, BitNum.IssuerTraceData, Format.LLLVAR);
                    //bit #127 0000 0010
                    setFieldResponse(FDRConstant.MsgByte16, ref m_Var_AcquirerTraceData, 0x02, BitNum.AcquirerTraceData, Format.LLLVAR);
                    //bit #128 0000 0001		 
                    setFieldResponseErr(FDRConstant.MsgByte16, 0x01, BitNum.UnknownBit128);
                }
                return true;
                //return 1;
            }
            catch (Exception ex)
            {
                result.StatusID = Constant.RESULT_INVALID_RESPONSE_DATA;
                FDRLogger.LogEvent("setTransactionMsgResponse --> " + ex.Message);
                return false;
                //return -1;
            }
            finally
            {
                Monitor.Exit(reqLock);
            }
        }

        private void SetTransactionLength()
        {
            try
            {
                for (int i = (FDRConstant.MAX_SIZE - 1); i > -1; i--)
                {
                    //Check until you get some data
                    if (cTransRequest[i] > 0)
                    {
                        requestLen = i + 1;	// 1 is added to consider the zero based index
                        i = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                FDRLogger.LogEvent("SetTransactionLength --> " + ex.Message);
            }
        }

        #endregion

        internal byte[] TransactionResponse
        {
            get { return this.cTransResponse; }
            set { this.cTransResponse = value; }
        }

        private void SetPostAddressActive(int platformPostID, bool isActive, string Reference)
        {            
            try
            {
                int rowsAffected = this.UpdatePostAddressActive(platformPostID, isActive);

                string error = string.Empty;

                if (rowsAffected <= 0)
                    error = Reference + " - PostAddressActive: Unable to switch to " + platformPostID.ToString() + ".";
                else
                    error = Reference + " - PostAddressActive: Switch to " + platformPostID.ToString() + " successfully.";

                FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            catch (Exception ex)
            {
                FDREmail.SendEmail("OMAHA ERROR STATUS - FDR SERVER OBJECT", "SetPostAddressActive() failed: " + ex.Message, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }            
        }

        private int UpdatePostAddressActive(int platformPostID, bool isActive)
        {
            int rowsAffected = 0;

            System.Data.SqlClient.SqlConnection conn = null;
            
            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);                            
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_UpdatePlatformPostActive";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@PlatformPostID", platformPostID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@IsActive", isActive));

                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (System.Data.SqlClient.SqlException exc)
            {
                rowsAffected = -1;
            }
            finally
            {
                if (conn != null)
                {
                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        conn.Close();
                        conn = null;
                    }
                }
            }

            return rowsAffected;
        }



        
    }
}
