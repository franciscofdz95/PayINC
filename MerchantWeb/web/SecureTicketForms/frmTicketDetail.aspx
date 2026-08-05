<%@ Page Language="C#" MasterPageFile="~/MasterPageTicket.master" AutoEventWireup="true" Inherits="web_SecureTicketForms_frmTicketDetail"
    Title="Tickets" Codebehind="frmTicketDetail.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucTicket.ascx" TagName="wucTicket" TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/MasterPageTicket.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="padding: 0px 0px 20px 10px;">
        <uc1:wucTicket ID="WucTicket1" runat="server"></uc1:wucTicket>
    </div>
    <div style="height: 15px; clear: both;">
        <!-- -->
    </div>
</asp:Content>
