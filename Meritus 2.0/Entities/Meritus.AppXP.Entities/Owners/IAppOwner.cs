using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Owners;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Owners
{
    public interface IAppOwner : IOwner 
    {
        int ApplicationID
        {
            get;
            set;
        }

        //int SignatureID
        //{
        //    get;
        //    set;
        //}

        //byte[] Signature
        //{
        //    get;
        //    set;
        //}

        bool Delete
        {
            get;
            set;
        }

        IEnumerable<IValidationError> Validate(ApplicationMode IsPartner);
    }
}
