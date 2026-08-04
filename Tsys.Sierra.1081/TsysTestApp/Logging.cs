using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using log4net;
using log4net.Config;

namespace TsysSettlement
{
    class Logging
    {
        private static ILog _TsysSettlementLog = log4net.LogManager.GetLogger("Job.TsysSettlement");

        static Logging()
        {
            log4net.Config.XmlConfigurator.Configure();
        }

        public static ILog TsysSettlementLog
        {
            get { return _TsysSettlementLog; }
        }
    }
}
