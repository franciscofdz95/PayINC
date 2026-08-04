using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Logging
{
    public interface IValidationError
    {
        int ErrorCode
        {
            get;
        }

        string Message
        {
            get;
        }
    }
}
