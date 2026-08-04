using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.IO;
using System.Configuration;
using PaymentXP.DataObjects;
using System.Text.RegularExpressions;

namespace PaymentXP.Facade
{
    public class DocumentFacade
    {

        /// <summary>
        /// Factory Method to fetch a File Group Object
        /// </summary>
        /// <param name="objUR"></param>
        /// <returns></returns>
        public static MDoc DocumentFactory(int doc_type_group_id)
        {
            MDoc mdb = null;

            switch (doc_type_group_id)
            {
                case (int)MDoc.eMDocTypeGroup.Agent:
                    mdb = new AgentDoc();
                    break;

                case (int)MDoc.eMDocTypeGroup.Merchant:
                    mdb = new MerchantDoc();
                    break;

                case (int)MDoc.eMDocTypeGroup.Chargeback:
                    mdb = new ChargebackDoc();
                    break;

                case (int)MDoc.eMDocTypeGroup.Ticket:
                    mdb = new TicketDoc();
                    break;

                case (int)MDoc.eMDocTypeGroup.SalesPartner:
                    mdb = new SalesPartnerDoc();
                    break;

                case (int)MDoc.eMDocTypeGroup.Lead:
                    mdb = new LeadDoc();
                    break;

                case (int)MDoc.eMDocTypeGroup.CBeResponse:
                    mdb = new CBeResponseDoc();
                    break;
            }

            return mdb;
        }

        public static int InsertToDB(MDoc objM, string relative_path, string system_filename)
        {
            int DocID = 0;

            string full_final_path = string.Format("{0}{1}\\{2}"
                , ConfigurationManager.AppSettings["UploadRoot"]
                , relative_path
                , system_filename
                );

            if (File.Exists(full_final_path))
            {
                FileInfo fi = new FileInfo(full_final_path);

                string guid_part = system_filename.Split(new char[] { '_' })[0];

                string clean_filename = fi.Name.Substring(guid_part.Length + 1);

                objM.FSPath = relative_path + "\\" + system_filename;

                DataDocuments data = DataAccess.DataDocumentsDao;
                DocID = data.InsertMDocument(objM);

            }
            return DocID;
        }

        public static GenericStatus SaveFile(FileInfo fi, MDoc objM)
        {
            GenericStatus objRet = null;

            if (File.Exists(fi.FullName))
            {

                String relative_path = objM.GetRelativeFilePath();

                string full_path = string.Format("{0}{1}", ConfigurationManager.AppSettings["UploadRoot"], relative_path);
                //Replacing the Chars \/:*?<>| as windows doesnot allow these chars to be saved as file name.
                //These special charechters may come up when the filename is generated.
                string full_final_path = string.Format("{0}{1}\\{2}", ConfigurationManager.AppSettings["UploadRoot"], relative_path, Regex.Replace(fi.Name, @"\/:*?<>|", ""));

                if (!Directory.Exists(full_path))
                {
                    Directory.CreateDirectory(full_path);
                }

                File.Move(fi.FullName, full_final_path);

                int DocID = DocumentFacade.InsertToDB(objM, relative_path, fi.Name);

                if (DocID > 0)
                {
                    objRet = new GenericStatus(DocID, "Success");
                }
                else
                {
                    objRet = new GenericStatus(DocID, "Unknown");
                }

            }
            else
            {
                throw new Exception("no file received");
            }

            return objRet;
        }
    }
}
