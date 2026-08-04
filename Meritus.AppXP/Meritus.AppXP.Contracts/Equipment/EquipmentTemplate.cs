using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Equipment
{
    /// <summary>
    /// base class for equipment templates. all implementations of equipment templates should inherit
    /// from this class. define all common equipment properties here
    /// </summary>
    public class EquipmentTemplate : IEquipment
    {
        protected string _TemplateName = "";
        protected string _TerminalModel = "";
        protected int _TerminalQuantity = 0;
        protected string _GatewayType = "";
        protected int _GatewayQuantity = 0;
        protected string _SoftwareModel = "";
        protected int _SoftwareQuantity = 0;
        protected string _PinPad = "";
        protected int _PinPadQuantity = 0;
        protected string _CheckReader = "";
        protected int _CheckReaderQuantity = 0;
        protected string _PrinterModel = "";
        protected int _PrinterQuantity = 0;

        public EquipmentTemplate()
        {

        }

        public string TemplateName
        {
            get
            {
                return this._TemplateName;
            }
            set
            {
                this._TemplateName = value;
            }
        }

        public string TerminalModel
        {
            get
            {
                return this._TerminalModel;
            }
            set
            {
                this._TerminalModel = value;
            }
        }

        public int TerminalQuantity
        {
            get
            {
                return this._TerminalQuantity;
            }
            set
            {
                this._TerminalQuantity = value;
            }
        }

        public string GatewayType
        {
            get
            {
                return this._GatewayType;
            }
            set
            {
                this._GatewayType = value;
            }
        }

        public int GatewayQuantity
        {
            get
            {
                return this._GatewayQuantity;
            }
            set
            {
                this._GatewayQuantity = value;
            }
        }

        public string SoftwareModel
        {
            get
            {
                return this._SoftwareModel;
            }
            set
            {
                this._SoftwareModel = value;
            }
        }

        public int SoftwareQuantity
        {
            get
            {
                return this._SoftwareQuantity;
            }
            set
            {
                this._SoftwareQuantity = value;
            }
        }

        public string PinPad
        {
            get
            {
                return this._PinPad;
            }
            set
            {
                this._PinPad = value;
            }
        }

        public int PinPadQuantity
        {
            get
            {
                return this._PinPadQuantity;
            }
            set
            {
                this._PinPadQuantity = value;
            }
        }

        public string CheckReader
        {
            get
            {
                return this._CheckReader;
            }
            set
            {
                this._CheckReader = value;
            }
        }

        public int CheckReaderQuantity
        {
            get
            {
                return this._CheckReaderQuantity;
            }
            set
            {
                this._CheckReaderQuantity = value;
            }
        }

        public string PrinterModel
        {
            get
            {
                return this._PrinterModel;
            }
            set
            {
                this._PrinterModel = value;
            }
        }

        public int PrinterQuantity
        {
            get
            {
                return this._PrinterQuantity;
            }
            set
            {
                this._PrinterQuantity = value;
            }
        }
    }
}
