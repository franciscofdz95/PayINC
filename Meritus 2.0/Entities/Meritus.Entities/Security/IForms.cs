using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public interface IForms
    {
        Guid PermissionsUID
        {
            get;
        }

        Guid FormUID
        {
            get;
        }

        string ID
        {
            get;
        }

        string Description
        {
            get;
        }

        bool HasAccess
        {
            get;
        }

    }
}
