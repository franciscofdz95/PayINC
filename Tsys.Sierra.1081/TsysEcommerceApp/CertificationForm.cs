using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Tsys;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tsys.Sierra1081;
using Tsys.Sierra1081.Records;
using Tsys.Sierra1081.Records.ODG;

namespace TsysEcommerceApp
{
    public partial class CertificationForm : Form
    {
        private delegate void AddListItem(string text);
        MerchantApp app = null;

        bool isL3 = false;

        int Clickcnt = 0;

        public CertificationForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetMerchant();
        }

       // private List<SettlementTransaction> _Transactions = new List<SettlementTransaction>();

        private void ExecuteSettlement(string headerStr, string parameterStr, string detailRecords, string trailerStr, ref string request, ref string responsedata)
        {
            StringBuilder sb = new StringBuilder();
            RemServerObject remServerObject = new RemServerObject();

            #region " BUILD REQUEST "

            request = headerStr + parameterStr + detailRecords + trailerStr;

            #endregion

            responsedata = CertificationForm.HttpPost("https://ssltest.tsysacquiring.net/scripts/gateway.dll?transact ", request);

            sb.Append(string.Format("Response String: {0}", responsedata));

            TrailerRecordResponse response = new TrailerRecordResponse(responsedata);

            if (response.BatchStatus == BatchStatus._00ACCEPTED)
            {
                sb.Append("Batch Status: APPROVED");
            }
            else
            {
                sb.Append("Batch Status: DECLINED");
            }

            sb.Append("</br>");

        }

        private void ProcessTsysTransactionswithL3()
        {
            string req = "";
            string respStr = "";

            ResponseCC resp = new ResponseCC();
            CreditCardTransaction trans = new CreditCardTransaction();
            Random random = new Random();

            int transid = random.Next(1000, 9999);

            switch (Clickcnt)
            {

                case 1:
                    
                    #region Script#1

                    //Auth process
                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = .52m;
                    trans.TransID = transid;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;
                    trans.CardCVV2 = "999";

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Auth Request "+ Clickcnt+": " + req);
                    AddLstItem("Auth Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion
                    
                    break;

                case 2:

                    #region Script#2

                    trans = new CreditCardTransaction();

                    //Auth process
                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = .53m;
                    trans.TransID = 6002;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardCVV2 = "998";
                    trans.CardType = CardType.CT_305_MasterCard_05_16;
                    trans.LineItemCount = 2;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);
                    
                    AddLstItem("**************************************************************");
                    AddLstItem("Auth Request "+ Clickcnt+": " + req);
                    AddLstItem("Auth Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 3:

                    #region Script#3

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 1.50m;
                    trans.TransID = 6003;
                    trans.CardNumber = "371449635392376";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardCVV2 = "9997";
                    trans.CardType = CardType.CT_307_AMEX_03_15;                    

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);
                    
                    AddLstItem("**************************************************************");
                    AddLstItem("Auth Request "+ Clickcnt+": " + req);
                    AddLstItem("Auth Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 4:

                    #region Script#4

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 11.12m;
                    trans.TransID = 6004;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardCVV2 = "999";
                    trans.CardType = CardType.CT_306_VISA_04_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 5:

                    #region Script#5

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 11.10m;
                    trans.TransID = 6005;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardCVV2 = "998";
                    trans.CardType = CardType.CT_305_MasterCard_05_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    //CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 6:

                    #region Script#6

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 10.01m;
                    trans.TransID = 6006;
                    trans.CardNumber = "6011000993026909";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;                    
                    trans.CardType = CardType.CT_302_Discover_06_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 7:

                    #region Script#7

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 7.05m;
                    trans.TransID = 6008;
                    trans.CardNumber = "371449635392376";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardCVV2 = "9997";
                    trans.CardType = CardType.CT_307_AMEX_03_15;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 8:

                    #region Script#8

                    trans = new CreditCardTransaction();

                    //fill in trans

                    trans.Merchant = app;
                    trans.Amount = 6.00m;
                    trans.TransID = 6007;
                    trans.CardNumber = "30551555151618";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardCVV2 = "996";
                    trans.CardType = CardType.CT_310_Diners_03_14;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 9:

                    #region Script#9

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 10.00m;
                    trans.TransID = 6009;
                    trans.CardNumber = "6011000993026909";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardCVV2 = "996";
                    trans.CardType = CardType.CT_302_Discover_06_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 10:

                    #region Script#10

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 6.50m;
                    trans.TransID = 6010;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;                    
                    trans.CardCVV2 = "123";
                    trans.LineItemCount = 0;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 11:

                    #region Script#11

                    trans = new CreditCardTransaction();

                    //fill in trans
                    
                    trans.Merchant = app;
                    trans.Amount = 9.67m;
                    trans.TransID = 6011;
                    trans.CardNumber = "3530142019945859";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_309_JCB_03_16;
                    trans.CardCVV2 = "996";

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 12:

                    #region Script#12
                    
                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 8.88m;
                    trans.TransID = 6012;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_305_MasterCard_05_16;
                    trans.CardCVV2 = "998";

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);
                    
                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 13:

                    #region Script#13

                    trans = new CreditCardTransaction();

                    //fill in trans
                                        
                    trans.Merchant = app;
                    trans.Merchant.Classification = "13";
                    trans.Amount = 0.83m;
                    trans.TransID = 6013;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;
                    trans.CardCVV2 = "999";
                    trans.LineItemCount = 0;

                    //G3V14 = "";
                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 14:

                    #region Script#14

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Merchant.Classification = "14";
                    trans.Amount = 9.00m;
                    trans.TransID = 6014;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_305_MasterCard_05_16;
                    trans.CardCVV2 = "998";

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;


                case 15:

                    #region Script#15

                    trans = new CreditCardTransaction();

                    //fill in trans

                    trans.Merchant = app;
                    trans.Merchant.Classification = "15";
                    trans.Amount = 0.82m;
                    trans.TransID = 6015;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;
                    trans.CardCVV2 = "123";
                    trans.LineItemCount = 0;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 16:

                    #region Script#16

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Merchant.Classification = "16";
                    trans.Amount = 10.00m;
                    trans.TransID = 6016;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_305_MasterCard_05_16;
                    trans.CardCVV2 = "998";

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 17:

                    #region Script#17

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Merchant.Classification = "";
                    trans.Amount = 2.00m;
                    trans.TransID = 6017;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeRecurring;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 18:

                    #region Script#18

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 3.00m;
                    trans.TransID = 6018;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeRecurring;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_305_MasterCard_05_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 19:

                    #region Script#19

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 4.00m;
                    trans.TransID = 6019;
                    trans.CardNumber = "6011000993026909";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeRecurring;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_302_Discover_06_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 20:

                    #region Script#20

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 5.00m;
                    trans.TransID = 6020;
                    trans.CardNumber = "371449635392376";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeRecurring;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_307_AMEX_03_15;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 21:

                    #region Script#21

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 11.10m;
                    trans.TransID = 6021;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeRecurring;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    //CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 22:

                    #region Script#22

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 15.00m;
                    trans.TransID = 6022;
                    trans.CardNumber = "371449635392376";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeRecurring;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_307_AMEX_03_15;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    //CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 23:

                    #region Script#23

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Merchant.Classification = "";
                    trans.Amount = 6.00m;
                    trans.TransID = 6023;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeInstallment;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 24:

                    #region Script#24

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 7.00m;
                    trans.TransID = 6024;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeInstallment;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_305_MasterCard_05_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 25:

                    #region Script#25

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 8.00m;
                    trans.TransID = 6025;
                    trans.CardNumber = "6011000993026909";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeInstallment;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_302_Discover_06_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 26:

                    #region Script#26

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 9.00m;
                    trans.TransID = 6026;
                    trans.CardNumber = "371449635392376";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeInstallment;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_307_AMEX_03_15;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 27:

                    #region Script#27

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 11.10m;
                    trans.TransID = 6027;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeInstallment;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_305_MasterCard_05_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    //CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 28:

                    #region Script#28

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 15.00m;
                    trans.TransID = 6028;
                    trans.CardNumber = "371449635392376";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCChargeInstallment;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_307_AMEX_03_15;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;
                    resp.TransTypeID = trans.TransTypeID;
                    //CreateSettlementForL3(resp);

                    #endregion

                    break;

                case 29:

                    #region Script#29

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 11.12m;
                    trans.TransID = 6029;
                    trans.CardNumber = "4012000098765439";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_306_VISA_04_16;

                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");
                    
                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = 5.00m;

                    CreateSettlementForL3(resp);

                    //reversal
                    trans.Amount = 6.12m;
                    trans.TransID = 6030;
                    trans.TransTypeID = TransTypeID.CCVoid;

                    resp = TsysServerObject.ExecuteTransactionwithResponse(trans, resp, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");
                    
                    #endregion

                    break;

                case 30:

                    #region Script#30

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 6.00m;
                    trans.TransID = 6031;
                    trans.CardNumber = "30551555151618";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_310_Diners_03_14;
                    
                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");
                    
                    trans.Amount = 6.00m;
                    trans.TransID = 6032;
                    trans.TransTypeID = TransTypeID.CCVoid;

                    resp = TsysServerObject.ExecuteTransactionwithResponse(trans, resp, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;

                    #endregion

                    break;

                case 31:

                    #region Script#31

                    trans = new CreditCardTransaction();

                    //fill in trans
                    trans.Merchant = app;
                    trans.Amount = 8.88m;
                    trans.TransID = 6033;
                    trans.CardNumber = "5499740000000057";
                    trans.CardExpDateMMYY = "1220";
                    trans.TransTypeID = TransTypeID.CCAuthorize;
                    trans.EntryMode = Constants.ENTRYMODE_MANUAL;
                    trans.CardType = CardType.CT_305_MasterCard_05_16;
                    trans.LineItemCount = 0;
                    
                    resp = TsysServerObject.ExecuteTransaction(trans, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");
                    
                    trans.Amount = 6.00m;
                    trans.TransID = 6033;
                    trans.TransTypeID = TransTypeID.CCVoid;

                    resp = TsysServerObject.ExecuteTransactionwithResponse(trans, resp, ref req, ref respStr);

                    AddLstItem("**************************************************************");
                    AddLstItem("Request" + Clickcnt + ": " + req);
                    AddLstItem("Response" + Clickcnt + ": " + respStr);
                    AddLstItem("**************************************************************");

                    //Settlement process
                    resp.CardNumber = trans.CardNumber;
                    resp.TransactionAmount = trans.Amount;

                    #endregion

                    break;

                default:

                    //Settlement process
                    CreateSettlementForL3(null);

                    break;

            }
        }

        private void CreateSettlementForL3(ResponseCC resp)
        {
            Random random = new Random();
            
            int batchNum = random.Next(1, 1000);

            DetailRecord detail = null;
            TrailerRecord trailer = null;

            string headerRequest = string.Empty;
            string paramRequest = string.Empty;
            string detailRequest = string.Empty;
            string trailerRequest = string.Empty;
            string req = "";
            string respStr = "";
            string lineItemRequests = string.Empty;
            int lineItemCount = 0;

            SettlementTransactionCode transCode = SettlementTransactionCode.PurchaseCNP;

            switch (Clickcnt)
            {
                case 1:

                    #region Test 1

                    //get the detail request
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = .52m;
                    detail.DR_24AuthorizedAmount = .52m;

                    detail.SetOptionalDataGroup(new ODG22("0",0m,""));
                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));
                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 2:

                    #region Test 2

                    //get the detail request
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = .53m;
                    detail.DR_24AuthorizedAmount = .53m;

                    detail.SetOptionalDataGroup(new ODG22("0", 0m, ""));
                    detail.SetOptionalDataGroup(new ODG41("PON", " ", 25, typeof(string)));
                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 3:

                    #region Test 3

                    //create detail record - we'll assume the merchant is an ecommerce merchant

                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 1.50m;
                    detail.DR_24AuthorizedAmount = 1.50m;

                    detail.SetOptionalDataGroup(new ODG21("","","", 0m, ""));
                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));
                    detail.SetOptionalDataGroup(new ODG39("", 0m));

                    #endregion

                    break;

                case 4:

                    #region Test 4

                    //create detail record - we'll assume the merchant is an ecommerce merchant

                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 11.12m;
                    detail.DR_24AuthorizedAmount = 11.12m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));
                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));

                    #endregion

                    break;

                //case 5:

                //    #region Test 5

                //    //create detail record - we'll assume the merchant is an ecommerce merchant
                   
                //    transCode = SettlementTransactionCode.PurchaseCNP;
                //    detail = GetDetail(resp, transCode);

                //    detail.DR_06CardholderIdentificationCode = "N";
                //    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                //    detail.DR_07AccountDataSourceCode = "T";
                //    detail.DR_23SettlementAmount = 5.55m;
                //    detail.DR_24AuthorizedAmount = 5.55m;

                //    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                //    #endregion

                //    break;

                case 6:

                    #region Test 6
                   
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 10.01m;
                    detail.DR_24AuthorizedAmount = 10.01m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 7:

                    #region test7

                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 7.05m;
                    detail.DR_24AuthorizedAmount = 7.05m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 8:

                    #region Test 8
                                        
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 6.00m;
                    detail.DR_24AuthorizedAmount = 6.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 9:

                    #region Test 9

                    //create detail record - we'll assume the merchant is an ecommerce merchant                  
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 10.00m;
                    detail.DR_24AuthorizedAmount = 10.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 10:

                    #region Test 10

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                     transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 6.50m;
                    detail.DR_24AuthorizedAmount = 6.50m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));
                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));

                    #endregion

                    break;

                case 11:

                    #region Test 11

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 9.67m;
                    detail.DR_24AuthorizedAmount = 9.67m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 12:

                    #region Test 12

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 8.88m;
                    detail.DR_24AuthorizedAmount = 8.88m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 13:

                    #region Test 13

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 0.83m;
                    detail.DR_24AuthorizedAmount = 0.83m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "5"));
                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));

                    #endregion
                    
                    break;

                case 14:

                    #region Test 14

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 9.00m;
                    detail.DR_24AuthorizedAmount = 9.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 15:

                    #region Test 15

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 0.82m;
                    detail.DR_24AuthorizedAmount = 0.82m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "6"));
                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));

                    #endregion

                    break;
                    
                case 16:

                    #region Test 16

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 10.00m;
                    detail.DR_24AuthorizedAmount = 10.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 17:

                    #region Test 17

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 2.00m;
                    detail.DR_24AuthorizedAmount = 2.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "2"));

                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));

                    #endregion

                    break;


                case 18:

                    #region Test 18

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 3.00m;
                    detail.DR_24AuthorizedAmount = 3.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "2"));

                    #endregion

                    break;


                case 19:

                    #region Test 19

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 4.00m;
                    detail.DR_24AuthorizedAmount = 4.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "2"));

                    #endregion

                    break;


                case 20:

                    #region Test 20

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 5.00m;
                    detail.DR_24AuthorizedAmount = 5.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "2"));

                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));

                    #endregion

                    break;


                //case 21:

                //    #region Test 21

                //    //create detail record - we'll assume the merchant is an ecommerce merchant
                //    transCode = SettlementTransactionCode.PurchaseCNP;
                //    detail = GetDetail(resp, transCode);

                //    detail.DR_06CardholderIdentificationCode = "N";
                //    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                //    detail.DR_07AccountDataSourceCode = "T";
                //    detail.DR_23SettlementAmount = 5.55m;
                //    detail.DR_24AuthorizedAmount = 5.55m;

                //    detail.SetOptionalDataGroup(new ODG12(0, 0, "2"));

                //    #endregion

                //    break;


                //case 22:

                //    #region Test 22

                //    //create detail record - we'll assume the merchant is an ecommerce merchant
                //    transCode = SettlementTransactionCode.PurchaseCNP;
                //    detail = GetDetail(resp, transCode);

                //    detail.DR_06CardholderIdentificationCode = "N";
                //    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                //    detail.DR_07AccountDataSourceCode = "T";
                //    detail.DR_23SettlementAmount = 7.50m;
                //    detail.DR_24AuthorizedAmount = 7.50m;

                //    detail.SetOptionalDataGroup(new ODG12(0, 0, "2"));

                //    #endregion

                //    break;


                case 23:

                    #region Test 23

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 6.00m;
                    detail.DR_24AuthorizedAmount = 6.00m;

                    detail.SetOptionalDataGroup(new ODG12(2, 5, "3"));

                    detail.SetOptionalDataGroup(new ODG41("SQI", " ", 1, typeof(string)));

                    #endregion

                    break;

                case 24:

                    #region Test 24

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 7.00m;
                    detail.DR_24AuthorizedAmount = 7.00m;

                    detail.SetOptionalDataGroup(new ODG12(9, 22, "3"));

                    #endregion

                    break;

                case 25:

                    #region Test 25

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 8.00m;
                    detail.DR_24AuthorizedAmount = 8.00m;

                    detail.SetOptionalDataGroup(new ODG12(5, 55, "3"));

                    #endregion

                    break;

                case 26:

                    #region Test 26

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 9.00m;
                    detail.DR_24AuthorizedAmount = 9.00m;

                    detail.SetOptionalDataGroup(new ODG12(8, 12, "3"));

                    #endregion

                    break;

                //case 27:

                //    #region Test 27

                //    //create detail record - we'll assume the merchant is an ecommerce merchant
                //    transCode = SettlementTransactionCode.PurchaseCNP;
                //    detail = GetDetail(resp, transCode);

                //    detail.DR_06CardholderIdentificationCode = "N";
                //    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                //    detail.DR_07AccountDataSourceCode = "T";
                //    detail.DR_23SettlementAmount = 5.55m;
                //    detail.DR_24AuthorizedAmount = 5.55m;

                //    detail.SetOptionalDataGroup(new ODG12(15, 22, "3"));

                //    #endregion

                //    break;

                //case 28:

                //    #region Test 28

                //    //create detail record - we'll assume the merchant is an ecommerce merchant
                //    transCode = SettlementTransactionCode.PurchaseCNP;
                //    detail = GetDetail(resp, transCode);

                //    detail.DR_06CardholderIdentificationCode = "N";
                //    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                //    detail.DR_07AccountDataSourceCode = "T";
                //    detail.DR_23SettlementAmount = 7.50m;
                //    detail.DR_24AuthorizedAmount = 7.50m;

                //    detail.SetOptionalDataGroup(new ODG12(11, 12, "3"));

                //    #endregion

                //    break;


                case 29:

                    #region Test 29

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = GetDetail(resp, transCode);

                    detail.DR_06CardholderIdentificationCode = "N";
                    //DR_07AccountDataSourceCode sets the entry mode to "Manual"
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_23SettlementAmount = 5.00m;
                    detail.DR_24AuthorizedAmount = 5.00m;

                    detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 32:

                    //***Credit/Return transactions***//
                    #region Test 32


                    transCode = SettlementTransactionCode.CreditReturn;

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    detail = new DetailRecord(transCode, true);

                    detail.DR_06CardholderIdentificationCode = "N";
                    detail.DR_07AccountDataSourceCode = "T"; 
                    detail.DR_08CardholderAccountNumber = "4012000098765439";
                    detail.DR_09RequestedACI = "Y";
                    detail.DR_10ReturnedACI = " ";
                    detail.DR_11AuthorizationSourceCode = "9"; //default value for credits                     
                    detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
                    detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
                    detail.DR_23SettlementAmount = 8.00m;
                    detail.DR_24AuthorizedAmount = 0.00m;
                    detail.DR_13ResponseCode = " ";
                    detail.DR_12TransactionSequenceNumber = "0001";
                    detail.DR_14ApprovalCode = "";
                    detail.DR_17AVSResultCode = "0";
                    detail.DR_18TransactionIdentifier = "0";
                    detail.DR_19ValidationCode = "";
                    detail.DR_21TransactionStatusCode = "00";
                    detail.DR_15LocalTransactionDate = DateTime.Now;
                    detail.DR_16LocalTransactionTime = DateTime.Now;

                    detail.SetOptionalDataGroup(new ODG32()
                    {
                        CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
                        CardDataInputCapability = CardDataInputCapability.Manual,
                        CardCaptureCapability = CardCaptureCapability.NoCapture,
                        CardDataInputMode = CardDataInputMode.ManualInput,
                        CardDataOutputCapability = CardDataOutputCapability.None,
                        CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
                        CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
                        CardHolderPresentData = CardHolderPresentData.NotPresent,
                        CardPresentData = CardPresentData.NotPresent,
                        PinCaptureCapability = PINCaptureCapability.NoPIN,
                        TerminalDataOutputCapability = TerminalDataOutputCapability.None,
                        TerminalOperatingEnv = TerminalOperatingEnv.NoTerminal
                    });

                    ////I don't really need to build ODG 23, the DetailRecord class will automatically add it for me once I add an ODG greater than 24
                    detail.SetOptionalDataGroup(new ODG38("001", ""));

                    #endregion

                    break;

                case 33:

                    #region Test 33

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.CreditReturn;
                    detail = new DetailRecord(transCode, true);

                    detail.DR_06CardholderIdentificationCode = "N";
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_08CardholderAccountNumber = "5499740000000057";
                    detail.DR_09RequestedACI = "Y";
                    detail.DR_10ReturnedACI = " ";
                    detail.DR_11AuthorizationSourceCode = "9"; //default value for credits                     
                    detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
                    detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
                    detail.DR_23SettlementAmount = 9.00m;
                    detail.DR_24AuthorizedAmount = 0.00m;
                    detail.DR_13ResponseCode = " ";
                    detail.DR_12TransactionSequenceNumber = "0002";
                    detail.DR_14ApprovalCode = "";
                    detail.DR_17AVSResultCode = "0";
                    detail.DR_18TransactionIdentifier = "0";
                    detail.DR_19ValidationCode = "";
                    detail.DR_21TransactionStatusCode = "00";
                    detail.DR_15LocalTransactionDate = DateTime.Now;
                    detail.DR_16LocalTransactionTime = DateTime.Now;
                    
                    detail.SetOptionalDataGroup(new ODG32()
                    {
                        CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
                        CardDataInputCapability = CardDataInputCapability.Manual,
                        CardCaptureCapability = CardCaptureCapability.NoCapture,
                        CardDataInputMode = CardDataInputMode.ManualInput,
                        CardDataOutputCapability = CardDataOutputCapability.None,
                        CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
                        CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
                        CardHolderPresentData = CardHolderPresentData.NotPresent,
                        CardPresentData = CardPresentData.NotPresent,
                        PinCaptureCapability = PINCaptureCapability.NoPIN,
                        TerminalDataOutputCapability = TerminalDataOutputCapability.None,
                        TerminalOperatingEnv = TerminalOperatingEnv.NoTerminal
                    });

                    #endregion

                    break;

                case 34:

                    //***Offline/Force entry***//
                    #region Test 34

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = new DetailRecord(transCode, true);

                    detail.DR_06CardholderIdentificationCode = "N";
                    detail.DR_07AccountDataSourceCode = "T";//manual
                    detail.DR_11AuthorizationSourceCode = "E";

                    detail.DR_23SettlementAmount = 3.33m;
                    detail.DR_24AuthorizedAmount = 0.00m;
                    detail.DR_14ApprovalCode = "T12345";
                    detail.DR_08CardholderAccountNumber = "5499740000000057";
                    detail.DR_09RequestedACI = "Y";
                    detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
                    detail.DR_21TransactionStatusCode = "00";                                                // 
                    detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0                                       
                    detail.DR_10ReturnedACI = " ";
                    detail.DR_13ResponseCode = " ";
                    detail.DR_12TransactionSequenceNumber = "0003";
                    detail.DR_17AVSResultCode = "0";
                    detail.DR_18TransactionIdentifier = "0";
                    detail.DR_19ValidationCode = "";
                    detail.DR_15LocalTransactionDate = DateTime.Now;
                    detail.DR_16LocalTransactionTime = DateTime.Now;
                    
                   // detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    #endregion

                    break;

                case 35:

                    #region Test 35

                    //create detail record - we'll assume the merchant is an ecommerce merchant
                    transCode = SettlementTransactionCode.PurchaseCNP;
                    detail = new DetailRecord(transCode, true);

                    detail.DR_06CardholderIdentificationCode = "N";
                    detail.DR_07AccountDataSourceCode = "T";
                    detail.DR_14ApprovalCode = "D60110";
                    detail.DR_11AuthorizationSourceCode = "E";
                    detail.DR_08CardholderAccountNumber = "6011000993026909";
                    detail.DR_09RequestedACI = "Y";
                    detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
                    detail.DR_21TransactionStatusCode = "00";                                                // 
                    detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
                    detail.DR_23SettlementAmount = 10.01m;
                    detail.DR_24AuthorizedAmount = 0.00m;
                    detail.DR_10ReturnedACI = " ";
                    detail.DR_13ResponseCode = " ";
                    detail.DR_12TransactionSequenceNumber = "0004";
                    detail.DR_17AVSResultCode = "0";
                    detail.DR_18TransactionIdentifier = "0";
                    detail.DR_19ValidationCode = "";
                    detail.DR_15LocalTransactionDate = DateTime.Now;
                    detail.DR_16LocalTransactionTime = DateTime.Now;

                    //detail.SetOptionalDataGroup(new ODG12(0, 0, "7"));

                    break;

                    #endregion

            }

            if (Clickcnt <= 35)
            {
                //get the header request            
                headerRequest = GetHeader(batchNum + Clickcnt);

                //get the parameter request
                paramRequest = GetParameter(transCode);

                //get the detail request
                detailRequest = detail.BuildRecord(false);
                
                //create trailer
                trailer = new TrailerRecord(isL3);
                trailer.TR_05BatchTransmissionDate = DateTime.Now;
                trailer.TR_06BatchNumber = batchNum + Clickcnt;
                trailer.AddTransaction(detail);

                trailerRequest = trailer.BuildRecord(true);

                ExecuteSettlement(headerRequest, paramRequest, detailRequest, trailerRequest, ref req, ref respStr);

                AddLstItem("**************************************************************");
                AddLstItem("Settlement Request " + Clickcnt + ": " + req);
                AddLstItem("Settlement Response " + Clickcnt + ": " + respStr);
                AddLstItem("**************************************************************");

            }

        }

        private string GetHeader(int batchNum)
        {
            //create header record
            HeaderRecord header = new HeaderRecord(isL3);
            header.HR_05AcquirerBIN = "999995";
            header.HR_06AgentBankNumber = "000000";
            header.HR_07AgentChainNumber = "111111";
            header.HR_08MerchantNumber = "888000001521";
            header.HR_09StoreNumber = "5999";
            header.HR_10TerminalNumber = "1515";
            header.HR_16BatchTransmissionDate = DateTime.Now;
            header.HR_17BatchNumber = batchNum;
            header.HR_18BlockingIndicator = "0";

            ////create header request using header record
            return header.BuildRecord(false);
        }

        private string GetParameter(SettlementTransactionCode transCode)
        {
            //create parameter record
            ParameterRecord parameter = new ParameterRecord(transCode, isL3);
            parameter.PR_06CityCode = "92606";
            parameter.PR_07MerchantCategoryCode = "5999";
            parameter.PR_08MerchantName = "PAYSAFE";
            parameter.PR_09MerchantCity = "222-222-2222";// "IRVINE";
            parameter.PR_11MerchantLocationNumber = "00001";
            parameter.PR_10MerchantState = "CA";
            parameter.PR_05CountryCode = "840";
            parameter.PR_12TerminalIDNumber = "71133433";

            ////build parameter request from parameter record
            return parameter.BuildRecord(false);
        }

        private DetailRecord GetDetail(ResponseCC resp, SettlementTransactionCode transCode)
        {
            // odgs 1,2,4-11,13-21,24,28-31,33,34,35,,37,39-48 are not used..

            //ODG25 = isL3 && (txnRecord.isVisaFamily() || txnRecord.isMasterCard());
            //ODG26 = isL3 && txnRecord.isVisaFamily();
            //ODG27 = isL3 && txnRecord.isMasterCard();
            //ODG32 = StringUtils.isNotBlank(getAuthProperty(txnRecord, PaymentAgentConstants.POS_DATA));
            //ODG36 = isDDSupported(txnRecord);
            //ODG38 = txnRecord.isVisaFamily() && txnRecord.isSettle();
            ////All Visa transactions & ////All MasterCard Level 2/3 transactions & ////Masterpass type transactions & ////MasterCard payment facilitator account
            //ODG41 = txnRecord.isVisaFamily() || (txnRecord.isMasterCard() && isLevel3) || StringUtils.isNotBlank(txnRecord.getMasterpassWalletIndicator()) || isMasterCardPaymentFacilitatorTxn(mBatchInfo, txnRecord);
            //ODG3 = true && !group25Flag;            
            //ODG12 = true && !group25Flag;
            //ODG17 = StringUtils.isNotBlank(ucafInd) && StringUtils.length(ucafInd) == 1;

            //create detail record - we'll assume the merchant is an ecommerce merchant
            DetailRecord detail = new DetailRecord(transCode, isL3);

            // need to parse the data to get this value
            string[] Date = resp.MerchantData.Split('|');

            detail.DR_08CardholderAccountNumber = resp.CardNumber;
            if(resp.TransTypeID != TransTypeID.CCChargeRecurring && resp.TransTypeID != TransTypeID.CCChargeInstallment)
                detail.DR_09RequestedACI = "Y";
            else
                detail.DR_09RequestedACI = "R";
            detail.DR_10ReturnedACI = resp.AuthorizationCharID; //from authorization
            detail.DR_11AuthorizationSourceCode = Date[0].ToString(); //from authorization                       
            detail.DR_12TransactionSequenceNumber = resp.TransactionID; // this is the transaction ID from the authorization
            detail.DR_13ResponseCode = resp.ResponseCode;// ***field 08 Response Code (4.113): Transactions..ResponseCode (required for settlement)
            detail.DR_14ApprovalCode = resp.AuthorizationCode; //auth code from authorization

            if (Date.Length > 1)
            {
                detail.DR_15LocalTransactionDate = new DateTime(int.Parse(Date[1].Substring(4, 2)), int.Parse(Date[1].Substring(0, 2)), int.Parse(Date[1].Substring(2, 2)));
                detail.DR_16LocalTransactionTime = new DateTime(int.Parse(Date[1].Substring(4, 2)), int.Parse(Date[1].Substring(0, 2)), int.Parse(Date[1].Substring(2, 2)), int.Parse(Date[1].Substring(6, 2)), int.Parse(Date[1].Substring(8, 2)), int.Parse(Date[1].Substring(10, 2)));
            }

            detail.DR_17AVSResultCode = resp.AVSResponseCode;
            detail.DR_18TransactionIdentifier = resp.Table14Data;
            detail.DR_19ValidationCode = resp.ValidationCode;
            detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
            detail.DR_21TransactionStatusCode = "00";                                                 
            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0

            //set up L2
            if (isL3)
            {
                detail.SetOptionalDataGroup(new ODG25()
                {
                    TotalAuthAmt = resp.TransactionAmount,
                    PurchaseIdFormatCode = PurchaseIdentifierFormat.DirectMarketing,
                    PurchaseIdentifier = resp.TransactionID,
                    TaxFlag = LocalTaxIncludedFlag.SalesTaxNotProvided,
                    LocalTaxAmt = 0.00m,
                    NationalTaxIncluded = false,
                    NationalTaxAmt = 0.00m,
                    PurchaseOrderNo = ""
                });

            }
            else
            {
                detail.SetOptionalDataGroup(new ODG3(resp.TransactionAmount, "1", resp.TransactionID));  
            }


            if (detail.DR_07AccountDataSourceCode == "T")
            {
                detail.SetOptionalDataGroup(new ODG32()
                {
                    CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
                    CardDataInputCapability = CardDataInputCapability.Manual,
                    CardCaptureCapability = CardCaptureCapability.NoCapture,
                    CardDataInputMode = CardDataInputMode.ManualInput,
                    CardDataOutputCapability = CardDataOutputCapability.None,
                    CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
                    CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
                    CardHolderPresentData = CardHolderPresentData.NotPresent,
                    CardPresentData = CardPresentData.NotPresent,
                    PinCaptureCapability = PINCaptureCapability.NoPIN,
                    TerminalDataOutputCapability = TerminalDataOutputCapability.None,
                    TerminalOperatingEnv = TerminalOperatingEnv.NoTerminal
                });
            }

            if (resp.CardNumber == "4012000098765439") // use for visa only
            {
                ////I don't really need to build ODG 23, the DetailRecord class will automatically add it for me once I add an ODG greater than 24
                detail.SetOptionalDataGroup(new ODG38("001", resp.CAVVResponseMessage));
            }

            return detail;
        }

        private void btnLevel3_Click(object sender, EventArgs e)
        {
            try
            {                
                while (Clickcnt < 35)
                {
                    Clickcnt += 1;
                    ProcessTsysTransactionswithL3();
                }
            }
            catch (ThreadAbortException)
            {
                AddLstItem(string.Format("{0} Thread[{1}] - Thread aborted.", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Thread.CurrentThread.ManagedThreadId));
            }
            catch (Exception ex)
            {
                AddLstItem(string.Format("{0} Thread[{2}] - An Exception has occured in ExecuteTransactions: {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ex.Message, Thread.CurrentThread.ManagedThreadId));
                AddLstItem(string.Format("{0} Thread[{2}] - Stack trace: {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ex.StackTrace, Thread.CurrentThread.ManagedThreadId));
            }
        }

        //initailize merchant
        private void GetMerchant()
        {
            app = new MerchantApp();

            //put in Tsys test merchant parameters
            app.Tsys_AcquirerBin = "999995";
            app.Tsys_AgentBank = "000000";
            app.Tsys_AgentChain = "111111";
            app.Tsys_MerchantNumber = "888000001521";
            app.Tsys_StoreNumber = "5999";
            app.Tsys_TerminalNumber = "1515";
            app.TID = "71133433";
            app.BusinessDBAName = "Test 123";
            app.BusinessDBAPhone = "222-222-2222";
            app.BusinessZip = "92506";
            app.SicCode = "5999";
            app.BusinessState = "CA";
            app.BusinessCity = "Irvine";
            app.Classification = ""; //E-Commerce
        }

        private void AddLstItem(string text)
        {
            if (this.lstResults.InvokeRequired)
            {
                this.lstResults.Invoke(new AddListItem(AddLstItem), text);
            }
            else
            {
                this.lstResults.Items.Insert(0, text);
            }
        }


        private static string HttpPost(string uri, string parameters)
        {
            HttpWebRequest webRequest = null;
            try
            {
                #region " Post Request "

                Uri uriTsys = new Uri(uri);

                webRequest = (HttpWebRequest)WebRequest.Create(uriTsys);
                webRequest.Method = "POST";

                webRequest.ContentType = "x-Visa-II/x-settle";
                webRequest.ContentLength = parameters.Length;

                byte[] byteArray = Encoding.UTF8.GetBytes(parameters);

                Stream postStream = webRequest.GetRequestStream();
                postStream.Write(byteArray, 0, parameters.Length);
                postStream.Close();

                #endregion
            }
            catch (WebException ex)
            {
                // TODO: log exception here?
                // throw ex;
                return null;
            }

            try // Get the Response
            {
                if (webRequest == null)
                {
                    // TODO: log exception here?
                    // throw ex;
                    return null;
                }
                else
                {
                    WebResponse webResponse = webRequest.GetResponse();

                    if (webResponse == null)
                        return null;

                    StreamReader sr = new StreamReader(webResponse.GetResponseStream());

                    return sr.ReadToEnd().Trim();
                }
            }
            catch (WebException ex)
            {
                // TODO: log exception here?
                // throw ex;
                return null;
            }
        }
    }

    public class SettlementTransaction
    {
        public ResponseCC Response
        {
            get;
            set;
        }

        /// <summary>
        /// must be four digits
        /// </summary>
        public string TransID
        {
            get;
            set;
        }

        public string CardNumber
        {
            get;
            set;
        }

        public decimal Amount
        {
            get;
            set;
        }

        public string TransactionCode
        {
            get;
            set;
        }

        public string EntryMode
        {
            get;
            set;
        }
    }

}
