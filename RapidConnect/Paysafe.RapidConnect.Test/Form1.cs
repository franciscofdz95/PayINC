using Paysafe.RapidConnect.Auth;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Paysafe.RapidConnect.Utility;

namespace Paysafe.RapidConnect.Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EcommVisaUnitTests();
            EcommMCUnitTests();
            EcommAmexUnitTests();
            EcommDiscoverUnitTests();
        }

        private void SendMessage(RequestUMF req)
        {
            TextWriter tsw = new StreamWriter(@"C:\Users\sedavelli\Desktop\Rapid Connect\RequestResponse.txt", true);


            /*Transaction request in xml format */
            String xmlSerializedTransReq = string.Empty;

            /*Transaction response in xml format received from Datawire */
            String xmlSerializedTransResp = string.Empty;

            /* Generate formatted XML data from above auth transaction request.*/
            xmlSerializedTransReq = req.GetXMLData();

            tsw.WriteLine("Request: " + xmlSerializedTransReq);
            tsw.WriteLine("\n");

            /* Send data using TCP/IP protocol to RC server */
            xmlSerializedTransResp = new TCPIPHandler().SendMessage(xmlSerializedTransReq);

            tsw.WriteLine("Response:" + xmlSerializedTransResp);
            tsw.WriteLine("\n");
            tsw.WriteLine("\n");
            tsw.Close();
        }

        private void EcommVisaUnitTests()
        {
            #region UnitTest1

            UMFMerchant Merchant = new UMFMerchant();
            Merchant.MerchantName = "Test RapidConnect";
            Merchant.MerchantStateCode = "CA";
            Merchant.MerchantType = MerchantType.Ecommerce;
            Merchant.PhoneNumber = "9498781010";
            Merchant.URL = "http://P.com";
            Merchant.PostalCode = "92606";
            Merchant.MCC = "5965";
            Merchant.MerchantCity = "Irvine";
            Merchant.StoreNumber = "123456";
            Merchant.TerminalNumber = "002";
            Merchant.MerchantNumber = "RCTST0000055962";


            UMFTransaction Transaction = new UMFTransaction();
            Transaction.TransID = 88992233;
            Transaction.UMFTransactionType = TxnTypeType.Authorization;
            Transaction.UMFFundingSourceType = FndSrcType.Credit;
            Transaction.CardNumber = "4005571701111111";
            Transaction.CardExpMMYY = "0420";
            Transaction.Amount = 305.49m;
            Transaction.CVV = "123";
            Transaction.PaymentType = PymtTypeType.Credit;
            Transaction.LocalDateTime = DateTime.Now;
            Transaction.CardType = CardTypeType.Visa;

            RequestUMF req = new VisaRequestUMF(Merchant, Transaction);
            //RequestUMF req = new MCRequestUMF(Merchant, Transaction);    
            SendMessage(req);
            #endregion
        }

        private void EcommMCUnitTests()
            {
            #region UnitTest1

            UMFMerchant Merchant = new UMFMerchant();
            Merchant.MerchantName = "Test RapidConnect";
            Merchant.MerchantStateCode = "CA";
            Merchant.MerchantType = MerchantType.Ecommerce;
            Merchant.PhoneNumber = "9498781010";
            Merchant.URL = "http://P.com";
            Merchant.PostalCode = "117471234";
            Merchant.MCC = "5965";
            Merchant.MerchantCity = "Irvine";
            Merchant.StoreNumber = "123456";
            Merchant.TerminalNumber = "002";
            Merchant.MerchantNumber = "RCTST0000055962";


            UMFTransaction Transaction = new UMFTransaction();
            Transaction.TransID = 88882233;
            Transaction.UMFTransactionType = TxnTypeType.Authorization;
            Transaction.UMFFundingSourceType = FndSrcType.Credit;
            Transaction.CardNumber = "5424180077777776";
            Transaction.CardExpMMYY = "0420";
            Transaction.Amount = 303.35m;
            Transaction.CVV = "123";
            Transaction.PaymentType = PymtTypeType.Credit;
            Transaction.LocalDateTime = DateTime.Now;
            Transaction.CardType = CardTypeType.MasterCard;

            //RequestUMF req = new VisaRequestUMF(Merchant, Transaction);
            RequestUMF req = new MCRequestUMF(Merchant, Transaction);    
            SendMessage(req);
            #endregion
        }

        private void EcommAmexUnitTests()
        {
            #region UnitTest1

            UMFMerchant Merchant = new UMFMerchant();
            Merchant.MerchantName = "Test RapidConnect";
            Merchant.MerchantStateCode = "CA";
            Merchant.MerchantType = MerchantType.Ecommerce;
            Merchant.PhoneNumber = "9498781010";
            Merchant.URL = "http://P.com";
            Merchant.PostalCode = "11747";
            Merchant.MCC = "5965";
            Merchant.MerchantCity = "Irvine";
            Merchant.StoreNumber = "123456";
            Merchant.TerminalNumber = "002";
            Merchant.MerchantNumber = "RCTST0000055962";


            UMFTransaction Transaction = new UMFTransaction();
            Transaction.TransID = 88772233;
            Transaction.UMFTransactionType = TxnTypeType.Authorization;
            Transaction.UMFFundingSourceType = FndSrcType.Credit;
            Transaction.CardNumber = "379605170000003";
            Transaction.CardExpMMYY = "0420";
            Transaction.Amount = 303.75m;
            Transaction.CVV = "1234";
            Transaction.PaymentType = PymtTypeType.Credit;
            Transaction.LocalDateTime = DateTime.Now;
            Transaction.CardType = CardTypeType.Amex;
            
            //RequestUMF req = new VisaRequestUMF(Merchant, Transaction);
            RequestUMF req = new AmexRequestUMF(Merchant, Transaction);
            SendMessage(req);
            #endregion
            }


        private void EcommDiscoverUnitTests()
            {
            #region UnitTest1

            UMFMerchant Merchant = new UMFMerchant();
            Merchant.MerchantName = "Test RapidConnect";
            Merchant.MerchantStateCode = "CA";
            Merchant.MerchantType = MerchantType.Ecommerce;
            Merchant.PhoneNumber = "9498781010";
            Merchant.URL = "http://P.com";
            Merchant.PostalCode = "11747";
            Merchant.MCC = "5965";
            Merchant.MerchantCity = "Irvine";
            Merchant.StoreNumber = "123456";
            Merchant.TerminalNumber = "002";
            Merchant.MerchantNumber = "RCTST0000055962";


            UMFTransaction Transaction = new UMFTransaction();
            Transaction.TransID = 88772233;
            Transaction.UMFTransactionType = TxnTypeType.Authorization;
            Transaction.UMFFundingSourceType = FndSrcType.Credit;
            Transaction.CardNumber = "6011361000006668";
            Transaction.CardExpMMYY = "0420";
            Transaction.Amount = 304.69m;
            Transaction.CVV = "123";
            Transaction.PaymentType = PymtTypeType.Credit;
            Transaction.LocalDateTime = DateTime.Now;
            Transaction.CardType = CardTypeType.Discover;
                
            //RequestUMF req = new VisaRequestUMF(Merchant, Transaction);
            RequestUMF req = new DiscoverRequestUMF(Merchant, Transaction);
            SendMessage(req);
            #endregion
            }

      
        }
    }
