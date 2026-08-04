using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OtpNet;

namespace PaymentXP.BusinessObjects
{
    public class OTPObject
    {
        public string GenerateOTP(byte[] secretKey)
        {
            string otp;
            long counter = 1;

            Hotp objHotp = new Hotp(secretKey, OtpHashMode.Sha1, 6);
            otp = objHotp.ComputeHOTP(counter);

            return otp;
        }

        public bool VerifyOTP(byte[] secretKey, string otp)
        {
            bool isValid = false;
            long counter = 1;

            Hotp objHotp = new Hotp(secretKey, OtpHashMode.Sha1, 6);
            isValid = objHotp.VerifyHotp(otp,counter);

            return isValid;
        }

        public byte[] GenerateSecretKey()
        {
            byte[] secretKey;

            secretKey = KeyGeneration.GenerateRandomKey(OtpHashMode.Sha1);

            return secretKey;
        }

        public string ToString(byte[] keyBytes)
        {
            return Base32Encoding.ToString(keyBytes);
        }

        public byte[] ToBytes(string key)
        {
            return Base32Encoding.ToBytes(key);
        }

         
    }
}
