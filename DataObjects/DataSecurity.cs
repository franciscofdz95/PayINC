using System.Data;
using System.Data.SqlClient;

namespace PaymentXP.DataObjects
{
    public class DataSecurity
    {
        private static DataSecurity m_Instance;

        public static DataSecurity GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataSecurity();

            return m_Instance;
        }

        public DataSecurity() { }
        public int ValidateCaptchaCode(string captchaCode, string formName, int portalID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ValidateCaptchaCode";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@CaptchaCode", captchaCode));
            cmd.Parameters.Add(new SqlParameter("@FormName", formName));
            cmd.Parameters.Add(new SqlParameter("@PortalID", portalID));

            var value = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return int.Parse(value);
        }
        public int ValidateCaptchaCodeAtLoad(string captchaCode)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ValidateCaptchaCodeAtLoad";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@CaptchaCode", captchaCode));

            var value = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return int.Parse(value); 
        }
    }
}
