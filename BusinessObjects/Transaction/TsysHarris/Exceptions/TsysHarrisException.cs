using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace PaymentXP.BusinessObjects.TsysHarris.Exceptions
{
    class TsysHarrisException:Exception
    {
         private int _ErrorCode = 0;

        //error codes
        //11000 = sending request on disconnected TsysHarris socket
        //11001 = send request timed out
        //11002 = TsysHarris response timed out
        //11003 = response does not exist in response collection
        //11004 = connection to TsysHarris timed out 
        //11005 = TsysHarris action code not supported by integration

        public TsysHarrisException()
        {
        }

        public TsysHarrisException(string message)
            : base(message)
        {
        }

        public TsysHarrisException(string message, int errorCode)
            :base(message)
        {
            this._ErrorCode = errorCode;
        }

        public TsysHarrisException(string message, Exception inner)
            : base(message, inner)
        {
        }


        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

    }

    [DataContract]
    public class TsysHarrisFault
    {
        private int _ErrorCode = 0;
        private string _Message = "";

        public TsysHarrisFault(int errorCode, string msg)
        {
            this._ErrorCode = errorCode;
            this._Message = msg;
        }

        [DataMember]
        public int ErrorCode
        {
            get
            {
                return this._ErrorCode;
            }

            internal set
            {
                this._ErrorCode = value;
            }
        }

        [DataMember]
        public string Message
        {
            get
            {
                return this._Message;
            }

            internal set
            {
                this._Message = value;
            }
        }
    }
 }

