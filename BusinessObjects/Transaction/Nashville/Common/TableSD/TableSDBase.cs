using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public abstract class TableSDBase
    {
        readonly Dictionary<int, byte> DecodeList = new Dictionary<int, byte>
            {
                { 0, 0x00 },{ 1, 0x01 },{ 2, 0x02 },{ 3, 0x03 },{ 4, 0x04 },{ 5, 0x05 },{ 6, 0x06 },{ 7, 0x07 },{ 8, 0x08 },{ 9, 0x09 },
                { 10, 0x10 },{ 11, 0x11 },{ 12, 0x12 },{ 13, 0x13 },{ 14, 0x14 },{ 15, 0x15 },{ 16, 0x16 },{ 17, 0x17 },{ 18, 0x18 },{ 19, 0x19 },
                { 20, 0x20 },{ 21, 0x21 },{ 22, 0x22 },{ 23, 0x23 },{ 24, 0x24 },{ 25, 0x25 },{ 26, 0x26 },{ 27, 0x27 },{ 28, 0x28 },{ 29, 0x29 },
                { 30, 0x30 },{ 31, 0x31 },{ 32, 0x32 },{ 33, 0x33 },{ 34, 0x34 },{ 35, 0x35 },{ 36, 0x36 },{ 37, 0x37 },{ 38, 0x38 },{ 39, 0x39 },
                { 40, 0x40 },{ 41, 0x41 },{ 42, 0x42 },{ 43, 0x43 },{ 44, 0x44 },{ 45, 0x45 },{ 46, 0x46 },{ 47, 0x47 },{ 48, 0x48 },{ 49, 0x49 },
                { 50, 0x50 },{ 51, 0x51 },{ 52, 0x52 },{ 53, 0x53 },{ 54, 0x54 },{ 55, 0x55 },{ 56, 0x56 },{ 57, 0x57 },{ 58, 0x58 },{ 59, 0x59 },
                { 60, 0x60 },{ 61, 0x61 },{ 62, 0x62 },{ 63, 0x63 },{ 64, 0x64 },{ 65, 0x65 },{ 66, 0x66 },{ 67, 0x67 },{ 68, 0x68 },{ 69, 0x69 },
                { 70, 0x70 },{ 71, 0x71 },{ 72, 0x72 },{ 73, 0x73 },{ 74, 0x74 },{ 75, 0x75 },{ 76, 0x76 },{ 77, 0x77 },{ 78, 0x78 },{ 79, 0x79 },
                { 80, 0x80 },{ 81, 0x81 },{ 82, 0x82 },{ 83, 0x83 },{ 84, 0x84 },{ 85, 0x85 },{ 86, 0x86 },{ 87, 0x87 },{ 88, 0x88 },{ 89, 0x89 },
                { 90, 0x90 },{ 91, 0x91 },{ 92, 0x92 },{ 93, 0x93 },{ 94, 0x94 },{ 95, 0x95 },{ 96, 0x96 },{ 97, 0x97 },{ 98, 0x98 },{ 99, 0x99 }
        };

        protected int Length;
        protected List<byte> Data = new List<byte>();       
        protected TableSDBase tableSD;
        protected bool isValidTag;
        protected string tagValue;        

        //Inject below objects into Tag constructors if required
        protected CreditCardTransaction m_inputInfo;
        protected NashvilleUtil m_Nashvilleutil;

        public abstract string GetDescription();
        public abstract int GetLength();
        public abstract List<byte> GetData();      
        
        public byte GetBCD(int decimalValue)
        {
            if (decimalValue < 0 || decimalValue > 99)
                throw new ArithmeticException("Invalid range for BCD conversion. Provide value 0 to 99");            

            byte result = DecodeList[decimalValue];
            return result;
        }

        public static string GetTagValue(string strTableSD, string tagName, int valueLength)
        {
            string result = string.Empty;

            int tagIndex = strTableSD.IndexOf(tagName);

            if (tagIndex > -1 && !string.IsNullOrEmpty(tagName))
            {
                result = strTableSD.Substring(tagIndex + 5, valueLength); //Tag header is allways 5
            }

            return result;
        }
    }
}
