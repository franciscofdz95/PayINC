using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects.Api;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using PaymentXP.BusinessObjects.Reporting;

namespace PaymentXP.DataObjects.Api
{
    public class DataApi
    {

        #region "  API RESOURCE "

        public static ApiResource GetApi(int ApiResourceID)
        {
            ApiResource item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@ApiResourceID", ApiResourceID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Api_SelectResource";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count == 1)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                item = FillApiResource(dr);
            }

            return item;
        }

        public static List<ApiResource> GetApiResources(int ApiGroupID)
        {
            ApiResource item = null;
            List<ApiResource> itemApiResource = new List<ApiResource>();

            Hashtable prms = new Hashtable();
            prms.Add("@ApiGroupID", ApiGroupID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Api_SelectResource";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    item = new ApiResource();
                    DataRow dr = ds.Tables[0].Rows[i];
                    item = FillApiResource(dr);

                    itemApiResource.Add(item);
                }
            }

            return itemApiResource;
        }

        private static ApiResource FillApiResource(DataRow dr)
        {
            ApiResource obj = new ApiResource();

            obj.ApiResourceID = CommonUtility.Util.if_i(dr["ApiResourceID"], 0);
            obj.ResourceUrl = dr["ResourceUrl"].ToString().Trim();
            obj.ResourceName = dr["ResourceName"].ToString().Trim();
            obj.ShortDescription = dr["ShortDescription"].ToString().Trim();
            obj.FullDescription = dr["FullDescription"].ToString().Trim();
            obj.IsPublic = CommonUtility.Util.if_b(dr["IsPublic"], false);
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
            obj.Method = dr["Method"].ToString().Trim();
           // PXP-12185 added by anuj
            obj.COF = dr["COF"].ToString().Trim();

            return obj;
        }

        #endregion

        #region "  API PARAM "

        public static List<ApiParam> GetApiParam(int ApiResourceID)
        {
            List<ApiParam> list = null;

            Hashtable prms = new Hashtable();
            prms.Add("@ApiResourceID", ApiResourceID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Api_SelectParam";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
            {
                list = new List<ApiParam>();
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    list.Add(FillApiParam(dr));
                }
            }

            return list;
        }

        public static ApiParam FillApiParam(DataRow dr)
        {
            ApiParam obj = new ApiParam();

            obj.ApiResourceID = Convert.ToInt32(dr["ApiResourceID"]);
            obj.InternalName = dr["InternalName"].ToString().Trim();
            obj.ExternalName = dr["ExternalName"].ToString().Trim();
            obj.IsRequired = CommonUtility.Util.if_b(dr["IsRequired"], false);
            obj.Description = dr["Description"].ToString().Trim();
            //obj.ReportParameterTypeID = CommonUtility.Util.if_i(dr["ReportParameterTypeID"], 0);
            obj.DefaultValue = dr["DefaultValue"].ToString().Trim();
            obj.DataTypeID = Convert.ToInt32(dr["DataTypeID"]);

            if (dr["FieldSize"] == DBNull.Value)
            {
                obj.FieldSize = null;
            }
            else
            {
                obj.FieldSize = Convert.ToInt32(dr["FieldSize"]);
            }
            

            return obj;
        }

        #endregion

        #region "  API FIELD "

        public static List<ApiField> GetApiField(int ApiResourceID)
        {
            List<ApiField> list = null;

            Hashtable prms = new Hashtable();
            prms.Add("@ApiResourceID", ApiResourceID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Api_SelectField";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
            {
                list = new List<ApiField>();
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    list.Add(FillApiField(dr));
                }
            }

            return list;
        }

        public static ApiField FillApiField(DataRow dr)
        {
            ApiField obj = new ApiField();

            obj.ApiFieldID = CommonUtility.Util.if_i(dr["ApiFieldID"], 0);
            obj.ApiFieldSetID = CommonUtility.Util.if_i(dr["ApiFieldSetID"], 0);
            obj.ParentID = CommonUtility.Util.if_i(dr["ParentID"], 0);
            obj.HasChildren = CommonUtility.Util.if_b(dr["HasChildren"], false);
            obj.InternalName = dr["InternalName"].ToString().Trim();
            obj.ExternalName = dr["ExternalName"].ToString().Trim();
            obj.Description = dr["Description"].ToString().Trim();
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
            obj.SortOrder = CommonUtility.Util.if_i(dr["SortOrder"], 0);

            return obj;
        }

        #endregion


        //public static List<ApiParam> GetBaseParameters()
        //{
        //    List<ApiParam> baseParameters = new List<ApiParam>();

        //    baseParameters.Add(new ApiParam()
        //    {
        //        InternalName = "MerchantID",
        //        ExternalName = "MerchantID",
        //        IsRequired = true,
        //        Description = "The username ID assigned by Meritus Payment Solutions.",
        //        ParameterType = ParameterTypes.VARCHAR
        //    });

        //    baseParameters.Add(new ApiParam()
        //    {
        //        InternalName = "MerchantKey",
        //        ExternalName = "MerchantKey",
        //        IsRequired = true,
        //        Description = "The Merchant Key assigned by Meritus Payment Solutions.",
        //        ParameterType = ParameterTypes.VARCHAR
        //    });

        //    baseParameters.Add(new ApiParam()
        //    {
        //        InternalName = "ResourceName",
        //        ExternalName = "ResourceName",
        //        IsRequired = true,
        //        Description = "The Name of the Report.",
        //        ParameterType = ParameterTypes.VARCHAR
        //    });

        //    return baseParameters;
        //}

        //public static IList<ApiResource> GetResourceList()
        //{
        //    List<BusinessObjects.Api.ApiResource> resourceList = new List<BusinessObjects.Api.ApiResource>();

        //    using (SqlCommand cmd = new SqlCommand())
        //    {
        //        cmd.CommandText = "sp_GetAPIResources";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.Add(new SqlParameter("@ApiGroupID",BusinessObjects.ApiGroups.CBMS));

        //        SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //        /* Set up all Reports as a baseline for datapopulation */
        //        while (reader.Read())
        //        {
        //            resourceList.Add(new BusinessObjects.Api.ApiResource()
        //            {
        //                ApiResourceID = (int)reader["ApiResourceID"],
        //                ResourceName = (string)reader["ResourceName"],
        //                ResourceUrl = (string)reader["ResourceUrl"],
        //                ShortDescription = (string)reader["ShortDescription"],
        //                FullDescription = (string)reader["FullDescription"],
        //                IsPublic = (bool)reader["IsPublic"],
        //                DateCreated = (DateTime)reader["DateCreated"]
        //            });
        //        }

        //        /* Parameters */
        //        if (reader.NextResult())
        //        {
        //            while (reader.Read())
        //            {
        //                foreach (BusinessObjects.Api.ApiResource resourceparam in resourceList)
        //                {
        //                    if (resourceparam.ApiResourceID == (int)reader["ApiResourceID"])
        //                    {
        //                        if (resourceparam.ApiParameters == null)
        //                        {
        //                            resourceparam.ApiParameters = DataObjects.Api.DataApi.GetBaseParameters(); //we instantiate only with the base parameters as a base
        //                        }

        //                        resourceparam.ApiParameters.Add(new BusinessObjects.Api.ApiParam()
        //                        {
        //                            InternalName = (string)reader["InternalName"],
        //                            ExternalName = (string)reader["ExternalName"],
        //                            IsRequired = (bool)reader["IsRequired"],
        //                            Description = (string)reader["Description"],
        //                            ParameterType = (BusinessObjects.Reporting.ParameterTypes)Enum.Parse(typeof(BusinessObjects.Reporting.ParameterTypes), reader["Key"].ToString()),
        //                        });
        //                    }
        //                    continue;
        //                }
        //            }
        //        }

        //        /* Fields */
        //        if (reader.NextResult())
        //        {
        //            while (reader.Read())
        //            {
        //                foreach (BusinessObjects.Api.ApiResource resource in resourceList)
        //                {
        //                    if (resource.ApiResourceID == (int)reader["ApiResourceID"]) //we're on the right report
        //                    {
        //                        if (resource.ApiFields == null) //instantiate if null
        //                        {
        //                            resource.ApiFields = new List<PaymentXP.BusinessObjects.Api.ApiField>();

        //                            resource.ApiFields.Add(new ApiField()
        //                            {
        //                                ApiFieldSetID = (int)reader["ApiFieldSetID"],
        //                                ApiFieldSetName = (string)reader["ApiFieldSetName"],
        //                                InternalName = (string)reader["InternalName"],
        //                                ExternalName = (string)reader["ExternalName"],
        //                                Description = (string)reader["Description"]
        //                            });
        //                        }
        //                        else
        //                        {
        //                            resource.ApiFields.Add(new ApiField()
        //                            {
        //                                ApiFieldSetID = (int)reader["ApiFieldSetID"],
        //                                ApiFieldSetName = (string)reader["ApiFieldSetName"],
        //                                InternalName = (string)reader["InternalName"],
        //                                ExternalName = (string)reader["ExternalName"],
        //                                Description = (string)reader["Description"]
        //                            });
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        return (resourceList.Count > 0) ? resourceList : null;

        //    }

        //}
    }
}
