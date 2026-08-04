using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pxp.FormHome
{
    public partial class frmProducts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            if (perform == false)
                Response.Redirect("~/frmNoAccess.aspx");

            this.wucProductSubscription1.MerchantID = int.Parse(UserSessions.CurrentMerchant.ID);
            this.wucProductSubscription1.PortalID = PaymentXP.BusinessObjects.Constants.PAYMENTXP_PORTAL;
            this.wucProductSubscription1.PrivateLabelUID = UserSessions.CurrentMerchant.PrivateLabelUID;
            this.wucProductSubscription1.UserUID = new Guid(UserSessions.CurrentUser.UID);
        }

        protected override void OnPreRenderComplete(EventArgs e)
        {
            if (UserSessions.CurrentMerchant != null)
            {
                UserSessions.CurrentMerchant = PaymentXP.DataObjects.DataMerchantApp.GetInstance().GetMerchantApp(UserSessions.CurrentMerchant.MerchantAppUID);
                Master.DrawMenu();
            }

            base.OnPreRenderComplete(e);
        }
    }
}