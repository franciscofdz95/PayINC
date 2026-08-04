using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;

namespace PaymentXP.WebControls
{
	public class BaseCompositeControl : CompositeControl
	{
		protected void RegisterClientScriptResource(string Resource)
		{
			Page.ClientScript.RegisterClientScriptResource(this.GetType(), Resource);
		}

		protected void RegisterStartupScript(string Key, string Script)
		{
			if (!Page.ClientScript.IsStartupScriptRegistered(Key))
				Page.ClientScript.RegisterStartupScript(this.GetType(), Key, Script, true);
		}

		protected void RegisterClientScriptBlock(string Key, string Script)
		{
			if (!Page.ClientScript.IsClientScriptBlockRegistered(Key))
				Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Key, Script, true);
		}
	}
}
