<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="FormTickets_frmTicketDetail" Title="Untitled Page" Codebehind="frmTicketDetail.aspx.cs" %>

<%@ Register Src="../FormPanels/wucTicket.ascx" TagName="wucTicket" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        Do you have an issue that needs to be resolved? Please create a ticket here.
    </asp:Panel>
    <div style="padding: 0px 0px 20px 10px;">
        <uc1:wucTicket ID="WucTicket1" runat="server"></uc1:wucTicket>
    </div>
    <div style="height: 15px; clear: both;">
        <!-- -->
    </div>
</asp:Content>
