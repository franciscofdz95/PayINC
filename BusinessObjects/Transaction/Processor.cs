using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Data.SqlClient;

namespace PaymentXP.BusinessObjects
{
    public struct AuthorizationPlatforms
    {
        public const string Denarii = "41B9A722-9CBB-48DB-A6FC-B0573BE77330";
        public const string Borgun = "3D9DE207-7777-40E4-ADCE-4A66E36D39D2";
        public const string NMI = "04E49E86-8B5B-4545-A80B-27F82825B252";
        public const string SecurePay = "DE95CC25-6376-4C03-8D4C-8939C9A009E8";
        public const string TSys = "84449083-E94A-4C4D-94D7-C021B9DA2003";
        public const string Omaha = "B787BAB7-4901-4984-9AF2-7101AED08957";
        public const string Nashville = "04D4C5DE-FA4D-4FAB-B744-D2569234F104";
        public const string Compass = "E10439C3-F025-43F5-A8F4-0D3BD4D5EB2F";
        public const string TSysHarris = "F3A18BC7-819D-4C22-BAD0-77C7DF061811";
    }

    public struct SettlementPlatforms
    {
        public const string Tsys = "8CF65020-9D6A-4EF5-869E-0B3234D662DF";
        public const string NMI = "62F7922C-1CBF-4186-9784-0C0D21881B2A";
        public const string North = "9505AB8F-1F8C-463C-90C2-1445189AE79A";
        public const string SecurePay = "A2A199E0-653C-48AF-9203-2AE3A5A63130";
        public const string GlobalPaymentsEast = "2980F0E1-A1BE-4169-AF75-43CA0C41B450";
        public const string Paymentech = "619EFAE0-A9B5-4B46-A3A4-5372804586C2";
        public const string Unknown = "2A3E1DD2-01EF-4126-9A0A-693501C4505F";
        public const string RBSLynk = "461ABD88-1F69-4050-8F0D-7822F9A21CBA";
        public const string Borgun = "773AD478-A762-4CF4-A696-E034B86837AB";
        public const string Omaha = "C044948E-DC40-47F1-BDDC-E88ADDEDF2BF";
        public const string Concord = "49C5042E-998B-45EF-97D9-F20EA19E09A6";
        public const string Pago = "0B6CC47B-DF54-437B-882C-FEA4F825E3B0";
    }


    public abstract class Processor
    {
        private static string _NotifyFromEmail = Constants.GLOBAL_EMAIL_FROM_ADDRESS;
        private static string _NotifyToEmail = Constants.IRVINE_GW;

        private CreditCardTransaction m_Transaction;
        private bool _DummyAction = false;

        public Processor(CreditCardTransaction transaction)
        {
            this.m_Transaction = transaction;
        }

        public Processor(CreditCardTransaction transaction, bool dummyAction)
        {
            this.m_Transaction = transaction;
            this._DummyAction = dummyAction;
        }

        public CreditCardTransaction Transaction
        {
            get
            {
                return m_Transaction;
            }
            set
            {
                m_Transaction = value;
            }
        }

        public bool DummyAction
        {
            get
            {
                return _DummyAction;
            }
            protected set
            {
                _DummyAction = value;
            }
        }

        protected virtual int SwitchPostAddress(int platformPostID, bool isActive)
        {
            int rowsAffected = 0;

            SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                
                cmd.CommandText = "sp_UpdatePlatformPostActive";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@PlatformPostID", platformPostID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@IsActive", isActive));

                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                rowsAffected = -1;
            }
            finally
            {
                if (conn != null)
                    conn.Close();
            }

            return rowsAffected;
        }

        public static string NotifyFromEmail
        {
            get
            {
                return Processor._NotifyFromEmail;
            }
        }

        public static string NotifyToEmail
        {
            get
            {
                return Processor._NotifyToEmail;
            }
        }
    }
}
