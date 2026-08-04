using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class TableSD : TableSDBase
    {
        public TableSD()
        {
            //Length of this class
            Length = 2;
        }

        public override List<byte> GetData()
        {            
            Data.Add(0x53); // S 
            Data.Add(0x44); // D

            return Data;
        }

        public override string GetDescription()
        {
            return "Table SD";
        }

        public override int GetLength()
        {
            return Length;
        }
    }
}
