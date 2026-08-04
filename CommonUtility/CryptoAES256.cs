using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CommonUtility
{
    public static class CryptoAES256
    {
        //private static string sKey = "FadyMassoud";
        public const string SALT_KEY = "Pay5af3!";
        private const int SALT_LENGTH = 8;

        /// <summary>
        /// Encrypt Method
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string Encrypt(string text, string sKey)
        {
            try
            {
                byte[] encryptedBytes = null;

                byte[] bytesToBeEncrypted = Encoding.UTF8.GetBytes(text);
                byte[] passwordBytes = Encoding.UTF8.GetBytes(sKey);
                byte[] saltBytes = Encoding.UTF8.GetBytes(SALT_KEY);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (RijndaelManaged AES = new RijndaelManaged())
                    {
                        AES.KeySize = 256;
                        AES.BlockSize = 128;

                        var key = new Rfc2898DeriveBytes(passwordBytes, saltBytes, 1000);
                        AES.Key = key.GetBytes(AES.KeySize / 8);
                        AES.IV = key.GetBytes(AES.BlockSize / 8);

                        AES.Mode = CipherMode.CBC;

                        using (CryptoStream cs = new CryptoStream(ms, AES.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(bytesToBeEncrypted, 0, bytesToBeEncrypted.Length);
                            cs.Close();
                        }
                        encryptedBytes = ms.ToArray();
                    }
                }

                return Convert.ToBase64String(encryptedBytes);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        /// <summary>
        /// Derypt Method
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string Decrypt(string text, string sKey)
        {
            try
            {
                byte[] decryptedBytes = null;

                byte[] bytesToBeDecrypted = Convert.FromBase64String(text);
                byte[] passwordBytes = Encoding.UTF8.GetBytes(sKey);
                byte[] saltBytes = Encoding.UTF8.GetBytes(SALT_KEY);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (RijndaelManaged AES = new RijndaelManaged())
                    {
                        AES.KeySize = 256;
                        AES.BlockSize = 128;

                        var key = new Rfc2898DeriveBytes(passwordBytes, saltBytes, 1000);
                        AES.Key = key.GetBytes(AES.KeySize / 8);
                        AES.IV = key.GetBytes(AES.BlockSize / 8);

                        AES.Mode = CipherMode.CBC;

                        using (CryptoStream cs = new CryptoStream(ms, AES.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(bytesToBeDecrypted, 0, bytesToBeDecrypted.Length);
                            cs.Close();
                        }
                        decryptedBytes = ms.ToArray();
                    }
                }

                return Encoding.UTF8.GetString(decryptedBytes);
            }
            catch (Exception ex)
            {
                return "";
            }
        }




    }
}
