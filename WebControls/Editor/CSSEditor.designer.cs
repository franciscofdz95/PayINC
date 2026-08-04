using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Reflection;
using System.IO;

namespace PaymentXP.WebControls.Editor
{
	public partial class CSSEditor : BaseCompositeControl
	{
		private Control Container;
		private Repeater rptInterface;
		private PlaceHolder phLogoUpload;
		private FileUpload fuLogo;
		private Button btnUpload;
		private Button btnDelete;
		public TextBox hdnCSS;

		protected override void CreateChildControls()
		{
			base.CreateChildControls();

			Container = Page.ParseControl(GetContent());

			this.Controls.Add(Container);

			rptInterface = (Repeater)Container.FindControl("rptInterface");
			phLogoUpload = (PlaceHolder)Container.FindControl("phLogoUpload");
			fuLogo = (FileUpload)Container.FindControl("fuLogo");
			btnUpload = (Button)Container.FindControl("btnUpload");
			btnDelete = (Button)Container.FindControl("btnDelete");
			hdnCSS = (TextBox)Container.FindControl("hdnCSS");

			rptInterface.ItemDataBound += new RepeaterItemEventHandler(rptInterface_ItemDataBound);
            //rptInterface.PreRender += new EventHandler(rptInterface_PreRender);
			btnUpload.Click += new EventHandler(btnUpload_Click);
			btnDelete.Click += new EventHandler(btnDelete_Click);
		}
        

		private string GetContent()
		{
			if (Page.Cache["PaymentXP.WebControls.Editor.CSSEditor.ascx"] == null)
			{
				using (StreamReader Reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("PaymentXP.WebControls.Editor.CSSEditor.ascx")))
				{
					Page.Cache["PaymentXP.WebControls.Editor.CSSEditor.ascx"] = Reader.ReadToEnd();
				}
			}

			return (string)Page.Cache["PaymentXP.WebControls.Editor.CSSEditor.ascx"];
		}
	}
}
