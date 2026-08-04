<%@ Page Language="C#" MasterPageFile="~/MasterPageAdmin.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmAddUserCorp" Title="Add Users" Codebehind="frmAddUserCorp.aspx.cs" %>

<%@ Register Src="../FormPanels/wucAddUsers.ascx" TagName="wucAddUsers" TagPrefix="uc1" %>

<%@ MasterType VirtualPath="~/MasterPageAdmin.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:wucAddUsers ID="WucAddUsers1" runat="server" />
   
</asp:Content>
