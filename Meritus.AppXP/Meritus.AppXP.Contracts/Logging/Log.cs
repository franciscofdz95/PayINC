using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Logging
{
    /// <summary>
    /// this is the default class for logging which will simply write out to the console.
    /// feel free to inherit from this class and override the virtual methods or
    /// implement your own logging class to inherit from ILogging
    /// </summary>
    public class Log : ILogging
    {
        public virtual void Debug(object message)
        {
            Console.WriteLine(message);
        }

        public virtual void DebugFormat(object message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine(message.ToString(), args);
        }

        public virtual void Error(object message)
        {
            Console.WriteLine(message);
        }

        public virtual void ErrorFormat(object message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine(message.ToString(), args);
        }

        public virtual void Fatal(object message)
        {
            Console.WriteLine(message);
        }

        public virtual void FatalFormat(object message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine(message.ToString(), args);
        }

        public virtual void Info(object message)
        {
            Console.WriteLine(message);
        }

        public virtual void InfoFormat(object message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine(message.ToString(), args);
        }
    }
}
