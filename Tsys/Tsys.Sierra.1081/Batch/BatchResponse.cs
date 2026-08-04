using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Client;

namespace Tsys.Sierra1081.Batch
{
    public enum BatchStatus
    {
        _10UNKNOWN = 0,
        _00ACCEPTED = 1,
        _01REJECTED = 2,
        _02DUPLICATE = 3

    }

    public class BatchResponse
    {
        private string _Response;
        private List<string> _ResponseList;
        private BatchStatus _BatchStatus;

        public BatchResponse()
        {
            this._BatchStatus = BatchStatus._10UNKNOWN;
            this._ResponseList = new List<string>();
        }

        public BatchResponse(string response)
        {
            this._BatchStatus = BatchStatus._10UNKNOWN;
            this._ResponseList = new List<string>();

            this.ParseResponse(response);
        }

        #region Properties

        public string ResponseRaw
        {
            get { return this._Response; }
        }

        public string TR_01RecordFormat
        {
            get
            {
                return this._ResponseList[0];
            }
        }

        public string TR_02ApplicationType
        {
            get
            {
                return this._ResponseList[1];
            }
        }

        public string TR_03MessageDelimiter
        {
            get
            {
                return this._ResponseList[2];
            }
        }

        public string TR_04X25RoutingId
        {
            get
            {
                return this._ResponseList[3];
            }
        }

        public string TR_05RecordType
        {
            get
            {
                return this._ResponseList[4];
            }
        }

        public string TR_06BatchRecordCount
        {
            get
            {
                return this._ResponseList[5];
            }
        }

        public string TR_07BatchNetDeposit
        {
            get
            {
                return this._ResponseList[6];
            }
        }

        public string TR_08BatchResponseCode
        {
            get
            {
                return this._ResponseList[7];
            }
        }

        // TR_009 FILLER

        public string TR_10BatchNumber
        {
            get
            {
                return this._ResponseList[9];
            }
        }

        public string TR_00ResponseText
        {
            get
            {
                switch (this._BatchStatus)
                {
                    case BatchStatus._00ACCEPTED:

                        return this._ResponseList[10];

                    case BatchStatus._01REJECTED:

                        return "REJECTED";

                    case BatchStatus._02DUPLICATE:

                        return "DUPLICATE";

                    default:

                        return "UNKNOWN";
                }
            }
        }

        public string TR_00BatchTransmissionDate
        {
            get
            {
                switch (this._BatchStatus)
                {
                    case BatchStatus._02DUPLICATE:

                        return this._ResponseList[10];

                    default:

                        return string.Empty;
                }
            }
        }

        public string TR_00ErrorType
        {
            get
            {
                switch (this._BatchStatus)
                {
                    case BatchStatus._01REJECTED:

                        return this._ResponseList[10];

                    default:

                        return string.Empty;
                }
            }
        }

        public string TR_00ErrorRecordSequenceNumber
        {
            get
            {
                switch (this._BatchStatus)
                {
                    case BatchStatus._01REJECTED:

                        return this._ResponseList[11];

                    default:

                        return string.Empty;
                }
            }
        }

        public string TR_00ErrorRecordType
        {
            get
            {
                switch (this._BatchStatus)
                {
                    case BatchStatus._01REJECTED:

                        return this._ResponseList[12];

                    default:

                        return string.Empty;
                }
            }
        }

        public string TR_00ErrorDataFieldNumber
        {
            get
            {
                switch (this._BatchStatus)
                {
                    case BatchStatus._01REJECTED:

                        return this._ResponseList[13];

                    default:

                        return string.Empty;
                }
            }
        }

        public string TR_00ErrorData
        {
            get
            {
                switch (this._BatchStatus)
                {
                    case BatchStatus._01REJECTED:

                        return this._ResponseList[14];

                    default:

                        return string.Empty;
                }
            }
        }

        public BatchStatus BatchStatus
        {
            get
            {
                return this._BatchStatus;
            }

            set
            {
                this._BatchStatus = value;
            }
        }

        #endregion

        public void ParseResponse(string response)
        {
            //create new error codes and then throw them so we can send out exceptions
            this._Response = response;

            try
            {
                if (!string.IsNullOrEmpty(this._Response))
                {
                    if (this._Response[0] != Tsys1081Client.STX || this._Response[this._Response.Length - 2] != Tsys1081Client.ETX)
                    {
                        this._BatchStatus = BatchStatus._01REJECTED;
                        return;
                    }

                    this._Response = this._Response.Substring(1);  // remove the stx
                    this._Response = this._Response.Substring(0, this._Response.Length - 2); // remove the lrc and etx

                    int[] fields = new int[] { 1, 1, 1, 1, 5, 9, 16, 2, 2, 3 };

                    int index = 0;

                    for (int i = 0; i < fields.Length; i++)
                    {
                        this._ResponseList.Add(this._Response.Substring(index, fields[i]));
                        index += fields[i];
                    }

                    // at this point the last string in _ResponseList should be the Batch Response Code

                    string brc = this._ResponseList[7];
                    string status = string.Empty;

                    switch (brc.ToUpper())
                    {
                        case "GB":  // ACCEPTED
                            this._BatchStatus = BatchStatus._00ACCEPTED;
                            fields = new int[] { 9, 16 };
                            break;
                        case "RB":  // REJECTED
                            this._BatchStatus = BatchStatus._01REJECTED;
                            fields = new int[] { 1, 4, 1, 2, 17 };
                            status = "Rejected";
                            break;
                        case "QD":  // DUPLICATE BATCH
                            this._BatchStatus = BatchStatus._02DUPLICATE;
                            fields = new int[] { 4, 21 };
                            status = "Duplicate";
                            break;
                        default:
                            this._BatchStatus = BatchStatus._10UNKNOWN;
                            break;
                    }

                    if (this._BatchStatus != BatchStatus._10UNKNOWN)
                    {

                        //fill the response list so we can find the error response code.
                        for (int i = 0; i < fields.Length; i++)
                        {
                            this._ResponseList.Add(this._Response.Substring(index, fields[i]));
                            index += fields[i];
                        }

                        if (this._BatchStatus == Batch.BatchStatus._01REJECTED || this._BatchStatus == Batch.BatchStatus._02DUPLICATE)
                        {
                            throw new InvalidResponseException(string.Format("Error while parsing the response for the batch.Batch status is {0}. Response is {1}.", status, response), 186002);
                        }

                    }
                    else
                    {
                        throw new InvalidResponseException(string.Format("Error while parsing the response for the batch.Batch status is Unknown. Response is {0}.", response), 186002);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidResponseException(string.Format("Error while parsing the response for the batch : {0}", ex.Message), 186002);
            }
        }

    }
}
