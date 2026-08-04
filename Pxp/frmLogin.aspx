<%@ Page Language="C#" MasterPageFile="~/MasterPageLogin.master" Theme="" AutoEventWireup="true" Inherits="frmLogin" Title="Login" CodeBehind="frmLogin.aspx.cs" %>

<asp:Content ID="cntHead" ContentPlaceHolderID="cphHeader" runat="server">
    <script type="text/javascript" language="javascript">
        function SetFocus() {
            document.getElementById('<%=txtLoginID.ClientID %>').focus();
        }
        window.onload = SetFocus;
    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%-- Update Design for PXP-6983 by Anuj Kumar --%>
    <div class="col-lg-6 col-12 page-left">
        <h2 class="welcome-msg">Welcome to the Payment XP Portal</h2>
    </div>
    <div class="col-lg-6 col-12 page-right">
        <div align="left">
            <asp:ValidationSummary ID="ValidationSummary1" CssClass="error" runat="server"></asp:ValidationSummary>
            <asp:TextBox ID="txtCustomError" Width="485px" Height="60px" CssClass="error" runat="server" MaxLength="500" Visible="false"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:TextBox ID="txtLoginID" runat="server" MaxLength="50" autocomplete="off" CssClass="form-control" placeholder="Username"></asp:TextBox>
            <span class="highlight"></span>
            <span class="bar"></span>
             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtLoginID"
                Display="None" ErrorMessage="Login ID is required."></asp:RequiredFieldValidator>
        </div>
        <div class="form-group">
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" CssClass="form-control" placeholder="Password" autocomplete="off"></asp:TextBox>
            <span class="highlight"></span>
            <span class="bar"></span>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPassword"
                Display="None" ErrorMessage="Password is required."></asp:RequiredFieldValidator>
        </div>
        <div class="row form-group forgot-password">
            <div class="col-lg-12 col-12 text-right">
                <asp:HyperLink ID="lnkGetPassword" TabIndex="-1" runat="server" NavigateUrl="~/GetPassword.aspx">Forgot password?</asp:HyperLink>
            </div>
        </div>
        <div class="row form-group text-right login">
            <div class="col-lg-12 col-12 text-md-right">
                <asp:Button ID="btnLogin" runat="server" Text="SIGN IN"
                    CssClass="btn btn-primary" OnClick="btnLogin_Click" />
            </div>
        </div>
    </div>
     <%-- End Update Design for PXP-6983 by Anuj Kumar --%>
</asp:Content>
