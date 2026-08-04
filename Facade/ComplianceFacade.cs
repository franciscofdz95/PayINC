using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Notify;
using PaymentXP.DataObjects;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PaymentXP.Facade
{
    //START: Notify Compliance team when new CRM Added by Ali Khan for PXP-8804 
    public class ComplianceFacade
    {
        public static MPSEmailTemplate CheckNotifyNewCRM(string CRMName, string BusinessLegalName, string BusinessDBAName, string MerchantId, string CurrentStatus, string AgentDBA)
        {
            DataCompliance dataComliance = new DataCompliance();
            Hashtable prms = new Hashtable();

            string AlertName = "New CRM";

            prms.Add("@TPPName", CRMName.Trim());
            prms.Add("@Type", "CRM");
            MPSEmailTemplate emailTemplate = null;
            if (!dataComliance.IsExistsTTPName(prms))
            {
                //Create Email Template
                DataMPSEmailTemplate dataMPSEmailTemplate = new DataMPSEmailTemplate();
                emailTemplate = dataMPSEmailTemplate.GetTemplate("NewCRMTemplate");
                if (emailTemplate != null)
                {
                    MPSEmailTemplate email = new MPSEmailTemplate();
                    Dictionary<string, string> diSubject = new Dictionary<string, string>()
                     {
                          {"CRMName", CRMName},
                          {"BusinessDBAName", BusinessDBAName},
                          {"MerhcantId", MerchantId},
                          {"CurrentStatus", CurrentStatus}
                     };
                    Dictionary<string, string> diContent = new Dictionary<string, string>()
                     {
                          {"DateTime", DateTime.Today.ToString("MM/dd/yyyy")},
                          {"AlertName", AlertName},
                          {"BusinessLegalName", BusinessLegalName},
                          {"BusinessDBAName", BusinessDBAName},
                          {"AgentDBA", AgentDBA},
                          {"CRMName", CRMName}
                     };
                    string content = string.Empty;
                    CommonUtility.Template objT = new CommonUtility.Template();
                    objT.getTemplateAndFill_FromString(emailTemplate.Subject, diSubject, ref content);
                    email.Subject = content;
                    content = string.Empty;
                    objT.getTemplateAndFill_FromString(emailTemplate.Content, diContent, ref content);
                    email.Content = content;
                    emailTemplate = email;
                }

            }
            return emailTemplate;
        }

        /// <summary> PXP-8619 Rohit
        /// This method checks if a CRM is already present in the Ref_CRM
        /// </summary>
        /// <param name="CRMName"></param>
        /// <returns></returns>
        public static bool IsCRMNameExists(string CRMName)
        {
            bool isExists = false;
            DataCompliance dataComp = DataAccess.DataComplianceDao;
            Hashtable prms_IsExistsTPP = new Hashtable();
            prms_IsExistsTPP.Add("@TPPName", CRMName.Trim());
            prms_IsExistsTPP.Add("@Type", "CRM");
            isExists = dataComp.IsExistsTTPName(prms_IsExistsTPP);
            return isExists;
        }
    }
    //END: Notify Compliance team when new CRM Added by Ali Khan for PXP-8804 
}
