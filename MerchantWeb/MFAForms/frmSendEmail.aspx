<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageMFA.Master" AutoEventWireup="true" CodeBehind="frmSendEmail.aspx.cs" Inherits="MerchantWeb.MFAForms.frmSendEmail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="imgLogo">
    <asp:Image ID="imgLogo" runat="server" AlternateText="KORT" ImageUrl="~/images/KortWhiteLogo.png" />
</div>
<div class="content">
    <div class="box">
        <div class="container">
            <asp:Image ID="iconemail" CssClass="icon_email" runat="server" AlternateText="KORT" ImageUrl="~/images/kort_icon_email.png" />

           <h2>Get a verification email</h2>
            <p><asp:Label ID="lblEmail" runat="server"></asp:Label></p>
            <br />
             <p>Send a verification email by clicking on "Send me an email".</p>

            <br />
             <asp:Button ID="btnSendEmail" runat="server" class="btn-primary" Text="Send me an email" OnClick="btnSendEmail_Click" />
           <div class="spacer-bottom-5"></div>
        </div>

    </div>
</div> 
</asp:Content>
