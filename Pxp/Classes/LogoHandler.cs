using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Web.SessionState;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.IO;

/// <summary>
/// Summary description for LogoHandler
/// </summary>
public class LogoHandler : IHttpHandler, IReadOnlySessionState
{
	public LogoHandler()
	{
		//
		// TODO: Add constructor logic here
		//
	}

	#region IHttpHandler Members

	public bool IsReusable
	{
		get { return false; }
	}

    public void ProcessRequest(HttpContext context)
    {
        MPSLogo mpslogo = null;

        if (!string.IsNullOrEmpty(context.Request.QueryString["ThemeUID"]))
        {
            Guid ThemeUID = new Guid(context.Request.QueryString["ThemeUID"]);
            mpslogo = DataMPSLogo.Instance.GetLogo(ThemeUID);
        }

        if (mpslogo != null)
        {
            if (mpslogo.ForeignID > 0)
            {
                context.Response.CacheControl = "no-cache";
                context.Response.ContentType = "image/jpeg";
                context.Response.OutputStream.Write(mpslogo.LogoContent, 0, mpslogo.LogoContent.Length);
            }
            else
            {
                this.DisplayDefaultLogo(context);
            }
        }
        else
        {
            this.DisplayDefaultLogo(context);
        }
    }

    private void DisplayDefaultLogo(HttpContext context)
    {
        byte[] Logo;

        using (FileStream LogoFile = new FileStream(context.Server.MapPath("~/images/logodarkblue.gif"), FileMode.Open, FileAccess.Read))
        {
            using (BinaryReader Reader = new BinaryReader(LogoFile))
            {
                Logo = Reader.ReadBytes((int)LogoFile.Length);
            }
        }

        if (Logo != null)
        {
            context.Response.CacheControl = "no-cache";
            context.Response.ContentType = "image/gif";
            context.Response.OutputStream.Write(Logo, 0, Logo.Length);
        }
    }

	#endregion
}
