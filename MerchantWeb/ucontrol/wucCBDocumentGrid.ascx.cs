using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using PaymentXP.BusinessObjects;
using System.IO;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class ucontrol_wucCBDocumentGrid : wucBaseSearch
{
    private bool _HasDocuments = false;

    public bool HasDocuments
    {
        get { return _HasDocuments; }
        set { _HasDocuments = value; }
    }

    public bool ShowDocNotes
    {
        get
        {
            if (ViewState["ShowDocNotes"] == null)
                return true;
            else
                return (bool)ViewState["ShowDocNotes"];
        }
        set { ViewState["ShowDocNotes"] = value; }
    }

    public bool ShowDeleteColumn
    {
        get
        {
            if (ViewState["ShowDeleteColumn"] != null)
            {
                return (bool)ViewState["ShowDeleteColumn"];
            }
            else
            {
                return true;
            }
        }
        set
        {
            ViewState["ShowDeleteColumn"] = value;
        }
    }


    public CBCase MyCBCase
    {
        get
        {
            if (HttpContext.Current.Items[ChargebackFacade.GetCaseIdentifier(HttpContext.Current.Request) + "MyCBCase"] != null)
            {
                return (CBCase)HttpContext.Current.Items[ChargebackFacade.GetCaseIdentifier(HttpContext.Current.Request) + "MyCBCase"];
            }
            else
            {
                return null;
            }
        }
        set
        {
            HttpContext.Current.Items[ChargebackFacade.GetCaseIdentifier(HttpContext.Current.Request) + "MyCBCase"] = value;
        }
    }
    public bool IsSupportingDocDeleted 
    {
        get
        {
            if (Session["IsSupportingDocDeleted"] != null)
            {
                return (bool)Session["IsSupportingDocDeleted"];
            }
            else
            {
                return false;
            }
        }
        set
        {
            Session["IsSupportingDocDeleted"] = value;
        }
    }
    public void SetDataSource(Hashtable prms, int pagesize)
    {
        // ONLY PULL UP DOCUMENTS IF A CBCASE EXISTS!
        if (this.MyCBCase != null && this.MyCBCase.CBCaseID > 0)
        {
            GridView1.DataSourceID = "odsDocument";
            this.CurrentPage = 1;
            this.PageSize = pagesize;
            GridView1.PageIndex = 0;
            GridView1.PageSize = pagesize;
            this.m_Prms = prms;
            BindGrid();
        }

    }

    public void ForceRefresh()
    {
        this.BindGrid();
    }

    private void BindGrid()
    {

        int MDocSourceID = (int)MDoc.eMDocSourceID.Chargebacks;
        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.DisputeViaEResponse)
            MDocSourceID = (int)MDoc.eMDocSourceID.CBeResponse;

        if (!m_Prms.ContainsKey("@PageSize"))
            m_Prms.Add("@PageSize", this.PageSize);
        else
            m_Prms["@PageSize"] = this.PageSize;

        if (!m_Prms.ContainsKey("@CurrentPage"))
            m_Prms.Add("@CurrentPage", this.CurrentPage);
        else
            m_Prms["@CurrentPage"] = this.CurrentPage;

        if (!m_Prms.ContainsKey("@SortOrder"))
            m_Prms.Add("@SortOrder", "CBCaseID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;


        if (!m_Prms.ContainsKey("@MDocSourceID"))
            m_Prms.Add("@MDocSourceID", MDocSourceID);
        else
            m_Prms["@MDocSourceID"] = MDocSourceID;


        //if (!m_Prms.ContainsKey("@IsExisting"))
        //    m_Prms.Add("@IsExisting", 1);
        //else
        //    m_Prms["@IsExisting"] = 1;

        if (!m_Prms.ContainsKey("@IsDeleted"))
            m_Prms.Add("@IsDeleted", 0);
        else
            m_Prms["@IsDeleted"] = 0;


        if (this.MyCBCase != null && this.MyCBCase.CBCaseID > 0)
        {

            if (!m_Prms.ContainsKey("@PrimaryKeyID"))
            {
                m_Prms.Add("@PrimaryKeyID", this.MyCBCase.CBCaseID);
            }
            else
            {
                m_Prms["@PrimaryKeyID"] = this.MyCBCase.CBCaseID;
            }


            // hide id and case id
            //GridView1.Columns.RemoveAt(0);
            //GridView1.Columns.RemoveAt(0);
            //GridView1.Columns.RemoveAt(1);

        }


        m_Prms["@SortDirection"] = SqlUtil.ConvertSortDirectionToSql(this.SortDirectionSearch);

        int rowcount = DataGridPaging.GetDocumentPagingCount(m_Prms, this.PageSize, this.CurrentPage);

        lblRecordCount.Text = "Total Documents Uploaded: " + rowcount.ToString();
        hidFileCount.Value = rowcount.ToString();

        this.HasDocuments = (rowcount > 0) ? true : false;

        GridView1.DataBind();

    }

    public Hashtable m_Prms
    {
        get
        {
            if (ViewState["m_Prms"] == null)
                return null;
            else
                return (Hashtable)ViewState["m_Prms"];
        }
        set { ViewState["m_Prms"] = value; }
    }


    private int _column_delete = 6;

    protected void Page_Load(object sender, EventArgs e)
    {
        this.PreRender += new EventHandler(ucontrol_wucCBDocumentGrid_PreRender);

        GridView1.Columns[this._column_delete].Visible = this.ShowDeleteColumn;
    }

    protected void ucontrol_wucCBDocumentGrid_PreRender(object sender, EventArgs e)
    {
        //int doc_notes_index = 2;
        //this.GridView1.Columns[doc_notes_index].Visible = this.ShowDocNotes;
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {

            case DataControlRowType.DataRow:

                MDoc objC = (MDoc)e.Row.DataItem;
                string orig_filename = objC.OrigName;

                HyperLink hyCaseID = (HyperLink)e.Row.FindControl("hypCaseID");
                if (hyCaseID != null)
                {
                    hyCaseID.Text = objC.PrimaryKeyID.ToString();
                    hyCaseID.NavigateUrl = "~/web/SecureChargebackForms/frmChargebackDetails.aspx?CBCaseUID=" + objC.PrimaryKeyUID.ToString();
                }

                Label lbNotes = (Label)e.Row.FindControl("lblDocumentNotes");

                if (lbNotes != null)
                {
                    string orig_text = lbNotes.Text;
                    string truncated = CommonUtility.Util.TruncateText(lbNotes.Text, 50);
                    lbNotes.Text = truncated;
                    lbNotes.ToolTip = orig_text;

                    LinkButton lbF = (LinkButton)e.Row.FindControl("lbFileName");
                    if (lbF != null)
                    {
                        lbF.ToolTip = orig_text;
                    }
                }

                break;

            default:

                break;
        }


    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "ViewDoc":
                {

                    int doc_id = Convert.ToInt32(e.CommandArgument);
                    MerchantWeb.MDocWS.FileUpload objFU = new MerchantWeb.MDocWS.FileUpload();

                    objFU.Url = ConfigurationManager.AppSettings["MDocWS.fileupload"];

                    this.MyCBCase.objMA = ChargebackFacade.GetMerchant(this.MyCBCase);

                    MerchantWeb.MDocWS.MDoc objMD = objFU.GetFile(doc_id, CommonUtility.Util.if_i(this.MyCBCase.objMA.ID, 0), 0, this.MyCBCase.CBCaseID);

                    

                    if (objMD != null && objMD.FileBinary != null)
                    {
                        string filenamepre = objMD.OrigName.Replace(" ", "_");

                        // Add the file name and attachment, which will force the open/cance/save dialog to show, to the header
                        Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}", filenamepre));
                        Response.AddHeader("Content-Length", objMD.ContentSize.ToString());


                        string tempfile = filenamepre.ToLower();

                        if (tempfile.EndsWith(".tif") || tempfile.EndsWith(".tiff"))
                        {
                            Response.ContentType = "image/tiff";
                        }
                        else if (tempfile.EndsWith(".jpeg") || tempfile.EndsWith(".jpg"))
                        {
                            Response.ContentType = "image/jpeg";
                        }
                        else if (tempfile.EndsWith(".gif"))
                        {
                            Response.ContentType = "image/gif";
                        }
                        else if (tempfile.EndsWith(".png"))
                        {
                            Response.ContentType = "image/png";
                        }
                        else if (UserSessions.CurrentMerchant.DisputeViaEResponse && tempfile.EndsWith(".bmp"))
                        {
                            Response.ContentType = "image/bmp";
                        }
                        else
                        {
                            Response.ContentType = "application/pdf";
                        }

                        Response.BinaryWrite(objMD.FileBinary);
                        Response.End();
                    }
                }
                break;

            case "DeleteFile":
                {
                    int doc_id = Convert.ToInt32(e.CommandArgument);

                    DataDocuments objDD = new DataDocuments();

                    MDoc objMD = objDD.GetMDocument(doc_id);

                    if (objMD != null)
                    {
                        objMD.IsDeleted = true;
                        objDD.UpdateMDocument(objMD);
                        GridView1.DataBind();

                        int rowcount = GridView1.Rows.Count;
                        lblRecordCount.Text = "Total Documents Uploaded: " + rowcount.ToString();
                        hidFileCount.Value = rowcount.ToString();
                        this.HasDocuments = (rowcount > 0) ? true : false;
                        Session["SupportingDocumentFileCount"] = hidFileCount.Value;
                        IsSupportingDocDeleted = true;
                    }
                }
                break;
        }

    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.BindGrid();
    }

    protected void odsDocument_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }


}
