using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// implements IDocuSignField and stores DocuSign document fields.
    /// </summary>
    public class DocuSignField : IDocuSignField
    {
        private string _Name = "";
        private string _Value = "";
        private string _Type = "";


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

        public string Value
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

        public string Type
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
