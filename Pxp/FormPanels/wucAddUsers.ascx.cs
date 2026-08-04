using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using System.Text;
using Newtonsoft.Json;

public partial class wucAddUsers : wucBaseDataEntry
{
    public IList<UserPermissions> lstPermissions
    {
        get { return (List<UserPermissions>)Session["lstPermissions"]; }
        set { Session["lstPermissions"] = value; }
    }


    protected void wucAddUsers_PreRender(object sender, EventArgs e)
    {
        btnCancel.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
        btnEdit.CssClass = btnEdit.Enabled ? "button" : "buttondisabled";
        btnNew.CssClass = btnNew.Enabled ? "button" : "buttondisabled";
        btnSave.CssClass = btnSave.Enabled ? "button" : "buttondisabled";

        if (UserSessions.CurrentMerchant != null)
        {

            if (Convert.ToInt32(UserSessions.CurrentMerchant.ID.Trim().ToString()) == Convert.ToInt32(ConfigurationManager.AppSettings["DemoAccount"].Trim().ToString()))
            {
                FormHandler.DisableRequiredControlsDemo(pnlTools, false);

            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.PreRender += wucAddUsers_PreRender;

        if (!this.IsPostBack)
        {
            //if (UserSessions.CurrentUser.IsCorporateAccount)
            //    hypChangeLogs.Visible = false;

            //if (UserSessions.CurrentUser.IsInternal) //disable buttons for internal users
            //    pnlTools.Visible = false;

            ///this page is available only for Internal users or superusers.
            bool perform = false;

            perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            if (perform == false)
                Response.Redirect("~/frmNoAccess.aspx");

            //if (UserSessions.CurrentPrivateLabel != null)
            //    LookupHandler.LoadCustomers(CustomerUID, false);

            //pnlCustomer.Visible = UserSessions.CurrentMerchant.PLEnabled;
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

        foreach (UserPortal item in user.UserPortals)
        {
            if (item.Enabled)
                lst.Items.Add(new ListItem(item.Description, item.PortalID.ToUpper()));
        }
    }

    private void LoadUsers()
    {
        User parent = this.GetUserParent();
        IList<User> users = null;

        if (parent != null)
        {

            ParentUID.Text = parent.UID;
            HookTableUID.Text = parent.HookTableUID;
            HookTableKeyUID.Text = parent.HookTableKeyUID;
            users = this.GetChildUsers(parent);
        }

        uwtUsers.Items.Clear();

        if (users.Count == 0)
        {
            FormNew();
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

        if (UserSessions.CurrentUser.IsCorporateAccount)
            prms.Add("@UserName", UserSessions.CurrentUser.UserName); //super user
        else
            prms.Add("@UserName", UserSessions.CurrentMerchant.ID);

        User superuser = facade.GetUser(prms);

        Hashtable p = new Hashtable();
        p.Add("@UserUID", superuser.UID);
        superuser.UserPortals = facade.GetUserPortals(p);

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
            node = new ListItem(user.UserName, user.UID);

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
        uwtUsers.Enabled = true;
        grdObject.Enabled = this.EditMode;
        Password.Text = user.PasswordMask;
        EmailReceipt.Checked = user.EmailReceipt;
        if (this.EditMode && this.Adding)
        {
            UserName.Enabled = true;
            //if (user.IsSuperUser)
            //    UserName.Enabled = false;
            //else
            //    UserName.Enabled = true;
        }
        else
            UserName.Enabled = false;

        this.LoadUserObjectPermissions(user);

        foreach (UserPortal item in user.UserPortals)
        {
            ListItem portal = lstPortals.Items.FindByValue(item.PortalID.ToUpper());
            if (portal != null)
                portal.Selected = item.Enabled;
        }

        // on select, we clone our object.
        user.CloneUser();
        this.CurrentObject = user;

        //hypChangeLogs.NavigateUrl = string.Format("{0}FormReports/frmChangeLogs.aspx?ObjectName=Users&UID={1}&ID={2}&PostBackURL={3}"
        //            , WebUtil.GetBaseUrl()
        //            , Server.UrlEncode(user.UID)
        //            , Server.UrlEncode(user.UserName)
        //            , Server.UrlEncode(WebUtil.GetMyUrl())
        //            );

        //hypChangeLogs.Text = hypChangeLogs.NavigateUrl;

    }

    public override void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetail);
        grdObject.DataSource = null;
        grdObject.DataBind();
    }

    public override bool FormSave()
    {
        txtCustomError.Visible = false;
        // NOTE: we never store the actual password. on update, we just send the mask. on insert, we send the real password.
        if (!this.FormDataCheck())
            return false;

        try
        {
            string origPassword = string.Empty;
            User user;

            if (this.Adding)
            {
                user = new User();
            }
            else
            {
                user = (User)this.CurrentObject;
                origPassword = user.Password;
            }

            //BUG FIX: eluxa - BindControlsToObject sets the user password to the masked characters in the Password textbox
            FormBinding.BindControlsToObject(user, pnlDetail);

            UserFacade facade = new UserFacade();
            User user2 = UserSessions.CurrentUser;
            user.UserModified = user2.UserName;
            user.UserCreated = user2.UserName;
            user.EmailReceipt = EmailReceipt.Checked;

            //alamadrid DM-4773
            if (!this.Adding)
            {
                bool diffPassword = false;
                if (Password.Text.Trim().ToUpper() != user.PasswordMask.ToUpper())
                {
                    // a new password was entered
                    user.Password = Password.Text;
                    user.ChangePwdDate = DateTime.Now.AddDays(90); // add 90 days.
                    user.LoginAttempts = 0; // reset login attempts
                    diffPassword = true;
                }
                else
                {
                    user.Password = origPassword;
                }


                if (!string.IsNullOrWhiteSpace(user.OktaUserID))
                {
                    UpdateOktaUser(ref user);
                }
                else if (PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED && user.HasDBAccess)
                {
                    CreateOktaUser(ref user, facade.GetRandomPassword(8));
                }

                facade.UpdateUser(user);
                this.UpdateUserObjectPermissions();
                if (diffPassword && PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
                {
                    facade.UpdateCloseUserDeviceSession(user.UserID, user.UID);
                }

                // IF CHANGNES, THEN ADD HERE
                this.SaveUserPortals();

                FormBinding.BindControlsToObject(user, pnlDetail);

                string changes = user.GetChangedValues();

                if (!string.IsNullOrEmpty(changes))
                {
                    if (UserSessions.CurrentMerchant == null)
                        DataUser.GetInstance().InsertChangeLog(
                            user.UserName
                            , UserSessions.CurrentUser.UserName
                            , user.UID
                            , user.UserName
                            , "Users"
                            , changes, Constants.PORTAL_PAYMENTXP);
                    else
                        DataUser.GetInstance().InsertChangeLog(
                           UserSessions.CurrentMerchant.BusinessDBAName
                            , UserSessions.CurrentUser.UserName
                            , user.UID
                            , user.UserName
                            , "Users"
                            , changes, Constants.PORTAL_PAYMENTXP);
                }

                wucMessage1.AddMessageStatus("Information successfully saved for User Name: " + user.UserName);

            }
            else
            {
                user.DefaultRoleUID = Constants.ROLE_MERCHANT;
                user.AccessLevelUID = "7b824322-b5a6-4abf-8810-a29ff271d8b6";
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
                    this.SaveUserRoles();
                    this.SaveUserPortals();

                    this.AddUserObjectPermissions(user.UID, user.DefaultRoleUID);
                    this.Adding = false;

                    //alamadrid DM-4763
                    if (Constants.IS_MFA_ENABLED)
                    {
                        CreateOktaUser(ref user, facade.GetRandomPassword(8));
                        facade.UpdateUser(user);
                    }

                    wucMessage1.AddMessageStatus("Success. New user added: " + user.UserName);
                }
                else
                {
                    wucMessage1.AddMessageError("Error. Could not add new user: " + user.UserName);
                }
            }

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
        catch (Exception exc)
        {
            throw exc;
        }
    }

    //alamadrid DM-4763
    private void CreateOktaUser(ref User user, string oktaPwd)
    {
        try
        {
            var oktaUser = Paysafe.TwoFactorAuth.Client.User.Instance.CreateUser(new Okta.Sdk.Model.CreateUserRequest()
            {
                Profile = new Okta.Sdk.Model.UserProfile()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Login = user.UserName,
                    Email = user.Email,
                    UserType = Constants.OKTA_USERTYPE_MERCHANT
                },
                GroupIds = new List<string>() { Constants.MFA_GROUP },
                Credentials = new Okta.Sdk.Model.UserCredentials()
                {
                    Password = new Okta.Sdk.Model.PasswordCredential()
                    {
                        Value = oktaPwd
                    }
                }
            }, portalUID: UserSessions.PortalUID);

            if (oktaUser != null)
            {
                user.IsMFAEnabled = true;
                user.IsMFAActive = true;
                user.OktaUserID = oktaUser.Id;
                user.OktaPassword = oktaPwd;
                user.MFAGroupID = Constants.MFA_GROUP;

            }
            else
            {
                txtCustomError.Visible = true;
                txtCustomError.Text = "User creation is not successful. Please contact Administrator.";
            }
        }
        catch (Exception)
        {
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error(this.GetType().Name + " - [wucAddUsers] ");
            throw;
        }
    }


    //alamadrid DM-4773
    private void UpdateOktaUser(ref User user)
    {
        try
        {
            var oktaUser = Paysafe.TwoFactorAuth.Client.User.Instance.SwitchStatusUser(user.OktaUserID, user.HasDBAccess, UserSessions.PortalUID);

            if (oktaUser == null)
            {
                txtCustomError.Visible = true;
                txtCustomError.Text = "User updating is not successful. Please contact Administrator.";
            }
            else
            {
                if (oktaUser.Status.Equals(Okta.Sdk.Model.UserStatus.ACTIVE))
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
        catch (Exception ex)
        {
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error("Unable to update okta user " + user.UserName + " " + ex.Message);
        }
    }

    private void UpdateUserObjectPermissions()
    {
        UserFacade facade = new UserFacade();
        string changes = string.Empty;
        StringBuilder sb = new StringBuilder();

        foreach (UserPermissions item in lstPermissions)
            item.CloneUserPermissions();

        //Update user object access
        foreach (GridViewRow grdRow in grdObject.Rows)
        {
            lstPermissions[grdRow.RowIndex].Enabled = ((CheckBox)grdRow.FindControl("Enabled")).Checked;
            lstPermissions[grdRow.RowIndex].Visible = Convert.ToBoolean(grdObject.DataKeys[grdRow.RowIndex].Values["Visible"]);

            changes = lstPermissions[grdRow.RowIndex].GetChangedValues();

            if (changes.Trim() != string.Empty)
                sb.Append(changes);

            string UserUID = grdObject.DataKeys[grdRow.RowIndex].Values["UserUID"].ToString();
            string RoleUID = grdObject.DataKeys[grdRow.RowIndex].Values["RoleUID"].ToString();
            string ObjectUID = grdObject.DataKeys[grdRow.RowIndex].Values["ObjectUID"].ToString();
            string FormRefUID = grdObject.DataKeys[grdRow.RowIndex].Values["FormRefUID"].ToString();

            CheckBox chkEnabled = (CheckBox)grdRow.FindControl("Enabled");
            CheckBox chkVisible = (CheckBox)grdRow.FindControl("Visible");



            facade.AddUserRoleObject(UserUID, RoleUID, ObjectUID,
                    Convert.ToBoolean(chkVisible.Checked),
                    Convert.ToBoolean(chkEnabled.Checked));


            if (!(string.IsNullOrEmpty(grdObject.DataKeys[grdRow.RowIndex].Values["FormRefUID"].ToString())))
            {
                facade.InsertUserRoleForm(UserUID, RoleUID, FormRefUID, Convert.ToBoolean(chkEnabled.Checked));




            }
        }


        changes = sb.ToString();
        User user = (User)this.CurrentObject;

        if (!string.IsNullOrEmpty(changes))
        {
            if (UserSessions.CurrentMerchant == null)
                DataUser.GetInstance().InsertChangeLog(
                    user.UserName
                    , UserSessions.CurrentUser.UserName
                    , user.UID
                    , user.UserName
                    , "Users"
                    , changes, Constants.PORTAL_PAYMENTXP);
            else
                DataUser.GetInstance().InsertChangeLog(
                    UserSessions.CurrentMerchant.BusinessDBAName
                    , UserSessions.CurrentUser.UserName
                    , user.UID
                    , user.UserName
                    , "Users"
                    , changes, Constants.PORTAL_PAYMENTXP);
        }
    }

    private void AddUserObjectPermissions(string UserUID, string roleUID)
    {
        UserFacade facade = new UserFacade();

        //Update user object access
        foreach (GridViewRow grdRow in grdObject.Rows)
        {
            facade.AddUserRoleObject(UserUID,
                    grdObject.DataKeys[grdRow.RowIndex].Values["RoleUID"].ToString(),
                    grdObject.DataKeys[grdRow.RowIndex].Values["ObjectUID"].ToString(),
                    Convert.ToBoolean(grdObject.DataKeys[grdRow.RowIndex].Values["Visible"].ToString()),
                    Convert.ToBoolean(((CheckBox)grdRow.FindControl("Enabled")).Checked));

            //BUG FIX: eluxa - code below was added to fix a bug that allowed new users to access any page on PXP
            //regardless of what permissions were assigned to the new user. this is happening because no user role 
            //form permissions were being added and when UserFacade.GetUser gets called for the new user and it will
            //within this page, the stored procedure that runs adds all user role form permissions for the new user
            //and defaults access for all role forms based on the default hasaccess bit assigned to the form.  
            if (!(string.IsNullOrEmpty(grdObject.DataKeys[grdRow.RowIndex].Values["FormRefUID"].ToString())))
            {
                facade.InsertUserRoleForm(UserUID, roleUID,
                    grdObject.DataKeys[grdRow.RowIndex].Values["FormRefUID"].ToString(),
                    Convert.ToBoolean(((CheckBox)grdRow.FindControl("Enabled")).Checked));
            }


        }

    }

    private void SaveUserRoles()
    {
        User user = (User)this.CurrentObject;
        UserFacade facade = new UserFacade();
        facade.InsertUserRoles(user.UID, Constants.ROLE_MERCHANT, true); //Add Merchant Role
    }

    private void SaveUserPortals()
    {
        UserFacade facade = new UserFacade();
        User user = (User)this.CurrentObject;

        foreach (ListItem item in lstPortals.Items)
            facade.InsertUserPortals(user.UID, item.Value, item.Selected);
    }

    //public bool SaveUserPortals(bool IsAdding)
    //{
    //    bool perform = false;

    //    try
    //    {
    //        UserFacade facade = new UserFacade();

    //        if (IsAdding)
    //        {
    //            User user = (User)this.CurrentObject;
    //            facade.InsertUserPortals(user.UID, "4a77c310-4264-45c6-96c1-f7efe61c7d2e", true); //Add PaymentXP
    //        }

    //        perform = true;
    //    }
    //    catch (Exception exc)
    //    {
    //        perform = false;
    //        throw exc;
    //    }

    //    return perform;
    //}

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
        uwtUsers.Enabled = !btnSave.Enabled;
        grdObject.Enabled = btnSave.Enabled;
    }

    public override void FormNew()
    {
        this.FormClear();
        HasDBAccess.Checked = true;
        this.Adding = true;
        this.EditMode = true;
        UserName.Enabled = true;

        FormHandler.SetControlEditMode(pnlDetail, this.EditMode);
        this.ToggleButtons();

        this.LoadRoleObjectPermissions();
        if (this.CurrentObject != null)
        {
            User user = (User)this.CurrentObject;
            if (user.IsAgent || user.IsMerchant) //Agent and Merchant
            {

                ParentUID.Text = user.ParentUID;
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
        if (uwtUsers.Items.Count > 0)
        {
            if (!string.IsNullOrEmpty(uwtUsers.SelectedValue))
                FormShow(uwtUsers.SelectedValue.ToString());
            else
            {
                uwtUsers.SelectedIndex = 0;
                FormShow(uwtUsers.Items[0].Value.ToString());
            }
        }
        this.Adding = false;
        this.ToggleButtons();
    }

    public override bool FormDataCheck()
    {

        if (!Password.Text.Contains("*"))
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
            case "Delete":
                if (this.CurrentObject == null)
                    return;

                if (this.FormDelete())
                {
                    this.LoadUsers();
                    this.SelectFirstNode();
                }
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

    private void LoadUserObjectPermissions(User user)
    {
        UserFacade facade = new UserFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@UserUID", user.UID);
        prms.Add("@RoleUID", Constants.ROLE_MERCHANT);
        prms.Add("@PortalUID", Constants.PORTAL_PAYMENTXP);
        prms.Add("@AllowMerchant", true);

        IList<UserPermissions> objPermission = facade.LoadUserObjectPermissionsAll(prms);
        grdObject.DataSource = objPermission;
        grdObject.DataBind();

        lstPermissions = objPermission;

        EnableAllDefault();
    }

    private void LoadRoleObjectPermissions()
    {
        UserFacade facade = new UserFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@RoleUID", Constants.ROLE_MERCHANT);
        prms.Add("@PortalUID", Constants.PORTAL_PAYMENTXP);
        prms.Add("@AllowMerchant", true);

        IList<UserPermissions> objPermission = facade.LoadRoleObjects(prms);
        grdObject.DataSource = objPermission;
        grdObject.DataBind();

        lstPermissions = objPermission;

        EnableAllDefault();
    }

    protected void grdObject_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                if (DataBinder.Eval(e.Row.DataItem, "UserRoleObjectUID") != null)
                    e.Row.Cells[0].Text = DataBinder.Eval(e.Row.DataItem, "UserRoleObjectUID").ToString();
                else
                    e.Row.Cells[0].Text = "";

                if (DataBinder.Eval(e.Row.DataItem, "UserUID") != null)
                    e.Row.Cells[1].Text = DataBinder.Eval(e.Row.DataItem, "UserUID").ToString();
                else
                    e.Row.Cells[1].Text = "";

                e.Row.Cells[2].Text = DataBinder.Eval(e.Row.DataItem, "ObjectUID").ToString();
                e.Row.Cells[3].Text = DataBinder.Eval(e.Row.DataItem, "RoleUID").ToString();
                e.Row.Cells[4].Text = DataBinder.Eval(e.Row.DataItem, "FormUID").ToString();

                if (DataBinder.Eval(e.Row.DataItem, "FormID") != null)
                    e.Row.Cells[6].Text = DataBinder.Eval(e.Row.DataItem, "FormID").ToString();

                e.Row.Cells[7].Text = DataBinder.Eval(e.Row.DataItem, "ID").ToString();

                if (DataBinder.Eval(e.Row.DataItem, "PortalName") != null)
                    e.Row.Cells[8].Text = DataBinder.Eval(e.Row.DataItem, "PortalName").ToString();

                if (DataBinder.Eval(e.Row.DataItem, "RoleName") != null)
                    e.Row.Cells[9].Text = DataBinder.Eval(e.Row.DataItem, "RoleName").ToString();

                if (DataBinder.Eval(e.Row.DataItem, "FormDesc") != null)
                    e.Row.Cells[10].Text = DataBinder.Eval(e.Row.DataItem, "FormDesc").ToString();

                if (DataBinder.Eval(e.Row.DataItem, "FormRef") != null)
                    e.Row.Cells[11].Text = DataBinder.Eval(e.Row.DataItem, "FormRef").ToString();

                if (DataBinder.Eval(e.Row.DataItem, "FormRefUID") != null)
                    e.Row.Cells[12].Text = DataBinder.Eval(e.Row.DataItem, "FormRefUID").ToString();

                e.Row.Cells[13].Text = DataBinder.Eval(e.Row.DataItem, "ControlDesc").ToString();
                e.Row.Cells[0].Text = DataBinder.Eval(e.Row.DataItem, "ItemKey").ToString();

                CheckBox chk = (CheckBox)e.Row.FindControl("Enabled");
                chk.Checked = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Enabled"));

                CheckBox chk1 = (CheckBox)e.Row.FindControl("Visible");
                chk1.Checked = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Visible"));

                if (!UserSessions.CurrentMerchant.FraudXPOn)
                {
                    if (DataBinder.Eval(e.Row.DataItem, "FormRef").ToString() == "frmIPGeolocation" ||
                        DataBinder.Eval(e.Row.DataItem, "FormRef").ToString() == "frmAdvancedFilters" ||
                        DataBinder.Eval(e.Row.DataItem, "FormRef").ToString() == "frmReview")
                        e.Row.Visible = false;
                }

                break;

            case DataControlRowType.Footer:
                break;

            default:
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

    private void EnableAllDefault()
    {
        if (grdObject.Rows.Count > 0)
        {
            CheckBox chkAll = (CheckBox)grdObject.HeaderRow.FindControl("EnableAll");

            foreach (GridViewRow grdRow in grdObject.Rows)
            {
                CheckBox chk = (CheckBox)grdRow.FindControl("Enabled");

                if (!chk.Checked)
                {
                    chkAll.Checked = false;
                    return;
                }
            }

            chkAll.Checked = true;
        }
    }

}
