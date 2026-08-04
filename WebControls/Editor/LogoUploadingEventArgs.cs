using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace PaymentXP.WebControls.Editor
{
	public class LogoUploadingEventArgs : EventArgs
	{
		private HttpPostedFile postedFile;

		public HttpPostedFile PostedFile
		{
			get { return postedFile; }
			set { postedFile = value; }
		}

		public LogoUploadingEventArgs(HttpPostedFile PostedFile)
		{
			postedFile = PostedFile;
		}
	}
}
