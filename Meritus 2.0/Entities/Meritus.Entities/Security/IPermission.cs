using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    /// <summary>
    /// permission defines the rights/actions that can be performed for an object
    /// </summary>
    public interface IPermission
    {

        Guid PermissionUID
        {
            get;
        }

        Guid UserUID
        {
            get;
        }

        //Guid FormUID
        //{
        //    get;
        //}

        string PermissionID
        {
            get;
        }

        string Description
        {
            get;
        }

        string ItemKey
        {
            get;
        }

        string Type
        {
            get ;
        }

        Guid GroupUID
        {
            get;
        }

        string ControlDesc
        {
            get;
        }

        //string FormID
        //{
        //    get;
        //}

        string GroupName
        {
            get;
        }

        string FormDesc
        {
            get;
        }

        string PortalName
        {
            get;
        }
        
        bool Read
        {
            get;
        }
    }
}
