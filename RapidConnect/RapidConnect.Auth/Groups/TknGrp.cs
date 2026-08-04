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
    public partial class TknGrp
    {

        private string tknReqIDField;

        private string tknLvlField;

        private string tknLstFourField;

        private string tknBlkAField;

        private string tknBlkBField;

        private PropTknFlgType propTknFlgField;

        private bool propTknFlgFieldSpecified;

        /// <remarks/>
        public string TknReqID
        {
            get
            {
                return this.tknReqIDField;
            }
            set
            {
                this.tknReqIDField = value;
            }
        }

        /// <remarks/>
        public string TknLvl
        {
            get
            {
                return this.tknLvlField;
            }
            set
            {
                this.tknLvlField = value;
            }
        }

        /// <remarks/>
        public string TknLstFour
        {
            get
            {
                return this.tknLstFourField;
            }
            set
            {
                this.tknLstFourField = value;
            }
        }

        /// <remarks/>
        public string TknBlkA
        {
            get
            {
                return this.tknBlkAField;
            }
            set
            {
                this.tknBlkAField = value;
            }
        }

        /// <remarks/>
        public string TknBlkB
        {
            get
            {
                return this.tknBlkBField;
            }
            set
            {
                this.tknBlkBField = value;
            }
        }

        /// <remarks/>
        public PropTknFlgType PropTknFlg
        {
            get
            {
                return this.propTknFlgField;
            }
            set
            {
                this.propTknFlgField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool PropTknFlgSpecified
        {
            get
            {
                return this.propTknFlgFieldSpecified;
            }
            set
            {
                this.propTknFlgFieldSpecified = value;
            }
        }
    }
}
