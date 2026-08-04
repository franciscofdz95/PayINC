<%@ Page Title="Products" Language="C#" MasterPageFile="~/MasterPageTransactions.master"
    AutoEventWireup="true" CodeBehind="frmProducts.aspx.cs" Inherits="pxp.FormHome.frmProducts" %>

<%@ Register Src="../FormPanels/wucProductSubscription.ascx" TagName="wucProductSubscription" TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:wucProductSubscription ID="wucProductSubscription1" runat="server" />
</asp:Content>
