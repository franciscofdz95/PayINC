<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageMFA.Master" AutoEventWireup="true" CodeBehind="frmGetVerification.aspx.cs" Inherits="MerchantWeb.MFAForms.frmGetVerification" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="imgLogo">
    <asp:Image ID="imgLogo" runat="server" AlternateText="KORT" ImageUrl="~/images/KortWhiteLogo.png" />
</div>
<div class="content">
    <div class="box">
        <div class="container">
            <h1>How to authenticate?</h1>
            <div class="spacer-bottom-5"></div>
            <asp:Panel ID="pnlEmail" runat="server" Visible="false">
                <h2>Verification by email</h2>
                <p>Verify your account with a code sent to your email.</p>
                <br />
                <asp:Button ID="btnSendEmail" runat="server" class="btn-primary" Text="Continue with email" OnClick="btnSendEmail_Click" />
                <div class="spacer-bottom-5"></div>
            </asp:Panel>
            <asp:Panel ID="pnlOktaVerify" runat="server" Visible="false">
                <h2>Okta Verify</h2>
                <p>Okta Verify is an authenticator app installed on your phone, </p>
                <p>used to prove your identity used for access</p>
                <p>
                    <asp:Button ID="btnOktaVerify" runat="server" Text="Continue with Okta Verify" type="button" class="btn-primary" OnClick="btnOktaVerify_Click" />
                </p>
                 <div class="spacer-bottom-5"></div>
            </asp:Panel>
            <asp:Panel ID="pnlPhone" runat="server" Visible="false">
                <h2>Verification by Phone</h2>
                <p>Verify your account with a code sent to your phone.</p>
                <p>
                    <asp:Button ID="btnPhone" runat="server" Text="Continue with Phone" type="button" class="btn-primary" OnClick="btnPhone_Click" />
                </p>
                 <div class="spacer-bottom-5"></div>
            </asp:Panel>
            <asp:LinkButton ID="lnkSignIn" runat="server" class="link-btn" OnClick="lnkSignIn_Click">Back to sign in</asp:LinkButton>
        </div>
    </div>
</div>

</asp:Content>
