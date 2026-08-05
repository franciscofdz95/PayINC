<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucMeritusNews" Codebehind="wucMeritusNews.ascx.cs" %>
<%--<marquee scrollamount="1" scrolldelay="150" direction="up" height="80" onmouseover="this.stop()"
    onmouseout="this.start()" style="font-family: Verdana; font-size: 8pt">--%>
<div style="text-align: left; height: 149px;">
    <asp:Label ID="lblNoNews" runat="server" Text=""></asp:Label>
    <asp:BulletedList runat="server" ID="lstNews" DisplayMode="HyperLink" Target="_self"  CssClass="list2"
        BulletImageUrl="~/images/a4.gif" BulletStyle="CustomImage">
    </asp:BulletedList>
</div>
<%--</marquee>--%>
