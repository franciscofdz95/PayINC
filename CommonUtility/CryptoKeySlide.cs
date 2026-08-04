using System;
using System.Security.Cryptography;
using System.Text;
using System.Timers;
using System.Collections.Generic;

namespace CommonUtility
{
    /// <summary>
    /// inherits Crypto class and is enhanced to use Aes over DES. This class will automatically change the encryption key every n (4 hours by default) milliseconds
    /// to ensure our encryption key is never static and thus more difficult to break
    /// </summary>
    public class CryptoKeySlide : Crypto, IDisposable
    {
        /// <summary>
        /// time in ms to change encryption key. default is 4 hours
        /// </summary>
        private int _KeyWindow = 14400000;
        private Timer _KeyChangeTimer = new Timer();

        public CryptoKeySlide()
        {
            mobjCryptoService = new AesCryptoServiceProvider();
            desKey = CryptoKeySlide.GetUniqueKey(16);

            InitializeTimer();
        }

        public CryptoKeySlide(int varTime)
        {
            this.mobjCryptoService = new AesCryptoServiceProvider();
            this.desKey = CryptoKeySlide.GetUniqueKey(16);
            this._KeyWindow = varTime;

            InitializeTimer();
        }

        public CryptoKeySlide(SymmetricAlgorithm ServiceProvider)
        {
            mobjCryptoService = ServiceProvider;
            desKey = CryptoKeySlide.GetUniqueKey(16);

            InitializeTimer();
        }

        public CryptoKeySlide(SymmetricAlgorithm ServiceProvider, int varTime)
        {
            mobjCryptoService = ServiceProvider;
            desKey = CryptoKeySlide.GetUniqueKey(16);
            this._KeyWindow = varTime;

            InitializeTimer();
        }

        public CryptoKeySlide(SymmetricAlgorithm ServiceProvider, string Key)
        {
            mobjCryptoService = ServiceProvider;
            desKey = Key;

            InitializeTimer();
        }

        public CryptoKeySlide(SymmetricAlgorithm ServiceProvider, string Key, int varTime)
        {
            mobjCryptoService = ServiceProvider;
            desKey = Key;
            this._KeyWindow = varTime;

            InitializeTimer();
        }

        private void InitializeTimer()
        {
            this._KeyChangeTimer.Elapsed += _KeyChangeTimer_Elapsed;
            this._KeyChangeTimer.Interval = this._KeyWindow;
            this._KeyChangeTimer.Start();
        }

        private void _KeyChangeTimer_Elapsed(Object source, ElapsedEventArgs e)
        {
            lock(this.desKey)
            {
                this.desKey = CryptoKeySlide.GetUniqueKey(16);
            }
        }

        public static string GetUniqueKey(int maxSize)
        {
            char[] chars = new char[62];
            chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            byte[] data = new byte[1];

            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetNonZeroBytes(data);
                data = new byte[maxSize];
                crypto.GetNonZeroBytes(data);
            }

            StringBuilder result = new StringBuilder(maxSize);

            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }

            return result.ToString();
        }

        public void Dispose()
        {
            try
            {
                this._KeyChangeTimer.Stop();
                this._KeyChangeTimer.Elapsed -= _KeyChangeTimer_Elapsed;
                this._KeyChangeTimer.Dispose();
            }
            catch
            {

            }
        }
    }
}
