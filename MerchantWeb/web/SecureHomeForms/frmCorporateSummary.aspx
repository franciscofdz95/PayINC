<%@ Page Language="C#" MasterPageFile="~/MasterPageSelect.master" AutoEventWireup="true" Inherits="frmCorporateSummaryReport"
    Title="Corporate Merchant Summary" Codebehind="~/web/SecureHomeForms/frmCorporateSummary.aspx.cs" %>

<%@ Register Src="~/ucontrol/wucCorporateSummary.ascx" TagName="wucCorporateSummary"
    TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Corporate Merchant Summary
    </div>
    <div style="padding-left: 10px; padding-bottom: 10px;">
        <asp:Panel ID="pnlSearch" runat="server">
            <table>
                <tr>
                    <td class="lblEdit">
                        Begin Date:</td>
                    <td>
                        <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                            Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">
                        End Date:</td>
                    <td>
                        <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="From Date" Width="130px"
                            Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                            ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlNoRecords" runat="server" Height="30px" Visible="true" Width=""
            HorizontalAlign="left">
            No Records Found...
        </asp:Panel>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="100%" Visible="false">
            <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="100%">
                <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
                <Tabs>
                    <ig:ContentTabItem Text="All" EnableDynamicUpdatePanel="False">
                        <Template>
                            <uc1:wucCorporateSummary CardTypeID="" ID="wucCorporateSummary" runat="server" />
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
                <Tabs>
                    <ig:ContentTabItem Text="Visa" EnableDynamicUpdatePanel="False">
                        <Template>
                            <uc1:wucCorporateSummary ID="wucCorporateSummary1" runat="server" CardTypeID="1"
                                InvisibleColumns="6,7,8" />
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
                <Tabs>
                    <ig:ContentTabItem Text="Mastercard" EnableDynamicUpdatePanel="False">
                        <Template>
                            <uc1:wucCorporateSummary ID="wucCorporateSummary2" runat="server" CardTypeID="2"
                                InvisibleColumns="6,7,8" />
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
                <Tabs>
                    <ig:ContentTabItem Text="Amex" EnableDynamicUpdatePanel="False">
                        <Template>
                            <uc1:wucCorporateSummary ID="wucCorporateSummary3" runat="server" CardTypeID="3"
                                InvisibleColumns="6,7,8" />
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
                <Tabs>
                    <ig:ContentTabItem Text="Discover" EnableDynamicUpdatePanel="False">
                        <Template>
                            <uc1:wucCorporateSummary ID="wucCorporateSummary4" runat="server" CardTypeID="4"
                                InvisibleColumns="6,7,8" />
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
            </ig:WebTab>
        </asp:Panel>
    </div>
</asp:Content>
