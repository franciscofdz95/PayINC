using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucReviewSettings : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //load settings
                LoadFXPSettings();
            }
        }

        public void LoadFXPSettings()
        {
            DataAccess.DataMerchantAppDao.GetFXPSetting(UserSessions.CurrentMerchant);

            this.ddlAction.SelectedValue = UserSessions.CurrentMerchant.FraudXPSetting.ReviewAction.GetHashCode().ToString();
            this.txtReviewDays.Text = UserSessions.CurrentMerchant.FraudXPSetting.ReviewExpiration.ToString();
        }

        public bool SaveSettings()
        {
            UserSessions.CurrentMerchant.FraudXPSetting.CloneFXPSetting();

            UserSessions.CurrentMerchant.FraudXPSetting.ReviewAction = (FXPReviewAction)int.Parse(this.ddlAction.SelectedValue);
            UserSessions.CurrentMerchant.FraudXPSetting.ReviewExpiration = int.Parse(this.txtReviewDays.Text);

            if (DataAccess.DataMerchantAppDao.UpdateFXPSetting(UserSessions.CurrentMerchant))
            {
                string changes = UserSessions.CurrentMerchant.FraudXPSetting.GetChangedValues();

                if (!string.IsNullOrEmpty(changes))
                {
                    DataUser.GetInstance().InsertChangeLog(
                        UserSessions.CurrentMerchant.BusinessDBAName
                        , UserSessions.CurrentUser.UserName
                        , UserSessions.CurrentMerchant.MerchantAppUID
                        , Convert.ToInt32(UserSessions.CurrentMerchant.ID)
                        , "FraudXP"
                        , changes, Constants.PORTAL_PAYMENTXP);
                }

                return true;
            }

            return false;
        }

        public bool FormDataCheck(FormPanels_wucMessage msgControl)
        {
            int expDays;

            if (int.TryParse(this.txtReviewDays.Text, out expDays))
            {
                if (expDays < 1 || expDays > 29)
                {
                    msgControl.AddMessageError("Review Expiration must be between 1 and 29 days.");
                    return false;
                }
            }
            else
            {
                return false;
            }

            return true;
        }
    }
}