<%@ Control Language="C#" AutoEventWireup="True" Inherits="FormPanels_wucMainMenu"
    CodeBehind="wucMainMenu.ascx.cs" %>
<asp:Panel ID="panelMenu" runat="server" CssClass="menublock">
    <asp:Panel runat="server" CssClass="outerblock" ID="pnlVirtualTerminal">
        <div id="virtual_terminal" runat="server" class="toggle_heading mhead">
            <asp:Image runat="server" ID="imgArrow" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            VIRTUAL TERMINAL
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkSales">
                    <asp:HyperLink ID="alnkSales" NavigateUrl="~/FormTransaction/frmPostSale.aspx" runat="server"
                        AccessKey="s" ToolTip="Press Ctrl + Alt + S">Post <u>S</u>ale</asp:HyperLink></li>


                <li runat="server" id="lnkAuthOnly">
                    <asp:HyperLink ID="alnkAuthOnly" NavigateUrl="~/FormTransaction/frmPostAuth.aspx" runat="server">Post Authorization</asp:HyperLink></li>

                <li runat="server" id="lnkCredit">
                    <asp:HyperLink ID="alnkCredit" NavigateUrl="~/FormTransaction/frmPostCredit.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + C">Post <u>C</u>redit</asp:HyperLink></li>
                <li runat="server" id="lnkVoid">
                    <asp:HyperLink ID="alnkVoid" NavigateUrl="~/FormTransaction/frmVoidTransaction.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + V"><u>V</u>oid Transaction</asp:HyperLink></li>
                <li runat="server" id="lnkRecurring">
                    <asp:HyperLink ID="alnkRecurring" NavigateUrl="~/FormTransaction/frmPostRecurring.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + R">Post <u>R</u>ecurring</asp:HyperLink></li>
                <li runat="server" id="lnkBlindCredit">
                    <asp:HyperLink ID="alnkBlindCredit" NavigateUrl="~/FormTransaction/frmPostBlindCredit.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + B">Post <u>B</u>lind Credit</asp:HyperLink></li>
                <li runat="server" id="lnkCheck21">
                    <asp:HyperLink ID="alnkCheck21" NavigateUrl="~/FormTransaction/frmCheck21.aspx" runat="server"
                        ToolTip="Press Ctrl + Alt + U">Chec<u>k</u>21</asp:HyperLink>
                </li>
                <li runat="server" id="lnkLevelData">
                    <asp:HyperLink ID="alnkLevelData" NavigateUrl="~/FormTransaction/frmLevelDataTrans.aspx" runat="server"
                        ToolTip="Press Ctrl + Alt + U">Level 2/3 Data</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlCustomerVault" CssClass="outerblock" runat="server">
        <div id="customer_vault" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image1" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            CUSTOMER VAULT
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkManageCustomers">
                    <asp:HyperLink ID="alnkManageCustomers" NavigateUrl="~/FormProfile/frmCustomers.aspx?x=1"
                        runat="server" ToolTip="Press Ctrl + Alt + E">Manag<u>e</u> Customers</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlFraudXP" CssClass="outerblock" runat="server">
        <div id="fraud_xp" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image ID="Image2" runat="server" AlternateText="toggle open or close" ImageUrl="~/Images/open.gif" />
            FRAUD XP
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkReview">
                    <asp:HyperLink ID="alnkReview" NavigateUrl="~/FormTransaction/frmReview.aspx" runat="server">Review Transactions</asp:HyperLink></li>
                <li runat="server" id="lnkAdvancedFilters">
                    <asp:HyperLink ID="alnkAdvancedFilters" NavigateUrl="~/FormProfile/frmAdvancedFilters.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + A"><u>A</u>dvanced Filters</asp:HyperLink>
                </li>
                <li runat="server" id="lnkIPGeolocation">
                    <asp:HyperLink ID="alnkIPGeolocation" NavigateUrl="~/FormProfile/frmIPGeolocation.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + I"><u>I</u>P Geolocation</asp:HyperLink>
                </li>
                <%--  <li runat="server" id="lnkDeviceReputation">
                    <asp:HyperLink ID="alnkDeviceReputation" NavigateUrl="~/FormProfile/frmDeviceReputation.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + D"><u>D</u>evice Reputation</asp:HyperLink>
                </li>--%>
                <%--<li runat="server" id="lnkRuleEngine">
                    <asp:HyperLink ID="alnkRuleEngine" NavigateUrl="~/FormProfile/frmRulesEngine.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + R"><u>R</u>ules Engine</asp:HyperLink>
                </li>--%>
                <%--<li runat="server" id="lnkFraudXPSummary">
                    <asp:HyperLink ID="alnkFraudXPSummary" NavigateUrl="~/FormReports/frmFraudXPSummary.aspx"
                        runat="server">Fraud XP Summary</asp:HyperLink>
                </li>--%>
                <li runat="server" id="lnkTransStatus">
                    <asp:HyperLink ID="alnkTransStatus" runat="server" NavigateUrl="~/FormReports/frmStatusSummary.aspx?x=1">
                        Trans Status Summary
                    </asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlAccountUpdater" CssClass="outerblock" runat="server">
        <div id="accountupdater" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image5" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            Update XP
        </div>
        <div class="mbody">
            <ul>
             <%--   <li runat="server" id="Li1">
                    <asp:HyperLink ID="hypAUActivityReport" NavigateUrl="~/FormReports/frmAUActivityReport.aspx"
                        runat="server">Activity Report</asp:HyperLink>
                </li>--%>
                <li runat="server" id="lnkAUTokenDetails">
                    <asp:HyperLink ID="alnkAUTokenDetails" NavigateUrl="~/FormReports/frmAUSummaryReport.aspx"
                        runat="server">Update XP Summary</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlACHGuard" CssClass="outerblock" Visible="false" runat="server">
        <div id="ACHGuard" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image ID="Image10" runat="server" AlternateText="toggle open or close" ImageUrl="~/Images/open.gif" />
            ACH Guard
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkACHFilters">
                    <asp:HyperLink ID="alnkACHFilters" NavigateUrl="~/FormProfile/frmACHGuardFilters.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + G">ACH <u>G</u>uard Filters</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlReports" CssClass="outerblock" runat="server">
        <div id="reports" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image3" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            REPORTS
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkTransactionDetail">
                    <asp:HyperLink ID="alnkTransactionDetail" NavigateUrl="~/FormReports/frmTransactionDetail.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + D">Transaction <u>D</u>etail</asp:HyperLink>
                </li>
                <li runat="server" id="lnkBatchSummary">
                    <asp:HyperLink ID="alnkBatchSummary" NavigateUrl="~/FormReports/frmBatchSummary.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + H">Batc<u>h</u> Summary</asp:HyperLink>
                </li>
                <li runat="server" id="lnkRecurringDetail">
                    <asp:HyperLink ID="alnkRecurringDetail" NavigateUrl="~/FormReports/frmRecurringDetail.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + U">Rec<u>u</u>rring Rules</asp:HyperLink>
                </li>
                <li runat="server" id="lnkReturnList">
                    <asp:HyperLink ID="alnkReturnList" NavigateUrl="~/FormReports/frmReturnList.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + I">ACH Return L<u>i</u>st</asp:HyperLink>
                </li>
                <li runat="server" id="lnkACHStatement">
                    <asp:HyperLink ID="alnkACHStatement" NavigateUrl="~/FormReports/frmStatement.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + M">ACH State<u>m</u>ent</asp:HyperLink>
                </li>
                <li runat="server" id="lnkACHSummary">
                    <asp:HyperLink ID="alnkACHSummary" NavigateUrl="~/FormReports/frmACHSummary.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + H">AC<u>H</u> Summary</asp:HyperLink>
                </li>
                <%--                <li runat="server" id="lnkACHJournal">
                    <asp:HyperLink ID="alnkACHJournal" NavigateUrl="~/FormReports/frmAchJournal.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + J">ACH <u>J</u>ournal</asp:HyperLink>
                </li>
                --%>
                <%--<li runat="server" id="lnkCustomerBalance">
                    <asp:HyperLink ID="alnkCustomerBalance" NavigateUrl="~/FormReports/frmCustomerBalance.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + L">Customer Ba<u>l</u>ance</asp:HyperLink>
                </li>--%>
                <li runat="server" id="lnkExpiringCards">
                    <asp:HyperLink ID="alnkExpiringCards" NavigateUrl="~/FormReports/frmRecurringExpiringCards.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + X">E<u>x</u>piring Cards</asp:HyperLink>
                </li>
                <li runat="server" id="lnkChangeLogs">
                    <asp:HyperLink ID="alnkChangeLogs" NavigateUrl="~/FormReports/frmChangeLogs.aspx"
                        runat="server">Change Logs</asp:HyperLink>
                </li>
                <li runat="server" id="lnkDeclineSummary" visible="false">
                    <asp:HyperLink ID="alnkDeclineSummary" NavigateUrl="~/FormReports/frmDeclineSummary.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + Y">Decline Summar<u>y</u></asp:HyperLink>
                </li>
                <li runat="server" id="lnkDeclineRecycler">
                    <asp:HyperLink ID="alnkDeclineRecycler" NavigateUrl="~/FormReports/frmDeclineRecyclerSummary.aspx"
                        runat="server">Recurring Activity</asp:HyperLink>
                </li>
                <li runat="server" id="lnkStatusSummary">
                    <asp:HyperLink ID="alnkStatusSummary" runat="server" NavigateUrl="~/FormReports/frmStatusSummary.aspx?x=0">
                        Trans Status Summary
                    </asp:HyperLink>
                </li>
                <li runat="server" id="lnkinterlinkInsight">
                    <asp:LinkButton runat="server" ID="interlinkInsight" CausesValidation="false" Text="Settlement Reports" OnClick="lbMerchantReports_Click"></asp:LinkButton>
                </li>

            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlInvoiceXP" CssClass="outerblock" runat="server">
        <div id="invoice_xp" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image4" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            INVOICE XP
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkCustomers">
                    <asp:HyperLink ID="alnkCustomers" NavigateUrl="~/FormProfile/frmCustomers.aspx?x=0"
                        runat="server" ToolTip="Press Ctrl + Alt + O">Add New Cust<u>o</u>mer</asp:HyperLink>
                </li>
                <li runat="server" id="lnkManageInventory">
                    <asp:HyperLink ID="alnkManageInventory" NavigateUrl="~/FormProfile/frmInventoryItems.aspx?"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + V">Manage In<u>v</u>entory</asp:HyperLink>
                </li>
                <li runat="server" id="lnkManageInvoice">
                    <asp:HyperLink ID="alnkManageInvoice" NavigateUrl="~/FormProfile/frmInvoices.aspx?"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + M"><u>M</u>anage Invoice</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <%--<asp:Panel ID="pnlACHPresets" CssClass="outerblock" runat="server">
        <div id="ach_presets" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image5" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            ACH PRESETS
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkManagePresets">
                    <asp:HyperLink ID="alnkManagePresets" NavigateUrl="~/FormAchPresets/frmManagePresets.aspx"
                        ToolTip="Press Ctrl + Alt + N" runat="server">Ma<u>n</u>age Presets</asp:HyperLink>
                </li>
                <li runat="server" id="lnkProcessPresets">
                    <asp:HyperLink ID="alnkProcessPresets" NavigateUrl="~/FormAchPresets/frmProcessPresets.aspx"
                        ToolTip="Press Ctrl + Alt + T" runat="server">Process Prese<u>t</u>s</asp:HyperLink>
                </li>
                <li runat="server" id="lnkPresetHistory">
                    <asp:HyperLink ID="alnkPresetHistory" NavigateUrl="~/FormAchPresets/frmPresetHistory.aspx"
                        ToolTip="Press Ctrl + Alt + Y" runat="server">Preset Histor<u>y</u></asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>--%>
    <asp:Panel ID="pnlBatchUpload" CssClass="outerblock" runat="server">
        <div id="batch_upload" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image6" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            BATCH UPLOAD
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkBatchUpload">
                    <asp:HyperLink ID="alnkBatchUpload" NavigateUrl="~/FormProfile/frmBatchUpload.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + U">Batch <u>U</u>pload</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlProfile" CssClass="outerblock" runat="server">
        <div id="profile" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image7" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            SETTINGS
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkProfile">
                    <asp:HyperLink ID="alnkProfile" NavigateUrl="~/FormProfile/frmProfile.aspx" runat="server"
                        ToolTip="Press Ctrl + Alt + P"><u>P</u>rofile</asp:HyperLink>
                </li>
                <li runat="server" id="lnkRiskSettings">
                    <asp:HyperLink ID="alnkRiskSettings" NavigateUrl="~/FormProfile/frmGatewayOptions.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + G"><u>G</u>ateway Options</asp:HyperLink>
                </li>
                <li runat="server" id="lnkReceiptOptions">
                    <asp:HyperLink ID="alnkReceiptOptions" NavigateUrl="~/FormProfile/frmReceiptOptions.aspx"
                        runat="server">Receipt Options</asp:HyperLink>
                </li>
                <li runat="server" id="lnkBillRetry">
                    <asp:HyperLink ID="alnkBillRetry" NavigateUrl="~/FormProfile/frmBillRetry.aspx"
                        runat="server">Recurring Manager</asp:HyperLink>
                </li>
                <li runat="server" id="lnkBasicFilters">
                    <asp:HyperLink ID="alnkBasicFilters" NavigateUrl="~/FormProfile/frmBasicFilters.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Shift + S">AV<u>S</u>/CVV Filters</asp:HyperLink>
                </li>
                <li runat="server" id="lnkChangePassword">
                    <asp:HyperLink ID="alnkChangePassword" NavigateUrl="~/FormProfile/frmChangePassword.aspx?PostBackURL=~/FormProfile/frmProfile.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + W">Change Pass<u>w</u>ord</asp:HyperLink>
                </li>
                <li runat="server" id="lnkAddUser">
                    <asp:HyperLink ID="alnkAddUser" NavigateUrl="~/FormProfile/frmAddUser.aspx" runat="server"
                        ToolTip="Press Ctrl + Alt + A">M<u>a</u>nage User</asp:HyperLink>
                </li>
                <li runat="server" id="lnkAlerts">
                    <asp:HyperLink ID="alnkAlerts" NavigateUrl="~/FormProfile/frmMerchantAlerts.aspx"
                        runat="server" ToolTip="Alerts">Alerts</asp:HyperLink>
                </li>
                <li runat="server" id="lnkLevelOptions">
                    <asp:HyperLink ID="alnkLevelOptions" NavigateUrl="~/FormProfile/frmLevelDataOptions.aspx"
                        runat="server" ToolTip="Level Data Settings">Level 2/3 Settings</asp:HyperLink>
                </li>
                <%-- <li runat="server" id="lnkQuickBooks">
                    <asp:HyperLink ID="alnkQuickBooks" NavigateUrl="~/FormProfile/frmQuickBooks.aspx"
                        runat="server" ToolTip="Press Ctrl + Alt + Q" Visible="false"><u>Q</u>uickBooks</asp:HyperLink>
                </li>--%>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlSupport" CssClass="outerblock" runat="server">
        <div id="support" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image8" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            SUPPORT
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="lnkFAQ">
                    <asp:HyperLink ID="alnkFAQ" NavigateUrl="~/FormHome/frmFAQ.aspx" runat="server" ToolTip="Press Ctrl + Alt + F"><u>F</u>AQ's</asp:HyperLink>
                </li>
                <li runat="server" id="lnkSupport">
                    <asp:HyperLink ID="alnkSupport" NavigateUrl="~/FormHome/frmSupport.aspx" runat="server"
                        ToolTip="Press Ctrl + Alt + Shift + C"><u>C</u>ontact Support</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlTickets" CssClass="outerblock" runat="server">
        <div id="tickets" runat="server" class="toggle_heading mhead startclosed">
            <asp:Image runat="server" ID="Image9" ImageUrl="~/Images/open.gif" AlternateText="toggle open or close" />
            TICKETS
        </div>
        <div class="mbody">
            <ul>
                <li runat="server" id="HyperLink5">
                    <asp:HyperLink ID="aHyperLink5" NavigateUrl="~/FormTickets/frmTicketDetail.aspx?adding=true"
                        runat="server">Create New Ticket</asp:HyperLink>
                </li>
                <li runat="server" id="HyperLink1">
                    <asp:HyperLink ID="aHyperLink1" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=open"
                        runat="server">Open Tickets</asp:HyperLink>
                </li>
              <%--  <li runat="server" id="HyperLink6">
                    <asp:HyperLink ID="aHyperLink6" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=requiring"
                        runat="server">Requiring Attention</asp:HyperLink>
                </li>--%>
                <li runat="server" id="HyperLink2">
                    <asp:HyperLink ID="aHyperLink2" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=inprogress"
                        runat="server">In Progress</asp:HyperLink>
                </li>
                <li runat="server" id="HyperLink3">
                    <asp:HyperLink ID="aHyperLink3" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=closed"
                        runat="server">Closed Tickets</asp:HyperLink>
                </li>
                <li runat="server" id="HyperLink4">
                    <asp:HyperLink ID="aHyperLink4" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=search"
                        runat="server">Search Tickets</asp:HyperLink>
                </li>
            </ul>
        </div>
    </asp:Panel>

</asp:Panel>
