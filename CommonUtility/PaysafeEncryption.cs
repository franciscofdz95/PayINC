using System;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CommonUtility
{
    public static class PaysafeEncryption
    {
        
        /// <summary>
        /// Encrypt a string.
        /// </summary>
        /// <param name="textToEncrypted">String to be encrypted</param>
        /// <param name="sKey">sKey</param>
        public static string Encrypt(string textToEncrypted,string sKey)
        {
            try
            {
                if (textToEncrypted == null)
                {
                    return null;
                }
                 if (sKey == null)
                {
                    sKey = String.Empty;
                }
                // Get the bytes of the string
                var bytesToBeEncrypted = Encoding.UTF8.GetBytes(textToEncrypted);
                var sKeyBytes = Encoding.UTF8.GetBytes(sKey);

                // Hash the password with SHA256
                sKeyBytes = System.Security.Cryptography.SHA256.Create().ComputeHash(sKeyBytes);

                var bytesEncrypted = PaysafeEncryption.Encrypt(bytesToBeEncrypted, sKeyBytes);

                return Convert.ToBase64String(bytesEncrypted);
            }
            catch (Exception e)
            {
                return "";
               
            }
        }

        /// <summary>
        /// Decrypt a string.
        /// </summary>
        /// <param name="encryptedText">String to be decrypted</param>
        /// <param name="sKey">Key used during encryption</param>
        /// <exception cref="FormatException"></exception>
        public static string Decrypt(string encryptedText, string sKey)
        {
            try
            {
                if (encryptedText == null)
                {
                    return null;
                }
              
                if (sKey == null)
                {
                    sKey = String.Empty;
                }

                // Get the bytes of the string
                var bytesToBeDecrypted = Convert.FromBase64String(encryptedText);
                var sKeyBytes = Encoding.UTF8.GetBytes(sKey);

                sKeyBytes = SHA256.Create().ComputeHash(sKeyBytes);

                var bytesDecrypted = PaysafeEncryption.Decrypt(bytesToBeDecrypted, sKeyBytes);

                return Encoding.UTF8.GetString(bytesDecrypted);
            }
            catch (Exception ex)
            {

                return "";
            }
        }

        private static byte[] Encrypt(byte[] bytesToBeEncrypted, byte[] sKeyBytes)
        {
           
                byte[] encryptedBytes = null;
                try
                {
                // Set your salt here, change it to meet your flavor:
                // The salt bytes must be at least 8 bytes.
                var saltBytes = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };

                using (MemoryStream ms = new MemoryStream())
                {
                    using (RijndaelManaged AES = new RijndaelManaged())
                    {
                        var key = new Rfc2898DeriveBytes(sKeyBytes, saltBytes, 1000);

                        AES.KeySize = 256;
                        AES.BlockSize = 128;
                        AES.Key = key.GetBytes(AES.KeySize / 8);
                        AES.IV = key.GetBytes(AES.BlockSize / 8);

                        AES.Mode = CipherMode.CBC;

                        using (var cs = new CryptoStream(ms, AES.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(bytesToBeEncrypted, 0, bytesToBeEncrypted.Length);
                            cs.Close();
                        }

                        encryptedBytes = ms.ToArray();
                    }
                }

                return encryptedBytes;
            }
            catch (Exception)
            {

                return encryptedBytes;
            }
        }

        private static byte[] Decrypt(byte[] bytesToBeDecrypted, byte[] sKeyBytes)
        {
            
                byte[] decryptedBytes = null;
                try
                {
                // Set your salt here, change it to meet your flavor:
                // The salt bytes must be at least 8 bytes.
                var saltBytes = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };

                using (MemoryStream ms = new MemoryStream())
                {
                    using (RijndaelManaged AES = new RijndaelManaged())
                    {
                        var key = new Rfc2898DeriveBytes(sKeyBytes, saltBytes, 1000);

                        AES.KeySize = 256;
                        AES.BlockSize = 128;
                        AES.Key = key.GetBytes(AES.KeySize / 8);
                        AES.IV = key.GetBytes(AES.BlockSize / 8);
                        AES.Mode = CipherMode.CBC;

                        using (var cs = new CryptoStream(ms, AES.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(bytesToBeDecrypted, 0, bytesToBeDecrypted.Length);
                            cs.Close();
                        }

                        decryptedBytes = ms.ToArray();
                    }
                }

                return decryptedBytes;
            }
            catch (Exception e)
            {

                return decryptedBytes;
            }
        }
    }
}
