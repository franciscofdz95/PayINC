using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;
using CommonUtility;

namespace PaymentXP.DataObjects
{
    public class DataAppointment
    {

        private static DataAppointment m_Instance;

        public static DataAppointment GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataAppointment();

            return m_Instance;
        }
        protected DataAppointment()
        { }

        public DataSet GetAppointments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAppointments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetAppointmentsKeyword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAppointmentsKeyword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetAppointments(Lead lead)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@LeadsUID", lead.LeadID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAppointments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public Appointment GetAppointment(string AppointmentID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", AppointmentID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAppointments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<Appointment> list = new List<Appointment>();
            Appointment app = null;

            if (dr.Read())
            {
                app = new Appointment();
                app.AppointmentID = dr["AppointmentID"].ToString();
                app.LeadID = dr["LeadID"].ToString();
                app.DBAName = dr["DBAName"].ToString();
                app.AgentFullName = dr["AgentFullName"].ToString();
                app.StartDateTime = DataLayer.Field2Date(dr["StartDateTime"]);
                app.EndDateTime = DataLayer.Field2Date(dr["EndDateTime"]);
                app.Notes = dr["Notes"].ToString();
                app.Active = DataLayer.Field2Bool(dr["Active"]);
                app.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                app.UserCreated = dr["UserCreated"].ToString();
                app.UserUpdated = dr["UserUpdated"].ToString();
                app.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
            }

            dr.Close();

            return app;
        }

        public void InsertAppointment(Appointment app)
        {
            InsertAppointment(app, TimeZones.PacificStandardTime);
        }

        public void InsertAppointment(Appointment app,  TimeZones usrTimeZone)
        {
            DateTime dt;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAppointment";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", app.LeadID));
            if (!app.StartDateTime.Year.Equals(0001))
            {
                if (DateTime.TryParse(app.StartDateTime.ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        cmd.Parameters.AddWithValue("@StartDateTime", dt.ConvertUserTimeToPST(usrTimeZone));
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@StartDateTime", dt);
                    }

                }
            }
            else
                cmd.Parameters.AddWithValue("@StartDateTime", DBNull.Value);

            if (!app.EndDateTime.Year.Equals(0001))
            {
                if (DateTime.TryParse(app.EndDateTime.ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        cmd.Parameters.AddWithValue("@EndDateTime", dt.ConvertUserTimeToPST(usrTimeZone));
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EndDateTime", dt);
                    }

                }
            }
            else
                cmd.Parameters.AddWithValue("@EndDateTime", DBNull.Value);

            cmd.Parameters.Add(new SqlParameter("@Notes", app.Notes));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", app.UserCreated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                app.AppointmentID = cmd.Parameters["@UID"].Value.ToString();
            else
                app.AppointmentID = "-1";
        }

        public int UpdateAppointment(Appointment app)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAppointment";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", app.AppointmentID));
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", app.LeadID));
            cmd.Parameters.Add(new SqlParameter("@StartDateTime", app.StartDateTime));
            cmd.Parameters.Add(new SqlParameter("@EndDateTime", app.EndDateTime));
            cmd.Parameters.Add(new SqlParameter("@Notes", app.Notes));
            cmd.Parameters.Add(new SqlParameter("@Active", app.Active));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", app.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public int DeleteAppointment(string AppointmentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteAppointment";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", AppointmentID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

    }
}
