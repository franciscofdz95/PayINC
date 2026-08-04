<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmInventory"
    MasterPageFile="~/MasterPageTransactions.master" Title="Manage Inventory" Codebehind="frmInventory.aspx.cs" %>

<%@ Register Src="~/FormPanels/wucSelectInventoryItems.ascx" TagName="wucInventory"
    TagPrefix="uc1" %>
    
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text="Label"></asp:Label>
    <uc1:wucInventory ID="pnlInventory" runat="server" isSelectVisible="false" isSearch="true" />
</asp:Content>
