using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Api
{
    [Serializable]
    public class ApiParam
    {

        public int ApiResourceID { get; set; }

        public string InternalName { get; set; }

        public string ExternalName { get; set; }

        public bool IsRequired { get; set; }

        public string Description { get; set; }

        //public int ReportParameterTypeID { get; set; }

        public string DefaultValue { get; set; }

        /// <summary>
        /// corresponds with PaymentXP.BusinessObjects.DataType emum
        /// </summary>
        public int DataTypeID { get; set; }

        public int? FieldSize { get; set; }

        public override string ToString()
        {
            return string.Format("ExternalName={0}, IsRequired={1}, DefaultValue={2}", ExternalName, IsRequired, DefaultValue);
        }

    }
}
