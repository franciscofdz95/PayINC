using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Equipment;

namespace Meritus.AppXP.Apps
{
    /// <summary>
    /// base class for application templates. any class implementation of application template
    /// must inherit from this class or any other base class that inherits from this class
    /// </summary>
    public class ApplicationTemplate
    {
        protected int _ApplicationTemplateID = 0;
        protected string _TemplateName = "";
        protected int _SalesPartnerID = 0;
        protected IFee _Fee;
        protected IEquipment _Equipment;

        public int ApplicationTemplateID
        {
            get
            {
                return this._ApplicationTemplateID;
            }
        }

        public string TemplateName
        {
            get
            {
                return this._TemplateName;
            }
            set
            {
                this._TemplateName = value;
            }
        }

        public int SalesPartner
        {
            get
            {
                return this._SalesPartnerID;
            }
        }

        public IFee Fee
        {
            get
            {
                return this._Fee;
            }
            set
            {
                this._Fee = value;
            }
        }

        public IEquipment Equipment
        {
            get
            {
                return this._Equipment;
            }
            set
            {
                this._Equipment = value;
            }

        }



    }
}
