using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Collections;

using System.IO;
using System.Reflection;
using System.Net.Mail;
using System.Net;

namespace CommonUtility
{
    public class Email
    {
        private static string DEVELOPERS_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["DEVELOPERS_EMAIL"]) == true ? "Irvine.developers@paysafe.com" : ConfigurationManager.AppSettings["DEVELOPERS_EMAIL"].ToString();
        private static string CS_EMAIL = string.IsNullOrEmpty(ConfigurationManager.AppSettings["CLIENT_SERVICE_EMAIL"]) == true ? "Clientservices@paysafe.com" : ConfigurationManager.AppSettings["CLIENT_SERVICE_EMAIL"].ToString();

        //public static bool SendEmail(string strSubject, string strBody, string strFrom, string strTo)
        //{
        //    try
        //    {

        //        MailMessage message = new MailMessage(strFrom, strTo, strSubject, strBody);
        //        message.IsBodyHtml = true;

        //        SmtpClient client = new SmtpClient(ConfigurationManager.AppSettings["SMTPServer"].ToString());
        //        client.Credentials = new System.Net.NetworkCredential(ConfigurationManager.AppSettings["SMTPUser"].ToString(), ConfigurationManager.AppSettings["SMTPPassword"].ToString());


        //        client.Send(message);

        //        return true;
        //    }
        //    catch (Exception exc)
        //    {
        //        return false;
        //    }
        //}

        public static bool SendEmail(string strSubject, string strBody, string strFrom, string strTo)
        {
            try
            {

                MailMessage message = new MailMessage();
                message.Priority = MailPriority.Normal;
                message.IsBodyHtml = true;

                // Recipients
                strTo = strTo.Replace(";", ",").Replace(":", ",");
                string[] recipients = strTo.Split(new char[] { ',' });

                foreach (string recipient in recipients)
                {
                    if (Util.IsValidEmail(recipient))
                        message.To.Add(recipient.Trim());
                }

                // Body
                message.Body = strBody;

                // Subject
                message.Subject = strSubject;

                // From
                if (strFrom == null || strFrom == string.Empty)
                    message.From = new MailAddress(DEVELOPERS_EMAIL, "Merchant Support");
                else
                {
                    message.From = new MailAddress(strFrom);
                }

                // Carbon copy
                //if (cc != null)
                //    foreach (string carboncopy in cc)
                //        message.CC.Add(carboncopy);

                // Blind copy
                //if (bcc != null)
                //    foreach (string blindcopy in bcc)
                //        message.Bcc.Add(blindcopy);

                // Attachments
                //if (attachments != null)
                //    foreach (object attachment in attachments)
                //        message.Attachments.Add(new Attachment(attachment.ToString()));


                //SmtpClient client = new SmtpClient("192.168.1.6");

                return SendEmail(message);
            }
            catch (Exception exc)
            {
                Logger.Log(exc);
                return false;
            }
        }

        public static bool SendEmail(string strSubject, string strBody, string strBodyHTML, string strFrom, string strTo, string strCC, string strBCC, Hashtable attachments)
        {
            try
            {

                MailMessage message = new MailMessage();
                message.Priority = MailPriority.Normal;
                message.IsBodyHtml = true;

                // Recipients
                if (!string.IsNullOrWhiteSpace(strTo))
                {
                    strTo = strTo.Replace(";", ",").Replace(":", ",");
                    string[] recipients = strTo.Split(new char[] { ',' });
                    foreach (string recipient in recipients)
                        if (recipient.Trim() != string.Empty)
                            message.To.Add(recipient.Trim());
                }
                // Body
                message.Body = strBodyHTML;

                // Subject
                message.Subject = strSubject;

                // From
                if (strFrom == null || strFrom == string.Empty)
                    message.From = new MailAddress(CS_EMAIL, "Merchant Support");
                else
                {
                    message.From = new MailAddress(strFrom);
                }

                // Carbon copy
                if (strCC != null)
                {
                    strCC = strCC.Replace(";", ",").Replace(":", ",");
                    string[] carboncopy = strCC.Split(new char[] { ',' });
                    foreach (string cc in carboncopy)
                        if (cc.Trim() != string.Empty)
                            message.CC.Add(cc);
                }

                //Blind copy
                if (strBCC != null)
                {
                    strBCC = strBCC.Replace(";", ",").Replace(":", ",");
                    string[] blindcopy = strBCC.Split(new char[] { ',' });
                    foreach (string bcc in blindcopy)
                        if (bcc.Trim() != string.Empty)
                            message.Bcc.Add(bcc);
                }


                // Attachments
                if (attachments != null)
                {
                    foreach (object a in attachments.Keys)
                    {
                        Stream s = new MemoryStream((byte[])attachments[a]);
                        message.Attachments.Add(new Attachment(s, a.ToString()));
                    }
                }
                return SendEmail(message);

            }
            catch (Exception exc)
            {
                Logger.Log(exc);
                return false;
            }
        }

        public static bool SendEmail(string strSubject, string strBody, AlternateView view, string strFrom, string strTo, string strCC, string strBCC, Hashtable attachments)
        {
            try
            {

                MailMessage message = new MailMessage();
                message.Priority = MailPriority.Normal;
                message.IsBodyHtml = true;

                // Recipients
                strTo = strTo.Replace(";", ",").Replace(":", ",");
                string[] recipients = strTo.Split(new char[] { ',' });
                foreach (string recipient in recipients)
                    if (recipient.Trim() != string.Empty)
                        message.To.Add(recipient.Trim());

                // Body
                //message.Body = strBodyHTML;
                message.AlternateViews.Add(view);

                // Subject
                message.Subject = strSubject;

                // From
                if (strFrom == null || strFrom == string.Empty)
                    message.From = new MailAddress(CS_EMAIL, "Merchant Support");
                else
                {
                    message.From = new MailAddress(strFrom);
                }

                // Carbon copy
                if (strCC != null)
                {
                    strCC = strCC.Replace(";", ",").Replace(":", ",");
                    string[] carboncopy = strCC.Split(new char[] { ',' });
                    foreach (string cc in carboncopy)
                        if (cc.Trim() != string.Empty)
                            message.CC.Add(cc);
                }

                //Blind copy
                if (strBCC != null)
                {
                    strBCC = strBCC.Replace(";", ",").Replace(":", ",");
                    string[] blindcopy = strBCC.Split(new char[] { ',' });
                    foreach (string bcc in blindcopy)
                        if (bcc.Trim() != string.Empty)
                            message.Bcc.Add(bcc);
                }


                // Attachments
                if (attachments != null)
                {
                    foreach (object a in attachments.Keys)
                    {
                        Stream s = new MemoryStream((byte[])attachments[a]);
                        message.Attachments.Add(new Attachment(s, a.ToString()));
                    }
                }

                return SendEmail(message);

            }
            catch (Exception exc)
            {
                Logger.Log(exc);
                return false;
            }
        }

        public static bool SendEmail(string strSubject, string strBody, string strBodyHTML, string strFrom, string strTo, string strCC, string strBCC, Attachment[] attachments)
        {
            try
            {

                MailMessage message = new MailMessage();
                message.Priority = MailPriority.Normal;
                message.IsBodyHtml = true;

                // Recipients
                strTo = strTo.Replace(";", ",").Replace(":", ",");
                string[] recipients = strTo.Split(new char[] { ',' });
                foreach (string recipient in recipients)
                    if (recipient.Trim() != string.Empty)
                        message.To.Add(recipient.Trim());

                // Body
                message.Body = strBodyHTML;

                // Subject
                message.Subject = strSubject;

                // From
                if (strFrom == null || strFrom == string.Empty)
                    message.From = new MailAddress(CS_EMAIL, "Merchant Support");
                else
                {
                    message.From = new MailAddress(strFrom);
                }

                // Carbon copy
                if (strCC != null)
                {
                    strCC = strCC.Replace(";", ",").Replace(":", ",");
                    string[] carboncopy = strCC.Split(new char[] { ',' });
                    foreach (string cc in carboncopy)
                        if (cc.Trim() != string.Empty)
                            message.CC.Add(cc);
                }

                //Blind copy
                if (strBCC != null)
                {
                    strBCC = strBCC.Replace(";", ",").Replace(":", ",");
                    string[] blindcopy = strBCC.Split(new char[] { ',' });
                    foreach (string bcc in blindcopy)
                        if (bcc.Trim() != string.Empty)
                            message.Bcc.Add(bcc);
                }


                // Attachments
                if (attachments != null)
                {
                    foreach (Attachment a in attachments)
                    {
                        message.Attachments.Add(a);
                    }
                }

                return SendEmail(message);
            }
            catch (Exception exc)
            {
                Logger.Log(exc);
                return false;
            }
        }

        /// <summary>
        /// returns the domain portion of an email address. ie: john@yahoo.com ->  yahoo.com
        /// </summary>
        /// <param name="email">email address must be valid.</param>
        /// <returns>returns empty string on fail, or domain on success.</returns>
        public static string GetDomainFromEmail(string email)
        {
            string ret = "";

            string[] arr = email.Split(new char[] { '@' });

            if (arr != null && arr.Length >= 2)
            {
                ret = arr[arr.Length - 1];
            }

            return ret;
        }

        //PXP-13908
        public static bool SendEmailBBVA(string strSubject, string strBody, string strBodyHTML, string strFrom, string strTo, string strCC, string strBCC, List<KeyValuePair<string, byte[]>> attachments)
        {
            try
            {

                MailMessage message = new MailMessage();
                message.Priority = MailPriority.Normal;
                message.IsBodyHtml = true;

                // Recipients
                strTo = strTo.Replace(";", ",").Replace(":", ",");
                string[] recipients = strTo.Split(new char[] { ',' });
                foreach (string recipient in recipients)
                    if (recipient.Trim() != string.Empty)
                        message.To.Add(recipient.Trim());

                // Body
                message.Body = strBodyHTML;

                // Subject
                message.Subject = strSubject;

                // From
                if (strFrom == null || strFrom == string.Empty)
                    message.From = new MailAddress(CS_EMAIL, "Merchant Support");
                else
                {
                    message.From = new MailAddress(strFrom);
                }

                // Carbon copy
                if (strCC != null)
                {
                    strCC = strCC.Replace(";", ",").Replace(":", ",");
                    string[] carboncopy = strCC.Split(new char[] { ',' });
                    foreach (string cc in carboncopy)
                        if (cc.Trim() != string.Empty)
                            message.CC.Add(cc);
                }

                //Blind copy
                if (strBCC != null)
                {
                    strBCC = strBCC.Replace(";", ",").Replace(":", ",");
                    string[] blindcopy = strBCC.Split(new char[] { ',' });
                    foreach (string bcc in blindcopy)
                        if (bcc.Trim() != string.Empty)
                            message.Bcc.Add(bcc);
                }


                // Attachments
                if (attachments != null)
                {
                    foreach (var a in attachments)
                    {
                        Stream s = new MemoryStream((byte[])a.Value);
                        message.Attachments.Add(new Attachment(s, a.Key.ToString()));
                    }
                }

                return SendEmail(message);
            }
            catch (Exception exc)
            {
                Logger.Log(exc);
                return false;
            }
        }


        /// <summary>
        /// One Method to send Email
        /// </summary>
        /// <param name="mailMessage"></param>
        /// <returns></returns>
        public static bool SendEmail(MailMessage mailMessage)
        {
            try
            {
                string host = ConfigurationManager.AppSettings["SMTPServer"];
                if (string.IsNullOrWhiteSpace(host))
                {
                    Logger.LogError("SMTPServer is not configured.");
                    return false;
                }

                int port = 25;
                int.TryParse(ConfigurationManager.AppSettings["SMTPPort"], out port);

                bool enableSsl = false;
                bool.TryParse(ConfigurationManager.AppSettings["SMTPEnableSSL"], out enableSsl);

                string user = ConfigurationManager.AppSettings["SMTPUser"];
                string password = ConfigurationManager.AppSettings["SMTPPassword"];

                using (var client = new SmtpClient(host, port))
                {
                    client.EnableSsl = enableSsl;

                    if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(password))
                    {
                        client.Credentials = new NetworkCredential(user, password);
                    }

                    client.Send(mailMessage);
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                return false;
            }
        }

    }
}



