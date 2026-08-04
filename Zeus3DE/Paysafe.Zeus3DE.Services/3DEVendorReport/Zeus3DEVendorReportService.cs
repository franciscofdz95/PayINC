using Paysafe.Zeus3DE.Core;
using Paysafe.Zeus3DE.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Services
{
    public class Zeus3DEVendorReportService : BaseRepository<Zeus3DEVendorReport>
    {
        public Zeus3DEVendorReportService()
        {

        }

        public bool IsExist(int zid,string reportURL)
        {
            IEnumerable<Zeus3DEVendorReport> _reportList = this.Get(X => X.ReportURL == reportURL && X.ZID == zid);
            return _reportList.Count() > 0 ? true : false;
        }
    }
}
