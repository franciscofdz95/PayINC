using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Questions;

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
        protected BankApplication _BankApplication = BankApplication.Unknown;

        protected int _FeeTemplateID = 0;
        protected FeeTemplate _Fee;

        protected int _EquipmentTemplateID = 0;
        protected EquipmentTemplate _Equipment;

        protected int _QuestionTemplateID = 0;
        protected QuestionTemplate _Question;

        protected IApplicationTemplateRepository _Repository;
        protected ILogging _Logger = new Log();

        protected bool _TestMode = true;

        public ApplicationTemplate()
        {

        }

        public ApplicationTemplate(ILogging logging)
        {
            this._Logger = logging;
        }

        public ApplicationTemplate(ILogging logging, IApplicationTemplateRepository repository)
        {
            this._Logger = logging;
            this._Repository = repository;
        }

        public int ApplicationTemplateID
        {
            get
            {
                return this._ApplicationTemplateID;
            }
            set
            {
                this._ApplicationTemplateID = value;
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

        public BankApplication BankApplication
        {
            get
            {
                return this._BankApplication;
            }
            set
            {
                this._BankApplication = value;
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
                this._FeeTemplateID = value;
            }
        }

        public FeeTemplate Fee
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

        public int EquipmentTemplateID
        {
            get
            {
                return this._EquipmentTemplateID;
            }
            set
            {
                this._EquipmentTemplateID = value;
            }
        }

        public EquipmentTemplate Equipment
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

        public int QuestionTemplateID
        {
            get
            {
                return this._QuestionTemplateID;
            }
            set
            {
                this._QuestionTemplateID = value;
            }
        }

        public QuestionTemplate Question
        {
            get
            {
                return this._Question;
            }
            set
            {
                this._Question = value;
            }
        }

        public bool TestMode
        {
            get { return this._TestMode; }
            set { this._TestMode = value; }
        }

        public virtual void Validate()
        {
            List<IValidationError> errors = new List<IValidationError>();

            //validate sales partner. app template must be assigned to a sales partner
            if (this._SalesPartnerID <= 0)
                errors.Add(new ValidationError(AppValidationErrorCode.UnassignedPartner.GetHashCode(), "Application Template must be assiged to a sales partner."));

            //app template needs a name
            if (string.IsNullOrEmpty(this._TemplateName))
                errors.Add(new ValidationError(AppValidationErrorCode.AppTemplateName.GetHashCode(), "Please name your Application Template."));

            //app template needs to be assigned a bank app
            if (this._BankApplication == BankApplication.Unknown)
                errors.Add(new ValidationError(AppValidationErrorCode.AppBankRequired.GetHashCode(), "Application Template must be assigned a bank application."));
            

            //at some point we'll need to revise the validation for app template to have steps.
            //but since those steps have not been defined, we can only validate an app template
            //for all field..and so we'll do this now and likely change it once we figure out what
            //steps are defined for creating an app template

            //we'll validate fees first
            errors.AddRange(this._Fee.Validate());
            errors.AddRange(this._Question.Validate());
            errors.AddRange(this._Equipment.Validate());
            
        }

        
    }
}
