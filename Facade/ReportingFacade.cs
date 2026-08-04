using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using PaymentXP.Facade;
using System.Collections;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using System.Web.Caching;
using PaymentXP.DataObjects.Reporting;
using PaymentXP.BusinessObjects.Reporting;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
using System.Configuration;
using System.IO;

namespace PaymentXP.Facade
{
    public enum eReportFormat : int
    {
        CSV = 1,
        XML = 2,
        JSON = 3
    }

    public class ReportingFacade
    {
        private Report _objReport = null;

        private Hashtable _prms = null;

        private DataTable _Data = null;

        private int _default_report_set = 0;

        string _Output;

        private eReportFormat _ReportFormat;

        string _MimeType;
        public string MimeType
        {
            get { return _MimeType; }
        }

        private eReportFormat SetReportFormat(string report_format)
        {
            switch (report_format.ToLower())
            {
                case "xml":
                    this._ReportFormat = eReportFormat.XML;
                    //this._MimeType = "application/xml";

                    this._MimeType = "text/plain";

                    break;

                case "json":
                    this._ReportFormat = eReportFormat.JSON;
                    //this._MimeType = "application/json";

                    this._MimeType = "text/plain";

                    break;

                default:
                    // default to CSV
                    this._ReportFormat = eReportFormat.CSV;
                    //this._MimeType = "text/csv";

                    this._MimeType = "text/plain";

                    break;
            }

            return this._ReportFormat;
        }

        public ReportingFacade()
        {

        }

        public string OutputReport()
        {
            // out put the report, even if there is an error.

            Dictionary<string, string> diMap = new Dictionary<string, string>();

            if (this._Data == null)
            {
                if (this._objReport != null)
                {
                    this._Output = this._objReport.ReportErrors.ToString();
                }
                else
                {
                    this._Output = "Cannot output report";
                }

            }
            else
            {

                foreach (ReportColumn rc in this._objReport.ReportSets[this._default_report_set].ReportColumns)
                {
                    diMap.Add(rc.InternalName, rc.ExternalName);
                }

                switch (this._ReportFormat)
                {
                    case eReportFormat.JSON:
                        this.ToFormatJSON(this._Data);
                        break;

                    case eReportFormat.XML:
                        this.ToFormatXML(this._Data);
                        break;

                    default:
                        // default to csv
                        this.ToFormatCSV(this._Data);
                        break;
                }


            }

            return this._Output;

        }

        public void ExecuteTransaction(HttpRequest request)
        {

            try
            {

                Hashtable ht = CommonUtility.Util.ConvertHTTPRequestToHashtable(request);
                string clientIp = CommonUtility.WebUtil.GetTrueClientIP(request);

                MerchantApp objMA = this.ValidateMerchant(ht, clientIp);

                /* a word on merchant validation: 
                 * 
                 * if it's a corporate account, then the MID need not be passed in when querying reports. make it optional. if they pass in a mid, then fine, if not, then report
                 * will be pulled for all merchants under that corporate mid
                 * 
                 * if it's not corporate account, then the mid will be INJECTED for each report based on the merchantid and merchantkey
                 * 
                 * */



                if (objMA != null)
                {

                    string report_name = CommonUtility.Util.if_s(ht["ReportName"]).ToString().ToLower();

                    string report_format = Convert.ToString(CommonUtility.Util.if_ht(ht, "reportformat", "csv"));

                    this.SetReportFormat(report_format);

                    // get reports object.
                    this._objReport = this.GetReport(report_name);

                    if (this._objReport != null)
                    {

                        // FORCE THE MID, autopopulate the MID based on the MerchantApp.
                        ht["mid"] = objMA.SettlePlatformMid;

                        // fill report parameter list.
                        // validate input against report requirements
                        if (!this.ValidateAndBuildParams(this._objReport, ht))
                        {
                            throw new ReportException(eReportErrorList.InvalidInvalidParams, this._objReport.ReportErrors.ErrorMessage);
                        }

                        // run report
                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandText = this._objReport.ProcedureName;
                        cmd.CommandType = CommandType.StoredProcedure;
                        DataLayer.AppendParamters(cmd, this._prms);

                        // todo: get this from the database!
                        DataSet ds = DataLayer.GetDataSet(cmd, this.GetConnStrByDatasource(_objReport.DataSource));

                        // prepare for display.
                        if (ds != null && ds.Tables.Count > 0)
                        {
                            this._default_report_set = this._objReport.ReportSets[0].SequenceID;
                            this._Data = ds.Tables[this._default_report_set];
                            //this.OutputReport();
                        }

                    }
                    else
                    {
                        // error, could not find report!!
                        throw new ReportException(eReportErrorList.InvalidLogin, "could not find report!");
                    }
                }
                else
                {
                    throw new ReportException(eReportErrorList.InvalidLogin, "invalid login");
                }
            }
            catch (ReportException ex)
            {
                if (this._objReport == null)
                {
                    this._objReport = new Report();
                    this._objReport.ReportErrors = new ReportError();
                }
                else if (this._objReport.ReportErrors == null)
                {
                    this._objReport.ReportErrors = new ReportError();
                }

                this._objReport.ReportErrors.Status = (int)ex.eMyReportError;
                this._objReport.ReportErrors.ErrorMessage = ex.myErrorString;

                // an error happened, so we default to text/html
                //this._MimeType = "text/html";
                this._MimeType = "text/plain";

            }
            catch (Exception ex)
            {
                // for debugging. remove when confident.
                string myerror = ex.Message;

                if (this._objReport == null)
                {
                    this._objReport = new Report();
                    this._objReport.ReportErrors = new ReportError();
                }
                else if (this._objReport.ReportErrors == null)
                {
                    this._objReport.ReportErrors = new ReportError();
                }

                this._objReport.ReportErrors.Status = (int)eReportErrorList.UnknownError;
                this._objReport.ReportErrors.ErrorMessage = "Unknown Error";

                // an error happened, so we default to text/html
                //this._MimeType = "text/html";
                this._MimeType = "text/plain";
            }

        }

        private string GetConnStrByDatasource(string datasource)
        {
            datasource = datasource.Trim().ToLower();

            string conn_str = null;

            switch (datasource)
            {
                case "rawdata":
                    conn_str = DataLayer.ConnectStringRawDataDBBuild();
                    break;

                case "primuspayments":
                    conn_str = DataLayer.ConnectStringBuild();
                    break;

                case "transdb":
                    conn_str = DataLayer.ConnectStringTransDB();
                    break;

                default:
                    throw new Exception("Could not find datasource: " + datasource);

            }

            return conn_str;
        }

        private bool ValidateAndBuildParams(PaymentXP.BusinessObjects.Reporting.Report r, Hashtable ht)
        {
            bool perform = true;

            // hash table that will eventually get fed into stored procedure.
            Hashtable good_hash = new Hashtable();

            List<string> ignore_list = new List<string>() { "ReportFormat", "ReportName", "MerchantID", "MerchantKey" };

            // list of required keys that are missing.
            List<string> required_but_missing_list = new List<string>();

            // list of params received that report did not recognize.
            List<string> not_recognized_list = new List<string>();

            foreach (ReportParameter rp in r.ReportParameters)
            {
                if (!ignore_list.Contains(rp.ExternalName))
                {
                    string mykey = "@" + rp.InternalName;
                    good_hash.Add(mykey, null);

                    if (ht.ContainsKey(rp.ExternalName.ToLower()) && !string.IsNullOrEmpty(ht[rp.ExternalName.ToLower()].ToString()))
                    {

                        if (this.ValidateParams(rp.ParameterType, Convert.ToString(ht[rp.ExternalName])))
                        {
                            good_hash[mykey] = ht[rp.ExternalName];
                        }
                        else
                        {
                            perform = false;
                            throw new ReportException(eReportErrorList.InvalidInvalidParams, "Invalid Param: " + rp.ExternalName);
                        }


                    }
                    else if (rp.IsRequired)
                    {
                        required_but_missing_list.Add(rp.ExternalName);
                    }
                }
            }

            if (perform && required_but_missing_list.Count > 0)
            {
                r.ReportErrors = new ReportError();
                r.ReportErrors.Status = (int)eReportErrorList.RequiredParamsMissing;
                r.ReportErrors.ErrorMessage = Convert.ToString(eReportErrorList.RequiredParamsMissing);
                r.ReportErrors.DevErrorList = required_but_missing_list;
                perform = false;
            }

            if (perform)
            {
                this._prms = good_hash;
            }

            return perform;
        }

        private bool ValidateParams(ParameterTypes pt, string val)
        {
            bool ret = false;

            switch (pt)
            {
                case ParameterTypes.BIGINT:
                     long lngVal;
                    ret = long.TryParse(val, out lngVal);
                    break;

                case ParameterTypes.INT:
                    int intVal;
                    ret = int.TryParse(val, out intVal);
                    break;
                
                case ParameterTypes.DATETIME:
                    DateTime dt;
                    ret = DateTime.TryParse(val, out dt);
                    break;
                
                case ParameterTypes.MONEY:
                    Decimal decVal;
                    ret = Decimal.TryParse(val, out decVal);
                    break;
                
                default:
                    //case ParameterTypes.Undefined:
                    //case ParameterTypes.CHAR:
                    //case ParameterTypes.NVARCHAR:
                    //case ParameterTypes.VARCHAR:

                    // not sure how to validate against this. return default for now. 
                    ret = true;
                    break;
            }

            return ret;
        }

        private PaymentXP.BusinessObjects.Reporting.Report GetReport(string report_name)
        {
            PaymentXP.BusinessObjects.Reporting.Report objR = null;

            string report_name_clean = CommonUtility.Util.if_s(report_name).ToLower().Trim();

            if (report_name_clean != "")
            {

                IList<PaymentXP.BusinessObjects.Reporting.Report> li = this.GetReportList();

                if (li != null)
                {
                    foreach (PaymentXP.BusinessObjects.Reporting.Report r in li)
                    {
                        if (r.Key.ToLower() == report_name_clean)
                        {
                            objR = r;
                            break;
                        }
                    }
                }
            }

            return objR;

        }

        public IList<PaymentXP.BusinessObjects.Reporting.Report> GetReportList()
        {
            string cache_key = "Cache_ReportingAPI";
            IList<PaymentXP.BusinessObjects.Reporting.Report> li = null;

            if (HttpContext.Current != null && HttpContext.Current.Cache != null)
            {
                // use caching

                if (HttpContext.Current.Cache[cache_key] == null)
                {
                    // cache not found, so we pull our object.
                    li = DataReport.GetReporList();

                    // and add it to the cache.
                    HttpContext.Current.Cache.Add(cache_key, li, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(8, 0, 0), CacheItemPriority.High, null);
                }
                else
                {
                    li = (IList<PaymentXP.BusinessObjects.Reporting.Report>)HttpContext.Current.Cache[cache_key];
                }

            }
            else
            {
                // never using cache.
                li = DataReport.GetReporList();
            }


            return li;
        }


        private MerchantApp ValidateMerchant(Hashtable ht, string ip)
        {
            int merchant_id = Convert.ToInt32(CommonUtility.Util.if_ht(ht, "MerchantID", 0));
            string merchant_key = Convert.ToString(CommonUtility.Util.if_ht(ht, "MerchantKey", ""));

            // merchant key must be a valid guid.
            merchant_key = (CommonUtility.Util.IsValidGuid(merchant_key)) ? merchant_key : null;

            MerchantApp objMA = null;

            try
            {
                objMA = DataMerchantApp.GetInstance().GetMerchantApp(merchant_id, merchant_key);

                bool authenticated = objMA != null;

                //write to auth log
                DataMerchantApp.GetInstance().LogMerchantAuth(merchant_id.ToString(), merchant_key, ip, "ReportingAPI", authenticated);
            }
            catch
            {
                throw new ReportException(eReportErrorList.InvalidLogin, "Invalid MerchantID or MerchantKey");
            }


            return (objMA != null && objMA.ID == merchant_id.ToString()) ? objMA : null;
        }


        private Dictionary<string, string> GetHeadingOutputMapping()
        {
            Dictionary<string, string> diMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (this._objReport != null
                    && this._objReport.ReportSets != null
                    && this._objReport.ReportSets.Count > 0
                    && this._objReport.ReportSets[0].ReportColumns != null)
            {
                IList<ReportColumn> iRC = this._objReport.ReportSets[0].ReportColumns;

                foreach (ReportColumn rc in iRC)
                {
                    if (rc.IsPublic && !diMap.ContainsKey(rc.InternalName))
                    {
                        diMap.Add(rc.InternalName, rc.ExternalName);
                    }
                }
            }
            return diMap;
        }

        protected void ToFormatCSV(DataTable dt)
        {

            Dictionary<string, string> diMap = this.GetHeadingOutputMapping();

            int my_col_count = diMap.Count;
            int full_col_count = dt.Columns.Count;

            bool hasMapping = (diMap != null && diMap.Count > 0) ? true : false;

            StringBuilder sb = new StringBuilder();

            if (dt != null)
            {
                int mycolindex = 0;

                // build header column
                for (int i = 0; i < full_col_count; i++)
                {
                    string column_name = dt.Columns[i].ColumnName;

                    if (diMap.ContainsKey(column_name))
                    {

                        sb.Append((hasMapping && diMap.ContainsKey(column_name)) ? diMap[column_name].Trim() : column_name.Trim());

                        if (mycolindex != my_col_count - 1)
                        {
                            sb.Append(",");
                        }
                        else
                        {
                            sb.Append("\n");
                        }

                        ++mycolindex;
                    }
                }

                // build data
                foreach (DataRow dr in dt.Rows)
                {
                    mycolindex = 0;

                    for (int i = 0; i < full_col_count; i++)
                    {

                        string column_name = dt.Columns[i].ColumnName;
                        if (diMap.ContainsKey(column_name))
                        {
                            DataRow myrow = dr;

                            // enclose everything in quotes, and escape inner quotes.
                            sb.Append('"'.ToString() + myrow[i].ToString().Replace("\"", @"\" + "\"") + '"'.ToString());

                            if (mycolindex != my_col_count - 1)
                            {
                                sb.Append(",");
                            }
                            else
                            {
                                sb.Append("\n");
                            }

                            ++mycolindex;
                        }

                    }

                }
            }

            this._Output = sb.ToString();
        }

        protected void ToFormatXML(DataTable dt)
        {
            Dictionary<string, string> diMap = this.GetHeadingOutputMapping();

            int full_col_count = dt.Columns.Count;

            //StringBuilder sb = new StringBuilder();

            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = Encoding.UTF8;


            if (dt != null)
            {

                bool hasMapping = (diMap != null && diMap.Count > 0) ? true : false;



                MemoryStream strm = new MemoryStream();


                using (XmlWriter writer = XmlWriter.Create(strm, settings))
                {
                    

                    writer.WriteStartDocument();
                    writer.WriteStartElement("Rows"); // should we custom name this to the report? ie: ReportTransactionDetails, ReportBatchSummary, etc...

                    foreach (DataRow dr in dt.Rows)
                    {
                        DataRow myrow = dr;

                        writer.WriteStartElement("Row");


                        for (int j = 0; j < full_col_count; j++)
                        {
                            string column_name = dt.Columns[j].ColumnName.Trim();

                            if (diMap.ContainsKey(column_name))
                            {

                                writer.WriteElementString(diMap[column_name].Trim().Replace(" ", ""), Convert.ToString(myrow[column_name]));
                            }
                        }
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.WriteEndDocument();

                    writer.Flush();
                    writer.Close();
                }

                this._Output = Encoding.UTF8.GetString(strm.ToArray());

                
            }



            //this._Output = sb.ToString();
        }

        protected void ToFormatJSON(DataTable dt)
        {
            Dictionary<string, string> diMap = this.GetHeadingOutputMapping();

            int my_col_count = diMap.Count;
            int full_col_count = dt.Columns.Count;
            int full_row_count = dt.Rows.Count;
            int i_row = 0;

            StringBuilder sb = new StringBuilder();

            if (dt != null)
            {
                bool hasMapping = (diMap != null && diMap.Count > 0) ? true : false;

                sb.Append(@"{");
                sb.Append(@"""rows"": [");

                foreach (DataRow dr in dt.Rows)
                {

                    DataRow myrow = dr;

                    int i = 0;
                    sb.Append(@"{");
                    for (int j = 0; j < full_col_count; j++)
                    {
                        string column_name = dt.Columns[j].ColumnName;

                        if (diMap.ContainsKey(column_name))
                        {
                            //sb.Append(string.Format(@"""{0}"": ""{1}""", diMap[column_name], myrow[column_name].ToString()));

                            sb.Append(string.Format("\"{0}\": \"{1}\"", diMap[column_name].Trim(), myrow[column_name].ToString().Trim()));

                            if (i != my_col_count - 1)
                            {
                                sb.Append(@", ");
                            }

                            i++;
                        }
                    }

                    sb.Append(@"}");

                    if (i_row != full_row_count - 1)
                    {
                        sb.Append(@",");
                    }

                    ++i_row;
                }

                sb.Append(@"]");
                sb.Append(@"}");
            }

            this._Output = sb.ToString();
        }

    }
}
