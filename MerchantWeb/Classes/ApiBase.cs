using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace API
{
    public class ApiBase : System.Web.UI.Page
    {
        #region Constants

        private const string INTERNAL_SESSION_KEY = "InternalView"; 
                
        #endregion

        #region Variables

        private string INTERNAL_KEY = System.Web.Configuration.WebConfigurationManager.AppSettings["InternalKey"];
        private string QUERYSTRING_NAME = "key";

        #endregion

        #region Base Property

        bool _internalView = false;
        protected bool internalView
        {
            get
            {
                if (Session[INTERNAL_SESSION_KEY] != null)
                {
                    bool v = false;
                    bool.TryParse(Session[INTERNAL_SESSION_KEY].ToString(), out v);
                    _internalView = v;
                }
                return _internalView;
            }
            set
            {
                _internalView = value;
                
                if (Session[INTERNAL_SESSION_KEY] == null)
                {
                    Session.Add(INTERNAL_SESSION_KEY, value);
                }
                else
                {
                    Session[INTERNAL_SESSION_KEY] = value;
                }
            }
        }

        #endregion

        #region Overrided Handlers

        protected override void OnInit(EventArgs e)
        {
            if (Request[QUERYSTRING_NAME] != null)
            {
                if (Request[QUERYSTRING_NAME] == INTERNAL_KEY)
                {
                    internalView = true;
                }
                else if (Request[QUERYSTRING_NAME].ToLower() == "off")
                {
                    internalView = false;
                }
            }

            base.OnInit(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            try
            {
                //show regular panel - hide error panel
                this.GetApiDetailPanel().Visible = true;
                this.GetErrorPanel().Visible = false;

                if (this.internalView) { this.GetInternalFlagLiteral().Text = "{ Internal View }"; }

                //set error panel styling
                this.GetErrorPanel().Style.Add(HtmlTextWriterStyle.BackgroundColor, "#FEEEC9");
                this.GetErrorPanel().Style.Add(HtmlTextWriterStyle.BorderColor, "Navy");
                this.GetErrorPanel().Style.Add(HtmlTextWriterStyle.BorderStyle, "Solid");
                this.GetErrorPanel().Style.Add(HtmlTextWriterStyle.BorderWidth, "1px");
                this.GetErrorPanel().Style.Add(HtmlTextWriterStyle.Padding, "4px");

            }
            catch {}

            base.OnLoad(e);
        }
        
        #endregion

        #region Public Methods

        public void DisplayError(string message)
        {
            try
            {
                //manage panel visibility
                this.GetApiDetailPanel().Visible = false;
                this.GetErrorPanel().Visible = true;

                //show error message
                this.GetErrorMessageLabel().Text = String.Format("An Error Occurred: {0}", message);
            }
            catch
            {
                Response.Write("An unexpected Error Occurred");
            }
        }

        #endregion

        #region Helper Functions

        public Panel GetApiDetailPanel()
        {
            return (Panel)Page.FindControl("ApiDetailPanel");
        }

        public Panel GetErrorPanel()
        {
            return (Panel)Page.FindControl("ErrorPanel");
        }

        private Label GetErrorMessageLabel()
        {
            return (Label)Page.FindControl("ErrorMessage");
        }

        private Literal GetInternalFlagLiteral()
        {
            return (Literal)Page.FindControl("InternalFlag");
        }

        #endregion
    }
}