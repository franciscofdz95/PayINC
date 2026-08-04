using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Collections;

using System.IO;
using System.Reflection;
using System.Net.Mail;


namespace PaymentXP.BusinessObjects.FDR

{
    public class FDREmail
    {
        /// <summary>
        /// Fady Massoud
        /// 11-30-2020 
        /// PXP-15356 Add Server name to Nashville alerts SMS/Email
        /// </summary>
        public static string HostName { get { string _return = string.Empty; try { _return = System.Net.Dns.GetHostName(); } catch { } return _return + " - "; } }

        public static bool SendEmail(string strSubject, string strBody, string strFrom, string strTo)
        {
            try
            {

                MailMessage message = new MailMessage();
                message.Priority = MailPriority.Normal;
                message.IsBodyHtml = true;

                // Recipients
                strTo = strTo.Replace(";", ",").Replace(":", ",");
                string[] recipients = strTo.Split(new char[] { ';' });
                foreach (string recipient in recipients)
                    message.To.Add(recipient);

                // Body
                message.Body = HostName + strBody;

                // Subject
                message.Subject = HostName + strSubject;

                // From
                if (strFrom == null || strFrom == string.Empty)
                {
                    message.From = new MailAddress(Constants.DEVELOPERS_EMAIL, "Merchant Support");
                }
                else
                {
                    message.From = new MailAddress(strFrom);
                }

                FDRLogger.LogEvent("FDR retrieving SMTP server......");

                //SmtpClient client = new SmtpClient("192.168.1.6");
                SmtpClient client = new SmtpClient(ConfigurationManager.AppSettings["SMTPServer"].ToString());
                
                FDRLogger.LogEvent("FDR retrieving SMTP user......");

                string user = ConfigurationManager.AppSettings["SMTPUser"].ToString();
                if (user != string.Empty)
                    client.Credentials = new System.Net.NetworkCredential(user, ConfigurationManager.AppSettings["SMTPPassword"].ToString());

                FDRLogger.LogEvent("FDR retrieving SMTP port......");

                string port = ConfigurationManager.AppSettings["SMTPPort"].ToString();
                if (port != string.Empty)
                    client.Port = Convert.ToInt32(port);

                //client.UseDefaultCredentials = true;
                //client.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
                client.SendAsync(message, "");

                FDRLogger.LogEvent("Email sent!");

                client = null;
                message = null;

                return true;
            }
            catch (Exception exc)
            {
                FDRLogger.LogEvent("An Exception has occurred in FDR Email Notication: " + exc.Message);
                FDRLogger.LogEvent("Stack Trace: " + exc.StackTrace);
                return false;
            }
        }

    }
}
