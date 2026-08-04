using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.WebControls.Editor
{
	public class Settings : List<Setting>
	{
		public void Add(string Label, string CSSClass, string PreviewHTML, string DefaultCSS, string DefaultColor)
		{
			Add(new Setting(Label, CSSClass, PreviewHTML, DefaultCSS,DefaultColor));
		}
	}
}
