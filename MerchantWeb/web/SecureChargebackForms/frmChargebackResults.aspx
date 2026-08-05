<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackResults"
    Title="Case Results" Codebehind="frmChargebackResults.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<%@ Register Src="../FormPanels/wucCCGrid2.ascx" TagName="wucCCGrid2" TagPrefix="uc2" %>--%>
<%@ Register Src="../../ucontrol/wucCBQueue.ascx" TagName="wucCBQueue" TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="Server">

    <script type="text/javascript" src="../../js/jquery.cookie.js"></script>

    <script type="text/javascript" src="../../js/jquery.toggle_heading.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="commonpadding">
        <div class="pageheader">
            Case Results
        </div>
        <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
                This report will show you the results of your disputes sorted by the case type and
                by the results. Review the documentation for these cases to improve future disputes
                and increase your reversal rate. <asp:Label ID="lblNote" runat="server" EnableViewState="false">Note: The search range must be no greater than 90 day increments.</asp:Label>
            </asp:Panel>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
        <asp:Panel ID="pnlFilter" Visible="true" runat="server">
            <table border="0">
                <tr>
                    <td>
                        Date Range:</td>
                    <td>
                        <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlDateRange" OnSelectedIndexChanged="ddlTimeFrame_SelectedIndexChanged"
                            Width="130px">
                            <asp:ListItem Selected="True" Value="-1">Select Time Frame</asp:ListItem>  <%--DM-3800 Emanuel--%>
                            <asp:ListItem Value="1">Last 30 days</asp:ListItem>
                            <asp:ListItem Value="2">Last 60 days</asp:ListItem>
                            <asp:ListItem Value="3">Last 90 days</asp:ListItem>
                            <asp:ListItem Value="4">Last Month</asp:ListItem>
                            <asp:ListItem Value="5">Month to Date</asp:ListItem>
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td>
                        Case Begin Date:</td>
                    <td>
                        <ig:WebDatePicker ID="SearchBeginDate" runat="server" ToolTip="From Date" Width="130px"
                            Nullable="False">
                        </ig:WebDatePicker>
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="Please enter From date."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        Case End Date:</td>
                    <td>
                        <ig:WebDatePicker ID="SearchEndDate" runat="server" ToolTip="To Date" Width="130px"
                            Nullable="False">
                        </ig:WebDatePicker>
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter To date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        <asp:Button runat="server" ID="btnFilter" Text="Search" OnClick="btnFilter_Click" /></td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <br />
        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="800px">
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="Chargebacks" EnableDynamicUpdatePanel="False" AutoSize="True">
                    <Template>
                        <fieldset>
                            <legend class="toggle_heading" id="lgNEW">
                                <img alt="toggle open/close" src='../../images/open.gif' />Won
                                <asp:Label ID="lblWon" runat="server"></asp:Label>
                            </legend>
                            <asp:Panel runat="server" ID="pnl1">
                                <p>
                                    Cases in this section have been successfully reversed. Funds have been returned
                                    to your merchant account.
                                </p>
                                <uc1:wucCBQueue ID="WucCBQueueWon" CBCaseStatus="WON" ShowRespondBy="False" UseAsQueue="True"
                                    ShowActions="false" runat="server" />
                            </asp:Panel>
                        </fieldset>
                        &nbsp;
                        <fieldset>
                            <legend class="toggle_heading" id="Legend1">
                                <img alt="toggle open/close" src='../../images/open.gif' />Lost
                                <asp:Label ID="lblLost" runat="server"></asp:Label>
                            </legend>
                            <asp:Panel runat="server" ID="Panel1">
                                <p>
                                    Cases in this section have been denied. No funds were returned to your merchant
                                    account.
                                </p>
                                <uc1:wucCBQueue ID="WucCBQueueLost" CBCaseStatus="LOST" ShowRespondBy="False" UseAsQueue="True"
                                    ShowActions="false" runat="server" />
                            </asp:Panel>
                        </fieldset>
                        &nbsp;
                        <fieldset>
                            <legend class="toggle_heading" id="Legend2">
                                <img alt="toggle open/close" src='../../images/open.gif' />Accepted
                                <asp:Label ID="lblAccepted" runat="server"></asp:Label>
                            </legend>
                            <asp:Panel runat="server" ID="Panel2">
                                <p>
                                    Cases in this section have no action required.
                                </p>
                                <uc1:wucCBQueue ID="WucCBQueueAccepted" CBCaseStatus="ACCEPTED" ShowRespondBy="False"
                                    ShowRecordType="false" RecordType="C" UseAsQueue="True" ShowActions="false" runat="server" />
                            </asp:Panel>
                        </fieldset>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="Retrievals" EnableDynamicUpdatePanel="False" AutoSize="True"
                    ScrollBars="hidden">
                    <Template>
                        <fieldset>
                            <legend class="toggle_heading" id="Legend3">
                                <img alt="toggle open/close" src='../../images/open.gif' />Retrievals Resolved
                                <asp:Label ID="lblRetrievalResolved" runat="server"></asp:Label>
                            </legend>
                            <asp:Panel runat="server" ID="Panel3">
                            
                            <p>
                            Cases in this section did not receive an associated chargeback within  45 days.
                            </p>
                            
                                <uc1:wucCBQueue ID="WucCBQueueRetrievalResolved" CBCaseStatus="RETRIEVALRESOLVED"
                                    ShowRespondBy="False" RecordType="R" UseAsQueue="True" ShowActions="false" runat="server" />
                            </asp:Panel>
                        </fieldset>
                        &nbsp;
                        <fieldset>
                            <legend class="toggle_heading" id="Legend4">
                                <img alt="toggle open/close" src='../../images/open.gif' />Chargeback Issued
                                <asp:Label ID="lblChargebackIssued" runat="server"></asp:Label>
                            </legend>
                            <asp:Panel runat="server" ID="Panel4">
                            
                            <p>
                            Cases in this section received an associated Chargeback.
                            </p>
                            
                                <uc1:wucCBQueue ID="WucCBQueueChargebackIssued" CBCaseStatus="CHARGEBACKISSUED" ShowRespondBy="False"
                                    ShowRecordType="false" RecordType="R" UseAsQueue="True" ShowActions="false" runat="server" />
                            </asp:Panel>
                        </fieldset>
                        &nbsp;
                        <fieldset>
                            <legend class="toggle_heading" id="Legend5">
                                <img alt="toggle open/close" src='../../images/open.gif' />Accepted
                                <asp:Label ID="lblRetrievalsAccepted" runat="server"></asp:Label>
                            </legend>
                            <asp:Panel runat="server" ID="Panel5">
                            <p>
                            Cases in this section have no action required.
                            </p>
                                <uc1:wucCBQueue ID="WucCBRetrievalsAccepted" CBCaseStatus="ACCEPTED" ShowRespondBy="False"
                                    ShowRecordType="false" RecordType="R" UseAsQueue="True" ShowActions="false" runat="server" />
                            </asp:Panel>
                        </fieldset>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>
    </div>
</asp:Content>
