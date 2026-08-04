using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;


namespace PaymentXP.BusinessObjects.Compass.Exceptions
{
    public class CompassException : Exception
    {
        private int _ErrorCode = 0;

        //error codes
        //11000 = sending request on disconnected compass socket
        //11001 = send request timed out
        //11002 = compass response timed out
        //11003 = response does not exist in response collection
        //11004 = connection to compass timed out 
        //11005 = Compass action code not supported by integration

        public CompassException()
        {
        }

        public CompassException(string message)
            : base(message)
        {
        }

        public CompassException(string message, int errorCode)
            :base(message)
        {
            this._ErrorCode = errorCode;
        }

        public CompassException(string message, Exception inner)
            : base(message, inner)
        {
        }


        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

    }

    [DataContract]
    public class CompassFault
    {
        private int _ErrorCode = 0;
        private string _Message = "";

        public CompassFault(int errorCode, string msg)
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
