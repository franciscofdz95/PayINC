using System;
using System.Text;
using System.Collections.Generic;
using System.Text.RegularExpressions;


namespace PaymentXP.BusinessObjects.FDR
{
    /// <summary>
    /// Summary description for BPUtil.
    /// </summary>
    public class FDRUtil
    {
        private readonly Decoder m_decoder = null;

        private readonly string codeIBM2MS = "0,0;1,1;2,2;3,3;4,156;5,9;6,134;7,127;8,151;9,141;10,142;11,11;12,12;13,13;14,14;15,15;16,16;17,17;18,18;19,19;20,157;21,133;22,8;23,135;24,24;25,25;26,146;27,143;28,28;29,29;30,30;31,31;32,128;33,129;34,130;35,131;36,132;37,10;38,23;39,27;40,136;41,137;42,138;43,139;44,140;45,5;46,6;47,7;48,144;49,145;50,22;51,147;52,148;53,149;54,150;55,4;56,152;57,153;58,154;59,155;60,20;61,21;62,158;63,26;64,32;74,162;75,46;76,60;77,40;78,43;79,124;80,38;90,33;91,36;92,42;93,41;94,59;95,172;96,45;97,47;106,166;107,44;108,37;109,95;110,62;111,63;121,96;122,58;123,35;124,64;125,39;126,61;127,34;129,97;130,98;131,99;132,100;133,101;134,102;135,103;136,104;137,105;145,106;146,107;147,108;148,109;149,110;150,111;151,112;152,113;153,114;161,126;162,115;163,116;164,117;165,118;166,119;167,120;168,121;169,122;192,123;193,65;194,66;195,67;196,68;197,69;198,70;199,71;200,72;201,73;208,125;209,74;210,75;211,76;212,77;213,78;214,79;215,80;216,81;217,82;224,92;226,83;227,84;228,85;229,86;230,87;231,88;232,89;233,90;240,48;241,49;242,50;243,51;244,52;245,53;246,54;247,55;248,56;249,57;255,159;176,94";
        private Dictionary<byte, byte> ms2ibm = new Dictionary<byte, byte>();
        private Dictionary<byte, byte> ibm2ms = new Dictionary<byte, byte>();

        public FDRUtil()
        {
            this.m_decoder = Encoding.ASCII.GetDecoder();

            string[] pairs = codeIBM2MS.Split(';');
            for (int i = 0; i < pairs.Length; i++)
            {
                string[] couple = pairs[i].Split(',');
                byte ibm = Convert.ToByte(couple[0]);
                byte ms = Convert.ToByte(couple[1]);
                ms2ibm[ms] = ibm;
                ibm2ms[ibm] = ms;
            }
        }        

        #region "public method"

        #region "string ByteArray2String"
        public string ByteArray2String(int index, int Length, byte[] byteArr)
        {
            string str = "";
            int toLength = index + Length;
            if (toLength > byteArr.Length)
                toLength = byteArr.Length;

            for (int i = index; i < toLength; i++)
            {
                char c0 = (char)byteArr[i];
                str += c0;
            }

            return (str);
        }
        #endregion

        #region "string ByteArray2String"
        //Convert Byte Array to string till Length specified
        public string ByteArray2String(int Length, byte[] byteArr)
        {
            string str = "";

            if (Length > byteArr.Length)
                Length = byteArr.Length;

            for (int i = 0; i < Length; i++)
            {
                char c0 = (char)byteArr[i];
                str += c0;
            }

            return (str);
        }
        #endregion

        #region "byte[] String2ByteArray"
        public byte[] String2ByteArray(string str)
        {            
            byte[] buf = new byte[str.Length];
            for (int i = 0; i < str.Length; i++)
                buf[i] = (byte)str[i];
            return buf;
        }
        #endregion

        #region "byte[] GetPackedByte"
        //try string with only numbers
        public byte[] GetPackedByte(string str)
        {
            byte[] tmp = null;
            
            str = str.Trim();
            int length = str.Length;
            if (length % 2 == 1)
            {
                str = str.PadLeft(length + 1, '0');
            }
            length = str.Length;
            int numOfByte = length / 2;
            tmp = new byte[numOfByte];
            for (int i = 0; i < length; i = i + 2)
            {
                byte First = (byte)int.Parse(str.Substring(i, 1));
                byte Second = (byte)int.Parse(str.Substring(i + 1, 1));
                tmp[i / 2] = (byte)(First * 16 + Second);
            }
           
            return tmp;
        }
        #endregion

        #region "string unPackedByte"
        public string unPackedByte(byte[] data)
        {
            string strTmp = string.Empty;
            int length = data.Length;
            for (int i = 0; i < length; i++)
            {
                byte first = (byte)(data[i] & 0xF0);
                byte second = (byte)(data[i] & 0x0F);
                int FirstDigit = first >> 4;
                strTmp += FirstDigit.ToString() + second.ToString();
            }

            return strTmp;
        }
        #endregion

        #region "byte[] GetPackedByteForEqual"
        public byte[] GetPackedByteForEqual(string strOriginal)
        {
            byte[] tmp = GetPackedByteAddZeroAtBegin(strOriginal);
            byte[] finalBytes = new byte[tmp.Length];
            byte lengthByte = (byte)strOriginal.Length;    
            for (int i = 0; i < finalBytes.Length; i++)
            {
                finalBytes[i] = tmp[i];
            }
            return finalBytes;
        }
        #endregion

        #region "byte[] GetPackedByteAddZeroAtBegin"
        public byte[] GetPackedByteAddZeroAtBegin(string str)
        {
            int length = str.Length;
            int indexOfEqual = str.IndexOf('=');
            str = str.Replace('=', '0');
            if (length % 2 == 1)
            {
                str = "0" + str;
                indexOfEqual++;
            }
            length = str.Length;
            int numOfByte = length / 2;
            byte[] tmp = new byte[numOfByte];
            for (int i = 0; i < length; i = i + 2)
            {
                byte First = (byte)int.Parse(str.Substring(i, 1));
                if (i == indexOfEqual) First = 0x0D;
                byte Second = (byte)int.Parse(str.Substring(i + 1, 1));
                if ((i + 1) == indexOfEqual) Second = 0x0D;
                tmp[i / 2] = (byte)(First * 16 + Second);
            }
            return tmp;
        }
        #endregion

        #region "byte[] ConvertToIBMbyte"
        public byte[] ConvertToIBMbyte(byte[] msBytes)
        {
            byte[] buf = new byte[msBytes.Length];
            for (int i = 0; i < msBytes.Length; i++)
                buf[i] = ms2ibm[msBytes[i]];
            return buf;
        }
        #endregion

        #region " byte[] ConvertToMSByte"
        public byte[] ConvertToMSByte(byte[] ibmBytes)
        {
            byte[] buf = new byte[ibmBytes.Length];
            for (int i = 0; i < ibmBytes.Length; i++)
                buf[i] = ibm2ms[ibmBytes[i]];
            return buf;
        }
        #endregion

        #region " string GetMsgType() "

        public string GetMsgType(TransTypeID iProcesscode)
        {
            string msgType = string.Empty;

            switch (iProcesscode)
            {
                case TransTypeID.CCAuthorize:

                    msgType = FDRConstant.MESSAGE_TYPE_AUTH_REQUEST;
                    break;

                case TransTypeID.CCCharge:

                    msgType = FDRConstant.MESSAGE_TYPE_FINANCIAL_TRANSACTION_REQUEST;
                    break;

                case TransTypeID.CCVoid:

                    msgType = FDRConstant.MESSAGE_TYPE_REVERSAL_ADVICE_REQUEST;
                    break;

                case TransTypeID.CCCommTest:

                    msgType = FDRConstant.MESSAGE_TYPE_NETWORK_MANAGEMENT_REQUEST;
                    break;
            }

            return msgType;
        }

        #endregion

        #region "string GetAVSCheckAuthData"
        ///    
        /// Check for field 123. See CPU-ISO format 054 specs/pg.58 
        /// 
        public string GetAVSCheckAuthData(string strAddress, string strZip)
        {
            string strReturn = "";

            if (strAddress.Length > 0 || strZip.Length > 0)
            {
                //strZip = strZip.PadRight(9, ' ');
                strZip = strZip.PadRight(9, ' ').Substring(0, 9);



                //strAddress = strAddress.PadRight(20, ' ');
                if (strAddress.Length > 20)
                    strAddress = strAddress.Substring(0, 20);

                strReturn = strZip + strAddress;

            }
            return strReturn;

        }
        //public bool CheckAVSAuthData(string strAddress, string strZip)
        //{
        //    string strReturn = string.Empty;

        //    bool isvalid = false;

        //    if (strAddress.Length > 0 || strZip.Length > 0)
        //    {
        //        isvalid = this.IsNumericTest(strZip.Trim());

        //        if (isvalid)                
        //            strZip = strZip.PadRight(9, ' ').Substring(0,9);
                
        //        if (isvalid)
        //        {
        //            if (strAddress.Length > 20)
        //                strAddress = strAddress.Substring(0, 20);

        //            isvalid = this.IsAlphaNumericPeriodSpaceTest(strAddress);
        //        }                                                
        //    }

        //    return isvalid;
        //}


        #endregion

        #region "string GetCVV2Data"        
        public string GetCVV2Data(string strCVV)
        {
            string strReturn = "";
            if (strCVV.Length > 0)            
                strReturn = FDRConstant.CVV_PROVIDED_BY_MERCHANT + strCVV;            
            else            
                strReturn = FDRConstant.CVV_NOT_PROVIDED_BY_MERCHANT;
            
            return strReturn;            
        }
        #endregion

        #region "bool IsValidLength"
        public bool IsValidLength(string testString, int iLength)
        {
            if (testString.Length == iLength)
                return true;
            else
                return false;
        }
        #endregion

        #region "bool IsValidVARLength"
        public bool IsValidVARLength(string testString, int iLength)
        {
            //if (testString.Length < 1 || testString.Length > iLength)
            //    return false;
            if (testString.Length > iLength)
                return false;
            else
                return true;
        }
        #endregion

        #region "bool IsNumeric"
        public bool IsNumeric(string testString)
        {
            char[] charVal = testString.ToCharArray();
            for (int i = 0; i < testString.Length; i++)
            {
                //Check for number & . (point) value
                //if ("0123456789.-".IndexOf(charVal[i]) < 0)
                if ("0123456789.".IndexOf(charVal[i]) < 0)
                    return false;
            }
            return true;
        }
        #endregion

        #region "bool IsAlphaNumeric"
        public bool IsAlphaNumeric(string strToCheck)
        {
            
            ////RegEx will match for the string other then "a-zA-Z0-9= ^",
            //Regex objAlphaNumericPattern = new Regex("[^a-zA-Z0-9=+ ^]");

            //return !objAlphaNumericPattern.IsMatch(strToCheck);

            bool ismatch = Regex.IsMatch(strToCheck, @"^([\w\.=+^/]|\s)*$");

            return ismatch;

            
             
            
            //bool perform = true;

            //if (string.IsNullOrEmpty(strToCheck))
            //    perform = false;

            //if (perform)
            //{
            //    for (int i = 0; i < strToCheck.Length; i++)
            //    {
            //        if (!(char.IsLetter(strToCheck[i])) && (!(char.IsNumber(strToCheck[i]))))
            //            perform = false;
            //    }
            //}

            //return perform;
            
        }
        #endregion

        #region "void ValidateNumericField"
        public void ValidateNumericField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool ValidData = false;
            //Check the valid length
            if (IsValidLength(testString, length))
            {
                //Check if field is numeric
                if (IsNumeric(testString))
                    ValidData = true;
                else
                    FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errValidate2);
            }
            else
                FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errLength);

            if (DataElement.bValidData)		//If bValidData is already false, maintain its state
                DataElement.bValidData = ValidData;
        }
        #endregion

        #region "void ValidateAlphaNumericField"
        public void ValidateAlphaNumericField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool ValidData = false;
            //Check the valid length
            if (IsValidLength(testString, length))
            {
                //Check if field is numeric
                if (IsAlphaNumeric(testString))
                    ValidData = true;
                else
                    FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errValidate1);
            }
            else
                FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errLength);

            if (DataElement.bValidData)		//If bValidData is already false, maintain its state
                DataElement.bValidData = ValidData;
        }
        #endregion

        #region "void ValidateAlphaNumericVARField"
        public void ValidateAlphaNumericVARField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool ValidData = false;
            //Check the valid length
            if (IsValidVARLength(testString, length))
            {
                //Check if field is numeric
                if (IsAlphaNumeric(testString))
                    ValidData = true;
                else
                    FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errValidate1);
            }
            else
                FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errLength);

            if (DataElement.bValidData)		//If bValidData is already false, maintain its state
                DataElement.bValidData = ValidData;
        }
        #endregion

        #region "void ValidateVARField"
        public void ValidateVARField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool ValidData = false;
            //Check the valid length
            if (IsValidVARLength(testString, length))
            {
                //Check if field is numeric
                if (IsNumeric(testString))
                    ValidData = true;
                else
                    FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errValidate2);
            }
            else
                FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errLength);

            if (DataElement.bValidData)		//If bValidData is already false, maintain its state
                DataElement.bValidData = ValidData;
        }

        public void ValidateNumericWithSpaceVARField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool ValidData = false;
            //Check the valid length
            if (IsValidVARLength(testString, length))
            {
                //Check if field is numeric
                if (IsNumericNoPeriodWithSpaceTest(testString))
                    ValidData = true;
                else
                    FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errValidate2);
            }
            else
                FDRLogger.LogInputDatatError(bitnum, testString, FDRConstant.errLength);

            if (DataElement.bValidData)		//If bValidData is already false, maintain its state
                DataElement.bValidData = ValidData;
        }
        #endregion

        public bool IsNumericTest(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    if (!char.IsDigit(value[i]))
                        return false;
                }
            }

            return true;
        }

        public string MakeIntoNumeric(string value)
        {
            string strReturn = string.Empty;

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    // 48 - 57 (0-9)
                    if ((int)value[i] >= 48 && (int)value[i] <= 57)
                        strReturn += value[i];
                }
            }

            return strReturn;
        }

        public bool IsAlphaNumericPeriodSpaceTest(string value)
        {
            // value = "01234567890 .ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    //if (!(char.IsLetterOrDigit(value[i]) || (int)value[i] == 32 || (int)value[i] == 46))
                    if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || ((int)value[i] >= 65 && (int)value[i] <= 90) || ((int)value[i] >= 97 && (int)value[i] <= 122)) || (int)value[i] == 32 || (int)value[i] == 46))
                        return false;
                }
            }

            return true;
        }

        public string MakeIntoAlphaNumericPeriodSpace(string value)
        {
            //value = "01234567890 .ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            string strReturn = string.Empty;

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                     // 48 - 57 (0-9)    // 65 - 90 (A-Z)    // 97 - 122 (a-z)   // 32 - space   // 46 - period

                    if (( ((int)value[i] >= 48 && (int)value[i] <= 57) ||
                          ((int)value[i] >= 65 && (int)value[i] <= 90) ||
                          ((int)value[i] >= 97 && (int)value[i] <= 122)) ||
                          (int)value[i] == 32 || (int)value[i] == 46)
                    {
                        strReturn += value[i];
                    }
                }
            }

            return strReturn;
        }

        public bool IsAlphaNumericNoPeriodSpaceTest(string value)
        {
            // value = "01234567890 .ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || ((int)value[i] >= 65 && (int)value[i] <= 90) || ((int)value[i] >= 97 && (int)value[i] <= 122))))
                        return false;
                }
            }

            return true;
        }

        public string MakeIntoAlphaNumericNoPeriodSpace(string value)
        {
            // value = "01234567890 .ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            string strReturn = string.Empty;

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    // 48 - 57 (0-9)   // 65 - 90 (A-Z)   // 97 - 122 (a-z)
                    if (((int)value[i] >= 48 && (int)value[i] <= 57) ||
                         ((int)value[i] >= 65 && (int)value[i] <= 90) ||
                         ((int)value[i] >= 97 && (int)value[i] <= 122))
                    {
                        strReturn += value[i];
                    }
                }
            }

            return strReturn;
        }

        public string MakeIntoAlphaNumericNoPeriodWithSpace(string value)
        {
            //value = "01234567890 ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            string strReturn = string.Empty;

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    // 48 - 57 (0-9)    // 65 - 90 (A-Z)    // 97 - 122 (a-z)   // 32 - space   // 46 - period

                    if ((((int)value[i] >= 48 && (int)value[i] <= 57) ||
                          ((int)value[i] >= 65 && (int)value[i] <= 90) ||
                          ((int)value[i] >= 97 && (int)value[i] <= 122)) ||
                          (int)value[i] == 32)
                    {
                        strReturn += value[i];
                    }
                }
            }

            return strReturn;
        }

        public bool IsAlphaNumericNoPeriodWithSpaceTest(string value)
        {
            // value = "01234567890 ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    //if (!(char.IsLetterOrDigit(value[i]) || (int)value[i] == 32 || (int)value[i] == 46))
                    if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || ((int)value[i] >= 65 && (int)value[i] <= 90) || ((int)value[i] >= 97 && (int)value[i] <= 122)) || (int)value[i] == 32))
                        return false;
                }
            }

            return true;
        }

        public bool IsNumericNoPeriodWithSpaceTest(string value)
        {
            // value = "01234567890 ";

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {                    
                    if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || (int)value[i] == 32)))
                        return false;
                }
            }

            return true;
        }

        #endregion
    }
}
