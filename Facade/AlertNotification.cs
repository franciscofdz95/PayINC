using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data;
using System.Web;
using System.Net.Mail;
using CommonUtility;
using System.Net.Mime;
using System.IO;
using System.Net;
using PaymentXP.BusinessObjects.Notify;
using System.Configuration;

namespace PaymentXP.Facade
{
    public class AlertNotification
    {

        public static void SendApplicationEmail(MerchantApp app, string OrigStatus, string userName)
        {
            string AgentEmail = string.Empty;
            string AlertNote = string.Empty;
            string AlertTypeName = string.Empty;
            string From = string.Empty;
            string PrivateLabelUID = "";
            string AlertType = "";
            string bccEmailAddress = string.Empty;
            string ccEmailAddress = string.Empty;
            string user = app.UserUpdated;
            string AlertName = string.Empty;


            AgentAlerts objAlerts = null;
            bool send = false;
            string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
            AlertNotification obj = new AlertNotification();

            if (app.PLEnabled)
            {
                CompanyName = app.PLCompanyName;
                PrivateLabelUID = app.PrivateLabelUID;
            }

            app.AgentAlerts = DataAccess.DataAgentDao.LoadAgentAlerts(app.AgentID);

            if (app.AgentAlerts.TryGetValue(Alerts.StatusNotification.GetHashCode(), out objAlerts) && objAlerts.Checked)
            {
                AgentEmail = objAlerts.EmailTo + ";";
            }

            switch (app.StatusUID.ToUpper())
            {
                case Constants.QUEUESTATUS_SS_RECEIVED:

                    //use id 13
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_SS_RECEIVED) //Received Status
                    {
                        AlertNote = "This is to inform you that your application has been received. If received before 12 p.m.(PST) you will have an update today. If the application has been received after 12 p.m.(PST) then you will have an update before 4 p.m.(PST) tomorrow.";
                        AlertTypeName = " - Application Received";
                        AlertType = " - <b><u>Received</u></b>";
                        From = Constants.APPLICATION_EMAIL;
                        ccEmailAddress = app.PrimaryContactEmail + ";";
                        send = true;
                        user = app.UserCreated;
                        AlertName = objAlerts.Name + AlertType;
                    }

                    break;

                case Constants.QUEUESTATUS_CU_APPROVED: //Approved

                    //use 16
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_APPROVED) //Approved Status
                    {
                        From = Constants.CREDIT_UNDERWRITING_EMAIL;
                        StringBuilder sb1 = new StringBuilder();

                        if (app.ConditionalApproval)
                        {
                            //Thank you for choosing Meritus Payment Solutions. This is to inform you that this account has been Conditionally Approved. The following pending conditions are required to be submitted by
                            AlertNote = "This is to inform you that this account has been Conditionally Approved. The following pending conditions are required to be submitted by " + app.ConditionalDueDate.ToShortDateString() + " :";

                            IList<UWConditions> conditions = DataAccess.DataMerchantAppDao.GetUWConditionsList(app.MerchantAppUID);

                            sb1.Append("<p><ul>");
                            foreach (UWConditions condition in conditions)
                            {
                                if (condition.NeedInfo && condition.ReceivedInfo == false)
                                {
                                    sb1.Append("<li><span style='font-size:10.0pt;font-family:Verdana;'>" + condition.ConditionName + "</span>");
                                    //Niranjan:- PXP-4256 Condition Description should not be editable.
                                    if (!string.IsNullOrWhiteSpace(condition.Comments.Trim()))
                                        sb1.Append("<ul><li><span style='font-size:10.0pt;font-family:Verdana;'>" + condition.Comments + "</span></li></ul>");
                                    sb1.Append("</li>");
                                }
                            }

                            sb1.Append("</ul></li></p>");

                            AlertNote += sb1.ToString();
                            AlertNote += "<br>The file is in the next stage of the application process: Application Boarding.";//will now be sent to Boarding and then to Deployment to set up.";
                            AlertTypeName = " - Conditional Approval";
                            AlertType = " - <b><u>Conditional Approval</u></b>";
                            AlertName = objAlerts.Name + AlertType;
                        }
                        else
                        {
                            //AlertNote = "This is to inform you that this account has been approved. The file will now be sent to Boarding and then to Deployment to set up.";
                            AlertTypeName = " - Application Approved";
                            AlertNote = "This is to inform you that your application has been approved and is in the next stage of the application process: Application Boarding.";
                            AlertType = " - <b><u>Approved</u></b>";
                            AlertName = objAlerts.Name + AlertType;
                        }

                        ccEmailAddress = app.PrimaryContactEmail;
                        send = true;

                        Underwriting objUW = DataAccess.DataUnderwritingDao.LoadMerchantUWNotes(app.MerchantAppUID);

                        if (objUW != null)
                        {

                            string to = Constants.RISK_EMAIL;
                            string note = string.Empty;

                            if (app.Brand == MerchantBrand.Optimal)
                            {
                                to = Constants.RISK_EMAIL_OPTIMAL;
                            }

                            if (objUW.DivertUponBoarding.ToUpper() == "TRUE")
                            {
                                note = "This is to inform you that this account has been approved and will be diverted upon boarding. ";

                                //Chandra: for PXP-3293, removed CU team email from CC and
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendUWAlertNotification(true, From, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, ResourceService.AppResources["PaysafeWestProductOwner"] + ";", note, " - Approved and Diverted Upon Boarding", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL);
                            }

                            if (objUW.NotifyRiskDept)
                            {
                                note = "This is to inform you that this account has been approved and possible additional Risk monitoring may be required. Please review with Underwriting, as needed. The file will now be sent to Boarding and then to Deployment to set up.";

                                //Chandra: for PXP-3293, add credit team email as BCC
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendUWAlertNotification(true, From, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, ResourceService.AppResources["PaysafeWestProductOwner"] + ";", note, " - Application Approved", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL);
                            }

                            if (objUW.FlagsOffUponBoarding.ToUpper() == "TRUE")
                            {
                                note = "This is to inform you that this account has been approved and processing flags will be off upon boarding.";

                                //Chandra: for PXP-3293, add credit team email as BCC
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendUWAlertNotification(true, From, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, ResourceService.AppResources["PaysafeWestProductOwner"] + ";", note, " - Approved and Processing Flags Off Upon Boarding", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL);
                            }
                        }
                    }

                    break;

                case Constants.QUEUESTATUS_CU_DECLINED:

                    //use 17
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_DECLINED) //Declined Status
                    {
                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_DECLINED, app.MerchantAppUID);

                        From = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;
                        AlertNote = "This application has been declined. Please see below for additional details.";// "This account was declined. Please review the comments below.";

                        if (dt.Rows.Count > 0)
                        {
                            AlertNote += "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra:For PXP-3293, removed CU team email from CC and added as BCC.
                            //AgentEmail += ";" + Constants.CREDIT_UNDERWRITING_EMAIL;
                        }

                        AlertTypeName = " - Application Declined";
                        AlertType = " - <b><u>Declined</u></b>";
                        ccEmailAddress = app.PrimaryContactEmail + ";";
                        //Chandra:For PXP-3293, removed CU team email from CC and added as BCC.
                        bccEmailAddress = Constants.CREDIT_UNDERWRITING_EMAIL + ";";
                        send = true;
                        AlertName = objAlerts.Name + AlertType;
                    }

                    break;

                case Constants.QUEUESTATUS_CU_WITHDRAWN:

                    //use 15
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_WITHDRAWN) //Withdrawn Status
                    {
                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_WITHDRAWN, app.MerchantAppUID);

                        From = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;
                        AlertNote = "This application has been withdrawn. Please see below for additional details.";

                        if (dt.Rows.Count > 0)
                        {
                            AlertNote += "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                            //AgentEmail += ";" + Constants.CREDIT_UNDERWRITING_EMAIL;
                        }

                        AlertTypeName = " - Application Withdrawn";
                        AlertType = " - <b><u>Withdrawn</u></b>";
                        ccEmailAddress = app.PrimaryContactEmail + ";";
                        //Chandra:For PXP-3293, removed CU team email from CC and added as BCC.
                        bccEmailAddress = Constants.CREDIT_UNDERWRITING_EMAIL + ";";
                        send = true;
                        AlertName = objAlerts.Name + AlertType;
                    }

                    break;

                case Constants.QUEUESTATUS_MS_CANCELLATION:

                    //use 20
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_MS_CANCELLATION) //Closed Status
                    {
                        if (app.AgentAlerts.TryGetValue(Alerts.ClosedAccount.GetHashCode(), out objAlerts) && objAlerts.Checked)
                            AgentEmail = objAlerts.EmailTo;
                        else
                            AgentEmail = "";

                        From = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;
                        AlertNote = "This is to notify you that this merchant's account is now closed.";

                        if (!string.IsNullOrWhiteSpace(app.MerchantClosureCode))
                            AlertNote = "<br><br>Reason for closure:" + app.MerchantClosureCode + "<br>";

                        ccEmailAddress = app.PrimaryContactEmail + ";";
                        AlertTypeName = " - Closed Account";
                        AlertType = "<b><u>Closed Account</u></b>";
                        send = true;
                        AlertName = AlertType;

                        User firstTeamRep = DataMerchantApp.GetInstance().GetMerchantUser(app.MerchantAppUID, Constants.ROLE_FIRSTTEAM);
                        if (firstTeamRep != null)
                        {
                            bccEmailAddress += firstTeamRep.Email;
                        }
                    }

                    break;

                case Constants.QUEUESTATUS_CU_IN_REVIEW:

                    //use 14
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_IN_REVIEW)
                    {
                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_IN_REVIEW, app.MerchantAppUID);

                        From = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;
                        //AlertNote = "Underwriting needs more time to review the account and an update will be forthcoming before 3 p.m.(PST) tomorrow. Please review the comments below.";
                        AlertNote = "Underwriting requires additional time to review your application. An update will be provided before 3 p.m. (PST) tomorrow. Please see below for additional details.";
                        if (dt.Rows.Count > 0)
                        {
                            AlertNote += "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                            //AgentEmail += ";" + Constants.CREDIT_UNDERWRITING_EMAIL;
                        }

                        AlertTypeName = " - Application Under Further Review";
                        AlertType = " - <b><u>Under Further Review</u></b>";
                        ccEmailAddress = app.PrimaryContactEmail + ";";
                        //Chandra: for PXP-3293, add credit team email as BCC
                        bccEmailAddress = Constants.CREDIT_UNDERWRITING_EMAIL + ";";
                        send = true;
                        AlertName = objAlerts.Name + AlertType;
                    }

                    break;


                case Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL:

                    //use 19
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL) //CS welcome call
                    {
                        From = Constants.CLIENT_SERVICE_EMAIL;
                        AlertNote = "Merchant Support has conducted a welcome call for this merchant account.";// "A Welcome call has been conducted for this account.";
                        AlertTypeName = " - Welcome Call Conducted";
                        AlertType = " - <b><u>Welcome Call Conducted</u></b>";
                        ccEmailAddress = app.PrimaryContactEmail;
                        send = true;
                    }

                    break;

                case Constants.QUEUESTATUS_MS_RECEIVED:
                    //use 18
                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_MS_RECEIVED) //CS Received
                    {
                        From = Constants.CLIENT_SERVICE_EMAIL;
                        AlertNote = "This is to notify you that your merchant account has successfully been deployed.";// "This is to notify you that this merchant account has successfully completed Deployment.";
                        AlertTypeName = " - Deployed";//Deployment Completed";
                        AlertType = " - <b><u>Deployed</u></b>";
                        send = true;
                        ccEmailAddress = app.PrimaryContactEmail;
                        AlertName = objAlerts.Name + AlertType;
                    }

                    break;
            }
            
            if (send)
                SendAlertNotification(
                                    true,
                                    Constants.RELATIONSHIP_MANAGEMENT_EMAIL,
                                    app.MerchantAppUID,
                                    app.BusinessDBAName,
                                    app.BusinessLegalName,
                                    AlertName,
                                    AgentEmail,
                                    "",
                                    AlertNote,
                                    AlertTypeName,
                                    null,
                                    user,
                                    PrivateLabelUID,
                                    app.AgentDBA,
                                    app.Bank,
                                    bccEmailAddress,
                                    (int)Alerts.StatusNotification
                                    );
        }

        public static void SendUWAlertNotification(bool IncludeDBA,
                                    string From,
                                    string MerchantAppUID,
                                    string MerchantName,
                                    string LegalName,
                                    string AlertName,
                                    string Email,
                                    string CC,
                                    string Note,
                                    string AlertTypeName,
                                    string AgentUID,
                                    string UserName,
                                    string PrivateLabelUID,
                                    string AgentDBA,
                                    string Bank,
                                    string Bcc = "",
                                    int AlertID = 0)
        {
            if (Bcc.Length > 0)
            {
                Bcc = "," + Bcc;
            }


            StringBuilder sb = new StringBuilder();
            string com = ResourceService.AppResources["MeritusCompanyName"];
            string AgentUrl = Constants.APEX_URL + "/"; ;
            
            string phone = "888.869.0469";

            //Includes DBA name in the subject
            if (IncludeDBA)
                com = com + "Notification: " + MerchantName + AlertTypeName;

            sb.Append("<p><b><span style='font-size:11.0pt;font-family:Century Gothic;'>DATE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + DateTime.Today.ToString("MM/dd/yyyy") + "</span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>ALERT TYPE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + AlertName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>LEGAL NAME:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + LegalName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>MERCHANT DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + MerchantName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>BANK:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + Bank + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>PARTNER DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + AgentDBA + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<div style='font-size:11.0pt;font-family:Century Gothic;'> " + Note + "</div><br><br>");
            sb.Append("<p><span style='font-size:11.0pt;font-family:Century Gothic;'>Thank you for choosing Zeus.</span><br><br>");
            sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. Do not respond to this email. For more information regarding this alert call Sales Support at " + phone + ". Please visit <a href='" + AgentUrl + "'>" + AgentUrl + "</a> to view your current alert settings or to make any adjustments.</div>");

            StringBuilder subject = new StringBuilder();
            subject.Append(com);

            MerchantFacade.SendEmail(subject.ToString(), Note, sb.ToString(), From, Email, CC, Bcc, new Hashtable(), MerchantAppUID, UserName, AgentUID);
        }

        public static void SendApplicationNotification(MerchantApp app, string OrigStatus, string userName, ePortals Portal = 0)
        {
            string note = string.Empty;
            string from = string.Empty;
            string user = app.UserUpdated;
            DateTime? _copyConditionalDueDate = null;

            AlertNotification obj = new AlertNotification();
            AgentNotification notification = null;

            switch (app.StatusUID.ToUpper())
            {
                case Constants.QUEUESTATUS_SS_RECEIVED:

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_SS_RECEIVED) //Received Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationReceived, app.PrivateLabelUID);
                        from = Constants.APPLICATION_EMAIL;
                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;
                        user = app.UserCreated;
                    }

                    break;

                case Constants.QUEUESTATUS_CU_APPROVED: //Approved

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_APPROVED) //Approved Status
                    {
                        from = Constants.CREDIT_UNDERWRITING_EMAIL;

                        if (app.ConditionalApproval)
                        {
                            //DM-6590 raulvazquez 
                            if (app.ConditionalDueDate != null)
                            {
                                _copyConditionalDueDate = app.ConditionalDueDate;
                                app.ConditionalDueDate = new DateTime(app.ConditionalDueDate.Date.Year, app.ConditionalDueDate.Date.Month, app.ConditionalDueDate.Date.Day, 23, 59, 59);
                            }
                            notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationConditionalApprove, app.PrivateLabelUID);
                            notification.AddCCRecipient(app.PrimaryContactEmail);
                            //Chandra: for PXP-3293, add credit team email as BCC
                            notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                            notification.Enabled = true;

                            IList<UWConditions> conditions = DataAccess.DataMerchantAppDao.GetUWConditionsList(app.MerchantAppUID);

                            StringBuilder sb1 = new StringBuilder();
                            sb1.Append("<p><ul>");

                            foreach (UWConditions condition in conditions)
                            {
                                if (condition.NeedInfo && condition.ReceivedInfo == false)
                                {
                                    sb1.Append("<li><span style='font-size:10.0pt;font-family:Verdana;'>" + condition.ConditionName + "</span>");
                                    //Niranjan:- PXP-4256 Condition Description should not be editable.
                                    if (!string.IsNullOrWhiteSpace(condition.Comments))
                                        sb1.Append("<ul><li><span style='font-size:10.0pt;font-family:Verdana;'>" + condition.Comments + "</span></li></ul>");
                                    sb1.Append("</li>");
                                }
                            }

                            sb1.Append("</ul></li></p>");

                            note = sb1.ToString();
                        }
                        else
                        {
                            notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationApproved, app.PrivateLabelUID);
                            notification.AddCCRecipient(app.PrimaryContactEmail);
                            //Chandra: for PXP-3293, add credit team email as BCC
                            notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                            notification.Enabled = true;
                        }

                        Underwriting objUW = DataAccess.DataUnderwritingDao.LoadMerchantUWNotes(app.MerchantAppUID);

                        if (objUW != null)
                        {
                            string to = Constants.RISK_EMAIL;
                            string alertNote = string.Empty;

                            if (app.Brand == MerchantBrand.Optimal)
                            {
                                to = Constants.RISK_EMAIL_OPTIMAL;
                            }

                            if (objUW.DivertUponBoarding.ToUpper() == "TRUE")
                            {
                                alertNote = "This is to inform you that this account has been approved and will be diverted upon boarding. ";

                                //Chandra: for PXP-3293, add credit team email as BCC
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendAlertNotification(true, from, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, "", alertNote, " - Approved and Diverted Upon Boarding", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL + ";");
                            }

                            if (objUW.NotifyRiskDept)
                            {
                                alertNote = "This is to inform you that this account has been approved and possible additional Risk monitoring may be required. Please review with Underwriting, as needed. The file will now be sent to Operations and then to Deployment to set up.";

                                //Chandra: for PXP-3293, add credit team email as BCC
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendAlertNotification(true, from, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, "", alertNote, " - Application Approved", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL + ";");
                            }

                            if (objUW.FlagsOffUponBoarding.ToUpper() == "TRUE")
                            {
                                alertNote = "This is to inform you that this account has been approved and processing flags will be off upon boarding.";

                                //Chandra: for PXP-3293, add credit team email as BCC
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendAlertNotification(true, from, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, "", alertNote, " - Approved and Processing Flags Off Upon Boarding", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL + ";");
                            }
                        }
                    }

                    break;

                case Constants.QUEUESTATUS_CU_DECLINED:

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_DECLINED) //Declined Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationDeclined, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_DECLINED, app.MerchantAppUID);

                        if (dt.Rows.Count > 0)
                        {
                            note = "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                            //notification.AddRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        }

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        //Chandra: for PXP-3293, add credit team email as BCC
                        notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        notification.Enabled = true;
                    }

                    break;

                case Constants.QUEUESTATUS_CU_WITHDRAWN:

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_WITHDRAWN) //Withdrawn Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationWithdrawn, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_WITHDRAWN, app.MerchantAppUID);

                        if (dt.Rows.Count > 0)
                        {
                            note = "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                           // notification.AddRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        }

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        //Chandra: for PXP-3293, add credit team email as BCC
                        notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        notification.Enabled = true;
                    }

                    break;

                case Constants.QUEUESTATUS_MS_CANCELLATION:

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_MS_CANCELLATION) //Closed Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.AccountClosed, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        if (!string.IsNullOrWhiteSpace(app.MerchantClosureCode))
                            note = "<br><br><b>Reason For Closure:</b> " + app.MerchantClosureCode + "<br>";    //PXP-15423

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;

                        User firstTeamRep = DataMerchantApp.GetInstance().GetMerchantUser(app.MerchantAppUID, Constants.ROLE_FIRSTTEAM);

                        if (firstTeamRep != null)
                        {
                            notification.AddBccRecipient(firstTeamRep.Email);
                        }
                    }

                    break;

                case Constants.QUEUESTATUS_CU_IN_REVIEW:

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_CU_IN_REVIEW)
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationReview, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_IN_REVIEW, app.MerchantAppUID);

                        if (dt.Rows.Count > 0)
                        {
                            note = "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                            //notification.AddRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        }

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        //Chandra: for PXP-3293, add credit team email as BCC
                        notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        notification.Enabled = true;
                    }

                    break;


                case Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL:

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL) //CS welcome call
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.WelcomeCallConducted, app.PrivateLabelUID);
                        from = Constants.CLIENT_SERVICE_EMAIL;
                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;
                    }

                    break;

                case Constants.QUEUESTATUS_MS_RECEIVED:

                    if (OrigStatus.ToUpper() != Constants.QUEUESTATUS_MS_RECEIVED) //CS Received
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationCSReceived, app.PrivateLabelUID);
                        from = Constants.CLIENT_SERVICE_EMAIL;
                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;
                    }

                    break;
            }

            if (notification != null && notification.Enabled)
            {

                notification.UserName = user;
                SendAgentAlertNotification(notification, app, from, "", "", note, "", false, Portal);
                //DM-6590 raulvazquez
                if (_copyConditionalDueDate.HasValue)
                {
                    app.ConditionalDueDate = _copyConditionalDueDate.Value;
                }
            }
        }

        private DataTable GetMerchantNote(string status, string merchantappuid)
        {
            Hashtable prms = new Hashtable();
            string type = string.Empty;

            if (status == Constants.QUEUESTATUS_CU_DECLINED)
                type = "Underwriting - Declined";
            else if (status == Constants.QUEUESTATUS_CU_IN_REVIEW)
                type = "Underwriting - InReview";
            else if (status == Constants.QUEUESTATUS_CU_WITHDRAWN)
                type = "Underwriting - Withdrawn";

            prms.Add("@PageSize", 1);
            prms.Add("@SortOrder", "DateCreated");
            prms.Add("@SortDirection", 1);
            prms.Add("@MerchantAppUID", merchantappuid);
            prms.Add("@Subject", type);

            DataTable dt = DataMerchantApp.GetMerchantNotesPaging(prms, 1, 1);

            return dt;
        }

        public static void SendAlertNotification(
                                    bool IncludeDBA,
                                    string From,
                                    string MerchantAppUID,
                                    string MerchantName,
                                    string LegalName,
                                    string AlertName,
                                    string Email,
                                    string CC,
                                    string Note,
                                    string AlertTypeName,
                                    string AgentUID,
                                    string UserName,
                                    string PrivateLabelUID,
                                    string AgentDBA,
                                    string Bank,
                                    string Bcc = "",
                                    int AlertID = 0
                                    )
        {
            if (Bcc.Length > 0)
            {
                Bcc = "," + Bcc;
            }


            StringBuilder sb = new StringBuilder();
            string com = ResourceService.AppResources["MeritusCompanyName"];
            string AgentUrl = Constants.APEX_URL;
            string phone = "888.869.0469";
            string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
            string image = Constants.APPXP_PAYSAFE_BANNER_HEADER;
            
            Guid guid;
            if ((!String.IsNullOrWhiteSpace(PrivateLabelUID)) && (Guid.TryParse(PrivateLabelUID, out guid)))
            {
                com = string.Empty;
                PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(PrivateLabelUID);
                CompanyName = objPrivateLabel.PLCompanyName;
                AgentUrl = objPrivateLabel.AgentPortalUrl;
                phone = objPrivateLabel.PLPhone;
                From = objPrivateLabel.PLEmail;
                if (!string.IsNullOrWhiteSpace(objPrivateLabel.PLHeaderLogo))
                    image = ConfigurationManager.AppSettings["template_dir_url"] + objPrivateLabel.PLHeaderLogo;
                else
                    image = string.Empty;
            }


            //Includes DBA name in the subject
            if (IncludeDBA)
                com = com + "Notification: " + MerchantName + AlertTypeName;

            if (!string.IsNullOrWhiteSpace(image))
                sb.Append("<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'><img src='" + image + "' alt='' /></span><br><br>");
            else
                sb.Append("<span style='color:#024c8b;font-size:22.0pt;font-family:Century Gothic;'>" + CompanyName + "</span><br><br>");

            sb.Append("<p><b><span style='font-size:11.0pt;font-family:Century Gothic;'>DATE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + DateTime.Today.ToString("MM/dd/yyyy") + "</span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>ALERT TYPE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + AlertName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>LEGAL NAME:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + LegalName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>MERCHANT DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + MerchantName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>BANK:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + Bank + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic;'>PARTNER DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + AgentDBA + "</span><span style='color:#1F497D'></span><br><br><br>");
            sb.Append("<div style='font-size:11.0pt;font-family:Century Gothic;'> " + Note + "</div><br><br>");
            sb.Append("<p><span style='font-size:11.0pt;font-family:Century Gothic;'>Thank you for choosing " + CompanyName + ".</span><br><br>");
            sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. Do not respond to this email. For more information regarding this alert call Sales Support at " + phone + ". Please visit <a href='" + AgentUrl + "'>" + AgentUrl + "</a> to view your current alert settings or to make any adjustments.</div>");

            StringBuilder subject = new StringBuilder();
            subject.Append(com);

            MerchantFacade.SendEmail(subject.ToString(), Note, sb.ToString(), From, Email, CC, ResourceService.AppResources["PaysafeWestProductOwner"] + ";" + Bcc, new Hashtable(), MerchantAppUID, UserName, AgentUID);

        }


        public static void SendAgentAlertNotification(AgentNotification notification, MerchantApp app, string from, string cc, string alertName, string note, string alertTypeName, bool sendDevelopers = true, ePortals Portal = 0)
        {
            string company = ResourceService.AppResources["MeritusCompanyName"] + " ";

            if (Portal == ePortals.ZEUS)
            { 
                if (!string.IsNullOrWhiteSpace(app.PrimaryContactEmail) && !notification.ToAddresses.Contains(app.PrimaryContactEmail))
                    notification.AddRecipient(app.PrimaryContactEmail);

                if (!notification.CCAddresses.Contains(Constants.AGENT_SUPPORT_EMAIL))
                    notification.AddCCRecipient(Constants.AGENT_SUPPORT_EMAIL);            
            }

            notification.AddCCRecipient(cc);

            //add bcc receipients except for developers Remove Developers email from status email jobs using the name of the status //Emanuel
            if (sendDevelopers)
                notification.AddBccRecipient(ResourceService.AppResources["PaysafeWestProductOwner"] + ";") ; //"Irvine.developers@paysafe.com" string



            notification.SetMessageParameter("ImagePath", ConfigurationManager.AppSettings["template_dir_url"]);

            Guid guid;
            if ((!String.IsNullOrWhiteSpace(app.PrivateLabelUID)) && (Guid.TryParse(app.PrivateLabelUID, out guid)))
            {
                if (!string.IsNullOrWhiteSpace(notification.PrivateLabel.PLLogo))
                {
                    notification.SetMessageParameter("CompanyHeader", ConfigurationManager.AppSettings["template_dir_url"] + notification.PrivateLabel.PLLogo);
                }
                else
                    notification.PrivateLabel.PLLogo = string.Empty;

                company = "";

                if (CommonUtility.Util.IsValidEmail(notification.PrivateLabel.PLEmail))
                    notification.FromAddress = notification.PrivateLabel.PLEmail;
                else
                    notification.FromAddress = from;
            }
            else
            {
                notification.FromAddress = from;

                //Setting this to null because we want to overload the logo 
                //which is set from GetDefaultPrivateLable method.
                notification.PrivateLabel.PLHeaderLogo = null;

                if (notification.Brand == MerchantBrand.Optimal && string.IsNullOrWhiteSpace(app.PrivateLabelUID))
                {
                    //Set CompanyHeader and CompanyFooter
                    notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["OptimalLogoUrl"]);
                    notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["OptimalWebsite"]));
                    notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["OptimalFacebookUrl"]);
                    notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["OptimalLinkedInUrl"]);
                    notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["OptimalTwitterUrl"]);

                    //override PL Company if brand is optimal and there is not private label assigned
                    notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                    notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);

                }


                if (notification.Brand == MerchantBrand.Meritus && string.IsNullOrWhiteSpace(app.PrivateLabelUID))
                {
                    //Set CompanyHeader and CompanyFooter
                    notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
                    notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
                    notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
                    notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
                    notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);

                    //override PL Company if brand is optimal and there is not private label assigned
                    notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                    notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                }

            }
            notification.SetMessageParameter(app);
            notification.SetMessageParameter(notification.PrivateLabel);
            notification.SetMessageParameter("AlertDate", DateTime.Today.ToString("MM/dd/yyyy"));
            notification.SetMessageParameter("AlertName", alertName);
            notification.SetMessageParameter("Note", note);

            notification.SetMessageParameter("ApprovedTicket", Convert.ToString(app.TinfoAverageMonthlyVMCVolume));
            notification.SetMessageParameter("HighTicket", Convert.ToString(app.TinfoAverageVMCTicket));
            notification.SetMessageParameter("ApprovedMonthlyVolume", Convert.ToString(app.TinfoHighestTicketAmount));

            //if (!string.IsNullOrEmpty(notification.PrivateLabel.PLHeaderLogo))
            //    notification.Header = "<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'><img src='" + notification.PrivateLabel.PLHeaderLogo + "' alt='' /></span><br><br>";
            //else
            //    notification.Header = "<span style='color:#024c8b;font-size:22.0pt;font-family:Century Gothic;'>" + notification.PrivateLabel.PLCompanyName + "</span><br><br>";

            if (!string.IsNullOrEmpty(notification.PrivateLabel.PLHeaderLogo))
                notification.SetMessageParameter("CompanyHeader", "<span style='font-size:22.0pt;color:#024c8b'><img src='" + notification.PrivateLabel.PLHeaderLogo + "' alt='' /></span><br><br>");
            //else
            //    notification.SetMessageParameter("CompanyHeader", "<span style='color:#024c8b;font-size:22.0pt;font-family:Century Gothic;'>" + notification.PrivateLabel.PLCompanyName + "</span><br><br>");


            notification.SetSubjectParameter("BusinessDBAName", app.BusinessDBAName);
            notification.SetSubjectParameter("Company", company);
            notification.SetSubjectParameter("AlertTypeName", alertTypeName);

            notification.MerchantUID = app.MerchantAppUID;
            notification.AgentUID = app.AgentUID;
            if (notification.Brand == MerchantBrand.Optimal && String.IsNullOrWhiteSpace(app.PrivateLabelUID))
            {
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
            }


            NotificationService.SendNotification(notification);
        }


        public static void SendAlertReminder(string From, string AgentOffice, string AlertName, string Email, string CC, string Note, string AlertTypeName, string AgentUID, string PrivateLabelUID)
        {
            StringBuilder sb = new StringBuilder();
            string com = ResourceService.AppResources["MeritusCompanyName"];
            string AgentUrl = Constants.APEX_URL;

            string phone = "888.869.0469";
            string CompanyName = "Paysafe Payment Solutions";
            string image = Constants.APPXP_PAYSAFE_BANNER_HEADER;

            if (!string.IsNullOrEmpty(PrivateLabelUID))
            {
                com = string.Empty;
                PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(PrivateLabelUID);
                CompanyName = objPrivateLabel.PLCompanyName;
                AgentUrl = objPrivateLabel.AgentPortalUrl;
                phone = objPrivateLabel.PLPhone;
                From = objPrivateLabel.PLEmail;
                if (!string.IsNullOrWhiteSpace(objPrivateLabel.PLHeaderLogo))
                    image = ConfigurationManager.AppSettings["template_dir_url"] + objPrivateLabel.PLHeaderLogo;
                else
                    image = string.Empty;
            }


            if (!string.IsNullOrWhiteSpace(image))
                sb.Append("<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'><img src='" + image + "' alt='' /></span><br><br>");
            else
                sb.Append("<span style='color:#024c8b;font-size:22.0pt;font-family:Century Gothic;'>" + CompanyName + "</span><br><br>");

            sb.Append("<p><span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Alert Notification</span><br>");
            sb.Append("<p><b><span style='font-size:11.0pt;font-family:Century Gothic'>DATE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + DateTime.Today.ToString("MM/dd/yyyy") + "</span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>ALERT NOTIFICATION:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + AlertName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>SALES OFFICE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + AgentOffice + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<div style='font-size:11.0pt;font-family:Century Gothic;'>" + Note + "</div><br><br>");
            sb.Append("<p><span style='font-size:11.0pt;font-family:Century Gothic;'>Thank you for choosing " + CompanyName + ".</span>");
            sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. Do not respond to this email. For more information regarding this alert, call Sales Support at " + phone + ". Please visit <a href='" + AgentUrl + "'>" + AgentUrl + "</a> to view your current Alert settings or to make any adjustments.</div>");

            MerchantFacade.SendEmail(com + "Alert: " + AlertName + AlertTypeName, "", sb.ToString(), From, Email, CC, ResourceService.AppResources["PaysafeWestProductOwner"], new Hashtable(), null, string.Empty, AgentUID);

        }

        public static Dictionary<string, string> ApplicationXPAlertEmail(bool IncludeDBA, bool IncludeContact, string AlertName, string Note, bool? isAgent, bool isComplete, string Alert, Agent agent, Apps application, string PrivateLabelUID, int appID)
        {
            StringBuilder sb = new StringBuilder();
            string com = ResourceService.AppResources["MeritusCompanyName"];
            string AgentUrl = Constants.APEX_URL;

            string phone = "888.869.0469";
            string CompanyName = ResourceService.AppResources["MeritusCompanyName"];

            string ContactPhone = agent.Phone == string.Empty ? agent.CellPhone : agent.Phone;
            Dictionary<string, string> emailContent = new Dictionary<string, string>();
            ContactPhone = (ContactPhone == string.Empty) ? phone : ContactPhone;
            string MerchantName = string.Empty; string Contact = string.Empty;

            if (application != null)
            {
                MerchantName = application.BusinessDBAName;
                PrivateLabelUID = application.PrivateLabelUID;
                Contact = application.BusinessContact;
            }

            if (!string.IsNullOrEmpty(PrivateLabelUID))
            {
                com = "";
                PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(PrivateLabelUID);
                CompanyName = objPrivateLabel.PLCompanyName;
                ContactPhone = objPrivateLabel.PLPhone;
                AgentUrl = objPrivateLabel.AgentPortalUrl;
            }
            else
            {
                sb.Append("<table width='50%'><tr><td><img src='cid:CompanyLogo' /><br/><br/>");
            }

            //Includes DBA name in the subject
            if (IncludeDBA)
                com = "DBA: " + MerchantName + " | " + com;

            sb.Append("<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'>" + CompanyName + "</span><br><br>");
            sb.Append("<p><b><span style='font-size:11.0pt;font-family:Century Gothic'>DATE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + DateTime.Today.ToString("MM/dd/yyyy") + "</span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>ALERT TYPE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + Alert + "</span><span style='color:#1F497D'></span><br><br>");

            if (IncludeDBA)
                sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>MERCHANT DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + MerchantName + "</span><span style='color:#1F497D'></span><br><br>");

            if (appID > 0)
                sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>APPLICATION ID:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + appID + "</span><span style='color:#1F497D'></span><br><br>");

            if (IncludeContact)
                sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>CONTACT NAME:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + Contact +"&nbsp;"+application.BusinessContactLastName+"</span><span style='color:#1F497D'></span><br><br>");

            if (!isAgent.HasValue)
            {
                sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>PARTNER ID:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + agent.AgentID + "</span><span style='color:#1F497D'></span><br><br>");
                sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>PARTNER DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + agent.AgentDBA + "</span><span style='color:#1F497D'></span><br><br>");
            }

            if (Note.Contains("[[CompanyName]]"))
                Note = Note.Replace("[[CompanyName]]", CompanyName);

            sb.Append("<br><div style='font-size:11.0pt;font-family:Century Gothic;'> " + Note + "</div><br><br>");

            if (isAgent.HasValue)
            {
                if (isAgent.Value == true)
                    sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. Do not respond to this email. For more information regarding this alert, call Sales Support at " + phone + ". Please visit <a href='" + AgentUrl + "'>" + AgentUrl + "</a> to view your current Alert settings or to make any adjustments.</div>");
                else
                    sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. Do not respond to this email. For more information regarding this alert, contact " + agent.AgentDBA + " at " + ContactPhone + ".</div>");
            }

            emailContent.Add("Subject", com + "Alert: " + AlertName);
            emailContent.Add("Body", sb.ToString());

            return emailContent;
        }

        public static bool SendApplicationXPEmail(string Subject, string Body, string From, string To, string CC, string BCC, Hashtable attachments, string strHeaderImgPath, string strFooterImgPath)
        {

            AlternateView av1 = AlternateView.CreateAlternateViewFromString(Body, null, MediaTypeNames.Text.Html);

            if (!string.IsNullOrWhiteSpace(strHeaderImgPath) && File.Exists(strHeaderImgPath))
            {
                LinkedResource logo = new LinkedResource(strHeaderImgPath);
                logo.ContentId = "CompanyLogo";
                av1.LinkedResources.Add(logo);
            }

            return Email.SendEmail(Subject, string.Empty, av1, From, To, CC, string.Empty, attachments);

        }


        public static Notification GetAppXPNotification(NotificationType notifyType, Agent agent, Apps application, string alertName, string from, bool IncludeDBA, bool IncludeContact, bool? isAgent, string privateLabelUID, string applicationURL)
        {
            AgentNotification notification = NotificationService.GetAgentNotification(agent.AgentID, notifyType, privateLabelUID);

            string agentUrl = notification.PrivateLabel.AgentPortalUrl;
            string phone = notification.PrivateLabel.PLPhone;

            string ContactPhone = agent.Phone == string.Empty ? agent.CellPhone : agent.Phone;
            ContactPhone = (ContactPhone == string.Empty) ? phone : ContactPhone;

            //set message
            notification.SetMessageParameter("ImagePath", ConfigurationManager.AppSettings["template_dir_url"]);

            Guid guid;

            if ((!String.IsNullOrWhiteSpace(privateLabelUID)) && (Guid.TryParse(privateLabelUID, out guid)))
            {
                if (!string.IsNullOrWhiteSpace(notification.PrivateLabel.PLLogo))
                    notification.SetMessageParameter("CompanyHeader", ConfigurationManager.AppSettings["template_dir_url"] + notification.PrivateLabel.PLLogo);
                else
                    notification.PrivateLabel.PLLogo = string.Empty;

                if (CommonUtility.Util.IsValidEmail(notification.PrivateLabel.PLEmail))
                    notification.FromAddress = notification.PrivateLabel.PLEmail;
                else
                    notification.FromAddress = from;

                if (IncludeDBA)
                {
                    notification.SetSubjectParameter("PLCompanyName", string.Format("DBA: {0} | {1}", application.BusinessDBAName, notification.PrivateLabel.PLCompanyName));
                }
                else
                {
                    notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                }
            }
            else
            {
                notification.FromAddress = from;

                //Setting this to null because we want to overload the logo 
                //which is set from GetDefaultPrivateLable method.
                notification.PrivateLabel.PLHeaderLogo = null;

                if (notification.Brand == MerchantBrand.Optimal && string.IsNullOrWhiteSpace(privateLabelUID))
                {
                    //Set CompanyHeader and CompanyFooter
                    notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["OptimalLogoUrl"]);
                    notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["OptimalWebsite"]));
                    notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["OptimalFacebookUrl"]);
                    notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["OptimalLinkedInUrl"]);
                    notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["OptimalTwitterUrl"]);

                    //override PL Company if brand is optimal and there is not private label assigned
                    notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);

                    if (IncludeDBA)
                    {
                        notification.SetSubjectParameter("PLCompanyName", string.Format("DBA: {0} | {1}", application.BusinessDBAName, ResourceService.AppResources["OptimalCompanyName"]));
                    }
                    else
                    {
                        notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                    }
                }

                if (notification.Brand == MerchantBrand.Meritus && string.IsNullOrWhiteSpace(privateLabelUID))
                {
                    //Set CompanyHeader and CompanyFooter
                    notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
                    notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
                    notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
                    notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
                    notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);

                    //override PL Company if brand is optimal and there is not private label assigned
                    notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);

                    if (IncludeDBA)
                    {
                        notification.SetSubjectParameter("PLCompanyName", string.Format("DBA: {0} | {1}", application.BusinessDBAName, ResourceService.AppResources["MeritusCompanyName"]));
                    }
                    else
                    {
                        notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                    }
                }
            }

            notification.SetMessageParameter(agent);
            notification.SetMessageParameter(application);
            notification.SetMessageParameter(notification.PrivateLabel);
            notification.SetMessageParameter("AlertDate", DateTime.Today.ToString("MM/dd/yyyy"));
            notification.SetMessageParameter("AlertName", alertName);
            notification.SetMessageParameter("ApplicationURL", applicationURL);
            notification.SetSubjectParameter("RetrievalID", application.RetrievalID.ToString());
            notification.SetMessageParameter("AgentEmailID", agent.Email);//code added for PXP-14666

            if (!string.IsNullOrEmpty(notification.PrivateLabel.PLHeaderLogo))
                notification.SetMessageParameter("CompanyHeader", "<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'><img src='" + notification.PrivateLabel.PLHeaderLogo + "' alt='' /></span><br><br>");

            notification.MerchantUID = notification.MerchantUID;
            notification.AgentUID = notification.AgentUID;

            if (notification.Brand == MerchantBrand.Optimal && String.IsNullOrWhiteSpace(privateLabelUID))
            {
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
            }

            string emailContent;

            if (IncludeDBA)
            {
                emailContent = string.Format("<span style='font-size:14px;font-weight:bold;'>MERCHANT DBA:</span> {0}<br><br>", application.BusinessDBAName);
                notification.SetMessageParameter("IncludeDBA", emailContent);
            }

            if (application.RetrievalID > 0)
            {
                emailContent = string.Format("<span style='font-size:14px;font-weight:bold;'>APPLICATION ID:</span> {0}<br><br>", application.RetrievalID);
                notification.SetMessageParameter("AppID", emailContent);
            }

            if (IncludeContact)
            {
                emailContent = string.Format("<span style='font-size:14px;font-weight:bold;'>CONTACT NAME:</span> {0}<br><br>", application.BusinessContact +"&nbsp;"+ application.BusinessContactLastName);
                notification.SetMessageParameter("IncludeContact", emailContent);
            }

            if (!isAgent.HasValue)
            {
                emailContent = string.Format("<span style='font-size:14px;font-weight:bold;'>PARTNER ID:</span> {0}<br><br>", agent.AgentID);
                emailContent += string.Format("<span style='font-size:14px;font-weight:bold;'>PARTNER DBA:</span> {0}<br><br>", agent.AgentDBA);
                notification.SetMessageParameter("ShowAgent", emailContent);
            }

            if (isAgent.HasValue)
            {
                if (isAgent.Value == true)
                {
                    emailContent = string.Format("This is an auto generated alert. Do not respond to this email. For more information regarding this alert, call Sales Support at {0}. Please visit <a href='{1}'>{1}</a> to view your current Alert settings or to make any adjustments.", phone, notification.PrivateLabel.AgentPortalUrl);
                    notification.SetMessageParameter("Footer", emailContent);
                }
                else
                {
                    emailContent = string.Format("This is an auto generated alert. Do not respond to this email. For more information regarding this alert, contact {0} at {1}.", agent.AgentDBA, ContactPhone);
                    notification.SetMessageParameter("Footer", emailContent);
                }
            }

            return notification;
        }

        public static void SendMerchantAlertReminder(string From, string DBAName, string AlertName, string Email, string CC, string Note, string AlertTypeName, string AgentUID, string PrivateLabelUID, string MerchantAddress)
        {
            SendMerchantAlertReminder(From, DBAName, AlertName, Email, CC, Note, AlertTypeName, AgentUID, PrivateLabelUID, MerchantAddress, false);
        }

        //PXP Alerts.
        public static void SendMerchantAlertReminder(string From, string DBAName, string AlertName, string Email, string CC, string Note, string AlertTypeName, string AgentUID, string PrivateLabelUID, string MerchantAddress, bool includeDBA)
        {
            StringBuilder sb = new StringBuilder();
            string com = ResourceService.AppResources["MeritusCompanyName"];
            string MerUrl = Constants.INSIGHT_URL;
            string phone = "888.869.0469";
            string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
            string VTUrl = Constants.PXP_URL;

            if (!string.IsNullOrEmpty(PrivateLabelUID))
            {
                com = "";
                PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(PrivateLabelUID);
                CompanyName = objPrivateLabel.PLCompanyName;
                MerUrl = objPrivateLabel.MerchantPortalUrl;
                phone = objPrivateLabel.PLPhone;
                VTUrl = objPrivateLabel.PLWebsite;
                From = objPrivateLabel.PLEmail;
            }

            //Includes DBA name in the subject
            if (includeDBA)
                com = "DBA: " + DBAName + " | " + com;

            if (Note.Contains("[[PaymentXP]]"))
                Note = Note.Replace("[[PaymentXP]]", "<a href='" + VTUrl + "'>" + VTUrl + "</a>");

            sb.Append("<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'>" + CompanyName + "</span><br><br>");
            sb.Append("<p><b><span style='font-size:11.0pt;font-family:Century Gothic'>DATE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + DateTime.Today.ToString("MM/dd/yyyy") + "</span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>NOTIFICATION TYPE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + AlertName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>MERCHANT DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + DBAName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>MERCHANT ADDRESS:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + MerchantAddress + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<div style='font-size:11.0pt;font-family:Century Gothic;'>" + Note + "</div><br><br>");
            sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. Do not respond to this email. For more information regarding this alert please reply to the email or call Merchant Support at " + phone + ". Please visit the web portal, at <a href='" + VTUrl + "'>" + VTUrl + "</a> to view your current alert settings or to make any adjustments.</div>");

            MerchantFacade.SendEmail(com + "Alert: " + AlertName + AlertTypeName, "", sb.ToString(), From, Email, CC, ResourceService.AppResources["PaysafeWestProductOwner"], new Hashtable(), null, string.Empty, AgentUID);
        }

        public static void SendMerchantAlertNotification(string subject, string From, string DBAName, string LegalName, string AlertName, string Email, string CC, string Note, string AgentUID, string PrivateLabelUID)
        {
            StringBuilder sb = new StringBuilder();
            string MerUrl = Constants.INSIGHT_URL;

            string phone = "888.869.0469";
            string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
            string VTUrl = Constants.PXP_URL;

            Guid guid;
            if ((!String.IsNullOrWhiteSpace(PrivateLabelUID)) && (Guid.TryParse(PrivateLabelUID, out guid)))
            {
                PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(PrivateLabelUID);
                CompanyName = objPrivateLabel.PLCompanyName;
                MerUrl = objPrivateLabel.MerchantPortalUrl;
                phone = objPrivateLabel.PLPhone;
                VTUrl = objPrivateLabel.PLWebsite;
                From = objPrivateLabel.PLEmail;
            }

            Note = Note.Replace("%%VTUrl%%", "<a href='" + VTUrl + "'>" + VTUrl + "</a>");

            sb.Append("<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'>" + CompanyName + "</span><br><br>");
            sb.Append("<p><b><span style='font-size:11.0pt;font-family:Century Gothic'>REPORT DATE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + DateTime.Today.ToString("MM/dd/yyyy") + "</span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>NOTIFICATION TYPE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + AlertName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>LEGAL NAME:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + DBAName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>MERCHANT DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + DBAName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<div style='font-size:11.0pt;font-family:Century Gothic;'>" + Note + "</div><br><br>");
            sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. For more information regarding this alert please call Merchant Support at . Visit " + "<a href='" + VTUrl + "'>" + VTUrl + "</a>" + " to view your current alert settings or to make any adjustments.</div>");

            MerchantFacade.SendEmail(subject, "", sb.ToString(), From, Email, CC, ResourceService.AppResources["PaysafeWestProductOwner"], new Hashtable(), null, string.Empty, AgentUID);
        }


        //Merchant portal Alerts
        public static void SendMerchantAlerts(string From, string DBAName, string AlertName, string Email, string CC, string Note, string AlertTypeName, string AgentUID, string PrivateLabelUID, string MerchantAddress, bool includeDBA)
        {
            StringBuilder sb = new StringBuilder();
            string com = ResourceService.AppResources["MeritusCompanyName"];
            string MerUrl = Constants.INSIGHT_URL;

            string phone = "888.869.0469";
            string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
            string VTUrl = Constants.PXP_URL;

            if (!string.IsNullOrEmpty(PrivateLabelUID))
            {
                com = "";
                PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(PrivateLabelUID);
                CompanyName = objPrivateLabel.PLCompanyName;
                MerUrl = objPrivateLabel.MerchantPortalUrl;
                phone = objPrivateLabel.PLPhone;
                VTUrl = objPrivateLabel.PLWebsite;
                From = objPrivateLabel.PLEmail;
            }

            //Includes DBA name in the subject
            if (includeDBA)
                com = "DBA: " + DBAName + " | ";

            if (Note.Contains("[[PaymentXP]]"))
                Note = Note.Replace("[[PaymentXP]]", "<a href='" + VTUrl + "'>" + VTUrl + "</a>");

            sb.Append("<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'>" + CompanyName + "</span><br><br>");
            sb.Append("<p><b><span style='font-size:11.0pt;font-family:Century Gothic'>DATE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic;'> " + DateTime.Today.ToString("MM/dd/yyyy") + "</span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>NOTIFICATION TYPE:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + AlertName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>MERCHANT DBA:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + DBAName + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<b><span style='font-size:11.0pt;font-family:Century Gothic'>MERCHANT ADDRESS:</span></b><span style='font-size:11.0pt;font-family:Century Gothic'> " + MerchantAddress + "</span><span style='color:#1F497D'></span><br><br>");
            sb.Append("<div style='font-size:11.0pt;font-family:Century Gothic;'>" + Note + "</div><br><br>");
            sb.Append("<div style='font-size:8.0pt;font-family:Century Gothic;'>This is an auto generated alert. Do not respond to this email. For more information regarding this alert please reply to the email or call Merchant Support at " + phone + ". Please visit the web portal, at <a href='" + MerUrl + "'>" + MerUrl + "</a> to view your current alert settings or to make any adjustments.</div>");

            MerchantFacade.SendEmail(com + AlertName + AlertTypeName, "", sb.ToString(), From, Email, CC, ResourceService.AppResources["PaysafeWestProductOwner"], new Hashtable(), null, string.Empty, AgentUID);
        }

        public static void SendMarketingSurveyEmail(MerchantApp app)
        {
            MerchantNotification notification = NotificationService.GetMerchantNotification(int.Parse(app.ID), PaymentXP.BusinessObjects.Notify.NotificationType.MSConductedWelcomeCall, string.Empty);

            notification.SetMessageParameter("ImagePath", Constants.APPXP_IMAGES);
            
            //Set CompanyHeader and CompanyFooter
            notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
            notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
            notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
            notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
            notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);
            notification.SetMessageParameter("Date", DateTime.Now.ToString() + " PST");
            notification.SetMessageParameter(app);
            notification.SetMessageParameter(notification.PrivateLabel);

            notification.SetSubjectParameter("BusinessDBAName", app.BusinessDBAName);

            notification.MerchantUID = app.MerchantAppUID;
            notification.AgentUID = app.AgentUID;

            notification.AddRecipient(app.BusinessEmailAddress);
            notification.FromAddress = Constants.MARKETING_EMAIL;
            NotificationService.SendNotification(notification);
        }

        public static void SendMerchantAlert(MerchantApp app, NotificationType notifyType, string alertDate, string alertName, string note)
        {
            MerchantNotification notification = NotificationService.GetMerchantNotification(int.Parse(app.ID), notifyType, app.PrivateLabelUID);

            notification.SetMessageParameter("ImagePath", Constants.APPXP_IMAGES);

            //Set CompanyHeader and CompanyFooter
            notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
            notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
            notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
            notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
            notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);
            notification.SetMessageParameter("AlertDate", alertDate);
            notification.SetMessageParameter("AlertName", alertName);
            notification.SetMessageParameter(app);
            notification.SetMessageParameter(notification.PrivateLabel);

            notification.SetSubjectParameter("BusinessDBAName", app.BusinessDBAName);

            notification.MerchantUID = app.MerchantAppUID;
            notification.AgentUID = app.AgentUID;

            //set note
            notification.SetMessageParameter("Note", note);

            NotificationService.SendNotification(notification);
        }

        public static void SendApplicationNotification(MerchantApp app, AchMerchant achMerchant, string StatusClone, string userName, ePortals Portal = 0)
        {
            string note = string.Empty;
            string from = string.Empty;
            string user = app.UserUpdated;
            DateTime? _copyConditionalDueDate = null;

            AlertNotification obj = new AlertNotification();
            AgentNotification notification = null;

            string Status = (achMerchant != null) ? achMerchant.MerchantStatusUID.ToUpper() : app.StatusUID.ToUpper();

            switch (Status)
            {
                case Constants.QUEUESTATUS_SS_RECEIVED:

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_SS_RECEIVED) //Received Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationReceived, app.PrivateLabelUID);
                        from = Constants.APPLICATION_EMAIL;
                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;
                        user = app.UserCreated;
                    }

                    break;

                case Constants.QUEUESTATUS_CU_APPROVED: //Approved

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_CU_APPROVED) //Approved Status
                    {
                        from = Constants.CREDIT_UNDERWRITING_EMAIL;

                        if (app.ConditionalApproval)
                        {
                            //DM-6590 raulvazquez 
                            if (app.ConditionalDueDate != null)
                            {
                                _copyConditionalDueDate = app.ConditionalDueDate;
                                app.ConditionalDueDate = new DateTime(app.ConditionalDueDate.Date.Year, app.ConditionalDueDate.Date.Month, app.ConditionalDueDate.Date.Day, 23, 59, 59);
                            }
                            notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationConditionalApprove, app.PrivateLabelUID);
                            notification.AddCCRecipient(app.PrimaryContactEmail);
                            //Chandra: for PXP-3293, add credit team email as BCC
                            notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL); 
                            notification.Enabled = true;

                            IList<UWConditions> conditions = DataAccess.DataMerchantAppDao.GetUWConditionsList(app.MerchantAppUID);

                            StringBuilder sb1 = new StringBuilder();
                            sb1.Append("<p><ul>");

                            foreach (UWConditions condition in conditions)
                            {
                                if (condition.NeedInfo && condition.ReceivedInfo == false)
                                {
                                    sb1.Append("<li><span style='font-size:10.0pt;'>" + condition.ConditionName + "</span>");
                                    //Niranjan:- PXP-4256 Condition Description should not be editable.
                                    if (!string.IsNullOrWhiteSpace(condition.Comments))
                                        sb1.Append("<ul><li><span style='font-size:10.0pt;'>" + condition.Comments + "</span></li></ul>");
                                    sb1.Append("</li>");
                                }
                            }

                            sb1.Append("</ul></li></p>");

                            note = sb1.ToString();
                        }
                        else
                        {
                            notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationApproved, app.PrivateLabelUID);
                            notification.AddCCRecipient(app.PrimaryContactEmail);
                            //Chandra: for PXP-3293, add credit team email as BCC
                            notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);

                            //****code commented as per the user story
                            //if (!string.IsNullOrWhiteSpace(app.NotificationEmails))  // send notification to merchant if notification email(s) available
                            //{
                            //    notification.AddRecipient(app.NotificationEmails);
                            //}
                            notification.Enabled = true;
                        }

                        Underwriting objUW = DataAccess.DataUnderwritingDao.LoadMerchantUWNotes(app.MerchantAppUID);

                        if (objUW != null)
                        {
                            string to = Constants.RISK_EMAIL;
                            string alertNote = string.Empty;

                            if (app.Brand == MerchantBrand.Optimal)
                            {
                                to = Constants.RISK_EMAIL_OPTIMAL;
                            }

                            if (objUW.DivertUponBoarding.ToUpper() == "TRUE")
                            {
                                alertNote = "This is to inform you that this account has been approved and will be diverted upon boarding. ";

                                //Chandra:For PXP-3293, removed CU team email from CC and added as BCC.
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendAlertNotification(true, from, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, ResourceService.AppResources["PaysafeWestProductOwner"] + ";", alertNote, " - Approved and Diverted Upon Boarding", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank,Constants.CREDIT_UNDERWRITING_EMAIL);
                            }

                            if (objUW.NotifyRiskDept)
                            {
                                alertNote = "This is to inform you that this account has been approved and possible additional Risk monitoring may be required. Please review with Underwriting, as needed. The file will now be sent to Operations and then to Deployment to set up.";
                                
                                //Chandra:For PXP-3293, removed CU team email from CC and added as BCC.
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendAlertNotification(true, from, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, ResourceService.AppResources["PaysafeWestProductOwner"] + ";", alertNote, " - Application Approved", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL);
                            }

                            if (objUW.FlagsOffUponBoarding.ToUpper() == "TRUE")
                            {
                                alertNote = "This is to inform you that this account has been approved and processing flags will be off upon boarding.";

                                //Chandra:For PXP-3293, removed CU team email from CC and added as BCC.
                                if (!string.IsNullOrWhiteSpace(to))
                                    SendAlertNotification(true, from, app.MerchantAppUID, app.BusinessDBAName, app.BusinessLegalName, "Credit Underwriting Notification", to, ResourceService.AppResources["PaysafeWestProductOwner"] + ";", alertNote, " - Approved and Processing Flags Off Upon Boarding", app.AgentUID, userName, string.Empty, app.AgentDBA, app.Bank, Constants.CREDIT_UNDERWRITING_EMAIL);
                            }
                        }
                    }

                    break;

                case Constants.QUEUESTATUS_CU_DECLINED:

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_CU_DECLINED) //Declined Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationDeclined, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_DECLINED, app.MerchantAppUID);

                        if (dt.Rows.Count > 0)
                        {
                            note = "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                            //notification.AddRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        }

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        //Chandra: for PXP-3293, add credit team email as BCC
                        notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        notification.Enabled = true;
                    }

                    break;

                case Constants.QUEUESTATUS_CU_WITHDRAWN:

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_CU_WITHDRAWN) //Withdrawn Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationWithdrawn, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_WITHDRAWN, app.MerchantAppUID);

                        if (dt.Rows.Count > 0)
                        {
                            note = "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                            //notification.AddRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        }

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        //Chandra: for PXP-3293, add credit team email as BCC
                        notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        notification.Enabled = true;
                    }

                    break;

                case Constants.QUEUESTATUS_MS_CANCELLATION:

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_MS_CANCELLATION) //Closed Status
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.AccountClosed, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        if (!string.IsNullOrWhiteSpace(app.MerchantClosureCode))
                            note = "<br><br><b>Reason For Closure:</b> " + app.MerchantClosureCode + "<br>";  //PXP-15423

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;

                        User firstTeamRep = DataMerchantApp.GetInstance().GetMerchantUser(app.MerchantAppUID, Constants.ROLE_FIRSTTEAM);

                        if (firstTeamRep != null)
                        {
                            notification.AddBccRecipient(firstTeamRep.Email);
                        }
                    }

                    break;

                case Constants.QUEUESTATUS_CU_IN_REVIEW:

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_CU_IN_REVIEW)
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationReview, app.PrivateLabelUID);
                        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;

                        DataTable dt = obj.GetMerchantNote(Constants.QUEUESTATUS_CU_IN_REVIEW, app.MerchantAppUID);

                        if (dt.Rows.Count > 0)
                        {
                            note = "<br><br>" + dt.Rows[0]["Notes"].ToString() + "<br>";
                            //Chandra: for PXP-3293, add credit team email as BCC
                            //notification.AddRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        }

                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        //Chandra: for PXP-3293, add credit team email as BCC
                        notification.AddBccRecipient(Constants.CREDIT_UNDERWRITING_EMAIL);
                        notification.Enabled = true;
                    }

                    break;


                case Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL:

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL) //CS welcome call
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.WelcomeCallConducted, app.PrivateLabelUID);
                        from = Constants.CLIENT_SERVICE_EMAIL;
                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;
                    }

                    break;

                case Constants.QUEUESTATUS_MS_RECEIVED:

                    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_MS_RECEIVED) //CS Received
                    {
                        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationCSReceived, app.PrivateLabelUID);
                        from = Constants.CLIENT_SERVICE_EMAIL;
                        notification.AddCCRecipient(app.PrimaryContactEmail);
                        notification.Enabled = true;
                    }

                    break;

                //case Constants.QUEUESTATUS_OP_RECEIVED:  //notification to agent and merchant on op received ***US12121***

                //    if (StatusClone.ToUpper() != Constants.QUEUESTATUS_OP_RECEIVED) //op Received
                //    {
                //        notification = NotificationService.GetAgentNotification(app.AgentID, NotificationType.ApplicationOPReceived, app.PrivateLabelUID);
                //        from = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;
                //        notification.AddCCRecipient(app.PrimaryContactEmail);
                //        notification.Enabled = true;

                //        if (!string.IsNullOrWhiteSpace(app.NotificationEmails))
                //        {
                //            notification.AddRecipient(app.NotificationEmails);
                //        }
                //    }
                //    break;
            }

            if (notification != null && notification.Enabled)
            {
                notification.UserName = user;                
                SendAgentAlertNotification(notification, app, from, "", "", note, "",false, Portal);
                //DM-6590 raulvazquez
                if (_copyConditionalDueDate.HasValue)
                {
                    app.ConditionalDueDate = _copyConditionalDueDate.Value;
                }
            }
        }

        public static void SendAgentAlertReminder(AgentNotification notification, Agent agent, string from, string cc, string alertName, string note, string alertTypeName, string privateLabelUID)
        {
            notification.AddCCRecipient(cc);

            //add bcc receipients 
            notification.AddBccRecipient(ResourceService.AppResources["PaysafeWestProductOwner"]);
            notification.SetMessageParameter("ImagePath", Constants.APPXP_IMAGES);

            Guid guid;
            if ((!String.IsNullOrWhiteSpace(privateLabelUID)) && (Guid.TryParse(privateLabelUID, out guid)))
            {
                if (!string.IsNullOrWhiteSpace(notification.PrivateLabel.PLLogo))
                    notification.SetMessageParameter("CompanyHeader", Constants.APPXP_IMAGES+"/" + notification.PrivateLabel.PLLogo);
                else
                    notification.PrivateLabel.PLLogo = string.Empty;

                if (CommonUtility.Util.IsValidEmail(notification.PrivateLabel.PLEmail))
                    notification.FromAddress = notification.PrivateLabel.PLEmail;
                else
                    notification.FromAddress = from;
            }
            else
            {
                notification.FromAddress = from;

                //Setting this to null because we want to overload the logo 
                //which is set from GetDefaultPrivateLable method.
                notification.PrivateLabel.PLHeaderLogo = null;

                if (notification.Brand == MerchantBrand.Optimal && string.IsNullOrWhiteSpace(privateLabelUID))
                {
                    //Set CompanyHeader and CompanyFooter
                    notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["OptimalLogoUrl"]);
                    notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["OptimalWebsite"]));
                    notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["OptimalFacebookUrl"]);
                    notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["OptimalLinkedInUrl"]);
                    notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["OptimalTwitterUrl"]);

                    //override PL Company if brand is optimal and there is not private label assigned
                    notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                    notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);

                }


                if (notification.Brand == MerchantBrand.Meritus && string.IsNullOrWhiteSpace(privateLabelUID))
                {
                    //Set CompanyHeader and CompanyFooter
                    notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
                    notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
                    notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
                    notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
                    notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);

                    //override PL Company if brand is optimal and there is not private label assigned
                    notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                    notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                }
            }

            notification.SetMessageParameter(agent);
            notification.SetMessageParameter(notification.PrivateLabel);
            notification.SetMessageParameter("AlertDate", DateTime.Today.ToString("MM/dd/yyyy"));
            notification.SetMessageParameter("AlertName", alertName);
            notification.SetMessageParameter("Note", note);

            if (!string.IsNullOrEmpty(notification.PrivateLabel.PLHeaderLogo))
                notification.SetMessageParameter("CompanyHeader", "<span style='font-size:22.0pt;font-family:Century Gothic;color:#024c8b'><img src='" + notification.PrivateLabel.PLHeaderLogo + "' alt='' /></span><br><br>");

            notification.SetSubjectParameter("AlertTypeName", alertTypeName);
            notification.SetSubjectParameter("AlertName", alertName);

            notification.MerchantUID = notification.MerchantUID;
            notification.AgentUID = notification.AgentUID;

            if (notification.Brand == MerchantBrand.Optimal && String.IsNullOrWhiteSpace(privateLabelUID))
            {
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
            }

            NotificationService.SendNotification(notification);
        }


    }
}
