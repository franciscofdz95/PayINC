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
using TsysTestApp.Certification;
using TsysTestApp;
using log4net;
using Tsys.Sierra1081.Logging;

namespace TsysTestApp
{
    public partial class CertificationForm : Form
    {
        private delegate void AddListItem(string text);
        MerchantApp app = null;
        private static ILog _TsysSettlementLog = log4net.LogManager.GetLogger("Job.TsysSettlement");
        private static ILogging _Log = new TASCertLog(_TsysSettlementLog);


        int Clickcnt = 0;

        public CertificationForm()
        {
            InitializeComponent();

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetMerchant();
        }

        private List<SettlementTransaction> _Transactions = new List<SettlementTransaction>();

        public void ExecuteSettlement(string headerStr, string parameterStr, string detailRecords, string trailerStr, ref string request, ref string responsedata)
        {
            StringBuilder sb = new StringBuilder();
            RemServerObject remServerObject = new RemServerObject();

            #region " BUILD REQUEST "

            request = headerStr + parameterStr + detailRecords + trailerStr;

            #endregion

            responsedata = CertificationForm.HttpPost("https://ssltest.tsysacquiring.net/scripts/gateway.dll?transact", request);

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

        //private void ProcessTsysTransactionswithL3()
        //{
        //    string req = "";
        //    string respStr = "";

        //    ResponseCC resp = new ResponseCC();
        //    CreditCardTransaction trans = new CreditCardTransaction();

        //    switch (Clickcnt)
        //    {

        //        case 1:
                    
        //            #region Script#1

        //            //Auth process
        //            //fill in trans
        //            app.Classification = "00";
        //            trans.Merchant = app;
        //            trans.Amount = .53m;
        //            trans.TransID = 6001;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_SWIPE;
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.LineItemCount = 0;
        //            trans.TrackData2 = "4012000098765439=20121011796251900000";

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Auth Request "+ Clickcnt+": " + req);
        //            AddLstItem("Auth Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion

        //            break;

        //        case 2:

        //            #region Script#2

        //            trans = new CreditCardTransaction();

        //            //Auth process
        //            //fill in trans
        //            app.Classification = "00";
        //            trans.Merchant = app;
        //            trans.Amount = .53m;
        //            trans.TransID = 6002;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.CardCVV2 = "999";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.LineItemCount = 2;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);
                    
        //            AddLstItem("**************************************************************");
        //            AddLstItem("Auth Request "+ Clickcnt+": " + req);
        //            AddLstItem("Auth Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion

        //            break;

        //        case 3:

        //            #region Script#3

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = .53m;
        //            trans.TransID = 6003;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.BillingZip = "85284";
        //            trans.BillingAddress = "8320";
        //            trans.CardCVV2 = "999";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.LineItemCount = 2;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);
                    
        //            AddLstItem("**************************************************************");
        //            AddLstItem("Auth Request "+ Clickcnt+": " + req);
        //            AddLstItem("Auth Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion
                    
        //            break;

        //        case 4:

        //            #region Script#4

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = .53m;
        //            trans.TransID = 6004;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.BillingZip = "85284";
        //            trans.BillingAddress = "1234";
        //            trans.CardCVV2 = "999";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.LineItemCount = 2;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion
                    
        //            break;

        //        case 5:

        //            #region Script#5

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = 11.10m;
        //            trans.TransID = 6005;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.BillingZip = "85284";
        //            trans.BillingAddress = "8320";
        //            trans.CardCVV2 = "999";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.LineItemCount = 0;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion

        //            break;

        //        case 6:

        //            #region Script#6

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = 2.00m;
        //            trans.TransID = 6006;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.BillingZip = "85284";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.CardCVV2 = "999";
        //            trans.LineItemCount = 0;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);
                    
        //            #endregion
                    
        //            break;

        //        case 7:

        //            #region Script#7

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "00";
        //            trans.Merchant = app;
        //            trans.Amount = 10m;
        //            trans.TransID = 6007;
        //            trans.CardNumber = "5499740000000057";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_SWIPE;
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_305_MasterCard_05_16;
        //            trans.LineItemCount = 2;
        //            trans.TrackData2 = "5499740000000057=201210100000";

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion
                    
        //            break;

        //        case 8:

        //            #region Script#8

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "00";
        //            trans.Merchant = app;
        //            trans.Amount = 5.00m;
        //            trans.TransID = 6008;
        //            trans.CardNumber = "5499740000000057";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.CardCVV2 = "998";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_305_MasterCard_05_16;
        //            trans.LineItemCount = 0;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion
                    
        //            break;

        //        case 9:

        //            #region Script#9

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = 7.00m;
        //            trans.TransID = 6009;
        //            trans.CardNumber = "5499740000000057";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.CardCVV2 = "998";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_305_MasterCard_05_16;
        //            trans.BillingAddress = "8320";
        //            trans.BillingZip = "98748";
        //            trans.LineItemCount = 2;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion
                    
        //            break;

        //        case 10:

        //            #region Script#10

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = 8.00m;
        //            trans.TransID = 6010;
        //            trans.CardNumber = "5499740000000057";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_305_MasterCard_05_16;
        //            trans.BillingZip = "98748";
        //            trans.BillingAddress = "1234";
        //            trans.CardCVV2 = "998";
        //            trans.LineItemCount = 0;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);

        //            #endregion
                    
        //            break;

        //        case 11:

        //            #region Script#11

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = 11.10m;
        //            trans.TransID = 6011;
        //            trans.CardNumber = "5499740000000057";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_305_MasterCard_05_16;
        //            trans.BillingZip = "85284";
        //            trans.BillingAddress = "8320";
        //            trans.CardCVV2 = "998";
        //            trans.LineItemCount = 0;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
        //            //CreateSettlementForL3(resp);
                    
        //            #endregion

        //            break;

        //        case 12:

        //            #region Script#12

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            app.Classification = "08";
        //            trans.Merchant = app;
        //            trans.Amount = 2.00m;
        //            trans.TransID = 6036;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCAuthorize;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.BillingZip = "85284";
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.CardCVV2 = "999";
        //            trans.LineItemCount = 0;

        //            resp = TsysServerObject1.ExecuteTransaction(trans, ref req, ref respStr);

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
                                      
        //            this._Transactions.Add(new SettlementTransaction()
        //            {
        //                Response = resp,
        //                Amount = 2.00m,
        //                CardNumber = "4012000098765439",
        //                EntryMode = "@",
        //                TransactionCode = "59",
        //                TransID = "6012"
        //            });

        //            trans = new CreditCardTransaction();

        //            //fill in trans
        //            trans.Merchant = app;
        //            trans.Amount = 2.00m;
        //            trans.TransID = 6012;
        //            trans.CardNumber = "4012000098765439";
        //            trans.CardExpDateMMYY = "1220";
        //            trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCVoid;
        //            trans.EntryMode = Constants.ENTRYMODE_MANUAL;
        //            trans.CardType = PaymentXP.BusinessObjects.CardType.CT_306_VISA_04_16;
        //            trans.LineItemCount = 0;

        //            resp = TsysServerObject1.ExecuteTransactionwithResponse(trans, this._Transactions[0].Response, ref req, ref respStr);
                    
        //            AddLstItem("**************************************************************");
        //            AddLstItem("Request" + Clickcnt + ": " + req);
        //            AddLstItem("Response" + Clickcnt + ": " + respStr);
        //            AddLstItem("**************************************************************");

        //            //Settlement process
        //            resp.CardNumber = trans.CardNumber;
        //            resp.TransactionAmount = trans.Amount;
                   
        //            #endregion

        //            break;

        //        default:

        //            //Settlement process
        //            CreateSettlementForL3(null);

        //            break;

        //    }

        //    if (Clickcnt != 5 && Clickcnt != 11)
        //    {
        //        if (resp != null && Clickcnt < 12)
        //        {
        //            TASCertLog.TsysSettlementLog.InfoFormat("**************************************************************");
        //            TASCertLog.TsysSettlementLog.InfoFormat("Auth Request " + Clickcnt + ": " + req);
        //            TASCertLog.TsysSettlementLog.InfoFormat("Auth Response" + Clickcnt + ": " + respStr);
        //            TASCertLog.TsysSettlementLog.InfoFormat("**************************************************************");
        //            TASCertLog.TsysSettlementLog.InfoFormat("\n\n");
        //            CreateSettlementForL3(resp);
        //        }
        //    }

        //}

        //private void CreateSettlementForL3(ResponseCC resp)
        //{
        //    Random random = new Random();

        //    int batchNum = random.Next(1, 1000);

        //    DetailRecord detail = null;
        //    TrailerRecord trailer = null;
        //    Level3VisaLineItem itemRecord = null;
        //    Level3VisaLineItem itemRecord1 = null;
        //    Level3MasterCardLineItem itemRecordNew = null;
        //    Level3MasterCardLineItem itemRecordNew1 = null;

        //    string headerRequest = string.Empty;
        //    string paramRequest = string.Empty;
        //    string detailRequest = string.Empty;
        //    string trailerRequest = string.Empty;
        //    string req = "";
        //    string respStr = "";
        //    string lineItemRequests = string.Empty;
        //    int lineItemCount = 0;

        //    Tsys.Sierra1081.Records.TransactionCode transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;

        //    switch (Clickcnt)
        //    {
        //        case 1:

        //            #region Test 1

        //            //get the detail request
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.Purchase;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_SWIPE);

        //            detail.DR_06CardholderIdentificationCode = "@";
        //            //DR_07AccountDataSourceCode sets the entry mode to "swiped"
        //            detail.DR_07AccountDataSourceCode = "D";
        //            detail.DR_23SettlementAmount = .53m;
        //            detail.DR_24AuthorizedAmount = .53m;

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 0,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });

        //            #endregion

        //            break;

        //        case 2:

        //            #region Test 2

        //            //get the detail request
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.Purchase;
        //            detail = GetDetail(resp, transCode,Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "M";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = .53m;
        //            detail.DR_24AuthorizedAmount = .53m;

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 2,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });

        //            //build L3 line item
        //            itemRecord = new Level3VisaLineItem
        //            {
        //                DiscountPerLineItem = 0m,
        //                ItemCommodityCode = "1234",
        //                ItemDescription = "ItemDesc1",
        //                LineItemTotal = 0.43m,
        //                ProductCode = "1",
        //                Quantity = 1,
        //                UnitCost = 0.43M,
        //                VATTaxAmt = 0.00m,
        //                VATTaxRate = 0.00m,
        //                UnitOfMeasure = "EAC"
        //            };

        //            lineItemCount = 1;

        //            //build L3 line item
        //            itemRecord1 = new Level3VisaLineItem
        //            {
        //                DiscountPerLineItem = 0m,
        //                ItemCommodityCode = "12345",
        //                ItemDescription = "ItemDesc2",
        //                LineItemTotal = 0.10m,
        //                ProductCode = "1",
        //                Quantity = 1,
        //                UnitCost = 0.10m,
        //                VATTaxAmt = 0.00m,
        //                VATTaxRate = 0.00m,
        //                UnitOfMeasure = "EAC"
        //            };

        //            lineItemCount += 1;

        //            lineItemRequests = itemRecord.BuildRecord(false);

        //            lineItemRequests += itemRecord1.BuildRecord(false);

        //            #endregion

        //            break;

        //        case 3:

        //            #region Test 3

        //            //create detail record - we'll assume the merchant is an ecommerce merchant

        //            transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = .53m;
        //            detail.DR_24AuthorizedAmount = .53m;

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 2,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0

        //            });

        //            //build L3 line item
        //            itemRecord = new Level3VisaLineItem
        //            {
        //                DiscountPerLineItem = 0m,
        //                ItemCommodityCode = "1234",
        //                ItemDescription = "ItemDesc1",
        //                LineItemTotal = 0.13m,
        //                ProductCode = "1",
        //                Quantity = 1,
        //                UnitCost = 0.13M,
        //                VATTaxAmt = 0.00m,
        //                VATTaxRate = 0.00m,
        //                UnitOfMeasure = "EAC"
        //            };

        //            lineItemRequests = itemRecord.BuildRecord(false);
        //            lineItemCount = 1;

        //            //build L3 line item
        //            itemRecord1 = new Level3VisaLineItem
        //            {
        //                DiscountPerLineItem = 0m,
        //                ItemCommodityCode = "1234",
        //                ItemDescription = "ItemDesc2",
        //                LineItemTotal = 0.40m,
        //                ProductCode = "1",
        //                Quantity = 1,
        //                UnitCost = 0.40M,
        //                VATTaxAmt = 0.00m,
        //                VATTaxRate = 0.00m,
        //                UnitOfMeasure = "EAC"
        //            };


        //            lineItemRequests += itemRecord1.BuildRecord(false);
        //            lineItemCount += 1;

        //            #endregion

        //            break;

        //        case 4:

        //            #region Test 4

        //            //create detail record - we'll assume the merchant is an ecommerce merchant

        //            transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = .53m;
        //            detail.DR_24AuthorizedAmount = .53m;

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 2,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });
                    
        //            ////build L3 line item
        //            itemRecord = new Level3VisaLineItem
        //            {
        //                DiscountPerLineItem = 0m,
        //                ItemCommodityCode = "001",
        //                ItemDescription = "ItemDesc1",
        //                LineItemTotal = 0.43m,
        //                ProductCode = "p01",
        //                Quantity = 1,
        //                UnitCost = 0.43M,
        //                VATTaxAmt = 0.00m,
        //                VATTaxRate = 0.00m
        //            };

        //            //post L3 line item to test
        //            lineItemCount = 1;
        //            lineItemRequests = itemRecord.BuildRecord(false);

        //            ////build L3 line item
        //            itemRecord1 = new Level3VisaLineItem
        //            {
        //                DiscountPerLineItem = 0m,
        //                ItemCommodityCode = "002",
        //                ItemDescription = "ItemDesc2",
        //                LineItemTotal = 0.10m,
        //                ProductCode = "p02",
        //                Quantity = 1,
        //                UnitCost = 0.10m,
        //                VATTaxAmt = 0.00m,
        //                VATTaxRate = 0.00m
        //            };

        //            //post L3 line item to test
        //            lineItemCount += 1;
        //            lineItemRequests += itemRecord1.BuildRecord(false);

        //            #endregion

        //            break;

        //        case 5:

        //            #region Test 5

        //            //create detail record - we'll assume the merchant is an ecommerce merchant
                   
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = 5.55m;
        //            detail.DR_24AuthorizedAmount = 5.55m;

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 0,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });

        //            #endregion

        //            break;

        //        case 6:

        //            #region Test 6
                   
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = 2.00m;
        //            detail.DR_24AuthorizedAmount = 2.00m;

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 0,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });

        //            #endregion

        //            break;

        //        case 7:

        //            //**** Mastercard Tests ***//
        //            #region test7

        //            transCode = Tsys.Sierra1081.Records.TransactionCode.Purchase;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_SWIPE);

        //            detail.DR_06CardholderIdentificationCode = "@";
        //            //DR_07AccountDataSourceCode sets the entry mode to "swiped"
        //            detail.DR_07AccountDataSourceCode = "D";
        //            detail.DR_23SettlementAmount = 10.00m;
        //            detail.DR_24AuthorizedAmount = 10.00m;
                    
        //            ODG41 odg41 = new ODG41();
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string),false),0);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal),true), 1);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string),false), 2);

        //            detail.SetOptionalDataGroup(odg41);

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 2,
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                FreightAmt = 0m,
        //                DutyAmt = 0m,
        //                AlternateTaxAmt = 0m,
        //                AlternateTaxIndicator = false
        //            });


        //            ////build L3 line item
        //            itemRecordNew = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc1",
        //                ProductCode = "p01",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 5.00m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            lineItemCount = 1;
        //            lineItemRequests = itemRecordNew.BuildRecord(false);

        //            ////build L3 line item
        //            itemRecordNew1 = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc2",
        //                ProductCode = "p02",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 5.00m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            lineItemCount += 1;
        //            lineItemRequests += itemRecordNew1.BuildRecord(false);

        //            #endregion

        //            break;

        //        case 8:

        //            #region Test 8
                                        
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.Purchase;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "M";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = 5.00m;
        //            detail.DR_24AuthorizedAmount = 5.00m;
                         
        //            odg41 = new ODG41();
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string),false),0);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal),true), 1);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string),false), 2);

        //            detail.SetOptionalDataGroup(odg41);

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 0,
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                FreightAmt = 0m,
        //                DutyAmt = 0m,
        //                AlternateTaxAmt = 0m,
        //                AlternateTaxIndicator = false
        //            });

        //            #endregion

        //            break;

        //        case 9:

        //            #region Test 9

        //            //create detail record - we'll assume the merchant is an ecommerce merchant                  
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = 7.00m;
        //            detail.DR_24AuthorizedAmount = 7.00m;
                                        
        //            odg41 = new ODG41();
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string),false),0);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal),true), 1);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string),false), 2);

        //            detail.SetOptionalDataGroup(odg41);

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 2,
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                FreightAmt = 0m,
        //                DutyAmt = 0m,
        //                AlternateTaxAmt = 0m,
        //                AlternateTaxIndicator = false
        //            });

        //            ////build L3 line item
        //            itemRecordNew = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc1",
        //                ProductCode = "p01",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 3.50m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            lineItemCount = 1;
        //            lineItemRequests = itemRecordNew.BuildRecord(false);

        //            ////build L3 line item
        //            itemRecordNew1 = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc2",
        //                ProductCode = "p02",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 3.50m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            //post L3 line item to test
        //            lineItemCount += 1;
        //            lineItemRequests += itemRecordNew1.BuildRecord(false);

        //            #endregion

        //            break;

        //        case 10:

        //            #region Test 10

        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //             transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
        //             detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = 8.00m;
        //            detail.DR_24AuthorizedAmount = 8.00m;
                              
        //            odg41 = new ODG41();
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string),false),0);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal),true), 1);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string),false), 2);

        //            detail.SetOptionalDataGroup(odg41);

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 0,
        //                DestinationZipCode = resp.BillingZip,
        //                ShipFromZipCode = resp.BillingZip,
        //                DestinationCountryCode = "840",
        //                FreightAmt = 0m,
        //                DutyAmt = 0m,
        //                AlternateTaxAmt = 0m,
        //                AlternateTaxIndicator = false
        //            });

        //            #endregion

        //            break;

        //        case 11:

        //            #region Test 11

        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
        //            detail = GetDetail(resp, transCode, Constants.ENTRYMODE_MANUAL);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            //DR_07AccountDataSourceCode sets the entry mode to "Manual"
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_23SettlementAmount = 11.10m;
        //            detail.DR_24AuthorizedAmount = 11.10m;
                              
        //            odg41 = new ODG41();
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string),false),0);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal),true), 1);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string),false), 2);

        //            detail.SetOptionalDataGroup(odg41);

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 0,
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                AlternateTaxAmt = 0.00m,
        //                AlternateTaxIndicator = false,
        //                DutyAmt = 0.0m,
        //                FreightAmt = 0.0m
        //            });

        //            #endregion

        //            break;

        //        case 13:

        //            //***Credit/Return transactions***//
        //            #region Test 12

                    
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.CreditReturn;
                    
        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //            detail = new DetailRecord(transCode, true);

        //            detail.DR_06CardholderIdentificationCode = "@";
        //            detail.DR_07AccountDataSourceCode = "D"; //swipe
        //            detail.DR_08CardholderAccountNumber = "4012000098765439";
        //            detail.DR_09RequestedACI = "Y";
        //            detail.DR_10ReturnedACI = " ";
        //            detail.DR_11AuthorizationSourceCode = "9"; //default value for credits                     
        //            detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
        //            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
        //            detail.DR_23SettlementAmount = 1.00m;
        //            detail.DR_24AuthorizedAmount = 0.00m;
        //            detail.DR_13ResponseCode = " ";
        //            detail.DR_12TransactionSequenceNumber = "0001";
        //            detail.DR_14ApprovalCode = "";
        //            detail.DR_17AVSResultCode = "0";
        //            detail.DR_18TransactionIdentifier = "0";
        //            detail.DR_19ValidationCode = "";
        //            detail.DR_21TransactionStatusCode = "00";
        //            detail.DR_15LocalTransactionDate = DateTime.Now;
        //            detail.DR_16LocalTransactionTime = DateTime.Now;

        //            //set up L2
        //            detail.SetOptionalDataGroup(new ODG25()
        //            {
        //                TotalAuthAmt = 0.00m,
        //                PurchaseIdFormatCode = PurchaseIdentifierFormat.Reserved1,
        //                PurchaseIdentifier = "",
        //                TaxFlag = LocalTaxIncludedFlag.TaxExempt,
        //                LocalTaxAmt = 0.00m,
        //                NationalTaxIncluded = false,
        //                NationalTaxAmt = 0.00m,
        //                PurchaseOrderNo = "0"
        //            });

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 0,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });

        //            detail.SetOptionalDataGroup(new ODG32()
        //            {
        //                CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //                CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //                CardCaptureCapability = CardCaptureCapability.NoCapture,
        //                TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //                CardHolderPresentData = CardHolderPresentData.Present,
        //                CardPresentData = CardPresentData.Present,
        //                CardDataInputMode = CardDataInputMode.MagStripe,
        //                CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //                CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //                CardDataOutputCapability = CardDataOutputCapability.None,
        //                TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //                PinCaptureCapability = PINCaptureCapability.NoPIN
        //            });

        //            ////I don't really need to build ODG 23, the DetailRecord class will automatically add it for me once I add an ODG greater than 24
        //            detail.SetOptionalDataGroup(new ODG38("001", ""));

        //            #endregion

        //            break;

        //        case 14:

        //            #region Test 13

        //            transCode = Tsys.Sierra1081.Records.TransactionCode.CreditReturn;
        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //            detail = new DetailRecord(transCode, true);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            detail.DR_07AccountDataSourceCode = "T"; // Manual
        //            detail.DR_08CardholderAccountNumber = "4012000098765439";
        //            detail.DR_09RequestedACI = "Y";
        //            detail.DR_10ReturnedACI = " ";
        //            detail.DR_11AuthorizationSourceCode = "9"; //default value for credits                                                                                                          
        //            detail.DR_20VoidIndicator = " ";                                                          // DEFAULT IS SPACE
        //            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
        //            detail.DR_23SettlementAmount = 1.00m;
        //            detail.DR_24AuthorizedAmount = 0.00m;
        //            detail.DR_13ResponseCode = " ";
        //            detail.DR_12TransactionSequenceNumber = "0002";
        //            detail.DR_14ApprovalCode = "";
        //            detail.DR_17AVSResultCode = "0";
        //            detail.DR_18TransactionIdentifier = "0";
        //            detail.DR_19ValidationCode = "";
        //            detail.DR_21TransactionStatusCode = "00";
        //            detail.DR_15LocalTransactionDate = DateTime.Now;
        //            detail.DR_16LocalTransactionTime = DateTime.Now;

        //            //set up L2
        //            detail.SetOptionalDataGroup(new ODG25()
        //            {
        //                TotalAuthAmt = 0.00m,
        //                PurchaseIdFormatCode = PurchaseIdentifierFormat.Reserved1,
        //                PurchaseIdentifier = "",
        //                TaxFlag = LocalTaxIncludedFlag.TaxExempt,
        //                LocalTaxAmt = 0.00m,
        //                NationalTaxIncluded = false,
        //                NationalTaxAmt = 0.00m,
        //                PurchaseOrderNo = "0"
        //            });

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 0,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });

        //            detail.SetOptionalDataGroup(new ODG32()
        //            {
        //                CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //                CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //                CardCaptureCapability = CardCaptureCapability.NoCapture,
        //                TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //                CardHolderPresentData = CardHolderPresentData.NotPresent,
        //                CardPresentData = CardPresentData.NotPresent,
        //                CardDataInputMode = CardDataInputMode.KeyEntered,
        //                CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //                CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //                CardDataOutputCapability = CardDataOutputCapability.None,
        //                TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //                PinCaptureCapability = PINCaptureCapability.NoPIN
        //            });

        //            //I don't really need to build ODG 23, the DetailRecord class will automatically add it for me once I add an ODG greater than 24
        //            detail.SetOptionalDataGroup(new ODG38("001", ""));

        //            #endregion

        //            break;

        //        case 15:

        //            #region Test 14

        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.CreditReturn;
        //            detail = new DetailRecord(Tsys.Sierra1081.Records.TransactionCode.CreditReturn, true);

        //            detail.DR_06CardholderIdentificationCode = "@";
        //            detail.DR_07AccountDataSourceCode = "D";
        //            detail.DR_08CardholderAccountNumber = "5499740000000057";
        //            detail.DR_09RequestedACI = "Y";
        //            detail.DR_10ReturnedACI = " ";
        //            detail.DR_11AuthorizationSourceCode = "9"; //default value for credits                     
        //            detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
        //            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
        //            detail.DR_23SettlementAmount = 20.00m;
        //            detail.DR_24AuthorizedAmount = 0.00m;
        //            detail.DR_13ResponseCode = " ";
        //            detail.DR_12TransactionSequenceNumber = "0003";
        //            detail.DR_14ApprovalCode = "";
        //            detail.DR_17AVSResultCode = "0";
        //            detail.DR_18TransactionIdentifier = "0";
        //            detail.DR_19ValidationCode = "";
        //            detail.DR_21TransactionStatusCode = "00";
        //            detail.DR_15LocalTransactionDate = DateTime.Now;
        //            detail.DR_16LocalTransactionTime = DateTime.Now;

        //            //set up L2
        //            detail.SetOptionalDataGroup(new ODG25()
        //            {
        //                TotalAuthAmt = 0.00m,
        //                PurchaseIdFormatCode = PurchaseIdentifierFormat.Reserved1,
        //                PurchaseIdentifier = "",
        //                TaxFlag = LocalTaxIncludedFlag.SalesTaxNotProvided,
        //                LocalTaxAmt = 0.00m,
        //                NationalTaxIncluded = false,
        //                NationalTaxAmt = 0.00m,
        //                PurchaseOrderNo = "0"
        //            });

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 2,
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                AlternateTaxAmt = 0.00m,
        //                AlternateTaxIndicator = false,
        //                DutyAmt = 0.0m,
        //                FreightAmt = 0.0m
        //            });

        //            detail.SetOptionalDataGroup(new ODG32()
        //            {
        //                CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //                CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //                CardCaptureCapability = CardCaptureCapability.NoCapture,
        //                TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //                CardHolderPresentData = CardHolderPresentData.Present,
        //                CardPresentData = CardPresentData.Present,
        //                CardDataInputMode = CardDataInputMode.MagStripe,
        //                CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //                CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //                CardDataOutputCapability = CardDataOutputCapability.None,
        //                TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //                PinCaptureCapability = PINCaptureCapability.NoPIN
        //            });
                    
                  

        //            //build L3 line item
        //            itemRecordNew = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc1",
        //                ProductCode = "p01",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 10.00m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            lineItemRequests = itemRecordNew.BuildRecord(false);
        //            lineItemCount = 1;

        //            //build L3 line item
        //            itemRecordNew1 = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc2",
        //                ProductCode = "p02",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 10.00m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            //post L3 line item to test
        //            lineItemRequests += itemRecordNew1.BuildRecord(false);
        //            lineItemCount += 1;

        //            #endregion

        //            break;

        //        case 16:

        //            #region Test 15

        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.CreditReturn;
        //            detail = new DetailRecord(transCode, true);

        //            detail.DR_06CardholderIdentificationCode = "N";
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_08CardholderAccountNumber = "5499740000000057";
        //            detail.DR_09RequestedACI = "Y";
        //            detail.DR_10ReturnedACI = " ";
        //            detail.DR_11AuthorizationSourceCode = "9"; //default value for credits                     
        //            detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
        //            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
        //            detail.DR_23SettlementAmount = 1.00m;
        //            detail.DR_24AuthorizedAmount = 0.00m;
        //            detail.DR_13ResponseCode = " ";
        //            detail.DR_12TransactionSequenceNumber = "0004";
        //            detail.DR_14ApprovalCode = "";
        //            detail.DR_17AVSResultCode = "0";
        //            detail.DR_18TransactionIdentifier = "0";
        //            detail.DR_19ValidationCode = "";
        //            detail.DR_21TransactionStatusCode = "00";
        //            detail.DR_15LocalTransactionDate = DateTime.Now;
        //            detail.DR_16LocalTransactionTime = DateTime.Now;

        //            //set up L2
        //            detail.SetOptionalDataGroup(new ODG25()
        //            {
        //                TotalAuthAmt = 0.00m,
        //                PurchaseIdFormatCode = PurchaseIdentifierFormat.Reserved1,
        //                PurchaseIdentifier = "",
        //                TaxFlag = LocalTaxIncludedFlag.TaxExempt,
        //                LocalTaxAmt = 0.00m,
        //                NationalTaxIncluded = false,
        //                NationalTaxAmt = 0.00m,
        //                PurchaseOrderNo = "0"
        //            });

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 0,
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                AlternateTaxAmt = 0.00m,
        //                AlternateTaxIndicator = false,
        //                DutyAmt = 0.0m,
        //                FreightAmt = 0.0m
        //            });

        //            detail.SetOptionalDataGroup(new ODG32()
        //            {
        //                CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //                CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //                CardCaptureCapability = CardCaptureCapability.NoCapture,
        //                TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //                CardHolderPresentData = CardHolderPresentData.NotPresent,
        //                CardPresentData = CardPresentData.NotPresent,
        //                CardDataInputMode = CardDataInputMode.KeyEntered,
        //                CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //                CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //                CardDataOutputCapability = CardDataOutputCapability.None,
        //                TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //                PinCaptureCapability = PINCaptureCapability.NoPIN
        //            });
                    
        //            #endregion

        //            break;

        //        case 17:

        //            //***Offline/Force entry***//
        //            #region Test 16

        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //             transCode = Tsys.Sierra1081.Records.TransactionCode.Purchase;
        //             detail = new DetailRecord(transCode, true);

        //            detail.DR_06CardholderIdentificationCode = "M";
        //            detail.DR_07AccountDataSourceCode = "T";//manual
        //            detail.DR_11AuthorizationSourceCode = "E";

        //            detail.DR_23SettlementAmount = 5.00m;
        //            detail.DR_24AuthorizedAmount = 0.00m;
        //            detail.DR_14ApprovalCode = "V44444";
        //            detail.DR_08CardholderAccountNumber = "4012000098765439";
        //            detail.DR_09RequestedACI = "Y";
        //            detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
        //            detail.DR_21TransactionStatusCode = "00";                                                // 
        //            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0                                       
        //            detail.DR_10ReturnedACI = " ";
        //            detail.DR_13ResponseCode = " ";
        //            detail.DR_12TransactionSequenceNumber = "0005";
        //            detail.DR_17AVSResultCode = "0";
        //            detail.DR_18TransactionIdentifier = "0";
        //            detail.DR_19ValidationCode = "";
        //            detail.DR_15LocalTransactionDate = DateTime.Now;
        //            detail.DR_16LocalTransactionTime = DateTime.Now;

        //            //set up L2
        //            detail.SetOptionalDataGroup(new ODG25()
        //            {
        //                TotalAuthAmt = 0.00m,
        //                PurchaseIdFormatCode = PurchaseIdentifierFormat.Reserved1,
        //                PurchaseIdentifier = "",
        //                TaxFlag = LocalTaxIncludedFlag.TaxExempt,
        //                LocalTaxAmt = 0.00m,
        //                NationalTaxIncluded = false,
        //                NationalTaxAmt = 0.00m,
        //                PurchaseOrderNo = "0"
        //            });

        //            detail.SetOptionalDataGroup(new ODG26()
        //            {
        //                LineItemCount = 1,
        //                MerchantVATRegNo = string.Empty,
        //                CustomerVATRegNo = string.Empty,
        //                SummaryCommodityCode = "1234",
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                ReferenceNumber = "123456",
        //                OrderDate = DateTime.Now.ToString("yyMMdd"),
        //                DiscountAmt = 0.00m,
        //                DutyAmt = 0.00m,
        //                FreightAmt = 0.00m,
        //                TaxAmt = 0.00m,
        //                TaxRate = 0
        //            });

        //            detail.SetOptionalDataGroup(new ODG32()
        //            {
        //                CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //                CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //                CardCaptureCapability = CardCaptureCapability.NoCapture,
        //                TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //                CardHolderPresentData = CardHolderPresentData.Present,
        //                CardPresentData = CardPresentData.Present,
        //                CardDataInputMode = CardDataInputMode.KeyEntered,
        //                CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //                CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //                CardDataOutputCapability = CardDataOutputCapability.None,
        //                TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //                PinCaptureCapability = PINCaptureCapability.NoPIN
        //            });

        //            //I don't really need to build ODG 23, the DetailRecord class will automatically add it for me once I add an ODG greater than 24
        //            detail.SetOptionalDataGroup(new ODG38("001", ""));

        //            ////build L3 line item
        //            itemRecord = new Level3VisaLineItem
        //            {
        //                DiscountPerLineItem = 0m,
        //                ItemCommodityCode = "001",
        //                ItemDescription = "ItemDesc1",
        //                LineItemTotal = 5.00m,
        //                ProductCode = "p01",
        //                Quantity = 1,
        //                UnitCost = 5.00m,
        //                VATTaxAmt = 0.00m,
        //                VATTaxRate = 0.00m,
        //            };

        //            lineItemCount = 1;
        //            lineItemRequests = itemRecord.BuildRecord(false);

        //            #endregion

        //            break;

        //        case 18:

        //            #region Test 17

        //            //create detail record - we'll assume the merchant is an ecommerce merchant
        //            transCode = Tsys.Sierra1081.Records.TransactionCode.Purchase;
        //            detail = new DetailRecord(transCode, true);

        //            detail.DR_06CardholderIdentificationCode = "M";
        //            detail.DR_07AccountDataSourceCode = "T";
        //            detail.DR_14ApprovalCode = "M55555";
        //            detail.DR_11AuthorizationSourceCode = "E";
        //            detail.DR_08CardholderAccountNumber = "5499740000000057";
        //            detail.DR_09RequestedACI = "Y";
        //            detail.DR_20VoidIndicator = " ";                                                         // DEFAULT IS SPACE
        //            detail.DR_21TransactionStatusCode = "00";                                                // 
        //            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0
        //            detail.DR_23SettlementAmount = 12.00m;
        //            detail.DR_24AuthorizedAmount = 0.00m;
        //            detail.DR_10ReturnedACI = " ";
        //            detail.DR_13ResponseCode = " ";
        //            detail.DR_12TransactionSequenceNumber = "0006";
        //            detail.DR_17AVSResultCode = "0";
        //            detail.DR_18TransactionIdentifier = "0";
        //            detail.DR_19ValidationCode = "";
        //            detail.DR_15LocalTransactionDate = DateTime.Now;
        //            detail.DR_16LocalTransactionTime = DateTime.Now;

        //            //set up L2
        //            detail.SetOptionalDataGroup(new ODG25()
        //            {
        //                TotalAuthAmt = 0.00m,
        //                PurchaseIdFormatCode = PurchaseIdentifierFormat.Reserved1,
        //                PurchaseIdentifier = "",
        //                TaxFlag = LocalTaxIncludedFlag.TaxExempt,
        //                LocalTaxAmt = 0.00m,
        //                NationalTaxIncluded = false,
        //                NationalTaxAmt = 0.00m,
        //                PurchaseOrderNo = "0"
        //            });

        //            detail.SetOptionalDataGroup(new ODG27()
        //            {
        //                LineItemCount = 2,
        //                DestinationZipCode = "92707",
        //                ShipFromZipCode = "92707",
        //                DestinationCountryCode = "840",
        //                FreightAmt = 0m,
        //                DutyAmt = 0m,
        //                AlternateTaxAmt = 0m,
        //                AlternateTaxIndicator = false
        //            });

        //            detail.SetOptionalDataGroup(new ODG32()
        //            {
        //                CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
        //                CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
        //                CardCaptureCapability = CardCaptureCapability.NoCapture,
        //                TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
        //                CardHolderPresentData = CardHolderPresentData.Present,
        //                CardPresentData = CardPresentData.Present,
        //                CardDataInputMode = CardDataInputMode.KeyEntered,
        //                CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
        //                CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
        //                CardDataOutputCapability = CardDataOutputCapability.None,
        //                TerminalDataOutputCapability = TerminalDataOutputCapability.None,
        //                PinCaptureCapability = PINCaptureCapability.NoPIN
        //            });

        //            ////build L3 line item
        //            itemRecordNew = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc1",
        //                ProductCode = "p01",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 6.00m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            lineItemCount = 1;
        //            lineItemRequests = itemRecordNew.BuildRecord(false);

        //            ////build L3 line item
        //            itemRecordNew1 = new Level3MasterCardLineItem
        //            {
        //                ItemDiscountRate = 0m,
        //                ItemDescription = "ItemDesc2",
        //                ProductCode = "p02",
        //                ItemQuantity = 1,
        //                ExtendedItemAmount = 6.00m,
        //                TaxRateApplied = 0,
        //                TaxAmount = 0,
        //                ItemUnitOfMeasure = "",
        //                AlternateTaxIdentifier = "",
        //                TaxTypeApplied = "",
        //                DiscountIndicator = "",
        //                NetGrossIndicator = "",
        //                DebitCreditIndicator = "C",
        //                DiscountAmount = 0m,
        //                ItemQuantityExpIndicator = "",
        //                ItemDiscountExpIndicator = ""
        //            };

        //            //post L3 line item to test

        //            lineItemCount += 1;
        //            lineItemRequests += itemRecordNew.BuildRecord(false);
                                          
        //            odg41 = new ODG41();
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string),false),0);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal),true), 1);
        //            odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string),false), 2);

        //            break;

        //            #endregion

        //    }

        //    if (Clickcnt <= 18)
        //    {

        //        //get the header request            
        //        headerRequest = GetHeader(batchNum + Clickcnt);

        //        //get the parameter request
        //        paramRequest = GetParameter(transCode);

        //        //get the detail request
        //        detailRequest = detail.BuildRecord(false);

        //        //append the line items to detail record
        //        if (!string.IsNullOrWhiteSpace(lineItemRequests))
        //            detailRequest += lineItemRequests;

        //        //create trailer
        //        trailer = new TrailerRecord(true);
        //        trailer.TR_05BatchTransmissionDate = DateTime.Now;
        //        trailer.TR_06BatchNumber = batchNum + Clickcnt;
        //        trailer.TR_07BatchRecordCount += lineItemCount;
        //        trailer.AddTransaction(detail);

        //        trailerRequest = trailer.BuildRecord(true);

        //        ExecuteSettlement(headerRequest, paramRequest, detailRequest, trailerRequest, ref req, ref respStr);

        //        AddLstItem("**************************************************************");
        //        AddLstItem("Settlement Request " + Clickcnt + ": " + req);
        //        AddLstItem("Settlement Response " + Clickcnt + ": " + respStr);
        //        AddLstItem("**************************************************************");

        //        TASCertLog.TsysSettlementLog.InfoFormat("**************************************************************");
        //        TASCertLog.TsysSettlementLog.InfoFormat("Settlement Request " + Clickcnt + ": " + req);
        //        TASCertLog.TsysSettlementLog.InfoFormat("Settlement Response " + Clickcnt + ": " + respStr);
        //        TASCertLog.TsysSettlementLog.InfoFormat("**************************************************************");
        //        TASCertLog.TsysSettlementLog.InfoFormat("\n\n\n");

        //    }

        //}
        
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
            app.BusinessDBAName = "PAYSAFE";
            app.BusinessDBAPhone = "222-222-2222";
            app.BusinessZip = "92506";
            app.SicCode = "5999";
            app.BusinessState = "CA";
            app.BusinessCity = "Irvine";
            app.Classification = "08"; //MOTO
        }

        private string GetHeader(int batchNum)
        {
            //create header record
            HeaderRecord header = new HeaderRecord(true);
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

        private string GetParameter(Tsys.Sierra1081.Records.TransactionCode transCode)
        {
            //create parameter record
            ParameterRecord parameter = new ParameterRecord(transCode, true);
            parameter.PR_06CityCode = "92506";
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

        private DetailRecord GetDetail(ResponseCC resp, Tsys.Sierra1081.Records.TransactionCode transCode, int entrymode)
        {            
            // odgs 1,2,4-11,13-21,24,28-31,33,34,35,,37,39-48 are not used..

            //ODG25 = isL3 && (txnRecord.isVisaFamily() || txnRecord.isMasterCard());
            //ODG26 = isL3 && txnRecord.isVisaFamily();
            //ODG27 = isL3 && txnRecord.isMasterCard();
            //ODG32 = StringUtils.isNotBlank(getAuthProperty(txnRecord, PaymentAgentConstants.POS_DATA));
            //ODG36 = isDDSupported(txnRecord);
            //ODG38 = txnRecord.isVisaFamily() && txnRecord.isSettle();

            ////All Visa transactions & ////All MasterCard Level 2 transactions & ////Masterpass type transactions & ////MasterCard payment facilitator account
            //ODG41 = txnRecord.isVisaFamily() || (txnRecord.isMasterCard() && isLevel3) || StringUtils.isNotBlank(txnRecord.getMasterpassWalletIndicator()) || isMasterCardPaymentFacilitatorTxn(mBatchInfo, txnRecord);
            //ODG3 = true && !group25Flag;            
            //ODG12 = true && !group25Flag;
            //ODG17 = StringUtils.isNotBlank(ucafInd) && StringUtils.length(ucafInd) == 1;

            //create detail record - we'll assume the merchant is an ecommerce merchant
            DetailRecord detail = new DetailRecord(transCode, true);

            // need to parse the data to get this value
            string[] Date = resp.MerchantData.Split('|');

            detail.DR_08CardholderAccountNumber = resp.CardNumber;
            detail.DR_09RequestedACI = "Y";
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
            detail.DR_21TransactionStatusCode = "00";                                                // 
            detail.DR_22ReimbursementAttribute = "0";                                                // DEFAULT IS 0

            //set up L2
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

            if (resp.CardNumber == "4012000098765439") // use for visa only
            {
                ////I don't really need to build ODG 23, the DetailRecord class will automatically add it for me once I add an ODG greater than 24
                detail.SetOptionalDataGroup(new ODG38("001", resp.CAVVResponseMessage));
            }

            bool isCardPresent = false;

            if (transCode == Tsys.Sierra1081.Records.TransactionCode.Purchase)
                isCardPresent = true;

            if (entrymode == Constants.ENTRYMODE_SWIPE)
            {
                detail.SetOptionalDataGroup(new ODG32()
                {
                    CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
                    CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
                    CardCaptureCapability = CardCaptureCapability.NoCapture,
                    TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
                    CardHolderPresentData = CardHolderPresentData.Present,
                    CardPresentData = CardPresentData.Present,
                    CardDataInputMode = CardDataInputMode.MagStripe,
                    CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
                    CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
                    CardDataOutputCapability = CardDataOutputCapability.None,
                    TerminalDataOutputCapability = TerminalDataOutputCapability.None,
                    PinCaptureCapability = PINCaptureCapability.NoPIN
                });
            }
            else
            {

                detail.SetOptionalDataGroup(new ODG32()
                {
                    CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
                    CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
                    CardCaptureCapability = CardCaptureCapability.NoCapture,
                    TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
                    CardHolderPresentData = isCardPresent ? CardHolderPresentData.Present : CardHolderPresentData.NotPresent,
                    CardPresentData = isCardPresent ? CardPresentData.Present : CardPresentData.NotPresent,
                    CardDataInputMode = CardDataInputMode.KeyEntered,
                    CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
                    CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
                    CardDataOutputCapability = CardDataOutputCapability.None,
                    TerminalDataOutputCapability = TerminalDataOutputCapability.None,
                    PinCaptureCapability = PINCaptureCapability.NoPIN
                });

            }

            return detail;
        }

        private void btnLevel3_Click(object sender, EventArgs e)
        {
            try
            {

                while (Clickcnt <= 18)
                {
                    Clickcnt += 1;
                    //ProcessTsysTransactionswithL3();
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

        void AddLstItem(string text)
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

        private void ecommCertification_OnLogEvent(string log)
        {
            AddLstItem(log);
        }

        private void motoCertification_OnLogEvent(string log)
        {
            AddLstItem(log);
        }

        private void btnEcomm_Click(object sender, EventArgs e)
        {
            try
            {
                TsysCertification ecommCertification = new EcommCertification("ssltest.tsysacquiring.net", 5004, "https://ssltest.tsysacquiring.net/scripts/gateway.dll?transact", _Log);
                ecommCertification.OnLogEvent += new LogEventHandler(this.ecommCertification_OnLogEvent);
                ecommCertification.ExecuteCertification();
            }
            catch(Exception ex)
            {

            }
        }

        private void btnMOTO_Click(object sender, EventArgs e)
        {
            try
            {
                TsysCertification motoCertification = new MOTOCertification("ssltest.tsysacquiring.net", 5004, "https://ssltest.tsysacquiring.net/scripts/gateway.dll?transact",_Log);
                motoCertification.OnLogEvent += new LogEventHandler(this.motoCertification_OnLogEvent);
                motoCertification.ExecuteCertification();
            }
            catch (Exception ex)
            {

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
