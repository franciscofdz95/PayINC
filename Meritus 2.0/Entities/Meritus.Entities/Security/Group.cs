using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public class Group : IGroup
    {

        protected Guid _GroupUID;
        protected string _GroupID = string.Empty;
        protected string _GroupName = string.Empty;
        protected string _Description = string.Empty;
        protected IEnumerable<IForms> _Forms = null;
        protected bool _Enabled = false;

        #region IGroup Members

        public Guid GroupUID
        {
            get { return _GroupUID; }
            set { }
        }

        public string GroupID
        {
            get { return _GroupID; }
            set { }
        }

        public string GroupName
        {
            get { return _GroupName; }
            set { }
        }

        public string Description
        {
            get { return _Description; }
            set { }
        }

        public bool Enabled
        {
            get { return _Enabled; }
            set { }
        }

        public IEnumerable<IForms> Forms
        {
            get { return _Forms; }
            set { }
        }

        #endregion
    }
}
