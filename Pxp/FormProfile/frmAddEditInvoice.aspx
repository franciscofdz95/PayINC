<%@ Page Language="C#" AutoEventWireup="true"
    Inherits="frmAddEditInvoice" MasterPageFile="~/MasterPageTransactions.master"
    Title="Add/Edit Invoice" Codebehind="frmAddEditInvoice.aspx.cs" %>

<%@ Register Src="~/FormPanels/wucAddEditInvoice.ascx" TagName="wucAddEditInvoice" TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucInvoices.ascx" TagName="wucInvoice" TagPrefix="uc2" %>

<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text="Label"></asp:Label>
    <uc1:wucAddEditInvoice ID="pnlInvoice" runat="server" />
    <br />
     <div class="pageheader">
        &nbsp;Invoices
        <hr class="line" />
    </div>
    <uc2:wucInvoice ID="pnlInvoice1" runat="server" isSearch="false" />
</asp:Content>
