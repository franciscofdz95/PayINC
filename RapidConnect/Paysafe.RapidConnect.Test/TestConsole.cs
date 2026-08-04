using Paysafe.RapidConnect.Auth;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;
using Paysafe.RapidConnect.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.IO;
using System.Collections.Specialized;
using System.Reflection;
using System.Configuration;
using System.Xml;
using System.Net.Http;
using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Paysafe.RapidConnect.Test
{

    public partial class TestConsole : Form
    {
        public const string VISA = "Visa", MC = "MasterCard", DISC = "Discover", AMEX = "Amex";

        int NextSTAN = 000001;

        string sMapControl = "MapControl.cfg";
        string sPath = @"" + ConfigurationManager.AppSettings["inputFilePath"].ToString();
        string uriPath = @"" + ConfigurationManager.AppSettings["RapidConnectWebAPI"].ToString();

        string sMapFile = "MapField.cfg";

        const int IN_COLUMNS = 22;
        Dictionary<string, string> dictControl = new Dictionary<string, string>();
        NameValueCollection nvcControlGrp = new NameValueCollection();
        Dictionary<string, string> dictItemGrp = new Dictionary<string, string>();

        char[] arrDelimiter = { ',' };
        string sLine = "";
        string[] arrTxtNew = new string[3];


        public Dictionary<string, Dictionary<string, string>> dictTests = new Dictionary<string, Dictionary<string, string>>();

        public Dictionary<string, string> dictResponses = new Dictionary<string, string>();

        public TestConsole()
        {
            InitializeComponent();

            // Read MapControl file
            System.IO.StreamReader file = new System.IO.StreamReader(sPath + sMapControl);
            while ((sLine = file.ReadLine()) != null)
            {
                arrTxtNew = sLine.Split(arrDelimiter);
                dictControl.Add(arrTxtNew[0], arrTxtNew[1]);
                nvcControlGrp.Add(arrTxtNew[2], arrTxtNew[1]);
                dictItemGrp.Add(arrTxtNew[1], arrTxtNew[0]);  // control name, tag
            } // end while

            tbLog.Text = "Read Setup Data";
        }

        private void ImportData(string sFile)
        {
            string[] arrTxt = new string[3];
            System.IO.StreamReader file = new System.IO.StreamReader(sFile);
            string sKey = "";
            string sVal = "";
            string sLine = "";
            string sTestNo = "";

            dictTests.Clear();

            while ((sLine = file.ReadLine()) != null)
            {
                arrTxt = sLine.Split(arrDelimiter);
                sKey = arrTxt[0];
                sVal = arrTxt[1];

                if (sKey.Equals("TestCase ID"))
                {
                    sTestNo = sVal;
                    Dictionary<string, string> dictData = new Dictionary<string, string>();
                    dictData.Add(sKey, sTestNo);

                    dictTests.Add(sTestNo, dictData);

                }
                else
                {
                    Dictionary<string, string> dictData1 = new Dictionary<string, string>();
                    if (dictTests.TryGetValue(sTestNo, out dictData1))
                    {
                        if (!dictData1.ContainsKey(sKey))
                            dictData1.Add(sKey, sVal);
                    }
                }

            } // end while

        }

        private void btnGetData_Click(object sender, EventArgs e)
        {
            tbLog.Text = string.Empty;

            string[] arrTxt = new string[3];
            string sFile = tbInputFile.Text;

            ImportData(sPath + sFile);

            cbTestCase.Items.Clear();

            foreach (KeyValuePair<string, Dictionary<string, string>> item in dictTests)
            {
                cbTestCase.Items.Add(item.Key);
            }

            tbLog.Text = "Adding test cases";
        }

        private void btnSendData_Click(object sender, EventArgs e)
        {
            tbLog.Text = string.Empty;
            dictResponses.Clear();

            if (cbTestCase.SelectedIndex < 0)
                MessageBox.Show("Select a Test case");
            else
            {
                RunTransaction();

                System.IO.StreamWriter wfile2 = new System.IO.StreamWriter(sPath + tbOutFile.Text, append: true);

                foreach (KeyValuePair<string, string> item in dictResponses)
                {
                    wfile2.WriteLine(item.Value + "\n\n");
                }

                wfile2.Close();
            }
        }

        private void RunTransaction()
        {
            string sCardType = cbCardType.Text;
            string Key = cbTestCase.SelectedItem.ToString();
            Dictionary<string, string> dictData = new Dictionary<string, string>();

            if (dictTests.ContainsKey(Key))
            {
                dictData = dictTests[Key];
            }

            //Merchant object from the UI data
            UMFMerchant Merchant = new UMFMerchant();
            Merchant.MerchantName = "Test RapidConnect";
            Merchant.MerchantStateCode = "CA";
            Merchant.MerchantType = MerchantType.Ecommerce;

            if (dictData.ContainsKey("CustSvcPhoneNumber") || !string.IsNullOrWhiteSpace(tbCustSvcPhoneNumber.Text))
                Merchant.PhoneNumber = !string.IsNullOrWhiteSpace(tbCustSvcPhoneNumber.Text) ? tbCustSvcPhoneNumber.Text : dictData["CustSvcPhoneNumber"];

            Merchant.URL = dictData["EcommURL"].ToString();

            if ((dictData.ContainsKey("AVS Billing Postal Code") && dictData["AVS Billing Postal Code"] != string.Empty) || !string.IsNullOrWhiteSpace(tbAVSBillingPostalCode.Text))
                Merchant.PostalCode = !string.IsNullOrWhiteSpace(tbAVSBillingPostalCode.Text) ? tbAVSBillingPostalCode.Text : dictData["AVS Billing Postal Code"];

            if (dictData.ContainsKey("MCC") || !string.IsNullOrWhiteSpace(tbMerchCatCode.Text))
                Merchant.MCC = !string.IsNullOrWhiteSpace(tbMerchCatCode.Text) ? tbMerchCatCode.Text : dictData["MCC"];

            Merchant.MerchantCity = "Irvine";
            Merchant.StoreNumber = "123456";
            Merchant.TerminalNumber = "001";

            if ((dictData.ContainsKey("AVS Billing Address") && dictData["AVS Billing Address"] != string.Empty) || !string.IsNullOrWhiteSpace(tbAVSBillingAddr.Text))
                Merchant.MerchantAddress = !string.IsNullOrWhiteSpace(tbAVSBillingAddr.Text) ? tbAVSBillingAddr.Text : dictData["AVS Billing Address"];

            if (dictData.ContainsKey("MerchID") || !string.IsNullOrWhiteSpace(tbMerchID.Text))
                Merchant.MerchantNumber = !string.IsNullOrWhiteSpace(tbMerchID.Text) ? tbMerchID.Text : dictData["MerchID"];

            //Transaction object from the UI data
            UMFTransaction Transaction = new UMFTransaction();
            Transaction.TransID = Convert.ToInt64(CreateString(8, "0123456789"));
            Transaction.UMFTransactionType = TxnTypeType.Authorization;
            Transaction.UMFFundingSourceType = FndSrcType.Credit;
            Transaction.CardNumber = cbAcctNum.SelectedIndex >= 0 ? cbAcctNum.SelectedItem.ToString() : dictData["Account Number"];
            Transaction.CardExpMMYY = !string.IsNullOrWhiteSpace(tbCardExpiryDate.Text) ? tbCardExpiryDate.Text : dictData["CardExpiryDate"];
            Transaction.Amount = Convert.ToDecimal(!string.IsNullOrWhiteSpace(tbTxnAmt.Text) ? tbTxnAmt.Text : dictData["Transaction Amount"]);
            Transaction.TransTypeID = GetTransTypeID((!string.IsNullOrWhiteSpace(cbTxnType.SelectedText)) ? cbTxnType.SelectedText : dictData["Transaction Type"]);

            if (!string.IsNullOrWhiteSpace(dictData["CCV Data"]) && !string.IsNullOrWhiteSpace(tbCCVData.Text))
                Transaction.CVV = !string.IsNullOrWhiteSpace(tbCCVData.Text) ? tbCCVData.Text : dictData["CCV Data"];

            Transaction.PaymentType = PymtTypeType.Credit;
            Transaction.CardType = GetCardType(dictData["Card Type"]);            

            Transaction.LocalDateTime = DateTime.Now;
            Transaction.ReferenceNumber = Transaction.TransID.ToString();
            Transaction.ACIType = "Y";

            if (dictData.ContainsKey("AVS Billing Postal Code") && !string.IsNullOrEmpty(dictData["AVS Billing Postal Code"]))
            {
                Transaction.AVSEnabled = true;

                if (dictData.ContainsKey("AVS Billing Postal Code"))
                    Transaction.BillingPostalCode = dictData["AVS Billing Postal Code"].ToString();

                if (dictData.ContainsKey("AVS Billing Address") && !string.IsNullOrEmpty(dictData["AVS Billing Address"]))
                    Transaction.BillingAddress = dictData["AVS Billing Address"].ToString();
            }

            if (dictData.ContainsKey("NetAccInd") && !string.IsNullOrWhiteSpace(dictData["NetAccInd"]))
                Transaction.NetworkAccessInd = dictData["NetAccInd"];

            if (dictData.ContainsKey("BillPymtTxnInd") && !string.IsNullOrWhiteSpace(dictData["BillPymtTxnInd"]))
            {
                switch (dictData["BillPymtTxnInd"].ToUpper().Trim())
                {
                    case "RECURRING":
                        Transaction.IsRecurring = true;
                        break;
                }
            }

            string xmlResponse = GetResponse(Merchant, Transaction);

            string TestCaseID = dictData["TestCase ID"];

            switch (TestCaseID)
            {
                case "000000024408":
                case "000000024682":
                case "000000024920":
                case "000000036703":
                case "000000036851":
                case "000000176425":
                case "000000176429":
                case "000000176433":
                case "000000176437":
                case "000000176441":
                case "000000176445":
                case "000000176449":
                case "000000176453":
                    SendReversal(Merchant, Transaction, xmlResponse);
                    break;
            }

        }

        private TransactionType GetTransTypeID(string transType)
        {
            switch (transType.ToUpper())
            {
                case "AUTHORIZATION":
                    return TransactionType.Authorization;

                case "VOID":
                    return TransactionType.Void;

            }
            return TransactionType.Authorization;
        }

        private void cbTestCase_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbLog.Text = string.Empty;

            if (cbTestCase.SelectedIndex < 0)
                return;

            string sTestNo = cbTestCase.SelectedItem.ToString();
            tbLog.Text = sTestNo;

            string sKey = "";
            string sVal = "";

            Dictionary<string, string> dictData1 = new Dictionary<string, string>();

            if (dictTests.TryGetValue(sTestNo, out dictData1))
            {
                foreach (KeyValuePair<string, string> item in dictData1)
                {
                    sKey = item.Key;
                    sVal = item.Value;
                    if (dictControl.ContainsKey(sKey))
                    {
                        var ctl = this.Controls.Find(dictControl[sKey].Trim(), true).FirstOrDefault();
                        if (ctl != null)
                        {
                            if (ctl is TextBox)
                            {
                                ((TextBox)ctl).Text = sVal;
                            }
                            else
                            {
                                ((ComboBox)ctl).Text = sVal;
                            }
                        }
                    }
                } // end foreach 

            } // end if

        } // end method

        public void CovertData(string sFileName)
        {
            string[] arrTxtNew = new string[IN_COLUMNS];
            string[] arrHdr = new string[IN_COLUMNS];
            char[] arrDelimiter = { ',' };
            string sLine = "";

            System.IO.StreamReader file = new System.IO.StreamReader(sPath + sFileName);

            System.IO.StreamWriter wfile = new System.IO.StreamWriter(sPath + tbOutFile.Text, append: true);

            int nLine = 0;
            while ((sLine = file.ReadLine()) != null)
            {
                if (nLine < 1)
                {
                    arrHdr = sLine.Split(arrDelimiter);
                    nLine++;
                }
                else
                {
                    arrTxtNew = sLine.Split(arrDelimiter);
                    for (int i = 0; i < IN_COLUMNS; i++)
                    {
                        wfile.WriteLine(arrHdr[i] + "," + arrTxtNew[i] + ",");
                    }

                    // Add in filler
                    AddDataFiller(wfile);

                    nLine++;
                }


            }
            file.Close();
            wfile.Close();
        }

        public void AddDataFiller(System.IO.StreamWriter SWrite)
        {
            string sVal = "";

            sVal = DateTime.Now.ToString("yyyyMMddHHmmss");
            SWrite.WriteLine("LocalDateTime" + "," + sVal + ",");
            SWrite.WriteLine("TrnmsnDateTime" + "," + sVal + ",");

            sVal = "";
            //sVal = CreateString(6, "0123456789");
            sVal = GetSTANVal();
            SWrite.WriteLine("STAN," + sVal + ",");

            sVal = CreateString(8, "0123456789");
            SWrite.WriteLine("RefNum," + sVal + ",");
            SWrite.WriteLine("OrderNum," + sVal + ",");

            SWrite.WriteLine("TermID" + "," + "00000001" + ",");
            SWrite.WriteLine("MerchID" + "," + "RCTST0000055962" + ",");
            SWrite.WriteLine("POSEntryMode" + "," + "010" + ",");
            SWrite.WriteLine("POSCondCode" + "," + "59" + ",");
            SWrite.WriteLine("TermCatCode" + "," + "01" + ",");
            SWrite.WriteLine("TermEntryCapablt" + "," + "10" + ",");
            SWrite.WriteLine("TermLocInd" + "," + "1" + ",");
            SWrite.WriteLine("CardCaptCap" + "," + "0" + ",");
            SWrite.WriteLine("GroupID" + "," + "10001" + ",");

            //Card grp
            SWrite.WriteLine("CardExpiryDate" + "," + "202004" + ",");

            //Ecomm grp
            SWrite.WriteLine("EcommTxnInd" + "," + "03" + ",");
            SWrite.WriteLine("CustSvcPhoneNumber" + "," + "9498783776" + ","); //Customer service number
            SWrite.WriteLine("EcommURL" + "," + "http://e.com" + ",");

        }

        private string GetSTANVal()
        {
            /*
            Value Set
            000001 - 999999 */

            if (NextSTAN < 999999)
                NextSTAN++;
            else
                NextSTAN = 000001;

            return NextSTAN.ToString().PadLeft(6, '0');

        }

        public string CreateString(int stringLength, string allowedChars)
        {
            Random rd = new Random();

            char[] chars = new char[stringLength];

            for (int i = 0; i < stringLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            tbLog.Text = string.Empty;

            string sFile = tbInputFile.Text;
            CovertData(sFile);
        }


        private void btnCertify_Click(object sender, EventArgs e)
        {
            RunAllTransactions();
        }

        private void RunAllTransactions()
        {
            string sTestNo = "";
            Dictionary<string, string> dictData;
            tbLog.Text = string.Empty;
            dictResponses.Clear();

            try
            {

            foreach (KeyValuePair<string, Dictionary<string, string>> item in dictTests)
            {
                // Get Test case data
                sTestNo = item.Key;
                dictData = item.Value;
                UMFMerchant Merchant = new UMFMerchant();
                Merchant.MerchantName = "Test RapidConnect";
                Merchant.MerchantStateCode = "CA";
                Merchant.MerchantType = MerchantType.Ecommerce;
                    if (dictData.ContainsKey("CustSvcPhoneNumber") && !string.IsNullOrWhiteSpace(dictData["CustSvcPhoneNumber"]))
                        Merchant.PhoneNumber = dictData["CustSvcPhoneNumber"];

                Merchant.URL = dictData["EcommURL"].ToString();

                    if (dictData.ContainsKey("AVS Billing Postal Code") && !string.IsNullOrEmpty(dictData["AVS Billing Postal Code"]))
                        Merchant.PostalCode = dictData["AVS Billing Postal Code"];

                    if (dictData.ContainsKey("AVS Billing Address") && !string.IsNullOrEmpty(dictData["AVS Billing Address"]))
                        Merchant.MerchantAddress = dictData["AVS Billing Address"];

                    Merchant.MCC = dictData["MCC"];
                Merchant.MerchantCity = "Irvine";
                Merchant.StoreNumber = "123456";
                Merchant.TerminalNumber = "001";
                Merchant.MerchantNumber = dictData["MerchID"].ToString();

                    UMFTransaction Transaction = new UMFTransaction();
                Transaction.TransID = Convert.ToInt64(CreateString(8, "0123456789"));
                Transaction.UMFTransactionType = TxnTypeType.Authorization;
                Transaction.UMFFundingSourceType = FndSrcType.Credit;
                Transaction.CardNumber = dictData["Account Number"].ToString();
                    Transaction.CardExpMMYY = dictData["CardExpiryDate"].ToString();
                    Transaction.Amount = Convert.ToDecimal(dictData["Transaction Amount"]);
                    if (dictData.ContainsKey("CCV Data") && !string.IsNullOrEmpty(dictData["CCV Data"]))
                        Transaction.CVV = dictData["CCV Data"];
                Transaction.PaymentType = PymtTypeType.Credit;
                    Transaction.CardType = GetCardType(dictData["Card Type"]);
                Transaction.LocalDateTime = DateTime.Now;
                Transaction.ReferenceNumber = Transaction.TransID.ToString();
                    Transaction.ACIType = "Y";
                    Transaction.TransTypeID = GetTransTypeID(dictData["Transaction Type"]);

                    if (dictData.ContainsKey("AVS Billing Postal Code") && !string.IsNullOrEmpty(dictData["AVS Billing Postal Code"]))
                {
                        Transaction.AVSEnabled = true;

                        if (dictData.ContainsKey("AVS Billing Postal Code"))
                            Transaction.BillingPostalCode = dictData["AVS Billing Postal Code"].ToString();

                        if (dictData.ContainsKey("AVS Billing Address") && !string.IsNullOrEmpty(dictData["AVS Billing Address"]))
                            Transaction.BillingAddress = dictData["AVS Billing Address"].ToString();
                    }

                    if (dictData.ContainsKey("NetAccInd") && !string.IsNullOrWhiteSpace(dictData["NetAccInd"]))
                        Transaction.NetworkAccessInd = dictData["NetAccInd"];

                    if (dictData.ContainsKey("BillPymtTxnInd") && !string.IsNullOrWhiteSpace(dictData["BillPymtTxnInd"]))
                    {
                        switch (dictData["BillPymtTxnInd"].ToUpper().Trim())
                        {
                            case "RECURRING":
                                Transaction.IsRecurring = true;
                            break;
                    }
                    }

                    string xmlResponse = GetResponse(Merchant, Transaction);

                    string TestCaseID = dictData["TestCase ID"].ToString();

                    switch (TestCaseID)
                    {
                        case "000000024408"://Amex reversal
                        case "000000024682"://visa reversal
                        case "000000024920"://MC reversal
                        case "000000036703"://visa reversal
                        case "000000036851"://Disc reversal
                        case "000000176425":
                        case "000000176429":
                        case "000000176433":
                        case "000000176437":
                        case "000000176441":
                        case "000000176445":
                        case "000000176449":
                        case "000000176453":
                            SendReversal(Merchant, Transaction, xmlResponse);
                            break;
                    }

                } //end of for loop

                System.IO.StreamWriter wfile2 = new System.IO.StreamWriter(sPath + tbOutFile.Text, append: true);

                foreach (KeyValuePair<string, string> item in dictResponses)
                {
                    wfile2.WriteLine(item.Value + "\n\n");
                }

                wfile2.Close();
            }
                catch (Exception ex)
                {
            }
                }


        private CardTypeType GetCardType(string cardType)
        {
            switch (cardType.ToUpper())
            {
                case "AMEX":
                    return CardTypeType.Amex;
                case "DISCOVER":
                    return CardTypeType.Discover;
                case "MASTERCARD":
                    return CardTypeType.MasterCard;
                case "VISA":
                    return CardTypeType.Visa;
                default:
                    return CardTypeType.Visa;
            }
        }

        private void btnSendPL_Click(object sender, EventArgs e)
        {
            tbLog.Text = string.Empty;

            if (cbTestCase.SelectedIndex < 0)
                MessageBox.Show("Select a Test case");

            string sXMLReq = GetPinlessXmlData();

            tbLog.Text = sXMLReq;

            string sXMLResp = new TCPIPHandler().SendMessage(sXMLReq);

            tbLog.Text = tbLog.Text + "\r\n" + sXMLResp;

        }

        private string GetResponse(UMFMerchant Merchant, UMFTransaction Transaction)
        {

            /*Transaction request in xml format */
            String xmlSerializedTransReq = string.Empty;

            /*Transaction response in xml format received from Datawire */
            String xmlSerializedTransResp = string.Empty;
            
            try
            {
                RequestUMF req = null;

                switch (Transaction.CardType)
                {
                    case CardTypeType.Visa:
                        req = new VisaRequestUMF(Merchant, Transaction);

                        break;
                    case CardTypeType.MasterCard:
                        req = new MCRequestUMF(Merchant, Transaction);

                        break;
                    case CardTypeType.Amex:
                        req = new AmexRequestUMF(Merchant, Transaction);
                        break;
                    case CardTypeType.Discover:
                        req = new DiscoverRequestUMF(Merchant, Transaction);
                        break;
                }


                /* Generate formatted XML data from above auth transaction request.*/
                xmlSerializedTransReq = req.GetXMLData();

                /* Send data using TCP/IP protocol to RC server */
                //xmlSerializedTransResp = new TCPIPHandler().SendRequest(System.Text.Encoding.ASCII.GetBytes(xmlSerializedTransReq), Transaction.TransID);
                //xmlSerializedTransResp = xmlSerializedTransResp.Substring(6, xmlSerializedTransResp.Length - 6);

                xmlSerializedTransResp = CallAPI(Transaction, Merchant);

                string data = xmlSerializedTransReq + "\n\n" + xmlSerializedTransResp + "\n\n\n";

                tbLog.Text += data;

                dictResponses.Add(Transaction.TransID.ToString(), data);

            }

            catch (Exception ex)
            {

            }

            return xmlSerializedTransResp;

        }

        private string CallAPI(UMFTransaction Transaction, UMFMerchant Merchant)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(uriPath);
            string resp = string.Empty;

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                TransactionRequest transRequest = new TransactionRequest();
                transRequest.transaction = Transaction;
                transRequest.merchant = Merchant;

                string json = JsonConvert.SerializeObject(transRequest);
                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = client.PostAsync("api/RapidConnect/SendRequestDummy", httpContent).Result;

                if (response.IsSuccessStatusCode)
                {
                    resp = response.Content.ReadAsStringAsync()
                                               .Result
                                               .Replace("\\", "")
                                               .Trim(new char[1] { '"' });
                }

                return resp;
            }
            catch (WebException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception has occurred while Sending Request on RC Post URL, Exception Type:{0}, Exception Message: {1}", ex.GetType(), ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                return null;
            }

        }
    
        private void SendReversal(UMFMerchant OrigMerchant, UMFTransaction OrigTransaction, string xmlResp)
        {

            UMFMerchant Merchant = OrigMerchant;

            UMFTransaction Transaction = new UMFTransaction();
            Transaction.TransID = Convert.ToInt64(CreateString(8, "0123456789"));
            Transaction.UMFTransactionType = TxnTypeType.Authorization;
            Transaction.UMFFundingSourceType = FndSrcType.Credit;
            Transaction.CardNumber = OrigTransaction.CardNumber;
            Transaction.CardExpMMYY = OrigTransaction.CardExpMMYY;
            Transaction.Amount = OrigTransaction.Amount;            
            Transaction.PaymentType = PymtTypeType.Credit;
            Transaction.TransTypeID = TransactionType.Void;
            Transaction.CardType = OrigTransaction.CardType;
            Transaction.LocalDateTime = DateTime.Now;            
            Transaction.OrigTransID = OrigTransaction.TransID;
            Transaction.OriginalLocalDate = OrigTransaction.LocalDateTime;
            Transaction.ReferenceNumber = OrigTransaction.ReferenceNumber;            

            if (!string.IsNullOrWhiteSpace(OrigTransaction.NetworkAccessInd) && OrigTransaction.NetworkAccessInd == "1")
                Transaction.NetworkAccessInd = "C";

            string csEndTag = "</GMF>";

            XmlDocument doc = new XmlDocument();

            /* Parse the response and take only the XML response only */
            if (xmlResp.Length > 6)
            {
                string response2 = xmlResp;

                int iLoc = response2.IndexOf(csEndTag);

                if (iLoc > 0)
                    response2 = response2.Substring(0, iLoc + csEndTag.Length);

                doc.LoadXml(response2);
            }

            XmlNodeList ndOrigAuthID = doc.GetElementsByTagName("AuthID");

            if (ndOrigAuthID.Count > 0)
            {
                // The tag could be found!
                Transaction.AuthCode = ndOrigAuthID[0].InnerText;
            }

            XmlNodeList ndACIType = doc.GetElementsByTagName("ACI");

            if (ndACIType.Count > 0)
            {
                // The tag could be found!
                Transaction.ACIType = ndACIType[0].InnerText;
            }

            XmlNodeList ndRespCode = doc.GetElementsByTagName("RespCode");

            if (ndRespCode.Count > 0)
            {
                // The tag could be found!
                Transaction.RespCode = ndRespCode[0].InnerText;
            }
            
            XmlNodeList ndOrigSTAN = doc.GetElementsByTagName("STAN");

            if (ndOrigSTAN.Count > 0)
            {
                // The tag could be found!
                Transaction.OrigSTAN = ndOrigSTAN[0].InnerText;
            }

            switch (Transaction.CardType)
            {
                case CardTypeType.Discover:
                    
                    XmlNodeList ndDiscPOSData = doc.GetElementsByTagName("DiscPOSData");

                    if (ndDiscPOSData.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.POSData = ndDiscPOSData[0].InnerText;
                    }

                    XmlNodeList ndDiscNRID = doc.GetElementsByTagName("DiscNRID");

                    if (ndDiscNRID.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.DiscNRID = ndDiscNRID[0].InnerText;
                    }
                   
                    XmlNodeList ndDiscProcCode = doc.GetElementsByTagName("DiscProcCode");

                    if (ndDiscProcCode.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.DiscProcCode = ndDiscProcCode[0].InnerText;
                    }

                    XmlNodeList ndDiscRespCode = doc.GetElementsByTagName("DiscRespCode");

                    if (ndDiscRespCode.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.DiscRespCode = ndDiscRespCode[0].InnerText;
                    }

                    XmlNodeList ndDiscTransQualifier = doc.GetElementsByTagName("DiscTransQualifier");

                    if (ndDiscTransQualifier.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.DiscTransQualifier = ndDiscTransQualifier[0].InnerText;
                    }

                    XmlNodeList ndDiscPOSEntry = doc.GetElementsByTagName("DiscPOSEntry");

                    if (ndDiscPOSEntry.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.DiscPOSEntry = ndDiscPOSEntry[0].InnerText;
                    }

                    break;

                case CardTypeType.Visa:

                    //visa group field for voids
                    XmlNodeList ndTransID = doc.GetElementsByTagName("TransID");

                    if (ndTransID.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.CardTransID = ndTransID[0].InnerText;
                    }

                    break;

                case CardTypeType.MasterCard:

                    XmlNodeList ndBanknetData = doc.GetElementsByTagName("BanknetData");

                    if (ndBanknetData.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.BankNetData = ndBanknetData[0].InnerText;
                    }

                    XmlNodeList ndMCPOSData = doc.GetElementsByTagName("MCPOSData");

                    if (ndMCPOSData.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.POSData = ndMCPOSData[0].InnerText;
                    }

                    break;

                case CardTypeType.Amex:

                    XmlNodeList ndAmexTransID = doc.GetElementsByTagName("AmExTranID");

                    if (ndAmexTransID.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.CardTransID = ndAmexTransID[0].InnerText;
                    }

                    XmlNodeList ndAmExPOSData = doc.GetElementsByTagName("AmExPOSData");

                    if (ndAmExPOSData.Count > 0)
                    {
                        // The tag could be found!
                        Transaction.POSData = ndAmExPOSData[0].InnerText;
                    }

                    break;
            }

            GetResponse(Merchant, Transaction);
        }

        private string GetPinlessXmlData()
        {
            string sCardType = cbCardType.Text;
            string Key = cbTestCase.SelectedItem.ToString();
            Dictionary<string, string> dictData = new Dictionary<string, string>();

            if (dictTests.ContainsKey(Key))
            {
                dictData = dictTests[Key];
            }

            //Merchant object from the UI data
            UMFMerchant Merchant = new UMFMerchant();
            Merchant.MerchantName = "Test RapidConnect";
            Merchant.MerchantStateCode = "CA";
            Merchant.MerchantType = MerchantType.Ecommerce;

            if (dictData.ContainsKey("CustSvcPhoneNumber") || !string.IsNullOrWhiteSpace(tbCustSvcPhoneNumber.Text))
                Merchant.PhoneNumber = !string.IsNullOrWhiteSpace(tbCustSvcPhoneNumber.Text) ? tbCustSvcPhoneNumber.Text : dictData["CustSvcPhoneNumber"].ToString();

            Merchant.URL = dictData["EcommURL"].ToString();

            if (dictData.ContainsKey("MCC") || !string.IsNullOrWhiteSpace(tbMerchCatCode.Text))
                Merchant.MCC = !string.IsNullOrWhiteSpace(tbMerchCatCode.Text) ? tbMerchCatCode.Text : dictData["MCC"].ToString();

            Merchant.MerchantCity = "Irvine";
            Merchant.StoreNumber = "123456";
            Merchant.TerminalNumber = "001";

            if (dictData.ContainsKey("MerchID") || !string.IsNullOrWhiteSpace(tbMerchID.Text))
                Merchant.MerchantNumber = !string.IsNullOrWhiteSpace(tbMerchID.Text) ? tbMerchID.Text : dictData["MerchID"].ToString();

            //Transaction object from the UI data
            UMFTransaction Transaction = new UMFTransaction();
            Transaction.TransID = Convert.ToInt64(CreateString(8, "0123456789"));
            Transaction.UMFTransactionType = TxnTypeType.Authorization;
            Transaction.UMFFundingSourceType = FndSrcType.Credit;
            Transaction.CardNumber = cbAcctNum.SelectedIndex >= 0 ? cbAcctNum.SelectedItem.ToString() : dictData["Account Number"].ToString();
            Transaction.CardExpMMYY = dictData["CardExpiryDate"];
            Transaction.Amount = Convert.ToDecimal(!string.IsNullOrWhiteSpace(tbTxnAmt.Text) ? tbTxnAmt.Text : dictData["Transaction Amount"].ToString());
            Transaction.CVV = !string.IsNullOrWhiteSpace(tbCCVData.Text) ? tbCCVData.Text : dictData["CCV Data"].ToString();
            Transaction.PaymentType = PymtTypeType.PLDebit;
            Transaction.CardType = GetCardType(cbCardType.SelectedIndex >= 0 ? cbCardType.SelectedText : dictData["Card Type"].ToString());
            Transaction.LocalDateTime = DateTime.Now;
            Transaction.PLPayeeAccountNumber = Transaction.CardNumber;
            Transaction.PLPayeeID = "8888";
            Transaction.PLPayeePhoneNumber = "6083382629";
            Transaction.TransTypeID = GetTransTypeID((!string.IsNullOrWhiteSpace(cbTxnType.SelectedText)) ? cbTxnType.SelectedText : dictData["Transaction Type"]);

            if (dictData.ContainsKey("AVS Billing Postal Code") && !string.IsNullOrEmpty(dictData["AVS Billing Postal Code"]))
            {
                Transaction.AVSEnabled = true;
                
                if (dictData.ContainsKey("AVS Billing Postal Code"))
                    Transaction.BillingPostalCode = dictData["AVS Billing Postal Code"].ToString();

                if (dictData.ContainsKey("AVS Billing Address") && !string.IsNullOrEmpty(dictData["AVS Billing Address"]))
                    Transaction.BillingAddress = dictData["AVS Billing Address"].ToString();
            }

            Transaction.LocalDateTime = DateTime.Now;
            Transaction.ReferenceNumber = Transaction.TransID.ToString();
            Transaction.IsRecurring = true;

            /*Transaction request in xml format */
            String xmlSerializedTransReq = string.Empty;

            try
            {
                RequestUMF req = null;

                switch (Transaction.CardType)
                {
                    case CardTypeType.Visa:
                        req = new VisaRequestUMF(Merchant, Transaction);
                        break;
                    case CardTypeType.MasterCard:
                        req = new MCRequestUMF(Merchant, Transaction);
                        break;
                    case CardTypeType.Amex:
                        req = new AmexRequestUMF(Merchant, Transaction);
                        break;
                    case CardTypeType.Discover:
                        req = new DiscoverRequestUMF(Merchant, Transaction);
                        break;
                }

                /* Generate formatted XML data from above auth transaction request.*/
                xmlSerializedTransReq = req.GetXMLData();

            }

            catch (Exception ex)
            {

            }

            return xmlSerializedTransReq;
        }

        

    }
}
