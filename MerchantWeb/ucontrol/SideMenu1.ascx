<%@ Control Language="C#" AutoEventWireup="true" Inherits="SideMenu1" CodeBehind="SideMenu1.ascx.cs" %>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlMerchant"
    Style="vertical-align: top;">
    <div class="smheading">
        Merchants
    </div>
    <asp:BulletedList runat="server" ID="blMerchant" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureHomeForms/frmSelectMerchant.aspx">Select Merchants</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlReports"
    Style="vertical-align: top;">
    <div class="smheading">
        Reports
    </div>
    <asp:BulletedList runat="server" ID="blReports" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureHomeForms/frmCorporateSummary.aspx">Corporate Summary</asp:ListItem>
    </asp:BulletedList>
    <asp:BulletedList runat="server" ID="blAdvReports" DisplayMode="hyperlink">
        <asp:ListItem Value="~/web/SecureHomeForms/frmCorporateThresholdSummary.aspx">Threshold Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureHomeForms/frmCorporateOverview.aspx">Corporate Overview</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlLinks">
    <div class="smheading">
        Links
    </div>
    <asp:BulletedList runat="server" ID="blLinks" Target="_blank" DisplayMode="HyperLink">
        <%-- URL Changed By Ali For PXP-8056 --%>
        <asp:ListItem Value="http://www.paysafe.com">Main Website</asp:ListItem>
        <asp:ListItem Value="https://www.paymentxp.com">Virtual Terminal</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlChargeback">
    <div class="smheading">
        CBMS
    </div>
    <asp:BulletedList runat="server" ID="blChargeback" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureChargebackForms/frmChargebackAdminSearch.aspx">Search Chargebacks</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
