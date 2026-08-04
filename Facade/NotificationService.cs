using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Notify;
using PaymentXP.DataObjects;
using PaymentXP.DataObjects.Notify;

namespace PaymentXP.Facade
{
    public class NotificationService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="zid"></param>
        /// <param name="alert"></param>
        /// <returns></returns>
        public static MerchantNotification GetMerchantNotification(int zid, NotificationType notificationType, string privateLabelUID)
        {
            MerchantNotification notification = DataNotification.GetMerchantNotification(zid, notificationType);

            //set private label
            if (notification != null)
            {
                PrivateLabel pl = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                notification.SetPrivateLabel(pl);
            }

            return notification;
        }

        public static MerchantNotification GetMerchantNotification(string merchantAppUID, NotificationType notificationType, string privateLabelUID)
        {
            MerchantNotification notification = DataNotification.GetMerchantNotification(merchantAppUID, notificationType);

            //set private label
            if (notification != null)
            {
                PrivateLabel pl = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                notification.SetPrivateLabel(pl);
            }

            return notification;
        }

        /// <summary>
        /// set the default parameters for merchant notification message and subject
        /// </summary>
        /// <param name="notification">notification to set</param>
        /// <param name="app">merchant to set notification for</param>
        public static void SetDefaultMerchantNotification(MerchantNotification notification, MerchantApp app)
        {
            notification.SetMessageParameter("ImagePath", Constants.APPXP_IMAGES);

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

            else if (notification.Brand == MerchantBrand.Meritus && string.IsNullOrWhiteSpace(app.PrivateLabelUID))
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
            //This is only for Optimal version of the private lable.
            else if (app.PrivateLabelUID.ToUpper().Equals(PrivateLabel.PRIVATELABEL_OPTIMALPAYMENTS))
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
            else if(!string.IsNullOrWhiteSpace(app.PrivateLabelUID))
            {
                //set private labeled parameters
                notification.SetMessageParameter("CompanyHeader", notification.PrivateLabel.PLLogo);
                notification.SetMessageParameter("Website", notification.PrivateLabel.PLWebsite);

                //override PL Company if brand is optimal and there is not private label assigned
                notification.SetMessageParameter("PLCompanyName", notification.PrivateLabel.PLCompanyName);
                notification.SetSubjectParameter("PLCompanyName", notification.PrivateLabel.PLCompanyName);
            }

            //set message params for merchant
            notification.SetMessageParameter(app);
            notification.SetMessageParameter(notification.PrivateLabel);

            //set subject params for merchant
            notification.SetSubjectParameter(app);
            notification.SetSubjectParameter(notification.PrivateLabel);
        }

        public static AgentNotification GetAgentNotification(int agentId, NotificationType notificationType, string privateLabelUID)
        {
            AgentNotification notification = DataNotification.GetAgentNotification(agentId, notificationType);

            //set private label
            if (notification != null)
            {
                PrivateLabel pl = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                notification.SetPrivateLabel(pl);
            }

            return notification;
        }

        public static AgentNotification GetAgentNotification(string agentUID, NotificationType notificationType, string privateLabelUID)
        {
            AgentNotification notification = DataNotification.GetAgentNotification(agentUID, notificationType);

            //set private label
            if (notification != null)
            {
                PrivateLabel pl = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                notification.SetPrivateLabel(pl);
            }

            return notification;
        }

        public static InternalNotification GetInternalNotification(NotificationType notificationType)
        {
            InternalNotification notification = DataNotification.GetInternalNotification(notificationType);

            //set private label
            if (notification != null)
            {
                //get default private label for now
                PrivateLabel pl = DataAccess.DataMerchantAppDao.GetPrivateLabel(string.Empty);
                notification.SetPrivateLabel(pl);
            }

            return notification;
        }

        public static void SetDefaultInternalNotification(InternalNotification notification, User user)
        {
            //set image path
            notification.SetMessageParameter("ImagePath", Constants.APPXP_IMAGES);

            //set message params for merchant
            notification.SetMessageParameter(user);
            notification.SetMessageParameter(notification.PrivateLabel);

            //Set CompanyHeader and CompanyFooter
            notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
            notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
            notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
            notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
            notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);

            //override PL Company if brand is optimal and there is not private label assigned
            notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
            notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);

            //set recipient
            notification.AddRecipient(user.Email);

            //set from address
            notification.FromAddress = Constants.GLOBAL_EMAIL_FROM_ADDRESS;
        }

        public static void SendNotification(Notification notification)
        {
            string subject = notification.GetSubject();
            string body = notification.GetMessage();

            MerchantFacade.SendEmail(subject, "", body, notification.FromAddress, notification.ToAddresses, notification.CCAddresses, notification.BccAddresses, null, notification.MerchantUID, notification.UserName, notification.AgentUID);
            notification.TimeQueuedUTC = DateTime.UtcNow;

            foreach (Notification linkedNotification in notification.Notifications)
            {
                if (linkedNotification.TimeQueuedUTC == DateTime.MinValue)
                {
                    NotificationService.SendNotification(linkedNotification);
                }
            }
        }

        
    }
}
