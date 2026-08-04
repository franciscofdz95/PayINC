using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataToken
    {
        private static Dictionary<string, Token> m_Tokens;

        public static Dictionary<string, Token> GetTokens()
        {
            if (m_Tokens == null)
                m_Tokens = new Dictionary<string, Token>(StringComparer.OrdinalIgnoreCase);

            return m_Tokens;
        }

        public static Token GetTokenFromMemory(string TokenUID)
        {
            Token token = null;

            if (GetTokens().TryGetValue(TokenUID, out token))
            {
                return token;
            }
            else
            {
                return null;
            }

        }


        public static HostedPaymentToken SelectHostedPaymentToken(int merchantID, string str_token)
        {
            HostedPaymentToken t = null;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectHostedPaymentToken";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@ZID", merchantID);
                prms.Add("@Token", str_token);
                DataLayer.AppendParamters(cmd, prms);

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

                if (dt != null && dt.Rows.Count == 1)
                {
                    t = DataToken.FillHostedPaymentToken(dt.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                t = null;
            }

            return t;
        }

        public static HostedPaymentToken FillHostedPaymentToken(DataRow dr)
        {
            HostedPaymentToken obj = new HostedPaymentToken();
            try
            {
                obj.ZID = Convert.ToInt32(dr["ZID"]);
                obj.MerchantKey = CommonUtility.Util.if_s(dr["MerchantKey"]);
                obj.EncryptKey = CommonUtility.Util.if_s(dr["EncryptKey"]);
                obj.UseToken = CommonUtility.Util.if_b(dr["UseToken"], false);
                obj.Token = CommonUtility.Util.if_s(dr["Token"], "");
                obj.UserCreated = CommonUtility.Util.if_s(dr["UserCreated"]);
                obj.UserUpdated = CommonUtility.Util.if_s(dr["UserUpdated"]);
                obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
                obj.DateUpdated = CommonUtility.Util.if_d(dr["DateUpdated"]);
                obj.IsActive = CommonUtility.Util.if_b(dr["IsActive"], false);
                obj.IsMobileActive = CommonUtility.Util.if_b(dr["IsMobileActive"], false);
            }
            catch (Exception ex)
            {

            }
            return obj;
        }


        public static void CleanTokens()
        {
            Dictionary<string, Token> tokens = GetTokens();

            List<string> liRemove = new List<string>();

            foreach (KeyValuePair<string, Token> kvp in tokens)
            {
                if (!kvp.Value.IsValid)
                {
                    liRemove.Add(kvp.Key);
                }
            }

            foreach (string token_uid in liRemove)
            {
                m_Tokens.Remove(token_uid);
            }

        }

        public static int InsertToken(Token t)
        {
            int ret = 0;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertToken";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();

                prms.Add("@MerchantID", t.MerchantID);

                if (!string.IsNullOrEmpty(t.MerchantKey))
                {
                    prms.Add("@MerchantKey", t.MerchantKey);
                }

                prms.Add("@IPAddress", t.IPAddress);
                prms.Add("@AccountNumber", t.AccountNumber);
                prms.Add("@RoutingNumber", t.RoutingNumber);
                prms.Add("@CardNumber", t.CardNumber);
                prms.Add("@CardExpDate", t.CardExpDate);
                prms.Add("@CustomerID", t.CustomerID);
                prms.Add("@Amount", t.Amount);
                prms.Add("@DateCreated", DateTime.Now);


                DataLayer.AppendParamters(cmd, prms);

                string retToken = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

                if (!string.IsNullOrEmpty(retToken))
                {
                    ret = 1;
                    t.TokenUID = retToken;
                    t.IsValid = true;
                    t.StatusID = 0; // success
                }
            }
            catch (Exception ex)
            {
                ret = 0;
            }

            return ret;
        }

        public static int UpdateCreditCardToken(Token token)
        {
            int ret = 0;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateToken";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@TokenUID", token.TokenUID);
                prms.Add("@CardNumber", token.CardNumber);
                prms.Add("@CardExpDate", token.CardExpDate);
                DataLayer.AppendParamters(cmd, prms);

                ret = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception exc)
            {
                ret = 0;
            }

            return ret;
        }

        public static Token SelectToken(string str_token)
        {
            Token t = null;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectToken";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@TokenUID", str_token);
                DataLayer.AppendParamters(cmd, prms);

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

                if (dt != null && dt.Rows.Count == 1)
                {
                    t = DataToken.FillToken(dt.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                t = null;
            }

            return t;
        }

        public static Token FillToken(DataRow dr)
        {
            Token obj = new Token();

            obj.TokenID = Convert.ToInt32(dr["TokenID"]);
            obj.TokenUID = dr["TokenUID"].ToString().Trim();
            obj.MerchantID = Convert.ToInt32(dr["MerchantID"]);

            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);

            obj.Amount = CommonUtility.Util.if_dec(dr["Amount"], 0);
            obj.CardNumber = dr["CardNumber"].ToString().Trim();
            obj.CardNumberMask = dr["CardNumberMask"].ToString().Trim();
            obj.CardExpDate = dr["CardExpDate"].ToString().Trim();
            obj.CustomerID = dr["CustomerID"].ToString().Trim();
            obj.AccountNumber = dr["AccountNumber"].ToString().Trim();
            obj.AccountNumberMask = dr["AccountNumberMask"].ToString().Trim();
            obj.RoutingNumber = dr["RoutingNumber"].ToString().Trim();
            obj.MerchantKey = dr["MerchantKey"].ToString().Trim();
            //obj.IsFromMemory = false;

            return obj;
        }

    }
}
