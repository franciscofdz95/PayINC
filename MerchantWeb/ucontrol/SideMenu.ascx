<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_SideMenu" Codebehind="SideMenu.ascx.cs" %>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlReports">
    <div class="smheading">
        Reports</div>
    <asp:BulletedList runat="server" ID="blReports" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=0&dt=0&rd=0&">Transaction Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmBatchSummary.aspx">Batch Summary</asp:ListItem>       
        <asp:ListItem Value="~/web/SecureReportForms/frmPxpDailyBatchSummary.aspx">Gateway Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmAdjustmentDetail.aspx?ct=0&dt=0&rd=0&">Adjustment Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmChargebackDetail.aspx?ct=0&dt=0&rd=0&">Chargeback Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=0&dt=0&rd=0&">Pre-Resolved Detail</asp:ListItem>        
        <asp:ListItem Value="~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=0&dt=0&rd=0&">Retrieval Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmFraudDetail.aspx">Fraud Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmFraudDisputeFeeDetail.aspx">Fraud Dispute Fee Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmAchDetail.aspx">ACH Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmDeposits.aspx">Batch Deposits</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmBatchDepositDetails.aspx">Batch Deposit Detail</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmCardTypes.aspx">Card Types</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmStatements.aspx">Statements</asp:ListItem>
    </asp:BulletedList>
    
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" ID="pnlAdvancedReports" Visible="false">
    <div class="smheading">
        Advanced Reports</div>
    <asp:BulletedList runat="server" ID="blAdvReports" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmProcessingHistoryReport.aspx">Processing History</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmAccountSummary.aspx">Account Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmMonthlyThresholdSummary.aspx">Threshold Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmChargebackSummary.aspx">Chargeback Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmPreresolvedSummary.aspx">Pre-Resolved Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmRetrievalSummary.aspx">Retrieval Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmBinDetails.aspx">BIN Details Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmTransactionBreakdown.aspx">Transaction Breakdown</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmChargebackRefund.aspx">CB Returns Comparison</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdvancedReportForms/frmChargebackMonitor.aspx">Chargeback Monitor</asp:ListItem>       
        <asp:ListItem Value="~/web/SecureReportForms/frmBreakdownSummary.aspx">Daily Breakdown</asp:ListItem>
    </asp:BulletedList>
   
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlChargeback">
    <div class="smheading">
        Chargeback Management</div>
    <asp:BulletedList runat="server" ID="blChargeback" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureChargebackForms/frmChargebackQueues.aspx">Case Queues</asp:ListItem>
        <asp:ListItem Value="~/web/SecureChargebackForms/frmChargebackSearch.aspx">Case Search</asp:ListItem>
        <asp:ListItem Value="~/web/SecureChargebackForms/frmChargebackResults.aspx">Case Results</asp:ListItem>
        <asp:ListItem Value="~/web/SecureChargebackForms/frmChargebackRuleset.aspx">Response Templates</asp:ListItem>
        <asp:ListItem Value="~/web/SecureChargebackForms/frmCBReportPosted.aspx">Chargeback Posted Report</asp:ListItem>
        <asp:ListItem Value="~/web/SecureChargebackForms/frmCBReportSummaryUniversal.aspx">Chargeback Code Summary</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="panelRDR">
    <div class="smheading">
        Rapid Dispute Resolution</div>
    <asp:BulletedList runat="server" ID="blRDR" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureRDRForms/frmRDRRules.aspx">RDR Rules</asp:ListItem> 
        <asp:ListItem Value="~/web/SecureRDRForms/frmRDRRulesChangeRequest.aspx">RDR Rule Change Request</asp:ListItem> 
    </asp:BulletedList>
</asp:Panel>

<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlCBRefundReports">
    <div class="smheading">
        CBMS Plus
    </div>
    <asp:BulletedList runat="server" ID="blCBRefundReports" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureReportForms/frmDefenderActivity.aspx">Alerts Summary</asp:ListItem>
        <asp:ListItem Value="~/web/SecureReportForms/frmAlertDetails.aspx">Alerts Detail</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlServices">
    <div class="smheading">
        Services</div>
    <asp:BulletedList runat="server" ID="blServices" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureServiceForms/frmApplications.aspx">Merchant Forms</asp:ListItem>   
        <%-- Ali Khan PXP-6638 22/09/2018 --%>   
        <%--<asp:ListItem Value="~/web/SecureServiceForms/frmMerchantClub.aspx">Merchant Club</asp:ListItem>--%>
        <%-- END Ali Khan PXP-6638 22/09/2018 --%> 
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlSupport">
    <div class="smheading">
        Support
    </div>
    <asp:BulletedList runat="server" ID="blSupport" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureContactForms/frmContactUs.aspx">Contact Us</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlAdmin">
    <div class="smheading">
        Admin</div>
    <asp:BulletedList runat="server" ID="blAdmin" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureAdminForms/frmProfile.aspx">Merchant Profile</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdminForms/frmAddUser.aspx">Users Information</asp:ListItem>
        <asp:ListItem Value="~/web/SecureAdminForms/frmMerchantAlerts.aspx">Merchant Alerts</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlTickets">
    <div class="smheading">
        Tickets</div>
    <asp:BulletedList runat="server" ID="blTickets" DisplayMode="HyperLink">
        <asp:ListItem Value="~/web/SecureTicketForms/frmTicketDetail.aspx?adding=true">Create New Ticket</asp:ListItem>
        <asp:ListItem Value="~/web/SecureTicketForms/frmTicketSearch.aspx?action=open">Open Tickets</asp:ListItem>
       <%-- <asp:ListItem Value="~/web/SecureTicketForms/frmTicketSearch.aspx?action=requiring">Requiring Attention</asp:ListItem>--%>
        <asp:ListItem Value="~/web/SecureTicketForms/frmTicketSearch.aspx?action=inprogress">In Progress</asp:ListItem>
        <asp:ListItem Value="~/web/SecureTicketForms/frmTicketSearch.aspx?action=closed">Closed Tickets</asp:ListItem>
        <asp:ListItem Value="~/web/SecureTicketForms/frmTicketSearch.aspx?action=search">Search Tickets</asp:ListItem>
    </asp:BulletedList>
</asp:Panel>
<asp:Panel runat="server" CssClass="SideMenuNav" Visible="false" ID="pnlLinks">
    <div class="smheading">
        Links</div>
    <asp:BulletedList runat="server" ID="blLinks" Target="_blank" DisplayMode="HyperLink">
        <%--  URL Changed By Ali For PXP-8056 --%>
        <asp:ListItem Value="http://www.paysafe.com">Main Website</asp:ListItem>
        <asp:ListItem Value="https://www.paymentxp.com">Virtual Terminal</asp:ListItem>
    </asp:BulletedList>

    

</asp:Panel>
