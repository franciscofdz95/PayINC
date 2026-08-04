using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Reponse;
using System.Net;
using System.IO;
using System.Collections;
using System.Reflection;
using System.Configuration;

namespace PaymentXP.DataObjects
{
    public class DataNetConnect
    {
        //public enum CompletionCode
        //{
        //    Request_Processed_Successfully = "0000",
        //    Invalid_Request_Format = "1000",
        //    Invalid_Length = "1001",
        //    Invalid_Length = "1002",
        //    No_XML_Request = "1003",
        //    Invalid_Request_Parameter = "1004",
        //    Authorization_Failure = "2000",
        //    System_Error = "4000",
        //}


        private static DataNetConnect m_Instance;

        public static DataNetConnect GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataNetConnect();

            return m_Instance;
        }

        public DataNetConnect()
        {
        }

        public string InsertPremierProfile(ZeusPremierProfile objPP)
        {
            SqlCommand cmd = new SqlCommand();

            cmd = DataLayer.ObjectToCmd(objPP);

            cmd.CommandText = "sp_Insert_EXP_PremierProfile";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()); 
            //return "";
        }

        public ZeusPremierProfile GetPremierProfile(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand("sp_Select_EXP_PremierProfile");
            Cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(Cmd, prms);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.Read())
                    return (ZeusPremierProfile)DataLayer.ReaderToObject(Reader, typeof(ZeusPremierProfile));
            }

            return null;
        }

        public int UpdatePremierProfile(ZeusPremierProfile objPP)
        {
            SqlCommand Cmd = new SqlCommand();

            if (objPP.PremierProfileID > 0)
            {
                Cmd.Parameters.AddWithValue("@PremierProfileID", objPP.PremierProfileID);
                Cmd.Parameters.AddWithValue("@UserModified", objPP.UserModified);
                Cmd.Parameters.AddWithValue("@MerchantID", objPP.MerchantID);
                Cmd.Parameters.AddWithValue("@IsCurrent", objPP.IsCurrent);
                if (CommonUtility.Util.if_i(objPP.DocID, 0) > 0)
                    Cmd.Parameters.AddWithValue("@DocID", objPP.DocID);

                Cmd.CommandText = "sp_Update_EXP_PremierProfile";
                Cmd.CommandType = CommandType.StoredProcedure;

                return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
            }

            return 0;
        }

        public string ConvertToBase64String(string input)
        {
            //Encoding is in the System.Text Namespace
            byte[] info = Encoding.ASCII.GetBytes(input);

            //Convert the binary input into base 64 UUEncode output.
            //Each 3 byte sequence in the source data becomes a 4 byte
            //sequence in the character array.
            long dataLength = (long)((4.0d / 3.0d) * info.Length);

            //if length is not divisible by 4, go up to the next multiple of 4.
            if (dataLength % 4 != 0)
                dataLength += 4 - dataLength % 4;

            //Allocate the output buffer
            char[] base64CharArray = new char[dataLength];

            //converting.... (Convert is in the system namespace)
            Convert.ToBase64CharArray(info, 0, info.Length, base64CharArray, 0);

            //display the converted data
            return new string(base64CharArray);

        }

        //ECALS Get Experian server name

        public string GetExperianServerName()
        {
            StringBuilder objStringBuilder = new StringBuilder();

            string server = ConfigurationManager.AppSettings["ExperianUrl"].Replace("|", "&");
            HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(server);
            HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();

            // Create a buffer to store response stream.
            byte[] responseBuffer = new byte[1000];

            // build the response stream
            Stream objStream = objResponse.GetResponseStream();

            string tempString = null;
            int bytesRead = 0;

            do
            {
                // fill the buffer with data
                bytesRead = objStream.Read(responseBuffer, 0, responseBuffer.Length);

                // make sure we read some data
                if (bytesRead != 0)
                {
                    // translate from bytes to ASCII text
                    tempString = Encoding.ASCII.GetString(responseBuffer, 0, bytesRead);
                    objStringBuilder.Append(tempString);
                }

            }
            while (bytesRead > 0); // any more data to read?

            return tempString;

        }

        //Transaction Flow Summary
        //The Net Connect client session can be summarized as follows.
        //1. Net Connect client connects to Experian’s ECALS URL.
        //2. Net Connect client receives ECALS response. This is the Net Connect URL.
        //3. Net Connect client validates that the URL ends with “.experian.com”. If the URL is valid, the
        //      processing continues; otherwise, processing ends.
        //4. Net Connect client connects to Experian using URL returned from ECALS.
        //      Note: No consumer data should be sent until after Step 5 is completed.
        //5. Net Connect client validates Experian’s digital certificates per Experian’s requirements. If the
        //      certificates are valid, the processing continues; otherwise, processing ends.
        //6. Net Connect client sends HTTPS POST transaction containing consumer data.
        //7. Net Connect client receives Experian response.
        public string GetExperianCertificationTest()
        {
            StringBuilder objStringBuilder = new StringBuilder();

            string server = ConfigurationManager.AppSettings["ExperianCertificate1"].Replace("|","&");

            HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(server);
            HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();

            // Create a buffer to store response stream.
            byte[] responseBuffer = new byte[1000];

            // build the response stream
            Stream objStream = objResponse.GetResponseStream();

            string tempString = null;
            int bytesRead = 0;

            do
            {
                // fill the buffer with data
                bytesRead = objStream.Read(responseBuffer, 0, responseBuffer.Length);

                // make sure we read some data
                if (bytesRead != 0)
                {
                    // translate from bytes to ASCII text
                    tempString = Encoding.ASCII.GetString(responseBuffer, 0, bytesRead);
                    objStringBuilder.Append(tempString);
                }

            }
            while (bytesRead > 0); // any more data to read?

            if (objResponse.StatusCode.ToString() == "OK" && tempString == ConfigurationManager.AppSettings["ResponseUrl1"])
            {
                objStringBuilder = new StringBuilder();

                server = ConfigurationManager.AppSettings["ExperianCertificate2"].Replace("|", "&");

                objRequest = (HttpWebRequest)WebRequest.Create(server);
                objResponse = (HttpWebResponse)objRequest.GetResponse();

                // Create a buffer to store response stream.
                responseBuffer = new byte[1000];

                // build the response stream
                objStream = objResponse.GetResponseStream();

                tempString = null;
                bytesRead = 0;

                do
                {
                    // fill the buffer with data
                    bytesRead = objStream.Read(responseBuffer, 0, responseBuffer.Length);

                    // make sure we read some data
                    if (bytesRead != 0)
                    {
                        // translate from bytes to ASCII text
                        tempString = Encoding.ASCII.GetString(responseBuffer, 0, bytesRead);
                        objStringBuilder.Append(tempString);
                    }

                }
                while (bytesRead > 0); // any more data to read?

                if (objResponse.StatusCode.ToString() == "OK" && tempString == ConfigurationManager.AppSettings["ResponseUrl2"])
                {
                    objStringBuilder = new StringBuilder();

                    server = ConfigurationManager.AppSettings["ExperianCertificate3"].Replace("|", "&");

                    objRequest = (HttpWebRequest)WebRequest.Create(server);
                    objResponse = (HttpWebResponse)objRequest.GetResponse();

                    // Create a buffer to store response stream.
                    responseBuffer = new byte[1000];

                    // build the response stream
                    objStream = objResponse.GetResponseStream();

                    tempString = null;
                    bytesRead = 0;

                    do
                    {
                        // fill the buffer with data
                        bytesRead = objStream.Read(responseBuffer, 0, responseBuffer.Length);

                        // make sure we read some data
                        if (bytesRead != 0)
                        {
                            // translate from bytes to ASCII text
                            tempString = Encoding.ASCII.GetString(responseBuffer, 0, bytesRead);
                            objStringBuilder.Append(tempString);
                        }

                    }
                    while (bytesRead > 0); // any more data to read?

                    if (objResponse.StatusCode.ToString() == "OK" && tempString == ConfigurationManager.AppSettings["ResponseUrl3"])
                    {
                        objStringBuilder = new StringBuilder();

                        server = ConfigurationManager.AppSettings["ExperianCertificate4"].Replace("|", "&");

                        objRequest = (HttpWebRequest)WebRequest.Create(server);
                        objResponse = (HttpWebResponse)objRequest.GetResponse();

                        // Create a buffer to store response stream.
                        responseBuffer = new byte[1000];

                        // build the response stream
                        objStream = objResponse.GetResponseStream();

                        tempString = null;
                        bytesRead = 0;

                        do
                        {
                            // fill the buffer with data
                            bytesRead = objStream.Read(responseBuffer, 0, responseBuffer.Length);

                            // make sure we read some data
                            if (bytesRead != 0)
                            {
                                // translate from bytes to ASCII text
                                tempString = Encoding.ASCII.GetString(responseBuffer, 0, bytesRead);
                                objStringBuilder.Append(tempString);
                            }

                        }
                        while (bytesRead > 0); // any more data to read?

                        if (objResponse.StatusCode.ToString() == "OK" && tempString == ConfigurationManager.AppSettings["ResponseUrl4"])
                        {
                            return string.Empty;
                        }
                        else
                        {
                            return "Certificate is expired.";
                        }
                    }
                     else
                        {
                            return "Certification is invalid.";
                        }
                }
                 else
                        {
                            return "Url Authentication failed.";
                        }

            }
            else
            {
                return "Url Authentication failed.";
            }

        }
        
        public static Hashtable ObjectToParams(object ConversionObject)
        {
            Hashtable Cmd = new Hashtable();
            PropertyInfo[] Properties = ConversionObject.GetType().GetProperties();

            foreach (PropertyInfo Property in Properties)
            {
                string propname = Property.Name;

                if (CheckBasicPropertyTypes(Property.PropertyType) || CheckPropertyTypes(Property.PropertyType))
                {
                    Hashtable prms = new Hashtable();
                    prms = ObjectToParams(Property);

                    foreach (string key in prms.Keys)
                    {
                        if (!Cmd.ContainsKey(key))
                            Cmd.Add(key, prms[key]);
                    }
                }

                if (Property.GetCustomAttributes(typeof(ParameterIgnore), true).Length == 0)
                {
                    if (Property.GetValue(ConversionObject, null) != null && CheckBasicPropertyTypes(Property.GetValue(ConversionObject, null).GetType()))
                    {
                        PropertyInfo[] Props = Property.GetValue(ConversionObject, null).GetType().GetProperties();

                        string propnam = propname;

                        if (Props != null)
                        {
                            foreach (PropertyInfo Prop in Props)
                            {

                                if (ConversionObject.GetType() == typeof(BIS_ExpandedBusinessNameAndAddressType))
                                    propnam = propname + "EBNA";

                                if (Property.GetValue(ConversionObject, null) != null && Property.GetValue(ConversionObject, null).GetType() == typeof(BIS_AmountType))
                                {
                                    propnam = propname + Prop.Name;
                                }
                                else
                                    propnam = propname;


                                if (!Cmd.ContainsKey(string.Concat("@", propnam)) && Property.GetValue(ConversionObject, null) != null)
                                {
                                    if (Prop.GetValue(Property.GetValue(ConversionObject, null), null) != null && Prop.GetValue(Property.GetValue(ConversionObject, null), null).GetType() == typeof(RequiredCodeType))
                                    {
                                        Cmd.Add(string.Concat("@", propnam), ((RequiredCodeType)Prop.GetValue(Property.GetValue(ConversionObject, null), null)).Value);
                                    }
                                    else if (Property.GetValue(ConversionObject, null).GetType() == typeof(RequiredCodeType))
                                    {
                                        Cmd.Add(string.Concat("@", propnam), ((RequiredCodeType)Property.GetValue(ConversionObject, null)).Value);
                                    }
                                    else
                                    {
                                        Cmd.Add(string.Concat("@", propnam), Prop.GetValue(Property.GetValue(ConversionObject, null), null));
                                    }
                                }

                            }
                        }

                    }
                    else if (Property.GetValue(ConversionObject, null) != null && CheckPropertyTypes(Property.GetValue(ConversionObject, null).GetType()))
                    {

                        PropertyInfo[] Props = Property.GetValue(ConversionObject, null).GetType().GetProperties();

                        string propnam = propname;

                        if (Props != null)
                        {
                            foreach (PropertyInfo Prop in Props)
                            {
                                if (ConversionObject.GetType() == typeof(BIS_ExpandedBusinessNameAndAddressType))
                                    propnam = Prop.Name + "EBNA";
                                else
                                    propnam = Prop.Name;

                                if (!Cmd.ContainsKey(string.Concat("@", propnam)) && Property.GetValue(ConversionObject, null) != null)
                                {
                                    if (Prop.GetValue(Property.GetValue(ConversionObject, null), null) != null && Prop.GetValue(Property.GetValue(ConversionObject, null), null).GetType() == typeof(RequiredCodeType))
                                    {
                                        Cmd.Add(string.Concat("@", propnam), ((RequiredCodeType)Prop.GetValue(Property.GetValue(ConversionObject, null), null)).Value);
                                    }
                                    else if (Property.GetValue(ConversionObject, null).GetType() == typeof(RequiredCodeType))
                                    {
                                        Cmd.Add(string.Concat("@", propnam), ((RequiredCodeType)Property.GetValue(ConversionObject, null)).Value);
                                    }
                                    else
                                    {
                                        Cmd.Add(string.Concat("@", propnam), Prop.GetValue(Property.GetValue(ConversionObject, null), null));
                                    }
                                }
                            }
                        }

                    }
                    else
                    {

                        if (ConversionObject.GetType() == typeof(BIS_ExpandedBusinessNameAndAddressType))
                            propname = propname + "EBNA";

                        if (!Cmd.ContainsKey(string.Concat("@", propname)))
                        {
                            if (Property.GetValue(ConversionObject, null) != null && Property.GetValue(ConversionObject, null).GetType() == typeof(RequiredCodeType))
                            {
                                Cmd.Add(string.Concat("@", propname), ((RequiredCodeType)Property.GetValue(ConversionObject, null)).Value);
                            }
                            else
                                Cmd.Add(string.Concat("@", propname), Property.GetValue(ConversionObject, null));
                        }
                    }
                }
            }

            return Cmd;
        }
        
        //ExpandedBusinessNameAndAddress - Add EBNA for all paramters at the enad.
        //BIS_PaymentTotalsType - start with TL and the property name
        //BIS_UCCFilingsSummaryType - Mostrecent6months for all the fields except total and previous6months

        private static bool CheckPropertyTypes(Type type)
        {
            if (type == typeof(BIS_MatchingNameAndAddressType) || type == typeof(BIS_CorporateLinkType) ||
                type == typeof(BIS_LocationNameAndAddressType) || type == typeof(BIS_ForeignCountryType) ||
                type == typeof(BIS_MatchingNameAndAddressType) || type == typeof(BIS_AgentInformationType)
                || type == typeof(BIS_BranchLocationType)
                // || type == typeof(BIS_LegalNameType)                                           
                // ||  type == typeof(BIS_ReliabilityCodeType)  
                )
            {
                return true;
            }

            return false;
        }

        private static bool CheckBasicPropertyTypes(Type type)
        {
            if (type == typeof(RequiredCodeType) ||
                type == typeof(BIS_CustomerDisputeType) ||
                type == typeof(BIS_ReliabilityCodeType) ||
                type == typeof(BIS_LegalNameType) ||
                type == typeof(BIS_AmountType)
                )
                return true;
            else
                return false;

        }

        public string GetPremierProfileXmlResponse(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Select_EXP_PremierProfile";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string xml = string.Empty;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (dr.Read())
                {
                    xml = dr["ResponseXML"].ToString();
                }
            }

            return xml;

        }

        //
        //public string InsertPremierProfile(NetConnectResponse objResponse, string responseXml)
        //{
        //    SqlCommand cmd = new SqlCommand();

        //    cmd = ExperianObjectToCmd(objResponse, responseXml);
        //    cmd.CommandText = "sp_Insert_EXP_PremierProfileComb";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    return (string)DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

        //}

        //private SqlCommand ExperianObjectToCmd(NetConnectResponse objResponse, string responseXml)
        //{
        //    SqlCommand cmd = new SqlCommand();

        //    ProductsType objPT = (ProductsType)objResponse.Item;
        //    cmd.Parameters.Add(new SqlParameter("@ProductTypeID", 2));
        //    cmd.Parameters.Add(new SqlParameter("@SourceFKID", DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@DateCreated", DateTime.Now));
        //    cmd.Parameters.Add(new SqlParameter("@UserCreated", "ckumbaji"));
        //    cmd.Parameters.Add(new SqlParameter("@ResponseXML", responseXml));

        //    for (int k = 0; k < objPT.Items.Length; k++)
        //    {
        //        if (objPT.Items[k].GetType() == typeof(PremierProfile))
        //        {
        //            PremierProfile objPP = (PremierProfile)objPT.Items[k];

        //            Hashtable prms = new Hashtable();

        //            for (int i = 0; i < objPP.Items.Length; i++)
        //            {
        //                if (objPP.Items[i].GetType() == typeof(BIS_PPRPaymentTotalsType))
        //                {
        //                    BIS_PPRPaymentTotalsType objPTT = (BIS_PPRPaymentTotalsType)objPP.Items[i];

        //                    cmd.Parameters.Add(new SqlParameter("@NewTLNumberOfLines", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.NumberOfLines)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLDBT", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.DBT)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLTotalHighCreditAmountModifier", objPTT.NewlyReportedTradeLines.TotalHighCreditAmount.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLTotalHighCreditAmount", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.TotalHighCreditAmount.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLTotalAccountBalanceModifier", objPTT.NewlyReportedTradeLines.TotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.TotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLCurrentPercentage", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.CurrentPercentage)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLDBT30", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.DBT30)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLDBT60", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.DBT60)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLDBT90", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.DBT90)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLDBT120", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.DBT120)));
        //                    cmd.Parameters.Add(new SqlParameter("@NewTLDBT121Plus", DataLayer.Int2Field(objPTT.NewlyReportedTradeLines.DBT121Plus)));

        //                    cmd.Parameters.Add(new SqlParameter("@ContTLNumberOfLines", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.NumberOfLines)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLDBT", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.DBT)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLTotalHighCreditAmountModifier", objPTT.ContinouslyReportedTradeLines.TotalHighCreditAmount.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLTotalHighCreditAmount", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.TotalHighCreditAmount.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLTotalAccountBalanceModifier", objPTT.ContinouslyReportedTradeLines.TotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.TotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLCurrentPercentage", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.CurrentPercentage)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLDBT30", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.DBT30)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLDBT60", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.DBT60)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLDBT90", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.DBT90)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLDBT120", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.DBT120)));
        //                    cmd.Parameters.Add(new SqlParameter("@ContTLDBT121Plus", DataLayer.Int2Field(objPTT.ContinouslyReportedTradeLines.DBT121Plus)));

        //                    cmd.Parameters.Add(new SqlParameter("@CombTLNumberOfLines", DataLayer.Int2Field(objPTT.CombinedTradeLines.NumberOfLines)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLDBT", DataLayer.Int2Field(objPTT.CombinedTradeLines.DBT)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLTotalHighCreditAmountModifier", objPTT.CombinedTradeLines.TotalHighCreditAmount.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLTotalHighCreditAmount", DataLayer.Int2Field(objPTT.CombinedTradeLines.TotalHighCreditAmount.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLTotalAccountBalanceModifier", objPTT.CombinedTradeLines.TotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.CombinedTradeLines.TotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLCurrentPercentage", DataLayer.Int2Field(objPTT.CombinedTradeLines.CurrentPercentage)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLDBT30", DataLayer.Int2Field(objPTT.CombinedTradeLines.DBT30)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLDBT60", DataLayer.Int2Field(objPTT.CombinedTradeLines.DBT60)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLDBT90", DataLayer.Int2Field(objPTT.CombinedTradeLines.DBT90)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLDBT120", DataLayer.Int2Field(objPTT.CombinedTradeLines.DBT120)));
        //                    cmd.Parameters.Add(new SqlParameter("@CombTLDBT121Plus", DataLayer.Int2Field(objPTT.CombinedTradeLines.DBT121Plus)));

        //                    cmd.Parameters.Add(new SqlParameter("@AddTLNumberOfLines", DataLayer.Int2Field(objPTT.AdditionalTradeLines.NumberOfLines)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLDBT", DataLayer.Int2Field(objPTT.AdditionalTradeLines.DBT)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLTotalHighCreditAmountModifier", objPTT.AdditionalTradeLines.TotalHighCreditAmount.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLTotalHighCreditAmount", DataLayer.Int2Field(objPTT.AdditionalTradeLines.TotalHighCreditAmount.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLTotalAccountBalanceModifier", objPTT.AdditionalTradeLines.TotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.AdditionalTradeLines.TotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLCurrentPercentage", DataLayer.Int2Field(objPTT.AdditionalTradeLines.CurrentPercentage)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLDBT30", DataLayer.Int2Field(objPTT.AdditionalTradeLines.DBT30)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLDBT60", DataLayer.Int2Field(objPTT.AdditionalTradeLines.DBT60)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLDBT90", DataLayer.Int2Field(objPTT.AdditionalTradeLines.DBT90)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLDBT120", DataLayer.Int2Field(objPTT.AdditionalTradeLines.DBT120)));
        //                    cmd.Parameters.Add(new SqlParameter("@AddTLDBT121Plus", DataLayer.Int2Field(objPTT.AdditionalTradeLines.DBT121Plus)));

        //                    cmd.Parameters.Add(new SqlParameter("@TLNumberOfLines", DataLayer.Int2Field(objPTT.TradeLines.NumberOfLines)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLDBT", DataLayer.Int2Field(objPTT.TradeLines.DBT)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLTotalHighCreditAmountModifier", objPTT.TradeLines.TotalHighCreditAmount.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@TLTotalHighCreditAmount", DataLayer.Int2Field(objPTT.TradeLines.TotalHighCreditAmount.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLTotalAccountBalanceModifier", objPTT.TradeLines.TotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@TLTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.TradeLines.TotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLCurrentPercentage", DataLayer.Int2Field(objPTT.TradeLines.CurrentPercentage)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLDBT30", DataLayer.Int2Field(objPTT.TradeLines.DBT30)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLDBT60", DataLayer.Int2Field(objPTT.TradeLines.DBT60)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLDBT90", DataLayer.Int2Field(objPTT.TradeLines.DBT90)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLDBT120", DataLayer.Int2Field(objPTT.TradeLines.DBT120)));
        //                    cmd.Parameters.Add(new SqlParameter("@TLDBT121Plus", DataLayer.Int2Field(objPTT.TradeLines.DBT121Plus)));

        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_InquiryRedisplayType))
        //                {
        //                    BIS_InquiryRedisplayType objPTT = (BIS_InquiryRedisplayType)objPP.Items[i];

        //                    cmd.Parameters.Add(new SqlParameter("@SubscriberNumber", objPTT.SubscriberNumber));
        //                    cmd.Parameters.Add(new SqlParameter("@InquiryTransactionNumber", objPTT.InquiryTransactionNumber));
        //                    cmd.Parameters.Add(new SqlParameter("@CPUVersion", objPTT.CPUVersion));
        //                    cmd.Parameters.Add(new SqlParameter("@Comments", objPTT.Comments));
        //                    cmd.Parameters.Add(new SqlParameter("@Inquiry", objPTT.Inquiry));
        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_ExpandedCreditSummaryType))
        //                {
        //                    BIS_ExpandedCreditSummaryType objPTT = (BIS_ExpandedCreditSummaryType)objPP.Items[i];

        //                    cmd.Parameters.Add(new SqlParameter("@BankruptcyCount", DataLayer.Int2Field(objPTT.BankruptcyCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@OldestBankruptcyDate", objPTT.OldestBankruptcyDate));
        //                    cmd.Parameters.Add(new SqlParameter("@MostRecentBankruptcyDate", objPTT.MostRecentBankruptcyDate));
        //                    cmd.Parameters.Add(new SqlParameter("@TaxLienCount", DataLayer.Int2Field(objPTT.TaxLienCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@OldestTaxLienDate", objPTT.OldestTaxLienDate));
        //                    cmd.Parameters.Add(new SqlParameter("@MostRecentTaxLienDate", objPTT.MostRecentTaxLienDate));
        //                    cmd.Parameters.Add(new SqlParameter("@JudgmentCount", DataLayer.Int2Field(objPTT.JudgmentCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@OldestJudgmentDate", objPTT.OldestJudgmentDate));
        //                    cmd.Parameters.Add(new SqlParameter("@MostRecentJudgmentDate", objPTT.MostRecentJudgmentDate));
        //                    cmd.Parameters.Add(new SqlParameter("@CollectionCount", DataLayer.Int2Field(objPTT.CollectionCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@CollectionBalance", DataLayer.Int2Field(objPTT.CollectionBalance)));
        //                    cmd.Parameters.Add(new SqlParameter("@CollectionCountPast24Months", DataLayer.Int2Field(objPTT.CollectionCountPast24Months)));
        //                    cmd.Parameters.Add(new SqlParameter("@LegalBalance", DataLayer.Int2Field(objPTT.LegalBalance)));
        //                    cmd.Parameters.Add(new SqlParameter("@UCCFilings", DataLayer.Int2Field(objPTT.UCCFilings)));
        //                    cmd.Parameters.Add(new SqlParameter("@UCCDerogatoryCount", DataLayer.Int2Field(objPTT.UCCDerogatoryCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@CurrentAccountBalance", DataLayer.Int2Field(objPTT.CurrentAccountBalance)));
        //                    cmd.Parameters.Add(new SqlParameter("@CurrentTradelineCount", DataLayer.Int2Field(objPTT.CurrentTradelineCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@MonthlyAverageDBT", objPTT.MonthlyAverageDBT));
        //                    cmd.Parameters.Add(new SqlParameter("@HighestDBT6Months", objPTT.HighestDBT6Months));
        //                    cmd.Parameters.Add(new SqlParameter("@HighestDBT5Quarters", objPTT.HighestDBT5Quarters));
        //                    cmd.Parameters.Add(new SqlParameter("@ActiveTradelineCount", DataLayer.Int2Field(objPTT.ActiveTradelineCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@AllTradelineBalance", DataLayer.Int2Field(objPTT.AllTradelineBalance)));
        //                    cmd.Parameters.Add(new SqlParameter("@AllTradelineCount", DataLayer.Int2Field(objPTT.AllTradelineCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@AverageBalance5Quarters", DataLayer.Int2Field(objPTT.AverageBalance5Quarters)));
        //                    cmd.Parameters.Add(new SqlParameter("@SingleHighCredit", DataLayer.Int2Field(objPTT.SingleHighCredit)));
        //                    cmd.Parameters.Add(new SqlParameter("@LowBalance6Months", DataLayer.Int2Field(objPTT.LowBalance6Months)));
        //                    cmd.Parameters.Add(new SqlParameter("@HighBalance6Months", DataLayer.Int2Field(objPTT.HighBalance6Months)));
        //                    cmd.Parameters.Add(new SqlParameter("@OldestCollectionDate", objPTT.OldestCollectionDate));
        //                    cmd.Parameters.Add(new SqlParameter("@MostRecentCollectionDate", objPTT.MostRecentCollectionDate));
        //                    cmd.Parameters.Add(new SqlParameter("@CurrentDBT", objPTT.CurrentDBT));
        //                    cmd.Parameters.Add(new SqlParameter("@OldestUCCDate", objPTT.OldestUCCDate));
        //                    cmd.Parameters.Add(new SqlParameter("@MostRecentUCCDate", objPTT.MostRecentUCCDate));
        //                    cmd.Parameters.Add(new SqlParameter("@BankruptcyFlag", objPTT.BankruptcyFlag));
        //                    cmd.Parameters.Add(new SqlParameter("@JudgmentFlag", objPTT.JudgmentFlag));
        //                    cmd.Parameters.Add(new SqlParameter("@TaxLienFlag", objPTT.TaxLienFlag));
        //                    cmd.Parameters.Add(new SqlParameter("@TradeCollectionCount", DataLayer.Int2Field(objPTT.TradeCollectionCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@TradeCollectionBalance", DataLayer.Int2Field(objPTT.TradeCollectionBalance)));
        //                    cmd.Parameters.Add(new SqlParameter("@OpenCollectionCount", DataLayer.Int2Field(objPTT.OpenCollectionCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@OpenCollectionBalance", DataLayer.Int2Field(objPTT.OpenCollectionBalance)));
        //                    cmd.Parameters.Add(new SqlParameter("@OFACMatch", objPTT.OFACMatch.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@VictimStatement", objPTT.VictimStatement.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@CommercialFraudRiskIndicatorCount", DataLayer.Int2Field(objPTT.CommercialFraudRiskIndicatorCount)));
        //                    cmd.Parameters.Add(new SqlParameter("@UnsumTradelineCount", DataLayer.Int2Field(objPTT.UnsumTradelineCount)));
        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_BusinessNameAndAddressType))
        //                {
        //                    BIS_BusinessNameAndAddressType objPTT = (BIS_BusinessNameAndAddressType)objPP.Items[i];
        //                    for (int j = 0; j < objPTT.Items.Length; i++)
        //                    {
        //                        if (objPTT.Items[j].GetType() == typeof(BIS_CorporateLinkType))
        //                        {
        //                            BIS_CorporateLinkType cpt = new BIS_CorporateLinkType();
        //                            cmd.Parameters.Add(new SqlParameter("@CorporateLinkageIndicator", cpt.CorporateLinkageIndicator));
        //                        }
        //                        else if (objPTT.Items[j].GetType() == typeof(BIS_CustomerDisputeType))
        //                        {
        //                            BIS_CustomerDisputeType cpt = new BIS_CustomerDisputeType();
        //                            cmd.Parameters.Add(new SqlParameter("@CustomerDispute", cpt.Statement.Value));
        //                        }
        //                        else if (objPTT.Items[j].GetType() == typeof(BIS_ForeignCountryType))
        //                        {
        //                            BIS_ForeignCountryType cpt = new BIS_ForeignCountryType();
        //                            cmd.Parameters.Add(new SqlParameter("@ForeignCountryName", cpt.CountryName));
        //                        }
        //                        else if (objPTT.Items[j].GetType() == typeof(BIS_LocationNameAndAddressType))
        //                        {
        //                            BIS_LocationNameAndAddressType cpt = new BIS_LocationNameAndAddressType();

        //                            cmd.Parameters.Add(new SqlParameter("@LocationBusinessName", cpt.LocationBusinessName));
        //                            cmd.Parameters.Add(new SqlParameter("@LocationStreetAddress", cpt.LocationStreetAddress));
        //                            cmd.Parameters.Add(new SqlParameter("@LocationCity", cpt.LocationCity));
        //                            cmd.Parameters.Add(new SqlParameter("@LocationState", cpt.LocationState));
        //                            cmd.Parameters.Add(new SqlParameter("@LocationZip", cpt.LocationZip));
        //                            cmd.Parameters.Add(new SqlParameter("@LocationBIN", cpt.LocationBIN));
        //                            cmd.Parameters.Add(new SqlParameter("@LocationPhone", cpt.LocationPhone));
        //                        }
        //                        else if (objPTT.Items[j].GetType() == typeof(BIS_MatchingNameAndAddressType))
        //                        {
        //                            BIS_MatchingNameAndAddressType cpt = new BIS_MatchingNameAndAddressType();

        //                            cmd.Parameters.Add(new SqlParameter("@MatchingBusinessName", cpt.MatchingBusinessName));
        //                            cmd.Parameters.Add(new SqlParameter("@MatchingStreetAddress", cpt.MatchingStreetAddress));
        //                            cmd.Parameters.Add(new SqlParameter("@MatchingCity", cpt.MatchingCity));
        //                            cmd.Parameters.Add(new SqlParameter("@MatchingState", cpt.MatchingState));
        //                            cmd.Parameters.Add(new SqlParameter("@MatchingZip", cpt.MatchingZip));
        //                            cmd.Parameters.Add(new SqlParameter("@MatchingZipExtension", cpt.MatchingZipExtension));
        //                        }
        //                        else if (objPTT.Items[j].GetType() == typeof(BIS_ReliabilityCodeType))
        //                        {
        //                            BIS_ReliabilityCodeType cpt = new BIS_ReliabilityCodeType();

        //                            cmd.Parameters.Add(new SqlParameter("@ReliabilityCode", DataLayer.Int2Field(cpt.ReliabilityCodeValue)));
        //                        }
        //                        //                            else if(objPTT.Items[j].GetType() == typeof(RequiredCodeType))
        //                        //                            {
        //                        //                                   RequiredCodeType cpt = new RequiredCodeType();

        //                        //cmd.Parameters.Add(new SqlParameter("@ExperianFileNumber", cpt.CorporateLinkageIndicator));
        //                        //cmd.Parameters.Add(new SqlParameter("@ProfileType",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@ProfileDate",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@ProfileTime",cpt.SubscriberNumber)); 
        //                        //cmd.Parameters.Add(new SqlParameter("@TerminalNumber",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@FileEstablishDate",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@FileEstablishFlag",cpt.SubscriberNumber)); 
        //                        //cmd.Parameters.Add(new SqlParameter("@BusinessName",cpt.SubscriberNumber)); 
        //                        //cmd.Parameters.Add(new SqlParameter("@StreetAddress",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@City",cpt.SubscriberNumber)); 
        //                        //cmd.Parameters.Add(new SqlParameter("@State",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@Zip",cpt.SubscriberNumber)); 
        //                        //cmd.Parameters.Add(new SqlParameter("@ZipExtension",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@PhoneNumber",cpt.SubscriberNumber));
        //                        //cmd.Parameters.Add(new SqlParameter("@MatchingBranchBIN",cpt.match));


        //                        //cmd.Parameters.Add(new SqlParameter("@SIC",cpt.SubscriberNumber));

        //                    }
        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_ExpandedBusinessNameAndAddressType))
        //                {
        //                    BIS_ExpandedBusinessNameAndAddressType objPTT = (BIS_ExpandedBusinessNameAndAddressType)objPP.Items[i];

        //                    cmd.Parameters.Add(new SqlParameter("@ExperianBINEBNA", objPTT.ExperianBIN));
        //                    cmd.Parameters.Add(new SqlParameter("@ProfileTypeEBNA", objPTT.ProfileType.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@ProfileDateEBNA", objPTT.ProfileDate));
        //                    cmd.Parameters.Add(new SqlParameter("@ProfileTimeEBNA", objPTT.ProfileTime));
        //                    cmd.Parameters.Add(new SqlParameter("@TerminalNumberEBNA", objPTT.TerminalNumber));
        //                    cmd.Parameters.Add(new SqlParameter("@BusinessNameEBNA", objPTT.BusinessName));
        //                    cmd.Parameters.Add(new SqlParameter("@StreetAddressEBNA", objPTT.StreetAddress));
        //                    cmd.Parameters.Add(new SqlParameter("@CityEBNA", objPTT.City));
        //                    cmd.Parameters.Add(new SqlParameter("@StateEBNA", objPTT.State));
        //                    cmd.Parameters.Add(new SqlParameter("@ZipEBNA", objPTT.Zip));
        //                    cmd.Parameters.Add(new SqlParameter("@ZipExtensionEBNA", objPTT.ZipExtension));
        //                    cmd.Parameters.Add(new SqlParameter("@PhoneNumberEBNA", objPTT.PhoneNumber));
        //                    cmd.Parameters.Add(new SqlParameter("@TaxIDEBNA", objPTT.TaxID));
        //                    cmd.Parameters.Add(new SqlParameter("@WebsiteURLEBNA", objPTT.WebsiteURL));
        //                    cmd.Parameters.Add(new SqlParameter("@LegalNameEBNA", objPTT.LegalName.LegalBusinessName));
        //                    if (objPTT.MatchingBranchAddress != null)
        //                    {
        //                        cmd.Parameters.Add(new SqlParameter("@MatchingBranchBINEBNA", objPTT.MatchingBranchAddress.MatchingBranchBIN));
        //                        cmd.Parameters.Add(new SqlParameter("@MatchingStreetAddressEBNA", objPTT.MatchingBranchAddress.MatchingStreetAddress));
        //                        cmd.Parameters.Add(new SqlParameter("@MatchingCityEBNA", objPTT.MatchingBranchAddress.MatchingCity));
        //                        cmd.Parameters.Add(new SqlParameter("@MatchingStateEBNA", objPTT.MatchingBranchAddress.MatchingState));
        //                        cmd.Parameters.Add(new SqlParameter("@MatchingZipEBNA", objPTT.MatchingBranchAddress.MatchingZip));
        //                        cmd.Parameters.Add(new SqlParameter("@MatchingZipExtensionEBNA", objPTT.MatchingBranchAddress.MatchingZipExtension));
        //                    }
        //                    if (objPTT.CorporateLink != null)
        //                        cmd.Parameters.Add(new SqlParameter("@CorporateLinkageIndicatorEBNA", objPTT.CorporateLink.CorporateLinkageIndicator));
        //                    if (objPTT.ForeignCountry != null)
        //                        cmd.Parameters.Add(new SqlParameter("@ForeignCountryEBNA", objPTT.ForeignCountry.CountryName));
        //                    if (objPTT.CustomerDispute != null)
        //                        cmd.Parameters.Add(new SqlParameter("@CustomerDisputeEBNA", objPTT.CustomerDispute.Statement.Value));
        //                    if (objPTT.BranchLocation != null)
        //                    {
        //                        cmd.Parameters.Add(new SqlParameter("@BranchLocationBINEBNA", objPTT.BranchLocation.BranchLocationBIN));
        //                        cmd.Parameters.Add(new SqlParameter("@BranchLocationLVIDEBNA", objPTT.BranchLocation.BranchLocationLVID));
        //                    }
        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_ExecutiveSummaryType))
        //                {
        //                    BIS_ExecutiveSummaryType objPTT = (BIS_ExecutiveSummaryType)objPP.Items[i];

        //                    //cmd.Parameters.Add(new SqlParameter("@BusinessDBT", DataLayer.Int2Field(objPTT.BusinessDBT.Value)));
        //                    //cmd.Parameters.Add(new SqlParameter("@PredictedDBT", DataLayer.Int2Field(objPTT.PredictedDBT)));
        //                    cmd.Parameters.Add(new SqlParameter("@PredictedDBTDate", objPTT.PredictedDBTDate));
        //                    cmd.Parameters.Add(new SqlParameter("@IndustryDBT", objPTT.IndustryDBT));
        //                    cmd.Parameters.Add(new SqlParameter("@AllIndustryDBT", objPTT.AllIndustryDBT));
        //                    cmd.Parameters.Add(new SqlParameter("@LowestTotalAccountBalanceModifier", objPTT.LowestTotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@LowestTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.LowestTotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@HighestTotalAccountBalanceModifier", objPTT.HighestTotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@HighestTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.HighestTotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@CurrentTotalAccountBalanceModifier", objPTT.CurrentTotalAccountBalance.Modifier.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@CurrentTotalAccountBalanceAmount", DataLayer.Int2Field(objPTT.CurrentTotalAccountBalance.Amount)));
        //                    cmd.Parameters.Add(new SqlParameter("@HighCreditAmountExtended", DataLayer.Int2Field(objPTT.HighCreditAmountExtended)));
        //                    cmd.Parameters.Add(new SqlParameter("@MedianCreditAmountExtended", DataLayer.Int2Field(objPTT.MedianCreditAmountExtended)));
        //                    cmd.Parameters.Add(new SqlParameter("@IndustryPaymentComparison", objPTT.IndustryPaymentComparison.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@PaymentTrendIndicator", objPTT.PaymentTrendIndicator.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@IndustryDescription", objPTT.IndustryDescription));
        //                    cmd.Parameters.Add(new SqlParameter("@CommonTerms", objPTT.CommonTerms));
        //                    cmd.Parameters.Add(new SqlParameter("@CommonTerms2", objPTT.CommonTerms2));
        //                    cmd.Parameters.Add(new SqlParameter("@CommonTerms3", objPTT.CommonTerms3));
        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_UCCFilingsSummaryType))
        //                {
        //                    BIS_UCCFilingsSummaryType objPTT = (BIS_UCCFilingsSummaryType)objPP.Items[i];


        //                    cmd.Parameters.Add(new SqlParameter("@UCCFilingsTotal", DataLayer.Int2Field(objPTT.UCCFilingsTotal)));
        //                    if (objPTT.MostRecent6Months != null)
        //                    {
        //                        cmd.Parameters.Add(new SqlParameter("@MostRec6MonthsStartDate", objPTT.MostRecent6Months.StartDate));
        //                        cmd.Parameters.Add(new SqlParameter("@MostRec6MonthsFilingsTotal", DataLayer.Int2Field(objPTT.MostRecent6Months.FilingsTotal)));
        //                        cmd.Parameters.Add(new SqlParameter("@MostRec6MonthsFilingsWithDerogatoryCollateral", DataLayer.Int2Field(objPTT.MostRecent6Months.FilingsWithDerogatoryCollateral)));
        //                        cmd.Parameters.Add(new SqlParameter("@MostRec6MonthsReleasesAndTerminationsTotal", DataLayer.Int2Field(objPTT.MostRecent6Months.ReleasesAndTerminationsTotal)));
        //                        cmd.Parameters.Add(new SqlParameter("@MostRec6MonthsContinuationsTotal", DataLayer.Int2Field(objPTT.MostRecent6Months.ContinuationsTotal)));
        //                        cmd.Parameters.Add(new SqlParameter("@MostRec6MonthsAmendedAndAssignedTotal", DataLayer.Int2Field(objPTT.MostRecent6Months.AmendedAndAssignedTotal)));
        //                    }
        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_CorporateRegistrationType))
        //                {
        //                    BIS_CorporateRegistrationType objPTT = (BIS_CorporateRegistrationType)objPP.Items[i];

        //                    cmd.Parameters.Add(new SqlParameter("@StateOfOrigin", objPTT.StateOfOrigin));
        //                    cmd.Parameters.Add(new SqlParameter("@OriginalFilingDate", objPTT.OriginalFilingDate));
        //                    cmd.Parameters.Add(new SqlParameter("@RecentFilingDate", objPTT.RecentFilingDate));
        //                    cmd.Parameters.Add(new SqlParameter("@IncorporatedDate", objPTT.IncorporatedDate));
        //                    cmd.Parameters.Add(new SqlParameter("@BusinessType", objPTT.BusinessType.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@StatusFlag", objPTT.StatusFlag.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@StatusDescription", objPTT.StatusDescription));
        //                    cmd.Parameters.Add(new SqlParameter("@ProfitFlag", objPTT.ProfitFlag.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@CharterNumber", objPTT.CharterNumber));
        //                    cmd.Parameters.Add(new SqlParameter("@ExistenceTermYears", objPTT.ExistenceTermYears));
        //                    cmd.Parameters.Add(new SqlParameter("@ExistenceTermDate", objPTT.ExistenceTermDate));
        //                    cmd.Parameters.Add(new SqlParameter("@FederalTaxID", objPTT.FederalTaxID));
        //                    cmd.Parameters.Add(new SqlParameter("@StateTaxID", objPTT.StateTaxID));
        //                    cmd.Parameters.Add(new SqlParameter("@DomesticForeignIndicator", objPTT.DomesticForeignIndicator.Value));

        //                    if (objPTT.AgentInformation != null)
        //                    {
        //                        cmd.Parameters.Add(new SqlParameter("@AgentName", objPTT.AgentInformation.Name));
        //                        cmd.Parameters.Add(new SqlParameter("@AgentStreetAddress", objPTT.AgentInformation.StreetAddress));
        //                        cmd.Parameters.Add(new SqlParameter("@AgentCity", objPTT.AgentInformation.City));
        //                        cmd.Parameters.Add(new SqlParameter("@AgentState", objPTT.AgentInformation.State));
        //                        cmd.Parameters.Add(new SqlParameter("@AgentZip", objPTT.AgentInformation.Zip));
        //                    }

        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_BusinessFactsType))
        //                {
        //                    BIS_BusinessFactsType objPTT = (BIS_BusinessFactsType)objPP.Items[i];

        //                    cmd.Parameters.Add(new SqlParameter("@FileEstablishedDate", objPTT.FileEstablishedDate));
        //                    cmd.Parameters.Add(new SqlParameter("@FileEstablishedFlag", objPTT.FileEstablishedFlag.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@StateOfIncorporation", objPTT.StateOfIncorporation));
        //                    cmd.Parameters.Add(new SqlParameter("@DateOfIncorporation", objPTT.DateOfIncorporation));
        //                    cmd.Parameters.Add(new SqlParameter("@BusinessTypeIndicator", objPTT.BusinessTypeIndicator.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@YearsInBusinessIndicator", objPTT.YearsInBusinessIndicator.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@YearsInBusiness", DataLayer.Int2Field(objPTT.YearsInBusiness)));
        //                    cmd.Parameters.Add(new SqlParameter("@SalesIndicator", objPTT.SalesIndicator.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@SalesRevenue", objPTT.SalesRevenue));
        //                    if (objPTT.LocationIndicator != null)
        //                        cmd.Parameters.Add(new SqlParameter("@LocationIndicator", objPTT.LocationIndicator.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@LocationRevenue", objPTT.LocationRevenue));
        //                    cmd.Parameters.Add(new SqlParameter("@EmployeeSizeIndicator", objPTT.EmployeeSizeIndicator.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@EmployeeSize", DataLayer.Int2Field(objPTT.EmployeeSize)));
        //                    if (objPTT.LocationEmployeeSizeIndicator != null)
        //                        cmd.Parameters.Add(new SqlParameter("@LocationEmployeeSizeIndicator", objPTT.LocationEmployeeSizeIndicator.Value));
        //                    cmd.Parameters.Add(new SqlParameter("@LocationEmployeeSize", DataLayer.Int2Field(objPTT.LocationEmployeeSize)));
        //                    cmd.Parameters.Add(new SqlParameter("@PublicIndicator", objPTT.PublicIndicator));
        //                    cmd.Parameters.Add(new SqlParameter("@NonProfitIndicator", objPTT.NonProfitIndicator));
        //                }
        //                else if (objPP.Items[i].GetType() == typeof(BIS_ScoreTrendsCreditLimitType))
        //                {
        //                    BIS_ScoreTrendsCreditLimitType objPTT = (BIS_ScoreTrendsCreditLimitType)objPP.Items[i];

        //                    cmd.Parameters.Add(new SqlParameter("@CreditLimitAmount", objPTT.CreditLimitAmount));
        //                    cmd.Parameters.Add(new SqlParameter("@HighCreditLimitAmount", objPTT.HighCreditLimitAmount));
        //                    if (objPTT.MostRecentQuarter != null)
        //                    {
        //                        //cmd.Parameters.Add(new SqlParameter("@MostRecentQuarter", DataLayer.Int2Field(objPTT.MostRecentQuarter.Quarter)));
        //                        cmd.Parameters.Add(new SqlParameter("@MostRecentQuarterScore", objPTT.MostRecentQuarter.Score));
        //                        cmd.Parameters.Add(new SqlParameter("@MostRecentQuarterIndustryScore", objPTT.MostRecentQuarter.IndustryScore));
        //                    }
        //                }
        //                //else if (objPP.Items[i].GetType() == typeof(RequiredCodeType))
        //                //{
        //                //    RequiredCodeType objPTT = (RequiredCodeType)objPP.Items[i];
        //                //    cmd.Parameters.Add(new SqlParameter("@Indicator", objPTT.));
        //                //}
        //            }

        //            break;
        //        }
        //    }

        //    return cmd;

        //}

        //private bool singleInstanceObject(Type type)
        //{
        //    if (type == typeof(BIS_InquiryRedisplayType) || type == typeof(BIS_ExpandedCreditSummaryType)
        //        || type == typeof(BIS_BusinessNameAndAddressType) || type == typeof(BIS_ExpandedBusinessNameAndAddressType)
        //        || type == typeof(BIS_ExecutiveSummaryType) || type == typeof(BIS_BusinessFactsType) || type == typeof(BIS_CorporateRegistrationType))
        //        //|| type == typeof(BIS_UCCFilingsSummaryType)// || type == typeof(BIS_PaymentTotalsType)|| type == typeof(BIS_ScoreTrendsCreditLimitType))
        //        return true;
        //    else
        //        return false;
        //}


        public string InsertBusinessProfile(ZeusBusinessProfile objPP)
        {
            SqlCommand cmd = new SqlCommand();

            cmd = DataLayer.ObjectToCmd(objPP);

            cmd.CommandText = "sp_Insert_EXP_BusinessProfile";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
        }

        public ZeusBusinessProfile GetBusinessProfile(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand("sp_Select_EXP_BusinessProfile");
            Cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(Cmd, prms);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.Read())
                    return (ZeusBusinessProfile)DataLayer.ReaderToObject(Reader, typeof(ZeusBusinessProfile));
            }

            return null;
        }

        public int UpdateBusinessProfile(ZeusBusinessProfile objPP)
        {
            SqlCommand Cmd = new SqlCommand();

            if (objPP.BusinessProfileID > 0)
            {
                Cmd.Parameters.AddWithValue("@BusinessProfileID", objPP.BusinessProfileID);
                Cmd.Parameters.AddWithValue("@UserModified", objPP.UserModified);
                Cmd.Parameters.AddWithValue("@MerchantID", objPP.MerchantID);
                Cmd.Parameters.AddWithValue("@IsCurrent", objPP.IsCurrent);
                if (CommonUtility.Util.if_i(objPP.DocID, 0) > 0)
                    Cmd.Parameters.AddWithValue("@DocID", objPP.DocID);

                Cmd.CommandText = "sp_Update_EXP_BusinessProfile";
                Cmd.CommandType = CommandType.StoredProcedure;

                return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
            }

            return 0;
        }

        public string GetBusinessProfileXmlResponse(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Select_EXP_BusinessProfile";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string xml = string.Empty;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (dr.Read())
                {
                    xml = dr["ResponseXML"].ToString();
                }
            }

            return xml;
        }

    }
}



