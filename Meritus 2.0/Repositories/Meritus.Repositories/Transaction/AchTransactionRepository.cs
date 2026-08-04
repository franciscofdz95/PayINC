using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Logging;

namespace Meritus.Transactions
{
    public class AchTransactionRepository : IAchTransactionRepository
    {
        protected ILogging _Log = new Log();

        public AchTransactionRepository()
        {

        }

        public AchTransactionRepository(ILogging log)
        {
            this._Log = log;
        }

        private bool ValidateTransRouteNumber(string transRouteNo)
        {
            bool valid = false;

            try
            {
                this._Log.InfoFormat("Validating Routing Number '{0}'......", transRouteNo);

                using (SqlConnection connection = new SqlConnection(DataLayer.ACHConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //check the routing number against the Ach_Banks table to validate

                    cmd.CommandText = "Ach_Search_Bank";
                    cmd.Parameters.AddWithValue("@TransRoute", transRouteNo);


                    valid = cmd.ExecuteScalar() != null;

                    this._Log.InfoFormat("Routing Number '{0}' is Validated.", transRouteNo);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AchTransactionRepository.ValidateTransRouteNumber while validating routing number {0}: {1}", transRouteNo, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TransactionException(string.Format("Failed to validate routing number: {0}.", transRouteNo), (int)TransactionException.TransactionErrorCode.InvalidRoutingNumber);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AchTransactionRepository.ValidateTransRouteNumber while validating routing number {0}: {1}", transRouteNo, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TransactionException(string.Format("Failed to validate routing number: {0}.", transRouteNo), (int)TransactionException.TransactionErrorCode.InvalidRoutingNumber);
            }

            return valid;

        }
        
        private bool ValidateCheckDigit(string RoutingNumber)
        {
            string Weight = "37137137";
            int intSum = 0;
            int intMod = 0;

             try
            {
                if (Validation.IsValidLong(RoutingNumber) && RoutingNumber.Length == 9)
                {
                    for (int i = 0; i < RoutingNumber.Length - 1; i++)
                    {
                        intSum += int.Parse(RoutingNumber.Substring(i, 1)) * int.Parse(Weight.Substring(i, 1));
                    }

                    intMod = intSum % 10;

                    if (intMod != 0)
                    {
                        intMod = 10 - intMod;
                    }

                    if (RoutingNumber.Substring(8, 1) == intMod.ToString())
                        return true;
                }
            }
             catch (SqlException ex)
             {
                 //log the sql exception and then throw it
                 this._Log.ErrorFormat("A SqlException was thrown in AchTransactionRepository.ValidateCheckDigit while validating routing number {0}: {1}", RoutingNumber, ex.Message);
                 this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                 throw new ApplicationException(string.Format("Failed to validate routing number: {0}.", RoutingNumber));
             }
             catch (Exception ex)
             {
                 //for all other exceptions, log and throw
                 this._Log.ErrorFormat("A {2} was thrown in AchTransactionRepository.ValidateCheckDigit while validating routing number {0}: {1}", RoutingNumber, ex.Message, ex.GetType().Name);
                 this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                 throw new ApplicationException(string.Format("Failed to validate routing number: {0}.", RoutingNumber));
             }

            return false;

        }

        public bool ValidateRouting(string RoutingNumber)
        {
            return (ValidateCheckDigit(RoutingNumber) && ValidateTransRouteNumber(RoutingNumber));
        }

    }
}
