<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucMeritusAlerts" Codebehind="wucMeritusAlerts.ascx.cs" %>
<asp:Label ID="lblNoAlerts" runat="server" Text="No Alerts"></asp:Label>
<asp:BulletedList runat="server" ID="lstAlerts" DisplayMode="HyperLink">
</asp:BulletedList>
