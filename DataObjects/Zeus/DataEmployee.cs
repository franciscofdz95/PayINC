using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects.Zeus;
using PaymentXP.DataObjects.Collection;

namespace PaymentXP.DataObjects.Zeus
{
    public class DataEmployee : IEmployee
    {
        private string _Name = "";
        private string _Dept = "";
        private string _OfficePhone = "9497881010";
        private string _CellPhone = "";
        private string _Extension = "";
        private string _Email = "";
        private string _UserName = "";
        private string _UserUID = "";
        private DateTime _DateHired = DateTime.MinValue;
        private DateTime _DateTerminated = DateTime.MinValue;

        private static CacheDictionary<string, IEmployee> _EmployeeDirectory = null;

        internal DataEmployee()
        {
        }

        internal DataEmployee(string userName)
        {
            //load the employee
            SqlCommand cmd = new SqlCommand("sp_SelectCallDirectory");
            
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserName", userName);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    this._Name = rdr["Name"].ToString();
                    this._Dept = rdr["DeptName"].ToString();
                    this._Extension = rdr["Ext"].ToString();
                    this._Email = rdr["Email"].ToString();
                    this._UserName = rdr["Username"].ToString();
                    this._UserUID = rdr["UID"].ToString();
                    this._CellPhone = rdr["CellPhone"].ToString();

                    DateTime.TryParse(rdr["DateHired"].ToString(), out this._DateHired);
                    DateTime.TryParse(rdr["DateTerminated"].ToString(), out this._DateTerminated);
                }

                rdr.Close();
            }
        }

        public string Name
        {
            get
            {
                return this._Name;
            }
        }

        public string Department
        {
            get
            {
                return this._Dept;
            }
        }

        public string OfficePhone
        {
            get
            {
                if (this._OfficePhone.Trim().Length == 10)
                    return string.Format("{0}.{1}.{2}", this._OfficePhone.Trim().Substring(0, 3), this._OfficePhone.Trim().Substring(3, 3), this._OfficePhone.Trim().Substring(6, 4));

                return this._OfficePhone;
            }
        }

        public string CellPhone
        {
            get
            {
                if (this._CellPhone.Trim().Length == 10)
                    return string.Format("{0}.{1}.{2}", this._CellPhone.Trim().Substring(0, 3), this._CellPhone.Trim().Substring(3, 3), this._CellPhone.Trim().Substring(6, 4));

                return this._CellPhone;
            }
        }

        public string Extension
        {
            get
            {
                return this._Extension;
            }
        }

        public string Email
        {
            get
            {
                return this._Email;
            }
        }

        public string UserName
        {
            get
            {
                return this._UserName;
            }
        }

        public string UserUID
        {
            get
            {
                return this._UserUID;
            }
        }

        public DateTime DateHired
        {
            get
            {
                return this._DateHired;
            }
        }

        public DateTime DateTerminated
        {
            get
            {
                return this._DateTerminated;
            }
        }

        public static IDictionary<string, IEmployee> EmployeeDirectory
        {
            get
            {
                if (DataEmployee._EmployeeDirectory == null)
                {
                    //each IEmployee object in the cache dictionary will expire in 1 day from the time the object is loaded into the dictionary
                    DataEmployee._EmployeeDirectory = new CacheDictionary<string, IEmployee>(86400, userName => new DataEmployee(userName));

                    //let's load all employees from the CallDirectory table in PrimusPayments
                    SqlCommand cmd = new SqlCommand("sp_GetCallDirectory");
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                    {
                        while (rdr.Read())
                        {
                            DataEmployee employee = new DataEmployee()
                            {
                                _Name = rdr["Name"].ToString(),
                                _Dept = rdr["DeptName"].ToString(),
                                _Extension = rdr["Ext"].ToString(),
                                _Email = rdr["Email"].ToString(),
                                _UserName = rdr["Username"].ToString(),
                                _UserUID = rdr["UID"].ToString(),
                                _CellPhone = rdr["CellPhone"].ToString()
                            };

                            DateTime date;

                            if (DateTime.TryParse(rdr["DateHired"].ToString(), out date))
                            {
                                employee._DateHired = date;
                            }

                            if (DateTime.TryParse(rdr["DateTerminated"].ToString(), out date))
                            {
                                employee._DateTerminated = date;
                            }

                            DataEmployee._EmployeeDirectory.Add(employee.UserName, employee);
                        }

                        rdr.Close();
                    }
                }

                return DataEmployee._EmployeeDirectory;
            }
        }
    }
}
