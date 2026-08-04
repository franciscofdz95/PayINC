using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects.SecurePay;

namespace PaymentXP.BusinessObjects
{
    public class ProcessorSecurePay : Processor, iProcessor
    {
        CreditCardTransaction m_creditCardTransaction = null;

        public ProcessorSecurePay(CreditCardTransaction transaction)
            : base(transaction)
        {
            this.m_creditCardTransaction = transaction;
        }

        #region iProcessor Members

        public ResponseCC AuthOnly()
        {
            ResponseCC response = SecurePayServerObject.ExecuteTransaction(this.m_creditCardTransaction);

            return response;
        }

        public ResponseCC AuthTicket()
        {
            this.m_creditCardTransaction.TransTypeID = TransTypeID.CCAuthorize;

            ResponseCC response = SecurePayServerObject.ExecuteTransaction(this.m_creditCardTransaction);

            this.m_creditCardTransaction.TransTypeID = TransTypeID.CCCharge;

            return response;
        }

        public ResponseCC Void()
        {
            //
            // 11/03/2010: only support authorization/settle/void/credit
            //

            // do a dummy settle here. trans to settle is included in the settlement file (tap trans).            
            // trans will fall off after 5-7 days     
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Credit(int type)
        {
            //
            // 11/03/2010: only support authorization/settle/void/credit
            //

            // do a dummy credit here. trans to credit is included in the settlement file.
            ResponseCC response = new ResponseCC();

            if (type == 1)
            {
                response = SecurePayServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            }
            else
            {
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
            }

            return response;

            //return SecurePayServerObject.ExecuteTransaction(this.m_creditCardTransaction); 
        }

        public ResponseCC Credit()
        {
            return this.Credit(0);
        }

        public ResponseCC Settle(int type)
        {
            //
            // 11/03/2010: only support authorization/settle/void/credit
            //

            // do a dummy settle here. trans to settle is included in the settlement file.
            ResponseCC response = new ResponseCC();

            if (type == 1)
            {
                // this is the actual batch settlement
                response = SecurePayServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            }
            else
            {
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
            }

            return response;

            //return SecurePayServerObject.ExecuteTransaction(this.m_creditCardTransaction); 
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

        #region iProcessor Members

        ResponseCC iProcessor.Order()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.AuthOnly()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.AuthTicket()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.AuthOrder()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Void()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Credit()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Settle()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Rebill()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.BlindCredit()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.GatewayCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.TimeOutReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.AuthReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Debit_AuthOnly()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Debit_AuthTicket()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Debit_Void()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Debit_Settle()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Debit_Return()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        bool iProcessor.IsSettleCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.VoidCreditCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.GetInfo()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        ResponseCC iProcessor.Finalize()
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
