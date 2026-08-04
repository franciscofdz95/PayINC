<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmAchReturns" Title="Return Details" Codebehind="frmAchReturns.aspx.cs" %>

<%@ Register Src="../FormPanels/wucACHReturnGrid2.ascx" TagName="wucACHReturnGrid2"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <p>
        <asp:Label ID="lblMessage" runat="server" Font-Bold="True" Font-Size="Medium"></asp:Label>
        &nbsp;
        <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
    </p>
    <uc1:wucACHReturnGrid2 ID="grdACHSales" runat="server" />
    <br />
    <uc1:wucACHReturnGrid2 ID="grdACHCredit" runat="server" />
</asp:Content>
