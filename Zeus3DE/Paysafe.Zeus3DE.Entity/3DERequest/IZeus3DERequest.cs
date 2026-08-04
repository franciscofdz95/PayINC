using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Data
{
    public interface IZeus3DERequest
    {
       int RequestID
       {
            get;
       }

       int ZID
       {
           get;
       }

       int MultiLinkDecisionId
       {
           get;
       }

       String JsonRequest
       {
           get;
       }

       int RequestStatusCode
       {
           get;
       }

       String RequestMessage
       {
           get;
       }

       String JsonAcknowledgement
       {
           get;
       }

       int RunID
       {
           get;
       }

       DateTime? RequestSentDate
       {
           get;
       }

       String RequestSentBy
       {
           get;
       }

       DateTime? AcknowledgeReceivedDate
       {
           get;
       }

       DateTime? ResponseReceivedDate
       {
           get;
       }

       DateTime? DateCreated
       {
           get;
       }

       DateTime? DateUpdated
       {
           get;
       }


    }
}
