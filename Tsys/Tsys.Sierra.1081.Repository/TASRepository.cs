using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Logging;

namespace Tsys.Sierra1081
{
    public abstract class TASRepository : IDisposable
    {

        protected string _ConnectionString = "";
        protected SqlConnection _DbConnection;
        protected ILogging _Log = new TASLogging();

        public TASRepository(string connStr)
        {
            this.InitDbConnection(connStr);
        }


        public TASRepository(string connStr, ILogging log)
        {
            this._Log = log;

            this.InitDbConnection(connStr);
        }

        protected virtual void InitDbConnection(string connStr)
        {
            this._ConnectionString = connStr;

            this._DbConnection = new SqlConnection(connStr);

            _Log.Info("Initiating connection to database......");

            this._DbConnection.Open();

            _Log.Info("Connection to database established!");
        }

        public void Dispose()
        {
            try
            {
                if(this._DbConnection != null)
                {
                    this._DbConnection.Close();
                    this._DbConnection.Dispose();
                }
            }
            catch
            {
                //suppress exception
            }
        }
    }
}
