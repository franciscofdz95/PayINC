using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Records;

namespace Tsys.Sierra1081.Transactions
{
    public class TASTransactionRepository : TASRepository, ITASTransactionRepository
    {
        private static ILogging _TASBatchTransLog = new TASLogging();

         public TASTransactionRepository(string connStr)
            : base(connStr)
        {

        }

         public TASTransactionRepository(string connStr, ILogging log)
            : base(connStr, log)
        {
            _TASBatchTransLog = log;
        }

         public IEnumerable<ITASTransaction> RetrieveBatchTransactions(int batchId)
        {
            Dictionary<long, ITASTransaction> _Transactions = new Dictionary<long, ITASTransaction>();
            IEnumerable<ITASTransaction> transactionsList = new List<TASTransaction>();
            ITASTransaction trans = new TASTransaction();

            try
            {
                _TASBatchTransLog.InfoFormat("Loading all transactions for the batch [{0}].",batchId);

                //load merchant data from transdb
                using (SqlCommand cmd = new SqlCommand())            
                {
                    cmd.CommandText = "sp_Tsys_GetBatchTransactions";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BatchID", batchId);
                    cmd.Connection = this._DbConnection;

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.HasRows)
                        {
                            _Transactions = new Dictionary<long, ITASTransaction>();
                            transactionsList = new List<TASTransaction>();
                            
                            while (rdr.Read())
                            {
                                trans = new TASTransaction(_TASBatchTransLog);

                                trans.AuthorizedAmt = decimal.Parse(rdr["TransAmount"].ToString());
                                trans.AuthCode = rdr["AuthCode"].ToString();
                                
                                if(rdr["ResponseAVSCode"].ToString().Length > 0)
                                    trans.AVSResultCode = char.Parse(rdr["ResponseAVSCode"].ToString());

                                trans.BatchID = int.Parse(rdr["BatchID"].ToString());
                                trans.CardType = (CardType)int.Parse(rdr["CardTypeID"].ToString());
                                trans.CardNumber = rdr["CardNumber"].ToString();
                                trans.TransType = GetTransType(rdr["TransTypeID"].ToString());
                                trans.TransID = long.Parse(rdr["TransID"].ToString());
                                
                                    trans.L2L3Qualified = bool.Parse(rdr["L2L3Qualified"].ToString());
                                
                                
                                if (trans.L2L3Qualified)
                                {
                                    _TASBatchTransLog.Info("This Transaction is L2/L3 Qualified");
                                    //transaction qualifies for L2/L3 and so populate
                                    //L2/L3 data 

                                    //populate L2 data first
                                    trans.ReferenceNumber = rdr["ReferenceNumber"].ToString();
                                    trans.TaxAmount = (ulong)(decimal.Parse(rdr["TaxAmount"].ToString()));
                                    
                                    //populate L3 data
                                    trans.DestinationCountryCode = rdr["ShipToCountryCode"].ToString();
                                    trans.DestinationZipCode = rdr["ShipToPostalCode"].ToString();
                                    trans.ShipFromZipCode = rdr["ShipFromPostalCode"].ToString();
                                    trans.FrieghtAmount = decimal.Parse(rdr["FreightAmount"].ToString());
                                    trans.DiscountAmount = decimal.Parse(rdr["DiscountAmount"].ToString());
                                    trans.DutyAmount = decimal.Parse(rdr["DutyAmount"].ToString());
                                    //zero out alternate tax id and amount so that we can qualify for L3
                                    trans.AlternateTaxID = "000000000000000";
                                    trans.AlternateTaxAmt = 0; //There is no alternate tax on PXP.
                                    trans.LocalTaxFlag = (LocalTaxIncludedFlag)(int.Parse(rdr["TaxFlag"].ToString()));
                                    trans.LocalTaxAmount = decimal.Parse(rdr["TaxAmount"].ToString()); //TaxAmount and LocalTaxAmount on PXP are same
                                }

                                trans.MerchantData = rdr["MerchantData"].ToString();
                                trans.ReferenceNumber = rdr["ReferenceNumber"].ToString();
                                trans.CardProductCode = rdr["ResponseCAVVMsg"].ToString();
                                trans.ResponseCode = rdr["ResponseCode"].ToString();
                                trans.ResponseDate = DateTime.Parse(rdr["TransDate"].ToString());

                                if (rdr["AuthCharID"].ToString().Length > 0)
                                    trans.ReturnedACI = char.Parse(rdr["AuthCharID"].ToString());
                                
                                trans.SettlementAmt = decimal.Parse(rdr["TransAmount"].ToString());
                                trans.TransID = long.Parse(rdr["TransID"].ToString());
                                trans.TransactionIdentifier = rdr["Table14Response"].ToString();
                                
                                trans.ValidationCode = rdr["ValidationCode"].ToString();
                                trans.RecurID = long.Parse(rdr["RecurringPaymentID"].ToString());
                                trans.EntryMode = int.Parse(rdr["EntryMode"].ToString());

                                trans.OriginalTransID = long.Parse(rdr["OrigTransID"].ToString());
                                trans.TransTypeID = (TransTypeID)int.Parse(rdr["TransTypeID"].ToString());

                                trans.SettleTransID = long.Parse(rdr["TransID"].ToString());

                                _Transactions.Add(trans.TransID, trans);

                            }
                            

                            //read L3 line items result set
                            rdr.NextResult();

                            while (rdr.Read())
                            {
                                long transId = long.Parse(rdr["TransID"].ToString());

                                if (_Transactions.TryGetValue(transId, out trans))
                                {
                                    if (trans.L2L3Qualified)
                                    {
                                        //the transaction qualifies for l2/l3 so now we have to add the line items
                                        if (trans.CardType == CardType.CT_306_VISA_04_16)
                                        {
                                            Level3LineItem lineItem = new Level3VisaLineItem()
                                            {
                                                //hard code commodiy code to "1234" for now
                                                ItemCommodityCode = "1234",
                                                ItemDescription = rdr["Description"].ToString(),
                                                DiscountPerLineItem = 0,
                                                LineItemTotal = decimal.Parse(rdr["TotalAmount"].ToString()),
                                                ProductCode = rdr["ProductCode"].ToString(),
                                                Quantity = decimal.Parse(rdr["Quantity"].ToString()),
                                                VATTaxAmt = decimal.Parse(rdr["TaxAmount"].ToString()),
                                                VATTaxRate = decimal.Parse(rdr["TaxRate"].ToString()),
                                                UnitCost = decimal.Parse(rdr["UnitCost"].ToString()),
                                                //hard code to use EACH as unit of measure for now
                                                UnitOfMeasure = "EAC"
                                            };

                                            trans.AddL3LineItem(lineItem);
                                        }
                                        else if (trans.CardType == CardType.CT_305_MasterCard_36_16 || trans.CardType == CardType.CT_305_MasterCard_05_16 || trans.CardType == CardType.CT_315_MasterCard_07_16)
                                        {
                                            Level3LineItem lineItem = new Level3MasterCardLineItem()
                                            {
                                                //hard code commodiy code to "1234" for now until we figure out what the 
                                                //valid values are for this field
                                                ItemDescription = rdr["Description"].ToString(),
                                                DiscountAmount = 0,
                                                DiscountIndicator = "",
                                                NetGrossIndicator = "",
                                                ProductCode = rdr["ProductCode"].ToString(),
                                                ItemQuantity = long.Parse(rdr["Quantity"].ToString()),
                                                TaxTypeApplied = " ",
                                                TaxAmount = decimal.Parse(rdr["TaxAmount"].ToString()),
                                                ExtendedItemAmount = decimal.Parse(rdr["UnitCost"].ToString()),
                                                //hard code to use EACH as unit of measure for now
                                                ItemUnitOfMeasure = "EAC",
                                                DebitCreditIndicator = "C",
                                                TaxRateApplied = decimal.Parse(rdr["TaxRate"].ToString())
                                                

                                            };

                                            trans.AddL3LineItem(lineItem);
                                        }
                                        else
                                        {
                                            //we can't process l2/l3 for cards that are not visa, MC, MC-Diners
                                            _TASBatchTransLog.InfoFormat("Transaction [ID={0}] does not qualify for Level 3: Card Type [{1}] does not qualify", transId, trans.CardType.ToString());
                                        }
                                    }
                                    else
                                    {
                                        //the merchant added l2/l3 data to a consumer card. since the trans
                                        //does not qualify for l2/l3, we're not going to add the line items
                                        _TASBatchTransLog.InfoFormat("Transaction [ID={0}] does not qualify for Level 3: Card Account must be a Purchase or Corporate card Or The transaction should have line items.", transId);
                                    }
                                }
                                else
                                {
                                    //we got data issues if we fall into this block. it means we don't have a transaction
                                    //that under the Tsys platform that is ready for settlement but yet we do for
                                    //the transaction's L3 line items
                                    _TASBatchTransLog.ErrorFormat("Transaction [ID={0}] has Level 3 line items but does not exist in the Batch Collection.", transId);
                                }
                            }


                        }
                    }
                }
                 
                _TASBatchTransLog.Info("Batch transactions are loaded!");
                
            }
            catch (FormatException ex)
            {
                //this means we had an error parsing data from the query result
                _TASBatchTransLog.ErrorFormat("FormatException has occurred while retrieving the transactions for a batch [ID {1}]: {0}", ex.Message, batchId);
                _TASBatchTransLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TASException(string.Format("Data formatting error after retrieving transactions from DB for the batch [ID {0}]", batchId), 188005);
            }
            catch (SqlException ex)
            {
                //this means we had a sql error when retrieving the result set
                _TASBatchTransLog.ErrorFormat("SqlException has occurred while retrieving the transactions for a batch [ID {1}]: {0}", ex.Message, batchId);
                _TASBatchTransLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TASException(string.Format("Sql Error while retrieving transactions for the batch [ID {0}]", batchId), 188004);
            }

            if (_Transactions != null)
            {
                transactionsList = _Transactions.Values;
            }

            return transactionsList;
        
        }
        
         public TASTransaction GetTransaction(long transId, bool IsRefundcall)
         {
             TASTransaction trans = null;

             try
             {
                 _TASBatchTransLog.InfoFormat("Loading the transaction [{0}].", transId);

                 //load merchant data from transdb
                 using (SqlCommand cmd = new SqlCommand())
                 {
                     cmd.CommandText = "sp_Tsys_GetTransaction";
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@TransID", transId);
                     cmd.Connection = this._DbConnection;

                     using (SqlDataReader rdr = cmd.ExecuteReader())
                     {
                         if (rdr.HasRows)
                         {

                             if (rdr.Read())
                             {
                                 trans = new TASTransaction(_TASBatchTransLog);

                                 trans.AuthorizedAmt = decimal.Parse(rdr["TransAmount"].ToString());
                                 trans.AuthCode = rdr["AuthCode"].ToString();

                                 if (rdr["ResponseAVSCode"].ToString().Length > 0)
                                     trans.AVSResultCode = char.Parse(rdr["ResponseAVSCode"].ToString());

                                 trans.CardType = (CardType)int.Parse(rdr["CardTypeID"].ToString());
                                 trans.CardNumber = rdr["CardNumber"].ToString();
                                 trans.TransType = GetTransType(rdr["TransTypeID"].ToString());

                                 if (!IsRefundcall)
                                 {
                                     trans.L2L3Qualified = bool.Parse(rdr["L2L3Qualified"].ToString());
                                 }
                                 

                                 if (trans.L2L3Qualified)
                                 {
                                     //transaction qualifies for L2/L3 and so populate
                                     //L2/L3 data 

                                     //populate L2 data first
                                     trans.ReferenceNumber = rdr["ReferenceNumber"].ToString();
                                     trans.TaxAmount = (ulong)(decimal.Parse(rdr["TaxAmount"].ToString()));

                                     //populate L3 data
                                     trans.DestinationCountryCode = rdr["ShipToCountryCode"].ToString();
                                     trans.DestinationZipCode = rdr["ShipToPostalCode"].ToString();
                                     trans.ShipFromZipCode = rdr["ShipFromPostalCode"].ToString();
                                     trans.FrieghtAmount = decimal.Parse(rdr["FreightAmount"].ToString());
                                     trans.DiscountAmount = decimal.Parse(rdr["DiscountAmount"].ToString());
                                     trans.DutyAmount = decimal.Parse(rdr["DutyAmount"].ToString());
                                     trans.TaxRate = 0; // There is no TaxRate on PXP on transaction.
                                     trans.AlternateTaxAmt = 0; // There is no Alternate Tax on PXP transaction.
                                     trans.AlternateTaxID = "000000000000000"; //zero out alternate tax id and amount so that we can qualify for L3
                                     trans.LocalTaxFlag = (LocalTaxIncludedFlag)(int.Parse(rdr["TaxFlag"].ToString()));
                                     trans.LocalTaxAmount = decimal.Parse(rdr["TaxAmount"].ToString());
                                 }

                                 trans.MerchantData = rdr["MerchantData"].ToString();
                                 trans.ReferenceNumber = rdr["ReferenceNumber"].ToString();
                                 trans.CardProductCode = rdr["ResponseCAVVMsg"].ToString();
                                 trans.ResponseCode = rdr["ResponseCode"].ToString();
                                 trans.ResponseDate = DateTime.Parse(rdr["TransDate"].ToString());

                                 if (rdr["AuthCharID"].ToString().Length > 0)
                                     trans.ReturnedACI = char.Parse(rdr["AuthCharID"].ToString());

                                 trans.SettlementAmt = decimal.Parse(rdr["TransAmount"].ToString());
                                 trans.TransID = long.Parse(rdr["TransID"].ToString());
                                 trans.TransactionIdentifier = rdr["Table14Response"].ToString();
                                 trans.TransTypeID = (TransTypeID)int.Parse(rdr["TransTypeID"].ToString());
                                 trans.ValidationCode = rdr["ValidationCode"].ToString();
                                 trans.RecurID = long.Parse(rdr["RecurringPaymentID"].ToString());
                                 trans.EntryMode = int.Parse(rdr["EntryMode"].ToString());
                                 trans.OriginalTransID = long.Parse(rdr["OrigTransID"].ToString());
                             }


                             //read L3 line items result set
                             rdr.NextResult();

                             if (rdr.Read())
                             {
                                 if (trans.L2L3Qualified)
                                 {
                                     //the transaction qualifies for l2/l3 so now we have to add the line items
                                     if (trans.CardType == CardType.CT_306_VISA_04_16)
                                     {
                                         Level3LineItem lineItem = new Level3VisaLineItem()
                                         {
                                             ItemCommodityCode = "1234", //TODO:hard code commodiy code to "1234" for now
                                             ItemDescription = rdr["Description"].ToString(),
                                             DiscountPerLineItem = 0,
                                             LineItemTotal = decimal.Parse(rdr["TotalAmount"].ToString()),
                                             ProductCode = rdr["ProductCode"].ToString(),
                                             Quantity = decimal.Parse(rdr["Quantity"].ToString()),
                                             VATTaxAmt = decimal.Parse(rdr["TaxAmount"].ToString()),
                                             VATTaxRate = decimal.Parse(rdr["TaxRate"].ToString()),
                                             UnitCost = decimal.Parse(rdr["UnitCost"].ToString()),
                                             UnitOfMeasure = "EAC" //hard code to use EACH as unit of measure for now
                                         };

                                         trans.AddL3LineItem(lineItem);
                                     }
                                     else if (trans.CardType == CardType.CT_305_MasterCard_36_16 || trans.CardType == CardType.CT_305_MasterCard_05_16 || trans.CardType == CardType.CT_315_MasterCard_07_16)
                                     {
                                         Level3LineItem lineItem = new Level3MasterCardLineItem()
                                         {
                                             ItemDescription = rdr["Description"].ToString(),
                                             DiscountAmount = 0,
                                             DiscountIndicator = "",
                                             NetGrossIndicator = "",
                                             ProductCode = rdr["ProductCode"].ToString(),
                                             ItemQuantity = long.Parse(rdr["Quantity"].ToString()),
                                             TaxTypeApplied = " ",
                                             TaxAmount = decimal.Parse(rdr["TaxAmount"].ToString()),
                                             ExtendedItemAmount = decimal.Parse(rdr["UnitCost"].ToString()),
                                             ItemUnitOfMeasure = "EAC",  //hard code to use EACH as unit of measure for now
                                             DebitCreditIndicator = "C"

                                         };

                                         trans.AddL3LineItem(lineItem);
                                     }
                                     else
                                     {
                                         //we can't process l2/l3 for cards that are not visa, MC, MC-Diners
                                         _TASBatchTransLog.InfoFormat("Transaction [ID={0}] does not qualify for Level 3: Card Type [{1}] does not qualify", transId, trans.CardType.ToString());
                                     }
                                 }
                                 else
                                 {
                                     //the merchant added l2/l3 data to a consumer card. since the trans
                                     //does not qualify for l2/l3, we're not going to add the line items
                                     _TASBatchTransLog.InfoFormat("Transaction [ID={0}] does not qualify for Level 3: Card Account must be must be a Purchase or Corporate card.", transId);
                                 }
                             }
                             else
                             {
                                 //we got data issues if we fall into this block. it means we don't have a transaction
                                 //that under the Tsys platform that is ready for settlement but yet we do for
                                 //the transaction's L3 line items
                                 _TASBatchTransLog.ErrorFormat("Transaction [ID={0}] has Level 3 items but does not exist in the Batch Collection.", transId);
                             }

                         }
                     }
                 }

                 _TASBatchTransLog.Info("Transaction is loaded!");

             }
             catch (FormatException ex)
             {
                 //this means we had an error parsing data from the query result
                 _TASBatchTransLog.ErrorFormat("FormatException has occurred while retrieving the transaction: {0}", ex.Message);
                 _TASBatchTransLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                 throw new TASException(string.Format("Data formatting error after retrieving  original transaction from DB for the trans [ID {0}]", transId), 188007);
             }
             catch (SqlException ex)
             {
                 //this means we had a sql error when retrieving the result set
                 _TASBatchTransLog.ErrorFormat("SqlException has occurred while retrieving the transaction: {0}", ex.Message);
                 _TASBatchTransLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                 throw new TASException(string.Format("Sql error retrieving original transaction from DB for the trans [ID {0}]", transId), 188006);
             }

             return trans;
         }
        
         private static TransactionType GetTransType(string value)
         {
             switch (value)
             {
                 case "310":
                 case "312":
                     return TransactionType.Sale;
                 case "314":
                     return TransactionType.Refund;
                 default:
                     return TransactionType.None;
             }
         }

    }
}
