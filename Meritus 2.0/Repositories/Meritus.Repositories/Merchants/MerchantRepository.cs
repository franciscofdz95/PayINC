using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.Merchants
{
    public class MerchantRepository : IMerchantRepository
    {
        protected ILogging _Log = new Log();

        public MerchantRepository()
        {

        }

        public MerchantRepository(ILogging log)
        {
            this._Log = log;
        }

        #region IMerchantRepository Members

        public bool ValidateActivationCode(string ActivationCode, string ZID)
        {
            bool valid = false;

            try
            {
                this._Log.InfoFormat("Validating Activation Code '{0}'......", ActivationCode);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //check the routing number against the Ach_Banks table to validate

                    cmd.CommandText = "Ach_Search_Bank";
                    cmd.Parameters.AddWithValue("@ActivationCode", ActivationCode);


                    if (ZID != string.Empty)
                        cmd.Parameters.AddWithValue("@MerchantID", ZID);

                    SqlParameter prm = new SqlParameter("@ErrorString", SqlDbType.VarChar, 250);
                    prm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(prm);

                    string ErrorString = string.Empty;

                    cmd.ExecuteNonQuery();

                    //output and assign Error string
                    ErrorString = cmd.Parameters["@ErrorString"].Value.ToString();
                    
                    valid = ErrorString != string.Empty;

                    this._Log.InfoFormat("Activation Code '{0}' is Validated.", ActivationCode);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in MerchantRepository.ValidateActivationCode while validating activation code {0}: {1}", ActivationCode, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new MerchantException(string.Format("Failed to validate activation code: {0}.", ActivationCode), (int)MerchantException.MerchantErrorCode.InvalidActivation);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in MerchantRepository.ValidateActivationCode while validating activation code {0}: {1}", ActivationCode, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new MerchantException(string.Format("Failed to validate activation code: {0}.", ActivationCode), (int)MerchantException.MerchantErrorCode.InvalidActivation);
            }

            return valid;
        }

        #endregion
    }
}
