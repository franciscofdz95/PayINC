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

public partial class FormPanels_wucGridLineItems : System.Web.UI.UserControl
{

    private long _TransID;

    public long TransID
    {
        get { return _TransID; }
        set { _TransID = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    public void SetDataSource(CreditCardTransaction trans)
    {
        if (trans.HasItems)
        {
            grd.DataSource = DataCreditCardTransaction.GetInstance().GetTransactionItems(trans.TransID);
            grd.DataBind();
        }

    }



}
