using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Api;

namespace pxp.FormPanels.api
{
    public partial class wucWebhostSection : System.Web.UI.UserControl
    {
        public List<ApiParam> LiMyApiParam
        {
            get { return (List<ApiParam>)ViewState["LiMyApiParam"]; }
            set { ViewState["LiMyApiParam"] = value; }
        }

        public SortDirection SDMyApiParam
        {
            get
            {
                ViewState["SDMyApiParam"] = ViewState["SDMyApiParam"] ?? SortDirection.Ascending;
                return (SortDirection)ViewState["SDMyApiParam"];
            }
            set { ViewState["SDMyApiParam"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void SetResource(ApiResource apiResource)
        {
            lblDescription.Text = apiResource.FullDescription;
            lblMethod.Text = apiResource.Method;
            //lblName.Text = apiResource.ResourceName;
            lblUrl.Text = apiResource.ResourceUrl;
            //PXP-12185 by anuj
            lblCofsupport.Text = apiResource.COF;

        }

        protected void gvRequest_Sorting(object sender, GridViewSortEventArgs e)
        {
            switch (e.SortExpression.ToLower())
            {
                case "externalname":

                    if (this.SDMyApiParam == SortDirection.Ascending)
                    {
                        gvRequest.DataSource = this.LiMyApiParam.OrderBy(x => x.ExternalName);
                        this.SDMyApiParam = SortDirection.Descending;
                    }
                    else
                    {
                        gvRequest.DataSource = this.LiMyApiParam.OrderByDescending(x => x.ExternalName);
                        this.SDMyApiParam = SortDirection.Ascending;
                    }

                    gvRequest.DataBind();
                    break;

                case "isrequired":
                    if (this.SDMyApiParam == SortDirection.Ascending)
                    {
                        gvRequest.DataSource = this.LiMyApiParam.OrderBy(x => x.IsRequired);
                        this.SDMyApiParam = SortDirection.Descending;
                    }
                    else
                    {
                        gvRequest.DataSource = this.LiMyApiParam.OrderByDescending(x => x.IsRequired);
                        this.SDMyApiParam = SortDirection.Ascending;
                    }

                    gvRequest.DataBind();
                    break;

                case "datatypeid":
                    if (this.SDMyApiParam == SortDirection.Ascending)
                    {
                        gvRequest.DataSource = this.LiMyApiParam.OrderBy(x => x.DataTypeID);
                        this.SDMyApiParam = SortDirection.Descending;
                    }
                    else
                    {
                        gvRequest.DataSource = this.LiMyApiParam.OrderByDescending(x => x.DataTypeID);
                        this.SDMyApiParam = SortDirection.Ascending;
                    }

                    gvRequest.DataBind();
                    break;

            }

        }

        public void SetRequest(List<ApiParam> list)
        {
            this.LiMyApiParam = list;
            gvRequest.DataSource = list.OrderBy(x => x.ExternalName);
            gvRequest.DataBind();

        }

        public void SetResponse(List<ApiField> list)
        {
            pnlResponse.Visible = true;

            if (list != null)
            {
                List<ApiField> liParent = list.FindAll(a => a.ParentID == 0);

                gvResponse.DataSource = liParent;
                gvResponse.DataBind();



                foreach (ApiField parent in liParent.FindAll(a => a.HasChildren && a.ParentID == 0))
                {
                    Label mylabel = new Label();
                    mylabel.Text = parent.ExternalName;
                    mylabel.CssClass = "fakeh3";
                    ph.Controls.Add(mylabel);

                    int parent_id = parent.ApiFieldID;
                    GridView gv = new GridView();
                    gv.AutoGenerateColumns = false;

                    BoundField bf1 = new BoundField();
                    bf1.HeaderText = "Field Name";
                    bf1.DataField = "ExternalName";
                    gv.Columns.Add(bf1);

                    BoundField bf2 = new BoundField();
                    bf2.HeaderText = "Description";
                    bf2.DataField = "Description";
                    gv.Columns.Add(bf2);

                    BoundField bf3 = new BoundField();
                    bf3.HeaderText = "Is Nested";
                    bf3.DataField = "HasChildren";
                    gv.Columns.Add(bf3);

                    gv.AlternatingRowStyle.CssClass = "alt";
                    gv.CssClass = "mGrid";
                    gv.DataSource = list.FindAll(a => a.ParentID == parent_id);
                    gv.DataBind();
                    ph.Controls.Add(gv);

                    foreach (ApiField smallestchild in list.FindAll(a => a.ParentID == parent_id && a.HasChildren == true))
                    {
                        Label mylabel2 = new Label();
                        mylabel2.Text = smallestchild.ExternalName;
                        mylabel2.CssClass = "fakeh3";
                        ph.Controls.Add(mylabel2);



                        int innerparent_id = smallestchild.ApiFieldID;
                        GridView gvinner = new GridView();
                        gvinner.AutoGenerateColumns = false;

                        BoundField bf1inner = new BoundField();
                        bf1inner.HeaderText = "Field Name";
                        bf1inner.DataField = "ExternalName";
                        gvinner.Columns.Add(bf1inner);

                        BoundField bf2inner = new BoundField();
                        bf2inner.HeaderText = "Description";
                        bf2inner.DataField = "Description";
                        gvinner.Columns.Add(bf2inner);

                        gvinner.AlternatingRowStyle.CssClass = "alt";
                        gvinner.CssClass = "mGrid";

                        gvinner.DataSource = list.FindAll(a => a.ParentID == innerparent_id);
                        gvinner.DataBind();
                        ph.Controls.Add(gvinner);


                    }

                }
            }
            else
            {
                gvResponse.DataSource = null;
                gvResponse.DataBind();


            }
        }

        protected void gvRequest_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ApiParam item = (ApiParam)e.Row.DataItem;

                //// IsRequired
                Label lbIR = (Label)e.Row.FindControl("lblIsRequired");
                lbIR.Text = item.IsRequired ? "Yes" : "No";


                if (item.IsRequired)
                {
                    Label labExNam = (Label)e.Row.FindControl("lblExternalName");
                    labExNam.Style["font-weight"] = "bold";
                    lbIR.Style["font-weight"] = "bold";
                }

                Label labFieldSize = (Label)e.Row.FindControl("lblFieldSize");
                if (item.FieldSize == null)
                {
                    labFieldSize.Text = "";
                }
                else
                {
                    labFieldSize.Text = item.FieldSize.ToString();
                }


                //// DataType
                Label lbDataType = (Label)e.Row.FindControl("lblDataType");
                lbDataType.Text = ((DataType)(item.DataTypeID)).ToString();

                //// HasChildren
                // we might want to change it to Y/N instead of True/False


                HyperLink hyM = (HyperLink)e.Row.FindControl("hypMore");

                hyM.Visible = false;

                switch (item.ExternalName.ToLower())
                {
                    case "amountoperator":
                    case "sortorder":
                    case "sortdirection":
                    case "cardtype":
                    case "cbtranstype":
                    case "cbtype":
                    case "recordtype":
                    case "datesearchby":
                    case "cbreasoncode":
                    case "rrreasoncode":
                        hyM.Visible = true;
                        hyM.Style.Add("display", "block");
                        hyM.Attributes.Add("href", "#ref_" + item.ExternalName.ToLower());
                        break;


                }


            }
        }
    }
}