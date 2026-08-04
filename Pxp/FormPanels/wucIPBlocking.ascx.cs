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
using PaymentXP.DataObjects;
using PaymentXP.Facade;
public partial class wucIPBlocking : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblError.Visible = false;
        if (!IsPostBack)
        {
            LookupHandler.FraudReasons(ReasonID);
        }
    }

    protected void odsIPBlocking_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        e.InputParameters[0] = prms;
    }

    protected void btnAddIP_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(A1.Text) || string.IsNullOrEmpty(A2.Text) || string.IsNullOrEmpty(A3.Text) || string.IsNullOrEmpty(A4.Text))
            return;

        try
        {
            IPBlock block = new IPBlock();

            block.MerchantID = UserSessions.CurrentMerchant.ID;
            block.UserUpdated = UserSessions.CurrentUser.UserName;
            block.A1 = A1.Text;
            block.A2 = A2.Text;
            block.A3 = A3.Text;
            block.A4 = A4.Text;
            block.DateUpdated = DateTime.Now;
            block.ReasonID = ReasonID.SelectedValue;
            block.ReasonDesc = ReasonDesc.Text;

            int rows = DataAccess.DataRiskDao.InsertIPBlock(block);

            if (rows == -1)
            {
                lblError.Visible = true;
                lblError.Text = "Insertion failed...";
            }

        }
        catch (Exception exc) { }
        FormShow();
    }

    public void clearAll()
    {
        A1.Text = string.Empty;
        A2.Text = string.Empty;
        A3.Text = string.Empty;
        A4.Text = string.Empty;
        ReasonID.SelectedIndex = -1;
        ReasonDesc.Text = string.Empty;
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        this.DeleteIPAddresses();
        FormShow();
    }

    public void FormShow()
    {
        clearAll();
        grd.DataBind();
        btnDelete.Visible = grd.Rows.Count > 0;
    }

    public void DeleteIPAddresses()
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;
            IPBlock block = new IPBlock();

            foreach (GridViewRow row in grd.Rows)
            {
                block = new IPBlock();

                bool perform = DataLayer.Field2Bool(((CheckBox)row.FindControl("chkDelete")).Checked);

                if (perform)
                {
                    block.IPBlockID = grd.DataKeys[row.RowIndex].Values["IPBlockID"].ToString();
                    block.MerchantID = UserSessions.CurrentMerchant.ID;
                    int rows = DataAccess.DataRiskDao.DeleteIPBlock(block);
                }
            }

        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    protected void TransID_TextChanged(object sender, EventArgs e)
    {
        if (TransID.Text != string.Empty)
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(TransID.Text));

            if (trans != null)
            {
                string[] strIP = trans.CustomerIP.Replace('(', ' ').Replace(')', ' ').Trim().Split('.');

                if (strIP.Length == 4)
                {
                    A1.Text = strIP[0].ToString();
                    A2.Text = strIP[1].ToString();
                    A3.Text = strIP[2].ToString();
                    A4.Text = strIP[3].ToString();
                }
            }
        }
    }
}
