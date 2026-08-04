using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Configuration;
using System.Web;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class MDoc
    {
        public static List<string> GetWhiteListExtensions()
        {
            List<string> _whitelist = new List<string>();

            string strWhiteList = CommonUtility.Util.if_s(ConfigurationManager.AppSettings["MDocWhiteList"]);

            if (!string.IsNullOrWhiteSpace(strWhiteList))
            {
                // if whitelist is specified in the webconfig, then use it.
                _whitelist = CommonUtility.Util.Explode(strWhiteList, new char[] { ',' });
            }
            else
            {
                // otherwise just manually add it.

                // pdfs
                _whitelist.Add("PDF");

                // text
                _whitelist.Add("TXT");
                _whitelist.Add("CSV");
                _whitelist.Add("MSG");
                _whitelist.Add("TSV");

                // compressed files
                _whitelist.Add("ZIP");
                _whitelist.Add("RAR");

                // images
                _whitelist.Add("GIF");
                _whitelist.Add("PNG");
                _whitelist.Add("TIF");
                _whitelist.Add("TIFF");
                _whitelist.Add("BMP");
                _whitelist.Add("JPG");
                _whitelist.Add("JPEG");

                // microsoft documents
                _whitelist.Add("XLS");
                _whitelist.Add("XLSX");
                _whitelist.Add("DOC");
                _whitelist.Add("DOCX");
            }

            return _whitelist;
        }

        public enum eMDocType
        {
            General = 1,
            Financials = 7,
            Application = 19,
            //ProcessingStatements = 43,
            OtherDocument = 46,
            AccountChange = 49,
            CU_Websites = 50,
            CreditReport = 51,
            MATCH = 52,
            Deployment = 53,
            Ticket = 2000,
            SignedandImprintedSalesSlip = 3055,
            SignedProofofDelivery = 3056,
            SignedReturnedorCancellationPolicy = 3057,
            SignedOrderForm = 3058,
            HotelMotelFolio = 3059,
            SignedRentalAgreement = 3061,
            CreditReceipts = 3062,
            OtherDocumentation = 3063,
            DocumentationofAdditionalCardholderTransaction = 3064,
            //Agent = 4000,
            GatewayHardwareInformation = 12,
            HighRiskRegistration = 6069, //Code added for PXP-9148
            Reserves = 10,
            CU_WebsiteReview = 18096,
            Visa_RDR_Form = 18097,
            OtherDocumentMerchant = 14
        }

        /// <summary>
        /// NOTE: this is a grouping within mdoctype. not to be confused with mdocsource
        /// </summary>
        public enum eMDocTypeGroup
        {
            NotSet = 0,
            Merchant = 1,
            Ticket = 2,
            Chargeback = 3,
            Agent = 4,
            SalesPartner = 5,
            Lead = 6,
            CBeResponse = 7
        }

        public enum eApprovalStatusID
        {
            Pending = 0,
            Approved = 1,
            Denied = 2
        }

        /// <summary>
        /// The main app where the document is coming from.
        /// </summary>
        public enum eMDocSourceID
        {
            NotSet = 0,
            Scanned = 1,
            UWConditions = 2,
            Tickets = 3,
            Chargebacks = 4,
            Merchant = 5,
            SalesPartner = 6,
            Lead = 7,
            ThreeDE = 8,
            CBeResponse = 9
        }

        private int _DocID;

        public int DocID
        {
            get { return _DocID; }
            set { _DocID = value; }
        }

        private int _MerchantID;

        public int MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private string _MerchantAppUID;

        public string MerchantAppUID
        {
            get { return _MerchantAppUID; }
            set { _MerchantAppUID = value; }
        }

        private int _DocTypeID;

        public int DocTypeID
        {
            get { return _DocTypeID; }
            set { _DocTypeID = value; }
        }

        private string _DocName;

        public string DocName
        {
            get { return _DocName; }
            set { _DocName = value; }
        }

        private string _OrigName;

        public string OrigName
        {
            get { return _OrigName; }
            set { _OrigName = value; }
        }

        private int _ContentSize;

        public int ContentSize
        {
            get { return _ContentSize; }
            set { _ContentSize = value; }
        }

        private DateTime _DocDate;

        public DateTime DocDate
        {
            get { return _DocDate; }
            set { _DocDate = value; }
        }

        private string _Source;

        public string Source
        {
            get { return _Source; }
            set { _Source = value; }
        }

        private int _ConditionID;

        public int ConditionID
        {
            get { return _ConditionID; }
            set { _ConditionID = value; }
        }

        private string _Description;

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        private string _PrimaryKeyUID;

        public string PrimaryKeyUID
        {
            get { return _PrimaryKeyUID; }
            set { _PrimaryKeyUID = value; }
        }

        private int _PrimaryKeyID;

        public int PrimaryKeyID
        {
            get { return _PrimaryKeyID; }
            set { _PrimaryKeyID = value; }
        }

        private string _MimeType;

        public string MimeType
        {
            get { return _MimeType; }
            set { _MimeType = value; }
        }

        private int _AgentID;

        public int AgentID
        {
            get { return _AgentID; }
            set { _AgentID = value; }
        }

        private string _AgentUID;

        public string AgentUID
        {
            get { return _AgentUID; }
            set { _AgentUID = value; }
        }

        private string _FSPath;

        public string FSPath
        {
            get { return _FSPath; }
            set { _FSPath = value; }
        }

        private string _DocTypeName;

        public string DocTypeName
        {
            get { return _DocTypeName; }
            set { _DocTypeName = value; }
        }

        private string _DocTypeDescription;

        public string DocTypeDescription
        {
            get { return _DocTypeDescription; }
            set { _DocTypeDescription = value; }
        }

        private string _Position;

        public string Position
        {
            get { return _Position; }
            set { _Position = value; }
        }

        private string _DocTypeGroupName;

        public string DocTypeGroupName
        {
            get { return _DocTypeGroupName; }
            set { _DocTypeGroupName = value; }
        }

        private string _DocTypeGroupDescription;

        public string DocTypeGroupDescription
        {
            get { return _DocTypeGroupDescription; }
            set { _DocTypeGroupDescription = value; }
        }

        private int _DocTypeGroupID;

        public int DocTypeGroupID
        {
            get { return _DocTypeGroupID; }
            set { _DocTypeGroupID = value; }
        }

        private byte[] _FileBinary;

        public byte[] FileBinary
        {
            get { return _FileBinary; }
            set { _FileBinary = value; }
        }

        private bool _IsDeleted;

        public bool IsDeleted
        {
            get { return _IsDeleted; }
            set { _IsDeleted = value; }
        }

        private bool _IsExisting;

        public bool IsExisting
        {
            get { return _IsExisting; }
            set { _IsExisting = value; }
        }

        private int _ApprovalStatusID;

        public int ApprovalStatusID
        {
            get { return _ApprovalStatusID; }
            set { _ApprovalStatusID = value; }
        }

        private string _MessageZeus;

        public string MessageZeus
        {
            get { return _MessageZeus; }
            set { _MessageZeus = value; }
        }

        private string _MessageAgent;

        public string MessageAgent
        {
            get { return _MessageAgent; }
            set { _MessageAgent = value; }
        }

        private DateTime _ApprovalEmailSent;

        public DateTime ApprovalEmailSent
        {
            get { return _ApprovalEmailSent; }
            set { _ApprovalEmailSent = value; }
        }

        private int _MDocSourceID;

        public int MDocSourceID
        {
            get { return _MDocSourceID; }
            set { _MDocSourceID = value; }
        }

        private string _UserCreated;

        public string UserCreated
        {
            get { return _UserCreated; }
            set { _UserCreated = value; }
        }

        private bool _IsPrivate;

        public bool IsPrivate
        {
            get { return _IsPrivate; }
            set { _IsPrivate = value; }
        }

        private bool _IsAccessible;

        public bool IsAccessible
        {
            get { return _IsAccessible; }
            set { _IsAccessible = value; }
        }
        // Niranjan:- PXP-4852 Restrict SS group to delete documents when Applications moved back from CU queue to SS queue.
        private bool _DeleteDocEnable;

        public bool DeleteDocEnable
        {
            get { return _DeleteDocEnable; }
            set { _DeleteDocEnable = value; }
        }

        public MDoc()
        {
            this._DocID = 0;
            this._MerchantID = 0;
            this._MerchantAppUID = "";
            this._DocTypeID = 0;
            this._DocName = "";
            this._OrigName = "";
            this._ContentSize = 0;
            this._DocDate = DateTime.MinValue;
            this._Source = "";
            this._ConditionID = 0;
            this._Description = "";
            this._PrimaryKeyUID = "";
            this._PrimaryKeyID = 0;
            this._MimeType = "";
            this._AgentID = 0;
            this._AgentUID = "";
            this._FSPath = "";

            this._DocTypeName = "";
            this._DocTypeDescription = "";
            this._Position = "";
            this._DocTypeGroupName = "";
            this._DocTypeGroupDescription = "";

            this._FileBinary = null;

            this._IsDeleted = false;
            this._IsExisting = true;

            this._ApprovalStatusID = 0;
            this._MessageZeus = "";
            this._MessageAgent = "";

            this._ApprovalEmailSent = DateTime.MinValue;

            this._MDocSourceID = 0;

            this.UserCreated = "";
        }
        
        public virtual string GetRelativeFilePath()
        {
            throw new Exception("Must implement GetRelativeFilePath()");
        }

        public int TotalRecordCount { get; set; }
    }



}
