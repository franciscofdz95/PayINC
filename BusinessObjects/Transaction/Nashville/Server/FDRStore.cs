using PaymentXP.BusinessObjects.Nashville;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class FDRStore
    {
        public long TransID
        {
            set;
            get;
        }
        public string MerchantID { set; get; }
        public string PrimaryAccountNum { set; get; }
        public string ProcessingCode { set; get; }
        public string TransactionAmt { set; get; }
        public DateTime TransmissionDateNTimeDT { set; get; }
        public string SystemsTraceAuditNum { get; set; }
        public string TransmissionLocalDateNTime { set; get; }
        public string DateLocalTrans { set; get; }
        public string ExpirationDate { set; get; }
        public string MerchantType { set; get; }
        public string POSEntryMode { set; get; }
        public string CardSequenceNumber { set; get; }
        public string NetworkIntID { set; get; }
        public string POSConditionCode { set; get; }
        public string AcquirerReferenceData { set; get; }
        public string AcquiringID { set; get; }
        public string Track2Data { set; get; }
        public string RetrievalRefNum { set; get; }
        public string AuthCode { set; get; }
        public string ResponseCode { set; get; }
        public string CardAcceptorTerminalID { set; get; }
        public string CardAcceptorMerchantID { set; get; }
        public string CardAcceptorNameNLoc { set; get; }
        public string AdditionalResponseData { set; get; }
        public string Track1Data { set; get; }
        public string AdditionalPrivateData48 { set; get; }
        public string TransCurrencyCode { set; get; }
        public string PINData { set; get; }
        public string AdditionalAmts { set; get; }
        public string EMVData { set; get; }
        public string MerchantZipCode { set; get; }
        public string AdditionalPOSInfo { set; get; }
        public string AdditionalPrivateData62 { set; get; }
        public string AdditionalPrivateData63 { set; get; }
        public string NetworkManaementInfoCode { set; get; }
        public string ResponseIndicator { set; get; }
        public string KeyManagementData { set; get; }
        public string ReceivingInstIDCode { set; get; }
        public string Table14Data { set; get; }
        public string Table22Data { set; get; }
        public string Table49Data { set; get; }
        public string Table55Data { set; get; }
        public string Table60Data { set; get; }
        public string TableDSData { set; get; }
        public string TableVIData { set; get; }
        public string TableSDData { set; get; }
        public string TableMCData { set; get; } //DM-3762 Emanuel

        NashvilleUtil m_Nashvilleutil = new NashvilleUtil();

        public FDRStore()
        {
        }


        //Constructor to assgin the values.
        public FDRStore(Nashville.BaseNashvilleServerObject objNS, CreditCardTransaction objTrans)
        {
            try
            {

                TransID = objTrans.TransID;
                MerchantID = objTrans.Merchant.SettlePlatformMid;
                PrimaryAccountNum = objNS.DE_002PrimaryAccountNumStr;
                ProcessingCode = objNS.DE_003ProcessingCode;
                TransactionAmt = objNS.DE_004TransactionAmt;
                TransmissionDateNTimeDT = DateTime.Now;
                SystemsTraceAuditNum = objNS.DE_011SystemsTraceAuditNum;
                TransmissionLocalDateNTime = objNS.DE_012TransmissionLocalDateNTime;
                DateLocalTrans = objNS.DE_013DateLocalTrans;
                ExpirationDate = objNS.DE_014ExpirationDate;
                MerchantType = objNS.DE_018MerchantType;
                POSEntryMode = objNS.DE_022POSEntryMode;
                CardSequenceNumber = objNS.DE_023CardSequenceNumber;
                NetworkIntID = objNS.DE_024NetworkIntID;
                POSConditionCode = objNS.DE_025POSConditionCode;
                AcquirerReferenceData = objNS.DE_031AcquirerReferenceDataStr;
                AcquiringID = objNS.DE_032AcquiringIDStr;
                Track2Data = objNS.DE_035Track2DataStr;
                RetrievalRefNum = objNS.DE_037RetrievalRefNum;
                AuthCode = objNS.DE_038AuthCode;
                ResponseCode = objNS.DE_039ResponseCode;
                CardAcceptorTerminalID = objNS.DE_041CardAcceptorTerminalID;
                CardAcceptorMerchantID = objNS.DE_042CardAcceptorMerchantID;
                CardAcceptorNameNLoc = objNS.DE_043CardAcceptorNameNLoc;
                AdditionalResponseData = objNS.DE_044AdditionalResponseDataStr;
                Track1Data = objNS.DE_045Track1DataStr;
                AdditionalPrivateData48 = objNS.DE_048AdditionalPrivateData.Name;                
                TransCurrencyCode = objNS.DE_049TransCurrencyCode;
                PINData = objNS.DE_052PINData;
                AdditionalAmts = objNS.DE_054AdditionalAmtsStr;
                EMVData = objNS.DE_055EMVDataStr;
                MerchantZipCode = objNS.DE_059MerchantZipCodeStr;
                AdditionalPOSInfo = objNS.DE_060AdditionalPOSInfo;
                AdditionalPrivateData62 = objNS.DE_062AdditionalPrivateData;

                if (objNS.DE_063AdditionalPrivateData != null)
                {
                    AdditionalPrivateData63 = m_Nashvilleutil.ByteArray2String(objNS.DE_063AdditionalPrivateData.Length, objNS.DE_063AdditionalPrivateData);
                    Table14Data = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "14");
                    Table22Data = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "22");
                    Table49Data = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "49");
                    Table55Data = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "55");
                    Table60Data = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "60");
                    TableDSData = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "DS");
                    TableVIData = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "VI");
                    TableSDData = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "SD");
                    TableMCData = objNS.getTableFromField63(objNS.DE_063AdditionalPrivateData, "MC"); //DM-3762 Emanuel
                }

                NetworkManaementInfoCode = objNS.DE_070NetworkManagementInfoCode;
                ResponseIndicator = objNS.DE_093ResponseIndicator;
                KeyManagementData = objNS.DE_096KeyManagementDataStr;
                ReceivingInstIDCode = objNS.DE_100ReceivingInstIDCodeStr;                
            }
            catch (Exception ex)
            {
                NashvilleLogger.LogEvent("FDRStore Constructor:" + ex.Message);
            }
        }

    }
}
