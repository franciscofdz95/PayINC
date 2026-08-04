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
public partial class wucDeviceBlocking : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblError.Visible = false;
        if (!IsPostBack)
        {
            LookupHandler.FraudReasons(ReasonID);
        }
    }

    protected void odsDeviceBlocking_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        e.InputParameters[0] = prms;
    }

    protected void btnAddDevice_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(DeviceID.Text))
            return;

        try
        {
            DeviceBlock block = new DeviceBlock();

            block.MerchantID = UserSessions.CurrentMerchant.ID;
            block.UserUpdated = UserSessions.CurrentUser.UserName;
            block.DateUpdated = DateTime.Now;
            block.DeviceID = DeviceID.Text;
            block.ReasonID = ReasonID.SelectedValue;
            block.ReasonDesc = ReasonDesc.Text;

            int rows = DataAccess.DataRiskDao.InsertDeviceBlock(block);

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
        DeviceID.Text = string.Empty;
        ReasonID.SelectedIndex = -1;
        ReasonDesc.Text = string.Empty;
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        this.DeleteDeviceAddresses();
        FormShow();
    }

    public void FormShow()
    {
        clearAll();
        grd.DataBind();
        btnDelete.Visible = grd.Rows.Count > 0;
    }

    public void DeleteDeviceAddresses()
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;
            DeviceBlock block = new DeviceBlock();

            foreach (GridViewRow row in grd.Rows)
            {
                block = new DeviceBlock();

                bool perform = DataLayer.Field2Bool(((CheckBox)row.FindControl("chkDelete")).Checked);

                if (perform)
                {
                    block.DeviceBlockID = grd.DataKeys[row.RowIndex].Values["DeviceBlockID"].ToString();
                    block.MerchantID = UserSessions.CurrentMerchant.ID;
                    int rows = DataAccess.DataRiskDao.DeleteDeviceBlock(block);
                }
            }

        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    //protected void TransID_TextChanged(object sender, EventArgs e)
    //{
    //    if (TransID.Text != string.Empty)
    //    {
    //        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
    //        CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(TransID.Text));
    //        DeviceID.Text = trans.DeviceID;
    //    }
    //}
}
