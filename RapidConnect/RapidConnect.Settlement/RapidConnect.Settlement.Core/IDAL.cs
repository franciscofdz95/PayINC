using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Core
{
    public interface IDAL
    {
        void Connect(string connectionString);
    }
}
