using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Logging
{
    /// <summary>
    /// defines logging for application XP. all classes need to implement this interface
    /// to enable logging. each class that needs logging needs to have a reference to this
    /// interface with a instantiated logging class set in the constructor
    /// </summary>
    public interface ILogging
    {
        void Debug(object log);
        void DebugFormat(string log, params object[] args);
        void Info(object log);
        void InfoFormat(string log, params object[] args);
        void Warn(object log);
        void WarnFormat(string log, params object[] args);
        void Error(object log);
        void ErrorFormat(string log, params object[] args);
        void Fatal(object log);
        void FatalFormat(string log, params object[] args);
    }
}
