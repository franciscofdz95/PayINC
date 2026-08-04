using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class Zeus3DERequest : IZeus3DERequest
    {

        public Zeus3DERequest()
        {
            this.DateCreated = System.DateTime.Now;
            this.DateUpdated = System.DateTime.Now;
            this.RequestSentDate = System.DateTime.Now;
            this.RequestStatusCode = 200;
        }

        [Key]
        [Column("3DERequestID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int RequestID
        {
            get;
            set;
        }

        public int ZID
        {
            get;
            set;
        }

         [Column("3DEMultiLinkDecisionId")]
        public int MultiLinkDecisionId
        {
            get;
            set;
        }

        public string JsonRequest
        {
            get;
            set;
        }

        [Column("3DERequestStatusCode")]
        public int RequestStatusCode
        {
            get;
            set;
        }

        [Column("3DERequestMessage")]
        public string RequestMessage
        {
            get;
            set;
        }

        public string JsonAcknowledgement
        {
            get;
            set;
        }

        public int RunID
        {
            get;
            set;
        }

        public DateTime? RequestSentDate
        {
            get;
            set;
        }

        [MaxLength(50)]
        [Column("UserCreated", TypeName = "nvarchar")]
        public string RequestSentBy
        {
            get;
            set;
        }

        public DateTime? AcknowledgeReceivedDate
        {
            get;
            set;
        }

        public DateTime? ResponseReceivedDate
        {
            get;
            set;
        }

        public DateTime? DateCreated
        {
            get;
            set;
        }

        public DateTime? DateUpdated
        {
            get;
            set;
        }       
    }
}
