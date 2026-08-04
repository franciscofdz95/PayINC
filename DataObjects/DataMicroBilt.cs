using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public static class DataMicroBilt
    {
        public static MBRequest InsertMicroBiltRequest(MBRequest obj)
        {
            
            if (obj != null && obj.ZID > 0 && obj.TransID > 0)
            {

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "sp_MicrobiltRequestInsert";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@TransID", obj.TransID));
                    cmd.Parameters.Add(new SqlParameter("@FraudXPCostID", obj.FraudXPCostID));
                    cmd.Parameters.Add(new SqlParameter("@ZID", obj.ZID));
                    cmd.Parameters.Add(new SqlParameter("@RoutingNumber", obj.RoutingNumber));
                    cmd.Parameters.Add(new SqlParameter("@AccountNo", obj.AccountNumber));
                    cmd.Parameters.Add(new SqlParameter("@Amount", obj.Amount));
                    cmd.Parameters.Add(new SqlParameter("@LicenseNumber", obj.LicenseNumber));
                    cmd.Parameters.Add(new SqlParameter("@LicenseState", obj.LicenseState));
                    cmd.Parameters.Add(new SqlParameter("@ContactFirstName", obj.ContactFirstName));
                    cmd.Parameters.Add(new SqlParameter("@ContactLastName", obj.ContactLastName));
                    cmd.Parameters.Add(new SqlParameter("@ContactAddress", obj.ContactAddress));
                    cmd.Parameters.Add(new SqlParameter("@ContactCity", obj.ContactCity));
                    cmd.Parameters.Add(new SqlParameter("@ContactState", obj.ContactState));
                    cmd.Parameters.Add(new SqlParameter("@ContactCountry", obj.ContactCountry));
                    cmd.Parameters.Add(new SqlParameter("@ContactPhoneNumber", obj.ContactPhoneNumber));
                    cmd.Parameters.Add(new SqlParameter("@ContactPhoneType", obj.ContactPhoneType));
                    cmd.Parameters.Add(new SqlParameter("@BankAccountType", (int)obj.accountType));
                    cmd.Parameters.Add(new SqlParameter("@RequestXML", obj.RequestXML));
                    cmd.Parameters.Add(new SqlParameter("@CheckNumber", obj.CheckNumber));
                    cmd.Parameters.Add(new SqlParameter("@ContactZip", obj.ContactZip));
                    
                    string ret = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

                    if (!string.IsNullOrWhiteSpace(ret))
                    {
                        obj.MicroBiltRequestID = Convert.ToInt32(ret);
                    }
                    
                }
            }

            return obj;

        }

        public static MBResponse InsertMicroBiltResponse(MBResponse obj)
        {
            if (obj != null && obj.ZID > 0 && obj.TransID > 0)
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "sp_MicrobiltResponseInsert";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@TransID", obj.TransID));
                    cmd.Parameters.Add(new SqlParameter("@MicroBiltRequestID", obj.MicroBiltRequestID));

                    cmd.Parameters.Add(new SqlParameter("@FraudXPCostID", (int)obj.efraudxpcost));
                    cmd.Parameters.Add(new SqlParameter("@ZID", obj.ZID));
                    cmd.Parameters.Add(new SqlParameter("@RequestUID", obj.RequestUID));
                    cmd.Parameters.Add(new SqlParameter("@StatusDesc", obj.StatusDesc));
                    cmd.Parameters.Add(new SqlParameter("@StatusCode", obj.StatusCode));
                    cmd.Parameters.Add(new SqlParameter("@DecisionDesc", obj.decisionDesc));
                    cmd.Parameters.Add(new SqlParameter("@DecisionCode", obj.decisionCode));
                    cmd.Parameters.Add(new SqlParameter("@DecisionTimestamp", obj.decisionTimestamp));
                    cmd.Parameters.Add(new SqlParameter("@DecisionReason", obj.decisionReason));
                    cmd.Parameters.Add(new SqlParameter("@RiskLevel", obj.riskLevel));
                    cmd.Parameters.Add(new SqlParameter("@Message", obj.message));
                    cmd.Parameters.Add(new SqlParameter("@FirstSeen", obj.firstSeen));
                    cmd.Parameters.Add(new SqlParameter("@Category", obj.category));
                    cmd.Parameters.Add(new SqlParameter("@FirstName1", obj.firstName1));
                    cmd.Parameters.Add(new SqlParameter("@LastName1", obj.lastName1));
                    cmd.Parameters.Add(new SqlParameter("@Telephone1", obj.telephone1));
                    cmd.Parameters.Add(new SqlParameter("@FirstName2", obj.firstName2));
                    cmd.Parameters.Add(new SqlParameter("@LastName2", obj.lastName2));
                    cmd.Parameters.Add(new SqlParameter("@Telephone2", obj.telephone2));
                    cmd.Parameters.Add(new SqlParameter("@PositiveTransactions", obj.positiveTransactions));
                    cmd.Parameters.Add(new SqlParameter("@PositiveAmount", obj.positiveAmount));
                    cmd.Parameters.Add(new SqlParameter("@PaidTransactions", obj.paidTransactions));
                    cmd.Parameters.Add(new SqlParameter("@PaidAmount", obj.paidAmount));
                    cmd.Parameters.Add(new SqlParameter("@NegativeTransactions", obj.negativeTransactions));
                    cmd.Parameters.Add(new SqlParameter("@NegativeAmount", obj.negativeAmount));
                    cmd.Parameters.Add(new SqlParameter("@NoOfNegativeTxnsOnLinkedDL", obj.noOfNegativeTxnsOnLinkedDL));
                    cmd.Parameters.Add(new SqlParameter("@DollarNegativeLinkedDL", obj.dollarNegativeLinkedDL));
                    cmd.Parameters.Add(new SqlParameter("@AverageDaysToPay", obj.averageDaysToPay));
                    cmd.Parameters.Add(new SqlParameter("@ResponseXML", obj.ResponseXML));

                    string ret = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

                    if (!string.IsNullOrWhiteSpace(ret))
                    {
                        obj.MicroBiltResponseID = Convert.ToInt32(ret);
                    }
                }
            }

            return obj;
        }
    }
}
