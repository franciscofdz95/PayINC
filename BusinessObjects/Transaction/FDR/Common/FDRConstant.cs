using System;


namespace PaymentXP.BusinessObjects.FDR
{
    /// <summary>
    /// Summary description for BPIConstant.
    /// </summary>
    public class FDRConstant
    {
        public const int MAX_SIZE = 1024;
        public const int MAX_PING = 3;
        public const int MessageLen = 2;
        public const int HeaderLen = 11;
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

        public const string errValidate1 = "' is not AlphaNumeric";
        public const string errValidate2 = "' is not Numeric";
        public const string errLength = "' has invalid length";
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

        public const int MsgByte1 = 10;		//8
        public const int MsgByte2 = 11;		//16
        public const int MsgByte3 = 12;		//24
        public const int MsgByte4 = 13;		//32
        public const int MsgByte5 = 14;		//40
        public const int MsgByte6 = 15;		//48
        public const int MsgByte7 = 16;		//56
        public const int MsgByte8 = 17;		//64
        public const int MsgByte9 = 18;		//72
        public const int MsgByte10 = 19;	//80
        public const int MsgByte11 = 20;	//88
        public const int MsgByte12 = 21;	//96
        public const int MsgByte13 = 22;	//104
        public const int MsgByte14 = 23;	//112
        public const int MsgByte15 = 24;	//120
        public const int MsgByte16 = 25;	//128
        public const int MsgByteData = 26;  //Store data after setting all message bits		
    }
}
