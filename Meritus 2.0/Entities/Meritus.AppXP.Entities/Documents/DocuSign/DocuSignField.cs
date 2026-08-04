using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Meritus.AppXP.Documents.DocuSign
{
    /// <summary>
    /// implements IDocuSignField and stores DocuSign document fields.
    /// </summary>
    public class DocuSignField : IDocuSignField
    {
        private string _Name = "";
        private string _Value = "";
        private DocuSignTabType _Type = DocuSignTabType.Unknown;
        private string _TabLabel = "";

        public string tabLabel
        {
            get
            {
                return this._TabLabel;
            }
            set
            {
                this._TabLabel = value;
            }
        }

        [ScriptIgnore]
        public string Name
        {
            get
            {
                return this._Name;
            }
            set
            {
                this._Name = value;
            }
        }

        public string value
        {
            get
            {
                return this._Value;
            }
            set
            {
                this._Value = value;
            }
        }

        [ScriptIgnore]
        public DocuSignTabType Type
        {
            get
            {
                return this._Type;
            }
            set
            {
                this._Type = value;
            }
        }
    }
}
