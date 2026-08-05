<%@ Page Language="C#" MasterPageFile="~/MasterPageLogin.master" Theme="" AutoEventWireup="true" Inherits="frmLogin" Title="Login" CodeBehind="frmLogin.aspx.cs" %>

<%@ Register Src="~/ucontrol/wucMeritusAlerts.ascx" TagName="wucMeritusAlerts" TagPrefix="uc1" %>
<%@ Register Src="~/ucontrol/wucMeritusNews.ascx" TagName="wucMeritusNews" TagPrefix="uc2" %>
<%@ MasterType VirtualPath="~/MasterPageLogin.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        function SetFocus() {
            document.getElementById('<%=txtLoginID.ClientID %>').focus();
        }
        window.onload = SetFocus;
    </script>
    <%-- Update Design for PXP-6982 by Ali Khan --%>
    <div class="col-lg-6 col-12 page-left">
        <h2 class="welcome-msg">Welcome to the Insight Portal</h2>
    </div>
    <div class="col-lg-6 col-12 page-right">
        <div align="left">
            <asp:ValidationSummary ID="ValidationSummary1" CssClass="error" runat="server"></asp:ValidationSummary>
            <asp:TextBox ID="txtCustomError" Width="485px" Height="60px" CssClass="error" runat="server" MaxLength="500" Visible="false"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:TextBox ID="txtLoginID" runat="server" CssClass="form-control" placeholder="Login ID" MaxLength="50"></asp:TextBox>
            <span class="highlight"></span>
            <span class="bar"></span>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtLoginID"
                Display="None" ErrorMessage="Login ID is required."></asp:RequiredFieldValidator>
        </div>
        <div class="form-group">
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" placeholder="Password" TextMode="Password" MaxLength="100"></asp:TextBox>
            <span class="highlight"></span>
            <span class="bar"></span>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPassword"
                Display="None" ErrorMessage="Password is required."></asp:RequiredFieldValidator>
        </div>
        <div class="row form-group forgot-password">
            <div class="col-lg-12 col-12 text-right">
                <asp:HyperLink runat="server" NavigateUrl="~/ResetPassword.aspx" ID="hypResetPassword">Reset Password</asp:HyperLink>
            </div>
        </div>
        <div class="row form-group text-right  login">
            <div class="col-lg-12 col-12 text-md-right">
                <asp:Button ID="btnLogin" runat="server" Text="Log In" OnClick="btnLogin_Click" CssClass="btn btn-primary" />
            </div>
        </div>
    </div>
    <%-- Update Design for PXP-6982 by Ali Khan --%>
</asp:Content>
