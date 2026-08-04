using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace PaymentXP.Facade
{
    public class UserFacade
    {
        public static string ResetPasswordSubject = "Zeus: Password Reset Request";

        public enum ePasswordError : int
        {
            UnknownFailure = 0,
            CurrentPasswordMismatch = -1,
            UsedWithinLastXAttempts = -2
        }

        DataUser userdao = DataAccess.DataUserDao;

        public DataSet GetUserObjectPermissionsAll(Hashtable prms)
        {
            return userdao.GetUserObjectPermissionsAll(prms);
        }

        public DataSet GetUserFormPermissionsAll(Hashtable prms)
        {
            return userdao.GetUserFormPermissionsAll(prms);
        }

        public DataSet GetRoleObjects(Hashtable prms)
        {
            return userdao.GetRoleObjects(prms);
        }

        public IList<UserPermissions> LoadUserObjectPermissionsAll(Hashtable prms)
        {
            return userdao.LoadUserObjectPermissionsAll(prms);
        }

        public IList<UserPermissions> LoadRoleObjects(Hashtable prms)
        {
            return userdao.LoadRoleObjects(prms);
        }

        public bool IPAddressHasAccess(string IPAddress)
        {
            return userdao.IPAddressHasAccess(IPAddress);
        }

        public User GetUserLoginSingleSignOn(long tokenID, Guid token, Guid userUID, string userAgent, Guid merchantAppUID, string PortalUID, string IPAddress)
        {
            User user = userdao.GetUserLoginSingleSignOn(tokenID, token, userUID, userAgent, merchantAppUID, PortalUID, IPAddress);

            return AuthorizeUser(user, PortalUID);
        }

        public User GetUserLogin(string UserName, string Password, string PortalUID, string IPAddress)
        {
            if (Password.Trim() != String.Empty)
            {
                User user = userdao.GetUserLogin(UserName, Password, PortalUID, IPAddress);
                return AuthorizeUser(user, PortalUID);
            }

            else
            {
                return null;
            }
        }


        public User AuthorizeUser(User user, string PortalUID)
        {
            if (user != null)
            {
                //1. Authorize User Portals
                Hashtable prms = new Hashtable();
                prms.Add("@UserUID", user.UID);
                user.UserPortals = userdao.GetUserPortals(prms);

                //2. Authorize User Roles
                prms.Add("@Enabled", 1);
                user.UserRoles = userdao.GetUserRoles(prms);

                //3. Authorize Form Permission
                userdao.GetUserFormPermissions(user, PortalUID);

                //4. Get Offices User has access to
                if (PortalUID.ToLower() == Constants.PORTAL_ZEUS && (user.IsInternal || user.IsBank || user.IsAgent))
                {
                    user.OfficeAccess = DataUser.GetInstance().GetUserOfficeAccess(user.UserID);
                }

                if (PortalUID.ToLower().Trim() == PaymentXP.BusinessObjects.Constants.PORTAL_MERCHANT && (user.IsInternal || user.IsAgent || user.IsMerchant || user.IsCorporateAccount))
                {
                    user.OfficeAccess = DataUser.GetInstance().GetUserOfficeAccess(user.UserID);
                }

                if (PortalUID.ToLower() == Constants.PORTAL_AGENT && (user.IsInternal || user.IsAgent))
                {
                    user.OfficeAccess = DataUser.GetInstance().GetUserOfficeAccess(user.UserID);
                }
            }

            return user;
        }

        public User GetUserPortalLoginSingleSignOn(long tokenID, Guid token, Guid userUID, string userAgent, Guid merchantAppUID, string PortalUID, string IPAddress)
        {
            User user = userdao.GetUserLoginSingleSignOn(tokenID, token, userUID, userAgent, merchantAppUID, PortalUID, IPAddress);

            return AuthorizeUser(user, PortalUID);
        }

        /// <summary>
        /// This method was added to support login to merchant web for accounts that have been disabled.
        /// Thought about using the GetUserLogin method in this class but since the method is public 
        /// and is referenced by other components, couldn't take the chance of breaking other features
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <param name="PortalUID"></param>
        /// <param name="IPAddress"></param>
        /// <returns></returns>
        public User GetUserPortalLogin(string UserName, string Password, string PortalUID, string IPAddress)
        {
            User user = userdao.GetUserPortalLogin(UserName, Password, PortalUID, IPAddress);

            return AuthorizeUser(user, PortalUID);
        }

        public User GetUserPassword(string UserName, string CheckingAccountNumber)
        {
            return userdao.GetUserPassword(UserName, CheckingAccountNumber);
        }

        public int UpdateUserRoleObject(string UserRoleObjectUID, bool Visible, bool Enabled)
        {
            return userdao.UpdateUserRoleObject(UserRoleObjectUID, Visible, Enabled);
        }

        public int UpdateUserRoleForm(string UserRoleFormUID, bool HasAccess)
        {
            return userdao.UpdateUserRoleForm(UserRoleFormUID, HasAccess);
        }

        public int UpdateUserRoleForm2(string UserUID, string FormUID, bool HasAccess)
        {
            return userdao.UpdateUserRoleForm2(UserUID, FormUID, HasAccess);
        }

        public int AddUserRoleObject(string UserUID, string RoleUID, string ObjectUID, bool Visible, bool Enabled)
        {
            return userdao.AddUserRoleObject(UserUID, RoleUID, ObjectUID, Visible, Enabled);
        }

        public void GetChildUsers(User user)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@ParentUID", user.UID);

            user.Users = userdao.GetUsers(prms);
        }

        public int ChangePassword(string UserID, string OldPassword, string NewPassword, string UIDCodeResetPassword = null)
        {
            return userdao.ChangePassword(UserID, OldPassword, NewPassword, UIDCodeResetPassword);
        }

        public int ChangePassword(string UserID, byte[] PasswordHash, string NewPassword, string UIDCodeResetPassword = null)
        {
            return userdao.ChangePassword(UserID, PasswordHash, NewPassword, UIDCodeResetPassword);
        }

        public IList<User> GetUserParents(Hashtable prms)
        {
            return userdao.GetUserParents(prms);
        }

        public IList<UserPortal> GetUserPortals(Hashtable prms)
        {
            return userdao.GetUserPortals(prms);

        }

        public User GetUser(Hashtable prms)
        {
            IList<User> users = userdao.GetUsers(prms);

            if (users.Count > 0)
                return users[0];
            else
                return null;
        }

        public bool UpdateUserPassword(string UserName, string Password)
        {
            int rows = userdao.UpdateUserPassword(UserName, Password);

            if (rows > 0)
                return true;
            else
                return false;
        }

        public User GetUser(string UserUID)
        {
            return userdao.GetUser(UserUID);
        }

        public IList<User> GetUsers(Hashtable prms)
        {
            return userdao.GetUsers(prms);
        }

        public int DeleteUser(string UserUID)
        {
            return userdao.DeleteUser(UserUID);
        }

        public int UpdateUserPortals(string UserUID, string RoleUID, bool Checked)
        {
            return userdao.UpdateUserPortals(UserUID, RoleUID, Checked);
        }

        public int UpdateMerchantUserPortals(string MerchantAppUID, string RoleUID, bool Checked)
        {
            return userdao.UpdateMerchantUserPortals(MerchantAppUID, RoleUID, Checked);
        }

        public int UpdateUserStatus(string UserUID, bool Active)
        {
            return userdao.UpdateUserStatus(UserUID, Active);
        }

        public int InsertUserPortals(string UserUID, string RoleUID, bool Checked)
        {
            return userdao.InsertUserPortals(UserUID, RoleUID, Checked);
        }

        public int UpdateUserRoles(string UserUID, string RoleUID, bool Checked)
        {
            return userdao.UpdateUserRoles(UserUID, RoleUID, Checked);
        }

        public int InsertUserRoles(string UserUID, string RoleUID, bool Checked)
        {
            return userdao.InsertUserRoles(UserUID, RoleUID, Checked);
        }

        public int CopyUserRoles(string UserUID, string RoleUID, bool Checked, string CopyUserUID)
        {
            return userdao.CopyUserRoles(UserUID, RoleUID, Checked, CopyUserUID);
        }

        public int UpdateUser(User user)
        {
            return userdao.UpdateUser(user);
        }

        public void InsertUser(User user)
        {
            userdao.InsertUser(user);
        }

        /// <summary>
        /// Adds user role form for user
        /// </summary>
        /// <param name="userUID"></param>
        /// <param name="roleUID"></param>
        /// <param name="formUID"></param>
        /// <param name="hasAccess"></param>
        public void InsertUserRoleForm(string userUID, string roleUID, string formUID, bool hasAccess)
        {
            userdao.InsertUserRoleForm(userUID, roleUID, formUID, hasAccess);
        }

        public bool HasAccessToPortal(string userUID, string portalUID)
        {
            User user = new User()
            {
                UID = userUID
            };

            Hashtable prms = new Hashtable();
            prms.Add("@UserUID", user.UID);
            user.UserPortals = userdao.GetUserPortals(prms);

            return user.HasAccessToPortal(portalUID);
        }

        /// <summary>
        /// Update ALternativeGAteway key for PXP-12673 by koshlendra 
        /// </summary>
        /// <param name="UserUID"></param>
        /// <param name="Active"></param>
        /// <param name="AltGatewayKey"></param>
        /// <returns></returns>
        public int UpdateAlternativeGatewayKey(string UserUID, bool Enabled, string AltGatewayKey)
        {
            return userdao.UpdateAlternativeGatewayKey(UserUID, Enabled, AltGatewayKey);
        }
        /// <summary>
        /// saves partner channel access for user uid. if an empty list of partner channel IDs is provided,
        /// then user will lose access to all partner channels. See AgentGroup table for list of available
        /// partner channel IDs
        /// </summary>
        /// <param name="userUID">user uid to save channel partner access</param>
        /// <param name="partnerChannels">list of partner channel IDs user will have access to</param>
        public void SavePartnerChannelAccess(string userUID, List<int> partnerChannels)
        {
            userdao.SavePartnerChannelAccess(userUID, partnerChannels);
        }

        public void SaveOfficeAccess(string userUID, List<int> officeAccess)
        {
            userdao.SaveOfficeAccess(userUID, officeAccess);
        }

        public static void LogFormChanges(string dba, string userName, string uid, int id, string portalUID, object original, object current)
        {
            LogFormChanges(dba, userName, uid, id, portalUID, original, current, null);
        }

        public static void LogFormChanges(string dba, string userName, string uid, int id, string portalUID, object original, object current, string typeName)
        {
            if (original == null || current == null)
                return;

            Type type = original.GetType();
            PropertyInfo[] props = type.GetProperties();

            Type type2 = current.GetType();
            PropertyInfo[] props2 = type2.GetProperties();
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < props.Length; i++)
            {

                if (props[i].GetCustomAttributes(typeof(DonotLogParameter), true).Length == 0)
                {
                    object propValue1 = props[i].GetValue(original, null);
                    object propValue2 = props2[i].GetValue(current, null);
                    string s1 = string.Empty;
                    string s2 = string.Empty;


                    if (props[i].PropertyType == typeof(string))
                    {
                        s1 = propValue1 == null ? string.Empty : propValue1.ToString().Trim();
                        s2 = propValue2 == null ? string.Empty : propValue2.ToString().Trim();

                        if (props[i].Name.ToUpper().IndexOf("UID") != -1 && s2 == "-1")
                            s2 = string.Empty;
                    }

                    if (props[i].PropertyType == typeof(decimal))
                    {
                        s1 = propValue1 == null ? string.Empty : Convert.ToDecimal(propValue1).ToString("###,##0.00");
                        s2 = propValue2 == null ? string.Empty : Convert.ToDecimal(propValue2).ToString("###,##0.00");
                    }

                    if (props[i].PropertyType == typeof(int))
                    {
                        s1 = propValue1 == null ? string.Empty : Convert.ToInt32(propValue1).ToString();
                        s2 = propValue2 == null ? string.Empty : Convert.ToInt32(propValue2).ToString();
                    }

                    if (props[i].PropertyType == typeof(bool))
                    {
                        s1 = propValue1 == null ? string.Empty : Convert.ToBoolean(propValue1).ToString();
                        s2 = propValue2 == null ? string.Empty : Convert.ToBoolean(propValue2).ToString();
                    }

                    if (props[i].PropertyType.IsEnum)
                    {
                        s1 = propValue1 == null ? string.Empty : Convert.ToString(propValue1).ToString();
                        s2 = propValue2 == null ? string.Empty : Convert.ToString(propValue2).ToString();
                    }

                    if (s1 != s2)
                    {
                        sb.Append(props[i].Name + ": " + s1 + ", " + s2 + " | ");
                    }
                }
            }

            if (sb.ToString() != string.Empty)
            {
                DataUser data = DataAccess.DataUserDao;
                if (!string.IsNullOrEmpty(typeName))
                {
                    data.InsertChangeLog(dba, userName, uid, id, typeName, sb.ToString(), portalUID);
                }

                else
                {
                    data.InsertChangeLog(dba, userName, uid, id, type.Name, sb.ToString(), portalUID);


                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="user"></param>
        /// <param name="baseurl">the base url of the email link. ie: https://zeus.paysafe.com/ </param>
        /// <returns></returns>
        public static bool InitiateResetPasswordProcess(User user, string baseurl)
        {
            bool ret = false;

            // insert into UserPasswordReset
            string confirmation_key = DataAccess.DataUserDao.InsertUserPasswordReset(user.UID, user.Email);

            if (confirmation_key != "")
            {
                // send email to him.
                ret = UserFacade.SendEmailReset(confirmation_key, baseurl, user);
            }

            return ret;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="user"></param>
        /// <param name="baseurl"></param>
        /// <returns></returns>
        public static bool InitiateApexResetPasswordProcess(User user, string baseurl)
        {
            bool ret = false;

            // insert into UserPasswordReset
            string confirmation_key = DataAccess.DataUserDao.InsertUserPasswordReset(user.UID, user.Email);

            if (confirmation_key != "")
            {
                // send email to him.
                ret = UserFacade.SendApexEmailReset(confirmation_key, baseurl, user);
            }

            return ret;
        }


        private static bool SendEmailReset(string confirmation_key, string baseurl, User user)
        {
            bool ret = false;
            CommonUtility.Template t = new CommonUtility.Template();

            Dictionary<string, string> di = new Dictionary<string, string>();

            di.Add("username", user.UserName);
            di.Add("firstname", user.FirstName);
            di.Add("lastname", user.LastName);
            di.Add("resetlink", string.Format("{0}resetpassword.aspx?c={1}", baseurl, confirmation_key));

            string str = @"
            <span style='font-size: 22.0pt; font-family: Century Gothic; color: #024c8b'>
                <img src='https://www.paymentXP.com/applicationxp/images/PaysafeBannerHeader.jpg' alt='' /></span><br>
            <br>

            <p> <span style='font-size: 11.0pt; font-family: Century Gothic;'>
                Hello [[firstname]] [[lastname]],
                </span>
            </p>

            <p><span style='font-size: 11.0pt; font-family: Century Gothic;'>Please click on the link below to set your <b>Zeus</b> password:</span></p>
            <br>
            <p>
                <span style='font-size: 11.0pt; font-family: Century Gothic;'><b>User Name: </b>[[username]]</span><br>
                <br>
                <span style='font-size: 11.0pt; font-family: Century Gothic;'><b>URL:</b> <a href='[[resetlink]]'>[[resetlink]]</a></span><br>
                <br>
                <p><span style='font-size: 11.0pt; font-family: Century Gothic;'>Thank you for choosing Paysafe.</span></p>
            <br>
            <br>
            <span style='font-size: 8.0pt; font-family: Century Gothic;'>This is an auto generated email. If you have any questions or comments, please contact us at <a href='mailto:merchantsupport@kortpayments.com'>merchantsupport@kortpayments.com</a>, or call us at 1-888-851-7558.<br>
                <br>
                <br>

            
            ";

            string subject = UserFacade.ResetPasswordSubject;
            string body = "";
            string from = Constants.GLOBAL_EMAIL_FROM_ADDRESS;
            string bcc = "";

            if (t.getTemplateAndFill_FromString(str, di, ref body) == true)
            {
                ret = PaymentXP.Facade.MerchantFacade.SendEmail(subject, "", body, from, user.Email, "", bcc, new Hashtable(), "", "");
            }
            else
            {
                throw new Exception(body);
            }

            return ret;

        }

        private static bool SendApexEmailReset(string confirmation_key, string baseurl, User user)
        {
            bool ret = false;
            CommonUtility.Template t = new CommonUtility.Template();

            Dictionary<string, string> di = new Dictionary<string, string>();

            di.Add("username", user.UserName);
            di.Add("firstname", user.FirstName);
            di.Add("lastname", user.LastName);
            di.Add("resetlink", string.Format("{0}resetpassword.aspx?c={1}", baseurl, confirmation_key));

            string str = @"
            <span style='font-size: 22.0pt; font-family: Century Gothic; color: #024c8b'>
                <img src='https://www.paymentXP.com/applicationxp/images/PaysafeBannerHeader.jpg' alt='' /></span><br>
            <br>

            <p> <span style='font-size: 11.0pt; font-family: Century Gothic;'>
                Hello [[firstname]] [[lastname]],
                </span>
            </p>

            <p><span style='font-size: 11.0pt; font-family: Century Gothic;'>Please click on the link below to set your <b>APEX Portal</b> password:</span></p>
            <br>
            <p>
                <span style='font-size: 11.0pt; font-family: Century Gothic;'><b>User Name: </b>[[username]]</span><br>
                <br>
                <span style='font-size: 11.0pt; font-family: Century Gothic;'><b>URL:</b> <a href='[[resetlink]]'>[[resetlink]]</a></span><br>
                <br>
                <p><span style='font-size: 11.0pt; font-family: Century Gothic;'>Thank you for choosing Paysafe.</span></p>
            <br>
            <br>
            <span style='font-size: 8.0pt; font-family: Century Gothic;'>This is an auto generated email. If you have any questions or comments, please contact us at <a href='mailto:merchantsupport@kortpayments.com'>merchantsupport@kortpayments.com</a>, or call us at 1-888-851-7558.<br>
                <br>
                <br>

            
            ";

            string subject = "APEX Portal: Password Reset Request";
            string body = "";
            string from = Constants.GLOBAL_EMAIL_FROM_ADDRESS;
            string bcc = "";

            if (t.getTemplateAndFill_FromString(str, di, ref body) == true)
            {
                ret = PaymentXP.Facade.MerchantFacade.SendEmail(subject, "", body, from, user.Email, "", bcc, new Hashtable(), "", "");
            }
            else
            {
                throw new Exception(body);
            }

            return ret;

        }

        public static bool AuthenticateMerchant(string zid, string merchantKey, string source, string ip)
        {
            merchantKey = CommonUtility.Util.if_s(merchantKey, "");

            bool authenticate = DataMerchantApp.GetInstance().ValidateMerchant(zid, merchantKey);

            DataMerchantApp.GetInstance().LogMerchantAuth(zid, merchantKey, ip, source, authenticate);

            return authenticate;
        }

        public bool IsUserInAccountingRole(Hashtable prms)
        {
            DataUser user = new DataUser();

            return user.IsUserInAccountingRole(prms);
        }
        public string GetRandomPassword(int length = 0)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(RandomString(6, true));
            builder.Append(RandomSpecialCharacters(2));
            builder.Append(RandomNumber(1000, 9999));
            builder.Append(RandomString(4, false));
            return builder.ToString();
        }
        private string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }

        private string RandomSpecialCharacters(int size)
        {
            const string specialChars = "!@#$%&";
            var result = new char[size];

            for (int i = 0; i < size; i++)
            {
                int index = RandomNumber(0, specialChars.Length);
                result[i] = specialChars[index];
            }

            return new string(result);
        }

        // Generate a random number between two numbers    
        private int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }

        public static bool IsUserActive(string userName, ePortals portal)
        {
            UserFacade userFacade = new UserFacade();
            bool isActive = false;
            User activeUser = null;
            Hashtable prms = new Hashtable();
            prms.Add("@UserName", userName);
            activeUser = userFacade.GetUser(prms);
            if (activeUser != null)
            {
                prms = new Hashtable();
                prms.Add("@UserUID", activeUser.UID);
                activeUser.UserPortals = userFacade.GetUserPortals(prms);
                if (activeUser.UserPortals != null)
                {
                    string sPortal = portal.ToString().ToLower();
                    if (portal == ePortals.MERCHANT)
                    {
                        sPortal = "insight";
                    }
                    UserPortal _portal = activeUser.UserPortals.Where(p => p.Name.Trim().ToLower() == sPortal).FirstOrDefault();
                    if (_portal != null)
                    {
                        if (activeUser.HasDBAccess == true && activeUser.Disabled == false && _portal.Enabled == true)
                        {
                            isActive = true;
                        }
                    }
                }
            }
            return isActive;
        }

        public static bool ShowAdvancedReporting(User currentUser, MerchantApp currentMerchant, ePortals portal)
        {
            if (currentUser == null || currentMerchant == null)
            {
                return false;
            }
            if (currentUser.IsInternal || currentUser.IsSuperUser)
            {
                if (portal == ePortals.MERCHANT)
                {
                    //DM-4903 ini
                    if (currentMerchant.UseAdvancedReporting)
                    {
                        return true;
                    }
                    //DM-4903 end
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        public bool UpdateLoginAttempts(string UID, string UserName, string PortalUID, bool HasDBAccess, string IPAddress, bool Success)
        {
            return userdao.UpdateLoginAttempts(UID, UserName, PortalUID, HasDBAccess, IPAddress, Success);
        }

        public int InsertUserDeviceSession(int portalId, string portalUid, string userId, string userUid, string deviceUid, string sessionUid, string userAgent, DateTime sessionExpireDate)
        {
            return userdao.InsertUserDeviceSession(portalId, portalUid, userId, userUid, deviceUid, sessionUid, userAgent, sessionExpireDate);
        }

        public bool IsValidUserDeviceSession(string sessionUid, int portalId, string portalUid, string userId, string userUid, bool isLogin)
        {
            return userdao.IsValidUserDeviceSession(sessionUid, portalId, portalUid, userId, userUid, isLogin);
        }

        public void UpdateCloseUserDeviceSession(string userId, string userUid)
        {
            userdao.UpdateCloseUserDeviceSession(userId, userUid);
        }
    }
}
