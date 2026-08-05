<%@ Page Language="C#" MasterPageFile="~/MasterPageLogin.master" AutoEventWireup="true" Inherits="ResetPassword" Theme="" Title="Untitled Page" Codebehind="ResetPassword.aspx.cs" %>

<%@ Register Src="ucontrol/ResetPassword.ascx" TagName="ResetPassword" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- Forget/Reset Password Updated design PXP-6982 --%>
           <uc1:ResetPassword ID="ResetPassword1" runat="server" /> 
    <%-- END Forget/Reset Password Updated design PXP-6982 --%>   
</asp:Content>
