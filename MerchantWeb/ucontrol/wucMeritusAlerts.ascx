<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucMeritusAlerts" Codebehind="wucMeritusAlerts.ascx.cs" %>
<%--<marquee scrollamount="1" scrolldelay="150" direction="up" height="80" style="font-family: Verdana;
    font-size: 8pt;" onmouseover="this.stop()" onmouseout="this.start()">
--%>
<div style="text-align:left; height:149px;">
    <asp:Label ID="lblNoAlerts" runat="server" Text=""></asp:Label>
    <asp:BulletedList runat="server" ID="lstAlerts" DisplayMode="HyperLink" Target="_self" CssClass="list2"
        BulletImageUrl="~/images/a4.gif" BulletStyle="CustomImage">
    </asp:BulletedList>
</div>
<%--</marquee>--%>
