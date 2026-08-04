using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.WebControls.Editor
{
	public class Setting
	{
		private string label;

		public string Label
		{
			get { return label; }
			set { label = value; }
		}

		private string cssSelector;

		public string CSSSelector
		{
			get { return cssSelector; }
			set { cssSelector = value; }
		}

		private string previewHTML;

		public string PreviewHTML
		{
			get { return previewHTML; }
			set { previewHTML = value; }
		}

		private string defaultCSS;

		public string DefaultCSS
		{
			get { return defaultCSS; }
			set { defaultCSS = value; }
		}

        private string defaultColor;

        public string DefaultColor
        {
            get { return defaultColor; }
            set { defaultColor = value; }
        }

		public Setting(string Label, string CSSSelector, string PreviewHTML, string DefaultCSS, string DefaultColor)
		{
			label = Label;
			cssSelector = CSSSelector;
			previewHTML = PreviewHTML;
			defaultCSS = DefaultCSS;
            defaultColor = DefaultColor;
		}

        public Setting(string Label, string CSSSelector, string PreviewHTML, string DefaultCSS)
        {
            label = Label;
            cssSelector = CSSSelector;
            previewHTML = PreviewHTML;
            defaultCSS = DefaultCSS;
           // defaultColor = DefaultColor;
        }
	}
}
