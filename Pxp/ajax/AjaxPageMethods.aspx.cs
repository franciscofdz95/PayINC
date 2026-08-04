using System;
using System.Web.Services;

public partial class ajax_AjaxPageMethods : System.Web.UI.Page
{

    [WebMethod(EnableSession = false)]
    public static string HelloWorld()
    {
        return "Hello: " + DateTime.Now.Millisecond;
    }
}
