using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Common
{
    /// <summary>
    /// random generator static class used to generate random strings or numbers 
    /// </summary>
    public static class Generator
    {
        private static Random _Random = new Random();
        private const string _Numbers = "0123456789";

        /// <summary>
        /// generate pin number of specified length
        /// </summary>
        /// <param name="length">the length of the pin to be generated</param>
        /// <returns>PIN number</returns>
        public static string GetPIN(int length)
        {

            //return empty string if the shot caller is messing  
            //around and passes a len less than 1
            if (length < 1)
                return "";

            char[] buffer = new char[length];

            for (int i = 0; i < length; i++)
            {
                buffer[i] = Generator._Numbers[Generator._Random.Next(Generator._Numbers.Length)];
            }

            return new string(buffer);
        }
    }
}
