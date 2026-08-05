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
using System.Collections.Generic;

using PaymentXP.Facade;

public partial class ucontrol_wucCBHistoryGrid : System.Web.UI.UserControl
{
    private bool _hasCredits = false;
    
    private int _creditCount = 0;
    
    private string _matchType = "";

    private int _column_assign = 7;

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

    protected void Page_Load(object sender, EventArgs e)
    {
        this.PreRender += new EventHandler(ucontrol_wucCBHistoryGrid_PreRender);
    }

    public void SetDataSource()
    {
        if (this.MyCBCase != null && !string.IsNullOrEmpty(this.MyCBCase.MerchantID))
        {

            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", this.MyCBCase.MerchantID);

            if (!string.IsNullOrEmpty(this.MyCBCase.ChargebackUID))
            {
                prms.Add("@ChargebackUID", this.MyCBCase.ChargebackUID);
            }
            else
            {
                prms.Add("@RetrievalUID", this.MyCBCase.RetrievalUID);
            }

            // note: this function uses httpcontext.items
            GridView1.DataSource = DataGridPaging.GetCBHistory(prms);
            GridView1.DataBind();
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            Label lT = (Label)e.Row.FindControl("lblTT");

            HyperLink hyTT = (HyperLink)e.Row.FindControl("hypTT");
            hyTT.Visible = false;

            // this is either a ChargebackUID or RetrievalUID. we don't get Case info at this point.
            string uid = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "UID"));
            

            DateTime dtReport = CommonUtility.Util.if_d(DataBinder.Eval(e.Row.DataItem, "ReportDate"));
            DateTime dtTrans = CommonUtility.Util.if_d(DataBinder.Eval(e.Row.DataItem, "TransDate"));
            string current_matchtype = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "IsMatch"), "").Trim().ToLower();



            Label lbAmt = (Label)e.Row.FindControl("lblAmount");

            Label lbTD = (Label)e.Row.FindControl("lblTheDate");

            Button bAssign = (Button)e.Row.FindControl("btnPositiveMatch");
            // always default to false unless otherwise.
            bAssign.Visible = false;

            if (lT.Text.ToLower() == "batch")
            {
                lbTD.Text = dtTrans.ToString("MM/dd/yyyy");

                string raw_amount = lbAmt.Text.Replace("$", "");

                // its a negative amount.
                if (raw_amount.Contains("("))
                {
                    raw_amount = "-" + raw_amount.Trim(new char[] { '(', ')', '$' });
                }

                if (CommonUtility.Util.if_b(DataBinder.Eval(e.Row.DataItem, "IsCredit"), false))
                {
                    this._creditCount++;
                }

                this._hasCredits = this._hasCredits | CommonUtility.Util.if_b(DataBinder.Eval(e.Row.DataItem, "IsCredit"), false);


                if (string.IsNullOrEmpty(this._matchType))
                {
                    this._matchType = current_matchtype;
                }

                //handle amount sign
                if (Convert.ToDecimal(raw_amount) >= 0m)
                {
                    lT.Text = "Sale";
                    //lbAmt.Style.Add("color", "green");
                    lbAmt.Text = "$" + raw_amount;

                }
                else
                {
                    lT.Text = "Credit";
                    lbAmt.Style.Add("color", "red");
                    lbAmt.Text = raw_amount.Replace("-", "-$");
                }

                //determine math types
                switch (current_matchtype)
                {
                    case "y":

                        lT.Text = "Sale (Original Transaction)";
                        e.Row.BackColor = System.Drawing.Color.LemonChiffon;



                        break;
                    case "m":
                        lT.Text = "Sale";

                        //make visible only if there is a case
                        if (!string.IsNullOrEmpty(this.MyCBCase.CBCaseUID))
                        {
                            GridView1.Columns[this._column_assign].Visible = true;
                            bAssign.Visible = true;
                        }
                        break;
                }

                if (uid.ToLower() == CommonUtility.Util.if_s(this.MyCBCase.BatchDataUID).ToLower())
                {

                    //make invisible if sale is already link to chargeback
                    bAssign.Visible = false;
                    e.Row.BackColor = System.Drawing.Color.LemonChiffon; //do not remove, this is to highlight selected sales record involving in a multiple match

                    Dictionary<string, string> diCVV = DataGridPaging.GetCVVResponseCodes();
                    if (diCVV.ContainsKey(this.MyCBCase.CVVResult))
                    {
                        Label lbCVV = (Label)e.Row.FindControl("lblCvv");
                        lbCVV.CssClass = "tooltipclean discrete";

                        Literal mylit2 = new Literal();
                        mylit2.Text = this.MyCBCase.CVVResult;
                        lbCVV.Controls.Add(mylit2);

                        Label myl2 = new Label();
                        myl2.Text = diCVV[this.MyCBCase.CVVResult];
                        lbCVV.Controls.Add(myl2);
                    }
                }

            }
            else if (lT.Text.ToLower() == "chargeback")
            {
                lbTD.Text = dtReport.ToString("MM/dd/yyyy");

                int cbtype = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "CBType"), 0);

                string amount_text = lbAmt.Text;
                switch (cbtype)
                {
                    case 1:
                        lT.Text = "First Chargeback";
                        lbAmt.Text = "-" + amount_text;
                        lbAmt.Style.Add("color", "red");
                        break;

                    case 2:
                        lT.Text = "Second Presentment";
                        lbAmt.Text = amount_text;
                        lbAmt.Style.Add("color", "green");
                        break;

                    case 3:
                        lT.Text = "Arbitration Chargeback";
                        lbAmt.Text = "-" + amount_text;
                        lbAmt.Style.Add("color", "red");
                        break;

                }


                if (uid.ToUpper() == this.MyCBCase.ChargebackUID.ToUpper())
                {

                    hyTT.Visible = false;
                    lT.Visible = true;
                    lT.Text = lT.Text + " (This Page)";
                }
                else
                {

                    hyTT.Text = lT.Text;

                    hyTT.NavigateUrl = string.Format("{0}web/SecureChargebackForms/frmChargebackDetails.aspx?CBUID={1}",
                        WebUtil.GetBaseUrl(),
                        uid);

                    hyTT.Visible = true;
                    lT.Visible = false;
                }


            }
            else if (lT.Text.ToLower() == "retrieval")
            {
                lT.Text = "Retrieval Request";
                lbTD.Text = dtReport.ToString("MM/dd/yyyy");

                if (uid.ToUpper() == this.MyCBCase.RetrievalUID.ToUpper())
                {
                    hyTT.Visible = false;
                    lT.Visible = true;
                    lT.Text = lT.Text + " (This Page)";
                }
                else
                {
                    hyTT.Text = lT.Text;
                    hyTT.NavigateUrl = string.Format("{0}web/SecureChargebackForms/frmChargebackDetails.aspx?RRUID={1}",
                        WebUtil.GetBaseUrl(),
                        uid);

                    hyTT.Visible = true;
                    lT.Visible = false;
                }
                
               

            }

            //determine math types
            switch (current_matchtype)
            {
                case "y":
                    e.Row.BackColor = System.Drawing.Color.LemonChiffon;

                    break;
                case "m":
                    break;
            }
            string avscode = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "Avs"), "").Trim();

            if (!string.IsNullOrEmpty(avscode))
            {
                Dictionary<string, string> di = DataGridPaging.GetAVSResponseCodes();

                if (di.ContainsKey(avscode))
                {
                    Label lbAvs = (Label)e.Row.FindControl("lblAvs");
                    lbAvs.CssClass = "tooltipclean discrete";

                    Literal mylit2 = new Literal();
                    mylit2.Text = avscode;
                    lbAvs.Controls.Add(mylit2);

                    Label myl2 = new Label();
                    myl2.Text = di[avscode];
                    lbAvs.Controls.Add(myl2);
                }
            }
        }
    }

    protected void ucontrol_wucCBHistoryGrid_PreRender(object sender, EventArgs e)
    {

        if (this._hasCredits)
        {
            if (this._creditCount == 1)
            {
                blNotes.Items.Add(new ListItem("NOTE: A refund has been issued on this card since the original sales transaction. Please research."));
            }
            else if (this._creditCount > 1)
            {
                blNotes.Items.Add(new ListItem(string.Format("NOTE: There have been {0} refunds issued on this card since the original sales transaction. Please research.", this._creditCount.ToString())));
            }

        }


        if (GridView1.Columns[this._column_assign].Visible)
        {

            if (string.IsNullOrEmpty(this.MyCBCase.BatchDataUID))
            {
                blNotes.Items.Add(new ListItem("We were unable to match the original sales transaction to this case. Please select the original transaction."));
            }
            //else
            //{
            //    blNotes.Items.Add(new ListItem("Multiple matches detected and an original sale transaction has been identified"));
            //}
        }

        //switch (this._matchType.ToLower())
        //{
        //    case "m":  //Multiple: many matches

        //        GridView1.Columns[this._column_assign].Visible = true;

        //        if (string.IsNullOrEmpty(this.MyCBCase.BatchDataUID))
        //        {
        //            blNotes.Items.Add(new ListItem("Multiple matches detected. Please choose an original transaction"));
        //        }
        //        else
        //        {
        //            blNotes.Items.Add(new ListItem("Multiple matches detected and an original sale has been identified"));
        //        }


        //        break;

        //    case "y":  //Yes: single match
        //        //blNotes.Items.Add(new ListItem("Original Transaction for this chargeback has been detected"));
        //        break;

        //    default:
        //        GridView1.Columns[this._column_assign].Visible = false;
        //        break;
        //}



    }
    
    protected void btnPositiveMatch_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        switch (b.CommandName)
        {
            case "SetAssign":

                string batchdata_uid = b.CommandArgument;
                this.MyCBCase.BatchDataUID = batchdata_uid;

                Hashtable prms = new Hashtable();
                prms.Add("@BatchDataUID", batchdata_uid);
                DataTable dt = DataCCBatchDeposits.GetBatchData(prms);

                // pull info from transdb.transaction preferably.
                if (dt != null && dt.Rows.Count == 1)
                {
                    DataRow dr = dt.Rows[0];

                    string FormatCode = CommonUtility.Util.if_s(dr["FormatCode"]);
                    string TransID = CommonUtility.Util.if_s(dr["TransID"]);

                    if (FormatCode == "1" && CommonUtility.Util.IsValidInt32(TransID))
                    {
                        int iTransID = Convert.ToInt32(TransID);

                        DataCreditCardTransaction obj = DataCreditCardTransaction.GetInstance();

                        prms = new Hashtable();
                        prms.Add("@TransID", iTransID);
                        CreditCardTransaction objCC = obj.FillCCTransaction(prms);

                        this.MyCBCase.AVSResult = objCC.ResponseAVSCode;
                        this.MyCBCase.CVVResult = objCC.ResponseCVV2Desc;
                    }
                }


                if (DataCBCase.UpdateCBCase(this.MyCBCase) > 0)
                {
                    // all good
                    Response.Redirect(WebUtil.GetMyUrl());

                }
                else
                {
                    // TODO: send out email.
                }

                break;

        }
    }

  
}
