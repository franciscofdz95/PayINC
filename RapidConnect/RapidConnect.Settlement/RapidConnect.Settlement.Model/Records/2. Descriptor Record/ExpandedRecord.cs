using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    public class ExpandedRecord : IBaseRecord
    {
        private string _recordID = "";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }
    }
}
