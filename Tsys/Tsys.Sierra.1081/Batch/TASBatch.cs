using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Merchants;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Batch
{
    public class TASBatch : ITASBatch
    {
        protected int _BatchID = 0;
        private bool _IsLevel3 = false;
        protected ITASMerchant _Merchant = new TASMerchant();
        protected List<ITASTransaction> _Transactions = new List<ITASTransaction>();

        private ILogging _Logger = new TASLogging();
        private int _BatchNumber;

        public TASBatch()
        {

        }

        public TASBatch(ILogging log)
        {
            this._Logger = log;
        }

        public int BatchID
        {
            get
            {
                return this._BatchID;
            }
            set
            {
                this._BatchID = value;
            }
        }

        public bool IsLevel3
        {
            get
            {
                return this._IsLevel3;
            }
            set
            {
                this._IsLevel3 = value;
            }
        }

        public ITASMerchant Merchant
        {
            get
            {
                return this._Merchant;
            }
            set
            {
                this._Merchant = value;
            }
        }

        public IEnumerable<ITASTransaction> Transactions
        {
            get
            {
                return this._Transactions;
            }
        }

        public void AddTransaction(ITASTransaction trans)
        {
            //add any business logic you need to here.
            //like for example, you may want to check for dup trans or
            //keep a running count of transactions added and the total 
            //amounts and all that good stuff or even do logging
            if (trans != null)
            {
                this._Transactions.Add(trans);

                if (trans.L2L3Qualified)
                {
                    this._IsLevel3 = true;
                }

                this._Logger.InfoFormat("Transaction [ID={0}] added to Batch [ID={1}].", trans.TransID, this.BatchID);
            }
        }

        public int BatchNumber
        {
            get
            {
                return _BatchNumber;
            }
            set
            {
                _BatchNumber = value;
            }
        }

    }
}
