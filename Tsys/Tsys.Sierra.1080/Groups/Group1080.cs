using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups
{
    public abstract class Group1080
    {
        public const char STX = (char)2;
        public const char ETX = (char)3;
        public const char FS = (char)28;
        public const char GS = (char)29;
        public const char SP = (char)32;

        public const char DELIMITER = '.';
        public const char DEVICE_CODE = 'Q';

        //US
        public const string US_CURRENCY_CODE = "840";
        
        //ENGLISH
        public const string LANGUAGE_INDICATOR = "00";

        //PST time zone differenttial
        public const string TIME_ZONE_DIFFERENTIAL = "708";

        public const string TXN_DATE_TIME_FORMAT = "MMddyyHHmmss";


        public Group1080()
        {

        }

        public abstract void Validate();

        public abstract string ToRequestString();
        
        //public abstract string ToReponseString();

    }
}
