using Paysafe.Zeus3DE.Util;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class Document : IDocument
    {
        [Key]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int DocID
        {
            get;
            set;
        }

        public int MerchantID
        {
            get;
            set;
        }

        public Guid MerchantAppUID
        {
            get;
            set;
        }

        public int AgentID
        {
            get;
            set;
        }

        public Guid AgentUID
        {
            get;
            set;
        }

        public int DocTypeID
        {
            get;
            set;
        }

        public string Source
        {
            get;
            set;
        }

        public int ConditionID
        {
            get;
            set;
        }

        public string Description
        {
            get;
            set;
        }

        public Guid PrimaryKeyUID
        {
            get;
            set;
        }

        public int PrimaryKeyID
        {
            get;
            set;
        }
        [NotMapped]
        public int SourceID
        {
            get;
            set;
        }

        public string UserCreated
        {
            get;
            set;
        }

        public Constants.MimeTypes MimeType
        {
            get;
            set;
        }
        [NotMapped]
        public byte[] FileBytes
        {
            get;
            set;
        }
        [NotMapped]
        public string FileName
        {
            get;
            set;
        }
        [NotMapped]
        public string DeclaredMimeType
        {
            get;
            set;
        }

    }
}
