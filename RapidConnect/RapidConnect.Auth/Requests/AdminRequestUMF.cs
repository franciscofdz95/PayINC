using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    public class AdminRequestUMF : RequestUMF
    {
        
        public AdminRequestUMF()
        {
 
        }

        protected override void InitGroups()
        {
            base.InitGroups();
        }

        private void SetCreditSaleGroups()
        {
            this.adminReq.CommonGrp = this.commonGrpField;

            this.gmfMsgVar.Item = this.adminReq;
        }
    }
}
