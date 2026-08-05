<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_wucLogin" Codebehind="wucLogin.ascx.cs" %>

<script language='JavaScript' type="text/javascript">
        function SetFocus()
        {
            if(document.getElementById('<%=txtLoginID.ClientID %>') != null)
                document.getElementById('<%=txtLoginID.ClientID %>').focus();
        }
        window.onload = SetFocus;
</script>

<asp:Panel runat="server" ID="pnlLogin">
    <div id="user-login-form">
        <div class="form-item" id="edit-name-wrapper">
            <asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>
            <table align="center">
                <tr>
                    <td>
                        <label for="edit-name">
                            Login ID:</label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtLoginID" runat="server" Width="120px" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtLoginID"
                            Display="None" ErrorMessage="Login ID is required."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label for="edit-pass">
                            Password:</label></td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="120px" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPassword"
                            Display="None" ErrorMessage="Password is required."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:CustomValidator runat="Server" ID="CV2" ControlToValidate="txtPassword" Display="None"
                            ErrorMessage="Invalid Username/Password." OnServerValidate="FormDataCheck"></asp:CustomValidator>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="btnLogin" runat="server" Text="Log In" OnClick="btnLogin_Click" CssClass="form-submit" /></td>
                </tr>
                <tr>
                    <td align="center" style="padding: 11px 0px;">
                        <asp:HyperLink runat="server" ID="hypResetPassword" NavigateUrl="~/ResetPassword.aspx">Reset Password</asp:HyperLink></td>
                </tr>
            </table>
        </div>
    </div>
</asp:Panel>
<asp:Panel Visible="false" runat="server" ID="Panel1">
    <b>Welcome</b>
    <br />
    <asp:Label runat="server" ID="title"></asp:Label>
</asp:Panel>
