using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Logging
{
    /// <summary>
    /// defines logging for application XP. all classes need to implement this interface
    /// to enable logging. each class that needs logging needs to have a reference to this
    /// interface with a instantiated logging class set in the constructor
    /// </summary>
    public interface ILogging
    {
        void Debug(object log);
        void DebugFormat(object log, params object[] args);
        void Info(object log);
        void InfoFormat(object log, params object[] args);
        void Error(object log);
        void ErrorFormat(object log, params object[] args);
        void Fatal(object log);
        void FatalFormat(object log, params object[] args);
    }
}
