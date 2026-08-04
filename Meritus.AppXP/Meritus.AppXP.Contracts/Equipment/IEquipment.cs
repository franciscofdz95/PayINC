using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Equipment
{
    /// <summary>
    /// interface for equipment. all common equipment properties should be added here
    /// </summary>
    public interface IEquipment
    {
        string TerminalModel
        {
            get;
            set;
        }

        int TerminalQuantity
        {
            get;
            set;
        }

        string GatewayType
        {
            get;
            set;
        }

        int GatewayQuantity
        {
            get;
            set;
        }

        string SoftwareModel
        {
            get;
            set;
        }

        int SoftwareQuantity
        {
            get;
            set;
        }

        string PinPad
        {
            get;
            set;
        }

        int PinPadQuantity
        {
            get;
            set;
        }

        string CheckReader
        {
            get;
            set;
        }

        int CheckReaderQuantity
        {
            get;
            set;
        }

        string PrinterModel
        {
            get;
            set;
        }

        int PrinterQuantity
        {
            get;
            set;
        }
    }
}
