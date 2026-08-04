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
    public enum eApiResourceFormat : int
    {
        CSV = 1,
        XML = 2,
        JSON = 3
    }

    public class ApiResourceFacade
    {
        private BusinessObjects.Api.ApiResource  _objApiResource = null;

        private Hashtable _prms = null;

        private DataTable _Data = null;

        string _Output;

        private eApiResourceFormat _ApiFormat;

        string _MimeType;
        public string MimeType
        {
            get { return _MimeType; }
        }

        private eApiResourceFormat SetApiFormat(string api_format)
        {
            switch (api_format.ToLower())
            {
                case "xml":
                    this._ApiFormat = eApiResourceFormat.XML;
                    this._MimeType = "text/plain";

                    break;

                case "json":
                    this._ApiFormat = eApiResourceFormat.JSON;
                    this._MimeType = "text/plain";

                    break;

                default:
                    // default to CSV
                    this._ApiFormat = eApiResourceFormat.CSV;
                    this._MimeType = "text/plain";

                    break;
            }

            return this._ApiFormat;
        }

        public ApiResourceFacade()
        {

        }

        public string OutputApiResource()
        {
            // out put the resource, even if there is an error.

            Dictionary<string, string> diMap = new Dictionary<string, string>();

            if (this._Data == null)
            {
                if (this._objApiResource != null)
                {
                    this._Output = this._objApiResource.ApiErrors.ToString();
                }
                else
                {
                    this._Output = "Cannot output resource";
                }

            }
            else
            {

                foreach (BusinessObjects.Api.ApiField rc in this._objApiResource.ApiFields)
                {
                    diMap.Add(rc.InternalName, rc.ExternalName);
                }

                switch (this._ApiFormat)
                {
                    case eApiResourceFormat.JSON:
                        this.ToFormatJSON(this._Data);
                        break;

                    case eApiResourceFormat.XML:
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


        private bool ValidateAndBuildParams(PaymentXP.BusinessObjects.Api.ApiResource r, Hashtable ht)
        {
            bool perform = true;

            // hash table that will eventually get fed into stored procedure.
            Hashtable good_hash = new Hashtable();

            List<string> ignore_list = new List<string>() { "ResourceName", "MerchantID", "MerchantKey" };

            // list of required keys that are missing.
            List<string> required_but_missing_list = new List<string>();

            // list of params received that report did not recognize.
            List<string> not_recognized_list = new List<string>();

            foreach (BusinessObjects.Api.ApiParam rp in r.ApiParameters)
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
                r.ApiErrors = new BusinessObjects.Api.ApiErrors();
                r.ApiErrors.Status = (int)eReportErrorList.RequiredParamsMissing;
                r.ApiErrors.ErrorMessage = Convert.ToString(eReportErrorList.RequiredParamsMissing);
                r.ApiErrors.DevErrorList = required_but_missing_list;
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
                case ParameterTypes.INT:
                    ret = (CommonUtility.Util.GetNumbersFromString(val) == val.Trim()) ? true : false;
                    break;
                
                case ParameterTypes.DATETIME:

                    DateTime dt = new DateTime();
                    DateTime.TryParse(val, out dt);

                    ret = (CommonUtility.Util.if_d(dt) == DateTime.MinValue) ? false : true;
                    break;
                
                case ParameterTypes.MONEY:
                    ret = (CommonUtility.Util.if_dec(val, decimal.MinValue) == decimal.MinValue) ? false : true;
                    break;
                
                default:

                    // not sure how to validate against this. return default for now. 
                    ret = true;
                    break;
            }

            return ret;
        }

        private PaymentXP.BusinessObjects.Api.ApiResource GetResource(string resource_name)
        {
            PaymentXP.BusinessObjects.Api.ApiResource objR = null;

            string resource_name_clean = CommonUtility.Util.if_s(resource_name).ToLower().Trim();

            if (resource_name_clean != "")
            {

                IList<PaymentXP.BusinessObjects.Api.ApiResource> li = this.GetResourceList();

                if (li != null)
                {
                    foreach (PaymentXP.BusinessObjects.Api.ApiResource r in li)
                    {
                        if (r.ResourceUrl.ToLower() == resource_name_clean)
                        {
                            objR = r;
                            break;
                        }
                    }
                }
            }

            return objR;

        }

        public IList<PaymentXP.BusinessObjects.Api.ApiResource> GetResourceList()
        {
            string cache_key = "Cache_ResourceAPI";
            IList<PaymentXP.BusinessObjects.Api.ApiResource> li = null;

            if (HttpContext.Current != null && HttpContext.Current.Cache != null)
            {
                // use caching

                if (HttpContext.Current.Cache[cache_key] == null)
                {
                    // cache not found, so we pull our object.
                    li = DataObjects.Api.DataApi.GetResourceList();

                    // and add it to the cache.
                    HttpContext.Current.Cache.Add(cache_key, li, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(8, 0, 0), CacheItemPriority.High, null);
                }
                else
                {
                    li = (IList<PaymentXP.BusinessObjects.Api.ApiResource>)HttpContext.Current.Cache[cache_key];
                }

            }
            else
            {
                // never using cache.
                li =  DataObjects.Api.DataApi.GetResourceList();
            }


            return li;
        }


        private MerchantApp ValidateMerchant(Hashtable ht)
        {
            int merchant_id = Convert.ToInt32(CommonUtility.Util.if_ht(ht, "MerchantID", 0));
            string merchant_key = Convert.ToString(CommonUtility.Util.if_ht(ht, "MerchantKey", ""));

            // merchant key must be a valid guid.
            merchant_key = (CommonUtility.Util.IsValidGuid(merchant_key)) ? merchant_key : null;

            MerchantApp objMA = null;

            try
            {
                objMA = DataMerchantApp.GetInstance().GetMerchantApp(merchant_id, merchant_key);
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

            if (this._objApiResource != null
                    && this._objApiResource.ApiFields != null
                    && this._objApiResource.ApiFields.Count > 0)
            {
                IList<BusinessObjects.Api.ApiField> iRC = this._objApiResource.ApiFields;

                foreach (BusinessObjects.Api.ApiField rc in iRC)
                {
                    if (_objApiResource.IsPublic && !diMap.ContainsKey(rc.InternalName))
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
