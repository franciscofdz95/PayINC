using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Runtime.InteropServices;
using System.Configuration;
using MagReader;

namespace PaymentXP.Facade
{
    public class TokenFacade
    {

        public static Token ParseRequest(HttpRequest request)
        {
            Token token = new Token();

            try
            {
                if (request != null)
                {
                    token.StatusID = 0; // default to success

                    token.MerchantID = CommonUtility.Util.if_i(request["MerchantID"], 0);
                    token.MerchantKey = CommonUtility.Util.if_s(request["MerchantKey"], "");
                    token.Amount = Convert.ToDecimal(CommonUtility.Util.if_dec(request["TransactionAmount"], 0));
                    token.CardNumber = CommonUtility.Util.if_s(request["CardNumber"]);
                    token.CardExpDate = CommonUtility.Util.if_s(request["ExpirationDateMMYY"]);
                    token.CardCVV = CommonUtility.Util.if_s(request["CVV2"]);
                    token.CustomerID = CommonUtility.Util.if_s(request["CustomerID"]);
                    token.AccountNumber = CommonUtility.Util.if_s(request["AccountNumber"]);
                    token.RoutingNumber = CommonUtility.Util.if_s(request["RoutingNumber"]);

                    string clientIp = CommonUtility.WebUtil.GetTrueClientIP(request);

                    token.IPAddress = clientIp;

                
                        //if ((string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["EncryptedCardNumber"])) &&
                        //    (string.IsNullOrEmpty(token.CardNumber)
                        //    || string.IsNullOrEmpty(token.CardExpDate)
                        //    || string.IsNullOrEmpty(token.CardCVV)))

                        //    && (string.IsNullOrEmpty(token.AccountNumber) || string.IsNullOrEmpty(token.RoutingNumber)))

                        //{
                        //    throw new Exception("CardNumber");

                        //}
                 
                    if (!string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["EncryptedCardNumber"])))
                    {
                        // when using IDTech Swiper, pass the encrypted data in here.
                        string rawdata = request["EncryptedCardNumber"];

                        string cryptkey = ConfigurationManager.AppSettings["IDTechCryptKey"];

                        CardInfo cInfo = null;

                        if (token.MerchantID == 0)
                        {
                            throw new Exception("when decrypting idtech swipers, you must supply a merchantid");
                        }

                        if (!string.IsNullOrEmpty(rawdata) && !string.IsNullOrEmpty(cryptkey))
                        {

                            //try decrypting using TDES, if it fails an exception will be thrown and then we'll try AES. 
                            //if AES fails, then an exception will be thrown and decryption will fail
                            try
                            {
                                cInfo = CardInfo.Parse(MagReader.MagReader.DecodeString(rawdata, cryptkey, MagEncryption.TDES));
                            }
                            catch
                            {
                                try
                                {
                                    cInfo = CardInfo.Parse(MagReader.MagReader.DecodeString(rawdata, cryptkey, MagEncryption.AES));
                                }
                                catch
                                {
                                    throw new Exception("tried to decrypt, but could not parse data");
                                }
                            }
                        }

                        if (cInfo == null)
                        {
                            throw new Exception("tried to decrypt, but could not parse data");
                        }


                        string flipped_date = string.Format("{1}{0}", cInfo.ExpirationDate.Substring(0, 2), cInfo.ExpirationDate.Substring(2, 2));
                        token.CardExpDate = flipped_date;


                        if (!string.IsNullOrEmpty(cInfo.Track2))
                        {
                            token.CardNumber = cInfo.Track2;
                        }
                        else if (!string.IsNullOrEmpty(cInfo.Track1))
                        {
                            token.CardNumber = cInfo.Track1;
                        }
                        else
                        {
                            token.CardNumber = cInfo.PAN;
                        }

                    }


                }
            }
            catch (Exception ex)
            {
                token = new Token(); // clean it!
                token.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
                token.StatusMessage = ex.Message;
            }

            return token;
        }

        public static string ExecuteTransaction(Token t)
        {
            DataToken.CleanTokens();

            string str_token = "";

            if (t != null)
            {
                try
                {
                    if (t != null && t.StatusID == Constants.RESULT_SUCCESS && DataToken.InsertToken(t) == 1)
                    {
                        // everything was good!!!
                        t.StatusMessage = "Success";
                        t.StatusID = Constants.RESULT_SUCCESS;
                        t.IsFromMemory = true;
                        t.DateCreated = DateTime.Now;
                        DataToken.GetTokens().Add(t.TokenUID, t);
                    }
                    else
                    {
                        if ((t.StatusMessage == "") 
                            //|| (t.StatusMessage.Equals("CardNumber"))
                            )
                        {
                            t.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            t.StatusMessage = "Error, could not generate token";

                        }
                    }

                }
                catch (Exception ex)
                {
                    t.StatusMessage = ex.Message;
                    t.StatusID = Constants.RESULT_UNKNOWN;
                }

                str_token = t.ToString();
            }

            return str_token;
        }
    }
}

namespace MagReader
{
    public enum MagEncryption
    {
        UNKNOWN = 0,
        TDES = 1,
        AES = 2
    }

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
            //http://stackoverflow.com/questions/5602645/why-do-i-get-pinvokestackimbalance-was-detected-for-this-simple-example

            //[DllImport("MagReaderx86.dll", CharSet = CharSet.Ansi)]
            [DllImport("MagReaderx86.dll", CallingConvention = CallingConvention.Cdecl)]
            public static extern int MagGetTextA(StringBuilder resString, int nMaxCount, string cryptedString, string strKey);

            [DllImport("MagReaderx86.dll", CallingConvention = CallingConvention.Cdecl)]
            public static extern int MagDecrypt(StringBuilder resString, int nMaxCount, string cryptedString, string strKey, int decryptMode);
        }

        /*public static class MagReaderX64
        {
            [DllImport("MagReaderx64.dll", CharSet = CharSet.Ansi)]
            public static extern int MagGetTextA(StringBuilder resString, int nMaxCount);
        }*/


        public static string DecodeString(string cryptedMsg, string cryptKey)
        {
            StringBuilder sb = new StringBuilder(4 * 1024);
            int res = -2;
            if (IntPtr.Size == 4)
            {// 32-bit
                res = MagReaderX86.MagGetTextA(sb, sb.Capacity, cryptedMsg, cryptKey);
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

        public static string DecodeString(string cryptedMsg, string cryptKey, MagEncryption algorithm)
        {
            StringBuilder sb = new StringBuilder(4 * 1024);
            int res = -2;
            if (IntPtr.Size == 4)
            {// 32-bit
                res = MagReaderX86.MagDecrypt(sb, sb.Capacity, cryptedMsg, cryptKey, algorithm.GetHashCode());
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
