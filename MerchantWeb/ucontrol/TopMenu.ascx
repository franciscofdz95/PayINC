<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_TopMenu" CodeBehind="TopMenu.ascx.cs" %>
<div id="header">
    <div class="head-row2" style="width: 940px;">
        <div class="pr-menu">
            <ul class="links primary-links" style="margin-left: 65px;">
                <%-- <li class="first"><a>&nbsp;</a></li>
                <li runat="server" id="liAbout">
                    <asp:HyperLink ID="lnkAbout" NavigateUrl="~/frmLogin.aspx" runat="server"><span>About</span></asp:HyperLink>
                </li>--%>
                <%-- <li runat="server" id="liContact">
                    <asp:HyperLink ID="lnkContactUs" NavigateUrl="~/ContactForms/frmContactUs.aspx" runat="server"><span>&nbsp;&nbsp;Contact Us</span></asp:HyperLink>
                </li>--%>
                <li runat="server" id="liHome">
                    <asp:HyperLink ID="lnkHome" NavigateUrl="~/web/SecureHomeForms/frmHome.aspx" runat="server"><span>Home</span></asp:HyperLink>
                </li>
                <li runat="server" id="liProducts">
                    <asp:HyperLink ID="lnkProducts" NavigateUrl="~/web/SecureProductForms/frmProducts.aspx"
                        runat="server"><span>&nbsp;&nbsp;Products</span></asp:HyperLink></li>
                <li runat="server" id="liServices">
                    <asp:HyperLink ID="lnkServices" NavigateUrl="~/web/SecureServiceForms/frmApplications.aspx"
                        runat="server"><span>&nbsp;&nbsp;Services</span></asp:HyperLink>
                </li>
                <li runat="server" id="liAdmin">
                    <asp:HyperLink ID="lnkAdmin" NavigateUrl="~/web/SecureAdminForms/frmProfile.aspx"
                        runat="server"><span>&nbsp;&nbsp;Admin</span></asp:HyperLink>
                </li>
                <li runat="server" id="liAlerts">
                    <asp:HyperLink ID="lnkAlerts" NavigateUrl="~/ContactForms/frmAlerts.aspx" runat="server"><span>&nbsp;&nbsp;Alerts</span></asp:HyperLink>
                </li>
                <li runat="server" id="liNews">
                    <asp:HyperLink ID="lnkNews" NavigateUrl="~/ContactForms/frmNews.aspx" runat="server"><span>&nbsp;&nbsp;News</span></asp:HyperLink>
                </li>
                <li runat="server" id="liSecureContact">
                    <asp:HyperLink ID="lnkSecureContact" NavigateUrl="~/web/SecureContactForms/frmContactUs.aspx"
                        runat="server"><span>&nbsp;&nbsp;Support</span></asp:HyperLink>
                </li>
            </ul>
        </div>
    </div>
</div>
<div style="height: 16px; clear: both;">
    <!-- -->
</div>
