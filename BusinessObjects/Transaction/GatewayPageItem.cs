using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class GatewayPageItem
    {
        public GatewayPageItem() { }

        public int GatewayPageSettingID { get; set; }

        public int GatewayPageFieldMappingID { get; set; }

        public int GatewayPageFieldID { get; set; }

        public int GatewayPageID { get; set; }

        public int GatewayPageFieldCategoryID { get; set; }

        public string Category { get; set; }

        public string FieldName { get; set; }

        public string PropertyName { get; set; }

        public string OverrideFieldName { get; set; }

        public bool IsVisible { get; set; }

        public bool IsRequire { get; set; }

        public int SourceID { get; set; }

        public string DefaultValue { get; set; }

        public int DataTypeID { get; set; }

        public string DataType { get; set; }

        public int MaxAllowedLength { get; set; }

    }
}
