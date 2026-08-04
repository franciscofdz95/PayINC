using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects.Reporting;

namespace PaymentXP.DataObjects.Reporting
{
    public class DataReport
    {
        private static DataReport m_Instance;

        private DataReport()
        {
            //hide me
        }

        public static DataReport GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataReport();

            return m_Instance;
        }

        public static List<ReportParameter> GetBaseParameters()
        {
            List<ReportParameter> baseParameters = new List<ReportParameter>();

            baseParameters.Add(new ReportParameter()
            {
                InternalName = "MerchantID",
                ExternalName = "MerchantID",
                IsPublic = true,
                IsRequired = true,
                IsListParameter = false,
                ShortDescription = "The username ID assigned by Paysafe Payment Solutions.",
                ParameterType = ParameterTypes.VARCHAR
            });

            baseParameters.Add(new ReportParameter()
            {
                InternalName = "MerchantKey",
                ExternalName = "MerchantKey",
                IsPublic = true,
                IsRequired = true,
                IsListParameter = false,
                ShortDescription = "The Merchant Key assigned by Paysafe Payment Solutions.",
                ParameterType = ParameterTypes.VARCHAR
            });

            baseParameters.Add(new ReportParameter()
            {
                InternalName = "ReportName",
                ExternalName = "ReportName",
                IsPublic = true,
                IsRequired = true,
                IsListParameter = false,
                ShortDescription = "The Name of the Report.",
                ParameterType = ParameterTypes.VARCHAR
            });

            baseParameters.Add(new ReportParameter()
            {
                InternalName = "ReportFormat",
                ExternalName = "ReportFormat",
                IsPublic = true,
                IsRequired = true,
                IsListParameter = true,
                ShortDescription = "The output format of the report.",
                ParameterType = ParameterTypes.VARCHAR
            });

            return baseParameters;
        }

        public static List<BusinessObjects.Reporting.Report> GetReporList()
        {
            List<BusinessObjects.Reporting.Report> reportList = new List<BusinessObjects.Reporting.Report>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetReportAPI";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringRawDataDBBuild());

                /* Set up all Reports as a baseline for datapopulation */
                while (reader.Read())
                {
                    reportList.Add(new BusinessObjects.Reporting.Report()
                    {
                        ReportID = (int)reader["ReportID"],
                        ReportName = (string)reader["ReportName"],
                        Key = (string)reader["Key"],
                        ProcedureName = (string)reader["ProcedureName"],
                        DataSource = (string)reader["DataSource"],
                        ShortDescription = (string)reader["ShortDescription"],
                        FullDescription = (string)reader["FullDescription"],
                        HelpLink = (string)reader["HelpLink"],
                        IsPublic = (bool)reader["IsPublic"],
                        DateCreated = (DateTime)reader["DateCreated"]
                    });
                }

                /* Parameters */
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        foreach (BusinessObjects.Reporting.Report report in reportList)
                        {
                            if (report.ReportID == (int)reader["ReportID"])
                            {
                                if (report.ReportParameters == null)
                                {
                                    report.ReportParameters = DataReport.GetBaseParameters(); //we instantiate only with the base parameters as a base
                                }

                                report.ReportParameters.Add(new BusinessObjects.Reporting.ReportParameter()
                                                            {
                                                                InternalName = (string)reader["InternalName"],
                                                                ExternalName = (string)reader["ExternalName"],
                                                                IsRequired = (bool)reader["IsRequired"],
                                                                IsListParameter = (bool)reader["IsListParameter"],
                                                                IsPublic = (bool)reader["IsPublic"],
                                                                ParameterType = (ParameterTypes)Enum.Parse(typeof(ParameterTypes), reader["Key"].ToString()),
                                                                ShortDescription = (reader["ShortDescription"] != DBNull.Value) ? (string)reader["ShortDescription"] : string.Empty
                                                            });
                            }
                            continue;
                        }
                    }
                }

                /* ReportSets */
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        foreach (BusinessObjects.Reporting.Report report in reportList)
                        {
                            if (report.ReportID == (int)reader["ReportID"]) //we're on the right report
                            {
                                if (report.ReportSets == null) //instantiate if null
                                {
                                    report.ReportSets = new List<PaymentXP.BusinessObjects.Reporting.ReportSet>();

                                    report.ReportSets.Add(new ReportSet()
                                                          {
                                                              ReportSetID = (int)reader["ReportSetID"],
                                                              Name = (string)reader["Name"],
                                                              SequenceID = (int)reader["SequenceID"]
                                                          });
                                }
                                else
                                {
                                    report.ReportSets.Add(new ReportSet()
                                    {
                                        ReportSetID = (int)reader["ReportSetID"],
                                        Name = (string)reader["Name"],
                                        SequenceID = (int)reader["SequenceID"]
                                    });
                                }
                            }
                        }
                    }
                }

                /* ReportColumns in each ReportSet */
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        foreach (BusinessObjects.Reporting.Report report in reportList)
                        {
                            if (report.ReportID == (int)reader["ReportID"]) //we're on the right report
                            {
                                foreach (BusinessObjects.Reporting.ReportSet reportSet in report.ReportSets)
                                {
                                    if (reportSet.ReportSetID == (int)reader["ReportSetID"]) //we're on the right report set
                                    {
                                        if (reportSet.ReportColumns == null) { reportSet.ReportColumns = new List<BusinessObjects.Reporting.ReportColumn>(); } //instantiate if null

                                        reportSet.ReportColumns.Add(new ReportColumn()
                                        {
                                            InternalName = (string)reader["InternalName"],
                                            ExternalName = (string)reader["ExternalName"],
                                            ShortDescription = (reader["ShortDescription"] != DBNull.Value) ? (string)reader["ShortDescription"] : string.Empty,
                                            IsPublic = (bool)reader["IsPublic"]
                                        });
                                    }
                                }
                            }
                        }
                    }
                }

                /* Report Settings */
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        foreach (BusinessObjects.Reporting.Report report in reportList)
                        {
                            if (report.ReportID == (int)reader["ReportID"]) //we're on the right report
                            {
                                if (report.ReportSettings == null) { report.ReportSettings = new List<BusinessObjects.Reporting.ReportSetting>(); }

                                report.ReportSettings.Add(new PaymentXP.BusinessObjects.Reporting.ReportSetting()
                                {
                                    Key = (string)reader["Key"],
                                    Name = (string)reader["Name"],
                                    Description = (string)reader["Description"],
                                    Value = (string)reader["Value"]
                                });
                            }
                        }
                    }
                }
            }

            return (reportList.Count > 0) ? reportList : null;
        }
    }
}
