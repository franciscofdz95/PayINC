using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucBinBlockAdd : wucBaseDataEntry
    {
        public delegate void RefreshGridHandler();
        public event RefreshGridHandler RefreshGridCommand;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
        }

        protected void btnAddBin_Click(object sender, EventArgs e)
        {
            int binListId = GetBinNumber();

            if (binListId > 0)
            {
                try
                {
                    DataAccess.DataRiskDao.AddMerchantBinBlock(int.Parse(UserSessions.CurrentMerchant.ID), binListId, this.ReasonDesc.Text, UserSessions.CurrentUser.UserName);

                    if (this.RefreshGridCommand != null)
                        this.RefreshGridCommand();
                }
                catch (SqlException ex)
                {
                    //duplicate primary key error
                    if (ex.Number == 2627)
                    {
                        this.lblError.Text = "Bin already exists in Block list.";
                    }
                    else
                    {
                        this.lblError.Text = "Failed to save Bin Number.";
                    }
                }
            }
            else
            {
                this.lblError.Text = "Invalid 6-digit Bin Number.";
            }
        }

        private int GetBinNumber()
        {
            int binNumber;
            int binId = 0;

            if (this.txtBinNumber.Text.Trim().Length == 6
                && int.TryParse(this.txtBinNumber.Text, out binNumber)
                && binNumber > 99999)
            {
                using (SqlDataReader rdr = DataAccess.DataRiskDao.GetBinListByBinNumber(binNumber))
                {
                    if (rdr.Read())
                    {
                        binId = int.Parse(rdr["BinListID"].ToString());
                    }

                    rdr.Close();
                }
            }
            
            return binId;
        }

        public override void FormClear()
        {
            this.txtBinNumber.Text = "";
            this.txtBank.Text = "";
            this.txtCountry.Text = "";
            this.ReasonDesc.Text = "";
        }

        public override void FormShow(string ID)
        {
            throw new NotImplementedException();
        }

        public override bool FormSave()
        {
            throw new NotImplementedException();
        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }

        public override bool FormDataCheck()
        {
            throw new NotImplementedException();
        }

        public override void FormCancel()
        {
            throw new NotImplementedException();
        }

        public override void ToggleButtons()
        {
            throw new NotImplementedException();
        }
    }

}