using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
	public class MPSLogo
	{
		private int logoID;

		public int LogoID
		{
			get { return logoID; }
			set { logoID = value; }
		}

		private Guid foreignUID;

		public Guid ForeignUID
		{
			get { return foreignUID; }
			set { foreignUID = value; }
		}

		private int foreignID;

		public int ForeignID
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

		private byte[] logoContent;

		public byte[] LogoContent
		{
			get { return logoContent; }
			set { logoContent = value; }
		}
	}
}
