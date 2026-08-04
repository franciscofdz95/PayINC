using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects.Tsys;

namespace PaymentXP.BusinessObjects
{
    public class ProcessorTsys : Processor, iProcessor
    {
        CreditCardTransaction m_creditCardTransaction = null;
        MerchantApp m_merchantapp = null;
        private string filePath = Util.GetConfigFilePath("TsysConfig");

        public ProcessorTsys(CreditCardTransaction transaction)
            : base(transaction)
        {
            this.m_creditCardTransaction = transaction;
        }

        public ProcessorTsys(CreditCardTransaction transaction, MerchantApp mapp)
            : base(transaction)
        {
            this.m_creditCardTransaction = transaction;
            this.m_merchantapp = mapp;
        }

        #region iProcessor Members

        public ResponseCC AuthOnly()
        {
            ResponseCC response = TsysServerObject.ExecuteTransactionV1(this.m_creditCardTransaction);
            return response;
        }

        public ResponseCC AuthTicket()
        {
            ResponseCC response = TsysServerObject.ExecuteTransactionV1(this.m_creditCardTransaction);
            return response;
        }

        public ResponseCC Void()
        {
            //this.m_creditCardTransaction.TransID = this.m_creditCardTransaction.OriginalTransID;
            ResponseCC response;

            try
            {

                //switch (m_creditCardTransaction.TransTypeID)
                //{ 
                //    case TransTypeID.CCAuthorize:
                //    case TransTypeID.CCCharge:
                //        response = TsysServerObject.ExecuteTransaction(this.m_creditCardTransaction);
                //        break;

                //}
                response = TsysServerObject.ExecuteTransactionV1(this.m_creditCardTransaction);

            }
            catch { }

            //return sucess regardless if call above fails
            response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";
            return response;


            //if (this.m_creditCardTransaction.TransID == 0)
            //    this.m_creditCardTransaction.TransTypeID = TransTypeID.CCAuthorizePartial;

            //ResponseCC response = TsysServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            //return response;


            //return response;  
        }

        public ResponseCC Credit()
        {
            // do a dummy credit here. 
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            return response;
        }

        public ResponseCC Settle()
        {
            // do a dummy settle here. trans to settle is included in the settlement file.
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
            // do a dummy credit here. trans to credit is included in the settlement file (tap trans).            
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";
            return response;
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
            ResponseCC response = TsysServerObject.ExecuteTransactionV1(this.m_creditCardTransaction);
            return response;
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
            throw new Exception("The method or operation is not implemented.");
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
            //As PXP-14219 PXP Void Credit Button need to Void Credit Transaction          
            return Void();
           // return new ResponseCC() { StatusID = Constants.RESULT_SYSTEM_ERROR, ResponseMessage = "CREDIT REVERSAL NOT ALLOWED ON THIS TRANSACTION", ResponseCode = "519" };
        }
    }
}
