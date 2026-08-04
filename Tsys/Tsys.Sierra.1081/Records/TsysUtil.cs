using System;
using System.Collections.Generic;
using System.Text;

namespace Tsys.Sierra1081
{
   public static class TsysValidator
    {
        public static readonly string RF_HEADER_RECORD = "K";
        public static readonly string RF_PARAMETER_RECORD = "K";
        public static readonly string RF_DETAIL_RECORD = "K";
        public static readonly string RF_TRAILER_RECORD = "K";


        public static readonly string RI_FILE_HEADER = "FH";
        public static readonly string RI_BATCH_HEADER = "BH";
        public static readonly string RI_TRANS_DETAIL_REC = "TD";
        public static readonly string RI_RESP_DETAIL_REC = "RD";
        public static readonly string RI_BATCH_TRAILER = "BT";
        public static readonly string RI_FILE_TRAILER = "FT";

        public static readonly string ERR_LENGTH = " - length";
        public static readonly string ERR_EMPTY = " - empty";
        public static readonly string ERR_INVALID_DATA = " - invalid data";
        public static readonly string ERR_INVALID_DATA_LENGTH = " - invalid data/length";

        public static readonly char FS = (char)28;
        public static readonly char GS = (char)29;


        public static bool IsNumericOnly(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                if (!((int)value[i] >= 48 && (int)value[i] <= 57))
                    return false;
            }

            return true;
        }

        public static bool IsAlphaNumericOnly(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || ((int)value[i] >= 65 && (int)value[i] <= 90) || ((int)value[i] >= 97 && (int)value[i] <= 122))))
                    return false;
            }

            return true;
        }

        public static bool IsAlphaNumericWithSpaceOnly(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || ((int)value[i] >= 65 && (int)value[i] <= 90) || ((int)value[i] >= 97 && (int)value[i] <= 122) || ((int)value[i] == 32))))
                    return false;
            }

            return true;
        }

        public static bool IsValid(this string value, int length, Validator validator)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (value.Length == length)
            {
                switch (validator)
                {
                    case Validator.NumericOnly:

                        return TsysValidator.IsNumericOnly(value);

                    case Validator.AlphaNumericOnly:

                        return TsysValidator.IsAlphaNumericOnly(value);

                    case Validator.AlphaNumericWithSpaceOnly:

                        return TsysValidator.IsAlphaNumericWithSpaceOnly(value);

                    default:

                        break;
                }
            }

            return false;
        }

        public static bool IsValid(this string value, int maxLength, bool variableLength, Validator validator)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (variableLength)
            {
                if (value.Length <= maxLength)
                {
                    switch (validator)
                    {
                        case Validator.NumericOnly:

                            return TsysValidator.IsNumericOnly(value);

                        case Validator.AlphaNumericOnly:

                            return TsysValidator.IsAlphaNumericOnly(value);

                        case Validator.AlphaNumericWithSpaceOnly:

                            return TsysValidator.IsAlphaNumericWithSpaceOnly(value);

                        default:

                            break;
                    }
                }

                return false;
            }

            return TsysValidator.IsValid(value, maxLength, validator);
        }
    }

    public enum Validator
    {
        NumericOnly = 0,
        AlphaNumericOnly = 1,
        AlphaNumericWithSpaceOnly = 2
    }
}
