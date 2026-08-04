using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081
{
    public abstract class BaseRecord
    {
        public const string RECORD_FORMAT = "K";
        protected const string APPLICATION_TYPE = "1";
        protected const string APPLICATION_TYPE_LEVEL3 = "5";
        protected const string MESSAGE_DELIMITER = ".";
        protected const string X25_ROUTING_ID = "Z";
        

        protected const string SPACE = " ";
        protected const char SPACEC = ' ';
        protected const string ZERO = "0";
        protected const char ZEROC = '0';

        protected string[] _fields;
        protected List<string> _errors;

        protected BaseRecord(string recordIndicator, int numberOfFields)
        {
            this._fields = new string[numberOfFields];
            this._errors = new List<string>();

            for (int i = 0; i < numberOfFields; i++)
                _fields[i] = string.Empty;

            this._fields[0] = recordIndicator;
        }

        #region Protected Procedures

        public string RecordIndicator
        {
            get { return this._fields[0]; }
        }

        protected void SetField(int index, string value)
        {
            if (index < this._fields.Length)
            {
                this._fields[index] = value;
            }
        }

        protected string GetField(int index)
        {
            if (index < this._fields.Length)
            {
                return this._fields[index];
            }

            return null;
        }

        protected void AddError(RecordFormat format, ErrorType error, string message)
        {
            this._errors.Add(format.ToString() + " (" + error.ToString() + "): " + message);
        }

        #endregion

        #region Public Procedures

        public virtual string GetRecord(bool includeLinefeed)
        {
            string retVal = string.Empty;

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < _fields.GetLength(0); i++)  // loop through all of the fields and build the Record value.
                sb.Append(_fields[i].ToString());

            if (includeLinefeed == true)  // add the default line terminator to the Record.
                sb.Append((char)10);

            retVal = sb.ToString();  // set the return value.

            sb.Remove(0, sb.Length);  // remove all of the entries and set the reference to null.  
            sb = null;

            return retVal;
        }

        public virtual string GetRecord()
        {
            return GetRecord(true);  // by default add the Linefeed.
        }

        public bool IsError
        {
            get { return this._errors.Count > 0; }
        }

        public virtual string BuildRecord(bool isETX)
        {
            char stx = (char)2;
            char etx = (char)3;
            char etb = (char)23;
            char fs = (char)28;
            char gs = (char)29;
            string retVal = string.Empty;

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < _fields.GetLength(0); i++)  // loop through all of the fields and build the Record value.
                sb.Append(_fields[i].ToString());

            if (isETX)  // add the default line terminator to the Record.
                sb.Append(etx);
            else
                sb.Append(etb);

            retVal = sb.ToString();  // set the return value.

            sb.Remove(0, sb.Length);  // remove all of the entries and set the reference to null.  
            sb = null;

            return this.BuildRecord(retVal);
        }

        protected string BuildRecord(string record)
        {
            char stx = (char)2;
            char lrc = Convert.ToChar((CalculateLRC(record)));

            return stx + record + lrc;
        }

        private static byte CalculateLRC(byte[] ba, int offset, int length)
        {
            byte lrc = 0x0;

            for (int i = offset; i < length; i++)
                lrc ^= ba[i]; return lrc;
        }

        private static byte CalculateLRC(string s, int offset, int length)
        {
            byte[] b = Encoding.ASCII.GetBytes(s);
            byte l = CalculateLRC(b, offset, length); return l;
        }

        private static byte CalculateLRC(string s)
        {
            byte l = CalculateLRC(s, 0, s.Length);
            return l;
        }
        
        //public abstract string getRecordType();
        
        #endregion
    }
}
