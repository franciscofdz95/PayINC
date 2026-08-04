using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public class Permissions: IPermission
    {
        protected Guid _PermissionUID;
        protected Guid _UserUID;
        //protected Guid _FormUID;
        protected string _PermissionID = string.Empty;
        protected string _Description = string.Empty;
        protected string _ItemKey = string.Empty;
        protected string _Type = string.Empty;
        protected Guid _GroupUID;
        protected string _ControlDesc = string.Empty;
        //protected string _FormID = string.Empty;
        protected string _GroupName = string.Empty;
        protected string _FormDesc = string.Empty;
        protected string _PortalName = string.Empty;
        protected bool _Read = false;

        #region IPermission Members

        public Guid PermissionUID
        {
            get { return _PermissionUID; }
            set { }
        }

        public Guid UserUID
        {
            get { return _UserUID; }
            set { }
        }

        //public Guid FormUID
        //{
        //    get { return _FormUID; }
        //    set { }
        //}

        public string PermissionID
        {
            get { return _PermissionID; }
            set { }
        }

        public string Description
        {
            get { return _Description; }
            set { }
        }

        public string ItemKey
        {
            get { return _ItemKey; }
            set { }
        }

        public string Type
        {
            get { return _Type; }
            set { }
        }

        public Guid GroupUID
        {
            get { return _GroupUID; }
            set { }
        }

        public string ControlDesc
        {
            get { return _ControlDesc; }
            set { }
        }

        //public string FormID
        //{
        //    get { return _FormID; }
        //    set { }
        //}

        public string GroupName
        {
            get { return _GroupName; }
            set { }
        }

        public string FormDesc
        {
            get { return _FormDesc; }
            set { }
        }

        public string PortalName
        {
            get { return _PortalName; }
            set { }
        }

        public bool Read
        {
            get { return _Read; }
            set { }
        }

        #endregion
    }
}
