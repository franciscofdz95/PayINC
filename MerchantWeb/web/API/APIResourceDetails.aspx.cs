using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace API
{
    public partial class APIResourceDetails : ApiBase
    {
        int ApiResourceID;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request["ApiResourceID"] == null)
                {
                    this.DisplayError("Resource ID Not Found");
                    return;
                }

                int.TryParse(Request["ApiResourceID"].ToString(),out ApiResourceID);

                if (ApiResourceID == 0) { return; }

                PaymentXP.Facade.ApiResourceFacade apiFacade = new PaymentXP.Facade.ApiResourceFacade();
                List<PaymentXP.BusinessObjects.Api.ApiResource> resourceList = (List<PaymentXP.BusinessObjects.Api.ApiResource>)apiFacade.GetResourceList(); //this call pulls from cache

                if (resourceList != null)
                {
                    PaymentXP.BusinessObjects.Api.ApiResource apiresource = null;

                    //find the specific resource
                    foreach (var r in resourceList)
                    {
                        if (r.ApiResourceID == ApiResourceID)
                        {
                            apiresource = r;
                            break;
                        }
                    }

                    if (apiresource == null) { return; } //some error message

                    //Display details about this specific apiresource
                    ResourceName.Text = apiresource.ResourceName;
                    ShortDescription.Text = apiresource.ShortDescription;
                    FullDescription.Text = apiresource.FullDescription;

                    //Display Parameters in a grid
                    BindParameterGrid(apiresource);

                    //Display resposne fields in a grid
                    BindColumnGrid(apiresource);
                }
            }
            catch (System.NullReferenceException)
            {
                if (ApiResourceID == 0)
                {
                    this.DisplayError("Resource Not Found");
                    return;
                }
            }
            catch (System.Exception)
            {
                this.DisplayError("Unexpected Error");
            }
        }

        #region Helper Functions

        /// <summary>
        /// Bind Report Parameters to Grid
        /// </summary>
        /// <param name="report"></param>
        private void BindParameterGrid(PaymentXP.BusinessObjects.Api.ApiResource resource)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add(new DataColumn("InternalName"));
            dataTable.Columns.Add(new DataColumn("ExternalName"));
            dataTable.Columns.Add(new DataColumn("ParameterType"));
            dataTable.Columns.Add(new DataColumn("IsRequired"));
            dataTable.Columns.Add(new DataColumn("Description"));
            dataTable.Columns.Add(new DataColumn("IsPublic"));

            DataRow row;
            foreach (var x in resource.ApiParameters)
            {
                if (base.internalView || resource.IsPublic)
                {
                    row = dataTable.NewRow();
                    row["InternalName"] = x.InternalName;
                    row["ExternalName"] = x.ExternalName;
                    row["IsRequired"] = (x.IsRequired) ? "Yes" : "No";
                    row["IsPublic"] = resource.IsPublic.ToString();
                    if (x.ExternalName == "ResourceName")
                    {
                        row["Description"] = String.Format("\"{0}\"", resource.ResourceUrl);
                    }
                    else
                    {
                        row["Description"] = x.Description.ToString();
                    }

                    //use user-friendly parameter names
                    switch ((int)x.ParameterType)
                    {
                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.INT:
                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.BIGINT:
                            row["ParameterType"] = "Number";
                            break;

                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.CHAR:
                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.VARCHAR:
                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.NVARCHAR:
                            row["ParameterType"] = "Text";
                            break;

                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.BIT:
                            row["ParameterType"] = "Boolean";
                            break;

                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.DATETIME:
                            row["ParameterType"] = "Date";
                            break;

                        case (int)PaymentXP.BusinessObjects.Reporting.ParameterTypes.MONEY:
                            row["ParameterType"] = "Decimal";
                            break;

                        default:
                            row["ParameterType"] = x.ParameterType.ToString();
                            break;
                    }
                    dataTable.Rows.Add(row);
                }
            }

            if (dataTable.Rows.Count > 0)
            {
                ApiParameters.DataSource = dataTable;
                ApiParameters.DataBind();
            }
        }

        /// <summary>
        /// Bind Reponse fields for the resource
        /// </summary>
        /// <param name="reportSet"></param>
        private void BindColumnGrid(PaymentXP.BusinessObjects.Api.ApiResource apires)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add(new DataColumn("InternalName"));
            dataTable.Columns.Add(new DataColumn("ExternalName"));
            dataTable.Columns.Add(new DataColumn("Description"));
            dataTable.Columns.Add(new DataColumn("IsPublic"));

            DataRow row;
            foreach (var x in apires.ApiFields)
            {
                if (apires.IsPublic || base.internalView) //show/hide public columns
                {
                    row = dataTable.NewRow();
                    row["InternalName"] = x.InternalName;
                    row["ExternalName"] = x.ExternalName;
                    row["Description"] = x.Description;
                    row["IsPublic"] = apires.IsPublic.ToString();
                    dataTable.Rows.Add(row);
                }
            }

            DataGrid grid = new DataGrid();
            grid.ItemDataBound += new DataGridItemEventHandler(grid_ItemDataBound);
            grid.EnableViewState = false;
            grid.AlternatingItemStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(250))))); //Color: #F6FCFB;
            grid.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(204)))), ((int)(((byte)(228))))); //Color: #B8CCE4;

            BoundColumn internalNameColumn = new BoundColumn();
            internalNameColumn.HeaderText = "Internal Column Name";
            internalNameColumn.DataField = "InternalName";

            BoundColumn externalNameColumn = new BoundColumn();
            externalNameColumn.HeaderText = "Output Name";
            externalNameColumn.DataField = "ExternalName";
            externalNameColumn.ItemStyle.Width = Unit.Pixel(150);

            BoundColumn shortDescriptionColumn = new BoundColumn();
            shortDescriptionColumn.HeaderText = "Description";
            shortDescriptionColumn.DataField = "Description";

            BoundColumn isPublicColumn = new BoundColumn();
            isPublicColumn.HeaderText = "Is Public";
            isPublicColumn.DataField = "IsPublic";

            //add columns
            grid.Columns.Add(internalNameColumn);
            grid.Columns.Add(externalNameColumn);
            grid.Columns.Add(shortDescriptionColumn);
            grid.Columns.Add(isPublicColumn);

            grid.AutoGenerateColumns = false;

            grid.DataSource = dataTable;
            grid.DataBind();

            ApiFields.Controls.Add(grid); //add the control
        }

        void grid_ItemDataBound(object sender, DataGridItemEventArgs e)
        {
            if (!base.internalView)
            {
                e.Item.Cells[0].Visible = false;
                e.Item.Cells[3].Visible = false;
            }
        }

        #endregion

        #region Event Handlers

        protected void ApiParameters_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label label = (Label)e.Row.FindControl("ShortDescriptionLabel");
                label.Text = e.Row.Cells[0].Text; //hidden control that stores the ShortDescription
                label.Font.Bold = false;
            }

            e.Row.Cells[0].Visible = false; //ShortDescription

            if (!base.internalView)
            {
                e.Row.Cells[1].Visible = false; //InternalName
                e.Row.Cells[6].Visible = false; //Is Public
            }

            if (e.Row.Cells[5].Text == "Yes")
            {
                e.Row.Cells[5].Font.Bold = true;
            }
        }

        #endregion
    }
}