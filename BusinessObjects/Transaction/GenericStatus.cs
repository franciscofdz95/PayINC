using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class GenericStatus
    {

        private int _ReturnID;

        public int ReturnID
        {
            get { return _ReturnID; }
            set { _ReturnID = value; }
        }

        private string _ReturnMessage;

        public string ReturnMessage
        {
            get { return _ReturnMessage; }
            set { _ReturnMessage = value; }
        }

        private bool _IsError;

        public bool IsError
        {
            get { return _IsError; }
            set { _IsError = value; }
        }

        public GenericStatus()
        {
            this._ReturnID = 0;
            this._ReturnMessage = string.Empty;
            this._IsError = false;
        }

        public GenericStatus(int return_id, string return_message)
            : this()
        {
            this._ReturnID = return_id;
            this._ReturnMessage = return_message;
        }

        public GenericStatus(int return_id, string return_message, bool is_error)
            : this()
        {
            this._ReturnID = return_id;
            this._ReturnMessage = return_message;
            this._IsError = is_error;
        }
    }
}
