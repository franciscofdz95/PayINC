using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// stores DocuSign document field values. need to implement a class that will
    /// store these values.
    /// </summary>
    public interface IDocuSignField
    {
        string Name
        {
            get;
        }

        string Value
        {
            get;
        }

        string Type
        {
            get;
        }
    }
}
