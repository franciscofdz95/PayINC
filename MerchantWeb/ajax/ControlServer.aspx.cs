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
using System.Text;
using System.IO;

public partial class ajax_ControlServer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        StringBuilder sb = new StringBuilder();
        StringWriter tw = new StringWriter(sb);
        HtmlTextWriter hw = new HtmlTextWriter(tw);

        if (Request["control"] != null)
        {
            switch (Request["control"])
            {
                case "testcontrol":
                    ucontrol_TestControl obj1 = (ucontrol_TestControl)Page.LoadControl("~/ucontrol/TestControl.ascx");
                    obj1.SetParams(Request);
                    obj1.ForcePreRender();
                    obj1.RenderControl(hw);
                    obj1.Output(sb.ToString());
                    break;

                //case "wucCBHistoryGrid":
                //    ucontrol_wucCBHistoryGrid obj2 = (ucontrol_wucCBHistoryGrid)Page.LoadControl("~/ucontrol/wucCBHistoryGrid.ascx");
                //    obj2.SetParams(Request);
                //    obj2.ForcePreRender();
                //    obj2.RenderControl(hw);
                //    obj2.Output(sb.ToString());
                //    break;
            }
        }

    }

    // NOTE: VERY NECESSARY. tricks .net into letting you run controls without it being placed in  form runat=server tag.
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
}
