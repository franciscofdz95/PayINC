using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

namespace PaymentXP.DataObjects
{
	public class DataMPSLogo
	{
		private static readonly DataMPSLogo instance = new DataMPSLogo();

		public static DataMPSLogo Instance
		{
			get { return instance; }
		}

		private DataMPSLogo()
		{
		}

		public MPSLogo GetLogo(int LogoID)
		{
			Hashtable Parameters = new Hashtable();

			Parameters.Add("@LogoID", LogoID);

			return GetLogo(Parameters);
		}

		public MPSLogo GetLogo(Guid ForeignUID)
		{
			Hashtable Parameters = new Hashtable();

			Parameters.Add("@ForeignUID", ForeignUID);

			return GetLogo(Parameters);
		}

		public bool DeleteLogo(Guid ForeignUID)
		{
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_Delete_Logo";
			Cmd.CommandType = CommandType.StoredProcedure;

			Cmd.Parameters.AddWithValue("@ForeignUID", ForeignUID);

			return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild()) > 0;
		}

		public MPSLogo GetLogo(Hashtable Parameters)
		{
			MPSLogo Logo = null;
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_Select_Logo";
			Cmd.CommandType = CommandType.StoredProcedure;

			DataLayer.AppendParamters(Cmd, Parameters);

			using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd,DataLayer.ConnectStringBuild()))
			{
				if (Reader.Read())
				{
					Logo = new MPSLogo();
					Logo.LogoID = DataLayer.Field2Int(Reader["LogoID"]);
					Logo.ForeignUID = (Guid)Reader["ForeignUID"];
					Logo.LogoContent = (byte[])Reader["LogoContent"];
                    Logo.ForeignID = DataLayer.Field2Int(Reader["ForeignID"]);
				}
			}

			return Logo;
		}

		public void AddLogo(MPSLogo Logo)
		{
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_Insert_Logo";
			Cmd.CommandType = CommandType.StoredProcedure;

			Cmd.Parameters.Add("@LogoID", SqlDbType.Int);
			Cmd.Parameters.AddWithValue("@ForeignUID", Logo.ForeignUID);
			Cmd.Parameters.AddWithValue("@ForeignID", Logo.ForeignID);
			Cmd.Parameters.AddWithValue("@ForeignType", Logo.ForeignType);
			Cmd.Parameters.AddWithValue("@LogoContent", Logo.LogoContent);

			Cmd.Parameters["@LogoID"].Direction = ParameterDirection.Output;

			DataLayer.ExecuteSQL(Cmd,DataLayer.ConnectStringBuild());

			Logo.LogoID = (int)Cmd.Parameters["@LogoID"].Value;
		}

		public bool UpdateLogo(Hashtable Parameters)
		{
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_Update_Logo";
			Cmd.CommandType = CommandType.StoredProcedure;

			DataLayer.AppendParamters(Cmd, Parameters);

			return DataLayer.ExecuteSQL(Cmd,DataLayer.ConnectStringBuild()) > 0;
		}
	}
}
