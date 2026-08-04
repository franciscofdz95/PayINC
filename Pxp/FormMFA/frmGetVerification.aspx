<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageMFA.Master" AutoEventWireup="true" CodeBehind="frmGetVerification.aspx.cs" Inherits="pxp.FormMFA.frmGetVerification" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="imgLogo">
        <asp:Image ID="imgLogo" runat="server" AlternateText="KORT" ImageUrl="~/images/KortWhiteLogo.png" />
    </div>
    <div class="content">
        <div class="box">
            <div class="container">
                <h1>How to authenticate?</h1>
                <div class="spacer-bottom-5"></div>
                <asp:Panel ID="pnlEmail" runat="server">
                    <h2>Verification by email</h2>
                    <p>Verify your account with a code sent to your email.</p>
                    <br />
                    <asp:Button ID="btnSendEmail" runat="server" class="btn-primary" Text="Continue with email" OnClick="btnSendEmail_Click" />
                    <div class="spacer-bottom-5"></div>
                </asp:Panel>
                <asp:LinkButton ID="lnkSignIn" runat="server" class="link-btn" OnClick="lnkSignIn_Click">Back to sign in</asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>