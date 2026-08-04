using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public class Portal: IPortal
    {
        private int _PortalID = 0;
        private MPortal _MeritusPortal = MPortal.Unknown;
        private string _PortalName = "";
        private string _Description = "";
        private bool _Enabled = false;

        public Portal()
        {

        }

        #region IPortals Members

        public int PortalID
        {
            get
            {
                return this._PortalID;
            }
            set
            {
                this._PortalID = value;
            }
        }

        public MPortal MeritusPortal
        {
            get
            {
                return this._MeritusPortal;
            }
            set
            {
                this._MeritusPortal = value;
            }
        }

        public string PortalName
        {
            get
            {
                return this._PortalName;
            }
            set
            {
                this._PortalName = value;
            }
        }

        public string Description
        {
            get
            {
                return this._Description;
            }
            set
            {
                this._Description = value;
            }
        }

        public bool Enabled
        {
            get
            {
                return this._Enabled;
            }
            set
            {
                this._Enabled = value;
            }
        }

        #endregion
    }
}
