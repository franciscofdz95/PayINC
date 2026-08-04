using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Text;
using Tsys.Sierra1081.Logging;

namespace Tsys.Sierra1081
{
    public class EmailService
    {
        public static string EMAIL_SUBJECT = "Tsys Settlement Exception";
        public static string EMAIL_SUBJECT_1 = "Tsys Settlement Batch";

        private static ILogging _ServiceLog = new TASLogging();

        /// <summary>
        /// send email using SMTP server
        /// </summary>
        /// <param name="strSubject"></param>
        /// <param name="strBody"></param>
        /// <param name="strFrom"></param>
        /// <param name="strTo"></param>
        /// <returns></returns>
        public static bool Email(string strSubject, string strBody, string strFrom, string strTo)
        {
            bool valid = false;

            try
            {
                //to do
                //need to update the email addresses
                if (string.IsNullOrEmpty(strFrom))
                    strFrom = "admin@merituspayment.com";

                if (string.IsNullOrEmpty(strTo))
                    strTo = "irvine.developers@paysafe.com";

                valid = SendEmail(strSubject, strBody, strFrom, strTo);
            }
            catch (Exception ex)
            {
                valid = false;
                _ServiceLog.ErrorFormat("An Exception [{0}] has occurred while sending email in Tsys Settlement process: {1}", ex.GetType().Name, ex.Message);
                _ServiceLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                Email("Tsys Settlement Exception during sending email.", ex, null, null);
            }

            return valid;
        }

        /// <summary>
        /// send exceptions to the user
        /// </summary>
        /// <param name="strSubject"></param>
        /// <param name="ex"></param>
        /// <param name="strFrom"></param>
        /// <param name="strTo"></param>
        /// <returns></returns>
        public static bool Email(string strSubject, Exception ex, string strFrom, string strTo)
        {
            bool valid = false;

            try
            {
                string strBody = "ERROR: " + ex.Message + "; STACKTRACE: " + ex.StackTrace;
                //to do
                //need to update the email addresses
                if (string.IsNullOrEmpty(strFrom))
                    strFrom = "admin@merituspayment.com";

                if (string.IsNullOrEmpty(strTo))
                    strTo = "irvine.developers@paysafe.com";

                valid = SendEmail(strSubject, strBody, strFrom, strTo);
            }
            catch (Exception ex1)
            {
                valid = false;

                _ServiceLog.ErrorFormat("An Exception [{0}] has occurred while sending email in Tsys Settlement process: {1}", ex1.GetType().Name, ex1.Message);
                _ServiceLog.ErrorFormat("Stack Trace: {0}", ex1.StackTrace);

                Email("Tsys Settlement Exception during sending email.", ex1, null, null);
            }

            return valid;
        }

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
                message.Body = strBody;

                // Subject
                message.Subject = strSubject;

                // From
                if (strFrom == null || strFrom == string.Empty)
                    message.From = new MailAddress("irvine.developers@paysafe.com", "Merchant Support");
                else
                {
                    message.From = new MailAddress(strFrom);
                }

                //SmtpClient client = new SmtpClient("192.168.1.6");
                SmtpClient client = new SmtpClient(ConfigurationManager.AppSettings["SMTPServer"].ToString());

                string user = ConfigurationManager.AppSettings["SMTPUser"].ToString();
                if (user != string.Empty)
                    client.Credentials = new System.Net.NetworkCredential(user, ConfigurationManager.AppSettings["SMTPPassword"].ToString());

                string port = ConfigurationManager.AppSettings["SMTPPort"].ToString();
                if (port != string.Empty)
                    client.Port = Convert.ToInt32(port);

                client.Send(message);

                client = null;
                message = null;
                return true;
            }
            catch (Exception exc)
            {
                return false;
            }
        }
    }
}
