using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Equipment
{
    
    /// <summary>
    /// inherits from EquipmentException is a specialized exception for equipment templates we'll 
    /// throw this exception with a corresponding error code to define the reason of failure
    /// </summary>
    public class EquipmentTemplateException : EquipmentException
    {
        public EquipmentTemplateException()
        {
        }

        public EquipmentTemplateException(string message)
            : base(message)
        {
        }


        public EquipmentTemplateException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public EquipmentTemplateException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
