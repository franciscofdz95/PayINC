using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class web_SecureChargebackForms_frmChargebackQueues : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Chargeback;
        this.Master.SetSideMenu = "Case Queues";
        string strFaxNumberText = WebUtil.GetFaxNumber(ChargebackFacade.GetDataSourceIDByMerchantID(UserSessions.CurrentMerchant.SettlePlatformMid));
        if (!string.IsNullOrEmpty(strFaxNumberText))
        {
            //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-4-2018 start
            lblFaxNumber.Text = strFaxNumberText;
            //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-4-2018 end   
            //PXP-13245 by Satyajit on 6/10/2020
            lblMDRFaxNumber.Text = strFaxNumberText;
        }
          if (!this.IsPostBack)
            {
                if (UserSessions.CurrentMerchant != null)
                {
                    bool IsEResponseEnabled = UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.DisputeViaEResponse;

                    WucCBQueue1.SettlePlatformMID = UserSessions.CurrentMerchant.SettlePlatformMid;
                    WucCBQueue1.PostBackURL = WebUtil.GetMyUrl();
                    WucCBQueue1.RecordType = rblRecordType.SelectedValue;
                    WucCBQueue1.CBCaseStatus = CBCase.eCBCaseStatus.NEW;
                    WucCBQueue1.SetDataSource();


                    WucCBQueue2.SettlePlatformMID = UserSessions.CurrentMerchant.SettlePlatformMid;
                    WucCBQueue2.PostBackURL = WebUtil.GetMyUrl();
                    WucCBQueue2.RecordType = rblRecordType.SelectedValue;
                    
                    if(!IsEResponseEnabled)
                        WucCBQueue2.CBCaseStatus = CBCase.eCBCaseStatus.PENDING;
                    else
                        WucCBQueue2.CBCaseStatusList = string.Format("{0},{1},{2},{3}"
                        , Convert.ToString((int)CBCase.eCBCaseStatus.PENDING)
                        , Convert.ToString((int)CBCase.eCBCaseStatus.PENDINGACCEPTED)
                        , Convert.ToString((int)CBCase.eCBCaseStatus.PENDINGSENTTOBANK)
                        , Convert.ToString((int)CBCase.eCBCaseStatus.ERROR)
                        );

                    WucCBQueue2.SetDataSource();


                    WucCBQueue8.SettlePlatformMID = UserSessions.CurrentMerchant.SettlePlatformMid;
                    WucCBQueue8.PostBackURL = WebUtil.GetMyUrl();
                    WucCBQueue8.RecordType = rblRecordType.SelectedValue;
                    WucCBQueue8.CBCaseStatusList = string.Format("{0},{1}"
                        , Convert.ToString((int)CBCase.eCBCaseStatus.INPROCESS)
                        , Convert.ToString((int)CBCase.eCBCaseStatus.SENTTOBANK)
                        );

                    WucCBQueue8.SetDataSource();


                }
            }
        this.PreRender += new EventHandler(web_SecureChargebackForms_frmChargebackQueues_PreRender);

    }

    protected void web_SecureChargebackForms_frmChargebackQueues_PreRender(object sender, EventArgs e)
    {
        lblNew.Text = string.Format("({0})", WucCBQueue1.GetTotals);

        lblPending.Text = string.Format("({0})", WucCBQueue2.GetTotals);

        lblInProcMeritus.Text = string.Format("({0})", WucCBQueue8.GetTotals);
    }

    protected void rblRecordType_SelectedIndexChanged(object sender, EventArgs e)
    {
        RadioButtonList rbl = (RadioButtonList)sender;
        WucCBQueue1.RecordType = rbl.SelectedValue;
        WucCBQueue1.SetDataSource();

        WucCBQueue2.RecordType = rbl.SelectedValue;
        WucCBQueue2.SetDataSource();

        WucCBQueue8.RecordType = rbl.SelectedValue;
        WucCBQueue8.SetDataSource();
    }
}
