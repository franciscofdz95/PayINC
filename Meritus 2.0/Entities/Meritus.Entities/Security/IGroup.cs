using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    /// <summary>
    /// group defines a set of permissions a user will inherit when assigned to a group
    /// </summary>
    public interface IGroup
    {
        Guid GroupUID
        {
            get;
        }

        string GroupID
        {
            get;
        }
        
        string GroupName
        {
            get;
        }

        string Description
        {
            get;
        }

        bool Enabled
        {
            get;
        }
        
        IEnumerable<IForms> Forms
        {
            get;
        }

    }
}
