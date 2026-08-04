using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonUtility
{
    public enum BootstrapAlertType
    {
        None = 0,
        Primary = 1,
        Secondary = 2,
        Success = 3,
        Danger = 4,
        Warning = 5,
        Info = 6,
        Light = 7,
        Dark = 8
    }

    public class BootstrapAlert
    {
        public BootstrapAlertType AlertType = BootstrapAlertType.None;
        public string MessageTxt = String.Empty;
        public bool Dismissable = false;
        public bool AutoDismiss = false;
        //time in milliseconds
        public string DismissTime = String.Empty;
    }
    public static class ErrorAlert
    {
        /// <summary>
        /// Get Alert CSS Style For Bootstrap Alert Type
        /// </summary>
        /// <param name="AlertType"></param>
        /// <returns></returns>
        private static string GetBootstrapCssStyle(BootstrapAlertType AlertType, bool Dismissable)
        {
            string _return = "alert ";
            switch (AlertType)
            {
                case BootstrapAlertType.None:
                    _return += ""; break;
                case BootstrapAlertType.Primary:
                    _return += "alert-primary"; break;
                case BootstrapAlertType.Secondary:
                    _return += "alert-secondary"; break;
                case BootstrapAlertType.Success:
                    _return += "alert-success"; break;
                case BootstrapAlertType.Danger:
                    _return += "alert-danger"; break;
                case BootstrapAlertType.Warning:
                    _return += "alert-warning"; break;
                case BootstrapAlertType.Info:
                    _return += "alert-info"; break;
                case BootstrapAlertType.Light:
                    _return += "alert-light"; break;
                case BootstrapAlertType.Dark:
                    _return += "alert-dark"; break;
                default:
                    _return += ""; break;
            }
            _return += (Dismissable == true) ? " alert-dismissible fade show " : "";
            return _return;
        }

        /// <summary>
        /// Get Alert Title For The Alert Text
        /// </summary>
        /// <param name="AlertType"></param>
        /// <returns></returns>
        private static string GetBootstrapTitle(BootstrapAlertType AlertType)
        {
            switch (AlertType)
            {
                case BootstrapAlertType.Success:
                    return "Success";
                case BootstrapAlertType.Danger:
                    return "Error";
                case BootstrapAlertType.Warning:
                    return "Warning";
                //case BootstrapAlertType.Info:
                //case BootstrapAlertType.None:
                //case BootstrapAlertType.Primary:
                //case BootstrapAlertType.Secondary:
                //case BootstrapAlertType.Light:
                //case BootstrapAlertType.Dark:
                //    return "Info";
                default:
                    return "Info";
            }
        }



        /// <summary>
        /// Injecting Dynamic Labels with Alerts Inside ASP Panel
        /// </summary>
        /// <param name="Pnl"></param>
        /// <param name="AlertList"></param>
        public static void BootstrapAlert(System.Web.UI.WebControls.Panel Pnl, List<BootstrapAlert> AlertList)
        {
            int i = 0;
            //sets the message and the type of alert, than displays the message
            if ((!Pnl.Page.IsPostBack || Pnl.Page.IsPostBack) && (AlertList.Count == 0))
                Pnl.Visible = false;
            else
            {
                Pnl.Visible = true;
                Pnl.CssClass = "alert";
                Pnl.Attributes.Add("role", "alert");

                foreach (BootstrapAlert Alert in AlertList)
                {
                    System.Web.UI.WebControls.Label Label = new System.Web.UI.WebControls.Label();

                    Label.ID = "lbl" + (i++);
                    Label.Visible = true;
                    Label.CssClass = GetBootstrapCssStyle(Alert.AlertType, Alert.Dismissable);
                    Label.Attributes.Add("role", "alert");

                    if (Alert.AutoDismiss)
                        Label.Attributes.Add("data-auto-dismiss", String.IsNullOrEmpty(Alert.DismissTime) ? "5000" : Alert.DismissTime);

                    if (Alert.Dismissable == true)
                    {
                        Label.Text = "<button type='button' class='close' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button>";
                    }
                    Label.Text += "<Strong> " + GetBootstrapTitle(Alert.AlertType) + "! </Strong> " + Alert.MessageTxt;

                    Pnl.Controls.Add(Label);
                }
            }

        }
    }
}
