<%@ Control Language="C#" AutoEventWireup="true" Inherits="FormPanels_wucNav" CodeBehind="wucNav.ascx.cs" %>
<center>
    <div class="navContainer">
        <div id="myjquerymenu" class="jquerycssmenu" style="width: 480px;">
            <ul>
                <li>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/FormHome/frmDesktop.aspx" runat="server">Home</asp:HyperLink>
                    <ul id="popmenuDesktop" class="jqpopupmenu">
                        <li>
                            <asp:HyperLink ID="lnkDesktop" NavigateUrl="~/FormHome/frmDesktop.aspx" runat="server">Desktop</asp:HyperLink></li>
                    </ul>
                </li>
            </ul>
            <ul>
                <li>
                    <asp:HyperLink ID="HyperLink4" NavigateUrl="~/FormTransaction/frmPostSale.aspx" runat="server">Transactions</asp:HyperLink>
                    <ul>
                        <li>
                            <asp:HyperLink ID="lnkSales" NavigateUrl="~/FormTransaction/frmPostSale.aspx" runat="server">Post Sale</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkCredit" NavigateUrl="~/FormTransaction/frmPostCredit.aspx"
                                runat="server">Post Credit</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkVoid" NavigateUrl="~/FormTransaction/frmVoidTransaction.aspx"
                                runat="server">Void Transaction</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkRecurring" NavigateUrl="~/FormTransaction/frmPostRecurring.aspx"
                                runat="server">Post Recurring</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkBlindCredit" NavigateUrl="~/FormTransaction/frmPostBlindCredit.aspx"
                                runat="server" Visible="False">Post Blind Credit</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkCheck21" NavigateUrl="~/FormTransaction/frmCheck21.aspx" runat="server">Check21</asp:HyperLink></li>
                        
                    </ul>
                    
                </li>
            </ul>
            <ul>
                <li>
                    <asp:HyperLink ID="HyperLink5" NavigateUrl="~/FormReports/frmTransactionDetail.aspx"
                        runat="server">Reports</asp:HyperLink>
                    <ul id="popmenuReports" class="jqpopupmenu">
                        <li>
                            <asp:HyperLink ID="lnkTransactionDetail" NavigateUrl="~/FormReports/frmTransactionDetail.aspx"
                                runat="server">Transaction Detail</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkBatchSummary" NavigateUrl="~/FormReports/frmBatchSummary.aspx"
                                runat="server">Batch Summary</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkRecurringDetail" NavigateUrl="~/FormReports/frmRecurringDetail.aspx"
                                runat="server">Recurring Detail</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkReturnList" NavigateUrl="~/FormReports/frmReturnList.aspx"
                                runat="server">ACH Return List</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkACHStatement" NavigateUrl="~/FormReports/frmStatement.aspx"
                                runat="server">ACH Statement</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkACHJournal" NavigateUrl="~/FormReports/frmAchJournal.aspx"
                                runat="server">ACH Journal</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkCustomerBalance" NavigateUrl="~/FormReports/frmCustomerBalance.aspx"
                                runat="server">Customer Balance</asp:HyperLink></li>
                    </ul>
                </li>
            </ul>
            <ul>
                <li>
                    <asp:HyperLink ID="HyperLink6" NavigateUrl="~/FormAchPresets/frmManagePresets.aspx"
                        runat="server">ACH Presets</asp:HyperLink>
                    <ul id="popmenuPresets" class="jqpopupmenu">
                        <li>
                            <asp:HyperLink ID="lnkManagePresets" NavigateUrl="~/FormAchPresets/frmManagePresets.aspx"
                                runat="server">Manage Presets</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkProcessPresets" NavigateUrl="~/FormAchPresets/frmProcessPresets.aspx"
                                runat="server">Process Presets</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkPresetHistory" NavigateUrl="~/FormAchPresets/frmPresetHistory.aspx"
                                runat="server">Preset History</asp:HyperLink></li>
                    </ul>
                </li>
            </ul>
            <ul>
                <li>
                    <asp:HyperLink ID="HyperLink7" NavigateUrl="~/FormProfile/frmProfile.aspx" runat="server">Profile</asp:HyperLink>
                    <ul id="popmenuProfile" class="jqpopupmenu">
                        <li>
                            <asp:HyperLink ID="lnkProfile" NavigateUrl="~/FormProfile/frmProfile.aspx" runat="server">Profile</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkRiskSettings" NavigateUrl="~/FormProfile/frmGatewayOptions.aspx"
                                runat="server">Gateway Options</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkChangePassword" NavigateUrl="~/FormProfile/frmChangePassword.aspx?PostBackURL=~/FormProfile/frmProfile.aspx"
                                runat="server">Change Password</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkCustomers" NavigateUrl="~/FormProfile/frmCustomers.aspx" runat="server">Customers</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkAddUser" NavigateUrl="~/FormProfile/frmAddUser.aspx" runat="server">Add User</asp:HyperLink></li>
                    </ul>
                </li>
            </ul>
            <br style="clear: left" />
        </div>
    </div>
</center>
