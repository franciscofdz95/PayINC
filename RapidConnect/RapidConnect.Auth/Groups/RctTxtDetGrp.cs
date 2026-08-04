using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    public partial class RctTxtDetGrp
    {

        private string rctTxtDataField;

        /// <remarks/>
        public string RctTxtData
        {
            get
            {
                return this.rctTxtDataField;
            }
            set
            {
                this.rctTxtDataField = value;
            }
        }
    }
}
