using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentXP.BusinessObjects;
using Tsys.Sierra1081;
using Tsys.Sierra1081.Client;
using Tsys.Sierra1081.Records;

namespace TsysTestApp
{
    public class Build1081Objects
    {

        //public static void GeneratetHeaderRecord()
        //{
        //    //Build Header record for the batch settlement   
        //    HeaderRecord header = new HeaderRecord(false);

        //    #region " HEADER "

        //    header.HR_05AcquirerBIN = merchant.Tsys_AcquirerBin;
        //    header.HR_06AgentBankNumber = merchant.Tsys_AgentBank;
        //    header.HR_07AgentChainNumber = merchant.Tsys_AgentChain;
        //    header.HR_08MerchantNumber = merchant.Tsys_MerchantNumber;
        //    header.HR_09StoreNumber = merchant.Tsys_StoreNumber;
        //    header.HR_10TerminalNumber = merchant.Tsys_TerminalNumber;
        //    header.HR_16BatchTransmissionDate = DateTime.Now;
        //    header.HR_17BatchNumber = batchInfo.BatchID;

        //    transmissionRecordCounter = 1;

        //    string headerstring = header.BuildRecord(false);

        //    // Send the Header record to Tsys
        //    sendRecord(headerstring, RecordConstants.RECORD_TYPE_HEADER, generator.Next(0, 1000) );

        //    #endregion
        //}

        //private static byte[] sendRecord(string rawstring, string recordType, int BatchID)
        //{

        //    byte[] ackBytes = null;
        //    Console.WriteLine("Reading response for request of record:{0}..", recordType);

        //    byte ackbyte = Tsys1081Client.ACK;
        //    int retryCount = 0;
           

        //    ackBytes = client.SendRequest(rawstring);

        //    if (recordType != RecordConstants.RECORD_TYPE_TRAILER)
        //    {
        //        ackbyte = ackBytes[0];

        //        if (ackbyte == 0)
        //        {
        //            client.Disconnect();

        //            throw new IOException("Did not receive a response when expected");
        //        }

        //        retryCount++;

        //        if (ackbyte == Tsys1081Client.NAK)
        //        {
                   
        //        }
        //        else if (ackbyte == Tsys1081Client.BEL || ackbyte == Tsys1081Client.ACK)
        //        {
                   
        //        }

        //    }
        //    else
        //    {
        //        // Receive the response if we sent more than 1 byte
        //        byte[] ackRBytes = client.SendRequest(rawstring);
        //    }

        //    //}

        //    if (ackbyte == Tsys1081Client.NAK)
        //    {
        //        client.Disconnect();
        //        throw new IOException("Could not send message to Tsys. NAK received after retry");
        //    }

        //    return (ackBytes == null) ? null : ReadResponse(ackBytes, recordType);

        //}

        //private static byte[] ReadResponse(byte[] response, string recordType)
        //{

        //    string responseString = null;

        //    byte replyByte = response[0];

        //    // These acknowledgements are supposed to alternate during header,
        //    // parameter, and detail record transmissions. ACK and BEL must alternate.
        //    if (recordType != RecordConstants.RECORD_TYPE_TRAILER && recordType != RecordConstants.RECORD_TYPE_ACK)
        //    {
        //        if (replyByte == Tsys1081Client.ACK)
        //        {
        //            if (ackBelAltSequence)
        //            {
        //                // ACK received. OK.
        //                ackBelAltSequence = !ackBelAltSequence;
        //                Console.WriteLine("ACK response for request of record:{0}..", recordType);

        //            }
        //            else
        //            {
        //                // ACK received out of sequence.
        //                throw new Exception("ACK acknowledgement received out of sequence");
        //            }
        //        }
        //        else if (replyByte == Tsys1081Client.BEL)
        //        {
        //            if (!ackBelAltSequence)
        //            {
        //                // BEL received. OK.
        //                ackBelAltSequence = !ackBelAltSequence;
        //                Console.WriteLine("BEL response for request of record:{0}..", recordType);
        //            }
        //            else
        //            {
        //                // BEL received out of sequence.
        //                throw new Exception("BEL acknowledgement received out of sequence");
        //            }
        //        }
        //        else if (replyByte == Tsys1081Client.STX && !RecordConstants.RECORD_TYPE_TRAILER.Equals(recordType))
        //        {
        //            // This is an error case if we did not send a Trailer record. We are
        //            // receiving a batch response before we have sent the trailer record.
        //            Console.WriteLine("STX response for request of record:{0}..", recordType);

        //            // ACK the response received
        //            sendACK();

        //            // Premature batch response (STX stripped during receive). 
        //            try
        //            {
        //                string respStr = Encoding.UTF8.GetString(response);
        //                TrailerRecordResponse recordResp = new TrailerRecordResponse(respStr);
        //                responseString = "Premature batch response received before batch records were all sent. Received: ";

        //                return response;
        //            }
        //            catch (Exception ex)
        //            {
        //                responseString += Encoding.UTF8.GetString(response);
        //            }

        //            // Should be a BEL or EOT incoming, but we don't care since we will be
        //            // disonnecting anyways.

        //            // All records rejected sent in this batch to be failed
        //            batchFailed = true;

        //        }
        //        else if (replyByte == Tsys1081Client.DC2 || RecordConstants.RECORD_TYPE_TRAILER.Equals(recordType))
        //        {
        //            // Trailer record sent. Receive and parse the batch response.
        //            // Expect 0 or more DC2's followed by STX of the batch response. We'll fail
        //            // if we receive 30 or more of these DC2 characters.
        //            int dc2Counter;
        //            for (dc2Counter = 2; replyByte == Tsys1081Client.DC2 && dc2Counter < 30; dc2Counter++)
        //            {
        //                if (dc2Counter > 1)
        //                {
        //                    // First one is already logged when trailer is sent as request
        //                }

        //            }

        //            if (replyByte == Tsys1081Client.DC2)
        //            {
        //                throw new Exception("No batch response received after receiving " + dc2Counter + " DC2 characters");
        //            }

        //            Console.WriteLine("Response for request of record:{0}..", recordType);

        //            try
        //            {
        //                //send ACK to the POS, so it knows we recived our batch response string correctly.
        //                sendACK();

        //                Console.WriteLine("send ACK request");

        //                string respStr = Encoding.UTF8.GetString(response);
        //                TrailerRecordResponse recordResp = new TrailerRecordResponse(respStr);

        //                //set the batchfailed to true so we don't try for the batch again.
        //                if (recordResp.BatchStatus == BatchStatus._01REJECTED)
        //                {
        //                    batchFailed = true;
        //                }

        //                return response;
        //            }
        //            catch (Exception ex)
        //            {
        //                // MessageFormatException most likely
        //                throw new Exception("Root exception is: " + ex);
        //            }

        //            //LOG BATCH response
        //        }
        //        else if (replyByte == Tsys1081Client.NAK)
        //        {
        //            // NAK received. Need to resend?
        //        }
        //        else if (replyByte == Tsys1081Client.EOT)
        //        {
        //            // Host is terminating the connection
        //            client.Disconnect();
        //        }
        //        else
        //        {
        //            // throw away all other control bytes we might encounter. ENQ
        //            Logging.TsysSettlementLog.InfoFormat("Discarding control char: " + replyByte);
        //        }

        //    }

        //    return response;

        //}
    }
}
