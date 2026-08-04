using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.Owners;
using Meritus.AppXP.Apps;
using Meritus.Common;

namespace Meritus.AppXP.Owners
{
    public class AppOwner : Owner, IAppOwner
    {
        protected bool _Delete = false;
        protected int _ApplicationID = 0;

        #region IAppOwner Members

        public int ApplicationID
        {
            get { return _ApplicationID; }
            set
            {
                this._ApplicationID = value;
            }
        }

        public bool Delete
        {
            get
            {
                return this._Delete;
            }
            set
            {
                this._Delete = value;
            }
        }

        #endregion


        public virtual IEnumerable<IValidationError> Validate(ApplicationMode IsPartner)
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (IsPartner != ApplicationMode.IsPartner)
            {
                if (string.IsNullOrWhiteSpace(this._FirstName))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerFirstName, string.Format("Owner {0} First Name required.", this.Position)));

                if (string.IsNullOrWhiteSpace(this._LastName))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerLastName, string.Format("Owner {0} Last Name required.", this.Position)));

                if (this._Title == OwnerTitle.Unknown || string.IsNullOrWhiteSpace(this._Title.ToString()))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerTitle, string.Format("Owner {0} Company Title required.", this.Position)));

                if (string.IsNullOrWhiteSpace(this._HomePhone))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerPhone, string.Format("Owner {0} Home Phone required.", this.Position)));

                if (string.IsNullOrWhiteSpace(this._Address))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerAddress, string.Format("Owner {0} Home Address required.", this.Position)));

                if (string.IsNullOrWhiteSpace(this._City))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerCity, string.Format("Owner {0} City required.", this.Position)));

                if (string.IsNullOrWhiteSpace(this._State))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerState, string.Format("Owner {0} State required.", this.Position)));

                if (string.IsNullOrWhiteSpace(this._Zip))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerZip, string.Format("Owner {0} Zip code required.", this.Position)));

                if (string.IsNullOrWhiteSpace(this._SSN))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerSSN, string.Format("Owner {0} SSN required.", this.Position)));

                if (this._DOB == DateTime.MinValue)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerDOB, string.Format("Owner {0} Date of Birth required.", this.Position)));
                else if (!Validation.IsValidDateTime(this._DOB.ToString()))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerDOB, string.Format("Invalid Owner {0} Date of Birth.", this.Position)));

                if (this.PercentOwnership <= 0)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerPercent, string.Format("Owner {0} Ownership percentage must be greater than 0 %.", this.Position)));

            }

            errors.AddRange(ValidateFormatting());

            return errors;
        }    

        /// <summary>
        /// validates the owner for Invalid values 
        /// </summary>
        /// <param></param>
        /// <returns></returns>
        protected virtual List<IValidationError> ValidateFormatting()
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (!string.IsNullOrWhiteSpace(this._HomePhone) && !this._HomePhone.IsNumeric(10))
                errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidOwnerPhone, string.Format("Owner {0} Home Phone needs to be in the correct format.", this.Position)));

            if (!string.IsNullOrWhiteSpace(this._Zip) && !Validation.IsValidZip(this._Zip))
                errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidOwnerZip, string.Format("Owner's Zip code needs to be in the correct format.", this.Position)));

            if (!string.IsNullOrWhiteSpace(this._SSN) && !this._SSN.IsNumeric(9))
                errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidOwnerSSN, string.Format("Owner {0} SSN needs to be in the correct format.", this.Position)));

            if (this._DOB != DateTime.MinValue && this._DOB > DateTime.Now.AddYears(-18))
                errors.Add(new ValidationError((int)AppValidationErrorCode.OwnerNot18, string.Format("Owner {0} must be at least 18 years old.", this.Position)));


            return errors;
        }
    }
}
