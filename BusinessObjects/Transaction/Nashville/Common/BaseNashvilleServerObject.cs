using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Runtime.Remoting;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public abstract class BaseNashvilleServerObject : DataElement
    {
        public enum NashvilleApiVersion
        {
            Default = 0,
            V3 = 3,
            V4 = 4
        }

        #region " Private Variables "
        protected abstract string Version { get; }

        protected NashvilleUtil m_Nashvilleutil = new NashvilleUtil();
        protected CreditCardTransaction m_inputInfo = null;
        protected ResponseCC result = null;
        protected Dictionary<BitNum, byte[]> requestMap = new Dictionary<BitNum, byte[]>();
        protected Dictionary<BitNum, bool> bcdMap = new Dictionary<BitNum, bool>();
        protected string strResponse = string.Empty;

        //added by Chandra for PXP-8872 & PXP-8873
        protected long m_transID = 0;
        protected string m_request = null;
        protected byte[] m_response = null;
        protected byte[] maskString = System.Text.Encoding.UTF8.GetBytes("*");

        protected byte[] cTransRequest = new byte[NashvilleConstant.MAX_SIZE];
        protected byte[] cTransResponse = new byte[NashvilleConstant.MAX_SIZE];
        protected int requestLen = 0;
        protected int responseLen = 0;
        protected int ResponseBytePointer; // = 19;	//	the first data char indicates only first 8 bytes are set (11+8)
        
        #endregion
        
        #region " Static "

        protected internal static readonly List<string> RecurringSources = new List<string>()
        {
            "RC",
            "RB"
        };

        protected static readonly string filePath = Util.GetConfigFilePath("NashvilleConfig");
        protected static readonly string filePath_DB = Util.GetConfigFilePath("DBConfig");

        private static int _ResendAttempts = 0;

        protected static int ResendAttempts
        {
            get
            {
                if (_ResendAttempts == 0)
                {
                    if (ConfigurationManager.AppSettings["NashvilleResendAttempts"] != null)
                    {
                        int resend;

                        if (int.TryParse(ConfigurationManager.AppSettings["NashvilleResendAttempts"].ToString(), out resend))
                        {
                            _ResendAttempts = resend;
                        }
                    }
                    else
                    {
                        _ResendAttempts = 5;
                    }                        
                }

                return _ResendAttempts;
            }
        }

        static readonly object reqLock = new object();

        protected static Dictionary<int, int> _PlatformTimeout = new Dictionary<int, int>();
        protected static int _TimeoutCount = 0;

        /// <summary>
        /// Gets concrete instance of the specified version or default if no version is provided
        /// </summary>
        /// <param name="Version"></param>
        /// <returns></returns>
        public static BaseNashvilleServerObject GetVersionOrDefault(CreditCardTransaction transaction = null)
        {
            NashvilleApiVersion nashvilleApiVersion = NashvilleApiVersion.Default;
            bool isStoredCredentialEnabled = false;

            if (transaction != null && transaction.Merchant != null)
            {
                nashvilleApiVersion = (NashvilleApiVersion)transaction.Merchant.NashvilleAPIVersion;
                isStoredCredentialEnabled = transaction.IsStoredCredentialEnabled;
            }

            switch (nashvilleApiVersion)
            {
                case NashvilleApiVersion.V3:
                    return new NashvilleServerObject(); //This is V3                  
                case NashvilleApiVersion.V4:
                    //DM-1243 TOR also applies to non CoF
                    return new NashvilleServerObjectV4();
                default:
                    return new NashvilleServerObject(); //V3 is default if NashvilleAPIVersion is null
            }
        }

        #endregion

        #region " Public Variables & Properties "
        public int ResponsePointer
        {
            get { return this.ResponseBytePointer; }
        }

        #endregion

        #region " Abstract Methods "

        protected abstract bool SendReceiveTransaction(TransTypeID iProcesscode, CreditCardTransaction inputInfo);

        abstract protected void InitializeInput(TransTypeID itransType, bool isTimeoutReversal = false);

        abstract protected byte[] BuildTableDS();

        abstract protected byte[] BuildField063Request(string applicationType, string entryMode);

        #endregion

        protected internal byte[] TransactionResponse
        {
            get { return this.cTransResponse; }
            set { this.cTransResponse = value; }
        }

        protected BaseNashvilleServerObject()
        {
            try
            {
                for (int i = 1; i < 129; i++)
                    bcdMap[(BitNum)i] = false;

                bcdMap[BitNum.bn_002PrimaryAccountNum] = true;            // LLVAR
                bcdMap[BitNum.bn_003ProcessingCode] = true;
                bcdMap[BitNum.bn_004TransactionAmt] = true;
                bcdMap[BitNum.bn_007TransmissionDateNTime] = true;
                bcdMap[BitNum.bn_011SystemsTraceAuditNum] = true;
                bcdMap[BitNum.bn_012TransmissionLocalDateNTime] = true;
                bcdMap[BitNum.bn_013DateLocalTrans] = true;
                bcdMap[BitNum.bn_014ExpirationDate] = true;
                bcdMap[BitNum.bn_018MerchantType] = true;
                bcdMap[BitNum.bn_022POSEntryMode] = true;
                bcdMap[BitNum.bn_023CardSequenceNumber] = true;
                bcdMap[BitNum.bn_024NetworkIntID] = true;
                bcdMap[BitNum.bn_025POSConditionCode] = true;
                bcdMap[BitNum.bn_031AcquirerReferenceData] = true;        // LLVAR
                bcdMap[BitNum.bn_032AcquiringID] = true;                  // LLVAR            
                bcdMap[BitNum.bn_035Track2Data] = true;                   // LLVAR            
                bcdMap[BitNum.bn_049TransCurrencyCode] = true;
                bcdMap[BitNum.bn_060AdditionalPOSInfo] = true;
                bcdMap[BitNum.bn_070NetworkManagementInfoCode] = true;
                bcdMap[BitNum.bn_100ReceivingInstIDCode] = true;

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
        }

        private void Init()
        {
            strResponse = string.Empty;
            bResponse = false;
            InitializeDataElements();
            bValidData = true;
        }

        protected string CreateResponseFormat(int iResultCode, bool fromProcessor)
        {
            StringBuilder strReturn = new StringBuilder();

            if (!fromProcessor)
            {
                switch (iResultCode)
                {
                    case Constant.RESULT_INVALID_INPUT_DATA:
                        strReturn.Append("Nashville_AuthorizationCode=");
                        strReturn.Append("&Nashville_ResponseCode=" + Constant.RESULT_INVALID_INPUT_DATA);
                        strReturn.Append("&Nashville_ResponseMessage=" + Constant.RESULTMSG_INVALID_INPUT_DATA);
                        break;

                    case Constant.RESULT_INVALID_RESPONSE_DATA:
                        strReturn.Append("Nashville_AuthorizationCode=");
                        strReturn.Append("&Nashville_ResponseCode=" + Constant.RESULT_INVALID_RESPONSE_DATA);
                        strReturn.Append("&Nashville_ResponseMessage=" + Constant.RESULTMSG_INVALID_RESPONSE_DATA);
                        break;

                    case Constant.RESULT_TIMEOUT:
                        strReturn.Append("Nashville_AuthorizationCode=");
                        strReturn.Append("&Nashville_ResponseCode=" + Constant.RESULT_TIMEOUT);
                        strReturn.Append("&Nashville_ResponseMessage=" + Constant.RESULTMSG_TIMEOUT);
                        break;

                    case Constant.RESULT_SYSTEM_ERROR:
                        strReturn.Append("Nashville_AuthorizationCode=");
                        strReturn.Append("&Nashville_ResponseCode=" + Constant.RESULT_SYSTEM_ERROR);
                        strReturn.Append("&Nashville_ResponseMessage=" + Constant.RESULTMSG_SYSTEM_ERROR);
                        break;
                }
            }
            else
            {
                switch (iResultCode)
                {
                    case Constant.RESULT_SUCCESS:

                        strReturn = CreateSuccessResponse();

                        if (m_inputInfo.Merchant.IsPartialAuthEnabled)
                        {                            
                            //Partial Auth response fields
                            strReturn.Append("&Nashville_PartialAuthAmount=" + this.DE_004TransactionAmt);
                        }

                        break;
                    case Constant.RESULT_INSUFFICIENT_FUNDS:                        
                        if (m_inputInfo.Merchant.IsPartialAuthEnabled)
                        {
                            strReturn = CreateSuccessResponse();
                            //Partial Auth response fields
                            strReturn.Append("&Nashville_PartialAuthAmount=" + this.DE_004TransactionAmt);
                        }
                        else //return same as default below to comply with previows API versions (i.e. V3)
                        {
                            strReturn = CreateDefaultResponse();
                        }

                        break;
                    default:
                        strReturn = CreateDefaultResponse();
                        break;
                }
            }

            return strReturn.ToString();
        }

        private StringBuilder CreateSuccessResponse()
        {
            StringBuilder strReturn = new StringBuilder();
            string strAVSResponseCode = "";
            string strAVSResponseMsg = "";
            string strCVV2ResponseCode = "";
            string strCVV2ResponseMsg = "";

            // avs
            if (!string.IsNullOrEmpty(m_DE_044AdditionalResponseData.Name) && m_DE_044AdditionalResponseData.Name.Length == 1)
            {
                strAVSResponseCode = m_DE_044AdditionalResponseData.Name;
                strAVSResponseMsg = Util.GetConfigValue(filePath, "AVS_" + strAVSResponseCode);
            }

            // cvv
            if (!string.IsNullOrEmpty(m_DE_063Table49Data) && m_DE_063Table49Data.Length == 1)
            {
                strCVV2ResponseCode = m_DE_063Table49Data;
                strCVV2ResponseMsg = Util.GetConfigValue(filePath, "CVV_" + strCVV2ResponseCode);
            }

            strReturn.Append("Nashville_AuthorizationCode=" + m_DE_038AuthCode);
            strReturn.Append("&Nashville_ResponseCode=" + m_DE_039ResponseCode);
            strReturn.Append("&Nashville_ResponseMessage=" + Util.GetConfigValue(filePath, m_DE_039ResponseCode));
            strReturn.Append("&Nashville_AVSResponseCode=" + strAVSResponseCode);
            strReturn.Append("&Nashville_AVSResponseMsg=" + strAVSResponseMsg);
            strReturn.Append("&Nashville_CVV2ResponseCode=" + strCVV2ResponseCode);
            strReturn.Append("&Nashville_CVV2ResponseMsg=" + strCVV2ResponseMsg);
            strReturn.Append("&Nashville_Table14Data=" + m_DE_063Table14Data);

            try
            {
                if (!string.IsNullOrEmpty(m_DE_063Table14Data))
                {
                    // BIT63 Table14 CPS/2000 Additional Visa Data

                    // ACI (Authorization Character Indicator)
                    strReturn.Append("&Nashville_AuthCharID=" + m_DE_063Table14Data.Substring(0, 1).ToString());

                    // Tran ID (Provided by Issuer)
                    strReturn.Append("&Nashville_ResponseTransID=");
                    if (m_DE_063Table14Data.Length > 15) //position 2-16
                        strReturn.Append(m_DE_063Table14Data.Substring(1, 15).ToString());

                    // Validation Code (Provided by Issuer)
                    strReturn.Append("&Nashville_ValidationCode=");
                    if (m_DE_063Table14Data.Length > 18) //position 17-20
                        strReturn.Append(m_DE_063Table14Data.Substring(16, 4).ToString());

                    // Market Specific Data Indicator 
                    strReturn.Append("&Nashville_MarketSpecData=");
                    if (m_DE_063Table14Data.Length > 20) //position 21
                        strReturn.Append(m_DE_063Table14Data.Substring(20, 1).ToString());
                }
                else
                {
                    strReturn.Append("&Nashville_AuthCharID=&Nashville_ResponseTransID=&Nashville_ValidationCode=&Nashville_MarketSpecData=");
                }
            }
            catch
            {
                strReturn.Append("&Nashville_AuthCharID=&Nashville_ResponseTransID=&Nashville_ValidationCode=&Nashville_MarketSpecData=");
            }

            if (!string.IsNullOrEmpty(m_DE_063TableVIData))
            {
                strReturn.Append("&Nashville_TableVIData=" + m_DE_063TableVIData.ToString());
            }
            else
            {
                strReturn.Append("&Nashville_TableVIData=");
            }

            //Code added by Jesus Godinez for DM-84
            if (!string.IsNullOrWhiteSpace(m_DE_063Table55Data))
            {
                strReturn.Append("&Nashville_Table55Data=" + m_DE_063Table55Data.ToString());
            }
            else
            {
                strReturn.Append("&Nashville_Table55Data=");
            }

            return strReturn;
        }

        private StringBuilder CreateDefaultResponse()
        {
            StringBuilder strReturn = new StringBuilder();

            //is this correct? This line ignored on response because it is overriden on next line
            //strReturn = "ResultID=" + Constant.RESULT_PROVIDER_DENIAL;
            //strReturn = "&Nashville_AuthorizationCode=";
            
            strReturn.Append("&Nashville_AuthorizationCode=");
            strReturn.Append("&Nashville_ResponseCode=" + m_DE_039ResponseCode);
            strReturn.Append("&Nashville_ResponseMessage=" + Util.GetConfigValue(filePath, m_DE_039ResponseCode));

            return strReturn;
        }

        private bool SendReceiveTransactionV1(TransTypeID iProcesscode, CreditCardTransaction inputInfo)
        {
            string msgType = m_Nashvilleutil.GetMsgType(iProcesscode);

            strResponse = string.Empty;

            try
            {
                NashvilleLogger.LogEvent("start InitializeInput(iProcesscode)");
                InitializeInput(iProcesscode);
                NashvilleLogger.LogEvent("finish InitializeInput(iProcesscode)");

                if (bValidData)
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

                if (bValidData)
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

        //to get the required values for the Request/Response log
        //to mask the sensitive data on the request string - PXP-8872
        protected internal byte[] MaskRequest(string messgType)
        {

            //creating a copy of the Transrequest so I can mask the data easily using the bit names instead of using the byte index.                
            byte[] ccMaskedTransReq = new byte[this.requestLen];

            for (int i = 0; i < this.requestLen; i++)
                ccMaskedTransReq[i] = 0x00;

            int iLength = 0;

            // 4 BYTE HEADER: CONSTANT VALUE DO NOT CHANGE!!!
            ccMaskedTransReq[iLength++] = 0x02;
            ccMaskedTransReq[iLength++] = 0x46;
            ccMaskedTransReq[iLength++] = 0x44;
            ccMaskedTransReq[iLength++] = 0x02;

            // 2 BYTE MESSAGE LENGTH: To Be Determined (TBD)
            ccMaskedTransReq[iLength++] = 0x00;
            ccMaskedTransReq[iLength++] = 0x00;

            // 2 BYTE (BCD) MESSAGE TYPE INDICATOR (MTI) 
            byte[] msgType = m_Nashvilleutil.GetPackedByte(messgType);
            for (int i = 0; i < msgType.Length; i++)
                ccMaskedTransReq[iLength++] = msgType[i];

            // see function SetBitMap() which sets the data elements
            // this index is where we start storing the data elements
            // by default the index starts at ccMaskedTransReq[16] (4 byte header + 2 byte length + 2 byte MTI + 8 byte bitmap on/off fields)
            // if the secondary bitmap is used then index starts at ccMaskedTransReq[24] (4 byte header + 2 byte length + 2 byte MTI + 16 byte bitmap on/off fields)
            int dataElementsStartIndex = NashvilleConstant.MsgByteDataPrimary;

            if (DataElement.bSecondaryBitMap)
            {
                ccMaskedTransReq[NashvilleConstant.MsgByte1] = 0x80;
                dataElementsStartIndex = NashvilleConstant.MsgByteDataSecondary;
            }

            int currentIndex = dataElementsStartIndex;

            foreach (KeyValuePair<BitNum, byte[]> kvp in requestMap)
            {
                if (kvp.Key == BitNum.bn_002PrimaryAccountNum || kvp.Key == BitNum.bn_035Track2Data
                    || kvp.Key == BitNum.bn_045Track1Data)
                {
                    for (int i = 0; i < kvp.Value.Length; i++)
                        ccMaskedTransReq[currentIndex + i] = maskString[0];
                }
                else if (kvp.Key == BitNum.bn_063AdditionalPrivateData)
                {
                    bool isCvvReq = ((m_inputInfo.Merchant.Classification == "00" && DE_022POSEntryMode == "0902")  // retail and swiped
                    || string.IsNullOrEmpty(m_inputInfo.CardCVV2));

                    //insert table14 values till 50 and then if cvv is available then mask the next 9 bytes
                    for (int i = 0; i < kvp.Value.Length; i++)
                    {
                        if (!isCvvReq && i >= 50 && i < 59)
                            ccMaskedTransReq[currentIndex + i] = maskString[0];
                        else
                            ccMaskedTransReq[currentIndex + i] = kvp.Value[i];
                    }
                }
                else
                {
                    for (int i = 0; i < kvp.Value.Length; i++)
                        ccMaskedTransReq[currentIndex + i] = kvp.Value[i];
                }

                currentIndex += kvp.Value.Length;
            }

            // set transaction length here
            // note: at this point ccMaskedTransReq.Length includes the 
            // 4 byte header + 2 byte length indicator + 2 byte MTI + length of the data elements
            // for the 2 byte length indicator we only need to include the 2 byte MTI + length of data elements
            // therefore we subtract 6 from the length of ccMaskedTransReq.Length
            // see function InitalizeBitPattern() for header initialization

            // HEADER LENGTH          4
            // LENGTH INDICATOR       2
            // MTI                    2
            // PRIMARY/SECONDARY BM   8 OR 16
            // DATA ELEMENTS LENGTH XXX (dataElementsStartIndex - currentIndex)
            // TRAILER LENGTH          4
            // ----------------------------------------------------------------
            //                       20 + XXX OR 28 + XXX

            // length of the data elements only
            int dataElementLength = currentIndex - dataElementsStartIndex;

            // 4 is the header length; 2 is the length indicator; this is the value we 
            // store for the 2 byte length indicator at positions ccMaskedTransReq[4-5]
            int messageLengthIndicator = (dataElementsStartIndex - 4 - 2) + dataElementLength;

            ccMaskedTransReq[4] = (byte)(messageLengthIndicator / 256);
            ccMaskedTransReq[5] = (byte)(messageLengthIndicator % 256);

            // 4 BYTE TRAILER: CONSTANT VALUE DO NOT CHANGE!!!
            ccMaskedTransReq[currentIndex++] = 0x03;
            ccMaskedTransReq[currentIndex++] = 0x46;
            ccMaskedTransReq[currentIndex++] = 0x44;
            ccMaskedTransReq[currentIndex++] = 0x03;

            return ccMaskedTransReq;
        }

        // Code changes by Chandra for PXP-8873
        private int LogCCTransactionRAWLog(long transId, string request, string response, string MerchantID)
        {

            int rowsAffected = 0;

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + Util.GetConfigValue(filePath_DB, "TransDB_Server") + ";";
                connectionString += "Initial Catalog=" + Util.GetConfigValue(filePath_DB, "TransDB_Database") + ";";
                connectionString += "User ID=" + crypto.Decrypt(Util.GetConfigValue(filePath_DB, "TransDB_UserID")) + ";";
                connectionString += "password=" + crypto.Decrypt(Util.GetConfigValue(filePath_DB, "TransDB_Password")) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_InsertCCRawRequestResponseLog";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@TransID", transId));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@RawRequestString", request));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@RawResponseString", response));

                if (transId > 0)
                    rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (System.Data.SqlClient.SqlException)
            {
                rowsAffected = -1;
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return rowsAffected;
        }

        /// <summary>
        /// Log FDR data to the Request and Response tables
        /// </summary>
        /// <param name="objFDRRequest"></param>
        /// <param name="objFDRResponse"></param>
        protected internal void LogFDRStore(FDRStore objFDRRequest, FDRStore objFDRResponse)
        {
            try
            {
                FDRStoreServerObject objFSS = new FDRStoreServerObject();

                objFSS.LogMessageAsync(string.Format("Log for insert FDRStore data for TransID [{0}] of MID [{1}].", objFDRRequest.TransID.ToString(), objFDRRequest.MerchantID));

                objFSS.LogFDRStore(objFDRRequest, objFDRResponse).ConfigureAwait(false);

                objFSS.LogMessageAsync(string.Format("Logged FDRStore data for TransID [{0}] of MID [{1}].", objFDRRequest.TransID.ToString(), objFDRRequest.MerchantID));
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogError("LogFDRStore --> " + ex.Message);
            }
        }

        //added by chandra for PXP-9740 and PXP-9741
        protected string BuildField043Request()
        {
            StringBuilder bit043Data = new StringBuilder();
            string businessDBAName = string.Empty;                  // 30 char
            string businessAddress = string.Empty;                  // 25 char
            string businessCity = string.Empty;                     // 20 char
            string businessState = string.Empty;                    // 2 char
            string businessCounty = string.Empty;                   // 3 char            
            string businessZip = string.Empty;                      // 9 char
            string businessServiceEntitlementNumber = string.Empty; // 15 char
            string de043Merchantname = string.Empty;
            string de043MerchantCity = string.Empty;
            //Code updated for PXP-14135 by koshlendra start
            try
            {
                //if merchant is not nutra then send empty string. the field is not required.
                if (m_inputInfo.Merchant.IsNutraMerchant && m_inputInfo.Merchant.Classification != Constants.CLASSIFICATION_RETAIL)
                {
                    if (m_inputInfo.CardType != CardType.CT_302_Discover_06_16 && m_inputInfo.CardType != CardType.CT_307_AMEX_03_15)
                    {

                        //PXP-15753 PXP AUTH - Change Visa Enhanced Descriptor Logic When Sending Descriptor in DE43.1
                        if (!m_inputInfo.Merchant.DisableVisaDesc)
                        {
                            //1. businessDBAName
                            businessDBAName = CommonUtility.Validation.StripSpecialCharacter(m_Nashvilleutil.GetHighRiskMerchantDescriptor(m_inputInfo.Merchant.ID));

                            switch (m_inputInfo.CardType)
                            {
                                case CardType.CT_305_MasterCard_05_16:
                                case CardType.CT_315_MasterCard_07_16:
                                case CardType.CT_305_MasterCard_36_16:

                                    if (!string.IsNullOrEmpty(businessDBAName))
                                    {
                                        if (businessDBAName.Length > 22)
                                        {
                                            businessDBAName = businessDBAName.Substring(0, 22);
                                        }

                                    }
                                    de043Merchantname = businessDBAName;
                                    businessDBAName += CommonUtility.Validation.RightPadding(businessDBAName, 30);
                                    break;
                                case CardType.CT_306_VISA_04_16:
                                    if (!string.IsNullOrEmpty(businessDBAName))
                                    {
                                        //PXP-12666 03-04-2020 Update after business approval to strip special characters
                                        // Fady Massoud 03-18-2020 PXP-13379
                                        businessDBAName = CommonUtility.Validation.StripAllExceptAlphaNumericPeriodSpace(businessDBAName);

                                        if (m_inputInfo.Merchant.Classification == Constants.CLASSIFICATION_ECOMM && m_inputInfo.BillingMethod.ToUpper() == Constants.BILLINGMETHOD_FIRST_RECURRING)
                                        {
                                            if (businessDBAName.Length > 17)//Total Trimmed limit is 22 after adding trailend
                                            {
                                                businessDBAName = businessDBAName.Remove(17);
                                            }
                                            businessDBAName += "trial";
                                        }
                                        else
                                        {
                                            if (businessDBAName.Length > 22)//Total Trimmed limit is 22 without adding trailend
                                            {
                                                businessDBAName = businessDBAName.Remove(22);
                                            }
                                        }
                                    }
                                    de043Merchantname = businessDBAName;
                                    businessDBAName += CommonUtility.Validation.RightPadding(businessDBAName, 30);

                                    // Update Trans Table with Auth Descriptor
                                    m_Nashvilleutil.UpdateTransDescriptor(m_inputInfo.TransID, businessDBAName);


                                    break;
                                default: break;
                            }
                            // add the business name or website for the subfield 1 based on classification

                            bit043Data.Append(businessDBAName);
                            NashvilleLogger.LogEvent("DE043-BusinessDBAName: " + businessDBAName);
                        }
                        else //new code to send same descriptor for MC and Visa cards for Merchants who have the DisableVisaDescriptor enabled
                        {
                            //1. businessDBAName
                            businessDBAName = CommonUtility.Validation.StripSpecialCharacter(m_Nashvilleutil.GetHighRiskMerchantDescriptor(m_inputInfo.Merchant.ID));
                            businessDBAName = CommonUtility.Validation.StripAllExceptAlphaNumericPeriodSpace(businessDBAName);

                            if (!string.IsNullOrEmpty(businessDBAName))
                            {
                                if (businessDBAName.Length > 22)
                                {
                                    businessDBAName = businessDBAName.Substring(0, 22);
                                }
                            }

                            de043Merchantname = businessDBAName;
                            businessDBAName += CommonUtility.Validation.RightPadding(businessDBAName, 30);

                            // Update Trans Table with Auth Descriptor
                            m_Nashvilleutil.UpdateTransDescriptor(m_inputInfo.TransID, businessDBAName);

                            bit043Data.Append(businessDBAName);
                            NashvilleLogger.LogEvent("DE043-BusinessDBAName: " + businessDBAName);
                        }
                        //2. businessAddress
                        businessAddress = CommonUtility.Validation.StripSpecialCharacter(m_inputInfo.Merchant.BusinessAddress);
                        if (!string.IsNullOrEmpty(businessAddress))
                        {
                            if (businessAddress.Length > 25)
                            {
                                businessAddress = businessAddress.Substring(0, 25);
                            }
                        }
                        businessAddress += CommonUtility.Validation.RightPadding(businessAddress, 25);
                        // add the business address as subfield 2
                        bit043Data.Append(businessAddress);
                        NashvilleLogger.LogEvent("DE043-BusinessAddress: " + businessAddress);

                        //3. businessCity
                        //businessCity = CommonUtility.Validation.StripSpecialCharacter(m_inputInfo.Merchant.CustomerServicePhone);
                        businessCity = CommonUtility.Validation.StripSpecialCharacter(m_inputInfo.Merchant.CustomerServicePhone);
                        if (!string.IsNullOrEmpty(businessCity))
                        {
                            if (businessCity.Length > 13)
                            {
                                businessCity = businessCity.Substring(0, 13);
                            }
                        }
                        de043MerchantCity = businessCity;
                        businessCity += CommonUtility.Validation.RightPadding(businessCity, 20);
                        // add the business city or customer service phone as subfield 3 based on the classification
                        bit043Data.Append(businessCity);
                        NashvilleLogger.LogEvent("DE043-BusinessCity: " + businessCity);

                        //4. businessState
                        businessState = CommonUtility.Validation.StripSpecialCharacter(m_inputInfo.Merchant.BusinessState);
                        if (!string.IsNullOrEmpty(businessState))
                        {
                            if (businessState.Length > 2)
                            {
                                businessState = businessState.Substring(0, 2);
                            }
                        }
                        businessState += CommonUtility.Validation.RightPadding(businessState, 2);
                        // add the business state as subfield 4
                        bit043Data.Append(businessState);
                        NashvilleLogger.LogEvent("DE043-BusinessState: " + businessState);

                        // Update Trans Table with de043.1,de043.3,de043.4
                        m_Nashvilleutil.UpdateTransDE043DBANameCityState(m_inputInfo.TransID, de043Merchantname, de043MerchantCity, businessState);

                        //5. businessCounty
                        businessCounty = CommonUtility.Validation.StripSpecialCharacter(m_inputInfo.Merchant.BusinessCounty);
                        if (!string.IsNullOrEmpty(businessCounty))
                        {
                            if (businessCounty.Length > 3)
                            {
                                businessCounty = businessCounty.Substring(0, 3);
                            }
                        }
                        businessCounty += CommonUtility.Validation.RightPadding(businessCounty, 3);
                        // add the business country as subfield 5
                        bit043Data.Append(businessCounty);
                        NashvilleLogger.LogEvent("DE043-BusinessCounty: " + businessCounty);

                        //6. businessZip
                        businessZip = CommonUtility.Validation.StripSpecialCharacter(m_inputInfo.Merchant.BusinessZip);
                        if (!string.IsNullOrEmpty(businessZip))
                        {
                            if (businessZip.Length > 9)
                            {
                                businessZip = businessZip.Substring(0, 9);
                            }
                        }
                        businessZip += CommonUtility.Validation.RightPadding(businessZip, 9);
                        // add the business Zip as subfield 6
                        bit043Data.Append(businessZip);
                        NashvilleLogger.LogEvent("DE043-BusinessZip: " + businessZip);

                        //7. add the country code as subfield 7
                        bit043Data.Append("840");
                        NashvilleLogger.LogEvent("DE043-BusinessCountryCode: 840");

                        //8. businessServiceEntitlementNumber

                        businessServiceEntitlementNumber += CommonUtility.Validation.RightPadding(businessServiceEntitlementNumber, 15);
                        // add the business service entitlenumber as subfield 8
                        bit043Data.Append(businessServiceEntitlementNumber);
                        NashvilleLogger.LogEvent("DE043-BusinessServiceEntitlementNumber: " + businessServiceEntitlementNumber);

                        if (bit043Data.ToString().Length == 107)
                        {
                            NashvilleLogger.LogEvent("DE043 [" + bit043Data.ToString() + "]");
                            return bit043Data.ToString().ToUpper();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
            //Code updated for PXP-14135 by koshlendra end
            return string.Empty;
        }

        protected internal void CreateRequestFormat(string msgType)
        {
            try
            {
                Monitor.Enter(reqLock);

                InitalizeBitPattern(msgType);
                NashvilleLogger.LogEvent("******************************************************************************************************");
                NashvilleLogger.LogEvent("TransID: " + m_inputInfo.TransID + ";  MsgType:" + msgType + "; ProcessCode:" + m_DE_003ProcessingCode);
                SetBitMap();
                //NashvilleLogger.LogBitMap(requestLen,cTransRequest);			//PCI compliance 
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogError("CreateRequestFormat --> " + msgType + " --> " + ex.Message);
            }
            finally
            {
                Monitor.Exit(reqLock);
            }
        }
        
        private void InitalizeBitPattern(string sMsgType)
        {
            try
            {
                cTransRequest = new byte[NashvilleConstant.MAX_SIZE];

                for (int i = 0; i < NashvilleConstant.MAX_SIZE; i++)
                    cTransRequest[i] = 0x00;

                int iLength = 0;

                // 4 BYTE HEADER: CONSTANT VALUE DO NOT CHANGE!!!
                cTransRequest[iLength++] = 0x02;
                cTransRequest[iLength++] = 0x46;
                cTransRequest[iLength++] = 0x44;
                cTransRequest[iLength++] = 0x02;

                // 2 BYTE MESSAGE LENGTH: To Be Determined (TBD)
                cTransRequest[iLength++] = 0x00;
                cTransRequest[iLength++] = 0x00;

                // 2 BYTE (BCD) MESSAGE TYPE INDICATOR (MTI) 
                byte[] msgType = m_Nashvilleutil.GetPackedByte(sMsgType);
                for (int i = 0; i < msgType.Length; i++)
                    cTransRequest[iLength++] = msgType[i];

                // see function SetBitMap() which sets the data elements
                // and the constant 4 byte footer.


            }
            catch (Exception ex)
            {
                NashvilleLogger.LogError("InitalizeBitPattern --> " + sMsgType + " --> " + ex.Message);
            }
        }

        private bool IsPrimaryAccountNumNull()
        {
            if (m_DE_002PrimaryAccountNum.Name.Length > 0 || m_DE_045Track1Data.Name.Length > 0 || m_DE_035Track2Data.Name.Length > 0)
                return false;
            else
                return true;
        }

        private bool MandatoryFieldCheck(TransTypeID iTransType)
        {
            bValidData = true;

            if (m_DE_007TransmissionDateNTime.Length == 0 || m_DE_011SystemsTraceAuditNum.Length == 0 || m_DE_041CardAcceptorTerminalID.Length == 0 || m_DE_042CardAcceptorMerchantID.Length == 0)
            {
                NashvilleLogger.LogEvent(NashvilleConstant.logerrMandatory);
                NashvilleLogger.LogBlankMandatoryField(m_DE_007TransmissionDateNTime, BitNum.bn_007TransmissionDateNTime);
                NashvilleLogger.LogBlankMandatoryField(m_DE_011SystemsTraceAuditNum, BitNum.bn_011SystemsTraceAuditNum);
                NashvilleLogger.LogBlankMandatoryField(m_DE_041CardAcceptorTerminalID, BitNum.bn_041CardAcceptorTerminalID);
                NashvilleLogger.LogBlankMandatoryField(m_DE_042CardAcceptorMerchantID, BitNum.bn_042CardAcceptorMerchantID);

                bValidData = false;
            }
            else
            {
                switch (iTransType)
                {
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:

                        if (IsPrimaryAccountNumNull() || m_DE_003ProcessingCode.Length == 0 || m_DE_004TransactionAmt.Length == 0 || m_DE_018MerchantType.Length == 0 || m_DE_037RetrievalRefNum.Length == 0)
                        {
                            NashvilleLogger.LogEvent(NashvilleConstant.logerrMandatory);
                            NashvilleLogger.LogBlankMandatoryField(m_DE_002PrimaryAccountNum.Name, BitNum.bn_002PrimaryAccountNum);
                            NashvilleLogger.LogBlankMandatoryField(m_DE_003ProcessingCode, BitNum.bn_003ProcessingCode);
                            NashvilleLogger.LogBlankMandatoryField(m_DE_004TransactionAmt, BitNum.bn_004TransactionAmt);
                            NashvilleLogger.LogBlankMandatoryField(m_DE_018MerchantType, BitNum.bn_018MerchantType);
                            NashvilleLogger.LogBlankMandatoryField(m_DE_037RetrievalRefNum, BitNum.bn_037RetrievalRefNum);
                            bValidData = false;
                        }

                        break;

                    case TransTypeID.CCCommTest:

                        if (m_DE_070NetworkManaementInfoCode.Length == 0)
                        {
                            NashvilleLogger.LogEvent(NashvilleConstant.logerrMandatory);
                            NashvilleLogger.LogBlankMandatoryField(m_DE_070NetworkManaementInfoCode, BitNum.bn_070NetworkManagementInfoCode);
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
                bool isBCD = bcdMap[bitnum];

                if (isBCD)
                {
                    request = m_Nashvilleutil.GetPackedByte(strdata);
                    converteddata = request;
                }
                else
                {
                    request = m_Nashvilleutil.String2ByteArray(strdata);
                    converteddata = request;
                }

                requestMap[bitnum] = converteddata;

                NashvilleLogger.LogInputDataElements(bitnum, strdata);
            }
        }

        private void SetBit(int index, VarDataElement strdata, byte setbit, BitNum bitnum)
        {
            if (strdata.Name.Length > 0)
            {
                cTransRequest[index] |= setbit;                
                byte[] converteddata = null;
                byte[] request = null;
                bool isBCD = bcdMap[bitnum];

                if (isBCD)
                {
                    switch (bitnum)
                    {
                        case BitNum.bn_035Track2Data:
                            request = m_Nashvilleutil.GetPackedByteForEqual(strdata.Name);
                            break;
                        case BitNum.bn_002PrimaryAccountNum:
                            request = m_Nashvilleutil.GetPackedByte(strdata.Name, Pad.Right);
                            break;
                        default:
                            request = m_Nashvilleutil.GetPackedByte(strdata.Name);
                            break;
                    }

                    converteddata = request;
                }
                else
                {
                    request = m_Nashvilleutil.String2ByteArray(strdata.Name);
                    converteddata = request;
                }                

                byte[] strDataSize = m_Nashvilleutil.GetPackedByte(strdata.Size);
                byte[] dataPlus = new byte[converteddata.Length + strDataSize.Length];

                int currentIndex = 0;

                for (int i = 0; i < strDataSize.Length; i++)
                {
                    dataPlus[currentIndex] = strDataSize[i];
                    currentIndex++;
                }

                for (int i = 0; i < converteddata.Length; i++)
                {
                    dataPlus[currentIndex] = converteddata[i];
                    currentIndex++;
                }

                requestMap[bitnum] = dataPlus;

                NashvilleLogger.LogInputDataElements(bitnum, strdata.Name, strdata.Size);
            }
        }

        private void SetBitField063(int index, byte[] bdata, byte setbit)
        {
            if (bdata == null)
                return;

            if (bdata.Length == 0)
                return;

            cTransRequest[index] |= setbit;

            byte[] converteddata = null;

            converteddata = bdata;

            byte[] strDataSize = m_Nashvilleutil.GetPackedByte(converteddata.Length.ToString().PadLeft(4, '0'));
            byte[] dataPlus = new byte[converteddata.Length + strDataSize.Length];

            int currentIndex = 0;

            for (int i = 0; i < strDataSize.Length; i++)
            {
                dataPlus[currentIndex] = strDataSize[i];
                currentIndex++;
            }

            for (int i = 0; i < converteddata.Length; i++)
            {
                dataPlus[currentIndex] = converteddata[i];
                currentIndex++;
            }

            requestMap[BitNum.bn_063AdditionalPrivateData] = dataPlus;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, m_Nashvilleutil.ByteArray2String(dataPlus.Length, dataPlus), dataPlus.Length.ToString());
        }

        private void SetBitMap()
        {
            try
            {
                // this index is where we start storing the data elements
                // by default the index starts at cTransRequest[16] (4 byte header + 2 byte length + 2 byte MTI + 8 byte bitmap on/off fields)
                // if the secondary bitmap is used then index starts at cTransRequest[24] (4 byte header + 2 byte length + 2 byte MTI + 16 byte bitmap on/off fields)
                int dataElementsStartIndex = NashvilleConstant.MsgByteDataPrimary;

                #region " Primary Bit Map "

                //********************Index 08 [bit 1 - 8] ************************		
                if (DataElement.bSecondaryBitMap)
                    cTransRequest[NashvilleConstant.MsgByte1] = 0x80;		                                                            //bit #001 1000 0000

                SetBit(NashvilleConstant.MsgByte1, m_DE_002PrimaryAccountNum, 0x40, BitNum.bn_002PrimaryAccountNum);		            //bit #002 0100 0000                
                SetBit(NashvilleConstant.MsgByte1, m_DE_003ProcessingCode, 0x20, BitNum.bn_003ProcessingCode);			                //bit #003 0010 0000
                SetBit(NashvilleConstant.MsgByte1, m_DE_004TransactionAmt, 0x10, BitNum.bn_004TransactionAmt);			                //bit #004 0001 0000
                SetBit(NashvilleConstant.MsgByte1, m_DE_005UnknownBit5, 0x08, BitNum.bn_005UnknownBit5);			                    //bit #005 0000 1000
                SetBit(NashvilleConstant.MsgByte1, m_DE_006UnknownBit6, 0x04, BitNum.bn_006UnknownBit6);			                    //bit #006 0000 0100
                SetBit(NashvilleConstant.MsgByte1, m_DE_007TransmissionDateNTime, 0x02, BitNum.bn_007TransmissionDateNTime);            //bit #007 0000 0010                
                SetBit(NashvilleConstant.MsgByte1, m_DE_008UnknownBit8, 0x01, BitNum.bn_008UnknownBit8);			                    //bit #008 0000 0001

                //********************Index 09 [bit 9 - 16] ************************
                SetBit(NashvilleConstant.MsgByte2, m_DE_009UnknownBit9, 0x80, BitNum.bn_009UnknownBit9);			                    //bit #009 1000 0000 
                SetBit(NashvilleConstant.MsgByte2, m_DE_010UnknownBit10, 0x40, BitNum.bn_010UnknownBit10);			                    //bit #010 0100 0000                 
                SetBit(NashvilleConstant.MsgByte2, m_DE_011SystemsTraceAuditNum, 0x20, BitNum.bn_011SystemsTraceAuditNum);	            //bit #011 0010 0000	 	
                SetBit(NashvilleConstant.MsgByte2, m_DE_012TransmissionLocalDateNTime, 0x10, BitNum.bn_012TransmissionLocalDateNTime);  //bit #012 0001 0000 
                SetBit(NashvilleConstant.MsgByte2, m_DE_013DateLocalTrans, 0x08, BitNum.bn_013DateLocalTrans);			                //bit #013 0000 1000 
                SetBit(NashvilleConstant.MsgByte2, m_DE_014ExpirationDate, 0x04, BitNum.bn_014ExpirationDate);			                //bit #014 0000 0100 
                SetBit(NashvilleConstant.MsgByte2, m_DE_015UnknownBit15, 0x02, BitNum.bn_015UnknownBit15);			                    //bit #015 0000 0010 
                SetBit(NashvilleConstant.MsgByte2, m_DE_016UnknownBit16, 0x01, BitNum.bn_016UnknownBit16);			                    //bit #016 0000 0001 


                //********************Index 10 [bit 17 - 24] ************************
                SetBit(NashvilleConstant.MsgByte3, m_DE_017UnknownBit17, 0x80, BitNum.bn_017UnknownBit17);			                    //bit #017 1000 0000 
                SetBit(NashvilleConstant.MsgByte3, m_DE_018MerchantType, 0x40, BitNum.bn_018MerchantType);			                    //bit #018 0100 0000                 
                SetBit(NashvilleConstant.MsgByte3, m_DE_019UnknownBit19, 0x20, BitNum.bn_019UnknownBit19);	                            //bit #019 0010 0000	 	
                SetBit(NashvilleConstant.MsgByte3, m_DE_020UnknownBit20, 0x10, BitNum.bn_020UnknownBit20);                              //bit #020 0001 0000 
                SetBit(NashvilleConstant.MsgByte3, m_DE_021UnknownBit21, 0x08, BitNum.bn_021UnknownBit21);			                    //bit #021 0000 1000 
                SetBit(NashvilleConstant.MsgByte3, m_DE_022POSEntryMode, 0x04, BitNum.bn_022POSEntryMode);			                    //bit #022 0000 0100 
                SetBit(NashvilleConstant.MsgByte3, m_DE_023CardSequenceNumber, 0x02, BitNum.bn_023CardSequenceNumber);			        //bit #023 0000 0010 
                SetBit(NashvilleConstant.MsgByte3, m_DE_024NetworkIntID, 0x01, BitNum.bn_024NetworkIntID);			                    //bit #024 0000 0001 

                //********************Index 11 [bit 25 - 32] ************************
                SetBit(NashvilleConstant.MsgByte4, m_DE_025POSConditionCode, 0x80, BitNum.bn_025POSConditionCode);			            //bit #025 1000 0000 
                SetBit(NashvilleConstant.MsgByte4, m_DE_026UnknownBit26, 0x40, BitNum.bn_026UnknownBit26);			                    //bit #026 0100 0000                 
                SetBit(NashvilleConstant.MsgByte4, m_DE_027UnknownBit27, 0x20, BitNum.bn_027UnknownBit27);	                            //bit #027 0010 0000	 	
                SetBit(NashvilleConstant.MsgByte4, m_DE_028UnknownBit28, 0x10, BitNum.bn_028UnknownBit28);                              //bit #028 0001 0000 
                SetBit(NashvilleConstant.MsgByte4, m_DE_029UnknownBit29, 0x08, BitNum.bn_029UnknownBit29);			                    //bit #029 0000 1000 
                SetBit(NashvilleConstant.MsgByte4, m_DE_030UnknownBit30, 0x04, BitNum.bn_030UnknownBit30);			                    //bit #030 0000 0100 
                SetBit(NashvilleConstant.MsgByte4, m_DE_031AcquirerReferenceData, 0x02, BitNum.bn_031AcquirerReferenceData);			//bit #031 0000 0010 
                SetBit(NashvilleConstant.MsgByte4, m_DE_032AcquiringID, 0x01, BitNum.bn_032AcquiringID);                                //bit #032 0000 0001

                //********************Index 12 [bit 33 - 40] ************************
                SetBit(NashvilleConstant.MsgByte5, m_DE_033UnknownBit33, 0x80, BitNum.bn_033UnknownBit33);			                    //bit #033 1000 0000 
                SetBit(NashvilleConstant.MsgByte5, m_DE_034UnknownBit34, 0x40, BitNum.bn_034UnknownBit34);			                    //bit #034 0100 0000                 
                SetBit(NashvilleConstant.MsgByte5, m_DE_035Track2Data, 0x20, BitNum.bn_035Track2Data);	                                //bit #035 0010 0000	 	
                SetBit(NashvilleConstant.MsgByte5, m_DE_036UnknownBit36, 0x10, BitNum.bn_036UnknownBit36);                              //bit #036 0001 0000 
                SetBit(NashvilleConstant.MsgByte5, m_DE_037RetrievalRefNum, 0x08, BitNum.bn_037RetrievalRefNum);			            //bit #037 0000 1000 
                SetBit(NashvilleConstant.MsgByte5, m_DE_038AuthCode, 0x04, BitNum.bn_038AuthCode);			                            //bit #038 0000 0100 
                SetBit(NashvilleConstant.MsgByte5, m_DE_039ResponseCode, 0x02, BitNum.bn_039ResponseCode);			                    //bit #039 0000 0010 
                SetBit(NashvilleConstant.MsgByte5, m_DE_040UnknownBit40, 0x01, BitNum.bn_040UnknownBit40);		                        //bit #040 0000 0001 

                //********************Index 13 [bit 41 - 48] ************************
                SetBit(NashvilleConstant.MsgByte6, m_DE_041CardAcceptorTerminalID, 0x80, BitNum.bn_041CardAcceptorTerminalID);		    //bit #041 1000 0000 
                SetBit(NashvilleConstant.MsgByte6, m_DE_042CardAcceptorMerchantID, 0x40, BitNum.bn_042CardAcceptorMerchantID);		    //bit #042 0100 0000                 
                SetBit(NashvilleConstant.MsgByte6, m_DE_043CardAcceptorNameNLoc, 0x20, BitNum.bn_043CardAcceptorNameNLoc);	            //bit #043 0010 0000	 	
                SetBit(NashvilleConstant.MsgByte6, m_DE_044AdditionalResponseData, 0x10, BitNum.bn_044AdditionalResponseData);          //bit #044 0001 0000 
                SetBit(NashvilleConstant.MsgByte6, m_DE_045Track1Data, 0x08, BitNum.bn_045Track1Data);			                        //bit #045 0000 1000 
                SetBit(NashvilleConstant.MsgByte6, m_DE_046UnknownBit46, 0x04, BitNum.bn_046UnknownBit46);			                    //bit #046 0000 0100 
                SetBit(NashvilleConstant.MsgByte6, m_DE_047UnknownBit47, 0x02, BitNum.bn_047UnknownBit47);			                    //bit #047 0000 0010 
                SetBit(NashvilleConstant.MsgByte6, m_DE_048AdditionalPrivateData, 0x01, BitNum.bn_048AdditionalPrivateData);		    //bit #048 0000 0001

                //********************Index 14 [bit 49 - 56] ************************//	 	 
                SetBit(NashvilleConstant.MsgByte7, m_DE_049TransCurrencyCode, 0x80, BitNum.bn_049TransCurrencyCode);			        //bit #049 1000 0000 
                SetBit(NashvilleConstant.MsgByte7, m_DE_050UnknownBit50, 0x40, BitNum.bn_050UnknownBit50);			                    //bit #050 0100 0000                 
                SetBit(NashvilleConstant.MsgByte7, m_DE_051UnknownBit51, 0x20, BitNum.bn_051UnknownBit51);	                            //bit #051 0010 0000	 	
                SetBit(NashvilleConstant.MsgByte7, m_DE_052PINData, 0x10, BitNum.bn_052PINData);                                        //bit #052 0001 0000 
                SetBit(NashvilleConstant.MsgByte7, m_DE_053UnknownBit53, 0x08, BitNum.bn_053UnknownBit53);			                    //bit #053 0000 1000 
                SetBit(NashvilleConstant.MsgByte7, m_DE_054AdditionalAmts, 0x04, BitNum.bn_054AdditionalAmt);			                //bit #054 0000 0100 
                SetBit(NashvilleConstant.MsgByte7, m_DE_055EMVData, 0x02, BitNum.bn_055EMVData);			                            //bit #055 0000 0010 
                SetBit(NashvilleConstant.MsgByte7, m_DE_056UnknownBit56, 0x01, BitNum.bn_056UnknownBit56);		                        //bit #056 0000 0001

                //********************Index 15 [bit 57 - 64] ************************
                SetBit(NashvilleConstant.MsgByte8, m_DE_057UnknownBit57, 0x80, BitNum.bn_057UnknownBit57);			                    //bit #057 1000 0000 
                SetBit(NashvilleConstant.MsgByte8, m_DE_058UnknownBit58, 0x40, BitNum.bn_058UnknownBit58);			                    //bit #058 0100 0000                 
                SetBit(NashvilleConstant.MsgByte8, m_DE_059MerchantZipCode, 0x20, BitNum.bn_059MerchantZipCode);	                    //bit #059 0010 0000	 	
                SetBit(NashvilleConstant.MsgByte8, m_DE_060AdditionalPOSInfo, 0x10, BitNum.bn_060AdditionalPOSInfo);                    //bit #060 0001 0000 
                SetBit(NashvilleConstant.MsgByte8, m_DE_061UnknownBit61, 0x08, BitNum.bn_061UnknownBit61);			                    //bit #061 0000 1000 
                SetBit(NashvilleConstant.MsgByte8, m_DE_062AdditionalPrivateData, 0x04, BitNum.bn_062AdditionalPrivateData);		    //bit #062 0000 0100 
                SetBitField063(NashvilleConstant.MsgByte8, m_DE_063AdditionalPrivateData, 0x02);		                                //bit #063 0000 0010 
                SetBit(NashvilleConstant.MsgByte8, m_DE_064UnknownBit64, 0x01, BitNum.bn_064UnknownBit64);		                        //bit #064 0000 0001

                #endregion

                #region " Secondary Bit Map "
                if (DataElement.bSecondaryBitMap)
                {
                    dataElementsStartIndex = NashvilleConstant.MsgByteDataSecondary;

                    //********************Index 18 [bit 65 - 72] ************************
                    SetBit(NashvilleConstant.MsgByte9, m_DE_065nknownBit65, 0x80, BitNum.bn_065UnknownBit65);			                //bit #065 1000 0000 
                    SetBit(NashvilleConstant.MsgByte9, m_DE_066UnknownBit66, 0x40, BitNum.bn_066UnknownBit66);			                //bit #066 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte9, m_DE_067UnknownBit67, 0x20, BitNum.bn_067UnknownBit67);	                        //bit #067 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte9, m_DE_068UnknownBit68, 0x10, BitNum.bn_068UnknownBit68);                          //bit #068 0001 0000 
                    SetBit(NashvilleConstant.MsgByte9, m_DE_069UnknownBit69, 0x08, BitNum.bn_069UnknownBit69);			                //bit #069 0000 1000 
                    SetBit(NashvilleConstant.MsgByte9, m_DE_070NetworkManaementInfoCode, 0x04, BitNum.bn_070NetworkManagementInfoCode);	//bit #070 0000 0100 
                    SetBit(NashvilleConstant.MsgByte9, m_DE_071UnknownBit71, 0x02, BitNum.bn_071UnknownBit71);			                //bit #071 0000 0010 
                    SetBit(NashvilleConstant.MsgByte9, m_DE_072UnknownBit72, 0x01, BitNum.bn_072UnknownBit72);		                    //bit #072 0000 0001 

                    //********************Index 19 [bit 73 - 80] ************************
                    SetBit(NashvilleConstant.MsgByte10, m_DE_073UnknownBit73, 0x80, BitNum.bn_073UnknownBit73);			                //bit #073 1000 0000 
                    SetBit(NashvilleConstant.MsgByte10, m_DE_074UnknownBit74, 0x40, BitNum.bn_074UnknownBit74);			                //bit #074 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte10, m_DE_075UnknownBit75, 0x20, BitNum.bn_075UnknownBit75);	                        //bit #075 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte10, m_DE_076UnknownBit76, 0x10, BitNum.bn_076UnknownBit76);                          //bit #076 0001 0000 
                    SetBit(NashvilleConstant.MsgByte10, m_DE_077UnknownBit77, 0x08, BitNum.bn_077UnknownBit77);			                //bit #077 0000 1000 
                    SetBit(NashvilleConstant.MsgByte10, m_DE_078UnknownBit78, 0x04, BitNum.bn_078UnknownBit78);			                //bit #078 0000 0100 
                    SetBit(NashvilleConstant.MsgByte10, m_DE_079UnknownBit79, 0x02, BitNum.bn_079UnknownBit79);			                //bit #079 0000 0010 
                    SetBit(NashvilleConstant.MsgByte10, m_DE_080UnknownBit80, 0x01, BitNum.bn_080UnknownBit80);		                    //bit #080 0000 0001 

                    //********************Index 20 [bit 81 - 88] ************************
                    SetBit(NashvilleConstant.MsgByte11, m_DE_081UnknownBit81, 0x80, BitNum.bn_081UnknownBit81);			                //bit #081 1000 0000 
                    SetBit(NashvilleConstant.MsgByte11, m_DE_082UnknownBit82, 0x40, BitNum.bn_082UnknownBit82);			                //bit #082 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte11, m_DE_083UnknownBit83, 0x20, BitNum.bn_083UnknownBit83);	                        //bit #083 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte11, m_DE_084UnknownBit84, 0x10, BitNum.bn_084UnknownBit84);                          //bit #084 0001 0000 
                    SetBit(NashvilleConstant.MsgByte11, m_DE_085UnknownBit85, 0x08, BitNum.bn_085UnknownBit85);			                //bit #085 0000 1000 
                    SetBit(NashvilleConstant.MsgByte11, m_DE_086UnknownBit86, 0x04, BitNum.bn_086UnknownBit86);			                //bit #086 0000 0100 
                    SetBit(NashvilleConstant.MsgByte11, m_DE_087UnknownBit87, 0x02, BitNum.bn_087UnknownBit87);			                //bit #087 0000 0010 
                    SetBit(NashvilleConstant.MsgByte11, m_DE_088UnknownBit88, 0x01, BitNum.bn_088UnknownBit88);		                    //bit #088 0000 0001

                    //********************Index 21 [bit 89 - 96] ************************
                    SetBit(NashvilleConstant.MsgByte12, m_DE_089UnknownBit89, 0x80, BitNum.bn_089UnknownBit89);			                //bit #089 1000 0000 
                    SetBit(NashvilleConstant.MsgByte12, m_DE_090UnknownBit90, 0x40, BitNum.bn_090UnknownBit90);			                //bit #090 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte12, m_DE_091UnknownBit91, 0x20, BitNum.bn_091UnknownBit91);	                        //bit #091 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte12, m_DE_092UnknownBit92, 0x10, BitNum.bn_092UnknownBit92);                          //bit #092 0001 0000 
                    SetBit(NashvilleConstant.MsgByte12, m_DE_093ResponseIndicator, 0x08, BitNum.bn_093ResponseIndicator);			    //bit #093 0000 1000 
                    SetBit(NashvilleConstant.MsgByte12, m_DE_094UnknownBit94, 0x04, BitNum.bn_094UnknownBit94);			                //bit #094 0000 0100 
                    SetBit(NashvilleConstant.MsgByte12, m_DE_095UnknownBit95, 0x02, BitNum.bn_095UnknownBit95);			                //bit #095 0000 0010 
                    SetBit(NashvilleConstant.MsgByte12, m_DE_096KeyManagementData, 0x01, BitNum.bn_096KeyManagementData);		        //bit #096 0000 0001

                    //********************Index 22 [bit 97 - 104] ************************
                    SetBit(NashvilleConstant.MsgByte13, m_DE_097UnknownBit97, 0x80, BitNum.bn_097UnknownBit97);			                //bit #097 1000 0000 
                    SetBit(NashvilleConstant.MsgByte13, m_DE_098UnknownBit98, 0x40, BitNum.bn_098UnknownBit98);			                //bit #098 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte13, m_DE_099UnknownBit99, 0x20, BitNum.bn_099UnknownBit99);	                        //bit #099 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte13, m_DE_100ReceivingInstIDCode, 0x10, BitNum.bn_100ReceivingInstIDCode);            //bit #100 0001 0000 
                    SetBit(NashvilleConstant.MsgByte13, m_DE_101UnknownBit101, 0x08, BitNum.bn_101UnknownBit101);			            //bit #101 0000 1000 
                    SetBit(NashvilleConstant.MsgByte13, m_DE_102UnknownBit102, 0x04, BitNum.bn_102UnknownBit102);			            //bit #102 0000 0100 
                    SetBit(NashvilleConstant.MsgByte13, m_DE_103UnknownBit103, 0x02, BitNum.bn_103UnknownBit103);			            //bit #103 0000 0010 
                    SetBit(NashvilleConstant.MsgByte13, m_DE_104UnknownBit104, 0x01, BitNum.bn_104UnknownBit104);		                //bit #104 0000 0001

                    //********************Index 23 [bit 105 - 112] ************************
                    SetBit(NashvilleConstant.MsgByte14, m_DE_105UnknownBit105, 0x80, BitNum.bn_105UnknownBit105);			            //bit #105 1000 0000 
                    SetBit(NashvilleConstant.MsgByte14, m_DE_106UnknownBit106, 0x40, BitNum.bn_106UnknownBit106);			            //bit #106 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte14, m_DE_107UnknownBit107, 0x20, BitNum.bn_107UnknownBit107);	                    //bit #107 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte14, m_DE_108UnknownBit108, 0x10, BitNum.bn_108UnknownBit108);                        //bit #108 0001 0000 
                    SetBit(NashvilleConstant.MsgByte14, m_DE_109UnknownBit109, 0x08, BitNum.bn_109UnknownBit109);			            //bit #109 0000 1000 
                    SetBit(NashvilleConstant.MsgByte14, m_DE_110UnknownBit110, 0x04, BitNum.bn_110UnknownBit110);			            //bit #110 0000 0100 
                    SetBit(NashvilleConstant.MsgByte14, m_DE_111UnknownBit111, 0x02, BitNum.bn_111UnknownBit111);			            //bit #111 0000 0010 
                    SetBit(NashvilleConstant.MsgByte14, m_DE_112UnknownBit112, 0x01, BitNum.bn_112UnknownBit112);		                //bit #112 0000 0001

                    //********************Index 24 [bit 113 - 120] ************************
                    SetBit(NashvilleConstant.MsgByte15, m_DE_113UnknownBit113, 0x80, BitNum.bn_113UnknownBit113);			            //bit #113 1000 0000 
                    SetBit(NashvilleConstant.MsgByte15, m_DE_114UnknownBit114, 0x40, BitNum.bn_114UnknownBit114);			            //bit #114 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte15, m_DE_115UnknownBit115, 0x20, BitNum.bn_115UnknownBit115);	                    //bit #115 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte15, m_DE_116UnknownBit116, 0x10, BitNum.bn_116UnknownBit116);                       //bit #116 0001 0000 
                    SetBit(NashvilleConstant.MsgByte15, m_DE_117UnknownBit117, 0x08, BitNum.bn_117UnknownBit117);			            //bit #117 0000 1000 
                    SetBit(NashvilleConstant.MsgByte15, m_DE_118UnknownBit118, 0x04, BitNum.bn_118UnknownBit118);			            //bit #118 0000 0100 
                    SetBit(NashvilleConstant.MsgByte15, m_DE_119UnknownBit119, 0x02, BitNum.bn_119UnknownBit119);			            //bit #119 0000 0010 
                    SetBit(NashvilleConstant.MsgByte15, m_DE_120UnknownBit120, 0x01, BitNum.bn_120UnknownBit120);		                //bit #120 0000 0001

                    //********************Index 25 [bit 121 - 128] ************************
                    SetBit(NashvilleConstant.MsgByte16, m_DE_121UnknownBit121, 0x80, BitNum.bn_121UnknownBit121);			            //bit #121 1000 0000 
                    SetBit(NashvilleConstant.MsgByte16, m_DE_122UnknownBit122, 0x40, BitNum.bn_122UnknownBit122);			            //bit #122 0100 0000                 
                    SetBit(NashvilleConstant.MsgByte16, m_DE_123UnknownBit123, 0x20, BitNum.bn_123UnknownBit123);	                    //bit #123 0010 0000	 	
                    SetBit(NashvilleConstant.MsgByte16, m_DE_124UnknownBit124, 0x10, BitNum.bn_124UnknownBit124);                       //bit #124 0001 0000 
                    SetBit(NashvilleConstant.MsgByte16, m_DE_125UnknownBit125, 0x08, BitNum.bn_125UnknownBit125);			            //bit #125 0000 1000 
                    SetBit(NashvilleConstant.MsgByte16, m_DE_126UnknownBit126, 0x04, BitNum.bn_126UnknownBit126);			            //bit #126 0000 0100 
                    SetBit(NashvilleConstant.MsgByte16, m_DE_127UnknownBit127, 0x02, BitNum.bn_127UnknownBit127);			            //bit #127 0000 0010 
                    SetBit(NashvilleConstant.MsgByte16, m_DE_128UnknownBit128, 0x01, BitNum.bn_128UnknownBit128);		                //bit #128 0000 0001
                }
                #endregion

                int currentIndex = dataElementsStartIndex;

                foreach (KeyValuePair<BitNum, byte[]> kvp in requestMap)
                {
                    for (int i = 0; i < kvp.Value.Length; i++)
                        cTransRequest[currentIndex + i] = kvp.Value[i];

                    currentIndex += kvp.Value.Length;
                }

                // set transaction length here;
                // note: at this point cTransRequest.Length includes the 
                // 4 byte header + 2 byte length indicator + 2 byte MTI + length of the data elements
                // for the 2 byte length indicator we only need to include the 2 byte MTI + length of data elements
                // therefore we subtract 6 from the length of cTransRequest.Length
                // see function InitalizeBitPattern() for header initialization

                // HEADER LENGTH          4
                // LENGTH INDICATOR       2
                // MTI                    2
                // PRIMARY/SECONDARY BM   8 OR 16
                // DATA ELEMENTS LENGTH XXX (dataElementsStartIndex - currentIndex)
                // TRAILER LENGTH          4
                // ----------------------------------------------------------------
                //                       20 + XXX OR 28 + XXX

                // length of the data elements only
                int dataElementLength = currentIndex - dataElementsStartIndex;

                // 4 is the header length; 2 is the length indicator; this is the value we 
                // store for the 2 byte length indicator at positions cTransRequest[4-5]
                int messageLengthIndicator = (dataElementsStartIndex - 4 - 2) + dataElementLength;

                cTransRequest[4] = (byte)(messageLengthIndicator / 256);
                cTransRequest[5] = (byte)(messageLengthIndicator % 256);

                // 4 BYTE TRAILER: CONSTANT VALUE DO NOT CHANGE!!!
                cTransRequest[currentIndex++] = 0x03;
                cTransRequest[currentIndex++] = 0x46;
                cTransRequest[currentIndex++] = 0x44;
                cTransRequest[currentIndex++] = 0x03;

                // this is the total length of the request from HEADER TO TRAILER
                requestLen = dataElementsStartIndex + dataElementLength + 4;  // 4 is the length of the trailer
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogEvent("SetbitMap string--> " + ex.Message);
            }
            finally
            {
                //Monitor.Exit(reqLock);
            }
        }

        private int GetRequestLength()
        {
            int length = 0;

            for (int i = 1; i < 129; i++)
            {
                BitNum Current = (BitNum)i;

                if (requestMap.ContainsKey(Current))
                    length += requestMap[Current].Length;
            }

            return length;
        }

        private void setFieldResponse(int index, ref string strdata, DESize length, byte checkbit, BitNum bitnum)
        {
            try
            {
                if ((cTransResponse[index] & checkbit) == checkbit)
                {
                    int iLength = (int)length;
                    bool isBCD = bcdMap[bitnum];
                    byte[] data = null;

                    if (isBCD) //unpacked
                    {
                        int lenOfPackedData = iLength / 2;
                        data = new byte[lenOfPackedData];
                        for (int i = 0; i < lenOfPackedData; i++)
                        {
                            data[i] = cTransResponse[ResponseBytePointer + i];
                        }
                        strdata = m_Nashvilleutil.unPackedByte(data);
                        ResponseBytePointer += lenOfPackedData;
                    }
                    else //convert from EBCDIC code to ASCII code 
                    {
                        data = new byte[iLength];

                        for (int i = 0; i < iLength; i++)
                        {
                            data[i] = cTransResponse[ResponseBytePointer + i];
                        }

                        strdata = m_Nashvilleutil.ByteArray2String(iLength, data);
                        ResponseBytePointer += iLength;
                    }

                    if (bitnum == BitNum.bn_039ResponseCode)
                        NashvilleLogger.LogInputDataElements(bitnum, (strdata + ": " + Util.GetConfigValue(filePath, m_DE_039ResponseCode)));
                    else
                        NashvilleLogger.LogInputDataElements(bitnum, strdata);
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogEvent("setFieldResponse string--> " + bitnum + "-->" + ex.Message);
            }
        }

        private void setFieldResponse(int index, ref VarDataElement strdata, byte checkbit, BitNum bitnum, Format VarLen)
        {
            try
            {
                if ((cTransResponse[index] & checkbit) == checkbit)
                {
                    byte[] data = null;
                    bool isBCD = bcdMap[bitnum];

                    int lenOfPackedData = 0;
                    byte[] length = null;

                    if (isBCD) //unpacked
                    {
                        if (VarLen == Format.LLVAR)
                        {
                            length = new byte[1];
                            length[0] = cTransResponse[ResponseBytePointer++];
                            lenOfPackedData = Int32.Parse(m_Nashvilleutil.unPackedByte(length));
                        }                        

                        if (lenOfPackedData % 2 == 1)
                            lenOfPackedData = lenOfPackedData / 2 + 1;
                        else
                            lenOfPackedData = lenOfPackedData / 2;

                        data = new byte[lenOfPackedData];
                        for (int i = 0; i < lenOfPackedData; i++)
                        {                            
                            data[i] = cTransResponse[ResponseBytePointer + i];
                        }

                        strdata.Name = m_Nashvilleutil.unPackedByte(data);
                        strdata.Size = strdata.Name.Length.ToString();
                        
                        ResponseBytePointer += lenOfPackedData;
                    }
                    else //convert from EBCDIC code to ASCII code 
                    {
                        if (VarLen == Format.LLVAR)
                        {
                            length = new byte[1];
                            length[0] = cTransResponse[ResponseBytePointer++];
                            lenOfPackedData = Int32.Parse(m_Nashvilleutil.unPackedByte(length));
                        }
                        else
                        {
                            length = new byte[2];
                            length[0] = cTransResponse[ResponseBytePointer++];
                            length[1] = cTransResponse[ResponseBytePointer++];
                            lenOfPackedData = Int32.Parse(m_Nashvilleutil.unPackedByte(length));
                        }

                        if (lenOfPackedData % 2 == 1)
                            lenOfPackedData = lenOfPackedData / 2 + 1;
                        else
                            lenOfPackedData = lenOfPackedData / 2;

                        data = new byte[lenOfPackedData];

                        for (int i = 0; i < lenOfPackedData; i++)
                        {                            
                            data[i] = cTransResponse[ResponseBytePointer + i];
                        }
                        
                        strdata.Name = m_Nashvilleutil.ByteArray2String(lenOfPackedData, data);
                        strdata.Size = strdata.Name.Length.ToString();
                        
                        ResponseBytePointer += lenOfPackedData;
                    }
                    NashvilleLogger.LogInputDataElements(bitnum, strdata.Name, strdata.Size);
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogEvent("setFieldResponse VarDataElement--> " + bitnum + ex.Message);
            }
        }

        private void setFieldResponseField063(int index, ref byte[] strdata, byte checkbit, BitNum bitnum)
        {
            try
            {
                if ((cTransResponse[index] & checkbit) == checkbit)
                {
                    int lenOfPackedData = 0;

                    byte[] length = new byte[2];
                    length[0] = cTransResponse[ResponseBytePointer++];
                    length[1] = cTransResponse[ResponseBytePointer++];

                    lenOfPackedData = Int32.Parse(m_Nashvilleutil.unPackedByte(length));

                    strdata = new byte[lenOfPackedData];

                    for (int i = 0; i < lenOfPackedData; i++)
                    {
                        strdata[i] = cTransResponse[ResponseBytePointer + i];
                    }

                    this.ProcessField063Tables(this.ParseField063Tables(strdata));
                    
                    ResponseBytePointer += lenOfPackedData;                    
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogEvent("setFieldResponse VarDataElement--> " + bitnum + ex.Message);
            }
        }

        private void setFieldResponseErr(int index, byte checkbit, BitNum bitnum)
        {
            try
            {
                if ((cTransResponse[index] & checkbit) == checkbit)
                {
                    NashvilleLogger.LogEvent("Error: bit " + Convert.ToString(bitnum) + "is toggled on ???");
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogEvent("setFieldResponseErr --> " + ex.Message);
            }
        }

        protected internal string ResponseSystemTraceAudit
        {
            get { return DE_011SystemsTraceAuditNum; }
        }

        protected internal string getTableFromField63(byte[] field, string table)
        {
            Dictionary<string,string> tables =  this.ParseField063Tables(field);
            string returnTable = string.Empty;
            foreach (KeyValuePair<string, string> kvp in tables)
            {
                if(table == kvp.Key)
                {
                    returnTable = kvp.Value;
                    break;
                }
            }

            return returnTable;
        }

        protected internal bool setTransactionMsgResponse(char type)
        {
            try
            {
                Monitor.Enter(reqLock);

                NashvilleLogger.LogEvent("************************************************************************");
                if (!type.Equals('D'))
                    NashvilleLogger.LogEvent("TransID: " + m_inputInfo.TransID + ", Data Received at:" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss:fff ") + responseLen.ToString() + " bytes - type: " + type);
                else
                    NashvilleLogger.LogEvent("TransID: " + type.ToString() + ", Data Received at:" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss:fff ") + responseLen.ToString() + " bytes");

                bResponse = true;
                bool bUsingSecondaryBitMap = false;

                ResponseBytePointer = NashvilleConstant.MsgByteDataPrimary;	//	the first data char indicates only first 8 bytes are set (10+8)				 	

                InitializeDataElements();

                //Check for Secondary Bit Map	//bit #1 1000 0000	
                byte checkbit = 0x80;

                if ((cTransResponse[NashvilleConstant.MsgByte1] & checkbit) == checkbit)
                {
                    bUsingSecondaryBitMap = true;
                    //Secondary Bitmap is true. So, we have all 16 bytes set	
                    ResponseBytePointer = NashvilleConstant.MsgByteDataSecondary;	//	shift to the first char... 
                }

                //********************Index 10 [bit 1 - 8] ************************                
                setFieldResponse(NashvilleConstant.MsgByte1, ref m_DE_002PrimaryAccountNum, 0x40, BitNum.bn_002PrimaryAccountNum, Format.LLVAR);                                                //bit #2 0100 0000                 
                setFieldResponse(NashvilleConstant.MsgByte1, ref m_DE_003ProcessingCode, DESize.ds_003ProcessingCode, 0x20, BitNum.bn_003ProcessingCode);                                       //bit #3 0010 0000                
                setFieldResponse(NashvilleConstant.MsgByte1, ref m_DE_004TransactionAmt, DESize.ds_004TransactionAmt, 0x10, BitNum.bn_004TransactionAmt);                                       //bit #4 0001 0000                
                setFieldResponse(NashvilleConstant.MsgByte1, ref m_DE_005UnknownBit5, DESize.ds_005UnknownBit5, 0x08, BitNum.bn_005UnknownBit5);                                               //bit #5 0000 1000		 		 			
                setFieldResponse(NashvilleConstant.MsgByte1, ref m_DE_006UnknownBit6, DESize.ds_006UnknownBit6, 0x04, BitNum.bn_006UnknownBit6);                                                //bit #6 0000 0100		 	
                setFieldResponse(NashvilleConstant.MsgByte1, ref m_DE_007TransmissionDateNTime, DESize.ds_007TransmissionDateNTime, 0x02, BitNum.bn_007TransmissionDateNTime);                  //bit #7 0000 0010
                setFieldResponse(NashvilleConstant.MsgByte1, ref m_DE_008UnknownBit8, DESize.ds_008UnknownBit8, 0x01, BitNum.bn_008UnknownBit8);                                                //bit #8 0000 0001		 		
                //********************Index 11 [bit 9 - 16] ************************
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_009UnknownBit9, DESize.ds_009UnknownBit9, 0x80, BitNum.bn_009UnknownBit9);                                                //bit #9 1000 0000		
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_010UnknownBit10, DESize.ds_010UnknownBit10, 0x40, BitNum.bn_010UnknownBit10);                                             //bit #10 0100 0000		 
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_011SystemsTraceAuditNum, DESize.ds_011SystemsTraceAuditNum, 0x20, BitNum.bn_011SystemsTraceAuditNum);                     //bit #11 0010 0000	
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_012TransmissionLocalDateNTime, DESize.ds_012TransmissionLocalDateNTime, 0x10, BitNum.bn_012TransmissionLocalDateNTime);   //bit #12 0001 0000
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_013DateLocalTrans, DESize.ds_013DateLocalTrans, 0x08, BitNum.bn_013DateLocalTrans);                                       //bit #13 0000 1000
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_014ExpirationDate, DESize.ds_014ExpirationDate, 0x04, BitNum.bn_014ExpirationDate);                                       //bit #14 0000 0100
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_015UnknownBit15, DESize.ds_015UnknownBit15, 0x02, BitNum.bn_015UnknownBit15);                                             //bit #15 0000 0010
                setFieldResponse(NashvilleConstant.MsgByte2, ref m_DE_016UnknownBit16, DESize.ds_016UnknownBit16, 0x01, BitNum.bn_016UnknownBit16);                                             //bit #16 0000 0001		 
                //********************Index 12 [bit 17 - 24] ************************
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_017UnknownBit17, DESize.ds_017UnknownBit17, 0x80, BitNum.bn_017UnknownBit17);                                             //bit #17 1000 0000		 
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_018MerchantType, DESize.ds_018MerchantType, 0x40, BitNum.bn_018MerchantType);                                             //bit #18 0100 0000	
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_019UnknownBit19, DESize.ds_019UnknownBit19, 0x20, BitNum.bn_019UnknownBit19);                                             //bit #19 0010 0000
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_020UnknownBit20, DESize.ds_020UnknownBit20, 0x10, BitNum.bn_020UnknownBit20);                                             //bit #20 0001 0000		  
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_021UnknownBit21, DESize.ds_021UnknownBit21, 0x08, BitNum.bn_021UnknownBit21);                                             //bit #21 0000 1000		 
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_022POSEntryMode, DESize.ds_022POSEntryMode, 0x04, BitNum.bn_022POSEntryMode);                                             //bit #22 0000 0100
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_023CardSequenceNumber, DESize.ds_023CardSequenceNumber, 0x02, BitNum.bn_023CardSequenceNumber);                           //bit #23 0000 0010                
                setFieldResponse(NashvilleConstant.MsgByte3, ref m_DE_024NetworkIntID, DESize.ds_024NetworkIntID, 0x01, BitNum.bn_024NetworkIntID);                                             //bit #24 0000 0001		  
                //********************Index 13 [bit 25 - 32] ************************
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_025POSConditionCode, DESize.ds_025POSConditionCode, 0x80, BitNum.bn_025POSConditionCode);                                 //bit #25 1000 0000	
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_026UnknownBit26, DESize.ds_026UnknownBit26, 0x40, BitNum.bn_026UnknownBit26);                                             //bit #26 0100 0000		 
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_027UnknownBit27, DESize.ds_027UnknownBit27, 0x20, BitNum.bn_027UnknownBit27);                                             //bit #27 0010 0000		 
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_028UnknownBit28, DESize.ds_028UnknownBit28, 0x10, BitNum.bn_028UnknownBit28);                                             //bit #28 0001 0000	
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_029UnknownBit29, DESize.ds_029UnknownBit29, 0x08, BitNum.bn_029UnknownBit29);                                             //bit #29 0000 1000		 
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_030UnknownBit30, DESize.ds_030UnknownBit30, 0x04, BitNum.bn_030UnknownBit30);                                             //bit #30 0000 0100		 
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_031AcquirerReferenceData, 0x02, BitNum.bn_031AcquirerReferenceData, Format.LLVAR);                                        //bit #31 0000 0010		 
                setFieldResponse(NashvilleConstant.MsgByte4, ref m_DE_032AcquiringID, 0x01, BitNum.bn_032AcquiringID, Format.LLVAR);                                                            //bit #32 0000 0001
                //********************Index 14 [bit 33 - 40] ************************
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_033UnknownBit33, DESize.ds_033UnknownBit33, 0x80, BitNum.bn_033UnknownBit33);                                             //bit #33 1000 0000		 
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_034UnknownBit34, DESize.ds_034UnknownBit34, 0x40, BitNum.bn_034UnknownBit34);                                             //bit #34 0100 0000		 
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_035Track2Data, 0x20, BitNum.bn_035Track2Data, Format.LLVAR);                                                              //bit #35 0010 0000
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_036UnknownBit36, DESize.ds_036UnknownBit36, 0x10, BitNum.bn_036UnknownBit36);                                             //bit #36 0001 0000		 
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_037RetrievalRefNum, DESize.ds_037RetrievalRefNum, 0x08, BitNum.bn_037RetrievalRefNum);                                    //bit #37 0000 1000
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_038AuthCode, DESize.ds_038AuthCode, 0x04, BitNum.bn_038AuthCode);                                                         //bit #38 0000 0100                
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_039ResponseCode, DESize.ds_039ResponseCode, 0x02, BitNum.bn_039ResponseCode);                                             //bit #39 0000 0010                
                setFieldResponse(NashvilleConstant.MsgByte5, ref m_DE_040UnknownBit40, DESize.ds_040UnknownBit40, 0x01, BitNum.bn_040UnknownBit40);                                             //bit #40 0000 0001
                //********************Index 15 [bit 41 - 48] ************************
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_041CardAcceptorTerminalID, DESize.ds_041CardAcceptorTerminalID, 0x80, BitNum.bn_041CardAcceptorTerminalID);               //bit #41 1000 0000	
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_042CardAcceptorMerchantID, DESize.ds_042CardAcceptorMerchantID, 0x40, BitNum.bn_042CardAcceptorMerchantID);               //bit #42 0100 0000
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_043CardAcceptorNameNLoc, DESize.ds_043CardAcceptorNameNLoc, 0x20, BitNum.bn_043CardAcceptorNameNLoc);                     //bit #43 0010 0000
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_044AdditionalResponseData, 0x10, BitNum.bn_044AdditionalResponseData, Format.LLLVAR);                                      //bit #44 0001 0000
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_045Track1Data, 0x08, BitNum.bn_045Track1Data, Format.LLVAR);                                                              //bit #45 0000 1000
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_046UnknownBit46, DESize.ds_046UnknownBit46, 0x04, BitNum.bn_046UnknownBit46);                                             //bit #46 0000 0100		 
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_047UnknownBit47, DESize.ds_047UnknownBit47, 0x02, BitNum.bn_047UnknownBit47);                                             //bit #47 0000 0010		 
                setFieldResponse(NashvilleConstant.MsgByte6, ref m_DE_048AdditionalPrivateData, 0x01, BitNum.bn_048AdditionalPrivateData, Format.LLLVAR);                                       //bit #48 0000 0001	
                //********************Index 16 [bit 49 - 56] ************************
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_049TransCurrencyCode, DESize.ds_049TransCurrencyCode, 0x80, BitNum.bn_049TransCurrencyCode);                              //bit #49 1000 0000
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_050UnknownBit50, DESize.ds_050UnknownBit50, 0x40, BitNum.bn_050UnknownBit50);                                             //bit #50 0100 0000
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_051UnknownBit51, DESize.ds_051UnknownBit51, 0x20, BitNum.bn_051UnknownBit51);                                             //bit #51 0010 0000		  
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_052PINData, DESize.ds_052PINData, 0x10, BitNum.bn_052PINData);                                                            //bit #52 0001 0000
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_053UnknownBit53, DESize.ds_053UnknownBit53, 0x08, BitNum.bn_053UnknownBit53);                                             //bit #53 0000 1000		                
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_054AdditionalAmts, 0x04, BitNum.bn_054AdditionalAmt, Format.LLLVAR);                                                      //bit #54 0000 0100
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_055EMVData, 0x02, BitNum.bn_055EMVData, Format.LLLVAR);                                                                   //bit #55 0000 0010		 
                setFieldResponse(NashvilleConstant.MsgByte7, ref m_DE_056UnknownBit56, DESize.ds_056UnknownBit56, 0x01, BitNum.bn_056UnknownBit56);                                             //bit #56 0000 0001		 
                //********************Index 17 [bit 57 - 64] ************************
                setFieldResponse(NashvilleConstant.MsgByte8, ref m_DE_057UnknownBit57, DESize.ds_057UnknownBit57, 0x80, BitNum.bn_057UnknownBit57);                                             //bit #57 1000 0000		 
                setFieldResponse(NashvilleConstant.MsgByte8, ref m_DE_058UnknownBit58, DESize.ds_058UnknownBit58, 0x40, BitNum.bn_058UnknownBit58);                                             //bit #58 0100 0000
                setFieldResponse(NashvilleConstant.MsgByte8, ref m_DE_059MerchantZipCode, 0x20, BitNum.bn_059MerchantZipCode, Format.LLVAR);                                                    //bit #59 0010 0000 
                setFieldResponse(NashvilleConstant.MsgByte8, ref m_DE_060AdditionalPOSInfo, DESize.ds_060AdditionalPOSInfo, 0x10, BitNum.bn_060AdditionalPOSInfo);                              //bit #60 0001 0000
                setFieldResponse(NashvilleConstant.MsgByte8, ref m_DE_061UnknownBit61, DESize.ds_061UnknownBit61, 0x08, BitNum.bn_061UnknownBit61);                                             //bit #61 0000 1000
                setFieldResponse(NashvilleConstant.MsgByte8, ref m_DE_062AdditionalPrivateData, DESize.ds_062AdditionalPrivateData, 0x04, BitNum.bn_062AdditionalPrivateData);                  //bit #62 0000 0100		 
                setFieldResponseField063(NashvilleConstant.MsgByte8, ref m_DE_063AdditionalPrivateData, 0x02, BitNum.bn_063AdditionalPrivateData);                  //bit #63 0000 0010		 
                setFieldResponse(NashvilleConstant.MsgByte8, ref m_DE_064UnknownBit64, DESize.ds_064UnknownBit64, 0x01, BitNum.bn_064UnknownBit64);//bit #64 0000 0001		 
                //********************Index 18 [bit 65 - 72] ************************
                if (bUsingSecondaryBitMap)
                {
                    //bit #65 1000 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_065nknownBit65, DESize.ds_065UnknownBit65, 0x80, BitNum.bn_065UnknownBit65);
                    //bit #66 0100 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_066UnknownBit66, DESize.ds_066UnknownBit66, 0x40, BitNum.bn_066UnknownBit66);
                    //bit #67 0010 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_067UnknownBit67, DESize.ds_067UnknownBit67, 0x20, BitNum.bn_067UnknownBit67);
                    //bit #68 0001 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_068UnknownBit68, DESize.ds_068UnknownBit68, 0x10, BitNum.bn_068UnknownBit68);
                    //bit #69 0000 1000		  
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_069UnknownBit69, DESize.ds_069UnknownBit69, 0x08, BitNum.bn_069UnknownBit69);
                    //bit #70 0000 0100
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_070NetworkManaementInfoCode, DESize.ds_070NetworkManagementInfoCode, 0x04, BitNum.bn_070NetworkManagementInfoCode);
                    //bit #71 0000 0010		 
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_071UnknownBit71, DESize.ds_071UnknownBit71, 0x02, BitNum.bn_071UnknownBit71);
                    //bit #72 0000 0001		 
                    setFieldResponse(NashvilleConstant.MsgByte9, ref m_DE_072UnknownBit72, DESize.ds_072UnknownBit72, 0x01, BitNum.bn_072UnknownBit72);

                    //*****************Index 19 [bit 73 - 80] ************************
                    //bit #73 1000 0001		 
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_073UnknownBit73, DESize.ds_073UnknownBit73, 0x80, BitNum.bn_073UnknownBit73);
                    //bit #74 0100 0000
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_074UnknownBit74, DESize.ds_074UnknownBit74, 0x40, BitNum.bn_074UnknownBit74);
                    //bit #75 0010 0000
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_075UnknownBit75, DESize.ds_075UnknownBit75, 0x20, BitNum.bn_075UnknownBit75);
                    //bit #76 0001 0000
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_076UnknownBit76, DESize.ds_076UnknownBit76, 0x10, BitNum.bn_076UnknownBit76);
                    //bit #77 0000 1000
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_077UnknownBit77, DESize.ds_077UnknownBit77, 0x08, BitNum.bn_077UnknownBit77);
                    //bit #78 0000 0100
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_078UnknownBit78, DESize.ds_078UnknownBit78, 0x04, BitNum.bn_078UnknownBit78);
                    //bit #79 0000 0010
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_079UnknownBit79, DESize.ds_079UnknownBit79, 0x02, BitNum.bn_079UnknownBit79);
                    //bit #80 0000 0001
                    setFieldResponse(NashvilleConstant.MsgByte10, ref m_DE_080UnknownBit80, DESize.ds_080UnknownBit80, 0x01, BitNum.bn_080UnknownBit80);

                    //*****************Index 20 [bit 81 - 88] ************************
                    //bit #81 1000 0000
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_081UnknownBit81, DESize.ds_081UnknownBit81, 0x80, BitNum.bn_081UnknownBit81);
                    //bit #82 0100 0000
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_082UnknownBit82, DESize.ds_082UnknownBit82, 0x40, BitNum.bn_082UnknownBit82);
                    //bit #83 0010 0000
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_083UnknownBit83, DESize.ds_083UnknownBit83, 0x20, BitNum.bn_083UnknownBit83);
                    //bit #84 0001 0000
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_084UnknownBit84, DESize.ds_084UnknownBit84, 0x10, BitNum.bn_084UnknownBit84);
                    //bit #85 0000 1000
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_085UnknownBit85, DESize.ds_085UnknownBit85, 0x08, BitNum.bn_085UnknownBit85);
                    //bit #86 0000 0100
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_086UnknownBit86, DESize.ds_086UnknownBit86, 0x04, BitNum.bn_086UnknownBit86);
                    //bit #87 0000 0010
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_087UnknownBit87, DESize.ds_087UnknownBit87, 0x02, BitNum.bn_087UnknownBit87);
                    //bit #88 0000 0001
                    setFieldResponse(NashvilleConstant.MsgByte11, ref m_DE_088UnknownBit88, DESize.ds_088UnknownBit88, 0x01, BitNum.bn_088UnknownBit88);

                    //*****************Index 21 [bit 89 - 96] ************************
                    //bit #89 1000 0000
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_089UnknownBit89, DESize.ds_089UnknownBit89, 0x80, BitNum.bn_089UnknownBit89);
                    //bit #90 0100 0000                    
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_090UnknownBit90, DESize.ds_090UnknownBit90, 0x40, BitNum.bn_090UnknownBit90);
                    //bit #91 0010 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_091UnknownBit91, DESize.ds_091UnknownBit91, 0x20, BitNum.bn_091UnknownBit91);
                    //bit #92 0001 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_092UnknownBit92, DESize.ds_092UnknownBit92, 0x10, BitNum.bn_092UnknownBit92);
                    //bit #93 0000 1000		 
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_093ResponseIndicator, DESize.ds_093ResponseIndicator, 0x08, BitNum.bn_093ResponseIndicator);
                    //bit #94 0000 0100	 
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_094UnknownBit94, DESize.ds_094UnknownBit94, 0x04, BitNum.bn_094UnknownBit94);
                    //bit #95 0000 0010		 
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_095UnknownBit95, DESize.ds_095UnknownBit95, 0x02, BitNum.bn_095UnknownBit95);
                    //bit #96 0000 0001
                    setFieldResponse(NashvilleConstant.MsgByte12, ref m_DE_096KeyManagementData, 0x01, BitNum.bn_096KeyManagementData, Format.LLVAR);

                    //*****************Index 22 [bit 97 - 104] ************************
                    //bit #97 1000 0000
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_097UnknownBit97, DESize.ds_097UnknownBit97, 0x80, BitNum.bn_097UnknownBit97);
                    //bit #98 0100 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_098UnknownBit98, DESize.ds_098UnknownBit98, 0x40, BitNum.bn_098UnknownBit98);
                    //bit #99 0010 0000
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_099UnknownBit99, DESize.ds_099UnknownBit99, 0x20, BitNum.bn_099UnknownBit99);
                    //bit #100 0001 0000
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_100ReceivingInstIDCode, 0x10, BitNum.bn_100ReceivingInstIDCode, Format.LLVAR);
                    //bit #101 0000 1000	 
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_101UnknownBit101, DESize.ds_101UnknownBit101, 0x08, BitNum.bn_101UnknownBit101);
                    //bit #102 0000 0100		 
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_102UnknownBit102, DESize.ds_102UnknownBit102, 0x04, BitNum.bn_102UnknownBit102);
                    //bit #103 0000 0010		 
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_103UnknownBit103, DESize.ds_103UnknownBit103, 0x02, BitNum.bn_103UnknownBit103);
                    //bit #104 0000 0001		 
                    setFieldResponse(NashvilleConstant.MsgByte13, ref m_DE_104UnknownBit104, DESize.ds_104UnknownBit104, 0x01, BitNum.bn_104UnknownBit104);

                    //*****************Index 23 [bit 105 - 112] ************************
                    //bit #105 1000 0000
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_105UnknownBit105, DESize.ds_105UnknownBit105, 0x80, BitNum.bn_105UnknownBit105);
                    //bit #106 0100 0000	 
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_106UnknownBit106, DESize.ds_106UnknownBit106, 0x40, BitNum.bn_106UnknownBit106);
                    //bit #107 0010 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_107UnknownBit107, DESize.ds_107UnknownBit107, 0x20, BitNum.bn_107UnknownBit107);
                    //bit #108 0001 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_108UnknownBit108, DESize.ds_108UnknownBit108, 0x10, BitNum.bn_108UnknownBit108);
                    //bit #109 0000 1000		  
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_109UnknownBit109, DESize.ds_109UnknownBit109, 0x08, BitNum.bn_109UnknownBit109);
                    //bit #110 0000 0100		 
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_110UnknownBit110, DESize.ds_110UnknownBit110, 0x04, BitNum.bn_110UnknownBit110);
                    //bit #111 0000 0010
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_111UnknownBit111, DESize.ds_111UnknownBit111, 0x02, BitNum.bn_111UnknownBit111);
                    //bit #112 0000 0001		 
                    setFieldResponse(NashvilleConstant.MsgByte14, ref m_DE_112UnknownBit112, DESize.ds_112UnknownBit112, 0x01, BitNum.bn_112UnknownBit112);

                    //*****************Index 24 [bit 113 - 120] ************************
                    //bit #113 1000 0000		  
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_113UnknownBit113, DESize.ds_113UnknownBit113, 0x80, BitNum.bn_113UnknownBit113);
                    //bit #114 0100 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_114UnknownBit114, DESize.ds_114UnknownBit114, 0x40, BitNum.bn_114UnknownBit114);
                    //bit #115 0010 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_115UnknownBit115, DESize.ds_115UnknownBit115, 0x20, BitNum.bn_115UnknownBit115);
                    //bit #116 0001 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_116UnknownBit116, DESize.ds_116UnknownBit116, 0x10, BitNum.bn_116UnknownBit116);
                    //bit #117 0000 1000		 
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_117UnknownBit117, DESize.ds_117UnknownBit117, 0x08, BitNum.bn_117UnknownBit117);
                    //bit #118 0000 0100		  
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_118UnknownBit118, DESize.ds_118UnknownBit118, 0x04, BitNum.bn_118UnknownBit118);
                    //bit #119 0000 0010		 
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_119UnknownBit119, DESize.ds_119UnknownBit119, 0x02, BitNum.bn_119UnknownBit119);
                    //bit #120 0000 0001
                    setFieldResponse(NashvilleConstant.MsgByte15, ref m_DE_120UnknownBit120, DESize.ds_120UnknownBit120, 0x01, BitNum.bn_120UnknownBit120);

                    //*****************Index 25 [bit 121 - 128] ************************
                    //bit #121 1000 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_121UnknownBit121, DESize.ds_121UnknownBit121, 0x80, BitNum.bn_121UnknownBit121);
                    //bit #122 0100 0000		 
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_122UnknownBit122, DESize.ds_122UnknownBit122, 0x40, BitNum.bn_122UnknownBit122);
                    //bit #123 0010 0000
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_123UnknownBit123, DESize.ds_123UnknownBit123, 0x20, BitNum.bn_123UnknownBit123);
                    //bit #124 0001 0000
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_123UnknownBit123, DESize.ds_123UnknownBit123, 0x10, BitNum.bn_124UnknownBit124);
                    //bit #125 0000 1000
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_125UnknownBit125, DESize.ds_125UnknownBit125, 0x08, BitNum.bn_125UnknownBit125);
                    //bit #126 0000 0100
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_126UnknownBit126, DESize.ds_126UnknownBit126, 0x04, BitNum.bn_126UnknownBit126);
                    //bit #127 0000 0010
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_127UnknownBit127, DESize.ds_127UnknownBit127, 0x02, BitNum.bn_127UnknownBit127);
                    //bit #128 0000 0001		 
                    setFieldResponse(NashvilleConstant.MsgByte16, ref m_DE_128UnknownBit128, DESize.ds_128UnknownBit128, 0x01, BitNum.bn_128UnknownBit128);
                }
                return true;
                //return 1;
            }
            catch (Exception ex)
            {
                result.StatusID = Constant.RESULT_INVALID_RESPONSE_DATA;
                NashvilleLogger.LogEvent("setTransactionMsgResponse --> " + ex.Message);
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
                for (int i = (NashvilleConstant.MAX_SIZE - 1); i > -1; i--)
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
                NashvilleLogger.LogEvent("SetTransactionLength --> " + ex.Message);
            }
        }

        protected internal void SetPostAddressActive(int platformPostID, bool isActive)
        {
            try
            {
                int rowsAffected = this.UpdatePostAddressActive(platformPostID, isActive);

                string error = string.Empty;

                if (rowsAffected <= 0)
                    error = "PostAddressActive: Unable to disable Platform Post ID " + platformPostID.ToString() + ".";
                else
                    error = "PostAddressActive: Disabled Platform Post ID " + platformPostID.ToString() + " successfully.";

                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            catch (Exception ex)
            {
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - Nashville SERVER OBJECT", "SetPostAddressActive() failed: " + ex.Message, Processor.NotifyFromEmail, Processor.NotifyToEmail);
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
            catch (System.Data.SqlClient.SqlException)
            {
                rowsAffected = -1;
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return rowsAffected;
        }

        private Dictionary<string, string> ParseField063Tables(byte[] data)
        {
            Dictionary<string, string> tables = new Dictionary<string, string>();

            byte[] lengthBuffer = new byte[2];
            byte[] nameBuffer = new byte[2];
            byte[] dataBuffer = null;

            string name = string.Empty;

            for (int currentIndex = 0; currentIndex < data.Length;)
            {
                lengthBuffer[0] = data[currentIndex++];
                lengthBuffer[1] = data[currentIndex++];
                nameBuffer[0] = data[currentIndex++];
                nameBuffer[1] = data[currentIndex++];

                name = m_Nashvilleutil.ByteArray2String(2, nameBuffer);

                dataBuffer = new byte[Int32.Parse(m_Nashvilleutil.unPackedByte(lengthBuffer)) - 2];  // - 2 for the table name (2 chars)
                Array.Copy(data, currentIndex, dataBuffer, 0, dataBuffer.Length);

                if (!tables.ContainsKey(name))
                    tables.Add(name, m_Nashvilleutil.ByteArray2String(dataBuffer.Length, dataBuffer));

                currentIndex += dataBuffer.Length;
            }

            return tables;
        }

        private void ProcessField063Tables(Dictionary<string, string> tables)
        {
            foreach (KeyValuePair<string, string> kvp in tables)
            {
                switch (kvp.Key)
                {
                    case "14":
                        this.ProcessTable14(kvp.Value);
                        break;
                    case "22":
                        this.ProcessTable22(kvp.Value);
                        break;
                    case "49":
                        this.ProcessTable49(kvp.Value);
                        break;
                    case "55":
                        this.ProcessTable55(kvp.Value);
                        break;
                    case "60":
                        this.ProcessTable60(kvp.Value);
                        break;
                    case "68":  //DM-1392
                        this.ProcessTable68(kvp.Value);
                        break;
                    case "69":
                        this.ProcessTable69(kvp.Value);
                        break;
                    case "VI":
                        this.ProcessTableVI(kvp.Value);
                        break;
                    case "DS":
                        this.ProcessTableDS(kvp.Value);
                        break;
                    case "MC":
                        this.ProcessTableMC(kvp.Value);
                        break;
                    default:
                        break;
                }
            }
        }

        protected abstract byte[] BuildTable14();

        protected abstract byte[] BuildTable14CreditCardCreditReversal();

        protected byte[] BuildTable14PartialReversal()
        {
            byte[] data = null;

            int index = 0;

            switch (m_inputInfo.CardType)
            {
                case CardType.CT_306_VISA_04_16:

                    #region " data "

                    if (!string.IsNullOrEmpty(m_inputInfo.Table14Response))
                    {
                        data = new byte[50];

                        data[index++] = 0x00;  // length (BCD)  : 0
                        data[index++] = 0x48;  // length (BCD)  : 48
                        data[index++] = 0x31;  // table id (HEX): 1
                        data[index++] = 0x34;  // table id (HEX): 4

                        byte[] buffer = m_Nashvilleutil.String2ByteArray(m_inputInfo.Table14Response.Substring(0, 22));

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];

                        // since we are doing a partial reversal w/o incremental authorization
                        // initial and total authorization amount is the same!

                        double amount = double.Parse(m_inputInfo.OriginalAmount.ToString()) * 100;

                        string firstAuthorizedAmount = amount.ToString().PadLeft(12, '0');
                        string totalAuthorizedAmount = firstAuthorizedAmount;

                        buffer = m_Nashvilleutil.String2ByteArray(firstAuthorizedAmount + totalAuthorizedAmount);

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];
                    }

                    #endregion

                    break;

                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                case CardType.CT_315_MasterCard_07_16:
                    #region " data "

                    if (!string.IsNullOrEmpty(m_inputInfo.Table14Response))
                    {
                        data = new byte[50];

                        data[index++] = 0x00;  // length (BCD)  : 0
                        data[index++] = 0x48;  // length (BCD)  : 48
                        data[index++] = 0x31;  // table id (HEX): 1
                        data[index++] = 0x34;  // table id (HEX): 4

                        byte[] buffer = m_Nashvilleutil.String2ByteArray(m_inputInfo.Table14Response.Substring(0, 34));

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];

                        // since we are doing a partial reversal w/o incremental authorization
                        // initial and total authorization amount is the same!

                        double amount = double.Parse(m_inputInfo.OriginalAmount.ToString()) * 100;

                        string totalAuthorizedAmount = amount.ToString().PadLeft(12, '0');

                        buffer = m_Nashvilleutil.String2ByteArray(totalAuthorizedAmount);

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];
                    }

                    #endregion

                    break;

                case CardType.CT_302_Discover_06_16:
                case CardType.CT_310_Diners_03_14:
                case CardType.CT_309_JCB_03_16:

                    data = new byte[50];

                    #region " data "

                    if (!string.IsNullOrEmpty(m_inputInfo.Table14Response))
                    {
                        data = new byte[50];

                        data[index++] = 0x00;  // length (BCD)  : 0
                        data[index++] = 0x48;  // length (BCD)  : 48
                        data[index++] = 0x31;  // table id (HEX): 1
                        data[index++] = 0x34;  // table id (HEX): 4

                        byte[] buffer = m_Nashvilleutil.String2ByteArray(m_inputInfo.Table14Response.Substring(0, 34));

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];

                        // since we are doing a partial reversal w/o incremental authorization
                        // initial and total authorization amount is the same!

                        double amount = double.Parse(m_inputInfo.OriginalAmount.ToString()) * 100;

                        string totalAuthorizedAmount = amount.ToString().PadLeft(12, '0'); ;

                        buffer = m_Nashvilleutil.String2ByteArray(totalAuthorizedAmount);

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];
                    }

                    #endregion

                    break;

                case CardType.CT_307_AMEX_03_15:

                    data = new byte[50];

                    #region " data "

                    if (!string.IsNullOrEmpty(m_inputInfo.Table14Response))
                    {
                        data = new byte[50];

                        data[index++] = 0x00;  // length (BCD)  : 0
                        data[index++] = 0x48;  // length (BCD)  : 48
                        data[index++] = 0x31;  // table id (HEX): 1
                        data[index++] = 0x34;  // table id (HEX): 4

                        byte[] buffer = m_Nashvilleutil.String2ByteArray(m_inputInfo.Table14Response.Substring(0, 34));

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];

                        // since we are doing a partial reversal w/o incremental authorization
                        // initial and total authorization amount is the same!                        

                        string fillerData = string.Empty;

                        buffer = m_Nashvilleutil.String2ByteArray(fillerData.PadLeft(12, '0'));

                        for (int i = 0; i < buffer.Length; i++)
                            data[index++] = buffer[i];
                    }

                    #endregion


                    break;

                default:

                    data = null;

                    break;
            }

            return data;
        }

        protected virtual byte[] BuildTable49(string applicationType, string entryMode)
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

        protected byte[] BuildTable55()
        {
            byte[] data = new byte[7];

            int index = 0;

            data[index++] = 0x00;  // length (BCD)  : 0
            data[index++] = 0x05;  // length (BCD)  : 5
            data[index++] = 0x35;  // table id (HEX): 5
            data[index++] = 0x35;  // table id (HEX): 5
            data[index++] = 0x31;  // flag (HEX): 1 - return merchant advice code at POS
            data[index++] = 0x30;  // table id (HEX): 0
            data[index++] = 0x30;  // table id (HEX): 0
            NashvilleLogger.LogEvent("Table 55: " + Encoding.ASCII.GetString(data));

            return data;
        }

        abstract protected byte[] BuildTable60(string applicationType, string sourceApp);

        protected byte[] BuildTable60PartialReversal(string applicationType)
        {
            switch (applicationType)
            {
                case "00":  // RETAIL

                    // does not apply to retail merchants
                    return null;

                case "08":  // MOTO

                    // does not apply to moto merchants
                    return null;

                default:  // ALL OTHERS (ECOMMERCE)

                    switch (m_inputInfo.CardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_306_VISA_04_16:

                            byte[] data = new byte[6];

                            int index = 0;

                            data[index++] = 0x00;  // length   : 0
                            data[index++] = 0x04;  // length   : 4
                            data[index++] = 0x36;  // table id : 6
                            data[index++] = 0x30;  // table id : 0
                            data[index++] = 0x30;  // ecommerce: 0
                            data[index++] = 0x37;  // ecommerce: 7                    

                            return data;

                        default:

                            return null;
                    }
            }
        }

        //DM-1392 Partial Auth
        protected byte[] BuildTable68()
        {
            byte[] data = null;

            int index = 0;

            data = new byte[7];

            data[index++] = 0x00;  // length (BCD)  : 0
            data[index++] = 0x05;  // length (BCD)  : 5

            data[index++] = 0x36;  // table id (HEX): 6
            data[index++] = 0x38;  // table id (HEX): 8

            data[index++] = 0x32;  // Version       : 2

            //DM-2980 Disable Balance Information option for all cards
            //if (m_inputInfo.CardType == CardType.CT_306_VISA_04_16)            
            //    data[index++] = 0x31;  // Balance Information Capability : 1
            //else
            
            data[index++] = 0x30;  // Balance Information Capability : 0

            data[index++] = 0x31;  // Partial Authorization Approval Capability : 1            

            return data;
        }

        protected byte[] BuildTable69() // VISA AUAR/TPP ID
        {
            byte[] data = null;

            int index = 0;

            data = new byte[25];

            data[index++] = 0x00;  // length (BCD)  : 0
            data[index++] = 0x23;  // length (BCD)  : 23

            data[index++] = 0x36;  // table id (HEX): 6
            data[index++] = 0x39;  // table id (HEX): 9

            data[index++] = 0x30;  // Version       : 0
            data[index++] = 0x31;  // Version       : 1
            data[index++] = 0x31;
            data[index++] = 0x0B;  // Visa ID       : first occurence
            data[index++] = 0x20;
            data[index++] = 0x20;
            data[index++] = 0x20;
            data[index++] = 0x20;
            data[index++] = 0x20;
            data[index++] = 0x00;
            data[index++] = 0x00;
            data[index++] = 0x00;
            data[index++] = 0x00;
            data[index++] = 0x00;
            data[index++] = 0x00;
            data[index++] = 0x54; // T
            data[index++] = 0x4D; // M
            data[index++] = 0x50; // P
            data[index++] = 0x35; // 5
            data[index++] = 0x31; // 1
            data[index++] = 0x35; // 5                    

            //TMP515

            return data;
        }

        protected byte[] BuildTableVI()
        {
            switch (m_inputInfo.CardType)
            {
                case CardType.CT_306_VISA_04_16:

                    byte[] data = new byte[4];

                    int index = 0;

                    data[index++] = 0x00;
                    data[index++] = 0x02;
                    data[index++] = 0x56;
                    data[index++] = 0x49;

                    return data;

                default:

                    return null;
            }
        }

        protected byte[] BuildTableMC()
        {
            switch (m_inputInfo.CardType)
            {
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                case CardType.CT_315_MasterCard_07_16:

                    byte[] data = new byte[4];

                    int index = 0;

                    data[index++] = 0x00;
                    data[index++] = 0x02;
                    data[index++] = 0x4D;
                    data[index++] = 0x43;

                    return data;

                default:

                    return null;
            }
        }

        abstract protected byte[] BuildTableSD();

        protected byte[] BuildTableSDForVPR()
        {
            byte[] data = null;
            int index = 0;

            if (m_inputInfo.IsOnlineRefundAuth)
            {

                switch (m_inputInfo.CardType)
                {

                    case CardType.CT_306_VISA_04_16:        //VISA
                    case CardType.CT_302_Discover_06_16:    //Discover
                    case CardType.CT_310_Diners_03_14:
                    case CardType.CT_309_JCB_03_16:
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:

                        data = new byte[10];
                        index = 0;

                        data[index++] = 0x00; //Table
                        data[index++] = 0x08; //Length 8
                        data[index++] = 0x53; // S
                        data[index++] = 0x44; // D
                        data[index++] = 0x4F; // O
                        data[index++] = 0x52; // R
                        data[index++] = 0x30; // Length
                        data[index++] = 0x30; // Length
                        data[index++] = 0x31; // Length  
                        data[index++] = 0x31; // OR 1  
                        return data;




                    default:
                        return null;
                }
            }
            return null;
        }
        //Ani:End:VPR
        private void ProcessTable14(string data)
        {
            string values = "T14: " + data;

            if (data.Length == 46) // actual size is 48 but we extract 2 chars for the table name therefore 46
            {
                string authorizationCharacteristicsIndicator = data.Substring(0, 1);
                string tranID = data.Substring(1, 15);
                string validationCode = data.Substring(16, 4);
                string marketSpecificDataIndicator = data.Substring(20, 1);
                string requestedPaymentServiceIndicator = data.Substring(21, 1);
                string firstAuthorizedAmount = data.Substring(22, 12);
                string totalAuthorizedAmount = data.Substring(34, 12);

                this.m_DE_063Table14Data = data;
            }

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTable22(string data)
        {
            string values = "T22: " + data;

            if (data.Length == 16) // actual size is 18 but we extract 2 chars for the table name therefore 16
            {
                string resposneData = data.Substring(0, 16);

                this.m_DE_063Table22Data = data;
            }

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTable49(string data)
        {
            string values = "T49: " + data;

            this.m_DE_063Table49Data = data;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTable55(string data)
        {
            string values = "T55: " + data;

            this.m_DE_063Table55Data = data;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTable60(string data)
        {
            string values = "T60: " + data;

            this.m_DE_063Table60Data = data;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        //DM-1392
        private void ProcessTable68(string data)
        {
            string values = "T68: " + data;

            this.m_DE_063Table68Data = data;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTable69(string data)
        {
            string values = "T69: " + data;

            this.m_DE_063Table60Data = data;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTableDS(string data)
        {
            string values = "TDS: " + data;

            this.m_DE_063TableDSData = data;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTableVI(string data)
        {
            string values = "TVI: " + data;

            this.m_DE_063TableVIData = data;

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }

        private void ProcessTableMC(string data)
        {
            string values = "TMC: " + data;

            this.m_DE_063TableMCData = data; //DM-3762 Emanuel

            NashvilleLogger.LogInputDataElements(BitNum.bn_063AdditionalPrivateData, values, data.Length.ToString());
        }
    }

    struct Field063Tables
    {
        private List<byte[]> tables;
        private int size;

        public void Init()
        {
            this.tables = new List<byte[]>();
            this.size = 0;
        }

        public int Size
        {
            get { return this.size; }
        }

        public List<byte[]> Tables
        {
            get { return this.tables; }
        }

        public void Add(byte[] data)
        {
            if (data != null)
            {
                this.size += data.Length;
                this.tables.Add(data);
            }
        }

        public byte[] Build()
        {
            byte[] data = new byte[this.size];

            int index = 0;

            foreach (byte[] b in this.tables)
            {
                if (b != null)
                {
                    Array.Copy(b, 0, data, index, b.Length);
                    index += b.Length;
                }
            }

            return data;
        }
    }
}
