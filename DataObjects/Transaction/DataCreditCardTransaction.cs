using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

using PaymentXP.BusinessObjects;
using System.Configuration;
using PaymentXP.PCCS.Models;
using CommonUtility;
//using PaymentXP.PCCS.Models;

namespace PaymentXP.DataObjects
{
    public class DataCreditCardTransaction
    {
        private static DataCreditCardTransaction m_Instance;

        public static DataCreditCardTransaction GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataCreditCardTransaction();

            return m_Instance;
        }

        public SqlDataReader GetTransactionPostResponse()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTransactionResponse";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public bool UpdateTransactionPostResponse(long TransID, bool Sent)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionResponseSent";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                cmd.Parameters.Add(new SqlParameter("@Sent", Sent));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool AddTransactionPostResponse(long TransID, int MerchantID, String ResponseString)
        {
            bool perform = false;

            try
            {
                ArrayList prms = new ArrayList();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertTransactionResponseSent";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter();

                prms.Add(new SqlParameter("@TransID", TransID));
                prms.Add(new SqlParameter("@MerchantID", MerchantID));
                prms.Add(new SqlParameter("@ResponseString", ResponseString));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                perform = (rows > 0) ? true : false;
            }
            catch (SqlException exc)
            {
                // at this point, the insertion into FraudXPTransaction failed. 
                perform = false;
            }


            return perform;
        }

        private static Dictionary<string, DeclineCode> m_DeclineCodes;

        public static Dictionary<string, DeclineCode> GetDeclineCodes()
        {
            if (m_DeclineCodes == null || m_DeclineCodes.Count == 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectDeclineCodes";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
                m_DeclineCodes = new Dictionary<string, DeclineCode>();

                while (dr.Read())
                {
                    DeclineCode code = new DeclineCode();
                    code.Code = dr["DeclineCode"].ToString();
                    code.CodeGeneric = dr["DeclineCodeGeneric"].ToString();
                    code.DeclineDescription = dr["DeclineDesc"].ToString();
                    code.DeclineDescriptionGeneric = dr["DeclineDescGeneric"].ToString();

                    if (!m_DeclineCodes.ContainsKey(code.Code))
                    {
                        m_DeclineCodes.Add(code.Code, code);
                    }
                }

                dr.Close();
            }

            return m_DeclineCodes;
        }

        public bool CloseBatch(CreditCardTransaction trans)
        {
            bool perform = false;


            if (trans.Merchant.ID == null)
                return false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Batch_Process";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ManualBatch_MerchantID", trans.Merchant.ID));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                perform = true;
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                trans.TransactionResponse.ResponseMessage = "COULD NOT CLOSE BATCH";

                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool UpdateRecurringStatus(long TransID, bool IsEnabled)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateRecurringStatus";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Recur_ID", TransID));
                cmd.Parameters.Add(new SqlParameter("@IsEnabled", IsEnabled));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool AddTransaction(CreditCardTransaction trans)
        {
            bool perform = false;


            try
            {
                switch (trans.TransactionResponse.StatusID)
                {
                    //case Constants.RESULT_INVALID_TRANSACTION:
                    //case Constants.RESULT_MERCHANT_CC_NOT_ALLOWED:
                    case Constant.RESULT_UNKNOWN:
                    case Constants.RESULT_SYSTEM_ERROR:
                        switch (trans.TransTypeID)
                        {
                            case TransTypeID.CCCommTest:
                                perform = true;  // we do not want to insert comm test into db
                                break;
                            default:
                                ArrayList prms = new ArrayList();
                                SqlCommand cmd = new SqlCommand();
                                cmd.CommandText = "sp_InsertTransaction";
                                cmd.CommandType = CommandType.StoredProcedure;

                                SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                                prm.Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(prm);

                                prm = new SqlParameter("@TransID", -1);
                                prm.Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(prm);

                                prm = new SqlParameter("@IsPrepaidCard", SqlDbType.Bit);
                                prm.Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(prm);

                                trans.PostedDate = DateTime.Now;

                                prms.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                                prms.Add(new SqlParameter("@TransDate", trans.PostedDate));
                                prms.Add(new SqlParameter("@TransTypeID", trans.TransTypeID));
                                prms.Add(new SqlParameter("@OrigTransID", trans.OriginalTransID));
                                prms.Add(new SqlParameter("@TransAmount", trans.Amount));
                                prms.Add(new SqlParameter("@Currency", trans.Currency));
                                prms.Add(new SqlParameter("@CardNumber", trans.CardNumber));
                                prms.Add(new SqlParameter("@CardExpDate", trans.CardExpDateMMYY));
                                prms.Add(new SqlParameter("@CardCVV", trans.CardCVV2));
                                prms.Add(new SqlParameter("@ReferenceNumber", trans.ReferenceNumber));
                                prms.Add(new SqlParameter("@ClerkID", trans.ClerkID));
                                prms.Add(new SqlParameter("@Description", trans.Description));
                                prms.Add(new SqlParameter("@BillingAddress", trans.BillingAddress));
                                prms.Add(new SqlParameter("@BillingZip", trans.BillingZip));
                                prms.Add(new SqlParameter("@BillingCustomerID", trans.CustomerID));
                                prms.Add(new SqlParameter("@BillingName", trans.CustomerName));
                                prms.Add(new SqlParameter("@BillingFirstName", trans.BillingFirstName));
                                prms.Add(new SqlParameter("@BillingLastName", trans.BillingLastName));
                                prms.Add(new SqlParameter("@BillingCity", trans.BillingCity));
                                prms.Add(new SqlParameter("@BillingState", trans.BillingState));
                                prms.Add(new SqlParameter("@BillingCountry", trans.BillingCountry));
                                prms.Add(new SqlParameter("@BillingPhone", trans.BillingPhone));
                                prms.Add(new SqlParameter("@BillingFax", trans.BillingFax));
                                prms.Add(new SqlParameter("@BillingEmail", trans.BillingEmail));
                                prms.Add(new SqlParameter("@ShippingFirstName", trans.ShippingFirstName));
                                prms.Add(new SqlParameter("@ShippingLastName", trans.ShippingLastName));
                                prms.Add(new SqlParameter("@ShippingAddress1", trans.ShippingAddress));
                                prms.Add(new SqlParameter("@ShippingAddress2", trans.ShippingAddress2));
                                prms.Add(new SqlParameter("@ShippingCity", trans.ShippingCity));
                                prms.Add(new SqlParameter("@ShippingState", trans.ShippingState));
                                prms.Add(new SqlParameter("@ShippingZip", trans.ShippingZip));
                                prms.Add(new SqlParameter("@ShippingCountry", trans.ShippingCountry));
                                prms.Add(new SqlParameter("@CardholderIP", trans.CustomerIP));
                                prms.Add(new SqlParameter("@MerchantData", trans.MerchantData));
                                prms.Add(new SqlParameter("@SourceApp", trans.SourceApp));
                                prms.Add(new SqlParameter("@MerchantIP", trans.MerchantIP));
                                prms.Add(new SqlParameter("@CustomInfo1", trans.CustomInfo1));
                                prms.Add(new SqlParameter("@CustomInfo2", trans.CustomInfo2));
                                prms.Add(new SqlParameter("@CustomInfo3", trans.CustomInfo3));
                                prms.Add(new SqlParameter("@UploadID", trans.UploadID));
                                prms.Add(new SqlParameter("@XID", trans.XID));
                                prms.Add(new SqlParameter("@CAVV", trans.CAVV));
                                prms.Add(new SqlParameter("@FreightAmount", trans.FreightAmount));
                                prms.Add(new SqlParameter("@AlternateTaxAmount", trans.AlternateTaxAmount));
                                prms.Add(new SqlParameter("@UserCreated", trans.UserCreated));
                                prms.Add(new SqlParameter("@Signature", trans.Signature));
                                prms.Add(new SqlParameter("@RecurID", trans.RecurID));
                                prms.Add(new SqlParameter("@EntryMode", trans.EntryMode));
                                prms.Add(new SqlParameter("@PurchaseCode", trans.PurchaseCode));
                                prms.Add(new SqlParameter("@TaxAmount", trans.TaxAmount));
                                prms.Add(new SqlParameter("@TaxIndicator", trans.TaxIndicator));
                                prms.Add(new SqlParameter("@ShipToPostalCode", trans.ShipToPostalCode));
                                prms.Add(new SqlParameter("@ShipFromPostalCode", trans.ShipFromPostalCode));
                                prms.Add(new SqlParameter("@DutyAmount", trans.DutyAmount));
                                prms.Add(new SqlParameter("@DiscountAmount", trans.DiscountAmount));
                                prms.Add(new SqlParameter("@ProductDesc", trans.ProductDesc));
                                prms.Add(new SqlParameter("@URLReferrer", trans.URLReferrer));
                                prms.Add(new SqlParameter("@PostbackURL", trans.PostbackURL));
                                prms.Add(new SqlParameter("@InvoiceID", trans.InvoiceID));
                                prms.Add(new SqlParameter("@AuthCode", trans.AuthCode));

                                prms.Add(new SqlParameter("@PayPalEmail", trans.PayPalEmail));

                                prms.Add(new SqlParameter("@HasItems", trans.HasItems));

                                if (trans.Merchant != null)
                                {
                                    prms.Add(new SqlParameter("@AuthPlatformUID", trans.Merchant.AuthPlatformUID));
                                    prms.Add(new SqlParameter("@GatewayModeUID", trans.Merchant.GatewayModeUID));
                                    prms.Add(new SqlParameter("@PlatformPostID", trans.Merchant.AuthPlatform.PlatformPostID));

                                    //DM-2407 and DM-2408 Javier
                                    prms.Add(new SqlParameter("@CRMID", trans.Merchant.CRMID));
                                }

                                if (trans.PurchaseLineItems == null)
                                    prms.Add(new SqlParameter("@PurchaseLineItems", DBNull.Value));
                                else
                                    prms.Add(new SqlParameter("@PurchaseLineItems", trans.PurchaseLineItems));

                                
                                prms.Add(new SqlParameter("@UpdatedCard", trans.UpdatedCardUsed));
                                prms.Add(new SqlParameter("@SSLProtocol", trans.SSLProtocol));
                                prms.Add(new SqlParameter("@SSLCipher", trans.SSLCipher));
                                prms.Add(new SqlParameter("@AkamaiSessionID", trans.AkamaiSessionID));
                                prms.Add(new SqlParameter("@VendorUID", trans.VendorID));

                                prms.Add(new SqlParameter("@BillingMethod", trans.BillingMethod.ToUpper()));//pxp-14763by koshlendra //PXP-9303 
                                prms.Add(new SqlParameter("@ProviderName", trans.ProviderName));
                                prms.Add(new SqlParameter("@Compliant", trans.SecretKeyMatch));
                                prms.Add(new SqlParameter("@IsRecurring", trans.IsRecurring));   //PXP-8039

                                //Ani:Start:SC
                                prms.Add(new SqlParameter("@IsCIT", trans.IsCIT));
                                prms.Add(new SqlParameter("@IsCITSubsequent", trans.IsCITSubsequent));
                                prms.Add(new SqlParameter("@IsMIT", trans.IsMIT));
                                prms.Add(new SqlParameter("@IsMITSubsequent", trans.IsMITSubsequent));
                                //Ani:End:SC

                                //added by Chandra for PXP-8428
                                prms.Add(new SqlParameter("@IsTokenUsed", trans.IsTokenUsed));

                                //Start added for PXP-10619
                                prms.Add(new SqlParameter("@InitialTransactionID", trans.InitialTransactionID));
                                prms.Add(new SqlParameter("@InitiatedBy", trans.InitiatedBy));
                                prms.Add(new SqlParameter("@StoredCredentialsIndicator", trans.StoredCredentialsIndicator));
                                prms.Add(new SqlParameter("@ScheduleIndicator", trans.ScheduleIndicator));
                                prms.Add(new SqlParameter("@MarketSegment", trans.MarketSegment));
                                prms.Add(new SqlParameter("@IsStoredCredentialEnabled", trans.IsStoredCredentialEnabled));
                                prms.Add(new SqlParameter("@IsOnlineRefundAuth", trans.IsOnlineRefundAuth));
                                //End added for PXP-10619

                                //added for PXP-12931
                                prms.Add(new SqlParameter("@VisaSicCode", trans.VisaSicCode));

                                //Start Code added for PXP-14473
                                prms.Add(new SqlParameter("@SubscriptionCancelUrl", trans.SubscriptionCancelUrl));
                                prms.Add(new SqlParameter("@ConsentId", trans.ConsentId == string.Empty ? DBNull.Value : (object)trans.ConsentId));
                                prms.Add(new SqlParameter("@ConsentStatus", trans.ConsentStatus));
                                prms.Add(new SqlParameter("@ConsentStatusMessage", trans.ConsentStatusMessage));
                                prms.Add(new SqlParameter("@GatewayTransID", trans.GatewayTransID));
                                prms.Add(new SqlParameter("@GatewayTrialTransID", trans.GatewayTrialTransID));
                                prms.Add(new SqlParameter("@CRMSubscriptionId", trans.CRMSubscriptionId));
                                prms.Add(new SqlParameter("@CRMOrderID", trans.CRMOrderID));
                                prms.Add(new SqlParameter("@CRMSubscriptionStartDate", trans.CRMSubscriptionStartDate == DateTime.MinValue ? DBNull.Value : (object)trans.CRMSubscriptionStartDate));
                                prms.Add(new SqlParameter("@CRMSubscriptionAmount", trans.CRMSubscriptionAmount));
                                prms.Add(new SqlParameter("@CRMSubscriptionSecondaryBillingDate", trans.CRMSubscriptionSecondaryBillingDate == DateTime.MinValue ? DBNull.Value : (object)trans.CRMSubscriptionSecondaryBillingDate));
                                prms.Add(new SqlParameter("@CRMSubscriptionUnitCost", trans.CRMSubscriptionUnitCost));
                                prms.Add(new SqlParameter("@CRMSubscriptionItemQuantity", trans.CRMSubscriptionItemQuantity));
                                prms.Add(new SqlParameter("@CRMSubscriptionTrialStartDate", trans.CRMSubscriptionTrialStartDate == DateTime.MinValue ? DBNull.Value : (object)trans.CRMSubscriptionTrialStartDate));
                                prms.Add(new SqlParameter("@CRMSubscriptionTrialEndDate", trans.CRMSubscriptionTrialEndDate == DateTime.MinValue ? DBNull.Value : (object)trans.CRMSubscriptionTrialEndDate));
                                //End Code added for PXP-14473
                                //PXP-15135 - Ani
                                prms.Add(new SqlParameter("@CRMBillingModel", trans.CRMBillingModel));
                                //End PXP-15135  -Ani

                                //Start Code PXP-16274
                                // Fady Massoud 02-18-2021
                                prms.Add(new SqlParameter("@CRMSubscriptionProductDesc", trans.CRMSubscriptionProductDesc));
                                //End Code PXP-16274

                                //DM-4102
                                prms.Add(new SqlParameter("@SubscriptionAmtFixed", trans.SubscriptionAmtFixed));

                                DataLayer.AppendParamters(cmd, prms);

                                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                                if (rows > 0)
                                {
                                    //trans.TransactionResponse.Success = 1;
                                    trans.IsPrepaidCard = CommonUtility.Util.if_b(cmd.Parameters["@IsPrepaidCard"].Value, false);
                                    trans.TransID = Convert.ToInt64(cmd.Parameters["@TransID"].Value);
                                    perform = true;
                                }
                                else
                                {
                                    trans.TransactionResponse.TransactionID = "-1";
                                    perform = false;
                                }
                                break;
                        }
                        break;
                }
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateTransactionResponse(CreditCardTransaction trans)
        {
            bool perform = false;

            try
            {
                switch (trans.TransTypeID)
                {
                    case TransTypeID.CCAdjust:

                        if (trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS)  // update original transaction
                            perform = this.UpdateTransactionOriginal(trans, 5);

                        break;

                    case TransTypeID.CCCommTest:

                        perform = true;
                        break;

                    case TransTypeID.CCSettle:
                    case TransTypeID.PayPalCapture:

                        perform = this.UpdateTransaction(trans);

                        if (trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS)  // update original transaction
                            perform = this.UpdateTransactionOriginal(trans, 1);

                        break;

                    case TransTypeID.CCReturn:
                    case TransTypeID.PayPalCredit:

                        perform = this.UpdateTransaction(trans);

                        if (trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS)
                        {
                            // update original transaction
                            perform = this.UpdateTransactionOriginal(trans, 2);

                            if (trans.TransTypeID == TransTypeID.PayPalCredit)
                            {
                                // when we're doing a paypal credit, we must manually set the settle times ourselves.

                                // save original
                                TransTypeID orig_TT = trans.TransTypeID;
                                long orig_OrigTransID = trans.TransID;

                                // write new
                                trans.TransTypeID = TransTypeID.PayPalCredit;
                                trans.OriginalTransID = trans.TransID;

                                perform = this.UpdateTransactionOriginal(trans, 2);

                                // restore original
                                trans.TransTypeID = orig_TT;
                                trans.OriginalTransID = orig_OrigTransID;
                            }
                        }

                        break;

                    case TransTypeID.CCVoid:
                    case TransTypeID.PayPalVoid:

                        perform = this.UpdateTransaction(trans);

                        if (trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS)  // update original transaction
                        {
                            perform = this.UpdateTransactionOriginal(trans, 3);

                            if (!perform)
                            {
                                trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                                trans.TransactionResponse.ResponseMessage = Constants.RESULTMSG_INVALID_PENDING_SETTLEMENT;
                            }
                        }

                        break;

                    case TransTypeID.PayPalAuth:

                        perform = this.UpdateTransaction(trans);

                        if (trans.SourceApp == "order" && trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS)
                        {
                            // update original transaction
                            perform = this.UpdateTransactionOriginal(trans, 4);
                        }

                        break;
                    case TransTypeID.CCCaptureOnly:

                        trans.TransactionResponse.AuthorizationCode = trans.AuthCode;
                        perform = this.UpdateTransaction(trans);

                        break;

                    default:
                        //DM-2364
                        if(trans.Merchant.IsPartialAuthEnabled && trans.PartialAuthAmount > 0)
                        {
                            this.UpdateTransactionPartialAuth(trans);
                        }

                        perform = this.UpdateTransaction(trans);

                        if (trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS)
                        {
                            switch (trans.TransTypeID)
                            {
                                case TransTypeID.PayPalSale:
                                    // update current transaction, force it to settle.
                                    trans.OriginalTransID = trans.TransID;
                                    perform = this.UpdateTransactionOriginal(trans, 1);
                                    break;

                                case TransTypeID.CCAuthorize:
                                case TransTypeID.CCCharge:

                                    if (trans.Token != null)
                                        FillCreditCardToken(trans);

                                    break;
                                case TransTypeID.CCCreditReversal:
                                    // Fady Massoud
                                    // PXP-11227 VPR 10/30/2019
                                    // Voiding original Refund if there was success Response To Elimnate including it in the batch                                    
                                    perform = this.UpdateTransactionRefundReversal(trans);
                                    break;
                            }
                        }

                        break;
                }
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public void FillMACCode(CreditCardTransaction trans)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMACDefinition";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantId", trans.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            while (dr.Read())
            {
                trans.TransactionResponse.MerchantAdviceCode = DataLayer.Field2Str(dr["MerchantAdviceCode"]);
                trans.TransactionResponse.MACRecommendation = DataLayer.Field2Str(dr["MACRecommendation"]);
            }

            dr.Close();
        }

        public static void FillCreditCardToken(CreditCardTransaction trans)
        {
            if (trans.Token != null)
            {
                Token token = DataToken.GetTokenFromMemory(trans.Token.TokenUID);

                if (token != null && token.IsValid)
                {
                    token.CardNumber = trans.CardNumber;
                    token.CardExpDate = trans.CardExpDateMMYY;
                    token.CardCVV = trans.CardCVV2;

                    DataToken.UpdateCreditCardToken(token);
                }
            }
        }

        public bool UpdateTransactionPayPal(Hashtable prms)
        {
            bool perform = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTransactionPayPal";
            cmd.CommandType = CommandType.StoredProcedure;

            if (prms.ContainsKey("@TransID") && prms.ContainsKey("@TransTypeID"))
            {
                DataLayer.AppendParamters(cmd, prms);
                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }

            return perform;
        }

        public bool UpdateTransaction(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransaction";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@StatusID", trans.TransactionResponse.StatusID));
                cmd.Parameters.Add(new SqlParameter("@AuthCode", trans.TransactionResponse.AuthorizationCode));
                cmd.Parameters.Add(new SqlParameter("@ResponseCode", trans.TransactionResponse.ResponseCode));
                cmd.Parameters.Add(new SqlParameter("@ResponseMsg", trans.TransactionResponse.ResponseMessage));
                cmd.Parameters.Add(new SqlParameter("@ResponseAVSCode", trans.TransactionResponse.AVSResponseCode));
                cmd.Parameters.Add(new SqlParameter("@ResponseCVV2Msg", trans.TransactionResponse.CVV2ResponseCode));
                cmd.Parameters.Add(new SqlParameter("@ResponseCAVVMsg", trans.TransactionResponse.CAVVResponseMessage));
                cmd.Parameters.Add(new SqlParameter("@ResponseTransID", trans.TransactionResponse.ResponseTransactionID));
                cmd.Parameters.Add(new SqlParameter("@AuthCharID", trans.TransactionResponse.AuthorizationCharID));
                cmd.Parameters.Add(new SqlParameter("@ValidationCode", trans.TransactionResponse.ValidationCode));
                cmd.Parameters.Add(new SqlParameter("@MarketSpecData", trans.TransactionResponse.MarketSpecData));
                cmd.Parameters.Add(new SqlParameter("@MerchantData", trans.TransactionResponse.MerchantData));
                cmd.Parameters.Add(new SqlParameter("@HostMsg", trans.TransactionResponse.HostMessage));
                cmd.Parameters.Add(new SqlParameter("@TransType", trans.TransTypeID));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", trans.UserUpdated));
                cmd.Parameters.Add(new SqlParameter("@Table14Response", trans.TransactionResponse.Table14Data));
                cmd.Parameters.Add(new SqlParameter("@TableMCResponse", trans.TableMCResponse)); //DM-3762 Emanuel
                cmd.Parameters.Add(new SqlParameter("@ResponseProductId", trans.TransactionResponse.ProductId));
                cmd.Parameters.Add(new SqlParameter("@MACCode", trans.TransactionResponse.MerchantAdviceCode));

                //cmd.Parameters.Add(new SqlParameter("@Token", trans.PayPalToken)); // todo: rename this field to PayPalToken
                cmd.Parameters.Add(new SqlParameter("@PayPalBillingID", trans.PayPalBillingID));
                cmd.Parameters.Add(new SqlParameter("@PayPalEmail", trans.PayPalEmail));

                if(trans.TransmissionDate != DateTime.MinValue)
                {
                    cmd.Parameters.Add(new SqlParameter("@TransmissionDate", trans.TransmissionDate));
                }

                //DM-3240 Javier
                if (trans.POSEntryMode != null)
                {
                    cmd.Parameters.Add(new SqlParameter("@POSEntryMode", trans.POSEntryMode));
                }

                //Code added by Jesus Godinez for DM-2465
                if (trans.POSConditionCode != null)
                {
                    cmd.Parameters.Add(new SqlParameter("@PosCondCode", trans.POSConditionCode));
                }
                //End code added by Jesus Godinez for DM-2465

                //DM-2526 Javier
                if (!string.IsNullOrEmpty(trans.MCTxnInitiatedIndicator))
                {
                    cmd.Parameters.Add(new SqlParameter("@MCTxnInitiatedIndicator", trans.MCTxnInitiatedIndicator));
                }

                //DM-3153 by Gabriel
                if (trans.BillingMethod.Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && trans.TransactionResponse != null)
                    cmd.Parameters.Add(new SqlParameter("@InitialTransactionID", trans.TransactionResponse.InitialTransactionID));
                else
                    cmd.Parameters.Add(new SqlParameter("@InitialTransactionID", trans.InitialTransactionID));

                //DM-3320 Javier
                cmd.Parameters.Add(new SqlParameter("@AssocResponseCode", trans.AssocResponseCode));

                //added for PXP-12931
                cmd.Parameters.Add(new SqlParameter("@VisaSicCode", trans.VisaSicCode));

                if (trans.Merchant != null)
                {
                    //sync it if FXP is on or Dup trans check is enabled
                    bool syncTransData = trans.Merchant.FraudXPOn;

                    if (!syncTransData)
                    {
                        //NOTE: this code needs to change when we implement the advanced version
                        //of FXP because it assumes that one rule set can have only one rule
                        foreach (FXPRuleSet fxpRuleSet in trans.Merchant.FXPRuleSets)
                        {
                            if (fxpRuleSet.FXPRules[0].Filter == FilterType.DuplicateCheck)
                            {
                                syncTransData = true;
                                break;
                            }
                        }
                    }

                    cmd.Parameters.Add(new SqlParameter("@SyncFraudXPTransactionData", syncTransData));
                }

                trans.TransactionResponse.Table14Data = null; // we do not want to show in the response!

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                throw exc;
            }

            return perform;
        }

        public bool UpdateTransactionPartialAuth(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionPartialAuth";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@PartiallyAuthorizedAmount", trans.PartialAuthAmount));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {                
                trans.TransactionResponse.Message = exc.Message;
                throw exc;
            }

            return perform;
        }

        public string DuplicateTransactionCheck(CreditCardTransaction trans, FXPRule rule)
        {
            string responseVal = null;

            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                responseVal = this.UpdateTransactionDuplicate(trans, rule.Threshold);

                //ELUXA: we have a hit if '1' is returned. i'm manually setting the response to 
                //0 if we have a hit because I had originally planned to have the SP 
                //sp_CheckTransactionDuplicate return the difference in seconds between this 
                //transaction and the last with the same card and amount. We backed out of this 
                //because we didn't want to break production.
                if (responseVal == "1")
                    responseVal = "0";
            }

            trans.SetFXPResponse("DuplicateCheck", responseVal);

            return responseVal;
        }

        private string UpdateTransactionDuplicate(CreditCardTransaction trans, object threshold)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_CheckTransactionDuplicate";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@DuplicateThreshold", threshold));

                return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                throw exc;
            }
        }

        public bool PrepaidCardCheck(CreditCardTransaction trans)
        {
            bool perform = false;

            string error = string.Empty;

            switch (trans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    perform = this.UpdateTransactionPrepaidCard(trans);

                    //if (perform)
                    //{
                    //    trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                    //    trans.TransactionResponse.ResponseMessage = Constants.RESULTMSG_IS_PREPAID_CARD;
                    //}
                    break;

                default:

                    break;
            }

            return perform;
        }

        //public bool DuplicateDeviceCheck(CreditCardTransaction trans, string key)
        //{
        //    bool isDupeTrans = false; 

        //    if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
        //    {
        //        if (trans.Merchant.FraudFilters.ContainsKey(key) && int.Parse(trans.Merchant.FraudFilters[key].Threshold.ToString()) > 0)
        //            isDupeTrans = this.UpdateDuplicateDevice(trans, key);
        //        else
        //            trans.SetFXPResponse(key, 0);
        //    }

        //    return isDupeTrans;
        //}

        public bool CheckTransAmountLimit(CreditCardTransaction trans, FXPRule rule)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                trans.SetFXPResponse(rule.FilterKey, trans.Amount);

                if (CommonUtility.Util.if_dec(rule.Threshold, 0) > 0
                    && trans.Compare(rule))
                {
                    return true;
                }
            }

            return false;
        }

        public void DailyAmountExceeded(CreditCardTransaction trans, FXPRule rule)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && CommonUtility.Util.if_dec(rule.Threshold, 0) > 0) //and threshold is greater than 0
                {
                    //need to store the response so that we can do a compare for other rules 
                    //with the same filter
                    this.CheckDailyLimits(trans, true, rule.Threshold);
                }
                else if (trans.FXPResponse.ContainsKey(rule.FilterKey))
                {
                    return;
                }
                else
                {
                    trans.SetFXPResponse(rule.FilterKey, null);
                }
            }
            else
            {
                trans.SetFXPResponse(rule.FilterKey, null);
            }
        }

        public void DailyTransCountExceeded(CreditCardTransaction trans, FXPRule rule)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && CommonUtility.Util.if_i(rule.Threshold, 0) > 0)
                {
                    this.CheckDailyLimits(trans, false, rule.Threshold);
                }
                else if (trans.FXPResponse.ContainsKey(rule.FilterKey))
                {
                    return;
                }
                else
                {
                    trans.SetFXPResponse(rule.FilterKey, null);
                }
            }
            else
            {
                trans.SetFXPResponse(rule.FilterKey, null);
            }
        }

        private void CheckDailyLimits(CreditCardTransaction trans, bool checkAmount, object threshold)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTransactionDailyLimits";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.Merchant.ID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

            if (checkAmount)
                cmd.Parameters.Add(new SqlParameter("@ThresholdAmount", threshold));
            else
                cmd.Parameters.Add(new SqlParameter("@ThresholdCount", threshold));

            decimal totalAmount = 0.00m;
            int totalCount = 0;

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (rdr.Read())
                {
                    decimal.TryParse(rdr[0].ToString(), out totalAmount);
                    int.TryParse(rdr[1].ToString(), out totalCount);
                }

                rdr.Close();
            }

            totalAmount += trans.Amount;
            totalCount++;

            trans.SetFXPResponse("DailyTransAmt", totalAmount);
            trans.SetFXPResponse("DailyTransCnt", totalCount);
        }
        //PXP-2694
        private void CheckTransactionsCountByCardNumber(CreditCardTransaction trans, object threshold)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetTransactionsCountByCardNumber";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.Merchant.ID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
            cmd.Parameters.Add(new SqlParameter("@CardNumber", trans.CardNumber));
            //int totalCCOverCount = 0;
            int totalCCMatchCount = 0;

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (rdr.Read())
                {
                    int.TryParse(rdr[0].ToString(), out totalCCMatchCount);
                    //int.TryParse(rdr[1].ToString(), out totalCCMatchCount);
                }

                rdr.Close();
            }

            //totalCCOverCount;
            //totalCCMatchCount--;
            trans.SetFXPResponse("DigitsOfCCMatch", totalCCMatchCount);


        }


        public void WeeklyAmountLimitExceeded(CreditCardTransaction trans, FXPRule rule)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && CommonUtility.Util.if_dec(rule.Threshold, 0) > 0)
                {
                    this.CheckWeeklyLimits(trans, true, rule.Threshold);
                }
                else if (trans.FXPResponse.ContainsKey(rule.FilterKey))
                {
                    return;
                }
                else
                {
                    trans.SetFXPResponse(rule.FilterKey, null);
                }
            }
            else
            {
                trans.SetFXPResponse(rule.FilterKey, null);
            }
        }

        public void WeeklyCountExceeded(CreditCardTransaction trans, FXPRule rule)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && CommonUtility.Util.if_i(rule.Threshold, 0) > 0)
                {
                    this.CheckWeeklyLimits(trans, false, rule.Threshold);
                }
                else if (trans.FXPResponse.ContainsKey(rule.FilterKey))
                {
                    return;
                }
                else
                {
                    trans.SetFXPResponse(rule.FilterKey, null);
                }
            }
            else
            {
                trans.SetFXPResponse(rule.FilterKey, null);
            }
        }

        private void CheckWeeklyLimits(CreditCardTransaction trans, bool checkAmount, object threshold)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTransactionWeeklyLimits";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.Merchant.ID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

            if (checkAmount)
            {
                cmd.Parameters.Add(new SqlParameter("@ThresholdAmount", threshold));
            }
            else
            {
                cmd.Parameters.Add(new SqlParameter("@ThresholdCount", threshold));
            }

            decimal totalAmount = 0.00m;
            int totalCount = 0;

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (rdr.Read())
                {
                    decimal.TryParse(rdr[0].ToString(), out totalAmount);
                    int.TryParse(rdr[1].ToString(), out totalCount);
                }

                rdr.Close();
            }

            totalAmount += trans.Amount;
            totalCount++;

            trans.SetFXPResponse("WeeklyTransAmt", totalAmount);
            trans.SetFXPResponse("WeeklyTransCnt", totalCount);
        }

        public void DuplicateIPCheck(CreditCardTransaction trans, FXPRule rule)
        {
            string response = null;

            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                int dupThreshold;

                if (int.TryParse(rule.Threshold.ToString(), out dupThreshold)
                    && dupThreshold > 0)
                {
                    response = this.UpdateDuplicateIP(trans, dupThreshold);

                    //ELUXA: we have a hit. i'm manually setting the response to 0 if we have a hit
                    //because I had originally planned to have the SP sp_CheckDuplicateIPV2 return
                    //the difference in seconds between this transaction and the last with the 
                    //same IP. We backed out of this because we didn't want to break production.
                    if (response == "1")
                        response = "0";
                }
            }

            trans.SetFXPResponse(rule.FilterKey, response);
        }

        //private bool UpdateDuplicateDevice(CreditCardTransaction trans, string key)
        //{
        //    bool isDupeTrans = false;

        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_CheckDuplicateDevice";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
        //    cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
        //    cmd.Parameters.Add(new SqlParameter("@DuplicateThreshold", trans.Merchant.FraudFilters[key].Threshold));

        //    string isDupe = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

        //    if (isDupe == "1")
        //    {
        //        //eluxa (01/02/2013): since we'll do a compare on the key 'DuplicateDeviceThreshold' for the merchant fxp filters and the transaction
        //        //fxp response, we need to set the fxp response for the key 'DuplicateDeviceThreshold' to have the same value as
        //        //the dup. device threshold read from the merchant fxp filter so that when we do a compare to check for an equal to
        //        //or greater than value, we'll know that duplicate device threshold was exceeded.
        //        trans.SetFXPResponse(key, trans.Merchant.FraudFilters[key].Threshold);
        //        isDupeTrans = true;
        //    }
        //    else
        //    {
        //        trans.SetFXPResponse(key, 0);
        //    }

        //    return isDupeTrans;
        //}

        private string UpdateDuplicateIP(CreditCardTransaction trans, int dupThreshold)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckDuplicateIPV2";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
            cmd.Parameters.Add(new SqlParameter("@DuplicateThreshold", dupThreshold));

            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
        }

        public bool IsCountryBINBlocked(CreditCardTransaction trans, string key, int action)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_CheckCountryBlockBIN";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@StatusID", action));

                string res = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

                if (CommonUtility.Util.if_i(res, 0) > 0)
                {
                    trans.SetFXPResponse(key, true);
                    return true;
                }
                else
                {
                    trans.SetFXPResponse(key, false);
                }
            }

            return false;
        }

        public bool IsIPBlocked(CreditCardTransaction trans, string key)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTransactionIPBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

            string ip = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

            if (!string.IsNullOrEmpty(ip))
            {
                trans.SetFXPResponse(key, true);
                return true;
            }
            else
            {
                trans.SetFXPResponse(key, false);
            }

            return false;
        }

        public bool IsDeviceBlocked(CreditCardTransaction trans, string key)
        {
            bool perform = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTransactionDeviceBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

            string DeviceID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

            if (!string.IsNullOrEmpty(DeviceID))
            {
                perform = true;
                trans.SetFXPResponse(key, true);
            }
            else
            {
                trans.SetFXPResponse(key, false);
            }

            return perform;
        }

        public bool IsCardNumberBlocked(CreditCardTransaction trans, string key, bool whiteList)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTransactionCardNumberBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
            cmd.Parameters.Add(new SqlParameter("@IsWhiteList", whiteList));

            string card = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

            bool isListed = !string.IsNullOrEmpty(card);
            trans.SetFXPResponse(key, isListed);

            return isListed;
        }

        public void IsDuplicateEmail(CreditCardTransaction trans, FXPRule rule)
        {
            string response = null;

            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                int dupThreshold;

                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && int.TryParse(rule.Threshold.ToString(), out dupThreshold)
                    && dupThreshold > 0)
                {
                    response = this.UpdateDuplicateEmail(trans, dupThreshold);
                }
            }

            trans.SetFXPResponse(rule.FilterKey, response);
        }

        private string UpdateDuplicateEmail(CreditCardTransaction trans, int dupThreshold)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckDuplicateEmail";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
            cmd.Parameters.Add(new SqlParameter("@DuplicateThreshold", dupThreshold));

            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
        }

        public void IsDuplicateAddress(CreditCardTransaction trans, FXPRule rule, bool billing)
        {
            string response = null;

            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                int dupThreshold;

                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && int.TryParse(rule.Threshold.ToString(), out dupThreshold)
                    && dupThreshold > 0)
                {
                    response = this.UpdateDuplicateAddress(trans, dupThreshold, billing);
                }
            }

            trans.SetFXPResponse(rule.FilterKey, response);
        }

        private string UpdateDuplicateAddress(CreditCardTransaction trans, int dupThreshold, bool billing)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckDuplicateAddress";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
            cmd.Parameters.Add(new SqlParameter("@DuplicateThreshold", dupThreshold));
            cmd.Parameters.Add(new SqlParameter("@CheckBilling", billing));

            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
        }

        private bool UpdateTransactionPrepaidCard(CreditCardTransaction trans)
        {
            bool isPrepaidCard = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_CheckTransactionIsPrepaidCard";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

                string ispcard = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

                if (ispcard == "1")
                    isPrepaidCard = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                isPrepaidCard = false;
                throw exc;
            }

            return isPrepaidCard;
        }

        public bool IsCreditCardChargeback(CreditCardTransaction trans, FXPRule rule)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantChargebackCount";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.Merchant.SettlePlatformMid));
            cmd.Parameters.Add(new SqlParameter("@CBUniversalCodeList", rule.Threshold));
            cmd.Parameters.Add(new SqlParameter("@CreditCardNumber", trans.CardNumber));

            int reasonCode;
            int.TryParse(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()), out reasonCode);

            return reasonCode > 0;
        }

        public bool IsBinBlocked(CreditCardTransaction trans, FXPRule rule)
        {
            //credit card cannot be less than 6 digits but check anyway just to be safe
            if (trans.CardNumber.Trim().Length < 6)
                return false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckMerchantTransBinBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CardNumber", trans.CardNumber.Substring(0, 6)));

            object result = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

            bool isListed = CommonUtility.Util.if_b(result, false);
            trans.SetFXPResponse(rule.FilterKey, isListed);

            return isListed;
        }

        public bool UpdateTransactionOriginal(CreditCardTransaction trans, int updateTransTypeID)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionOriginal";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@OrigTransID", trans.OriginalTransID));
                cmd.Parameters.Add(new SqlParameter("@UpdateTransTypeID", updateTransTypeID));
                cmd.Parameters.Add(new SqlParameter("@TransAmount", trans.Amount));
                cmd.Parameters.Add(new SqlParameter("@OrigTransAmount", trans.OriginalAmount));
                cmd.Parameters.Add(new SqlParameter("@CurrentTransTypeID", Convert.ToInt32(trans.TransTypeID)));

                if (trans.BatchID != 0)
                    cmd.Parameters.Add(new SqlParameter("@BatchID", trans.BatchID));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateDummySettle(string MerchantID, long TransID)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DummySettleTransaction";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                perform = false;
            }

            return perform;
        }

        public CreditCardTransaction GetCCTransaction(string MerchantID, string MerchantKey, long TransID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@MerchantKey", MerchantKey);
            prms.Add("@TransID", TransID);


            return FillCCTransaction(prms);
        }

        public CreditCardTransaction GetCCTransaction(Hashtable prms)
        {
            return FillCCTransaction(prms);
        }

        public CreditCardTransaction GetCCTransaction(string MerchantID, long TransID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@TransID", TransID);


            return FillCCTransaction(prms);
        }

        public CreditCardTransaction FillCCTransaction(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTransactions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
            CreditCardTransaction trans = null;

            if (dr.Read())
            {
                trans = new CreditCardTransaction();

                trans.UID = dr["UID"].ToString();
                trans.TransID = DataLayer.Field2Long(dr["TransID"]);
                trans.OriginalTransID = DataLayer.Field2Long(dr["OrigTransID"]);

                trans.ResponseTransID = DataLayer.Field2Str(dr["ResponseTransID"]);
                trans.MerchantUID = dr["MerchantAppUID"].ToString();
                trans.MerchantID = dr["MerchantID"].ToString();
                trans.MerchantName = dr["MerchantName"].ToString();
                trans.PostedDate = DataLayer.Field2Date(dr["TransDate"]);
                trans.TransactionDate = DataLayer.Field2Date(dr["TransDate"]);
                trans.CardType = (CardType)dr["CardTypeID"];
                trans.TransTypeID = (TransTypeID)dr["TransTypeID"];
                trans.StatusID = DataLayer.Field2Int(dr["StatusID"]);
                trans.StatusName = dr["StatusName"].ToString();

                trans.AuthCode = dr["AuthCode"].ToString();
                trans.Amount = DataLayer.Field2Dec(dr["TransAmount"]);
                trans.OriginalAmount = DataLayer.Field2Dec(dr["OrigTransAmount"]);

                if (trans.OriginalAmount == 0)
                    trans.OriginalAmount = trans.Amount;

                trans.TotalCreditAmount = DataLayer.Field2Dec(dr["TotalCreditAmount"]);
                trans.CardNumber = dr["CardNumber"].ToString();
                trans.CardNumberMask = dr["CardNumberMask"].ToString();
                trans.CardExpDateMMYY = dr["CardExpDate"].ToString();
                //trans.CardCVV2 = dr["CardCVV"].ToString();
                trans.CardCVV2 = string.Empty;
                trans.ReferenceNumber = dr["ReferenceNumber"].ToString();
                trans.Description = dr["Description"].ToString();
                trans.CustomerID = dr["BillingCustomerID"].ToString();
                trans.CustomerName = dr["BillingName"].ToString();

                trans.BillingFirstName = dr["BillingFirstName"].ToString();
                trans.BillingLastName = dr["BillingLastName"].ToString();
                trans.BillingAddress = dr["BillingAddress"].ToString();
                trans.BillingCity = dr["BillingCity"].ToString();
                trans.BillingState = dr["BillingState"].ToString();
                trans.BillingZip = dr["BillingZip"].ToString();
                trans.BillingCountry = dr["BillingCountry"].ToString();
                trans.BillingPhone = dr["BillingPhone"].ToString();
                trans.BillingFax = dr["BillingFax"].ToString();
                trans.BillingEmail = dr["BillingEmail"].ToString();

                trans.ShippingFirstName = dr["ShippingFirstName"].ToString();
                trans.ShippingLastName = dr["ShippingLastName"].ToString();
                trans.ShippingAddress = dr["ShippingAddress1"].ToString();
                trans.ShippingCity = dr["ShippingCity"].ToString();
                trans.ShippingState = dr["ShippingState"].ToString();
                trans.ShippingZip = dr["ShippingZip"].ToString();
                trans.ShippingCountry = dr["ShippingCountry"].ToString();

                trans.CustomInfo1 = dr["CustomInfo1"].ToString();
                trans.CustomInfo2 = dr["CustomInfo2"].ToString();
                trans.CustomInfo3 = dr["CustomInfo3"].ToString();
                trans.CustomInfo4 = dr["CustomInfo4"].ToString();
                trans.CustomInfo5 = dr["CustomInfo5"].ToString();
                trans.CustomInfo6 = dr["CustomInfo6"].ToString();
                trans.CustomInfo7 = dr["CustomInfo7"].ToString();
                trans.CustomInfo8 = dr["CustomInfo8"].ToString();
                trans.CustomInfo9 = dr["CustomInfo9"].ToString();
                trans.CustomInfo10 = dr["CustomInfo10"].ToString();
                trans.CustomInfo11 = dr["CustomInfo11"].ToString();
                trans.CustomInfo12 = dr["CustomInfo12"].ToString();
                trans.CustomInfo13 = dr["CustomInfo13"].ToString();
                trans.CustomInfo14 = dr["CustomInfo14"].ToString();
                trans.CustomInfo15 = dr["CustomInfo15"].ToString();
                trans.CustomInfo16 = dr["CustomInfo16"].ToString();
                trans.CustomInfo17 = dr["CustomInfo17"].ToString();
                trans.CustomInfo18 = dr["CustomInfo18"].ToString();
                trans.CustomInfo19 = dr["CustomInfo19"].ToString();
                trans.CustomInfo20 = dr["CustomInfo20"].ToString();

                trans.FreightAmount = dr["FreightAmount"].ToString();
                trans.TaxAmount = dr["TaxAmount"].ToString();
                trans.TaxIndicator = dr["TaxIndicator"].ToString();
                trans.PurchaseCode = dr["PurchaseCode"].ToString();
                trans.ProductDesc = dr["ProductDesc"].ToString();

                trans.VoidDate = dr["VoidDate"].ToString();
                trans.RefundDate = dr["RefundDate"].ToString();
                trans.SettleDate = dr["SettleDatetime"].ToString();
                trans.SettleRequestDate = dr["SettleRequestDatetime"].ToString();
                trans.Action = dr["Action"].ToString();
                trans.ResponseCode = dr["ResponseCode"].ToString();
                trans.ResponseMsg = dr["ResponseMsg"].ToString();
                trans.ResponseAVSCode = dr["ResponseAVSCode"].ToString();
                trans.ResponseCVV2Msg = dr["ResponseCVV2Msg"].ToString();
                trans.TransTypeName = dr["TransTypeName"].ToString();
                trans.ResponseAVSDesc = dr["ResponseAVSDesc"].ToString();
                trans.ResponseCVV2Desc = dr["ResponseCVV2Desc"].ToString();
                trans.SourceApp = dr["SourceApp"].ToString();
                trans.RecurID = DataLayer.Field2Long(dr["RecurringPaymentID"]);
                trans.Table14Response = DataLayer.Field2Str(dr["Table14Response"]);
                trans.MarketSpecData = DataLayer.Field2Str(dr["MarketSpecData"]);
                trans.MerchantData = DataLayer.Field2Str(dr["MerchantData"]);
                trans.GatewayModeUID = DataLayer.Field2Str(dr["GatewayModeUID"]);
                trans.EntryMode = DataLayer.Field2Int(dr["EntryMode"]);
                // to do mark trans.EntryModeOriginal = DataLayer.Field2Int(dr["EntryMode"]);

                trans.UserCreated = dr["UserCreated"].ToString();
                trans.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                trans.UserUpdated = dr["UserUpdated"].ToString();
                trans.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                //trans.UserName = dr["UserName"].ToString();

                trans.ClerkID = dr["ClerkID"].ToString();
                trans.Currency = dr["Currency"].ToString();

                //trans.PayPalToken = DataLayer.Field2Str(dr["PayPalToken"]);
                //trans.PayPalToken = DataLayer.Field2Str(dr["Token"]); // remame column to PayPalToken

                trans.PayPalBillingID = DataLayer.Field2Str(dr["PayPalBillingID"]);
                trans.PayPalEmail = DataLayer.Field2Str(dr["PayPalEmail"]);
                //trans.TotalCaptureAmount = DataLayer.Field2Dec(dr["TotalCaptureAmount"]);
                //trans.ValidationCode = DataLayer.Field2Str(dr["ValidationCode"]);
                trans.AuthCharID = DataLayer.Field2Str(dr["AuthCharID"]);

                trans.PayPalBillingIDDisabled = CommonUtility.Util.if_b(dr["PayPalBillingIDDisabled"], false);

                trans.HostMsg = DataLayer.Field2Str(dr["HostMsg"]);
                trans.BatchID = DataLayer.Field2Int(dr["BatchID"]);
                trans.HasItems = DataLayer.Field2Bool(dr["HasItems"]);

                trans.VoidedByUser = DataLayer.Field2Str(dr["VoidedBy"]);
                trans.DynamicDescriptor = DataLayer.Field2Str(dr["DynamicDescriptor"]);
                trans.ShipFromPostalCode = DataLayer.Field2Str(dr["ShipFromPostalCode"]);
                trans.ShipToPostalCode = DataLayer.Field2Str(dr["ShipToPostalCode"]);
                trans.ShipToCountryCode = DataLayer.Field2Str(dr["ShipToCountryCode"]);
                trans.ShipToCountryCode = DataLayer.Field2Str(dr["ShipToCountryCode"]);
                trans.FreightAmount = dr["FreightAmount"].ToString();
                trans.DiscountAmount = dr["DiscountAmount"].ToString();
                trans.DutyAmount = dr["DutyAmount"].ToString();

                //START: PXP-8888 By Ali Khan
                trans.BillingMethod = dr["BillingMethod"].ToString().ToUpper();
                trans.CrmName = dr["CrmName"].ToString();
                trans.IsSecretKeyUsed = dr["IsSecretKeyUsed"].ToString();
                trans.InterlinkTransactionIdStr = dr["InterlinkTransactionIdStr"].ToString();
                trans.IsTokenUsedStr = dr["IsTokenUsedStr"].ToString();
                trans.PlatformID = dr["PlatformID"].ToString();
                trans.IsNutraMerchant = Convert.ToBoolean(dr["IsNutraMerchant"]);
                trans.IsDataAvailableFromGateway = Convert.ToBoolean(dr["IsDataAvailableFromGateway"]);
                //END: PXP-8888 By Ali Khan

                // Fill TransactionItem
                if (trans.HasItems && trans.TransID > 0)
                {
                    DataTable dtItems = this.GetTransactionItems(trans.TransID);

                    if (dtItems != null && dtItems.Rows.Count > 0)
                    {
                        trans.TransactionItems = new List<TransactionItem>();

                        foreach (DataRow drTI in dtItems.Rows)
                        {
                            TransactionItem ti = FillTransactionItem(drTI);
                            trans.TransactionItems.Add(ti);
                        }
                    }

                }

                trans.CustomerIP = DataLayer.Field2Str(dr["CardholderIP"]);
                trans.DeviceID = DataLayer.Field2Str(dr["DeviceId"]);
                trans.L2L3Qualified = DataLayer.Field2Bool(dr["L2L3Qualified"]);
                trans.PaymentTokenID = DataLayer.Field2Long(dr["PaymentTokenID"]);

                //code added for PXP-10619
                trans.InitialTransactionID = DataLayer.Field2Str(dr["InitialTransactionID"]);
                trans.InitiatedBy = DataLayer.Field2Str(dr["InitiatedBy"]);
                trans.StoredCredentialsIndicator = DataLayer.Field2Str(dr["StoredCredentialsIndicator"]);
                trans.ScheduleIndicator = DataLayer.Field2Str(dr["ScheduleIndicator"]);
                trans.MarketSegment = DataLayer.Field2Str(dr["MarketSegment"]);

                //added by Chandra for PXP-10947
                trans.IsStoredCredentialEnabled = DataLayer.Field2Bool(dr["IsStoredCredentialEnabled"]);

                //Fix to Void Transactions
                trans.POSEntryMode = DataLayer.Field2Str(dr["PosEntryMode"]);
                trans.SubscriptionAmtFixed = DataLayer.Field2Bool(dr["SubscriptionAmtFixed"]);
                trans.IsOrgRecurring = DataLayer.Field2Bool(dr["IsOrgRecurring"]); //DM-4167
                trans.IsOrgMITSubsequent = DataLayer.Field2Bool(dr["IsOrgMITSubsequent"]); //DM-4167

                //Start code added for PXP-14473
                trans.SubscriptionCancelUrl = DataLayer.Field2Str(dr["SubscriptionCancelUrl"]);
                trans.ConsentId = DataLayer.Field2Str(dr["ConsentId"]);
                trans.ConsentStatus = DataLayer.Field2Str(dr["ConsentStatus"]);
                trans.ConsentStatusMessage = DataLayer.Field2Str(dr["ConsentStatusMessage"]);
                trans.GatewayTransID = DataLayer.Field2Str(dr["GatewayTransID"]);
                trans.GatewayTrialTransID = DataLayer.Field2Str(dr["GatewayTrialTransID"]);
                trans.CRMSubscriptionId = DataLayer.Field2Str(dr["CRMSubscriptionId"]);
                trans.CRMOrderID = DataLayer.Field2Str(dr["CRMOrderID"]);
                trans.CRMSubscriptionStartDate = DataLayer.Field2Date(dr["CRMSubscriptionStartDate"]);
                trans.CRMSubscriptionAmount = DataLayer.Field2Dec(dr["CRMSubscriptionAmount"]);
                trans.CRMSubscriptionSecondaryBillingDate = DataLayer.Field2Date(dr["CRMSubscriptionSecondaryBillingDate"]);
                trans.CRMSubscriptionUnitCost = DataLayer.Field2Dec(dr["CRMSubscriptionUnitCost"]);
                trans.CRMSubscriptionItemQuantity = DataLayer.Field2Str(dr["CRMSubscriptionItemQuantity"]);
                trans.CRMSubscriptionTrialStartDate = DataLayer.Field2Date(dr["CRMSubscriptionTrialStartDate"]);
                trans.CRMSubscriptionTrialEndDate = DataLayer.Field2Date(dr["CRMSubscriptionTrialEndDate"]);
                //End code added for PXP-14473
                trans.TransDate = DataLayer.Field2Str(dr["TransDate"]);
                trans.VendorID = DataLayer.Field2Str(dr["VendorID"]);
                //Code added by Jesus for DM-2402
                trans.CRMID = DataLayer.Field2Int(dr["CRMID"]);
                //End code added by Jesus for DM-2402
                trans.CrmName = DataLayer.Field2Str(dr["VendorName"]);
                trans.BillingMethod = dr["TransBillingMethod"].ToString().ToUpper();//PXP-14763

                //Start Code PXP-16274
                // Fady Massoud 02-18-2021
                trans.CRMSubscriptionProductDesc = dr["CRMSubscriptionProductDesc"].ToString();
                //End Code PXP-16274

                //Code added by Jesus Godinez DM-84
                trans.MerchantAdviceCode = DataLayer.Field2Str(dr["MerchantAdviceCode"]);
                trans.MACRecommendation = DataLayer.Field2Str(dr["MACRecommendation"]);
                //End code added

            }

            dr.Close();

            return trans;
        }

        public SqlDataReader GetSignature(long TransID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchSignatures";
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@TransID", TransID));

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetTransactionSummaryDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTransactionSummary2";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetTransactionSummaryDS_PayPal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTransactionSummary2_PayPal";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetOpenBatch(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectOpenBatch";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetCCBatches(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_Batch2";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetCCTransactions(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTransactions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public SqlDataReader GetCCTransactionsDR(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTransactions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public IList<GenericListItem> GetAVSResults(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAVSResults";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["Code"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetCVV2Results(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCVV2Results";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["Code"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetDeviceResults(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDeviceResults";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["Code"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetIPGeoResults(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchIPGeoResults";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {

                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["ID"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public bool UpdateTransactionCustomerID(int MerchantID, long TransID, string CustomerID)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionCustomerID";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                cmd.Parameters.Add(new SqlParameter("@CustomerID", CustomerID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        /// <summary>
        /// Determines if the merchant can process using the given currency.
        /// </summary>
        /// <param name="merchantID">Zeus merchant id</param>
        /// <param name="currency">Must be ISO 4217 compliant.</param>
        /// <param name="type">1 is for settlement; otherwise defaults to authorization</param>
        /// <returns></returns>
        public bool IsAllowedCurrency(int merchantID, string currency, int type)
        {
            IList<CurrencyCode> currencies = this.GetAllowedCurrencies(merchantID, type);

            foreach (CurrencyCode cc in currencies)
            {
                switch (type)
                {
                    case 1:

                        if (cc.Code.ToUpper() == currency.ToUpper() && cc.EnableSettle == true)
                            return true;

                        break;

                    default:

                        if (cc.Code.ToUpper() == currency.ToUpper() && cc.EnableAuth == true)
                            return true;

                        break;
                }
            }

            return false;
        }

        //Added code by Ashessh for PXP-8911
        public IList<GenericListItem> GetResponseMessage(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_searchdeclinecodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {

                item = new GenericListItem();
                item.ItemText = dr["declinedescGeneric"].ToString();
                item.ItemValue = dr["declinecodeGeneric"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="merchantID"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public IList<CurrencyCode> GetAllowedCurrencies(int merchantID, int type)
        {
            IList<CurrencyCode> currencies = new List<CurrencyCode>();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectAllowCurrenciesCSV";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@merchantid", merchantID));

                if (type == 1)
                    cmd.Parameters.Add(new SqlParameter("@EnableSettle", true));
                else
                    cmd.Parameters.Add(new SqlParameter("@EnableAuth", true));

                using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                {
                    while (dr.Read())
                    {
                        CurrencyCode cc = new CurrencyCode();
                        cc.RecordID = DataLayer.Field2Int(dr["RecordID"].ToString());
                        cc.MerchantID = DataLayer.Field2Int(dr["MerchantID"].ToString());
                        cc.Code = DataLayer.Field2Str(dr["Code"].ToString());
                        cc.EnableAuth = DataLayer.Field2Bool(dr["EnableAuth"]);
                        cc.EnableSettle = DataLayer.Field2Bool(dr["EnableSettle"].ToString());

                        currencies.Add(cc);
                    }

                    dr.Close();
                }
            }
            catch
            {
                //suppress exception and return an empty collection
                currencies.Clear();
            }

            return currencies;
        }

        public DataView GetAllowedCurrenciesDV(int merchantID, int type)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAllowCurrenciesCSV";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@merchantid", merchantID));

            if (type == 1)
                cmd.Parameters.Add(new SqlParameter("@EnableSettle", true));
            else
                cmd.Parameters.Add(new SqlParameter("@EnableAuth", true));

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
            DataView dv = ds.Tables[0].DefaultView;

            return dv;
        }

        #region " Recurring "


        public bool UpdateRecurringTransaction(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Update_Recurring";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@CardNumberMask", SqlDbType.VarChar, 20);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prms.Add(new SqlParameter("@Recur_ID", trans.RecurID));
                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                prms.Add(new SqlParameter("@TransTypeID", trans.TransTypeID));
                prms.Add(new SqlParameter("@CustomerID", trans.CustomerID));
                prms.Add(new SqlParameter("@Name", trans.CustomerName));
                prms.Add(new SqlParameter("@BillingFirstName", trans.BillingFirstName));
                prms.Add(new SqlParameter("@BillingLastName", trans.BillingLastName));
                prms.Add(new SqlParameter("@BillingAddress", trans.BillingAddress));
                prms.Add(new SqlParameter("@BillingCity", trans.BillingCity));
                prms.Add(new SqlParameter("@BillingState", trans.BillingState));
                prms.Add(new SqlParameter("@BillingZip", trans.BillingZip));
                prms.Add(new SqlParameter("@BillingPhone", trans.BillingPhone));
                prms.Add(new SqlParameter("@BillingFax", trans.BillingFax));
                prms.Add(new SqlParameter("@BillingEmail", trans.BillingEmail));
                prms.Add(new SqlParameter("@BillingCountry", trans.BillingCountry));
                prms.Add(new SqlParameter("@Memo", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@CCNum", trans.CardNumber));
                prms.Add(new SqlParameter("@ExpMMYY", trans.CardExpDateMMYY));
                prms.Add(new SqlParameter("@AVSAddress", trans.BillingAddress));
                prms.Add(new SqlParameter("@AVSZipCode", trans.BillingZip));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@OccurID", trans.Schedule.OccurenceOption));
                if (trans.Schedule.MontlyOption == MontlyOptions.None)
                    prms.Add(new SqlParameter("@MonthlyOption", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthlyOption", trans.Schedule.MontlyOption));

                if (trans.Schedule.DayOfMonthOption == DayOfMonthOptions.None)
                    prms.Add(new SqlParameter("@DayNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@DayNum", trans.Schedule.DayOfMonthOption));

                if (trans.Schedule.MonthOfYearOption == MonthOfYearOptions.None)
                    prms.Add(new SqlParameter("@MonthNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthNum", trans.Schedule.MonthOfYearOption));

                if (trans.Schedule.WeekdayOption == WeekdayOptions.None)
                    prms.Add(new SqlParameter("@WeekDay", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekDay", trans.Schedule.WeekdayOption));

                if (trans.Schedule.WeekOption == WeekOptions.None)
                    prms.Add(new SqlParameter("@WeekNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekNum", trans.Schedule.WeekOption));

                prms.Add(new SqlParameter("@StartDate", trans.Schedule.StartDate));
                if (trans.Schedule.EndDate != null && trans.Schedule.EndDate != string.Empty)
                    prms.Add(new SqlParameter("@Enddate", trans.Schedule.EndDate));

                prms.Add(new SqlParameter("@IsEndDate", trans.Schedule.IsEndDate));
                //prms.Add(new SqlParameter("@ScheduleDate", trans.Schedule.StartDate));
                prms.Add(new SqlParameter("@ScheduleDate", trans.Schedule.ScheduleDate));
                prms.Add(new SqlParameter("@IsEnabled", trans.Schedule.IsEnabled));
                prms.Add(new SqlParameter("@Description", trans.Schedule.ScheduleDescription));
                prms.Add(new SqlParameter("@SequenceNo", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@ClerkID", trans.ClerkID));
                prms.Add(new SqlParameter("@CustomInfo1", trans.CustomInfo1));
                prms.Add(new SqlParameter("@CustomInfo2", trans.CustomInfo2));
                prms.Add(new SqlParameter("@CustomInfo3", trans.CustomInfo3));
                prms.Add(new SqlParameter("@CustomInfo4", trans.CustomInfo4));
                prms.Add(new SqlParameter("@CustomInfo5", trans.CustomInfo5));
                prms.Add(new SqlParameter("@CustomInfo6", trans.CustomInfo6));
                prms.Add(new SqlParameter("@CustomInfo7", trans.CustomInfo7));
                prms.Add(new SqlParameter("@CustomInfo8", trans.CustomInfo8));
                prms.Add(new SqlParameter("@CustomInfo9", trans.CustomInfo9));
                prms.Add(new SqlParameter("@CustomInfo10", trans.CustomInfo10));
                prms.Add(new SqlParameter("@CustomInfo11", trans.CustomInfo11));
                prms.Add(new SqlParameter("@CustomInfo12", trans.CustomInfo12));
                prms.Add(new SqlParameter("@CustomInfo13", trans.CustomInfo13));
                prms.Add(new SqlParameter("@CustomInfo14", trans.CustomInfo14));
                prms.Add(new SqlParameter("@CustomInfo15", trans.CustomInfo15));
                prms.Add(new SqlParameter("@CustomInfo16", trans.CustomInfo16));
                prms.Add(new SqlParameter("@CustomInfo17", trans.CustomInfo17));
                prms.Add(new SqlParameter("@CustomInfo18", trans.CustomInfo18));
                prms.Add(new SqlParameter("@CustomInfo19", trans.CustomInfo19));
                prms.Add(new SqlParameter("@CustomInfo20", trans.CustomInfo20));

                prms.Add(new SqlParameter("@ShippingFirstName", trans.ShippingFirstName));
                prms.Add(new SqlParameter("@ShippingLastName", trans.ShippingLastName));
                prms.Add(new SqlParameter("@ShippingAddress", trans.ShippingAddress));
                prms.Add(new SqlParameter("@ShippingCity", trans.ShippingCity));
                prms.Add(new SqlParameter("@ShippingState", trans.ShippingState));
                prms.Add(new SqlParameter("@ShippingZip", trans.ShippingZip));
                prms.Add(new SqlParameter("@ShippingCountry", trans.ShippingCountry));

                prms.Add(new SqlParameter("@UserUpdated", trans.UserUpdated));

                prms.Add(new SqlParameter("@PurchaseCode", trans.PurchaseCode));
                prms.Add(new SqlParameter("@TaxAmount", trans.TaxAmount));
                prms.Add(new SqlParameter("@TaxIndicator", trans.TaxIndicator));
                prms.Add(new SqlParameter("@ProductDesc", trans.ProductDesc));
                prms.Add(new SqlParameter("@FreightAmount", trans.FreightAmount));

                prms.Add(new SqlParameter("@NumOfInstallments", trans.Schedule.NumOfInstallments));

                //DM-4100
                prms.Add(new SqlParameter("@SubscriptionAmtFixed", trans.Schedule.SubscriptionAmtFixed));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                {
                    trans.TransactionResponse.RecurID = trans.RecurID.ToString();
                    trans.CardNumberMask = cmd.Parameters["@CardNumberMask"].Value.ToString();

                    perform = true;
                }
                else
                {
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public TransactionItem FillTransactionItem(DataRow dr)
        {
            TransactionItem ti = null;
            if (dr != null)
            {
                ti = new TransactionItem();

                ti.UID = dr["UID"].ToString();
                ti.ID = Convert.ToInt32(dr["ID"]);
                ti.TransID = Convert.ToInt32(dr["TransID"]);
                ti.Name = dr["Name"].ToString();
                ti.ProductCode = dr["ProductCode"].ToString();
                ti.Description = dr["Description"].ToString();
                ti.UnitCost = Convert.ToDecimal(dr["UnitCost"]);
                ti.Quantity = Convert.ToInt32(dr["Quantity"]);
                ti.CommodityCode = dr["CommodityCode"].ToString();
                ti.UnitOfMeasure = dr["UnitOfMeasure"].ToString();
                ti.TotalAmount = Convert.ToDecimal(CommonUtility.Util.if_s(dr["TotalAmount"], "0"));
                ti.TaxAmount = Convert.ToDecimal(CommonUtility.Util.if_s(dr["TaxAmount"], "0"));
                ti.TaxRate = Convert.ToDecimal(CommonUtility.Util.if_s(dr["TaxRate"], "0"));
            }

            return ti;
        }

        public DataTable GetTransactionItems(long TransID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTransactionItems";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@TransID", TransID);

            DataLayer.AppendParamters(cmd, prms);
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            return dt;
        }

        public TransactionItem GetTransactionItem(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTransactionItems";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

            TransactionItem item = null;

            if (dt.Rows.Count > 0)
            {
                item = FillTransactionItem(dt.Rows[0]);
            }

            return item;
        }

        public bool DeleteTransactionItem(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteTransactionItems";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return rows > 0;

        }

        public bool AddTransactionItems(List<TransactionItem> li, long TransID)
        {
            bool perform = true;

            try
            {
                foreach (TransactionItem ti in li)
                {
                    ArrayList prms = new ArrayList();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_InsertTransactionItems";
                    cmd.CommandType = CommandType.StoredProcedure;

                    prms.Add(new SqlParameter("@TransID", TransID));
                    prms.Add(new SqlParameter("@Name", ti.Name));
                    prms.Add(new SqlParameter("@ProductCode", ti.ProductCode));
                    prms.Add(new SqlParameter("@Description", ti.Description));
                    prms.Add(new SqlParameter("@UnitCost", ti.UnitCost));
                    prms.Add(new SqlParameter("@Quantity", ti.Quantity));
                    prms.Add(new SqlParameter("@CommodityCode", ti.CommodityCode));
                    prms.Add(new SqlParameter("@UnitOfMeasure", ti.UnitOfMeasure));
                    prms.Add(new SqlParameter("@TotalAmount", ti.TotalAmount));
                    prms.Add(new SqlParameter("@TaxRate", ti.TaxRate));

                    SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                    prm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(prm);

                    prm = new SqlParameter("@ID", SqlDbType.Int);
                    prm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(prm);

                    DataLayer.AppendParamters(cmd, prms);
                    int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                    // TODO: make sure it always inserts 1 row.
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool AddTransactionItem(TransactionItem ti, long TransID)
        {
            bool perform = true;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertTransactionItems";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                cmd.Parameters.Add(new SqlParameter("@Name", ti.Name));
                cmd.Parameters.Add(new SqlParameter("@ProductCode", ti.ProductCode));
                cmd.Parameters.Add(new SqlParameter("@Description", ti.Description));
                cmd.Parameters.Add(new SqlParameter("@UnitCost", ti.UnitCost));
                cmd.Parameters.Add(new SqlParameter("@Quantity", ti.Quantity));
                cmd.Parameters.Add(new SqlParameter("@CommodityCode", ti.CommodityCode));
                cmd.Parameters.Add(new SqlParameter("@UnitOfMeasure", ti.UnitOfMeasure));
                cmd.Parameters.Add(new SqlParameter("@TotalAmount", ti.TotalAmount));
                cmd.Parameters.Add(new SqlParameter("@TaxRate", ti.TaxRate));
                cmd.Parameters.Add(new SqlParameter("@TaxAmount", ti.TaxAmount));

                SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prm = new SqlParameter("@ID", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;

        }

        public bool CheckTransRateLimitDuplicates(CreditCardTransaction trans)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_CheckTransactionRateLimitDuplicate";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID",trans.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

                bool istrue = CommonUtility.Util.if_b(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB()), true);

                return istrue;
            }
            catch (SqlException exc)
            {
                return false;
            }
        }

        public bool UpdateTransactionItem(TransactionItem ti, long TransID)
        {
            bool perform = true;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionItems";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@ID", ti.ID));
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                cmd.Parameters.Add(new SqlParameter("@Name", ti.Name));
                cmd.Parameters.Add(new SqlParameter("@ProductCode", ti.ProductCode));
                cmd.Parameters.Add(new SqlParameter("@Description", ti.Description));
                cmd.Parameters.Add(new SqlParameter("@UnitCost", ti.UnitCost));
                cmd.Parameters.Add(new SqlParameter("@Quantity", ti.Quantity));
                cmd.Parameters.Add(new SqlParameter("@CommodityCode", ti.CommodityCode));
                cmd.Parameters.Add(new SqlParameter("@UnitOfMeasure", ti.UnitOfMeasure));
                cmd.Parameters.Add(new SqlParameter("@TotalAmount", ti.TotalAmount));
                cmd.Parameters.Add(new SqlParameter("@TaxRate", ti.TaxRate));
                cmd.Parameters.Add(new SqlParameter("@TaxAmount", ti.TaxAmount));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                perform = rows > 0;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool AddTransactionDetails(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertTransactionDetails";
                cmd.CommandType = CommandType.StoredProcedure;

                prms.Add(new SqlParameter("@MerchantID", trans.Merchant.ID));
                prms.Add(new SqlParameter("@MerchantAppUID", trans.Merchant.MerchantAppUID));
                prms.Add(new SqlParameter("@TransID", trans.TransID));
                prms.Add(new SqlParameter("@EndUserIP", trans.CustomerIP));


                /* IMPORTANT NOTE!!! -- transactiondetail will ONLY be inserted if there is data in custom fields, iovation, or maxmind */

                //custom fields
                StringBuilder sb = new StringBuilder();
                sb.Append(trans.CustomInfo4.Trim());
                sb.Append(trans.CustomInfo5.Trim());
                sb.Append(trans.CustomInfo6.Trim());
                sb.Append(trans.CustomInfo7.Trim());
                sb.Append(trans.CustomInfo8.Trim());
                sb.Append(trans.CustomInfo9.Trim());
                sb.Append(trans.CustomInfo10.Trim());
                sb.Append(trans.CustomInfo11.Trim());
                sb.Append(trans.CustomInfo12.Trim());
                sb.Append(trans.CustomInfo13.Trim());
                sb.Append(trans.CustomInfo14.Trim());
                sb.Append(trans.CustomInfo15.Trim());
                sb.Append(trans.CustomInfo16.Trim());
                sb.Append(trans.CustomInfo17.Trim());
                sb.Append(trans.CustomInfo18.Trim());
                sb.Append(trans.CustomInfo19.Trim());
                sb.Append(trans.CustomInfo20.Trim());
                sb.Append(trans.DynamicDescriptor.Trim());

                //custom fields
                if (sb.Length > 0)
                {
                    prms.Add(new SqlParameter("@CustomInfo4", trans.CustomInfo4));
                    prms.Add(new SqlParameter("@CustomInfo5", trans.CustomInfo5));
                    prms.Add(new SqlParameter("@CustomInfo6", trans.CustomInfo6));
                    prms.Add(new SqlParameter("@CustomInfo7", trans.CustomInfo7));
                    prms.Add(new SqlParameter("@CustomInfo8", trans.CustomInfo8));
                    prms.Add(new SqlParameter("@CustomInfo9", trans.CustomInfo9));
                    prms.Add(new SqlParameter("@CustomInfo10", trans.CustomInfo10));
                    prms.Add(new SqlParameter("@CustomInfo11", trans.CustomInfo11));
                    prms.Add(new SqlParameter("@CustomInfo12", trans.CustomInfo12));
                    prms.Add(new SqlParameter("@CustomInfo13", trans.CustomInfo13));
                    prms.Add(new SqlParameter("@CustomInfo14", trans.CustomInfo14));
                    prms.Add(new SqlParameter("@CustomInfo15", trans.CustomInfo15));
                    prms.Add(new SqlParameter("@CustomInfo16", trans.CustomInfo16));
                    prms.Add(new SqlParameter("@CustomInfo17", trans.CustomInfo17));
                    prms.Add(new SqlParameter("@CustomInfo18", trans.CustomInfo18));
                    prms.Add(new SqlParameter("@CustomInfo19", trans.CustomInfo19));
                    prms.Add(new SqlParameter("@CustomInfo20", trans.CustomInfo20));
                    prms.Add(new SqlParameter("@DynamicDescriptor", trans.DynamicDescriptor));

                }

                //iovation
                if (trans.IovationRequest != null && trans.IovationResponse != null)
                {
                    prms.Add(new SqlParameter("@BeginBlackbox", trans.IovationRequest.beginblackbox));
                    prms.Add(new SqlParameter("@ResultCode", DataLayer.Field2Str(trans.IovationResponse.result)));
                    prms.Add(new SqlParameter("@Reason", DataLayer.Field2Str(trans.IovationResponse.reason)));
                    prms.Add(new SqlParameter("@DeviceID", DataLayer.Field2Str(trans.IovationResponse.devicealias)));
                    //prms.Add(new SqlParameter("@EndBlackbox", DataLayer.Field2Str(trans.IovationResponse.endblackbox)));
                    //prms.Add(new SqlParameter("@ClientBlackbox", DataLayer.Field2Str(trans.IovationRequest.clientblackbox)));
                    prms.Add(new SqlParameter("@TrackingNumber", DataLayer.Field2Str(trans.IovationResponse.trackingnumber)));
                }

                //maxmind
                if (trans.MaxMindResponse != null)
                {
                    prms.Add(new SqlParameter("@mm_countryMatch", trans.MaxMindResponse.countryMatch));
                    prms.Add(new SqlParameter("@mm_countryCode", trans.MaxMindResponse.countryCode));
                    prms.Add(new SqlParameter("@mm_highRiskCountry", trans.MaxMindResponse.highRiskCountry));
                    prms.Add(new SqlParameter("@mm_distance", trans.MaxMindResponse.distance));
                    prms.Add(new SqlParameter("@mm_ip_region", trans.MaxMindResponse.ip_region));
                    prms.Add(new SqlParameter("@mm_ip_city", trans.MaxMindResponse.ip_city));
                    prms.Add(new SqlParameter("@mm_ip_latitude", trans.MaxMindResponse.ip_latitude));
                    prms.Add(new SqlParameter("@mm_ip_longitude", trans.MaxMindResponse.ip_longitude));
                    prms.Add(new SqlParameter("@mm_ip_isp", trans.MaxMindResponse.ip_isp));
                    prms.Add(new SqlParameter("@mm_ip_org", trans.MaxMindResponse.ip_org));
                    prms.Add(new SqlParameter("@mm_anonymousProxy", trans.MaxMindResponse.anonymousProxy));
                    prms.Add(new SqlParameter("@mm_proxyScore", trans.MaxMindResponse.proxyScore));
                    prms.Add(new SqlParameter("@mm_isTransProxy", trans.MaxMindResponse.isTransProxy));
                    prms.Add(new SqlParameter("@mm_freeMail", trans.MaxMindResponse.freeMail));
                    prms.Add(new SqlParameter("@mm_carderEmail", trans.MaxMindResponse.carderEmail));
                    prms.Add(new SqlParameter("@mm_highRiskUsername", trans.MaxMindResponse.highRiskUsername));
                    prms.Add(new SqlParameter("@mm_highRiskPassword", trans.MaxMindResponse.highRiskPassword));
                    prms.Add(new SqlParameter("@mm_binMatch", trans.MaxMindResponse.binMatch));
                    prms.Add(new SqlParameter("@mm_binCountry", trans.MaxMindResponse.binCountry));
                    prms.Add(new SqlParameter("@mm_binNameMatch", trans.MaxMindResponse.binNameMatch));
                    prms.Add(new SqlParameter("@mm_binName", trans.MaxMindResponse.binName));
                    prms.Add(new SqlParameter("@mm_binPhoneMatch", trans.MaxMindResponse.binPhoneMatch));
                    prms.Add(new SqlParameter("@mm_binPhone", trans.MaxMindResponse.binPhone));
                    prms.Add(new SqlParameter("@mm_custPhoneInBillingLoc", trans.MaxMindResponse.custPhoneInBillingLoc));
                    prms.Add(new SqlParameter("@mm_shipForward", trans.MaxMindResponse.shipForward));
                    prms.Add(new SqlParameter("@mm_cityPostalMatch", trans.MaxMindResponse.cityPostalMatch));
                    prms.Add(new SqlParameter("@mm_shipCityPostalMatch", trans.MaxMindResponse.shipCityPostalMatch));
                    prms.Add(new SqlParameter("@mm_score", trans.MaxMindResponse.score));
                    prms.Add(new SqlParameter("@mm_explanation", trans.MaxMindResponse.explanation));
                    prms.Add(new SqlParameter("@mm_riskScore", trans.MaxMindResponse.riskScore));
                    prms.Add(new SqlParameter("@mm_maxmindID", trans.MaxMindResponse.maxmindID));
                    prms.Add(new SqlParameter("@mm_response", trans.MaxMindResponse.mmResponse));
                    prms.Add(new SqlParameter("@ErrorLog", trans.MaxMindResponse.err));
                }

                /* IMPORTANT NOTE!!! -- transactiondetail will ONLY be inserted if there is data in custom fields, iovation, or maxmind */
                if (prms.Count > 4)
                {
                    DataLayer.AppendParamters(cmd, prms);
                    int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                    if (rows > 0)
                    {
                        perform = true;
                    }
                }
                else
                    perform = true;

            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool AddRecurringTransaction(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Insert_Recurring";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prm = new SqlParameter("@Recur_ID", -1);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prms.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                prms.Add(new SqlParameter("@TransTypeID", trans.TransTypeID));
                prms.Add(new SqlParameter("@CustomerID", trans.CustomerID));
                prms.Add(new SqlParameter("@Name", trans.CustomerName));
                prms.Add(new SqlParameter("@BillingFirstName", trans.BillingFirstName));
                prms.Add(new SqlParameter("@BillingLastName", trans.BillingLastName));
                prms.Add(new SqlParameter("@BillingAddress", trans.BillingAddress));
                prms.Add(new SqlParameter("@BillingCity", trans.BillingCity));
                prms.Add(new SqlParameter("@BillingState", trans.BillingState));
                prms.Add(new SqlParameter("@BillingZip", trans.BillingZip));
                prms.Add(new SqlParameter("@BillingEmail", trans.BillingEmail));
                prms.Add(new SqlParameter("@BillingPhone", trans.BillingPhone));
                prms.Add(new SqlParameter("@BillingFax", trans.BillingFax));
                prms.Add(new SqlParameter("@BillingCountry", trans.BillingCountry));

                prms.Add(new SqlParameter("@ShippingFirstName", trans.ShippingFirstName));
                prms.Add(new SqlParameter("@ShippingLastName", trans.ShippingLastName));
                prms.Add(new SqlParameter("@ShippingAddress", trans.ShippingAddress));
                prms.Add(new SqlParameter("@ShippingCity", trans.ShippingCity));
                prms.Add(new SqlParameter("@ShippingState", trans.ShippingState));
                prms.Add(new SqlParameter("@ShippingZip", trans.ShippingZip));
                prms.Add(new SqlParameter("@ShippingCountry", trans.ShippingCountry));

                prms.Add(new SqlParameter("@SequenceNo", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@Memo", trans.PaymentMemo));
                prms.Add(new SqlParameter("@CCNum", trans.CardNumber));
                prms.Add(new SqlParameter("@ExpMMYY", trans.CardExpDateMMYY));
                prms.Add(new SqlParameter("@AVSAddress", trans.BillingAddress));
                prms.Add(new SqlParameter("@AVSZipCode", trans.BillingZip));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@OccurID", trans.Schedule.OccurenceOption));

                if (trans.Schedule.MontlyOption == MontlyOptions.None)
                    prms.Add(new SqlParameter("@MonthlyOption", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthlyOption", trans.Schedule.MontlyOption));

                if (trans.Schedule.DayOfMonthOption == DayOfMonthOptions.None)
                    prms.Add(new SqlParameter("@DayNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@DayNum", trans.Schedule.DayOfMonthOption));

                if (trans.Schedule.MonthOfYearOption == MonthOfYearOptions.None)
                    prms.Add(new SqlParameter("@MonthNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthNum", trans.Schedule.MonthOfYearOption));

                if (trans.Schedule.WeekdayOption == WeekdayOptions.None)
                    prms.Add(new SqlParameter("@WeekDay", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekDay", trans.Schedule.WeekdayOption));

                if (trans.Schedule.WeekOption == WeekOptions.None)
                    prms.Add(new SqlParameter("@WeekNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekNum", trans.Schedule.WeekOption));

                prms.Add(new SqlParameter("@StartDate", trans.Schedule.StartDate));


                if (trans.Schedule.EndDate != null && trans.Schedule.EndDate != string.Empty)
                {
                    if (DataHandler.IsDate(trans.Schedule.EndDate))
                    {
                        DateTime enddate = Convert.ToDateTime(trans.Schedule.EndDate);

                        if (enddate > System.Data.SqlTypes.SqlDateTime.MinValue)
                            prms.Add(new SqlParameter("@Enddate", trans.Schedule.EndDate));
                    }
                    else
                    {
                        prms.Add(new SqlParameter("@Enddate", System.DBNull.Value));
                    }
                }
                else
                {
                    prms.Add(new SqlParameter("@Enddate", System.DBNull.Value));
                }

                prms.Add(new SqlParameter("@IsEndDate", trans.Schedule.IsEndDate));


                prms.Add(new SqlParameter("@ScheduleDate", trans.Schedule.ScheduleDate));
                prms.Add(new SqlParameter("@IsEnabled", trans.Schedule.IsEnabled));
                prms.Add(new SqlParameter("@Description", trans.Schedule.ScheduleDescription));

                prms.Add(new SqlParameter("@ClerkID", trans.ClerkID));
                prms.Add(new SqlParameter("@CustomInfo1", trans.CustomInfo1));
                prms.Add(new SqlParameter("@CustomInfo2", trans.CustomInfo2));
                prms.Add(new SqlParameter("@CustomInfo3", trans.CustomInfo3));
                prms.Add(new SqlParameter("@CustomInfo4", trans.CustomInfo4));
                prms.Add(new SqlParameter("@CustomInfo5", trans.CustomInfo5));
                prms.Add(new SqlParameter("@CustomInfo6", trans.CustomInfo6));
                prms.Add(new SqlParameter("@CustomInfo7", trans.CustomInfo7));
                prms.Add(new SqlParameter("@CustomInfo8", trans.CustomInfo8));
                prms.Add(new SqlParameter("@CustomInfo9", trans.CustomInfo9));
                prms.Add(new SqlParameter("@CustomInfo10", trans.CustomInfo10));
                prms.Add(new SqlParameter("@CustomInfo11", trans.CustomInfo11));
                prms.Add(new SqlParameter("@CustomInfo12", trans.CustomInfo12));
                prms.Add(new SqlParameter("@CustomInfo13", trans.CustomInfo13));
                prms.Add(new SqlParameter("@CustomInfo14", trans.CustomInfo14));
                prms.Add(new SqlParameter("@CustomInfo15", trans.CustomInfo15));
                prms.Add(new SqlParameter("@CustomInfo16", trans.CustomInfo16));
                prms.Add(new SqlParameter("@CustomInfo17", trans.CustomInfo17));
                prms.Add(new SqlParameter("@CustomInfo18", trans.CustomInfo18));
                prms.Add(new SqlParameter("@CustomInfo19", trans.CustomInfo19));
                prms.Add(new SqlParameter("@CustomInfo20", trans.CustomInfo20));


                prms.Add(new SqlParameter("@UserCreated", trans.UserCreated));
                prms.Add(new SqlParameter("@PurchaseCode", trans.PurchaseCode));
                prms.Add(new SqlParameter("@TaxAmount", trans.TaxAmount));
                prms.Add(new SqlParameter("@TaxIndicator", trans.TaxIndicator));
                prms.Add(new SqlParameter("@ProductDesc", trans.ProductDesc));
                prms.Add(new SqlParameter("@FreightAmount", trans.FreightAmount));

                prms.Add(new SqlParameter("@NumOfInstallments", trans.Schedule.NumOfInstallments));

                //DM-4100
                prms.Add(new SqlParameter("@SubscriptionAmtFixed", trans.Schedule.SubscriptionAmtFixed));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                {
                    trans.TransactionResponse.RecurID = cmd.Parameters["@Recur_ID"].Value.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.RecurID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateRecurringStatus(long MerchantID, int RecurID, bool IsEnabled)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "sp_Update_Recurring_Status";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@RecurID", RecurID));
                cmd.Parameters.Add(new SqlParameter("@IsEnabled", IsEnabled));

                perform = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB()) > 0 ? true : false;

            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public void UpdateRecurringLogForSuccessfulTransaction(int RecurID, long OriginalTransID)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateRecurringLogForSuccessfulTransaction";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Recur_ID", RecurID));
                cmd.Parameters.Add(new SqlParameter("@OriginalTransID", OriginalTransID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
        }

        public bool UpdateRecurringSchedule(long MerchantID, int RecurID, DateTime NextScheduleDate)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "sp_Recurring_UpdateDuePaymentsSchedule";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@RecurID", RecurID));
                cmd.Parameters.Add(new SqlParameter("@NextScheduleDate", NextScheduleDate));

                perform = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB()) > 0 ? true : false;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public string GetNextScheduleDate(Schedule schedule)
        {
            return null;
        }

        public DataSet GetCCRecurringTransaction(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRecurring";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());


        }

        public CreditCardTransaction GetCCRecurringTransaction(string MerchantID, long TransID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRecurring";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@Recur_ID", TransID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
            CreditCardTransaction trans = null;

            if (dr.Read())
            {
                trans = new CreditCardTransaction();
                trans.Schedule = new Schedule();

                trans.UID = dr["UID"].ToString();
                trans.TransID = DataLayer.Field2Long(dr["Recur_ID"]);
                trans.MerchantUID = dr["MerchantAppUID"].ToString();
                trans.MerchantID = dr["MerchantID"].ToString();
                trans.MerchantName = dr["MerchantName"].ToString();
                trans.CustomerID = dr["CustomerID"].ToString();
                trans.CustomerName = dr["Name"].ToString();
                trans.BillingFirstName = dr["BillingFirstName"].ToString();
                trans.BillingLastName = dr["BillingLastName"].ToString();
                trans.BillingAddress = dr["BillingAddress"].ToString();
                trans.BillingCity = dr["BillingCity"].ToString();
                trans.BillingState = dr["BillingState"].ToString();
                trans.BillingZip = dr["BillingZip"].ToString();
                trans.BillingPhone = dr["BillingPhone"].ToString();
                trans.BillingFax = dr["BillingFax"].ToString();
                trans.BillingEmail = dr["BillingEmail"].ToString();
                trans.BillingCountry = dr["BillingCountry"].ToString();
                trans.ReferenceNumber = dr["SequenceNo"].ToString();
                trans.CardNumber = dr["CCnum"].ToString();
                trans.CardNumberMask = dr["CCNumMask"].ToString();
                trans.CardExpDateMMYY = dr["ExpMMYY"].ToString();
                trans.BillingAddress = dr["AVSAddress"].ToString();
                trans.BillingZip = dr["AVSZipCode"].ToString();
                trans.Amount = DataLayer.Field2Dec(dr["Amount"]);
                trans.Description = dr["Description"].ToString();
                trans.SequenceNo = dr["SequenceNo"].ToString();
                trans.ClerkID = dr["ClerkID"].ToString();
                trans.CustomInfo1 = dr["CustomInfo1"].ToString();
                trans.CustomInfo2 = dr["CustomInfo2"].ToString();
                trans.CustomInfo3 = dr["CustomInfo3"].ToString();
                trans.CustomInfo4 = dr["CustomInfo4"].ToString();
                trans.CustomInfo5 = dr["CustomInfo5"].ToString();
                trans.CustomInfo6 = dr["CustomInfo6"].ToString();
                trans.CustomInfo7 = dr["CustomInfo7"].ToString();
                trans.CustomInfo8 = dr["CustomInfo8"].ToString();
                trans.CustomInfo9 = dr["CustomInfo9"].ToString();
                trans.CustomInfo10 = dr["CustomInfo10"].ToString();
                trans.CustomInfo11 = dr["CustomInfo11"].ToString();
                trans.CustomInfo12 = dr["CustomInfo12"].ToString();
                trans.CustomInfo13 = dr["CustomInfo13"].ToString();
                trans.CustomInfo14 = dr["CustomInfo14"].ToString();
                trans.CustomInfo15 = dr["CustomInfo15"].ToString();
                trans.CustomInfo16 = dr["CustomInfo16"].ToString();
                trans.CustomInfo17 = dr["CustomInfo17"].ToString();
                trans.CustomInfo18 = dr["CustomInfo18"].ToString();
                trans.CustomInfo19 = dr["CustomInfo19"].ToString();
                trans.CustomInfo20 = dr["CustomInfo20"].ToString();


                trans.TransTypeID = (TransTypeID)dr["TransTypeID"];

                trans.Schedule.ScheduleDescription = dr["Description"].ToString();
                trans.Schedule.StartDate = dr["StartDate"].ToString();
                trans.Schedule.EndDate = dr["EndDate"].ToString();
                trans.Schedule.IsEnabled = DataLayer.Field2Bool(dr["IsEnabled"]);
                trans.Schedule.IsEndDate = DataLayer.Field2Bool(dr["IsEndDate"]);
                trans.Schedule.ScheduleDate = dr["ScheduleDate"].ToString();

                if (dr["OccurID"] != DBNull.Value)
                    trans.Schedule.OccurenceOption = (OccurenceOptions)dr["OccurID"];

                if (dr["MonthlyOption"] != DBNull.Value)
                    trans.Schedule.MontlyOption = (MontlyOptions)dr["MonthlyOption"];

                if (dr["WeekNum"] != DBNull.Value)
                    trans.Schedule.WeekOption = (WeekOptions)dr["WeekNum"];

                if (dr["WeekDay"] != DBNull.Value)
                    trans.Schedule.WeekdayOption = (WeekdayOptions)dr["WeekDay"];

                if (dr["DayNum"] != DBNull.Value)
                    trans.Schedule.DayOfMonthOption = (DayOfMonthOptions)dr["DayNum"];

                if (dr["MonthNum"] != DBNull.Value)
                    trans.Schedule.MonthOfYearOption = (MonthOfYearOptions)dr["MonthNum"];

                if (dr["NumOfInstallments"] != DBNull.Value)
                    trans.Schedule.NumOfInstallments = CommonUtility.Util.if_i(dr["NumOfInstallments"], 0);


                trans.ShippingFirstName = dr["ShippingFirstName"].ToString();
                trans.ShippingLastName = dr["ShippingLastName"].ToString();
                trans.ShippingAddress = dr["ShippingAddress1"].ToString();
                trans.ShippingCity = dr["ShippingCity"].ToString();
                trans.ShippingState = dr["ShippingState"].ToString();
                trans.ShippingZip = dr["ShippingZip"].ToString();
                trans.ShippingCountry = dr["ShippingCountry"].ToString();


                trans.PostedDate = DataLayer.Field2Date(dr["DateCreated"]);
                trans.UserCreated = dr["UserCreated"].ToString();
                trans.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                trans.UserUpdated = dr["UserUpdated"].ToString();
                trans.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);

                trans.PurchaseCode = dr["PurchaseCode"].ToString();
                trans.TaxAmount = DataLayer.Field2Dec(dr["TaxAmount"]).ToString("##0.00");
                trans.TaxIndicator = dr["TaxIndicator"].ToString();
                trans.ProductDesc = dr["ProductDesc"].ToString();
                trans.FreightAmount = DataLayer.Field2Dec(dr["FreightAmount"]).ToString("##0.00");
                trans.PaymentTokenID = DataLayer.Field2Long(dr["PaymentTokenID"]);

                //DM-4100
                trans.Schedule.SubscriptionAmtFixed = DataLayer.Field2Bool(dr["SubscriptionAmtFixed"]);
            }

            dr.Close();
            return trans;
        }

        public DataTable GetScheduleRecurringPayments(string date)
        {
            SqlCommand cmd = new SqlCommand();
            //Ani: For testing using zsp
            //cmd.CommandText = "zsp_Recurring_GetDuePayments";
            cmd.CommandText = "sp_Recurring_GetDuePayments";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RunDate", date);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

            return dt;
        }

        public DataTable GetDeclinedRecurringTransactions()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Recurring_GetDeclinedRecurTransactions";
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = null;

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

            return dt;
        }

        public long AddRecurringLogItem(CreditCardTransaction trans)
        {
            if (trans.RecurID < 1) { return long.MinValue; }
            if (trans.TransTypeID != TransTypeID.CCCharge) { return long.MinValue; }
            if (trans.TransactionResponse == null)
            {
                return -1; //we should log this error!
            }

            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "sp_InsertRecurringLog";
                    cmd.CommandType = CommandType.StoredProcedure;


                    if (trans.RecurringPaymentRetry != null)
                    {   //for decline recycler
                        cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                        cmd.Parameters.Add(new SqlParameter("@Recur_ID", trans.RecurringPaymentRetry.Recur_ID));
                        cmd.Parameters.Add(new SqlParameter("@StatusID", trans.TransactionResponse.StatusID));
                        cmd.Parameters.Add(new SqlParameter("@ResponseCode", trans.TransactionResponse.ResponseCode));
                        cmd.Parameters.Add(new SqlParameter("@OriginalAmount", trans.Amount));
                        cmd.Parameters.Add(new SqlParameter("@OriginalTransID", trans.RecurringPaymentRetry.OriginalTransID));
                        cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                        cmd.Parameters.Add(new SqlParameter("@TransDate", trans.RecurringPaymentRetry.TransDate));
                        cmd.Parameters.Add(new SqlParameter("@BillRetryID", trans.RecurringPaymentRetry.BillRetryId));
                    }
                    else
                    {   //for regular recurring payment processing
                        cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                        cmd.Parameters.Add(new SqlParameter("@Recur_ID", trans.RecurID));
                        cmd.Parameters.Add(new SqlParameter("@StatusID", trans.TransactionResponse.StatusID));
                        cmd.Parameters.Add(new SqlParameter("@ResponseCode", trans.TransactionResponse.ResponseCode));
                        cmd.Parameters.Add(new SqlParameter("@OriginalAmount", trans.Amount));
                        cmd.Parameters.Add(new SqlParameter("@OriginalTransID", trans.TransID));
                        cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                        cmd.Parameters.Add(new SqlParameter("@TransDate", DateTime.Now));
                    }

                    using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                    {
                        try
                        {
                            if (reader.Read())
                            {
                                return DataLayer.Field2Long(reader["RecurringLogID"].ToString());
                            }
                        }
                        finally
                        {
                            if (reader != null)
                            {
                                reader.Close();
                            }
                        }
                    }
                }

                return long.MinValue;
            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }

        public void UpdateRecurringLogFinalRetryDate(int recur_id, long originalTransID)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "sp_UpdateRecurringLogFinalRetryDate";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@Recur_ID", recur_id));
                    cmd.Parameters.Add(new SqlParameter("@OriginalTransID", originalTransID));

                    DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                }
            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }

        public void IsDuplicateTrans(CreditCardTransaction trans, FXPRule rule, bool billing)
        {
            string response = null;

            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                int dupThreshold;

                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && int.TryParse(rule.Threshold.ToString(), out dupThreshold)
                    && dupThreshold > 0)
                {
                    response = this.UpdateDuplicateTrans(trans, dupThreshold, billing);
                }
            }

            trans.SetFXPResponse(rule.FilterKey, response);
        }

        private string UpdateDuplicateTrans(CreditCardTransaction trans, int dupThreshold, bool billing)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckDuplicateTrans";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
            cmd.Parameters.Add(new SqlParameter("@DuplicateThreshold", dupThreshold));
            cmd.Parameters.Add(new SqlParameter("@CheckBilling", billing));

            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
        }


        #endregion

        public bool UpdateTransactionRelease(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionRelease";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@StatusID", Convert.ToInt32(PaymentXP.BusinessObjects.Constant.RESULT_SUCCESS))); // force this to success

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }
        /// <summary>
        /// Fady Massoud
        /// 11/21/2019
        /// VPR Refund Reversal
        /// </summary>
        /// <param name="trans"></param>
        /// <returns></returns>
        public bool UpdateTransactionRefundReversal(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionRefundReversal";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@VoidDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                cmd.Parameters.Add(new SqlParameter("@VoidBy", trans.VoidedByUser + " CC Refund Reversal"));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateTransactionVoid(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionVoid";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@VoidDate", trans.VoidDate));
                cmd.Parameters.Add(new SqlParameter("@VoidBy", trans.VoidedByUser));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool AddFraudXPTransaction(Transaction trans, FraudXPEmailTo emailTo, long autoReviewId)
        {
            return AddFraudXPTransaction(trans, emailTo, autoReviewId, FraudXPPaymentType.CC, false, false);
        }

        public bool AddFraudXPTransaction(Transaction trans, FraudXPEmailTo emailTo, long autoReviewId, FraudXPPaymentType pType)
        {
            return AddFraudXPTransaction(trans, emailTo, autoReviewId, pType, false, false);
        }

        public bool AddFraudXPTransaction(Transaction trans, FraudXPEmailTo emailTo, long autoReviewId, FraudXPPaymentType pType, bool canOverride, bool transApproved)
        {
            bool perform = false;

            if (trans != null && trans.TransID > 0)
            {
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_InsertFraudXPTransactions";
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter prm = new SqlParameter();

                    cmd.Parameters.AddWithValue("@TransID", trans.TransID);
                    cmd.Parameters.AddWithValue("@ReleasedBy", trans.ReleasedBy);
                    cmd.Parameters.AddWithValue("@EmailToFlag", emailTo.GetHashCode());
                    cmd.Parameters.AddWithValue("@PaymentTypeID", pType.GetHashCode());

                    if (trans.ReleaseDate.Equals(DateTime.MinValue))
                        cmd.Parameters.AddWithValue("@ReleasedDate", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@ReleasedDate", trans.ReleaseDate);

                    if (trans.PostedDate.Equals(DateTime.MinValue) || transApproved)
                        cmd.Parameters.AddWithValue("@SuspendedDate", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@SuspendedDate", trans.PostedDate);

                    if (autoReviewId > 0)
                        cmd.Parameters.AddWithValue("@AutoReviewID", autoReviewId);

                    cmd.Parameters.AddWithValue("@CanOverride", canOverride);

                    int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                    perform = rows > 0;
                }
                catch (SqlException)
                {
                    // at this point, the insertion into FraudXPTransaction failed. 
                }
            }

            return perform;
        }

        public void GetFraudXPDetails(CreditCardTransaction trans)
        {
            if (trans != null && trans.TransID > 0)
            {
                ArrayList prms = new ArrayList();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectTransactionAdditional";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter();

                prms.Add(new SqlParameter("@TransID", trans.TransID));
                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));

                DataLayer.AppendParamters(cmd, prms);

                using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                {
                    if (rdr.Read())
                    {
                        trans.ReleasedBy = CommonUtility.Util.if_i(rdr["ReleasedBy"], 0);
                        trans.ReleasedByUser = rdr["ReleasedByUser"].ToString();
                        trans.ReleaseDate = CommonUtility.Util.if_d(rdr["ReleasedDate"], DateTime.MinValue);
                        trans.SuspendedDate = CommonUtility.Util.if_d(rdr["SuspendedDate"], DateTime.MinValue);
                        trans.FraudXPUserEmail = (FraudXPEmailTo)CommonUtility.Util.if_i(rdr["EmailToFlag"], 0);
                    }

                    rdr.Close();
                }
            }
        }

        public void LogFraudXPResponse(Transaction trans)
        {
            foreach (FXPRuleSet fxpRuleSet in trans.Merchant.FXPRuleSets)
            {
                if (fxpRuleSet.Enabled && fxpRuleSet.FilterHit)
                    LogFXPTransactionResponse(trans, fxpRuleSet);
            }
        }

        private void LogFXPTransactionResponse(Transaction trans, FXPRuleSet fxp)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertFXPTransactionResponse";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TransactionID", trans.TransID);
            cmd.Parameters.AddWithValue("@FilterID", fxp.FXPRules[0].FilterID);
            cmd.Parameters.AddWithValue("@FilterDelay", fxp.FXPRules[0].FilterDelay);

            if (fxp.FXPRules[0].Filter == FilterType.CardNumberWhiteList)
            {
                //special logic for card white list. if a card is white listed
                //then set the statusid (action) to 0 and if it isn't white listed
                //set statusid to 19. keep in mind we're not actually setting the
                //transaction to decline as defined by 19, we're just logging 
                //the FXP Transaction Reponse/history for this transaction
                if (fxp.FilterHit)
                    cmd.Parameters.AddWithValue("@StatusID", fxp.Action);
                else
                    cmd.Parameters.AddWithValue("@StatusID", 19);
            }
            else
            {
                if (fxp.FilterHit)
                    cmd.Parameters.AddWithValue("@StatusID", fxp.Action);
                else
                    cmd.Parameters.AddWithValue("@StatusID", 0);
            }

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }

        public string GetFraudXPTransResponse(long transId)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectFXPTransResponse";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TransId", transId);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (rdr.Read())
                    sb.AppendLine("- " + rdr["DeclineDesc"].ToString());

                rdr.Close();
            }

            return sb.ToString();
        }

        #region Platform Specific Decline, AVS, CVV Mapping Codes

        private static Dictionary<string, Dictionary<string, string>> _PlatformDeclineCodes;

        public static Dictionary<string, Dictionary<string, string>> PlatformDeclineCodes
        {
            get
            {
                if (_PlatformDeclineCodes == null || _PlatformDeclineCodes.Count == 0)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_SelectMappedDeclinedCodes";
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
                    _PlatformDeclineCodes = new Dictionary<string, Dictionary<string, string>>();

                    while (dr.Read())
                    {
                        string platformKey = dr["PlatformUID"].ToString();
                        string platformCode = dr["Code"].ToString().Trim();
                        string genCode = dr["GenericCode"].ToString().Trim();

                        if (_PlatformDeclineCodes.ContainsKey(platformKey))
                        {
                            //add platform specific avs reponse to generic avs code mapping
                            if (!_PlatformDeclineCodes[platformKey].ContainsKey(platformCode))
                                _PlatformDeclineCodes[platformKey].Add(platformCode, genCode);
                        }
                        else
                        {
                            //create new dictionary for AVS mappings [key = platform avs response code, value = generic avs code]
                            Dictionary<string, string> platformDeclineCodes = new Dictionary<string, string>();
                            platformDeclineCodes.Add(platformCode, genCode);

                            _PlatformDeclineCodes.Add(platformKey, platformDeclineCodes);
                        }
                    }

                    dr.Close();
                }

                return _PlatformDeclineCodes;
            }
        }

        /// <summary>
        /// dictionary of type dictionary<string = platform AVS code, string = generic AVS code> where the 
        /// key is the platform UID and the value is a dictionary of mapped platform specific AVS codes
        /// to generic AVS codes predefined by meritus
        /// </summary>
        private static Dictionary<string, Dictionary<string, string>> _AVSDeclineCodes;

        public static Dictionary<string, Dictionary<string, string>> AVSMappedCodes
        {
            get
            {
                if (_AVSDeclineCodes == null || _AVSDeclineCodes.Count == 0)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_SelectMappedAVSCodes";
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
                    _AVSDeclineCodes = new Dictionary<string, Dictionary<string, string>>();

                    while (dr.Read())
                    {
                        string platformKey = dr["PlatformUID"].ToString();
                        string platformCode = dr["Code"].ToString().Trim();
                        string genCode = dr["GenericCode"].ToString().Trim();

                        if (_AVSDeclineCodes.ContainsKey(platformKey))
                        {
                            //add platform specific avs reponse to generic avs code mapping
                            if (!_AVSDeclineCodes[platformKey].ContainsKey(platformCode))
                                _AVSDeclineCodes[platformKey].Add(platformCode, genCode);
                        }
                        else
                        {
                            //create new dictionary for AVS mappings [key = platform avs response code, value = generic avs code]
                            Dictionary<string, string> platformAVSCodes = new Dictionary<string, string>();
                            platformAVSCodes.Add(platformCode, genCode);

                            _AVSDeclineCodes.Add(platformKey, platformAVSCodes);
                        }
                    }

                    dr.Close();

                }

                return _AVSDeclineCodes;
            }
        }

        /// <summary>
        /// dictionary of type dictionary<string = platform CVV2 code, string = generic CVV2 code> where the 
        /// key is the platform UID and the value is a dictionary of mapped platform specific CVV2 codes
        /// to generic CVV2 codes predefined by meritus
        /// </summary>
        private static Dictionary<string, Dictionary<string, string>> _CVV2DeclineCodes;

        public static Dictionary<string, Dictionary<string, string>> CVV2MappedCodes
        {
            get
            {
                if (_CVV2DeclineCodes == null || _CVV2DeclineCodes.Count == 0)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_SelectMappedCVVCodes";
                    cmd.CommandType = CommandType.StoredProcedure;

                    _CVV2DeclineCodes = new Dictionary<string, Dictionary<string, string>>();

                    using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                    {
                        while (dr.Read())
                        {
                            string platformKey = dr["PlatformUID"].ToString();
                            string platformCode = dr["Code"].ToString().Trim();
                            string genCode = dr["GenericCode"].ToString().Trim();

                            if (_CVV2DeclineCodes.ContainsKey(platformKey))
                            {
                                //add platform specific cvv2 reponse to generic cvv2 code mapping
                                if (!_CVV2DeclineCodes[platformKey].ContainsKey(platformCode))
                                    _CVV2DeclineCodes[platformKey].Add(platformCode, genCode);
                            }
                            else
                            {
                                //create new dictionary for CVV mappings [key = platform cvv2 response code, value = generic cvv code]
                                Dictionary<string, string> platformCVVCodes = new Dictionary<string, string>();
                                platformCVVCodes.Add(platformCode, genCode);

                                _CVV2DeclineCodes.Add(platformKey, platformCVVCodes);
                            }
                        }

                        dr.Close();
                    }
                }

                return _CVV2DeclineCodes;
            }
        }

        #endregion

        public bool UpdateTransactionLevelData(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateTransactionLevelData";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", trans.MerchantUID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));
                cmd.Parameters.Add(new SqlParameter("@ReferenceNumber", trans.ReferenceNumber));
                cmd.Parameters.Add(new SqlParameter("@TaxAmount", trans.TaxAmount));
                cmd.Parameters.Add(new SqlParameter("@AlternateTaxAmount", trans.AlternateTaxAmount));
                cmd.Parameters.Add(new SqlParameter("@ShipToPostalCode", trans.ShipToPostalCode));
                cmd.Parameters.Add(new SqlParameter("@ShipToCountryCode", trans.ShipToCountryCode));
                cmd.Parameters.Add(new SqlParameter("@ShipFromPostalCode", trans.ShipFromPostalCode));
                cmd.Parameters.Add(new SqlParameter("@FreightAmount", trans.FreightAmount));
                cmd.Parameters.Add(new SqlParameter("@DiscountAmount", trans.DiscountAmount));
                cmd.Parameters.Add(new SqlParameter("@DutyAmount", trans.DutyAmount));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }


        public bool IsValidDescriptor(string MerchantID, string Descriptor)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_CheckValidDescriptor";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@Descriptor", Descriptor));

                if (CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0) > 0)
                {
                    perform = true;
                }

            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;

        }


        public List<TransactionItem> GetTransactionItemslist(long TransID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTransactionItems";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@TransID", TransID);

            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            List<TransactionItem> items = new List<TransactionItem>();
            DataTable dt = new DataTable();

            while (dr.Read())
            {
                items.Add(FillTransactionItem(dr));
            }

            dr.Close();

            return items;
        }


        public TransactionItem FillTransactionItem(SqlDataReader dr)
        {
            TransactionItem ti = null;

            if (dr != null)
            {
                ti = new TransactionItem();

                ti.UID = dr["UID"].ToString();
                ti.ID = Convert.ToInt32(dr["ID"]);
                ti.TransID = Convert.ToInt32(dr["TransID"]);
                ti.Name = dr["Name"].ToString();
                ti.ProductCode = dr["ProductCode"].ToString();
                ti.Description = dr["Description"].ToString();
                ti.UnitCost = Convert.ToDecimal(dr["UnitCost"]);
                ti.Quantity = Convert.ToInt32(dr["Quantity"]);
                ti.CommodityCode = dr["CommodityCode"].ToString();
                ti.UnitOfMeasure = dr["UnitOfMeasure"].ToString();
                ti.TotalAmount = Convert.ToDecimal(CommonUtility.Util.if_s(dr["TotalAmount"], "0"));
                ti.TaxAmount = Convert.ToDecimal(CommonUtility.Util.if_s(dr["TaxAmount"], "0"));
                ti.TaxRate = Convert.ToDecimal(CommonUtility.Util.if_s(dr["TaxRate"], "0"));
            }

            return ti;
        }


        public bool IsValidPurchaseCard(Hashtable prms)
        {
            bool isPurchaseCard = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_IsPurchaseCard";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                isPurchaseCard = CommonUtility.Util.if_b(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB()), isPurchaseCard);

            }
            catch (SqlException exc)
            {
                isPurchaseCard = false;
                throw exc;
            }

            return isPurchaseCard;

        }


        /// <summary>
        /// returns back 2 datatables. table 1) for single customer emails, table 2) merchant digest
        /// </summary>
        /// <param name="run_date"></param>
        /// <returns></returns>
        public static DataTable GetScheduleRecurringPayments_Notifications(DateTime run_date)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUpcomingRecurring";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@RunDate", run_date);

            DataLayer.AppendParamters(cmd, prms);
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

            return dt;
        }


        /// <summary>
        /// Overrides (approves) credit card transactions that were bank approved but declined by FraudXP
        /// </summary>
        /// <param name="zID">Zeus merchant ID</param>
        /// <param name="transID">Credit Card transaction ID</param>
        /// <param name="userID">User ID that initiated the override</param>
        /// <returns></returns>
        public bool OverrideDeclinedTrans(long transID, int userID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_OverrideCCTrans";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TransID", transID);
            cmd.Parameters.AddWithValue("@OverrideDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@UserID", userID);

            int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return (rows > 0);
        }


        /// <summary>
        /// check if the credit card transaction exceeds monthly amount
        /// </summary>
        /// <param name="trans">Credit Card transaction</param>
        /// <param name="rule">Monthly Trans Amount rule</param>
        /// <returns></returns>
        public void MonthlyAmountLimitExceeded(CreditCardTransaction trans, FXPRule rule)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && CommonUtility.Util.if_dec(rule.Threshold, 0) > 0)
                {
                    this.CheckMonthlyLimits(trans, true, rule.Threshold);
                }
                else if (trans.FXPResponse.ContainsKey(rule.FilterKey))
                {
                    return;
                }
                else
                {
                    trans.SetFXPResponse(rule.FilterKey, null);
                }
            }
            else
            {
                trans.SetFXPResponse(rule.FilterKey, null);
            }
        }
        //PXP-2694
        /// <summary>
        /// check If user charges credit card over  transactions in last 24 hours : exceeds 
        /// </summary>
        /// <param name="trans">Credit Card transaction</param>
        /// <param name="rule">Digits Of CC Match rule</param>
        /// <returns></returns>
        public void DigitsOfCCMatchCountExceeded(CreditCardTransaction trans, FXPRule rule)
        {
            if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
            {
                if (!trans.FXPResponse.ContainsKey(rule.FilterKey) //only run if we do not have a response
                    && CommonUtility.Util.if_dec(rule.Threshold, 0) > 0)
                {
                    this.CheckTransactionsCountByCardNumber(trans, rule.Threshold);
                }
                else if (trans.FXPResponse.ContainsKey(rule.FilterKey))
                {
                    return;
                }
                else
                {
                    trans.SetFXPResponse(rule.FilterKey, null);
                }
            }
            else
            {
                trans.SetFXPResponse(rule.FilterKey, null);
            }
        }

        private void CheckMonthlyLimits(CreditCardTransaction trans, bool checkAmount, object threshold)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTransactionMonthlyLimits";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.Merchant.ID));
            cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

            if (checkAmount)
            {
                cmd.Parameters.Add(new SqlParameter("@ThresholdAmount", threshold));
            }

            decimal totalAmount = 0.00m;
            int totalCount = 0;

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (rdr.Read())
                {
                    decimal.TryParse(rdr[0].ToString(), out totalAmount);
                }

                rdr.Close();
            }

            totalAmount += trans.Amount;
            totalCount++;

            trans.SetFXPResponse("MonthlyTransAmt", totalAmount);
        }

        public bool CheckTurnkeyCreditAllowed(int zid, decimal creditAmt)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTurnKeyMerchantCredit";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ZID", zid);
            cmd.Parameters.AddWithValue("@CreditAmt", creditAmt);

            bool allowCredit = false;

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (rdr.Read())
                {
                    allowCredit = DataLayer.Field2Bool(rdr["AllowCredit"].ToString());
                }

                rdr.Close();
            }

            return allowCredit;
        }

        public bool CheckTurnkeyVoidAllowed(int zid, decimal voidAmt)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckTurnKeyMerchantVoid";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ZID", zid);
            cmd.Parameters.AddWithValue("@VoidAmt", voidAmt);

            bool allowVoid = false;

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (rdr.Read())
                {
                    allowVoid = DataLayer.Field2Bool(rdr["AllowVoid"].ToString());
                }

                rdr.Close();
            }

            return allowVoid;
        }

        public SqlDataReader IsExistPaymentTokenID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand("sp_G2CardValidation");

            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
            return rdr;
        }

        //abarua for PXP-8038 :-Save Credit card request and Response to DB from Webhost
        public void InsertTransactionRequestResponseData(string RequestID, string MerchantID, string RequestString)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertCCTransactionLog";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@RequestID", RequestID));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@RequestString", RequestString));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }

        public void UpdateTransactionRequestResponseData(string RequestID, string TransID, string ResponseString)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCCTransactionLog";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@RequestID", RequestID));
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                cmd.Parameters.Add(new SqlParameter("@ResponseString", ResponseString));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }

        //code changes by Chandra for PXP-10341 to add merchantid
        //Code changes by Chandra for PXP-8650
        public bool CheckBlockedCardNumber(string CardNumber, string MerchantID)
        {
            int length = CommonUtility.Util.if_i(ConfigurationManager.AppSettings["LengthtoValidate"], 6);

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_IsBlockedBin";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@CardNumber", CardNumber));
                cmd.Parameters.Add(new SqlParameter("@len", length));
                //code changes by Chandra for PXP-10341
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));

                bool istrue = CommonUtility.Util.if_b(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB()), true);

                return istrue;
            }
            catch (SqlException exc)
            {
                return false;
            }
        }

        //Start Code added for PXP-10619
        private static Dictionary<string, string> m_initiatedBy;

        public static Dictionary<string, string> GetInitiatedBy()
        {
            if (m_initiatedBy == null || m_initiatedBy.Count == 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectInitiatedBy";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
                m_initiatedBy = new Dictionary<string, string>();

                while (dr.Read())
                {
                    m_initiatedBy.Add(dr["InitiatedByDesc"].ToString(), dr["ID"].ToString());
                }

                dr.Close();
            }

            return m_initiatedBy;
        }

        private static Dictionary<string, string> m_StoredCredentialsIndicator;

        public static Dictionary<string, string> GetStoredCredentialsIndicator()
        {
            if (m_StoredCredentialsIndicator == null || m_StoredCredentialsIndicator.Count == 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectStoredCredentialsIndicator";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
                m_StoredCredentialsIndicator = new Dictionary<string, string>();

                while (dr.Read())
                {
                    m_StoredCredentialsIndicator.Add(dr["StoredCredentialsIndicatorDesc"].ToString(), dr["ID"].ToString());
                }

                dr.Close();
            }

            return m_StoredCredentialsIndicator;
        }

        private static Dictionary<string, string> m_ScheduleIndicator;

        public static Dictionary<string, string> GetScheduleIndicator()
        {
            if (m_ScheduleIndicator == null || m_ScheduleIndicator.Count == 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectScheduleIndicator";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
                m_ScheduleIndicator = new Dictionary<string, string>();

                while (dr.Read())
                {
                    m_ScheduleIndicator.Add(dr["ScheduleIndicatorDesc"].ToString(), dr["ID"].ToString());
                }

                dr.Close();
            }

            return m_ScheduleIndicator;
        }

        private static Dictionary<string, string> m_MarketSegment;

        public static Dictionary<string, string> GetMarketSegment()
        {
            if (m_MarketSegment == null || m_MarketSegment.Count == 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectMarketSegment";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
                m_MarketSegment = new Dictionary<string, string>();

                while (dr.Read())
                {
                    m_MarketSegment.Add(dr["MarketSegmentDesc"].ToString(), dr["ID"].ToString());
                }

                dr.Close();
            }

            return m_MarketSegment;
        }
        //End Code added for PXP-10619

        public string GetFirstTransIDForRecurringPayment(CreditCardTransaction trans)
        {
            ArrayList prms = new ArrayList();
            SqlCommand cmd = new SqlCommand();
            //Ani: For testing using zsp
            //cmd.CommandText = "zsp_GetFirstTransIDForRecurringPayment";
            cmd.CommandText = "sp_GetFirstTransIDForRecurringPayment";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Recur_ID", trans.RecurID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            string firstTransID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

            return firstTransID;
        }

        public bool UpdateFirstTransIDForRecurringPayment(CreditCardTransaction trans)
        {
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateFirstTransIDForRecurringPayment";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@Recur_ID", trans.RecurID));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                //Ani: For testing modified this from TransID to ResponseTransID 
                cmd.Parameters.Add(new SqlParameter("@InitialTransactionID", trans.TransactionResponse.InitialTransactionID));

                DataLayer.AppendParamters(cmd, prms); 

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (SqlException exc)
            {
                return false;
            }
        }

        public bool GetRecurringTransactionsByRecurID(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetRecurringTransactions";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@RecurringPaymentID", trans.RecurID));
                cmd.Parameters.Add(new SqlParameter("@CardNumber", trans.CardNumber));

                int rows = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB()), 0);
                if (rows > 0)
                    perform = true;

  
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
            }

            return perform;
        }

        #region " PCCSConsents"

        public bool UpdatePCCSConsent(int Id, string consentStatus, string StatusCode, bool IsRetry, int RetryCount, DateTime? DateRetryLastModified, string UpdatedBy)
        {

            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdatePCCSConsent";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
                cmd.Parameters.Add(new SqlParameter("@ConsentStatus", consentStatus));
                cmd.Parameters.Add(new SqlParameter("@HTTPStatusCode ", StatusCode));
                cmd.Parameters.Add(new SqlParameter("@IsRetry ", IsRetry));
                cmd.Parameters.Add(new SqlParameter("@RetryCount ", RetryCount));
                cmd.Parameters.Add(new SqlParameter("@DateRetryLastModified ", DateRetryLastModified));
                cmd.Parameters.Add(new SqlParameter("@UpdatedBy ", UpdatedBy));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                perform = (rows > 0) ? true : false;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }
        
        public bool UpdatePCCSConsentLog(Hashtable prms)
        {

            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdatePCCSConsentLogs";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                perform = (rows > 0) ? true : false;
            }
            catch (SqlException exc)
            {
                perform = false;
            }


            return perform;
        }

        public int AddPCCSConsentLog(Hashtable prms)
        {
            int pccsConsentLogId = 0;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertPCCSConsentLogs";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);
                SqlParameter prm = new SqlParameter("@PCCSConsentLogId", -1);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);
                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                {

                    pccsConsentLogId = CommonUtility.Util.if_i(cmd.Parameters["@PCCSConsentLogId"].Value, 0);
                }
                else
                {
                    pccsConsentLogId = -1;
                }

            }
            catch (SqlException exc)
            {
                pccsConsentLogId = -1;
            }


            return pccsConsentLogId;
        }

        public int AddPCCSConsent(Hashtable prms)
        {
            int pccsConsentId = 0;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertPCCSConsent";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);
                SqlParameter prm = new SqlParameter("@PCCSConsentID", -1);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);
                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                if (rows > 0)
                {
                    pccsConsentId = Convert.ToInt32(cmd.Parameters["@PCCSConsentID"].Value);

                }
                else
                {
                    pccsConsentId = -1;
                }

            }
            catch (SqlException exc)
            {
                pccsConsentId = -1;
            }

            return pccsConsentId;
        }

        #endregion

        public bool UpdatePCCSConsentDetailInPXPTransaction(string paymentXpTransactionId, string consentId, string consentStatus, string consentStatusMessage)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdatePCCSConsentDetailinPXPTransaction";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TransId", Convert.ToInt64(paymentXpTransactionId)));
                cmd.Parameters.Add(new SqlParameter("@ConsentId", consentId));
                cmd.Parameters.Add(new SqlParameter("@ConsentStatus", consentStatus));
                cmd.Parameters.Add(new SqlParameter("@ConsentStatusMessage", consentStatusMessage));
                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                perform = (rows > 0) ? true : false;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;

        }

        public void GetPCCSConsentID(CreditCardTransaction trans)
        {
            if (trans != null && trans.TransID > 0)
            {
                ArrayList prms = new ArrayList();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetPCCSConsent";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter();

                prms.Add(new SqlParameter("@gatewaytransactionid", trans.GatewayTrialTransID));

                DataLayer.AppendParamters(cmd, prms);

                using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                {
                    if (rdr.Read())
                    {
                        trans.ConsentId = rdr["ConsentID"].ToString();
                        //getting table primary key ID which is needed for the Update
                        trans.PCCSConsentID = DataLayer.Field2IntSafe(rdr["Id"]);
                    }

                    rdr.Close();
                }
            }
        }


        public IEnumerable<HttpRequest> GetRetryPCCSConsent()
        {
            DataTable dt = new DataTable();
            List<HttpRequest> _returnList = new List<HttpRequest>();

            using (SqlConnection con = new SqlConnection(DataLayer.ConnectStringTransDB()))
            {
                SqlCommand cmd = new SqlCommand("sp_GetPCCSConsentRetry", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    HttpRequest _request = new HttpRequest()
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        ConsentStatus = dr["ConsentStatus"].ToString(),
                        ConsentID = dr["ConsentID"].ToString(),
                        RequestJson = dr["RequestJson"].ToString(),
                        IsRetry = Convert.ToBoolean(dr["IsRetry"]),
                        RetryCount = Convert.ToInt32(dr["RetryCount"]),
                        DateRetryLastModified = (dr["DateRetryLastModified"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(dr["DateRetryLastModified"]),
                        CreatedBy = dr["CreatedBy"].ToString()
                    };

                    _returnList.Add(_request);
                }
            }


            return _returnList;
        }

        public IList<GenericListItem> GetSecretKeys()
        {
            Crypto crypto = new Crypto();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetSecretKeys";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {

                item = new GenericListItem();
                item.ItemText = crypto.Decrypt(dr["SecretKey"].ToString());
                item.ItemValue = dr["FrontendGateway"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }
    }
}
