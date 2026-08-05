using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using PaymentXP.BusinessObjects;

/// <summary>
/// Summary description for wucCBRulesetBase
/// </summary>
public abstract class wucCBRulesetBase : System.Web.UI.UserControl
{

    public int _ControlNumber = 0;

    public int ControlNumber
    {
        get { return this._ControlNumber; }
        set { this._ControlNumber = value; }
    }

    private string _UID = "";

    public string UID
    {
        get { return _UID; }
        set { _UID = value; }
    }

    //protected CBRulesetBase.eOperations _CurrentOperation = CBRulesetBase.eOperations.NotSet;

    //protected CBRulesetBase.eOperations _OriginalOperation = CBRulesetBase.eOperations.NotSet;

    protected string _HashProperties = "";

    protected string _DefaultHashProperties = "";

    //public void FinalizeOperation()
    //{
    //    if (this._OriginalOperation == CBRulesetBase.eOperations.Unmodified && this._CurrentOperation != CBRulesetBase.eOperations.Delete)
    //    {
    //        this._CurrentOperation = (this._HashProperties == this._DefaultHashProperties) ? CBRulesetBase.eOperations.Unmodified : CBRulesetBase.eOperations.Modified;
    //    }

    //}


    public wucCBRulesetBase()
    {

    }

    //// used when building new
    //public void force_always_init(CBRulesetBase.eOperations eOp, string NewID, int ControlNumber)
    //{
    //    this._OriginalOperation = eOp;
    //    this.ID = NewID;
    //    this.ControlNumber = ControlNumber;

    //    // set member properties.
    //    this.SetDefaults();

    //    // set control properties
    //    tbOperation.Text = Convert.ToInt32(eOp).ToString();

    //    // figure out hash
    //    this._DefaultHashProperties = this.GetHashProperties();

    //}

    //public abstract void SetDefaults();

    //public abstract string GetHashProperties();
}
