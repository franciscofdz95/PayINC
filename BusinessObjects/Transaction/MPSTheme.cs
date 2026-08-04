using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
	public class MPSTheme
	{
		private int themeID;

		public int ThemeID
		{
			get { return themeID; }
			set { themeID = value; }
		}

		private Guid themeUID;

		public Guid ThemeUID
		{
			get { return themeUID; }
			set { themeUID = value; }
		}

		private Guid foreignUID;

		public Guid ForeignUID
		{
			get { return foreignUID; }
			set { foreignUID = value; }
		}

		private int? foreignID;

		public int? ForeignID
		{
			get { return foreignID; }
			set { foreignID = value; }
		}

		private string foreignType;

		public string ForeignType
		{
			get { return foreignType; }
			set { foreignType = value; }
		}

		private string name;

		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		private string css;

		public string CSS
		{
			get { return css; }
			set { css = value; }
		}

		private bool active;

		public bool Active
		{
			get { return active; }
			set { active = value; }
		}

		private string userCreated;

		public string UserCreated
		{
			get { return userCreated; }
			set { userCreated = value; }
		}

		private DateTime? dateCreated;

		public DateTime? DateCreated
		{
			get { return dateCreated; }
			set { dateCreated = value; }
		}

		private string userUpdated;

		public string UserUpdated
		{
			get { return userUpdated; }
			set { userUpdated = value; }
		}

		private DateTime? dateUpdated;

		public DateTime? DateUpdated
		{
			get { return dateUpdated; }
			set { dateUpdated = value; }
		}
	}
}
