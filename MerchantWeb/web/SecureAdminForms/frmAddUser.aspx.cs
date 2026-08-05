using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using Newtonsoft.Json;

public partial class frmAddUser : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Admin;
        this.Master.SetSideMenu = "Users Information";

        // Fady Massoud 10-20-2017
        // PXP-2958 Pentest ( Application ) - Finding #4 :The Insight web application allowed a non-administrative user to add a new user to the account and to view the Merchant Alerts page.
        bool peform = false;
        peform = UserSessions.CurrentUser.IsInternal;

        if (peform == false)
            peform = UserSessions.CurrentUser.IsSuperUser;

        if (peform == false)
            Response.Redirect("~/frmNoAccess.aspx");


        if (!this.IsPostBack)
        {
            this.LoadUserPortals(lstPortals, false);
            this.CurrentObject = null;
            this.LoadUsers();
            this.SelectFirstNode();
            //DM-7343 Nisha Magnani
            cvPassword.ErrorMessage = ConstantFacade.PasswordErrorMessage;
        }
    }

    public void LoadUserPortals(ListControl lst, bool SearchForm)
    {
        User user = this.GetUserParent();

        if (user != null)
        {
            foreach (UserPortal item in user.UserPortals)
            {
                if (item.Enabled)
                    lst.Items.Add(new ListItem(item.Description, item.PortalID.ToUpper()));
            }
        }
    }


    private void LoadUsers()
    {
        User parent = this.GetUserParent();
        IList<User> users = null;
        if (parent != null)
        {
            //ParentUserFullName.Text = parent.FirstLastName;
            ParentUID.Text = parent.UID;
            HookTableUID.Text = parent.HookTableUID;
            HookTableKeyUID.Text = parent.HookTableKeyUID;
            users = this.GetChildUsers(parent);
        }
        uwtUsers.Items.Clear();
        if (users == null || users.Count == 0)
        {
            this.FormNew();
            //Response.Redirect("~/frmNoAccess.aspx");
            return;
        }
        this.LoadTree(users);
    }

    private void SelectFirstNode()
    {
        if (uwtUsers.Items.Count > 0)
        {
            if (uwtUsers.Items.Count > 0)
            {
                uwtUsers.Items[0].Selected = true;
                this.FormShow(uwtUsers.SelectedValue.ToString());
            }
        }
    }

    private User GetUserParent()
    {
        UserFacade facade = new UserFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@UserName", UserSessions.CurrentMerchant.ID);
        User superuser = facade.GetUser(prms);

        if (superuser != null)
        {
            Hashtable p = new Hashtable();
            p.Add("@UserUID", superuser.UID);
            superuser.UserPortals = facade.GetUserPortals(p);
        }
        return superuser;
    }

    private IList<User> GetChildUsers(User superuser)
    {
        UserFacade facade = new UserFacade();
        facade.GetChildUsers(superuser);
        return superuser.Users;
    }

    private void LoadTree(IList<User> users)
    {
        ListItem node = null;
        foreach (User user in users)
        {
            if (user.IsAgent)
                node = new ListItem(user.UserName, user.UID);
            else if (user.IsMerchant)
                node = new ListItem(user.FirstLastName, user.UID);
            else
                node = new ListItem(user.FirstLastName, user.UID);

            uwtUsers.Items.Add(node);
            if (user.Users.Count > 0)
                this.LoadTree(user.Users);
        }
    }

    public override void FormShow(string ID)
    {
        UserFacade facade = new UserFacade();
        User user = facade.GetUser(ID);
        FormBinding.BindObjectToControls(user, pnlDetail);
        FormHandler.SetControlEditMode(pnlDetail, this.EditMode);

        //uwtUsers.Enabled = true;
        Password.Text = user.PasswordMask;
        if (this.EditMode)
        {
            if (user.IsSuperUser)
            {
                HasDBAccess.Enabled = false;
                UserName.Enabled = false;
            }
            else
            {
                HasDBAccess.Enabled = true;
                UserName.Enabled = true;
            }
        }

        foreach (UserPortal item in user.UserPortals)
        {
            ListItem portal = lstPortals.Items.FindByValue(item.PortalID.ToUpper());
            if (portal != null)
                portal.Selected = item.Enabled;
        }

        this.CurrentObject = user;
    }

    public override void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetail);
    }

    public override bool FormSave()
    {
        string OrigPassword = string.Empty;

        if (!this.FormDataCheck())
            return false;


        User user;
        if (this.Adding)
        {
            user = new User();
        }
        else
        {
            user = (User)this.CurrentObject;
            OrigPassword = user.Password;
        }

        FormBinding.BindControlsToObject(user, pnlDetail);

        UserFacade facade = new UserFacade();
        User user2 = UserSessions.CurrentUser;
        user.UserModified = user2.UserName;
        user.UserCreated = user2.UserName;

        //DM-4764 alamadrid

        if (!this.Adding)
        {
            bool diffPassword = false;
            if (Password.Text.Trim().ToUpper() != user.PasswordMask.ToUpper())
            {
                user.Password = Password.Text;
                diffPassword = true;
            }
            else
                user.Password = OrigPassword;


            if (!string.IsNullOrWhiteSpace(user.OktaUserID))
            {
                Okta.Sdk.Model.User oktaUser = Paysafe.TwoFactorAuth.Client.User.Instance.SwitchStatusUser(user.OktaUserID, user.HasDBAccess, UserSessions.PortalUID);
                if (oktaUser != null)
                {
                    if (oktaUser.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_ACTIVE))
                        user.IsMFAActive = true;
                    else
                        user.IsMFAActive = false;

                    Paysafe.TwoFactorAuth.Client.User.Instance.UpdateUser(oktaUser.Id,
                    new Okta.Sdk.Model.UpdateUserRequest()
                    {
                        Profile = new Okta.Sdk.Model.UserProfile()
                        {
                            FirstName = user.FirstName,
                            LastName = user.LastName,
                            Email = user.Email,
                            Login = user.UserName
                        }
                    }, UserSessions.PortalUID);
                    Paysafe.TwoFactorAuth.Client.Factor.Instance.EnrollActivateEmailFactor(oktaUser.Id, user.Email, UserSessions.PortalUID);
                }
            }
            else if (PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED && user.HasDBAccess)
                CreateAndActivateOktaUser(user, facade.GetRandomPassword(8));


            facade.UpdateUser(user);
            this.SaveUserRoles(false);
            if (diffPassword && PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
            {
                facade.UpdateCloseUserDeviceSession(user.UserID, user.UID);
            }
        }
        else
        {
            user.DefaultRoleUID = "A6A9EB47-6312-4E5A-8342-ACAF457D8322"; //Agent Role
            user.AccessLevelUID = "7b824322-b5a6-4abf-8810-a29ff271d8b6"; //Local Access Level
            user.HookTableUID = "904683f4-094b-4bda-aef2-1bd7931c77d0";

            //BUG FIX: eluxa sets HookTableKeyUID based on whether the current user being a merchant or another user type
            if (UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount) //Corporate Account
            {
                user.HookTableKeyUID = UserSessions.CurrentMerchant.MerchantAppUID;
            }
            else
            {
                user.HookTableKeyUID = UserSessions.CurrentUser.HookTableKeyUID;
            }

            user.ParentUID = this.GetUserParent().UID;
            facade.InsertUser(user);
            this.CurrentObject = user;

            if (user.UID != "-1")
            {
                this.SaveUserRoles(true);
                CreateAndActivateOktaUser(user, facade.GetRandomPassword(8));
                facade.UpdateUser(user);
                this.Adding = false;
            }
        }

        this.SaveUserPortals(true);
        this.LoadUsers();

        ListItem node = uwtUsers.Items.FindByValue(user.UID);
        if (node != null)
        {
            uwtUsers.Items.FindByValue(user.UID).Selected = true;
        }

        this.EditMode = false;
        this.ToggleButtons();

        return true;

    }


    //DM-4764 alamadrid
    private void CreateAndActivateOktaUser(User user, string oktaPwd)
    {
        txtCustomError.Visible = false;

        try
        {
            if (user.UID != null && user.UID != "-1" && PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
            {
                Okta.Sdk.Model.PasswordCredential oktaPassword = new Okta.Sdk.Model.PasswordCredential() { Value = oktaPwd };
                Okta.Sdk.Model.CreateUserRequest createUserRequest = new Okta.Sdk.Model.CreateUserRequest()
                {
                    Profile = new Okta.Sdk.Model.UserProfile(),
                    Credentials = new Okta.Sdk.Model.UserCredentials()
                };
                createUserRequest.Profile.FirstName = user.FirstName;
                createUserRequest.Profile.LastName = user.LastName;
                createUserRequest.Profile.Login = user.UserName;
                createUserRequest.Profile.Email = user.Email;
                createUserRequest.Profile.UserType = PaymentXP.BusinessObjects.Constants.OKTA_USERTYPE_MERCHANT;
                createUserRequest.Credentials.Password = oktaPassword;
                createUserRequest.GroupIds = new List<string>() { PaymentXP.BusinessObjects.Constants.MFA_GROUP };

                //Ani: DM-5294
                Okta.Sdk.Model.User responseUser = Paysafe.TwoFactorAuth.Client.User.Instance.CreateUser(createUserRequest, portalUID: UserSessions.PortalUID);
                if (responseUser != null)
                {
                    user.IsMFAEnabled = PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED;
                    user.OktaUserID = responseUser.Id;
                    user.OktaPassword = oktaPwd;
                    user.MFAGroupID = PaymentXP.BusinessObjects.Constants.MFA_GROUP;
                    user.IsMFAActive = true;
                }
                else
                {
                    txtCustomError.Visible = true;
                    txtCustomError.Text = "User creation is not successful. Please contact Administrator.";
                }
            }
        }
        catch (Exception exc)
        {
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error("Unable to create okta user " + user.UserName + " " + exc.Message);
            throw exc;
        }
    }

    public override bool FormDataCheck()
    {
        if (!Password.Text.Equals("********"))
        {
            string error_password = CommonUtility.Validation.PasswordCheck(Password.Text);

            if (!string.IsNullOrEmpty(error_password))
            {
                cvPassword.Enabled = true;
                cvPassword.IsValid = false;
                cvPassword.ErrorMessage = error_password;
            }
            else
            {
                cvPassword.Enabled = false;
                cvPassword.IsValid = true;
                cvPassword.ErrorMessage = "";
            }
        }

        return Page.IsValid;
    }

    public bool SaveUserRoles(bool IsAdding)
    {
        bool perform = false;
        User user = (User)this.CurrentObject;
        try
        {
            UserFacade facade = new UserFacade();
            if (IsAdding)
            {
                facade.InsertUserRoles(user.UID, "A6A9EB47-6312-4E5A-8342-ACAF457D8322", true); //Add Agent Role
            }
            perform = true;
        }
        catch (Exception exc)
        {
            perform = false;
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error("Unable to save user roles " + user.UserName + " " + exc.Message);
            throw exc;
        }
        return perform;
    }

    public bool SaveUserPortals(bool IsAdding)
    {
        User user = (User)this.CurrentObject;
        try
        {
            UserFacade facade = new UserFacade();
            foreach (ListItem item in lstPortals.Items)
            {
                facade.InsertUserPortals(user.UID, item.Value, item.Selected);
            }
            return true;
        }
        catch (Exception exc)
        {            
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error("Unable to save user portals " + user.UserName + " " + exc.Message);
            throw exc;
        }
    }


    public override bool FormDelete()
    {
        User user = (User)this.CurrentObject;
        if (user == null)
            return false;

        UserFacade facade = new UserFacade();
        int rows = facade.DeleteUser(user.UID);
        if (rows > 0)
        {
            return true;
        }
        else
            return false;
    }


    public override void ToggleButtons()
    {
        btnEdit.Enabled = !btnEdit.Enabled;
        btnNew.Enabled = !btnNew.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnCancel.Enabled = !btnCancel.Enabled;

        uwtUsers.Enabled = !uwtUsers.Enabled;
        //Niranjan: For PXP-2987 TLS 1.2 Insight
        //Below Code added to solve issue which occurs due to TLS 1.2
        //Ref URL- https://forums.asp.net/t/1962474.aspx?listbox+enable+false+not+working 
        if (uwtUsers.Enabled == false)
        {
            uwtUsers.Attributes.Add("disabled", "true");
        }
        else
        {
            uwtUsers.Attributes.Remove("disabled");
        }
    }

    public override void FormNew()
    {
        this.FormClear();
        ListItem node = uwtUsers.SelectedItem;
        HasDBAccess.Checked = true;
        this.Adding = true;
        this.EditMode = true;
        UserName.Enabled = true;

        FormHandler.SetControlEditMode(pnlDetail, this.EditMode);
        this.ToggleButtons();

        if (this.CurrentObject != null && node != null)
        {
            User user = (User)this.CurrentObject;
            if (user.IsAgent || user.IsMerchant) //Agent and Merchant
            {
                //ParentUserFullName.Text = node.Text;
                ParentUID.Text = node.Value.ToString();
                HookTableUID.Text = user.HookTableUID;
                HookTableKeyUID.Text = user.HookTableKeyUID;
                HookTableUID.Enabled = false;
                HookTableKeyUID.Enabled = false;
            }
            else
            {
                HookTableUID.Enabled = true;
                HookTableKeyUID.Enabled = true;
            }
        }
    }

    public override void FormCancel()
    {
        this.EditMode = false;
        if (!string.IsNullOrEmpty(uwtUsers.SelectedValue))
            FormShow(uwtUsers.SelectedValue.ToString());
        else
        {
            uwtUsers.SelectedIndex = 0;
            FormShow(uwtUsers.Items[0].Value.ToString());
        }
        this.Adding = false;
        this.ToggleButtons();
    }

    protected void tbrTools_ButtonClicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;

        string url = string.Empty;
        switch (btn.Text)
        {
            case "New":
                this.FormNew();
                break;
            case "Save":
                if (this.FormSave())
                    this.FormShow(uwtUsers.SelectedValue.ToString());
                break;
            case "Cancel":
                if (this.CurrentObject == null)
                {
                    Response.Redirect("frmAddUser.aspx?");
                }
                else
                    this.FormCancel();

                break;
            case "Edit":
                if (this.CurrentObject == null)
                    return;

                this.EditMode = true;
                this.FormShow(uwtUsers.SelectedValue.ToString());
                this.ToggleButtons();
                break;
        }
    }

    protected void uwtUsers_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (uwtUsers.SelectedValue.ToString())
        {
            case "-1":
            case "-2":
            case "-3":
                this.SelectFirstNode();
                break;
            default:
                this.FormShow(uwtUsers.SelectedValue.ToString());
                break;
        }
    }

    protected void FormDataCheck(object source, ServerValidateEventArgs args)
    {
        UserFacade facade = new UserFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@UserName", UserName.Text.Trim());
        User user = facade.GetUser(prms);

        if (Adding)
        {
            if (user != null)
                args.IsValid = false;
        }
        else
        {
            if (user != null && user.UID != uwtUsers.SelectedValue)
                args.IsValid = false;
        }
    }
}
