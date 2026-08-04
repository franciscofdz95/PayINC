using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AccountUpdater.Logging;
using Meritus.AccountUpdater;

namespace Meritus.AccountUpdater
{
    public class CardAccountRepository : ICardAccountRepository
    {
        private ILog _Log = new Log();

        public CardAccountRepository()
        {
            
        }

        public CardAccountRepository(ILog log)
            : this()
        {
            this._Log = log;
        }

        public List<CardAccount> GetAccountUpdateHistory(int merchantId, long cardTokenId)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", merchantId);
            prms.Add("@CardTokenID", cardTokenId);

            return this.GetAccountUpdateHistory(prms);
        }

        public List<CardAccount> GetAccountUpdateHistory(int merchantId, string cardNumber)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", merchantId);
            prms.Add("@CardNumber", cardNumber);

            return this.GetAccountUpdateHistory(prms);
        }

        public CardAccount GetUpdateCardAccount(string cardNumber)
        {
            CardAccount ca = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_GetUpdatedCardAccount";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CardNumber", cardNumber);

            DataTable dt = DBConn.Connection.GetDataTable(cmd, DBConn.Connection.ConnectStringTransDB());

            if (dt != null && dt.Rows.Count > 0)
            {
                ca = this.FillCardAccount(dt.Rows[0]);
            }

            return ca;
        }

        private List<CardAccount> GetAccountUpdateHistory(Hashtable prms)
        {
            List<CardAccount> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_SelectCardHistory";
            cmd.CommandType = CommandType.StoredProcedure;

            DBConn.Connection.AppendParamters(cmd, prms);

            DataTable dt = DBConn.Connection.GetDataTable(cmd, DBConn.Connection.ConnectStringTransDB());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<CardAccount>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(this.FillCardAccount(dr));
                }
            }

            return li;
        }



        internal CardAccount FillCardAccount(DataRow dr)
        {
            // keep this public, to be called from other classes within "Infrastructure project" as well. namely GetOpenBatch()

            /*
             * must be compatible with the following SP's:
             * 
             * sp_AU_SelectOpenBatch
             * sp_AU_SelectCardHistory
             * 
             * */

            CardAccount item = new CardAccount();

            long templong = 0;

            if (dr.Table.Columns.Contains("AUBatchRecordID"))
            {
                long.TryParse(dr["AUBatchRecordID"].ToString(), out templong);
                item.BatchRecordID = templong;
                item.SourceID = templong;
            }

            if (dr.Table.Columns.Contains("CardTypeID"))
            {
                switch (Convert.ToInt32(dr["CardTypeID"]))
                {
                    case 305:  // MC
                        item.Card = Records.CardType.MasterCard;
                        break;

                    case 306:  // visa
                        item.Card = Records.CardType.Visa;
                        break;

                    case 302:  // discover
                        item.Card = Records.CardType.Discover;
                        break;
                }
            }

            if (dr.Table.Columns.Contains("CardNumber"))
            {
                item.CardNumber = dr["CardNumber"].ToString();
            }

            if (dr.Table.Columns.Contains("CardExp"))
            {
                item.CardExp = dr["CardExp"].ToString();
            }

            if (dr.Table.Columns.Contains("UpdatedCardNumber"))
            {
                item.UpdatedCardNumber = dr["UpdatedCardNumber"].ToString();
            }

            if (dr.Table.Columns.Contains("UpdatedCardExp"))
            {
                item.UpdatedCardExp = dr["UpdatedCardExp"].ToString();
            }

            if (dr.Table.Columns.Contains("PlatformResponseID"))
            {
                item.ResponseCode = dr["PlatformResponseID"].ToString();
            }

            if (dr.Table.Columns.Contains("ResponseDate"))
            {
                DateTime dt;
                DateTime.TryParse(dr["ResponseDate"].ToString(), out dt);
                item.ResponseDate = dt;
            }

            if (dr.Table.Columns.Contains("CardTokenID"))
            {
                item.CardTokenID = Convert.ToInt64(dr["CardTokenID"]);
            }

            if (dr.Table.Columns.Contains("AUBatchID"))
            {
                item.BatchID = Convert.ToInt32(dr["AUBatchID"]);
            }

            if (dr.Table.Columns.Contains("BusinessDBAName"))
            {
                item.MerchantName = dr["BusinessDBAName"].ToString();
            }

            if (dr.Table.Columns.Contains("SettlePlatformMID"))
            {
                item.MerchantNumber = dr["SettlePlatformMID"].ToString();
            }

            if (dr.Table.Columns.Contains("DiscoverMID"))
            {
                item.DiscoverSE = dr["DiscoverMID"].ToString();
            }

            //Ani: START: PXP-2932
            if (dr.Table.Columns.Contains("ResponseCode"))
            {
                item.ResponseStatus = dr["ResponseCode"].ToString();
            }

            if (dr.Table.Columns.Contains("UpdateType"))
            {
                item.UpdateType = dr["UpdateType"].ToString();
            }
            //Ani: END: PXP-2932
            return item;
        }
    }
}
