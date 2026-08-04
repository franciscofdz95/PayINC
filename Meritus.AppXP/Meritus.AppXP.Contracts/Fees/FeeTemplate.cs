using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// base class for fee templates. all implementations of fee templates should inherit from this
    /// class. define all common fee template properties here and methods to validate fees
    /// </summary>
    public class FeeTemplate : IFee
    {
        protected int _FeeTemplateID = 0;
        protected string _TemplateName = "";
        protected int _ApplicationID = 0;
        protected decimal _VisaTransFee = 0;
        protected decimal _VisaRate = 0;
        protected decimal _MasterCardTransFee = 0;
        protected decimal _MasterCardRate = 0;
        protected decimal _DiscoverTransFee = 0;
        protected decimal _DiscoverRate = 0;
        protected decimal _AmericanExpressTransFee = 0;
        protected decimal _AmericanExpressRate = 0;

        public FeeTemplate()
        {

        }

        public int FeeTemplateID
        {
            get
            {
                return this._FeeTemplateID;
            }
        }

        public string TemplateName
        {
            get
            {
                return this._TemplateName;
            }
        }

        public int ApplicationID
        {
            get
            {
                return this._ApplicationID;
            }
        }

        public decimal VisaTransFee
        {
            get
            {
                return this._VisaTransFee;
            }
            set
            {
                this._VisaTransFee = value;
            }
        }

        public decimal VisaRate
        {
            get
            {
                return this._VisaRate;
            }
            set
            {
                this._VisaRate = value;
            }
        }

        public decimal MasterCardTransFee
        {
            get
            {
                return this._MasterCardTransFee;
            }
            set
            {
                this._MasterCardTransFee = value;
            }
        }

        public decimal MasterCardRate
        {
            get
            {
                return this._MasterCardRate;
            }
            set
            {
                this._MasterCardRate = value;
            }
        }

        public decimal DiscoverTransFee
        {
            get
            {
                return this._DiscoverTransFee;
            }
            set
            {
                this._DiscoverTransFee = value;
            }
        }

        public decimal DiscoverRate
        {
            get
            {
                return this._DiscoverRate;
            }
            set
            {
                this._DiscoverRate = value;
            }
        }

        public decimal AmericanExpressTransFee
        {
            get
            {
                return this._AmericanExpressTransFee;
            }
            set
            {
                this._AmericanExpressTransFee = value;
            }
        }

        public decimal AmericanExpressRate
        {
            get
            {
                return this._AmericanExpressRate;
            }
            set
            {
                this._AmericanExpressRate = value;
            }
        }

    }
}
