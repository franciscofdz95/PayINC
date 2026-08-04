using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Notify;

namespace PaymentXP.DataObjects.Notify
{
    public class DataNotification
    {
        public DataNotification()
        {

        }
        public static InternalNotification GetInternalNotification(NotificationType notificationType)
        {
            InternalNotification notification = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SelectInternalNotification";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmailNotificationID", notificationType.GetHashCode());

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    if (notification == null)
                    {
                        notification = new InternalNotification()
                        {
                            NotificationType = (NotificationType)DataLayer.Field2Int(rdr["EmailNotificationID"]),
                            Enabled = true
                        };

                        notification.Brand = MerchantBrand.Meritus;
                    }

                    int notificationMsgID = DataLayer.Field2Int(rdr["NotificationMessageID"]);

                    if (notificationMsgID > 0)
                    {
                        MPSEmailTemplate msg = DataMPSEmailTemplate.GetTemplate(notificationMsgID);

                        if (msg != null)
                        {
                            NotificationMessage notificationMsg = new NotificationMessage()
                            {
                                Message = msg.Content,
                                Subject = msg.Subject,
                                NotificationMessageID = notificationMsgID
                            };

                            notification.AddMessage(notificationMsg);
                        }
                    }
                }

                rdr.Close();
            }

            return notification;
        }

        public static MerchantNotification GetMerchantNotification(int zid, NotificationType notificationType)
        {
            return GetMerchantNotification(zid, "", notificationType);
        }

        public static MerchantNotification GetMerchantNotification(string merchantAppUID, NotificationType notificationType)
        {
            return GetMerchantNotification(0, merchantAppUID, notificationType);
        }

        private static MerchantNotification GetMerchantNotification(int zid, string merchantAppUID, NotificationType notificationType)
        {
            MerchantNotification notification = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SelectMerchantNotification";
            cmd.CommandType = CommandType.StoredProcedure;

            if (zid > 0)
            {
                cmd.Parameters.AddWithValue("@ZID", zid);
            }
            
            if(!string.IsNullOrWhiteSpace(merchantAppUID))
            {
                cmd.Parameters.AddWithValue("@MerchantAppUID", merchantAppUID);
            }

            cmd.Parameters.AddWithValue("@EmailNotificationID", notificationType.GetHashCode());

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    if (notification == null)
                    {
                        notification = new MerchantNotification()
                        {
                            NotificationType = (NotificationType)DataLayer.Field2Int(rdr["EmailNotificationID"]),
                            Enabled = DataLayer.Field2Bool(rdr["NotificationEnabled"])
                        };

                        notification.AddRecipients(rdr["ToAddresses"].ToString().Split(';'));
                        notification.Brand = (MerchantBrand)DataLayer.Field2Int(rdr["MerchantBrandID"]);
                    }

                    int notificationMsgID = DataLayer.Field2Int(rdr["NotificationMessageID"]);

                    if (notificationMsgID > 0)
                    {
                        MPSEmailTemplate msg = DataMPSEmailTemplate.GetTemplate(notificationMsgID);

                        if (msg != null)
                        {
                            NotificationMessage notificationMsg = new NotificationMessage()
                            {
                                Message = msg.Content,
                                Subject = msg.Subject,
                                NotificationMessageID = notificationMsgID
                            };

                            notification.AddMessage(notificationMsg);
                        }
                    }
                }

                rdr.Close();
            }

            return notification;
        }

        public static AgentNotification GetAgentNotification(int agentId, NotificationType notificationType)
        {
            return GetAgentNotification(agentId, "", notificationType);
        }

        public static AgentNotification GetAgentNotification(string agentUID, NotificationType notificationType)
        {
            return GetAgentNotification(0, agentUID, notificationType);
        }

        private static AgentNotification GetAgentNotification(int agentId, string agentUID, NotificationType notificationType)
        {
            AgentNotification notification = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SelectAgentNotification";
            cmd.CommandType = CommandType.StoredProcedure;

            if (agentId > 0)
            {
                cmd.Parameters.AddWithValue("@AgentID", agentId);
            }

            if (!string.IsNullOrWhiteSpace(agentUID))
            {
                cmd.Parameters.AddWithValue("@AgentUID", agentUID);
            }

            cmd.Parameters.AddWithValue("@EmailNotificationID", notificationType.GetHashCode());

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    if (notification == null)
                    {
                        notification = new AgentNotification()
                        {
                            NotificationType = (NotificationType)DataLayer.Field2Int(rdr["EmailNotificationID"]),
                            Enabled = DataLayer.Field2Bool(rdr["NotificationEnabled"])
                        };

                        notification.Brand = (MerchantBrand)DataLayer.Field2Int(rdr["AgentBrandID"]);
                        notification.AddRecipients(rdr["ToAddresses"].ToString().Split(';'));
                    }

                    int notificationMsgID = DataLayer.Field2Int(rdr["NotificationMessageID"]);

                    if (notificationMsgID > 0)
                    {
                        MPSEmailTemplate msg = DataMPSEmailTemplate.GetTemplate(notificationMsgID);

                        if (msg != null)
                        {
                            NotificationMessage notificationMsg = new NotificationMessage()
                            {
                                Message = msg.Content,
                                Subject = msg.Subject,
                                NotificationMessageID = notificationMsgID
                            };

                            notification.AddMessage(notificationMsg);
                        }
                    }
                }

                rdr.Close();
            }

            return notification;
        }
    }
}
