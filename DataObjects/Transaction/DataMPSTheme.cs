using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using System.Collections;
using System.Data;

namespace PaymentXP.DataObjects
{
	public class DataMPSTheme
	{
		private static readonly DataMPSTheme instance = new DataMPSTheme();

		public static DataMPSTheme Instance
		{
			get { return instance; }
		}

		private DataMPSTheme()
		{
		}

		public MPSTheme GetActiveTheme(int ForeignID)
		{
			IList<MPSTheme> Themes;
			Hashtable Parameters = new Hashtable();

			Parameters.Add("@ForeignID", ForeignID);
			Parameters.Add("@Active", 1);

			Themes = GetThemes(Parameters);

			if (Themes != null)
				return Themes[0];

			return null;
		}

		public MPSTheme GetActiveTheme(Guid ForeignUID)
		{
			IList<MPSTheme> Themes;
			Hashtable Parameters = new Hashtable();

			Parameters.Add("@ForeignUID", ForeignUID);
			Parameters.Add("@Active", 1);

			Themes = GetThemes(Parameters);

			if (Themes != null)
				return Themes[0];

			return null;
		}

		public MPSTheme GetTheme(Guid ForeignUID, int ThemeID)
		{
			IList<MPSTheme> Themes;
			Hashtable Parameters = new Hashtable();

			Parameters.Add("@ForeignUID", ForeignUID);
			Parameters.Add("@ThemeID", ThemeID);

			Themes = GetThemes(Parameters);

			if (Themes != null)
				return Themes[0];

			return null;
		}

		public IList<MPSTheme> GetThemes(Guid ForeignUID)
		{
			Hashtable Parameters = new Hashtable();

			Parameters.Add("@ForeignUID", ForeignUID);

			return GetThemes(Parameters);
		}

		private IList<MPSTheme> GetThemes(Hashtable Parameters)
		{
			IList<MPSTheme> ThemeList = null;
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_Select_Theme";
			Cmd.CommandType = CommandType.StoredProcedure;

			DataLayer.AppendParamters(Cmd, Parameters);

			using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
			{
				if (Reader.HasRows)
				{
					ThemeList = new List<MPSTheme>();

					while (Reader.Read())
					{
						MPSTheme Theme = new MPSTheme();

						Theme.ThemeID = DataLayer.Field2Int(Reader["ThemeID"]);
						Theme.ThemeUID = (Guid)Reader["ThemeUID"];
						Theme.ForeignUID = (Guid)Reader["ForeignUID"];
						Theme.Name = DataLayer.Field2Str(Reader["Name"]);
						Theme.CSS = DataLayer.Field2Str(Reader["CSS"]);
						Theme.Active = DataLayer.Field2Bool(Reader["Active"]);
						Theme.UserCreated = DataLayer.Field2Str(Reader["UserCreated"]);
						Theme.DateCreated = DataLayer.Field2Date(Reader["DateCreated"]);
						Theme.UserUpdated = DataLayer.Field2Str(Reader["UserUpdated"]);
						Theme.DateUpdated = DataLayer.Field2Date(Reader["DateUpdated"]);

						ThemeList.Add(Theme);
					}
				}
			}

			return ThemeList;
		}

		public bool SetActiveTheme(Guid ForeignUID, int ThemeID, string UserID)
		{
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_SetActive_Theme";
			Cmd.CommandType = CommandType.StoredProcedure;

			Cmd.Parameters.AddWithValue("@ForeignUID", ForeignUID);
			Cmd.Parameters.AddWithValue("@ThemeID", ThemeID);
			Cmd.Parameters.AddWithValue("@UserUpdated", UserID);
			Cmd.Parameters.AddWithValue("@DateUpdated", DateTime.Now);

			return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild()) > 0;
		}

		public bool UpdateTheme(MPSTheme Theme)
		{
			SqlCommand Cmd = DataLayer.ObjectToCmd(Theme);

			Cmd.CommandText = "sp_Update_Theme";
			Cmd.CommandType = CommandType.StoredProcedure;

			return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild()) > 0;
		}

		public void AddTheme(MPSTheme NewTheme)
		{
			SqlCommand Cmd = DataLayer.ObjectToCmd(NewTheme);

			Cmd.CommandText = "sp_Insert_Theme";
			Cmd.CommandType = CommandType.StoredProcedure;

			Cmd.Parameters["@ThemeID"].Direction = ParameterDirection.Output;

			DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());

			NewTheme.ThemeID = (int)Cmd.Parameters["@ThemeID"].Value;
		}
	}
}
