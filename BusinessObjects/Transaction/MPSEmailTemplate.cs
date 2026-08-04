using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
	public class MPSEmailTemplate
	{
		private int _EmailTemplateID = 0;
        private string _Name = "";
        private string _Content = "";
        private string _Subject = "";
        private int _LanguageID = 0;
        private int _EmailNotificationID = 0;

		public int EmailTemplateID
		{
            get { return this._EmailTemplateID; }
            set { this._EmailTemplateID = value; }
		}

		public string Name
		{
            get { return this._Name; }
            set { this._Name = value; }
		}

		public string Content
		{
            get { return this._Content; }
            set { this._Content = value; }
		}

        public string Subject
        {
            get { return this._Subject; }
            set { this._Subject = value; }
        }

        public int LanguageID
        {
            get { return this._LanguageID; }
            set { this._LanguageID = value; }
        }

        public int EmailNotificationID
        {
            get { return this._EmailNotificationID; }
            set { this._EmailNotificationID = value; }
        }
	}
}
