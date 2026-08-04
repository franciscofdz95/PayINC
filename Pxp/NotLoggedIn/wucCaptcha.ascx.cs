using PaymentXP.DataObjects;
using System;

namespace pxp.NotLoggedIn
{
    public partial class wucCaptcha : System.Web.UI.UserControl
    {
        //private string CaptchaVerify { get { return Session["CaptchaVerify"] != null ? Session["CaptchaVerify"].ToString() : null; } }
        //private string CaptchaValue { get { return txtCaptchaCode.Text; } }
        //public string FormName { get; set; }
        //public int PortalID { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (lblError.Visible)
            //    lblError.Visible = false;
        }
        //public bool IsValid()
        //{
            //if (CaptchaVerify != null && CaptchaValue.ToLower().Equals(CaptchaVerify))
            //{
            //    var val = DataSecurity.GetInstance().ValidateCaptchaCode(CaptchaVerify, FormName, PortalID);

            //    if (val == 1)
            //        return true;
            //    else if (val == -1)
            //    {
            //        lblError.Text = "Captcha is unable to be used, try later";
            //        lblError.Visible = true;
            //        return false;
            //    }
            //    else
            //    {
            //        lblError.Text = "Captcha has been used earlier";
            //        lblError.Visible = true;
            //        return false;
            //    }
            //}
            //else
            //{
            //    lblError.Text = "Captcha isn't matching";
            //    lblError.Visible = true;
            //    return false;
            //}
        //}
    }
}