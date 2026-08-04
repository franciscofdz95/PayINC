using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects.PayPal;
// PAYPAL BREADCRUMB
//using com.paypal.sdk.profiles;
//using com.paypal.sdk.util;
//using ASPDotNetSamples.AspNet;
using System.Configuration;
using System.Web;


namespace PaymentXP.BusinessObjects
{
    public class ProcessorPayPal : Processor, iProcessor
    {
        PayPalServerObject m_serverObject = null;
        CreditCardTransaction m_creditCardTransaction = null;

        public ProcessorPayPal(CreditCardTransaction transaction)
            : base(transaction)
        {
            m_serverObject = new PayPalServerObject();
            this.m_creditCardTransaction = transaction;
        }


        public ResponseCC AuthOrder()
        {
            ResponseCC obj = null;

            // PAYPAL BREADCRUMB
            //this.m_creditCardTransaction.Encoder = new NVPCodec();
            //this.m_creditCardTransaction.Encoder["METHOD"] = "DoAuthorization";
            //this.m_creditCardTransaction.Encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];
            //this.m_creditCardTransaction.Encoder["TRANSACTIONID"] = this.m_creditCardTransaction.ResponseTransID;
            //this.m_creditCardTransaction.Encoder["CURRENCYCODE"] = "USD";
            //this.m_creditCardTransaction.Encoder["AMT"] = string.Format("{0:C}", Convert.ToDecimal(this.m_creditCardTransaction.Amount)).Replace("$", "");

            obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            return obj;
        }

        public ResponseCC Order()
        {
            return this.PayPalSet("Order");
        }

        public ResponseCC AuthOnly()
        {
            return this.PayPalSet("Authorization");
        }

        public ResponseCC AuthTicket()
        {
            return this.PayPalSet("Sale");
        }

        private ResponseCC PayPalSet(string payment_action)
        {

            string obtain_billing_agreement = CommonUtility.Util.if_s(this.m_creditCardTransaction.PayPalBillingID, "0");

            string pCurrency = this.m_creditCardTransaction.Currency;
            string cancelURL = this.m_creditCardTransaction.CancelUrl;

            // PAYPAL BREADCRUMB
            //this.m_creditCardTransaction.Encoder = new NVPCodec();
            //this.m_creditCardTransaction.Encoder["METHOD"] = "SetExpressCheckout";
            //this.m_creditCardTransaction.Encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];

            //this.m_creditCardTransaction.Encoder["PAYMENTACTION"] = payment_action;
            //this.m_creditCardTransaction.Encoder["INVNUM"] = this.m_creditCardTransaction.TransID.ToString();

            //this.m_creditCardTransaction.Encoder["NOTIFYURL"] = ConfigurationManager.AppSettings["PayPal_IPNUrl"];

            //if (obtain_billing_agreement == "1")
            //{
            //    this.m_creditCardTransaction.Encoder["BILLINGTYPE"] = "MerchantInitiatedBillingSingleAgreement";
            //}

            //this.m_creditCardTransaction.Encoder["CANCELURL"] = cancelURL;
            //this.m_creditCardTransaction.Encoder["CURRENCYCODE"] = pCurrency;

            //// Any or InstantOnly
            //this.m_creditCardTransaction.Encoder["L_PAYMENTTYPE0"] = "Any";

            //// max width: 750px;
            //// max height: 90px;

            //this.m_creditCardTransaction.Encoder["HDRIMG"] = (string.IsNullOrEmpty(this.m_creditCardTransaction.HeaderImage)) ? "https://www.paymentxp.com/Images/logodarkblue.gif" : this.m_creditCardTransaction.HeaderImage;

            //if (!string.IsNullOrEmpty(this.m_creditCardTransaction.LogoImage))
            //{
            //    this.m_creditCardTransaction.Encoder["LOGOIMG"] = this.m_creditCardTransaction.LogoImage;
            //}

            //if (!string.IsNullOrEmpty(this.m_creditCardTransaction.PageStyle))
            //{
            //    this.m_creditCardTransaction.Encoder["PAGESTYLE"] = this.m_creditCardTransaction.PageStyle;
            //}

            //if (!string.IsNullOrEmpty(this.m_creditCardTransaction.CartBorderColor))
            //{
            //    this.m_creditCardTransaction.Encoder["CARTBORDERCOLOR"] = this.m_creditCardTransaction.CartBorderColor;
            //}


            //decimal shipping_amount = CommonUtility.Util.if_dec(this.m_creditCardTransaction.FreightAmount, 0);


            //// 0, allowd to change; 1, not allowed to change
            //this.m_creditCardTransaction.Encoder["ADDROVERRIDE"] = this.m_creditCardTransaction.AddrOverride;

            //// 0, address collected; 1, not collected, not displayed
            //this.m_creditCardTransaction.Encoder["NOSHIPPING"] = this.m_creditCardTransaction.NoShipping;

            //this.m_creditCardTransaction.Encoder["SHIPTONAME"] = this.m_creditCardTransaction.CustomerName;
            //this.m_creditCardTransaction.Encoder["SHIPTOSTREET"] = this.m_creditCardTransaction.ShippingAddress;
            //this.m_creditCardTransaction.Encoder["SHIPTOCITY"] = this.m_creditCardTransaction.ShippingCity;
            //this.m_creditCardTransaction.Encoder["SHIPTOSTATE"] = this.m_creditCardTransaction.ShippingState;
            //this.m_creditCardTransaction.Encoder["SHIPTOCOUNTRYCODE"] = this.m_creditCardTransaction.ShippingCountry;
            //this.m_creditCardTransaction.Encoder["SHIPTOZIP"] = this.m_creditCardTransaction.ShippingZip;


            //this.m_creditCardTransaction.Encoder["SHIPPINGAMT"] = this.m_creditCardTransaction.FreightAmount.ToString();




            //decimal ft = 0;
            //if (this.m_creditCardTransaction.TransactionItems != null && this.m_creditCardTransaction.TransactionItems.Count > 0)
            //{
            //    int count = 0;
            //    decimal rolling_amount = 0;
            //    foreach (TransactionItem ti in this.m_creditCardTransaction.TransactionItems)
            //    {
            //        this.m_creditCardTransaction.Encoder["L_NAME" + count.ToString()] = ti.Name;
            //        this.m_creditCardTransaction.Encoder["L_NUMBER" + count.ToString()] = ti.ProductCode;
            //        this.m_creditCardTransaction.Encoder["L_DESC" + count.ToString()] = ti.Description;
            //        this.m_creditCardTransaction.Encoder["L_AMT" + count.ToString()] = ti.UnitCost.ToString();
            //        this.m_creditCardTransaction.Encoder["L_QTY" + count.ToString()] = ti.Quantity.ToString();

            //        rolling_amount += (ti.Quantity * ti.UnitCost);
            //        count++;
            //    }
            //    ft = rolling_amount;
            //    this.m_creditCardTransaction.Encoder["ITEMAMT"] = rolling_amount.ToString();
            //}
            //else
            //{
            //    this.m_creditCardTransaction.Encoder["L_NAME0"] = CommonUtility.Util.if_s(this.m_creditCardTransaction.ProductDesc, "Generic Product Description");
            //    this.m_creditCardTransaction.Encoder["L_NUMBER0"] = "1";
            //    this.m_creditCardTransaction.Encoder["L_DESC0"] = CommonUtility.Util.if_s(this.m_creditCardTransaction.ProductDesc, "Generic Product Description");
            //    this.m_creditCardTransaction.Encoder["L_AMT0"] = this.m_creditCardTransaction.Amount.ToString();
            //    this.m_creditCardTransaction.Encoder["L_QTY0"] = "1";

            //    ft = Convert.ToDecimal(this.m_creditCardTransaction.Amount.ToString());
            //    this.m_creditCardTransaction.Encoder["ITEMAMT"] = ft.ToString();
            //}

            //this.m_creditCardTransaction.Encoder["HANDLINGAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.HandlingAmount);
            //this.m_creditCardTransaction.Encoder["INSURANCEAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.InsuranceAmount);
            //this.m_creditCardTransaction.Encoder["TAXAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.TaxAmount);
            //this.m_creditCardTransaction.Encoder["SHIPDISCAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.ShippingDiscountAmount);

            //ft += CommonUtility.Util.if_dec(this.m_creditCardTransaction.TaxAmount, 0)
            //    + CommonUtility.Util.if_dec(this.m_creditCardTransaction.FreightAmount, 0)
            //    + CommonUtility.Util.if_dec(this.m_creditCardTransaction.HandlingAmount, 0)
            //    + CommonUtility.Util.if_dec(this.m_creditCardTransaction.InsuranceAmount, 0)
            //    - CommonUtility.Util.if_dec(this.m_creditCardTransaction.ShippingDiscountAmount, 0);



            //this.m_creditCardTransaction.Encoder["AMT"] = string.Format("{0:F2}", ft);


            //// we append the transid to the review_url



            //if (this.m_creditCardTransaction.ReviewUrl.Contains("?"))
            //{
            //    this.m_creditCardTransaction.ReviewUrl += string.Format("&transid={0}&PaymentAction={1}", this.m_creditCardTransaction.TransID.ToString(), payment_action.ToLower());
            //}
            //else
            //{
            //    this.m_creditCardTransaction.ReviewUrl += string.Format("?transid={0}&PaymentAction={1}", this.m_creditCardTransaction.TransID.ToString(), payment_action.ToLower());
            //}


            //this.m_creditCardTransaction.Encoder["RETURNURL"] = this.m_creditCardTransaction.ReviewUrl;
            //this.m_creditCardTransaction.Encoder["MAXAMT"] = string.Format("{0:F2}", ft * 1.30m);
            //this.m_creditCardTransaction.Encoder["INSURANCEOPTIONOFFERED"] = "false";
            //this.m_creditCardTransaction.Encoder["CALLBACKTIMEOUT"] = "4";

            //ResponseCC obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);


            //if (!string.IsNullOrEmpty(this.m_creditCardTransaction.PayPalToken))
            //{
            //    string paypal_url = "";

            //    if (ConfigurationManager.AppSettings["PayPal_Environment"] == "sandbox")
            //    {
            //        paypal_url = "https://www.sandbox.paypal.com/cgi-bin/webscr";
            //    }
            //    else
            //    {
            //        paypal_url = "https://www.paypal.com/cgi-bin/webscr";
            //    }

            //    // note: add &useraction=commit if you want paypal to display language that says sale is final
            //    obj.RedirectUrl = HttpUtility.UrlEncode(string.Format("{0}?cmd=_express-checkout&token={1}"
            //        , paypal_url
            //        , this.m_creditCardTransaction.PayPalToken
            //        ));

            //}

            //return obj;

            // PAYPAL BREADCRUMB (added)
            return null;
        }



        public ResponseCC Void()
        {
            ResponseCC obj = null;

            // PAYPAL BREADCRUMB

            //// PayPal specific
            //NVPCodec encoder = new NVPCodec();
            //encoder["METHOD"] = "DoVoid";
            //encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];
            //encoder["AUTHORIZATIONID"] = this.m_creditCardTransaction.ResponseTransID;
            //encoder["NOTE"] = "";
            //encoder["TRXTYPE"] = "V";

            //this.m_creditCardTransaction.Encoder = encoder;

            //obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            return obj;
        }

        public ResponseCC Credit()
        {
            ResponseCC obj = null;

            // PAYPAL BREADCRUMB

            //// PayPal specific
            //NVPCodec encoder = new NVPCodec();
            //encoder["METHOD"] = "RefundTransaction";
            //encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];
            //encoder["TRANSACTIONID"] = this.m_creditCardTransaction.ResponseTransID;

            //if (this.m_creditCardTransaction.Amount == this.m_creditCardTransaction.OriginalAmount)
            //{
            //    encoder["REFUNDTYPE"] = "Full";
            //}
            //else
            //{
            //    encoder["REFUNDTYPE"] = "Partial";
            //    encoder["AMT"] = string.Format("{0:C}", Convert.ToDecimal(this.m_creditCardTransaction.Amount)).Replace("$", "");
            //    encoder["CURRENCYCODE"] = "USD";
            //    encoder["NOTE"] = "Refund Note";
            //}

            //this.m_creditCardTransaction.Encoder = encoder;

            //obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            return obj;
        }

        public ResponseCC Settle()
        {
            ResponseCC obj = null;

            // PAYPAL BREADCRUMB

            //// PayPal specific
            //NVPCodec encoder = new NVPCodec();
            //encoder["METHOD"] = "DoCapture";
            //encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];
            //encoder["TRXTYPE"] = "D";
            //encoder["AUTHORIZATIONID"] = this.m_creditCardTransaction.ResponseTransID;
            //encoder["COMPLETETYPE"] = "Complete";  // Complete, NotComplete
            //encoder["AMT"] = string.Format("{0:C}", Convert.ToDecimal(this.m_creditCardTransaction.Amount)).Replace("$", "");
            //encoder["CURRENCYCODE"] = "USD";
            //encoder["INVNUM"] = this.m_creditCardTransaction.TransID.ToString();
            //encoder["NOTE"] = "";

            //this.m_creditCardTransaction.Encoder = encoder;

            //obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            return obj;
        }

        public ResponseCC Rebill()
        {
            ResponseCC obj = null;

            // PAYPAL BREADCRUMB

            //// PayPal specific
            //NVPCodec encoder = new NVPCodec();
            //encoder["METHOD"] = "DoReferenceTransaction";
            //encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];
            //encoder["REFERENCEID"] = this.m_creditCardTransaction.PayPalBillingID;
            //encoder["PAYMENTACTION"] = "Sale";
            //encoder["AMT"] = string.Format("{0:C}", this.m_creditCardTransaction.Amount).Replace("$", "");

            ///* test this scenario:
            // * create a sale/auth/order and supply a notify url. the notifyurl will be called during the life of this family.
            // * if i do a rebill off that previous sale/auth/order, does it still carry the notify url or do i need to re-specify.
            // * */
            //encoder["NOTIFYURL"] = ConfigurationManager.AppSettings["PayPal_IPNUrl"];
            //encoder["INVNUM"] = this.m_creditCardTransaction.TransID.ToString();
            //encoder["CURRENCYCODE"] = "USD"; // todo: tol: think about this.

            //this.m_creditCardTransaction.Encoder = encoder;

            //obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);
            return obj;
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
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC VoidCreditCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC GetInfo()
        {

            ResponseCC obj = new ResponseCC();

            // PAYPAL BREADCRUMB

            //SetProfile.SessionProfile = this.m_creditCardTransaction.Profile;

            //com.paypal.sdk.services.NVPCallerServices caller = PayPalAPI.PayPalAPIInitialize();
            //NVPCodec encoder = new NVPCodec();
            //encoder["METHOD"] = "GetExpressCheckoutDetails";
            //encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];
            //encoder["TOKEN"] = this.m_creditCardTransaction.PayPalToken;

            //this.m_creditCardTransaction.Encoder = encoder;

            //obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);

            return obj;
        }

        public ResponseCC Finalize()
        {
            ResponseCC obj = new ResponseCC();
            // PAYPAL BREADCRUMB


            //SetProfile.SessionProfile = this.m_creditCardTransaction.Profile;

            //com.paypal.sdk.services.NVPCallerServices caller = PayPalAPI.PayPalAPIInitialize();
            //NVPCodec encoder = new NVPCodec();
            //encoder["METHOD"] = "DoExpressCheckoutPayment";
            //encoder["BUTTONSOURCE"] = ConfigurationManager.AppSettings["PayPal_ButtonSource"];
            //encoder["TOKEN"] = this.m_creditCardTransaction.PayPalToken;

            //encoder["PAYERID"] = this.m_creditCardTransaction.PayPalPayerID;

            //encoder["PAYMENTACTION"] = this.m_creditCardTransaction.PayPalPaymentAction;

            //encoder["CURRENCYCODE"] = this.m_creditCardTransaction.Currency;

            //encoder["NOTIFYURL"] = ConfigurationManager.AppSettings["PayPal_IPNUrl"];

            //decimal ft = 0;
            //if (this.m_creditCardTransaction.TransactionItems != null && this.m_creditCardTransaction.TransactionItems.Count > 0)
            //{
            //    int count = 0;
            //    decimal rolling_amount = 0;
            //    foreach (TransactionItem ti in this.m_creditCardTransaction.TransactionItems)
            //    {
            //        encoder["L_NAME" + count.ToString()] = ti.Name;
            //        encoder["L_NUMBER" + count.ToString()] = ti.ProductCode;
            //        encoder["L_DESC" + count.ToString()] = ti.Description;
            //        encoder["L_AMT" + count.ToString()] = ti.UnitCost.ToString();
            //        encoder["L_QTY" + count.ToString()] = ti.Quantity.ToString();

            //        rolling_amount += (ti.Quantity * ti.UnitCost);
            //        count++;
            //    }
            //    ft = rolling_amount;
            //    encoder["ITEMAMT"] = rolling_amount.ToString();
            //}
            //else
            //{
            //    encoder["L_NAME0"] = CommonUtility.Util.if_s(this.m_creditCardTransaction.ProductDesc, "Generic Product Description");
            //    encoder["L_NUMBER0"] = "1";
            //    encoder["L_DESC0"] = CommonUtility.Util.if_s(this.m_creditCardTransaction.ProductDesc, "Generic Product Description");
            //    encoder["L_AMT0"] = this.m_creditCardTransaction.Amount.ToString();
            //    encoder["L_QTY0"] = "1";

            //    ft = Convert.ToDecimal(this.m_creditCardTransaction.Amount.ToString());
            //    encoder["ITEMAMT"] = ft.ToString();
            //}



            ////di.Add("COUNTRYCODE", MPSResponse["COUNTRYCODE"]);
            ////di.Add("SHIPTONAME", MPSResponse["SHIPTONAME"]);
            ////di.Add("SHIPTOSTREET", MPSResponse["SHIPTOSTREET"]);
            ////di.Add("SHIPTOCITY", MPSResponse["SHIPTOCITY"]);
            ////di.Add("SHIPTOSTATE", MPSResponse["SHIPTOSTATE"]);
            ////di.Add("SHIPTOZIP", MPSResponse["SHIPTOZIP"]);

            ////di.Add("SHIPTOCOUNTRYCODE", MPSResponse["SHIPTOCOUNTRYCODE"]);
            ////di.Add("SHIPTOCOUNTRYNAME", MPSResponse["SHIPTOCOUNTRYNAME"]);




            //encoder["ADDROVERRIDE"] = this.m_creditCardTransaction.AddrOverride;
            //encoder["NOSHIPPING"] = this.m_creditCardTransaction.NoShipping;


            //encoder["TAXAMT"] = this.m_creditCardTransaction.TaxAmount;
            //encoder["SHIPPINGAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.FreightAmount);
            //encoder["HANDLINGAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.HandlingAmount);
            //encoder["INSURANCEAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.InsuranceAmount);
            //encoder["SHIPDISCAMT"] = string.Format("{0:F2}", this.m_creditCardTransaction.ShippingDiscountAmount);


            //ft += CommonUtility.Util.if_dec(this.m_creditCardTransaction.TaxAmount, 0)
            //    + CommonUtility.Util.if_dec(this.m_creditCardTransaction.FreightAmount, 0)
            //    + CommonUtility.Util.if_dec(this.m_creditCardTransaction.HandlingAmount, 0)
            //    + CommonUtility.Util.if_dec(this.m_creditCardTransaction.InsuranceAmount, 0)
            //    - CommonUtility.Util.if_dec(this.m_creditCardTransaction.ShippingDiscountAmount, 0);

            //encoder["AMT"] = ft.ToString();

            //this.m_creditCardTransaction.Encoder = encoder;

            //obj = PayPalServerObject.ExecuteTransaction(this.m_creditCardTransaction);

            return obj;

        }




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
