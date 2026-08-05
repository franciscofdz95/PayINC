using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects.Api;
using PaymentXP.DataObjects.Api;

namespace API
{
    public partial class API : ApiBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
               List<ApiResource> lstApiResource = new List<ApiResource>();
               lstApiResource = DataApi.GetApiResources((int)ApiGroups.CBMS);

                if (lstApiResource != null)
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Columns.Add(new DataColumn("ApiResourceID"));
                    dataTable.Columns.Add(new DataColumn("ResourceUrl"));
                    dataTable.Columns.Add(new DataColumn("ResourceName"));
                    dataTable.Columns.Add(new DataColumn("ShortDescription"));
                    dataTable.Columns.Add(new DataColumn("FullDescription"));
                    dataTable.Columns.Add(new DataColumn("IsPublic"));

                    DataRow row;
                    foreach (var r in lstApiResource)
                    {
                        if (r.IsPublic || base.internalView) //show/hide public columns
                        {
                            row = dataTable.NewRow();
                            row["ApiResourceID"] = r.ApiResourceID;
                            row["ResourceName"] = r.ResourceName;
                            row["ResourceUrl"] = r.ResourceUrl;
                            row["ShortDescription"] = r.ShortDescription;
                            row["FullDescription"] = r.FullDescription;
                            row["IsPublic"] = r.IsPublic;
                            dataTable.Rows.Add(row);
                        }
                    }
                    if (dataTable.Rows.Count > 0)
                    {
                        Grid.DataSource = dataTable;
                        Grid.DataBind();
                    }
                }

                //ApiBaseUrl.Text = String.Format(System.Web.Configuration.WebConfigurationManager.AppSettings["ApiBaseUrl"], WebUtil.GetBaseUrl());
                //ExampleUrl.Text = String.Format(System.Web.Configuration.WebConfigurationManager.AppSettings["ApiBaseUrl"], WebUtil.GetBaseUrl()) + System.Web.Configuration.WebConfigurationManager.AppSettings["ExampleQueryString"]; 
            }
            catch (Exception)
            {
                this.DisplayError("Unexpected Error");
            }
        }

        #region Event Handlers

        protected void Grid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (!base.internalView)
            {
                e.Row.Cells[5].Visible = false;
            }
        }

        #endregion
    }
}