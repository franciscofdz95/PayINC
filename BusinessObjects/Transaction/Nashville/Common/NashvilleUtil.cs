using System;
using System.Text;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;


namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// Summary description for BPUtil.
    /// </summary>
    public class NashvilleUtil
    {
        private readonly Decoder m_decoder = null;

        private readonly string codeIBM2MS = "0,0;1,1;2,2;3,3;4,156;5,9;6,134;7,127;8,151;9,141;10,142;11,11;12,12;13,13;14,14;15,15;16,16;17,17;18,18;19,19;20,157;21,133;22,8;23,135;24,24;25,25;26,146;27,143;28,28;29,29;30,30;31,31;32,128;33,129;34,130;35,131;36,132;37,10;38,23;39,27;40,136;41,137;42,138;43,139;44,140;45,5;46,6;47,7;48,144;49,145;50,22;51,147;52,148;53,149;54,150;55,4;56,152;57,153;58,154;59,155;60,20;61,21;62,158;63,26;64,32;74,162;75,46;76,60;77,40;78,43;79,124;80,38;90,33;91,36;92,42;93,41;94,59;95,172;96,45;97,47;106,166;107,44;108,37;109,95;110,62;111,63;121,96;122,58;123,35;124,64;125,39;126,61;127,34;129,97;130,98;131,99;132,100;133,101;134,102;135,103;136,104;137,105;145,106;146,107;147,108;148,109;149,110;150,111;151,112;152,113;153,114;161,126;162,115;163,116;164,117;165,118;166,119;167,120;168,121;169,122;192,123;193,65;194,66;195,67;196,68;197,69;198,70;199,71;200,72;201,73;208,125;209,74;210,75;211,76;212,77;213,78;214,79;215,80;216,81;217,82;224,92;226,83;227,84;228,85;229,86;230,87;231,88;232,89;233,90;240,48;241,49;242,50;243,51;244,52;245,53;246,54;247,55;248,56;249,57;255,159;176,94";
        private Dictionary<byte, byte> ms2ibm = new Dictionary<byte, byte>();
        private Dictionary<byte, byte> ibm2ms = new Dictionary<byte, byte>();

        public NashvilleUtil()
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
        //Ani: DM-4517
        //public string ByteArray2String(int index, int Length, byte[] byteArr)
        //{
        //    string str = "";
        //    int toLength = index + Length;
        //    if (toLength > byteArr.Length)
        //        toLength = byteArr.Length;

        //    for (int i = index; i < toLength; i++)
        //    {
        //        char c0 = (char)byteArr[i];
        //        str += c0;
        //    }

        //    return (str);
        //}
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
            //byte[] tmp = null;

            //str = str.Trim();
            //int length = str.Length;
            //if (length % 2 == 1)
            //{
            //    str = str.PadLeft(length + 1, '0');
            //}
            //length = str.Length;
            //int numOfByte = length / 2;
            //tmp = new byte[numOfByte];
            //for (int i = 0; i < length; i = i + 2)
            //{
            //    byte First = (byte)int.Parse(str.Substring(i, 1));
            //    byte Second = (byte)int.Parse(str.Substring(i + 1, 1));
            //    tmp[i / 2] = (byte)(First * 16 + Second);
            //}

            //return tmp;

            return this.GetPackedByte(str, Pad.Left);
        }

        public byte[] GetPackedByte(string str, Pad pad)
        {
            byte[] tmp = null;

            str = str.Trim();
            int length = str.Length;

            if (length % 2 == 1)
            {
                switch (pad)
                {
                    case Pad.Right:
                        str = str.PadRight(length + 1, '0');
                        break;
                    default:
                        str = str.PadLeft(length + 1, '0');
                        break;
                }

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
        //Ani: DM-4517
        //public byte[] ConvertToIBMbyte(byte[] msBytes)
        //{
        //    byte[] buf = new byte[msBytes.Length];
        //    for (int i = 0; i < msBytes.Length; i++)
        //        buf[i] = ms2ibm[msBytes[i]];
        //    return buf;
        //}
        #endregion

        #region " byte[] ConvertToMSByte"
        //Ani: DM-4517
        //public byte[] ConvertToMSByte(byte[] ibmBytes)
        //{
        //    byte[] buf = new byte[ibmBytes.Length];
        //    for (int i = 0; i < ibmBytes.Length; i++)
        //        buf[i] = ibm2ms[ibmBytes[i]];
        //    return buf;
        //}
        #endregion

        #region " string GetMsgType() "

        public string GetMsgType(TransTypeID iProcesscode)
        {
            string msgType = string.Empty;

            switch (iProcesscode)
            {
                case TransTypeID.CCAuthorize:

                    msgType = NashvilleConstant.MESSAGE_TYPE_AUTH_REQUEST;
                    break;

                case TransTypeID.CCAuthorizePartial:

                    // partial reversal (not currently supported on V4)
                    msgType = NashvilleConstant.MESSAGE_TYPE_REVERSAL_ADVICE_REQUEST;
                    break;

                case TransTypeID.CCCharge:

                    msgType = NashvilleConstant.MESSAGE_TYPE_AUTH_REQUEST;
                    break;

                case TransTypeID.CCVoid:

                    msgType = NashvilleConstant.MESSAGE_TYPE_REVERSAL_ADVICE_REQUEST;
                    break;

                case TransTypeID.CCCommTest:

                    msgType = NashvilleConstant.MESSAGE_TYPE_NETWORK_MANAGEMENT_REQUEST;
                    break;

                case TransTypeID.CCReturn:
                case TransTypeID.CCReturnBlind:
                    msgType = NashvilleConstant.MESSAGE_TYPE_AUTH_REQUEST;
                    break;

                case TransTypeID.CCCreditReversal:
                    msgType = NashvilleConstant.MESSAGE_TYPE_REVERSAL_ADVICE_REQUEST;
                    break;

            }
            
            return msgType;
        }

        #endregion

        #region "string GetAVSCheckAuthData"
        ///    
        /// Check for field 123. See CPU-ISO format 054 specs/pg.58 
        /// 
        //Ani: DM-4517
        //public string GetAVSCheckAuthData(string strAddress, string strZip)
        //{
        //    string strReturn = "";

        //    if (strAddress.Length > 0 || strZip.Length > 0)
        //    {
        //        //strZip = strZip.PadRight(9, ' ');
        //        strZip = strZip.PadRight(9, ' ').Substring(0, 9);



        //        //strAddress = strAddress.PadRight(20, ' ');
        //        if (strAddress.Length > 20)
        //            strAddress = strAddress.Substring(0, 20);

        //        strReturn = strZip + strAddress;

        //    }
        //    return strReturn;

        //}
        //Ani: DM-4517 End below code was already commented not part of my story.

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
        //Ani: DM-4517
        //public string GetCVV2Data(string strCVV)
        //{
        //    string strReturn = "";
        //    if (strCVV.Length > 0)
        //        strReturn = NashvilleConstant.CVV_PROVIDED_BY_MERCHANT + strCVV;
        //    else
        //        strReturn = NashvilleConstant.CVV_NOT_PROVIDED_BY_MERCHANT;

        //    return strReturn;
        //}
        #endregion

        public void ValidateDecimalField(string testString, decimal minValue, decimal maxValue, DataElement.BitNum bitnum)
        {
            bool validData = false;

            if (IsDecimal(testString))
            {
                decimal d = decimal.Parse(testString);

                if (d >= minValue && d <= maxValue)
                    validData = true;
                else
                    NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errLength);
            }
            else
            {
                NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errValidate2);
            }

            if (DataElement.bValidData)		// if DataElement.bValidData is already false, maintain its state.
                DataElement.bValidData = validData;
        }

        public void ValidateNumericField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool validData = false;

            if (IsValidLength(testString, length))
            {
                if (IsNumeric(testString))
                    validData = true;
                else
                    NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errValidate2);
            }
            else
            {
                NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errLength);
            }

            if (DataElement.bValidData)		// if DataElement.bValidData is already false, maintain its state.
                DataElement.bValidData = validData;
        }

        //Ani: DM-4517
        //public void ValidateNumericVARField(string testString, int length, DataElement.BitNum bitnum)
        //{
        //    bool validData = false;

        //    if (IsValidVARLength(testString, length))
        //    {
        //        if (IsNumeric(testString))
        //            validData = true;
        //        else
        //            NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errValidate2);
        //    }
        //    else
        //    {
        //        NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errLength);
        //    }

        //    if (DataElement.bValidData)		// if DataElement.bValidData is already false, maintain its state.
        //        DataElement.bValidData = validData;
        //}

        public void ValidateAlphaNumericField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool validData = false;

            if (IsValidLength(testString, length))
            {
                if (IsAlphaNumericNoPeriodSpace(testString))
                    validData = true;
                else
                    NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errValidate1);
            }
            else
                NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errLength);

            if (DataElement.bValidData)		// if DataElement.bValidData is already false, maintain its state.
                DataElement.bValidData = validData;
        }

        public void ValidateAlphaNumericFieldWithSpace(string testString, int length, DataElement.BitNum bitnum)
        {
            bool validData = false;

            if (IsValidLength(testString, length))
            {
                if (IsAlphaNumericPeriodSpaceTest(testString))
                    validData = true;
                else
                    NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errValidate1);
            }
            else
                NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errLength);

            if (DataElement.bValidData)		// if DataElement.bValidData is already false, maintain its state.
                DataElement.bValidData = validData;
        }

        public void ValidateAlphaNumericVARField(string testString, int length, DataElement.BitNum bitnum)
        {
            bool validData = false;

            if (IsValidVARLength(testString, length))
            {
                if (IsAlphaNumericNoPeriodSpace(testString))
                    validData = true;
                else
                    NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errValidate1);
            }
            else
                NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errLength);

            if (DataElement.bValidData)		//If bValidData is already false, maintain its state
                DataElement.bValidData = validData;
        }

        public void ValidateAlphaNumericVARField2(string testString, int length, DataElement.BitNum bitnum)
        {
            bool validData = false;

            if (IsValidVARLength(testString, length))
            {
                if (IsAlphaNumericPeriodSpaceTest(testString))
                    validData = true;
                else
                    NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errValidate1);
            }
            else
                NashvilleLogger.LogInputDatatError(bitnum, testString, NashvilleConstant.errLength);

            if (DataElement.bValidData)		//If bValidData is already false, maintain its state
                DataElement.bValidData = validData;
        }

        public bool IsValidLength(string testString, int iLength)
        {
            return testString.Length == iLength ? true : false;
        }

        public bool IsValidVARLength(string testString, int iLength)
        {
            if (testString.Length > iLength)
                return false;
            else
                return true;
        }

        public bool IsNumeric(string value)
        {
            // value = "01234567890";

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    if (!((int)value[i] >= 48 && (int)value[i] <= 57))
                        return false;
                }
            }

            return true;
        }

        public bool IsDecimal(string value)
        {
            try
            {
                if (!string.IsNullOrEmpty(value))
                {
                    decimal d = decimal.Parse(value);
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        #region "bool IsAlphaNumeric"
        //Ani: DM-4517
        //public bool IsAlphaNumeric(string strToCheck)
        //{

        //    ////RegEx will match for the string other then "a-zA-Z0-9= ^",
        //    //Regex objAlphaNumericPattern = new Regex("[^a-zA-Z0-9=+ ^]");

        //    //return !objAlphaNumericPattern.IsMatch(strToCheck);

        //    bool ismatch = Regex.IsMatch(strToCheck, @"^([\w\.=+^/]|\s)*$");

        //    return ismatch;




        //    //bool perform = true;

        //    //if (string.IsNullOrEmpty(strToCheck))
        //    //    perform = false;

        //    //if (perform)
        //    //{
        //    //    for (int i = 0; i < strToCheck.Length; i++)
        //    //    {
        //    //        if (!(char.IsLetter(strToCheck[i])) && (!(char.IsNumber(strToCheck[i]))))
        //    //            perform = false;
        //    //    }
        //    //}

        //    //return perform;

        //}
        #endregion

        //Ani: DM-4517
        //public string MakeIntoNumeric(string value)
        //{
        //    string strReturn = string.Empty;

        //    if (!string.IsNullOrEmpty(value))
        //    {
        //        for (int i = 0; i < value.Length; i++)
        //        {
        //            // 48 - 57 (0-9)
        //            if ((int)value[i] >= 48 && (int)value[i] <= 57)
        //                strReturn += value[i];
        //        }
        //    }

        //    return strReturn;
        //}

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

                    if ((((int)value[i] >= 48 && (int)value[i] <= 57) ||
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

        public bool IsAlphaNumericNoPeriodSpace(string value)
        {
            // value = "01234567890ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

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

        //Ani: DM-4517
        //public string MakeIntoAlphaNumericNoPeriodSpace(string value)
        //{
        //    // value = "01234567890 .ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        //    string strReturn = string.Empty;

        //    if (!string.IsNullOrEmpty(value))
        //    {
        //        for (int i = 0; i < value.Length; i++)
        //        {
        //            // 48 - 57 (0-9)   // 65 - 90 (A-Z)   // 97 - 122 (a-z)
        //            if (((int)value[i] >= 48 && (int)value[i] <= 57) ||
        //                 ((int)value[i] >= 65 && (int)value[i] <= 90) ||
        //                 ((int)value[i] >= 97 && (int)value[i] <= 122))
        //            {
        //                strReturn += value[i];
        //            }
        //        }
        //    }

        //    return strReturn;
        //}

        #endregion
        //Ani: DM-4517
        //public string GetField025POSConditionCode(CardType type)
        //{
        //    switch (type)
        //    {
        //        case CardType.CT_305_MasterCard_05_16:
        //        case CardType.CT_315_MasterCard_07_16:
        //        //case CardType.CT_305_MasterCard_36_16:
        //        case CardType.CT_306_VISA_04_16:
        //        case CardType.CT_307_AMEX_03_15:
        //            return "59";  // ecommerce
        //        case CardType.CT_310_Diners_03_14:
        //        case CardType.CT_302_Discover_06_16:
        //        case CardType.CT_309_JCB_03_16:
        //            return "08";  // ecommerce                    
        //        default:
        //            return "59";

        //    }
        //}

        public string GetField025POSConditionCode(string classification, CardType cardType, string entryMode, string sourceApp, bool isRecurring, bool isPrepaidCard, decimal trxAmount, CreditCardTransaction m_inputInfo)
        {
            switch (classification)
            {
                case "00":             // RETAIL

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                            //Added 0901 per Fiserv log analysis  - Paysafe_retail_Auth_Analysis_report_021320_Report_2142020_114020400.xlsx
                            if (entryMode == "0902")  // Swiped: Normal Presentment (i.e., customer is present with card) //entryMode == "0901" ||
                                return "00";
                            else if (trxAmount == 0)
                            {
                                if (string.IsNullOrEmpty(m_inputInfo.BillingAddress) && string.IsNullOrEmpty(m_inputInfo.BillingZip))
                                    return "51";
                                else
                                    return "52";
                            }
                            else
                                return "71";          // Card Present — Magnetic Stripe Cannot be Read   

                        case CardType.CT_310_Diners_03_14:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_307_AMEX_03_15:

                            if (entryMode == "0902")
                                return "00";
                            else if (trxAmount == 0)
                            {
                                if (string.IsNullOrEmpty(m_inputInfo.BillingAddress) && string.IsNullOrEmpty(m_inputInfo.BillingZip))
                                    return "51";
                                else
                                    return "52";
                            }
                            else
                                return "00";

                        default:
                            return "08";  // mail/phone order
                    }

                case "08":  // MOTO

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_310_Diners_03_14:
                        case CardType.CT_309_JCB_03_16:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }
                            if (trxAmount == 0)
                            {
                                if (string.IsNullOrEmpty(m_inputInfo.BillingAddress) && string.IsNullOrEmpty(m_inputInfo.BillingZip))
                                    return "51";
                                else
                                    return "52";
                            }
                            //2. Master Card and AMEX Recurring MIT Bit 025 = 04
                            //3. All MITSubsequest transactions Bit 025 = 04
                                //code change done for PXP-14763 by koshlendra
                            else if ((m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) || m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING))
                                && ((cardType == CardType.CT_305_MasterCard_05_16 || cardType == CardType.CT_315_MasterCard_07_16 || cardType == CardType.CT_305_MasterCard_36_16 
                                || cardType == CardType.CT_307_AMEX_03_15) && trxAmount > 0))
                                return "04";

                            return "08";  // moto

                        default:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }

                            return "08";
                    }

                default:                                 // ALL OTHERS (ECOMMERCE)

                    switch (cardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_310_Diners_03_14:
                        case CardType.CT_309_JCB_03_16:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }
                            if (trxAmount == 0)
                                if(string.IsNullOrEmpty(m_inputInfo.BillingAddress) && string.IsNullOrEmpty(m_inputInfo.BillingZip))
                                    return "51";
                                else
                                    return "52";

                            //2. Master Card and AMEX Recurring MIT Bit 025 = 04
                            //3. All MITSubsequest transactions Bit 025 = 04
                                //code chnages for PXP-14763 by koshlendra
                            else if ((m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) || m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) )
                                && ((cardType == CardType.CT_305_MasterCard_05_16 || cardType == CardType.CT_315_MasterCard_07_16 || cardType == CardType.CT_305_MasterCard_36_16 
                                || cardType == CardType.CT_307_AMEX_03_15) && trxAmount > 0))
                                return "04";
                            else
                                return "59";  // ecommerce  
                        default:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }

                            return "08";  // moto
                    }
            }
        }

        //Ani:Start
        public string GetField025POSConditionCode(string classification, CardType cardType, string entryMode, string sourceApp, bool isRecurring, bool isPrepaidCard, bool isRecurringSubSequent, decimal trxAmount, CreditCardTransaction m_inputInfo)
        {
            switch (classification)
            {
                case "00":             // RETAIL

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            if (entryMode == "0902")  // Swiped: Normal Presentment (i.e., customer is present with card)
                                return "00";
                            else
                                return "71";          // Card Present — Magnetic Stripe Cannot be Read   

                        case CardType.CT_310_Diners_03_14:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_307_AMEX_03_15:

                            if (entryMode == "0902")
                                return "00";
                            else
                                return "00";

                        default:
                            return "08";  // mail/phone order
                    }

                case "08":  // MOTO

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                //1. For All card types if amount os 0 then Bit 025 = 52
                                if (trxAmount == 0)
                                    return "52";
                                //2. Master Card and AMEX Recurring MIT Bit 025 = 04
                                //3. All MITSubsequest transactions Bit 025 = 04
                                else if (isRecurringSubSequent || ((cardType == CardType.CT_305_MasterCard_05_16 || cardType == CardType.CT_315_MasterCard_07_16
                                           || cardType == CardType.CT_307_AMEX_03_15) && trxAmount > 0))
                                    return "04";


                               // else if ((cardType.Equals(CardType.CT_307_AMEX_03_15) || cardType.Equals(CardType.CT_305_MasterCard_05_16)
                               //|| cardType.Equals(CardType.CT_315_MasterCard_07_16) || cardType.Equals(CardType.CT_305_MasterCard_36_16)) && trxAmount > 0) 
                               //     return "04";
                                else
                                    return "08";
                            }
                            //1. For all card type and Recurring first transaction if amount = 0 then Bit025 = 52
                            else if (trxAmount == 0)
                            {
                                return "52";
                            }
                            else if (cardType.Equals(CardType.CT_307_AMEX_03_15) &&m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && trxAmount > 0)
                            {
                                return "04";
                            }
                            else if (cardType == CardType.CT_302_Discover_06_16 && trxAmount == 0)
                                return "52";
                            else
                            {
                                return "08";  // moto
                            }
                        default:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                if (isRecurringSubSequent)
                                    return "04";
                                else
                                    return "08";
                            }

                            return "08";
                    }

                default:                                 // ALL OTHERS (ECOMMERCE)

                    switch (cardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_307_AMEX_03_15:
                            string bit25Value = string.Empty;
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                //1. For all card type and Recurring first transaction if amount = 0 then Bit025 = 52 
                                if (trxAmount == 0)
                                    bit25Value = "52";

                                //2. Master Card and AMEX Recurring MIT Bit 025 = 04
                                //3. All MITSubsequest transactions Bit 025 = 04
                                else if (isRecurringSubSequent
                                    || ((cardType.Equals(CardType.CT_307_AMEX_03_15) || cardType.Equals(CardType.CT_305_MasterCard_05_16)
                                        || cardType.Equals(CardType.CT_315_MasterCard_07_16) || cardType.Equals(CardType.CT_305_MasterCard_36_16))
                                    // && trxAmount > 0
                                        )
                                    )
                                    bit25Value = "04";


                                //4. For Ecomm if Transaction amount > 0  then Bit 025 = 59
                                //5. For EComm if Visa card Bit 025 = 59
                                else if (trxAmount > 0 || cardType.Equals(CardType.CT_306_VISA_04_16))
                                    bit25Value = "59";  // ecommerce 

                                //6. For EComm if Discover card Bit 025 = 08
                                else if (trxAmount > 0 || cardType.Equals(CardType.CT_302_Discover_06_16))
                                    bit25Value = "08";  // ecommerce 

                                //else if ((cardType.Equals(CardType.CT_307_AMEX_03_15) || cardType.Equals(CardType.CT_305_MasterCard_05_16)
                                //||cardType.Equals(CardType.CT_315_MasterCard_07_16)||cardType.Equals(CardType.CT_305_MasterCard_36_16))&& trxAmount>0 )
                                //    bit25Value = "04";  // ecommerce 
                            }
                            //1. For all card type and Recurring first transaction if amount = 0 then Bit025 = 52
                            else if (trxAmount == 0)
                            {
                                    bit25Value = "52";
                            }
                            else if (cardType.Equals(CardType.CT_307_AMEX_03_15) && m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && trxAmount > 0)
                            {
                                bit25Value = "04";  // ecommerce 
                            }
                            else if (cardType.Equals(CardType.CT_302_Discover_06_16))
                            {
                                //Discover Ecomm: The transaction amounts are different. For any $0.0 transaction that has AVS,the Bit 25 should be 52.
                                // For Ecommerce DS, the bit 25 should be 59 when transaction amount is > $0.0.
                                if (trxAmount > 0)
                                    bit25Value = "59";
                                else
                                    bit25Value = "52";  // ecommerce 

                            }
                            else
                                bit25Value = "59";  // ecommerce 

                            return bit25Value;

                        default:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard && isRecurringSubSequent)
                            {
                                return "04";
                            }
                            //SC-Reversal only
                            else if (cardType.Equals(CardType.CT_310_Diners_03_14) || cardType.Equals(CardType.CT_309_JCB_03_16))
                                return "59";
                            else
                                return "08";  // moto
                    }
            }
        }

        //Ani: END
        //Ani: Start: VPR
        //Overloaded method for VPR
        public string GetField025POSConditionCode(string classification, CardType cardType, string entryMode, string sourceApp, bool isRecurring, bool isPrepaidCard, TransTypeID transTypeID, bool isOnlineRefundAuth)
        {
            switch (classification)
            {
                case "00":             // RETAIL

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            if (entryMode == "0902")  // Swiped: Normal Presentment (i.e., customer is present with card)
                                return "00";
                            else
                                return "71";          // Card Present — Magnetic Stripe Cannot be Read   

                        case CardType.CT_310_Diners_03_14:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_307_AMEX_03_15:

                            if (entryMode == "0902")
                                return "00";
                            else
                                return "00";

                        default:
                            return "08";  // mail/phone order
                    }

                case "08":  // MOTO

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_307_AMEX_03_15:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }

                            return "08";  // moto

                        default:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }

                            return "08";
                    }

                default:                                 // ALL OTHERS (ECOMMERCE)

                    switch (cardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_307_AMEX_03_15:
                        case CardType.CT_302_Discover_06_16:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }

                            return "59";  // ecommerce  
                        default:
                            if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                            {
                                return "04";
                            }
                            //if (transTypeID.Equals(TransTypeID.CCCreditReversal) && isOnlineRefundAuth)
                            //    return "59";

                            return "08";  // moto
                    }
            }
        }
        //Ani: End: VPR
        //Ani:Start:SC
        //Ani: DM-4517
        //public string GetLastResponseTransID(int merchantID, string CardNumber, string CardExpDate)
        //{
        //    string lastResponseTransID = string.Empty;

        //    System.Data.SqlClient.SqlConnection conn = null;

        //    try
        //    {
        //        CommonUtility.Crypto crypto = new CommonUtility.Crypto();
        //        string connectionString = string.Empty;
        //        connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
        //        connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
        //        connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
        //        connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

        //        conn = new System.Data.SqlClient.SqlConnection(connectionString);
        //        conn.Open();

        //        System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
        //        cmd.Connection = conn;
        //        cmd.CommandText = "sp_GetLastResponseTransID";
        //        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        //        cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", merchantID));
        //        cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@CardNumber", CardNumber));
        //        cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@CardExpDate", CardExpDate));


        //        lastResponseTransID = (string)cmd.ExecuteScalar();
        //    }
        //    catch (System.Data.SqlClient.SqlException)
        //    {
        //        lastResponseTransID = "-1";
        //    }
        //    finally
        //    {
        //        if (conn != null)
        //        {
        //            conn.Close();
        //        }
        //    }

        //    return lastResponseTransID;
        //}

        public List<GenericListItem> GetLastResponseTransData(int merchantID, string CardNumber, string CardExpDate)
        {
            List<string> lastResponseTransData = new List<string>();
            List<GenericListItem> list = new List<GenericListItem>();

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_GetLastResponseTransData";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@CardNumber", CardNumber));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@CardExpDate", CardExpDate));


                using (SqlDataReader dr = cmd.ExecuteReader())
                {

                    GenericListItem item = null;

                    while (dr.Read())
                    {
                        item = new GenericListItem();
                        item.ItemText = dr["TransAmount"].ToString().Replace(".", "").Remove(dr["TransAmount"].ToString().Replace(".", "").Length - 2);
                        item.ItemValue = dr["Table14Response"].ToString();
                        list.Add(item);
                    }

                    dr.Close();
                }
            }
            catch (System.Data.SqlClient.SqlException)
            {

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return list;
        }

        /// <summary>
        /// DM-3869 Emanuel
        /// COF Subsequent Recurring Transactions being declined with INVALID_INPUT_DATA when values on BillingMethod are sent
        /// </summary>
        /// <param name="transId">Transaction ID</param>
        /// <param name="initialTransactionId">initial Transaction Id</param>
        /// <returns>Table14Response and TransAmount from Original Transaction</returns>
        public List<GenericListItem> GetLastResponseTransData(long transId, string initialTransactionId)
        {
            List<string> lastResponseTransData = new List<string>();
            List<GenericListItem> list = new List<GenericListItem>();

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_GetLastResponseTransDataForRecurring";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@TransID", transId));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@InitialTransactionId", initialTransactionId));


                using (SqlDataReader dr = cmd.ExecuteReader())
                {

                    GenericListItem item = null;

                    while (dr.Read())
                    {
                        item = new GenericListItem();
                        item.ItemText = dr["TransAmount"].ToString().Replace(".", "").Remove(dr["TransAmount"].ToString().Replace(".", "").Length - 2);
                        item.ItemValue = dr["Table14Response"].ToString();
                        list.Add(item);
                    }

                    dr.Close();
                }
            }
            catch (System.Data.SqlClient.SqlException)
            {

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return list;
        }

        /// <summary>
        /// DM-3234 Emanuel
        /// To Fix void and reversal transactions and retrive right values
        /// </summary>
        /// <param name="originalTransId">Original Transaction ID</param>
        /// <returns>Table14Response and TransAmount from Original Transaction</returns>
        public List<GenericListItem> GetLastResponseTransData(long originalTransId)
        {
            List<string> lastResponseTransData = new List<string>();
            List<GenericListItem> list = new List<GenericListItem>();

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_GetLastResponseTransDataV2";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@OriginalTransId", originalTransId));


                using (SqlDataReader dr = cmd.ExecuteReader())
                {

                    GenericListItem item = null;

                    while (dr.Read())
                    {
                        item = new GenericListItem();
                        item.ItemText = dr["TransAmount"].ToString().Replace(".", "").Remove(dr["TransAmount"].ToString().Replace(".", "").Length - 2);
                        item.ItemValue = dr["Table14Response"].ToString();
                        list.Add(item);
                    }

                    dr.Close();
                }
            }
            catch (System.Data.SqlClient.SqlException)
            {

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return list;
        }


        /// <summary>
        /// DM-2526 Javier
        /// Verify the following conditions:
        /// -Get most recent TransID associated to InitialTransactionID and check if that transaction is DECLINED
        /// -Initiated By Merchant
        /// -ScheduledIndicator = Scheduled        
        /// </summary>
        /// <param name="initialTransactionID"></param>
        /// <returns>True if conditions are met</returns>
        public bool IsPreviousSubsequentTransactionDeclined(string initialTransactionID, string merchantID)
        {
            bool result = false;

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_IsPreviousSubsequentTransactionDeclined";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@InitialTransactionID", initialTransactionID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", merchantID));

                object isDeclined = cmd.ExecuteScalar();
                if (isDeclined != null)
                {                    
                    result = Convert.ToBoolean(isDeclined);
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogError(ex.Message);
                throw;
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return result;
        }

        /// <summary>
        /// DM-4201 Visa ONLY - Send Valid Value in Bit 63, Table SD, Tag MR
        /// Verify the following conditions:
        /// -Get most recent TransID associated to InitialTransactionID and check if that transaction is DECLINED
        /// -Decline code is Insufficient Funds (Response Code 10)
        /// </summary>
        /// <param name="initialTransactionID"></param>
        /// <returns>True if conditions are met</returns>
        public bool IsPreviousTransactionDeclinedForMR(string initialTransactionID, string merchantID)
        {
            bool result = false;

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_IsPreviousTransactionDeclinedForMR";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@InitialTransactionID", initialTransactionID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", merchantID));

                object isDeclined = cmd.ExecuteScalar();
                if (isDeclined != null)
                {
                    result = Convert.ToBoolean(isDeclined);
                }
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogError(ex.Message);
                throw;
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return result;
        }

        public int FormulateStringToByte(byte[] data, int index, string lastResponseTransID)
        {
            if (!string.IsNullOrEmpty(lastResponseTransID))
            {
                foreach (char item in lastResponseTransID)
                {
                    switch (item)
                    {
                        case '0':
                            data[index++] = 0x30;
                            break;
                        case '1':
                            data[index++] = 0x31;
                            break;
                        case '2':
                            data[index++] = 0x32;
                            break;
                        case '3':
                            data[index++] = 0x33;
                            break;
                        case '4':
                            data[index++] = 0x34;
                            break;
                        case '5':
                            data[index++] = 0x35;
                            break;
                        case '6':
                            data[index++] = 0x36;
                            break;
                        case '7':
                            data[index++] = 0x37;
                            break;
                        case '8':
                            data[index++] = 0x38;
                            break;
                        case '9':
                            data[index++] = 0x39;
                            break;
                        case 'A':
                            data[index++] = 0x41;
                            break;
                        case 'B':
                            data[index++] = 0x42;
                            break;
                        case 'C':
                            data[index++] = 0x43;
                            break;
                        case 'D':
                            data[index++] = 0x44;
                            break;
                        case 'E':
                            data[index++] = 0x45;
                            break;
                        case 'F':
                            data[index++] = 0x46;
                            break;
                        case 'G':
                            data[index++] = 0x47;
                            break;
                        case 'H':
                            data[index++] = 0x48;
                            break;
                        case 'I':
                            data[index++] = 0x49;
                            break;
                        case 'J':
                            data[index++] = 0x4A;
                            break;
                        case 'K':
                            data[index++] = 0x4B;
                            break;
                        case 'L':
                            data[index++] = 0x4C;
                            break;
                        case 'M':
                            data[index++] = 0x4D;
                            break;
                        case 'N':
                            data[index++] = 0x4E;
                            break;
                        case 'O':
                            data[index++] = 0x4F;
                            break;
                        case 'P':
                            data[index++] = 0x50;
                            break;
                        case 'Q':
                            data[index++] = 0x51;
                            break;
                        case 'R':
                            data[index++] = 0x52;
                            break;
                        case 'S':
                            data[index++] = 0x53;
                            break;
                        case 'T':
                            data[index++] = 0x54;
                            break;
                        case 'U':
                            data[index++] = 0x55;
                            break;
                        case 'V':
                            data[index++] = 0x56;
                            break;                        
                        case 'W':
                            data[index++] = 0x57;
                            break;
                        case 'X':
                            data[index++] = 0x58;
                            break;
                        case 'Y':
                            data[index++] = 0x59;
                            break;
                        case 'Z':
                            data[index++] = 0x5A;
                            break;
                        default:
                            data[index++] = 0x20;  // <SPACE>
                            break;
                    }
                }
            }
            return index;
        }
        //Ani:End:SC

        /// <summary>
        /// Fills array with specified value at the indicated index.
        /// </summary>
        /// <param name="data">Array to be filled</param>
        /// <param name="index">Starting point on the array</param>
        /// <param name="count">Number of elements to fill</param>
        /// <param name="value">Value to be put on array</param>
        /// <returns></returns>
        //Ani: DM-4517
        //public int FillArray(byte[] data, int index, int count, byte value)
        //{
        //    for (int i = index; i < index + count; i++)
        //    {
        //        data[i] = value;
        //    }

        //    return index + count;
        //}

        //Ani: Start: VPR
        internal List<GenericListItem> GetOrgTransData(long transID)
        {
            List<string> lastResponseTransData = new List<string>();
            List<GenericListItem> list = new List<GenericListItem>();

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_GetLastTransData";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@TransID", transID));


                using (SqlDataReader dr = cmd.ExecuteReader())
                {

                    GenericListItem item = null;

                    while (dr.Read())
                    {
                        item = new GenericListItem();
                        item.ItemText = dr["TransAmount"].ToString().Replace(".", "").Remove(dr["TransAmount"].ToString().Replace(".", "").Length - 2);
                        item.ItemValue = dr["Table14Response"].ToString();
                        list.Add(item);
                    }

                    dr.Close();
                }
            }
            catch (System.Data.SqlClient.SqlException)
            {

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return list;
        }
        //Ani:End:VPR

        /// <summary>
        /// Fady Massoud 
        /// PXP-12666 & PXP-12822
        /// Visa Consent
        /// </summary>
        /// <param name="MerchantID"></param>
        /// <param name="TypeID"></param>
        /// <returns></returns>
        public string GetHighRiskMerchantDescriptor(string merchantID)
        {
            string _result = string.Empty;
            System.Data.SqlClient.SqlConnection conn = null;
            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["MerchantDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["MerchantDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_SelectHighRiskMerchantDescriptor";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@MerchantID", merchantID));
                SqlParameter output = cmd.Parameters.Add("@highriskDescriptor", SqlDbType.VarChar, 150);
                output.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();

                _result = output.Value.ToString();
            }
            catch (System.Data.SqlClient.SqlException)
            {
                _result = string.Empty;
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }
            return _result;
        }

        /// <summary>
        /// Fady Massoud
        /// PXP-12666 & PXP-12822
        /// Visa Consent
        /// </summary>
        /// <param name="TransID"></param>
        /// <param name="Descriptor"></param>
        public void UpdateTransDescriptor(long TransID, string Descriptor)
        {            
            System.Data.SqlClient.SqlConnection conn = null;
            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "UPDATE Transactions SET Descriptor= @descriptor WHERE TransID= @transID";

                cmd.Parameters.AddWithValue("@descriptor", Descriptor);
                cmd.Parameters.AddWithValue("@transID", TransID);               
                cmd.ExecuteNonQuery();                
            }
            catch (System.Data.SqlClient.SqlException)
            {                
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }                    
        }
        /// <summary>
        /// Koshlendra singh
        /// PXP-14135 
        /// UpdateTransDE043DBANameCityState added to update de043.1, De043.3, de43.4 
        /// </summary>
        /// <param name="transID"></param>
        /// <param name="businessDBAName"></param>
        /// <param name="businessCity"></param>
        /// <param name="businessState"></param>
        public void UpdateTransDE043DBANameCityState(long transID, string de43MerchantName, string de43MerchantCity, string de43MerchantState)
        {
            System.Data.SqlClient.SqlConnection conn = null;
            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_UpdateTransDE43MerchantNameCityState";
                //UPDATE Transactions SET Descriptor= @descriptor WHERE TransID= @transID
                cmd.Parameters.AddWithValue("@DE43MerchantName", de43MerchantName);
                cmd.Parameters.AddWithValue("@DE43MerchantCity", de43MerchantCity);
                cmd.Parameters.AddWithValue("@DE43MerchantState", de43MerchantState);
                cmd.Parameters.AddWithValue("@transID", transID);
                cmd.ExecuteNonQuery();
            }
            catch (System.Data.SqlClient.SqlException)
            {
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }
        }
    }
}
