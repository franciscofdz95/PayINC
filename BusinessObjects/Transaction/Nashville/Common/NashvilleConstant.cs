using System;


namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// Summary description for BPIConstant.
    /// </summary>
    public class NashvilleConstant
    {
        public const int MAX_SIZE = 1024;
        public const int MAX_PING = 3;
        public const int MessageLen = 2;
        //public const int HeaderLen = 11;
        public const int HeaderLen = 4;
        public const int BitMapLStateLen = 16;
        public const int BinLen = 1;
        ///  		 
        /// "Valid POS Entry Mode Code" (bit 22) CPU-ISO 054 specs/pg.29
        /// 
        public const string POS_EntryMode_Track1 = "9000";
        public const string POS_EntryMode_Track2 = "0200";
        public const string POS_EntryMode_Manual = "0100";        
        /// <summary>
        /// Message Format.See CPU-ISO format 054   specs/pg.61
        /// </summary>
        public const string CVV_NOT_PROVIDED_BY_MERCHANT = "0";
        public const string CVV_PROVIDED_BY_MERCHANT = "1";
        public const string CVV_IS_ILLEGIBLE = "2";
        public const string CVV_NOT_PROVIDED_BY_CARDHOLDER = "9";

        public const string errValidate1 = "' IS NOT ALPHANUMERIC";
        public const string errValidate2 = "' IS NOT NUMERIC";
        public const string errLength = "' HAS INVALID LENGTH";
        public const string logerrMandatory = "Following Mandatory fields are not set: ";
        public const string errField = "Invalid Character(s) and/or Invalid Length";
        /// 
        /// Message Format.See CPU-ISO format 054   specs/pg.80
        /// 
        public const string MESSAGE_TYPE_AUTH_REQUEST = "0100";//auth
        public const string MESSAGE_TYPE_AUTH_RESPONSE = "0110";
        public const string MESSAGE_TYPE_FINANCIAL_TRANSACTION_REQUEST = "0200"; 
        public const string MESSAGE_TYPE_FINANCIAL_TRANSACTION_RESPONSE = "0210";
        public const string MESSAGE_TYPE_REVERSAL_ADVICE_REQUEST = "0400";//void
        public const string MESSAGE_TYPE_REVERSAL_ADVICE_RESPONSE = "0410";
        public const string MESSAGE_TYPE_NETWORK_MANAGEMENT_REQUEST = "0800";
        public const string MESSAGE_TYPE_NETWORK_MANAGEMENT_RESPONSE = "0810";
        /// 		 
        /// Message Format.See CPU-ISO format 054 specs/pg.24
        /// 
        public const string PROCESS_CODE_AUTH = "000000";
        public const string PROCESS_CODE_AUTHTICKET = "000000";       
        public const string PROCESS_CODE_VOID = "000000";
        public const string PROCESS_CODE_NETWORKMANAGEMENT = "000000";      
       
        public const string POS_CONDITION_CODE = "0000";
        public const string ACQUIRING_INSTITUTION_IDENTIFICATION_CODE = "00";
        /// <summary>
        /// Message Format.See CPU-ISO format 054 specs/pg.48
        /// </summary>
        public const string NETWORK_MANAGEMENT_INFORMATION_CODE = "301";     

        public const int MsgByte1 = 8;		//8
        public const int MsgByte2 = 9;		//16
        public const int MsgByte3 = 10;		//24
        public const int MsgByte4 = 11;		//32
        public const int MsgByte5 = 12;		//40
        public const int MsgByte6 = 13;		//48
        public const int MsgByte7 = 14;		//56
        public const int MsgByte8 = 15;		//64
        public const int MsgByte9 = 16;		//72
        public const int MsgByte10 = 17;	//80
        public const int MsgByte11 = 18;	//88
        public const int MsgByte12 = 19;	//96
        public const int MsgByte13 = 20;	//104
        public const int MsgByte14 = 21;	//112
        public const int MsgByte15 = 22;	//120
        public const int MsgByte16 = 23;	//128
        public const int MsgByteDataPrimary = 16;  //Store data after setting all message bits		
        public const int MsgByteDataSecondary = 24;  //Store data after setting all message bits		
    }
}
