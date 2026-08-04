using System;
using Paysafe.Zeus3DE.Core;
using Paysafe.Zeus3DE.Data;
using Paysafe.Zeus3DE.Services.MDocService;

namespace Paysafe.Zeus3DE.Services
{
    public class DocumentService : BaseRepository<Document>
    {



        public DocumentService() { }

        public int AddDocument(IDocument document)
        {
            try
            {
                //Logging.Zeus3DERestServiceResponse.Info("Uploading document [" + document.PrimaryKeyUID.ToString() + "]");
                //Logging.Zeus3DERestServiceResponse.Info("MDoc Url: [" + this._MDocClient.Endpoint.Address.Uri.AbsolutePath + "]");
                //Logging.Zeus3DERestServiceResponse.Info("File Name: [" + document.FileName + "]");
                //Logging.Zeus3DERestServiceResponse.Info("File Size: [" + document.FileBytes.Length + "]");
                FileUploadSoapClient _MDocClient = new FileUploadSoapClient();
                UploadResponse resp = _MDocClient.UploadFileWithSourceAndUser(
                    document.FileBytes,
                    document.MerchantID,
                    document.MerchantAppUID.ToString(),
                    document.AgentID,
                    document.AgentUID.ToString(),
                    document.ConditionID,
                    document.FileName,
                    document.Source,
                    document.ConditionID,
                    document.Description,
                    document.PrimaryKeyUID.ToString(),
                    document.PrimaryKeyID,
                    document.SourceID,
                    document.UserCreated);

                //Logging.Zeus3DERestServiceResponse.Info("Response from MDoc: [" + resp.StatusMessage + "]");
                //Logging.Zeus3DERestServiceResponse.Info("Doc ID: [" + resp.DocID + "]");

                return resp.DocID;
            }
            catch
            {
                //need to figure out the exception that gets thrown when MDOC service is down 
                //so that we can trigger an SMS message to the team to resolve the issue ASAP

                //  Logging.Zeus3DERestServiceResponse.Info("A " + ex.GetType().Name + " has occurred while uploading the document: " + ex.Message);
                //  Logging.Zeus3DERestServiceResponse.Info("Stack Trace: " + ex.StackTrace);

                //  throw new DocumentException("Failed to upload the document.", ex, 46000);
                return 0;
            }
        }

        //public void UpdateUsername(Document doc)
        //{

        //    using (var dbContext = new Zeus3DEContext())
        //    {
        //        IDocumentService<Document> documentService = new DocumentService<Document>
        //            (new DocumentRepositoryEF<Document>(dbContext));

        //        documentService.UpdateUsername(doc);
        //    }
        //}
    }
}
