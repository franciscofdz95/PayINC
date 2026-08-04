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
using System.Collections.Generic;
using PaymentXP.DataObjects;

public partial class frmSplash : System.Web.UI.Page
{
    private string _default_return_url = "~/FormHome/frmDesktop.aspx";

    private string _key = "";

    private IList<MeritusAlert> _li = null;

    private string _UID = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        this.always_init();

        if (!Page.IsPostBack)
        {
            this.initialize();
        }
    }

    protected void always_init()
    {
        string template_dir_url = "";

        this._key = CommonUtility.Util.if_s(Request.QueryString["UID"]).ToUpper();

        if (!string.IsNullOrEmpty(this._key)
                && Session[this._key + "_SplashList"] != null
                && Session[this._key + "_SplashReturnUrl"] != null)
        {

            hypReturnUrl.NavigateUrl = (string)Session[this._key + "_SplashReturnUrl"];
            hypReturnUrl2.NavigateUrl = (string)Session[this._key + "_SplashReturnUrl"];

            this._li = (IList<MeritusAlert>)Session[this._key + "_SplashList"];

            if (this._li != null && this._li.Count > 0)
            {
                
                lit.Text = this._li[0].HTMLContent;
                Page.Title = this._li[0].Subject;
                DataCCBatchDeposits.InsertMeritusAlertsSplashLog(this._li[0].AlertID, UserSessions.CurrentUser.UID);

                if (this._li.Count == 1)
                {
                    lbNext.Visible = false;
                    lbNext2.Visible = false;
                }
                else if (this._li.Count > 1)
                {
                    lbNext.Visible = true;
                    lbNext2.Visible = true;

                }

                if (UserSessions.CurrentPrivateLabel != null)
                {

                    // fill in private label stuff here
                    if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS.ToUpper())
                    {

                        //pnlMeritusAlerts.CssClass = "mpsalerts";

                        template_dir_url = "https://www.paymentxp.com/PrivateLabel/";

                        // set header properties
                        pnlHeader.Visible = true;
                        imgHeader.ImageUrl = template_dir_url + "avantus-logo.jpg";
                        pnlHeader.CssClass = "mpsheader";

                        // set body properties
                        pnlBody.Visible = true;
                        pnlBody.CssClass = "mpsbody";

                        // set footer properties
                        //pnlFooter.CssClass = "mpsfooter";

                    }
                    else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_SECUREDACH.ToUpper())
                    {
                        // set css class specific to just Paysafe alerts
                        pnlMeritusAlerts.CssClass = "mpsalerts";

                        // set body properties
                        pnlBody.Visible = true;
                        pnlBody.CssClass = "mpsbody";

                    }
                    else
                    {
                        // screw it, private label could not be found or not set, just goto default_url
                        Response.Redirect(this._default_return_url);
                    }

                }
                else
                {
                    // set css class specific to just Paysafe alerts
                    pnlMeritusAlerts.CssClass = "mpsalerts";
                    string template_dir = ConfigurationManager.AppSettings["template_dir"];
                    template_dir_url = template_dir;

                    // set header properties
                    pnlHeader.Visible = true;
                    imgHeader.ImageUrl = template_dir_url + "Meritus_Header.jpg";
                    pnlHeader.CssClass = "mpsheader";

                    // set footer properties
                    pnlFooter.Visible = true;
                    imgFooter.ImageUrl = template_dir_url + "Meritus_Footer.jpg";
                    pnlFooter.CssClass = "mpsfooter";

                    // set body properites
                    pnlBody.Visible = true;
                    pnlBody.CssClass = "mpsbody";

                }

            }
            else
            {
                Response.Redirect(this._default_return_url);
            }


        }
        else
        {
            Response.Redirect(this._default_return_url);
        }

    }

    protected void initialize()
    {



    }

    protected void lbNext_Click(object sender, EventArgs e)
    {
        // remove the first one.
        if (this._li != null && this._li.Count > 0)
        {
            // handle this case if it ever arises. this button should not even be visible if there is 1 element in this._li.
            if (this._li.Count == 1)
            {
                lbNext.Visible = false;
                lbNext2.Visible = false;
            }
            else
            {
                this._li.RemoveAt(0);

                if (this._li.Count == 1)
                {
                    lbNext.Visible = false;
                    lbNext2.Visible = false;
                }

                Session[this._key + "_SplashList"] = this._li;
            }

            lit.Text = this._li[0].HTMLContent;
            DataCCBatchDeposits.InsertMeritusAlertsSplashLog(this._li[0].AlertID, UserSessions.CurrentUser.UID);
        }

    }

}
