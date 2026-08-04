using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// implements DocuSign history/change logs associated to an application.
    /// </summary>
    public interface IDocuSignDocHistory
    {
        DateTime TimeStamp
        {
            get;
        }

        string Change
        {
            get;
        }

        string UpdateBy
        {
            get;
        }
    }
}
