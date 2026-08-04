using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects.NMI;
using System.Net;

namespace PaymentXP.BusinessObjects
{
    public class ProcessorNMI : Processor, iProcessor
    {
        CreditCardTransaction m_creditCardTransaction = null;

        public ProcessorNMI(CreditCardTransaction transaction)
            : base(transaction)
        {
            this.m_creditCardTransaction = transaction;
        }

        public ProcessorNMI(CreditCardTransaction transaction, bool dummyAction)
            : base(transaction, dummyAction)
        {
            this.m_creditCardTransaction = transaction;
            this.DummyAction = dummyAction;
        }

        #region iProcessor Members

        public ResponseCC AuthOnly()
        {
            return NMIServerObject.ExecuteTransaction(this.m_creditCardTransaction);
        }

        public ResponseCC AuthTicket()
        {
            return NMIServerObject.ExecuteTransaction(this.m_creditCardTransaction);
        }

        public ResponseCC Void()
        {

            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            return response;

        }

        public bool IsSettleCheck()
        {
            return NMIServerObject.CheckTransaction(this.m_creditCardTransaction) == Constant.NMI_RESULT_CONDITION_COMPLETE;
        }

        public ResponseCC VoidCreditCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Credit()
        {
            ResponseCC response = new ResponseCC();

            if (!this.DummyAction)
            {
                response = NMIServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            }
            else
            {
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseCode = "00";
            }

            return response;
        }

        public ResponseCC Settle()
        {
            if (!this.DummyAction)
                return NMIServerObject.ExecuteTransaction(this.m_creditCardTransaction);

            //do a dummy settle here
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            return response;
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


        public ResponseCC Credit_Auth(TransTypeID transTypeID)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Fady Massoud
        /// PXP-11104 VPR 10/30/2019 
        /// </summary>
        /// <returns></returns>
        public ResponseCC Credit_Reversal()
        {
            return new ResponseCC() { StatusID = Constants.RESULT_SYSTEM_ERROR, ResponseMessage = "CREDIT REVERSAL NOT ALLOWED ON THIS TRANSACTION", ResponseCode = "519" };
        }
    }
}
