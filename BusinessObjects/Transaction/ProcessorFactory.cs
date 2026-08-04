using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;


// PAYPAL BREADCRUMB
//using com.paypal.sdk.profiles;
//using ASPDotNetSamples.AspNet;

namespace PaymentXP.BusinessObjects
{
    [Flags]
    public enum ClientState
    {
        UNKNOWN = 0x00,

        /// <summary>
        /// not initialized should only be set on initializing of a global variable with type ClientState
        /// </summary>
        NOT_INITIALIZED = 0X02,
        DISCONNECTED = 0x04,
        INITIALIZING = 0x08,
        RESTARTING = 0x10,
        CONNECTED = 0x40,
        CONNECTION_FAILED = 0x80
    }

    public class ProcessorFactory
    {

        public static iProcessor GetProcessor(CreditCardTransaction Transaction)
        {
            return GetProcessor(Transaction, true);
        }

        public static iProcessor GetProcessor(CreditCardTransaction Transaction, bool dummyCapture)
        {
            iProcessor p = null;

            switch (Transaction.TransTypeID)
            {
                case TransTypeID.PayPalSale:
                case TransTypeID.PayPalAuth:
                case TransTypeID.PayPalCapture:
                case TransTypeID.PayPalVoid:
                case TransTypeID.PayPalCredit:
                case TransTypeID.PayPalRebill:
                case TransTypeID.PayPalOrder:
                case TransTypeID.PayPalGet:
                case TransTypeID.PayPalDo:


                    // PAYPAL BREADCRUMB

                    //// if you're using paypal, YOU must send transactions on behalf of a merchant.
                    //// if the merchant does not have a paypal email, we don't return an object. 
                    //// we want it to error out. fyi, if you send a blank "subject", then it will
                    //// perform the transaction on the master Meritus Paypal account, which we dont 
                    //// want. 
                    //if (CommonUtility.Util.if_s(Transaction.Merchant.PayPalEmail) != "")
                    //{
                    //    IAPIProfile profile = ProfileFactory.createSignatureAPIProfile();

                    //    profile.APIUsername = ConfigurationManager.AppSettings["PayPal_APIUsername"];
                    //    profile.APIPassword = ConfigurationManager.AppSettings["PayPal_APIPassword"];
                    //    profile.Environment = ConfigurationManager.AppSettings["PayPal_Environment"];
                    //    profile.Subject = CommonUtility.Util.if_s(Transaction.Merchant.PayPalEmail);
                    //    profile.APISignature = ConfigurationManager.AppSettings["PayPal_APISignature"];

                    //    Transaction.Profile = profile;

                    //    p = new ProcessorPayPal(Transaction);
                    //}
                    //else
                    //{
                    //    return null;
                    //}

                    break;

            }

            if (p == null)
            {
                switch (Transaction.Merchant.AuthPlatformUID.ToUpper())
                {
                    //case "2e39f5cd-3097-42e4-8814-c3a1f337b3f4":  //NMC
                    //    p = new ProcessorNMC(Transaction);
                    //    break;

                    case AuthorizationPlatforms.Omaha:
                        p = new ProcessorFDR(Transaction);
                        break;

                    case AuthorizationPlatforms.NMI:
                        p = new ProcessorNMI(Transaction, dummyCapture);
                        break;

                    case AuthorizationPlatforms.Nashville:
                        p = new ProcessorNashville(Transaction);
                        break;

                    case AuthorizationPlatforms.SecurePay:
                        p = new ProcessorSecurePay(Transaction);
                        break;

                    case AuthorizationPlatforms.TSys:
                        p = new ProcessorTsys(Transaction);
                        break;

                    case AuthorizationPlatforms.Borgun:
                        p = new Borgun.ProcessorBorgun(Transaction, dummyCapture);
                        break;

                    case AuthorizationPlatforms.Compass:
                        p = new Compass.ProcessorCompass(Transaction, dummyCapture);
                        break;
                }
            }


            return p;
        }
    }
}
