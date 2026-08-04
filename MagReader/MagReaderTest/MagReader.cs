using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace MagReader
{
    public class CardInfo
    {
        public string Track1;
        public string Track2;
        /// <summary>
        /// Primary account number (PAN) — up to 19 characters. Usually, but not always, matches the credit card number printed on the front of the card.
        /// </summary>
        public string PAN;
        public string Name;
        /// <summary>
        /// month and year in format YYMM
        /// </summary>
        public string ExpirationDate;

        public static CardInfo Parse(string decryptedMagString)
        {
            //parsing is based on :
            //http://en.wikipedia.org/wiki/Magnetic_stripe_card#Financial_cards
            //http://stackoverflow.com/questions/2121881/parse-credit-card-input-from-magnetic-stripe
            //http://www.acmetech.com/documentation/credit_cards/magstripe_track_format.html
            /*
            Track 1, Format B:
                Start sentinel — one character (generally '%')
                Format code="B" — one character (alpha only)
                Primary account number (PAN) — up to 19 characters. Usually, but not always, matches the credit card number printed on the front of the card.
                Field Separator — one character (generally '^')
                Name — two to 26 characters
                Field Separator — one character (generally '^')
                Expiration date — four characters in the form YYMM.
                Service code — three characters
                Discretionary data — may include Pin Verification Key Indicator (PVKI, 1 character), PIN Verification Value (PVV, 4 characters), Card Verification Value or Card Verification Code (CVV or CVK, 3 characters)
                End sentinel — one character (generally '?')
                Longitudinal redundancy check (LRC) — one character (Most reader devices do not return this value when the card is swiped to the presentation layer, and use it only to verify the input internally to the reader.)
             */
            const char fieldSep = '^';

            if (string.IsNullOrEmpty(decryptedMagString))
                throw new ArgumentNullException("decryptedMagString");

            if (decryptedMagString.Length < 4 && 'B' != decryptedMagString[1])
                throw new Exception("Unexpected format");
            
            //Primary account number (PAN) — up to 19 characters. Usually, but not always, matches the credit card number printed on the front of the card.
            int startPos = 2;
            int endPos = decryptedMagString.IndexOf(fieldSep, startPos + 1);
            if (endPos == -1)
                throw new Exception("First separator was not found");
            endPos--;

            CardInfo ci = new CardInfo();
            int length = endPos - startPos + 1;
            ci.PAN = decryptedMagString.Substring(startPos, length);
            
            //skip the first separator
            startPos = endPos + 2;

            //Name — two to 26 characters
            endPos = decryptedMagString.IndexOf(fieldSep, startPos);
            if (endPos == -1)
                throw new Exception("Second separator was not found");
            endPos--;
            length = endPos - startPos + 1;
            ci.Name = decryptedMagString.Substring(startPos, length);

            //Second Field Separator — one character (generally '^')
            startPos = endPos + 2;//skip second separator

            //Expiration date — four characters in the form YYMM.
            endPos = startPos + 3;
            if (decryptedMagString.Length < endPos + 1)
                throw new Exception("No expiration date");
            length = endPos - startPos + 1;
            ci.ExpirationDate = decryptedMagString.Substring(startPos, length);

            //parsing tracks
            startPos = endPos + 1;
            endPos = decryptedMagString.IndexOf(';', startPos);
            if (endPos == -1 || decryptedMagString.Length < endPos + 2)
            {
                //missed track 2
                ci.Track2 = "";
                ci.Track1 = decryptedMagString;
            }
            else
            {
                endPos--;
                startPos = 0;
                length = endPos - startPos + 1;
                ci.Track1 = decryptedMagString.Substring(startPos, length);
                endPos++;
                ci.Track2 = decryptedMagString.Substring(endPos);
            }
            return ci;
        }

        /*Format code="B" — one character (alpha only)
 Primary account number (PAN) — up to 19 characters. Usually, but not always, matches the credit card number printed on the front of the card.
 Field Separator — one character (generally '^')
 Name — two to 26 characters
 Field Separator — one character (generally '^')
 Expiration date — four characters in the form YYMM.
 Service code — three characters
 Discretionary data — may include Pin Verification Key Indicator (PVKI, 1 character), PIN Verification Value (PVV, 4 characters), Card Verification Value or Card Verification Code (CVV or CVC, 3 characters)
 End sentinel — one character (generally '?')*/

    }

    public static class MagReader
    {
        private static class MagReaderX86
        {
            [DllImport("MagReaderx86.dll", CharSet= CharSet.Ansi)]
            public static extern int MagGetTextA(StringBuilder resString, int nMaxCount, string cryptedString, string strKey);

            [DllImport("MagReaderx86.dll", CharSet = CharSet.Ansi)]
            public static extern int MagDecrypt(StringBuilder resString, int nMaxCount, string cryptedString, string strKey, int decryptMode);
        }

        /*public static class MagReaderX64
        {
            [DllImport("MagReaderx64.dll", CharSet = CharSet.Ansi)]
            public static extern int MagGetTextA(StringBuilder resString, int nMaxCount);
        }*/

        
        public static string DecodeString(string cryptedMsg, string cryptKey, int decryptMode)
        {
            StringBuilder sb = new StringBuilder(4 * 1024);
            int res = -2;
            if (IntPtr.Size == 4)
            {// 32-bit
                res = MagReaderX86.MagDecrypt(sb, sb.Capacity, cryptedMsg, cryptKey, decryptMode);   
            }
            else if (IntPtr.Size == 8)
            {// 64-bit 
                //MagReaderX64.MagGetTextA(sb, sb.Capacity);
                throw new Exception("64 bit is not supported");
            }
            else
                throw new Exception("Unexpected x? environment");

            if (res != 0)
                throw new Exception("Unexpected result: crypt function returned: " + res.ToString());

            return sb.ToString();
        }
    }

    
}
