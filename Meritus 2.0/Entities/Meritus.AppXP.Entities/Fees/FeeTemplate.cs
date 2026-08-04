using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.SalesPartners;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// base class for fee templates. all implementations of fee templates should inherit from this
    /// class. define all common fee template properties here and methods to validate fees
    /// </summary>
    public class FeeTemplate : Fee
    {
        protected int _FeeTemplateID = 0;
        protected string _TemplateName = "";
        protected int _SalesPartnerID = 0;
        protected bool _IsNew = true;
        protected SalesPartnerType _SPGroupID = SalesPartnerType.Unknown;

        public FeeTemplate()
        {

        }

        public FeeTemplate(ILogging log)
        {
            this._Log = log;
        }


        #region Properties

        public bool IsNew
        {
            get
            {
                return this._IsNew;
            }
        }

        public int FeeTemplateID
        {
            get
            {
                return this._FeeTemplateID;
            }
            set
            {
                if (this._FeeTemplateID == 0 && value > 0)
                {
                    this._IsNew = false;
                    this._FeeTemplateID = value;
                }
                else
                {
                    throw new FeeTemplateException("Cannot override Fee Template ID.", 11504);
                }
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

        public int SalesPartnerID
        {
            get
            {
                return this._SalesPartnerID;
            }
            set
            {
                this._SalesPartnerID = value;
            }
        }

        public SalesPartnerType SPGroupID
        {
            get
            {
                return this._SPGroupID;
            }
        }

        #endregion

        public override List<IValidationError> Validate()
        {
            List<IValidationError> errors = new List<IValidationError>();
            
            //validate sales partner. fee template must be assigned to a sales partner
            if (this._SalesPartnerID <= 0)
                errors.Add(new ValidationError(FeeValidationError.UnassignedPartner.GetHashCode(), "Fee Template must be assiged to a sales partner."));

            //app template needs a name
            if (string.IsNullOrEmpty(this._TemplateName))
                errors.Add(new ValidationError(FeeValidationError.FeeTemplateName.GetHashCode(), "Please name your Fee Template."));
            
            errors.AddRange(base.Validate());

            if (this._SPGroupID == SalesPartnerType.DirectSales)
                errors.AddRange(ValidateDSFee());

            return errors;
        }


        protected List<IValidationError> ValidateDSFee()
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (this._InterchangeDisc < 0)
                errors.Add(new ValidationError(FeeValidationError.InterchangeDisc.GetHashCode(), "Discover Interchange fee cannot be a negative value."));
            else if (this._InterchangeDisc > 100)
                errors.Add(new ValidationError(FeeValidationError.InterchangeDisc.GetHashCode(), "Discover Interchange fee cannot be greater than 100."));

            if (this._InterchangeMC < 0)
                errors.Add(new ValidationError(FeeValidationError.InterchangeMC.GetHashCode(), "MC Interchange fee cannot be a negative value."));
            else if (this._InterchangeMC > 100)
                errors.Add(new ValidationError(FeeValidationError.InterchangeMC.GetHashCode(), "MC Interchange fee cannot be greater than 100."));

            if (this._InterchangeVisa < 0)
                errors.Add(new ValidationError(FeeValidationError.InterchangeVisa.GetHashCode(), "Visa Interchange fee cannot be a negative value."));
            else if (this._InterchangeVisa > 100)
                errors.Add(new ValidationError(FeeValidationError.InterchangeVisa.GetHashCode(), "Visa Interchange fee cannot be greater than 100."));

            return errors;
        }


    }
}
