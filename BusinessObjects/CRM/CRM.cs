using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.CRM
{
   //PXP-8043 Added by sanidhya
   public class CRM
    {
       private int _crmid;
       public int CRMID {
           get { return _crmid; }
           set { _crmid = value; }
       }
       private string _crmuid;
       public string CRMUID {
           get { return _crmuid; }
           set { _crmuid = value; }
       }
       private string _name { get; set; }
       public string Name {
           get { return _name; }
           set { _name = value; }
       }
       private string _type;
       public string Type {
           get { return _type; }
           set { _type = value; }
       }
       private DateTime? _certifiedDate;
       public DateTime? CertifiedDate {
           get { return _certifiedDate; }
           set { _certifiedDate = value; }
       }
       private bool? _acceptTransactions;
       public bool? AcceptTransactions {
           get { return _acceptTransactions; }
           set { _acceptTransactions = value; }
       }
       private string _createdBy;
       public string CreatedBy {
           get { return _createdBy; }
           set { _createdBy = value; }
       }
       private DateTime? _createdDate;
       public DateTime? CreatedDate {
           get { return _createdDate; }
           set { _createdDate = value; }
       }
       private string _updatedBy;
       public string UpdatedBy {
           get { return _updatedBy; }
           set{_updatedBy=value;}
       }
       private DateTime? _updatedDate;
       public DateTime? UpdatedDate {
           get { return _updatedDate; }
           set { _updatedDate = value; }
       }
       private string _statusUID;
       public string StatusUID {
           get { return _statusUID; }
           set { _statusUID = value; }
       }
       private string _description;
       public string Description {
           get { return _description; }
           set { _description = value; }
       }
       //PXP-8638: Sanidhya
       private string _tppCertifiedFlag;
       public string TPPCertifiedFlag {
           get { return _tppCertifiedFlag; }
           set { _tppCertifiedFlag = value; }
       }
       //PXP-8896: abarua
       //PXP-11432 
       private bool _EnableConsentAPI;
       public bool EnableConsentAPI
       {
           get { return _EnableConsentAPI; }
           set { _EnableConsentAPI = value; }
       }
       //START:PXP-11432 Implement Consumer Consent API Call for M1 CRM By Ali
       private bool _IsTranInEndPoint;
       public bool IsTranInEndPoint
       {
           get { return _IsTranInEndPoint; }
           set { _IsTranInEndPoint = value; }
       }

       private string _EndPointUrl;
       public string EndPointUrl
       {
           get { return _EndPointUrl; }
           set { _EndPointUrl = value; }
       }

       private bool _IsAuthenticationBearer;
       public bool IsAuthenticationBearer
       {
           get { return _IsAuthenticationBearer; }
           set { _IsAuthenticationBearer = value; }
       }

       private string _BearerValue;
       public string BearerValue
       {
           get { return _BearerValue; }
           set { _BearerValue = value; }
       }
        //End:PXP-11432 Implement Consumer Consent API Call for M1 CRM By Ali

       private bool _IsAuthenticationBasic;
       public bool IsAuthenticationBasic
       {
           get { return _IsAuthenticationBasic; }
           set { _IsAuthenticationBasic = value; }
       }

       private string _UserName;
       public string UserName
       {
           get { return _UserName; }
           set { _UserName = value; }
       }
       private string _Password;
       public string Password
       {
           get { return _Password; }
           set { _Password = value; }
       }
        private bool _IsXApiKey;
        public bool IsXApiKey
        {
            get { return _IsXApiKey; }
            set { _IsXApiKey = value; }
        }
        private string _XApiKey;
        public string XApiKey
        {
            get { return _XApiKey; }
            set { _XApiKey = value; }
        }
        private bool _HasHeaders;
        public bool HasHeaders
        {
            get { return _HasHeaders; }
            set { _HasHeaders = value; }
        }
    }
}
