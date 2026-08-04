using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects.Denarii;

namespace PaymentXP.BusinessObjects
{
    public class ProcessorDenarii : Processor, iProcessor
    {
        CreditCardTransaction m_creditCardTransaction = null;

        public ProcessorDenarii(CreditCardTransaction transaction)
            : base(transaction)
        {            
            this.m_creditCardTransaction = transaction;
        }

        #region iProcessor Members

        public ResponseCC AuthOnly()
        {
            return DenariServerObject.ExecuteTransaction(Transaction);
        }

        public ResponseCC AuthTicket()
        {
            this.m_creditCardTransaction.TransTypeID = TransTypeID.CCAuthorize;

            ResponseCC response = DenariServerObject.ExecuteTransaction(this.m_creditCardTransaction);

            this.m_creditCardTransaction.TransTypeID = TransTypeID.CCCharge;

            return response;            
        }

        public ResponseCC Void()
        {
            //
            // 08/28/2011: only support authorization/settle/void/credit
            //

            // do a dummy void here. trans will fall off in XX days.
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = "APPROVED";

            return response;            
        }

        public ResponseCC Credit(int type)
        {
            //
            // 08/28/2011: only support authorization/settle/void/credit
            //

            // do a dummy credit here. trans to credit is included in the settlement file.
            ResponseCC response = new ResponseCC();

            if (type == 1)
            {
                response = DenariServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            }
            else
            {
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
            }

            return response;
        }

        public ResponseCC Credit()
        {
            return this.Credit(0);
        }

        public ResponseCC Settle(int type)
        {
            //
            // 08/27/2011: only support authorization/settle/void/credit
            //

            // do a dummy settle here. trans to settle is included in the settlement file.
            ResponseCC response = new ResponseCC();

            if (type == 1)
            {
                // this is the actual batch settlement
                response = DenariServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            }
            else
            {
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
            }

            return response;
        }

        public ResponseCC Settle()
        {
            return this.Settle(0);
        }

        public ResponseCC Rebill()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC BlindCredit()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC GatewayCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC TimeOutReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC AuthReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_AuthOnly()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_AuthTicket()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Void()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Settle()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Return()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public bool IsSettleCheck()
        {
            if (string.IsNullOrEmpty(m_creditCardTransaction.SettleDate))
                return false;
            else
                return true;
        }

        public ResponseCC VoidCreditCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Order()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC AuthOrder()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion

        #region iProcessor Members


        public ResponseCC GetInfo()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Finalize()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion
    }
}
