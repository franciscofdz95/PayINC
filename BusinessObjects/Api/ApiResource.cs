using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Api
{
    [Serializable]
    public class ApiResource
    {        

        public int ApiResourceID { get; set; }

        public string ResourceUrl { get; set; }

        public string ResourceName { get; set; }

        public string ShortDescription { get; set; }

        public string FullDescription { get; set; }

        public bool IsPublic { get; set; }

        public DateTime DateCreated { get; set; }

        public int ApiGroupID { get; set; }

        public IList<ApiField> ApiFields { get; set; }

        public IList<ApiParam> ApiParameters { get; set; }
        
        public ApiErrors ApiErrors { get; set; }

        public string Method { get; set; }

        public string COF { get; set; } //PXP-12185 anuj kumar
        
    }
}
