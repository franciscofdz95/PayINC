using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Logging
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
            Console.WriteLine("DEBUG - " + message);
        }

        public virtual void DebugFormat(string message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine("DEBUG - " + message, args);
        }

        public virtual void Error(object message)
        {
            Console.WriteLine("ERROR - " + message);
        }

        public virtual void ErrorFormat(string message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine("ERROR - " + message, args);
        }

        public virtual void Fatal(object message)
        {
            Console.WriteLine("FATAL - " + message);
        }

        public virtual void FatalFormat(string message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine("FATAL - " + message, args);
        }

        public virtual void Info(object message)
        {
            Console.WriteLine("INFO - " + message);
        }

        public virtual void InfoFormat(string message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine("INFO - " + message, args);
        }

        public virtual void Warn(object message)
        {
            Console.WriteLine("WARN - " + message);
        }

        public virtual void WarnFormat(string message, params object[] args)
        {
            if (message == null)
                return;

            Console.WriteLine("WARN - " + message, args);
        }
    }
}
