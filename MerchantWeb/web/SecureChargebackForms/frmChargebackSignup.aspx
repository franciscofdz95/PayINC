<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackSignup"
    Title="Untitled Page" Codebehind="frmChargebackSignup.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Chargeback Management System Signup
    </div>
    <div style="padding: 0px 0px 0px 20px;">
        <p>
            You are currently not enrolled in our Chargeback Management System.
        </p>
        <p>
            Terms and Conditions.
        </p>
        <p>
            <asp:Button runat="server" ID="btnSignup" Text="Sign Up" OnClick="btnSignup_Click" />
        </p>
        <p>
            <asp:HyperLink runat="server" ID="hypBack" NavigateUrl="~/web/SecureReportForms/frmChargebackDetail.aspx">Back</asp:HyperLink>
        </p>
    </div>
</asp:Content>
