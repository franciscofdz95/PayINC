using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Client;
using TsysTestApp.Gateway;
using Tsys.Sierra1080.Response;
using Tsys.Sierra1081;
using System.IO;
using Tsys.Sierra1081.Records;
using Tsys.Sierra1081.Records.ODG;
using Tsys.Sierra1080.Transaction;
using System.Globalization;
using Tsys.Sierra1081.Logging;


namespace TsysTestApp.Certification
{
    public delegate void LogEventHandler(string log);

    public enum CertificationCardType
    {
        Visa = 1,
        MasterCard = 2,
        Amex = 3,
        Discover = 4,
        JCB = 5,
        Diners = 6,
    }

    internal abstract class TsysCertification : IDisposable
    {
        //TAS test card numbers
        //VISA
        public const string VISA_CARD_NUMBER = "4012000098765439";
        public const string VISA_CARD_EXP_MMYY = "1220";
        public const string VISA_CARD_CVV = "999";
        public const string VISA_TRACK_DATA = "4012000098765439=20121011796251900000";

        //MC
        public const string MC_CARD_NUMBER = "5499740000000057";
        public const string MC_CARD_EXP_MMYY = "1220";
        public const string MC_CARD_CVV = "998";
        public const string MC_TRACK_DATA = "5499740000000057=201210100000";

        //AMEX
        public const string AMEX_CARD_NUMBER = "371449635392376";
        public const string AMEX_CARD_EXP_MMYY = "1220";
        public const string AMEX_CARD_CVV = "9997";
        public const string AMEX_TRACK_DATA = "371449635392376=201210100000";

        //DISCOVER
        public const string DI_CARD_NUMBER = "6011000993026909";
        public const string DI_CARD_EXP_MMYY = "1220";
        public const string DI_CARD_CVV = "996";
        public const string DI_TRACK_DATA = "6011000993026909=201210100000";

        //DINERS
        public const string DINERS_CARD_NUMBER = "30551555151618";
        public const string DINERS_CARD_EXP_MMYY = "1220";
        public const string DINERS_CARD_CVV = "996";
        public const string DINERS_TRACK_DATA = "30551555151618=201210100000";

        //JCB
        public const string JCB_CARD_NUMBER = "3530142019945859";
        public const string JCB_CARD_EXP_MMYY = "1220";
        public const string JCB_CARD_CVV = "996";
        public const string JCB_TRACK_DATA = "3530142019945859=201210100000";

        //DEBIT
        public const string DEBIT_TRACK_DATA = "4012000098765439=20121011796251900000";
        public const string DEBIT_PIN_BLOCK = "623F36B53CC18393000000008F000021";

        public event LogEventHandler OnLogEvent;
        
        //for logging purposes
        protected ILogging _Logger = new TASLogging();

        //connection params to certification test servers
        //settlement end point
        protected string _SettlementServerHostName = "";
        protected int _SettlementServerPort = 0;
        
        //auth end point
        protected string _AuthServerUrl = "";

        //TAS Service End Point
        protected string _TASRestService = "";

        protected ITsysClient _SettlementClient;
        protected GatewayProxy _TsysAuthGateway;
        protected ClientProxy _TsysClientProxy;
        protected ParseTASResponse _ParseTASResponse;

        protected List<TASResponse> _TSysResponses;

        protected int _BatchID = 999;

        public TsysCertification()
        {

        }

        public TsysCertification(ILogging log)
        {
            this._Logger = log;
        }

        public string SettlementServerHostName
        {
            get
            {
                return this._SettlementServerHostName;
            }
        }

        public int SettlementServerPort
        {
            get
            {
                return this._SettlementServerPort;
            }
        }

        public string AuthServerUrl
        {
            get
            {
                return this._AuthServerUrl;
            }
        }

        protected virtual void LogEvent(string log)
        {
            if(OnLogEvent != null)
            {
                OnLogEvent(log);
            }
        }

        public abstract void ExecuteCertification();

        public abstract void Dispose();

        protected string GetHeaderRecord()
        {
            //Build Header record for the batch settlement   

            HeaderRecord header = new HeaderRecord(false);
            header.HR_05AcquirerBIN = "999995";
            header.HR_06AgentBankNumber = "000000";
            header.HR_07AgentChainNumber = "111111";
            header.HR_08MerchantNumber = "888000001521";
            header.HR_09StoreNumber = "5999";
            header.HR_10TerminalNumber = "1515";
            header.HR_16BatchTransmissionDate = DateTime.Now;
            header.HR_17BatchNumber = (new Random()).Next(100, 1000);
            header.HR_18BlockingIndicator = "0";
            _BatchID = header.HR_17BatchNumber;
            string headerstring = header.BuildRecord(false);

       

            return headerstring;

        }

        protected byte[] sendRecord(string rawstring, string recordType)
        {
            this.LogEvent("Record Type: " + recordType);

           
            byte[] ackBytes = null;

            Console.WriteLine("Reading response for request of record:{0}..", recordType);

            byte ackbyte = Tsys1081Client.ACK;

            int retryCount = 0;
            ackBytes = this._SettlementClient.SendRequest(rawstring);

            if (recordType != RecordConstants.RECORD_TYPE_TRAILER)
            {
                ackbyte = ackBytes[0];
                if (ackbyte == 0)
                {
                    this._SettlementClient.Disconnect();
                    throw new IOException("Did not receive a response when expected");
                }
                retryCount++;

                if (ackbyte == Tsys1081Client.NAK)
                {
                    //Logging.TsysSettlementLog.ErrorFormat("NAK received. Resending for record Type :{0}", recordType);
                    //Logging.TsysSettlementLog.Info("NAK received. Resending. Retry " + retryCount);
                }

                else if (ackbyte == Tsys1081Client.BEL)
                {
                    this.LogEvent("Response: BEL");

                }
                else if (ackbyte == Tsys1081Client.ACK)
                {
                    this.LogEvent("Response: ACK");
                   
                }

            }
            else
            {
                // Receive the response if we sent more than 1 byte
                byte[] ackRBytes = this._SettlementClient.SendRequest(rawstring);
            }


            if (ackbyte == Tsys1081Client.NAK)
            {
                this._SettlementClient.Disconnect();
                throw new IOException("Could not send message to Tsys. NAK received after retry");
            }

            return (ackBytes == null) ? null : ReadResponse(ackBytes, recordType);

        }

        protected byte[] ReadResponse(byte[] response, string recordType)
        {
            bool ackBelAltSequence = true;
            string responseString = null;
            byte replyByte = response[0];

            // These acknowledgements are supposed to alternate during header,
            // parameter, and detail record transmissions. ACK and BEL must alternate.
            if (recordType != RecordConstants.RECORD_TYPE_TRAILER && recordType != RecordConstants.RECORD_TYPE_ACK)
            {
                if (replyByte == Tsys1081Client.ACK)
                {
                    if (ackBelAltSequence)
                    {
                        // ACK received. OK.
                        ackBelAltSequence = !ackBelAltSequence;
                        Console.WriteLine("ACK response for request of record:{0}..", recordType);

                    }
                    else
                    {
                        // ACK received out of sequence.
                        throw new Exception("ACK acknowledgement received out of sequence");
                    }
                }
                else if (replyByte == Tsys1081Client.BEL)
                {
                    if (!ackBelAltSequence)
                    {
                        // BEL received. OK.
                        ackBelAltSequence = !ackBelAltSequence;
                        Console.WriteLine("BEL response for request of record:{0}..", recordType);
                    }
                    else
                    {
                        // BEL received out of sequence.
                        throw new Exception("BEL acknowledgement received out of sequence");
                    }
                }
                else if (replyByte == Tsys1081Client.STX && !RecordConstants.RECORD_TYPE_TRAILER.Equals(recordType))
                {
                    // This is an error case if we did not send a Trailer record. We are
                    // receiving a batch response before we have sent the trailer record.
                    Console.WriteLine("STX response for request of record:{0}..", recordType);

                    // ACK the response received
                    sendACK();

                    // Premature batch response (STX stripped during receive). 
                    try
                    {
                        string respStr = Encoding.UTF8.GetString(response);
                        TrailerRecordResponse recordResp = new TrailerRecordResponse(respStr);
                        responseString = "Premature batch response received before batch records were all sent. Received: ";

                        return response;
                    }
                    catch (Exception ex)
                    {
                        responseString += Encoding.UTF8.GetString(response);
                    }

                    // Should be a BEL or EOT incoming, but we don't care since we will be
                    // disonnecting anyways.

                    // All records rejected sent in this batch to be failed
                    //batchFailed = true;

                }
                else if (replyByte == Tsys1081Client.DC2 || RecordConstants.RECORD_TYPE_TRAILER.Equals(recordType))
                {
                    // Trailer record sent. Receive and parse the batch response.
                    // Expect 0 or more DC2's followed by STX of the batch response. We'll fail
                    // if we receive 30 or more of these DC2 characters.
                    int dc2Counter;
                    for (dc2Counter = 2; replyByte == Tsys1081Client.DC2 && dc2Counter < 30; dc2Counter++)
                    {
                        if (dc2Counter > 1)
                        {
                            // First one is already logged when trailer is sent as request
                            // Logging.TsysSettlementLog.Error("Batch response is incorrect: ");
                        }

                    }

                    if (replyByte == Tsys1081Client.DC2)
                    {
                        throw new Exception("No batch response received after receiving " + dc2Counter + " DC2 characters");
                    }


                    Console.WriteLine("Response for request of record:{0}..", recordType);

                    try
                    {
                        //send ACK to the POS, so it knows we recived our batch response string correctly.
                        sendACK();

                        Console.WriteLine("send ACK request");

                        string respStr = Encoding.UTF8.GetString(response);
                        TrailerRecordResponse recordResp = new TrailerRecordResponse(respStr);

                        //set the batchfailed to true so we don't try for the batch again.
                        if (recordResp.BatchStatus == BatchStatus._01REJECTED)
                        {
                            //batchFailed = true;
                        }

                        return response;
                    }
                    catch (Exception ex)
                    {
                        // MessageFormatException most likely
                        throw new Exception("Root exception is: " + ex);
                    }

                    //LOG BATCH response
                }
                else if (replyByte == Tsys1081Client.NAK)
                {
                    // NAK received. Need to resend?
                }
                else if (replyByte == Tsys1081Client.EOT)
                {
                    // Host is terminating the connection
                    this._SettlementClient.Disconnect();
                }
                else
                {
                    // throw away all other control bytes we might encounter. ENQ
                    // Logging.TsysSettlementLog.InfoFormat("Discarding control char: " + replyByte);
                }

            }

            return response;

        }

        protected string GetParameterRecord(Tsys.Sierra1081.Records.TransactionCode transCode)
        {
            //create parameter record
            ParameterRecord parameter = new ParameterRecord(transCode, false);
            parameter.PR_06CityCode = "92506";
            parameter.PR_07MerchantCategoryCode = "5999";
            parameter.PR_08MerchantName = "PAYSAFE";
            parameter.PR_09MerchantCity = "222-222-2222";// "IRVINE"; 222-222-2222
            parameter.PR_11MerchantLocationNumber = "00001";
            parameter.PR_10MerchantState = "CA";
            parameter.PR_05CountryCode = "840";
            parameter.PR_12TerminalIDNumber = "71133433";

            string parameterstring =  parameter.BuildRecord(false);

            return parameterstring;
        }

        protected string GetTrailerRecord(List<DetailRecord> records, bool IsL2L3, int BatchID, int TransmissionRecordCounter)
        {
            TrailerRecord trailer = new TrailerRecord(IsL2L3);
            trailer.TR_05BatchTransmissionDate = DateTime.Now;
            trailer.TR_06BatchNumber = BatchID;
            trailer.TR_07BatchRecordCount = 3;

            foreach (DetailRecord record in records)
            {
                trailer.AddTransaction(record);
            }

           return trailer.BuildRecord(true);
           

        }

        public bool ParseTrailerResponse(byte[] response)
        {
            TrailerRecordResponse tResponse = new TrailerRecordResponse(Encoding.UTF8.GetString(response));

            if (tResponse.BatchStatus == BatchStatus._00ACCEPTED)
            {
                return true;
            }

            return false;
        }

        protected void sendACK()
        {
            try
            {
                byte[] ackReply = { Tsys1081Client.ACK };
                this._SettlementClient.SendRequest(ackReply);
            }
            catch (IOException ex)
            {
                // Logging.TsysSettlementLog.ErrorFormat("IOException while sending ACK reply", ex);
            }
        }

        protected Tsys.Sierra1080.Fields.CardType ConvertCardType(CertificationCardType CertCardType)
        {
            Tsys.Sierra1080.Fields.CardType CardType = new Tsys.Sierra1080.Fields.CardType();
            switch (CertCardType)
            {
                case CertificationCardType.Discover:
                    CardType =  Tsys.Sierra1080.Fields.CardType.CT_302_Discover_06_16;
                    break;
                case CertificationCardType.Amex:
                    CardType = Tsys.Sierra1080.Fields.CardType.CT_307_AMEX_03_15;
                    break;
                case CertificationCardType.Diners:
                    CardType = Tsys.Sierra1080.Fields.CardType.CT_310_Diners_03_14;
                    break;
                case CertificationCardType.JCB:
                    CardType = Tsys.Sierra1080.Fields.CardType.CT_309_JCB_03_16;
                    break;
                case CertificationCardType.Visa:
                    CardType = Tsys.Sierra1080.Fields.CardType.CT_306_VISA_04_16;
                    break;
                case CertificationCardType.MasterCard:
                    CardType = Tsys.Sierra1080.Fields.CardType.CT_305_MasterCard_05_16;
                    break;
            }

            return CardType;
        }
    }
}
