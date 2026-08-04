<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPageTransactions.master" Inherits="AddEditInventoryItems"
    Title="Add/Edit Inventory" Codebehind="frmAddEditInventoryItems.aspx.cs" %>

<%@ Register Src="~/FormPanels/wucAddEditInventoryItems.ascx" TagName="wucInventory"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucSelectInventoryItems.ascx" TagName="wucSelectInventory"
    TagPrefix="uc2" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text="Label"></asp:Label>
    <br />
    <div class="pageheader">
        &nbsp;Inventory Information
        <hr class="line" />
    </div>
    <uc1:wucInventory ID="pnlInventory" runat="server" />
    <br />
    <div class="pageheader">
        &nbsp;Inventory Items
        <hr class="line" />
    </div>
    <uc2:wucSelectInventory ID="pnlInventory1" runat="server" isSelectVisible="false"
        isSearch="false" />
</asp:Content>
