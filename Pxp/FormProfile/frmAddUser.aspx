<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmAddUser" Title="Add Users" Codebehind="frmAddUser.aspx.cs" %>

<%@ Register Src="../FormPanels/wucAddUsers.ascx" TagName="wucAddUsers" TagPrefix="uc1" %>

<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:wucAddUsers ID="WucAddUsers1" runat="server" />
   
</asp:Content>
