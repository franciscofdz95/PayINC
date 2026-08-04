using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Logging
{
    public interface ILog
    {
        void Debug(object message);
        void DebugFormat(string format, params object[] args);

        void Error(object message);
        void ErrorFormat(string format, params object[] args);
       
        void Fatal(object message);
        void FatalFormat(string format, params object[] args);
       
        void Info(object message);
        void InfoFormat(string format, params object[] args);
    }
}
