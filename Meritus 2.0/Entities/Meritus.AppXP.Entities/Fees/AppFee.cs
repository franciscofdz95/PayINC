using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
namespace Meritus.AppXP.Fees
{
    public class AppFee : Fee
    {
        protected int _ApplicationID = 0;

        public AppFee()
        {

        }

        public AppFee(ILogging log)
        {
            this._Log = log;
        }

        

        public int ApplicationID
        {
            get
            {
                return this._ApplicationID;
            }
            set
            {
                if (this._ApplicationID == 0 && value > 0)
                {
                    this._ApplicationID = value;
                }
                else
                {
                    throw new FeeException("Cannot override Application ID.", 11000);
                }
            }
        }

        public override List<IValidationError> Validate()
        {
            return base.Validate();
        }
    }
}
