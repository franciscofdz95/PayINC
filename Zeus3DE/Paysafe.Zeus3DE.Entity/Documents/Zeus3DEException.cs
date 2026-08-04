using System;

namespace Paysafe.Zeus3DE
{
    public class Zeus3DEException : Exception
    {
        public Zeus3DEException(string errMessage)
            : base(errMessage)
        {

        }

        public Zeus3DEException(string errMessage, Exception innerException)
            : base(errMessage, innerException)
        {

        }
    }
}
