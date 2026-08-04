using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace PaymentXP.BusinessObjects.RapidConnect.Exceptions
{

    public class RCValidationException : Exception
    {
        private int _ErrorCode = 0;

        //error codes
        //12000 = Invalid card number
        //12001 = Invalid card expiration
        //12002 = Invalid Division Number
        //12003 = Invalid Currency Code
        //12004 = Invalid CVV code
        //12005 = invalid soft merchant descriptor
        //12006 = Invalid Billing Address 
        //12007 = Invalid Billing Zip Code
        //12008 = Request data unavailable
        //12009 = Order number unavailable

        public RCValidationException()
        {
        }

        public RCValidationException(string message)
            : base(message)
        {
        }

        public RCValidationException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

        public RCValidationException(string message, Exception inner)
            : base(message, inner)
        {
        }


        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

    }

    [DataContract]
    public class RCValidationFault
    {
        private int _ErrorCode = 0;
        private string _Message = "";

        public RCValidationFault(int errorCode, string msg)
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
