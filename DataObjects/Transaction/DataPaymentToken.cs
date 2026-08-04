using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using CommonUtility;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects.Collection;

namespace PaymentXP.DataObjects
{
    public class DataPaymentToken : IPaymentToken
    {
        private static CacheDictionary<long, IPaymentToken> _PaymentTokens;

        private long _PaymentTokenID = 0;
        private int _BinListID = 0;
        private int _CardType = 0;
        private DateTime _DateCreated = DateTime.MinValue;
        private string _CardNumber = "";

        public long PaymentTokenID
        {
            get
            {
                return this._PaymentTokenID;
            }
        }

        public int BinListID
        {
            get
            {
                return this._BinListID;
            }
        }

        public string CardNumber
        {
            get
            {
                return this._CardNumber;
            }
        }

        public string CardNumberMask
        {
            get
            {
                return CommonUtility.Util.GetMaskedCreditCard(this._CardNumber);
            }
        }

        public CardType CardType
        {
            get
            {
                return (CardType)this._CardType;
            }
        }

        public DateTime DateCreated
        {
            get
            {
                return this._DateCreated;
            }
            
        }
 
        internal DataPaymentToken()
        {

        }

        internal DataPaymentToken(long paymentTokenID)
        {
            //load the payment token
            SqlCommand cmd = new SqlCommand("sp_SelectPaymentToken");

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PaymentTokenID", paymentTokenID);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (rdr.Read())
                {
                    this._PaymentTokenID = paymentTokenID;
                    this._CardNumber = rdr["CardNumber"].ToString();

                    DateTime.TryParse(rdr["DateCreated"].ToString(), out this._DateCreated);
                    int.TryParse(rdr["BinListID"].ToString(), out this._BinListID);
                    int.TryParse(rdr["CardTypeID"].ToString(), out this._CardType);
                }

                rdr.Close();
            }
        }

        public bool IsAccessible(int merchantID)
        {
            if (this._PaymentTokenID == 0)
                return false;

            bool isAccessible = false;

            SqlCommand cmd = new SqlCommand("sp_SelectMerchantPaymentToken");

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PaymentTokenID", this._PaymentTokenID);
            cmd.Parameters.AddWithValue("@MerchantID", merchantID);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                isAccessible = rdr.HasRows;

                rdr.Close();
            }

            return isAccessible;
        }

        public static CacheDictionary<long, IPaymentToken> PaymentTokens
        {
            get
            {
                if (DataPaymentToken._PaymentTokens == null)
                {
                    DataPaymentToken._PaymentTokens = new CacheDictionary<long, IPaymentToken>(86400, paymentTokenID => new DataPaymentToken(paymentTokenID));
                }

                return DataPaymentToken._PaymentTokens;
            }
        }

    }
}
