using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records
{
    public class RecordConstants
    {
        public const string SPACE = " ";
        public const char SPACEC = ' ';
        public const string ZERO = "0";
        public const char ZEROC = '0';

        public const string RECORD_TYPE_HEADER = "H";
        public const string RECORD_TYPE_PARAMETER = "P";
        public const string RECORD_TYPE_DETAIL = "D";
        public const string RECORD_TYPE_TRAILER = "T";
        public const string RECORD_TYPE_ACK = "ACK";
        public const string RECORD_TYPE_LINEITEM = "L";

        public const string DEFAULT_CARDHOLDER_MERCHANT_PHONE = "949-7881010949-7881010";
        public const string DEVELOPER_ID = "001521B222";

        public const string EMAIL_SUBJECT_EXC = "Tsys Settlement Exception";
        public const string EMAIL_SUBJECT_SUCCESS = "Tsys Settlement Batch";
        public const string AUTHPLATFORM_UID = "84449083-E94A-4C4D-94D7-C021B9DA2003";
        
        //constant (int) - Entry Mode
        public const int ENTRYMODE_MANUAL = 300;
        public const int ENTRYMODE_SWIPE = 301;
        public const int ENTRYMODE_VOICE = 302;

    }
}
