<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    CodeBehind="frmDeclineRecyclerSummary.aspx.cs" Title="Recurring Activity Report"
    Inherits="pxp.FormReports.frmDeclineRecyclerSummary" %>

<%@ Register Src="../FormPanels/wucOpenCCBatch.ascx" TagName="wucOpenCCBatch" TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/wucOpenACHBatch.ascx" TagName="wucOpenACHBatch" TagPrefix="uc3" %>
<%@ Register Src="../FormPanels/wucBatches.ascx" TagName="wucBatches" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>--%>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        This report provides a view of how many recurring payments were approved on first
        try, multiple tries, and how many were uncollected. This information is beneficial
        to you when adjusting your Bill Retry settings.
    </asp:Panel>
    <asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <table width="100%">
            <tr>
                <td valign="top">
                    <table>
                        <tr>
                            <td class="lblEdit">
                                Payment Method:
                            </td>
                            <td>
                                <asp:DropDownList ID="PaymentMethod" runat="server" Width="125px" AutoPostBack="True"
                                    OnSelectedIndexChanged="PaymentMethod_SelectedIndexChanged">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Date Range:
                            </td>
                            <td>
                                <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlDateRange" OnSelectedIndexChanged="ddlTimeFrame_SelectedIndexChanged"
                                    Width="130px">
                                    <asp:ListItem Value="-1">Select Time Frame</asp:ListItem>
                                    <asp:ListItem Value="1">Last 30 days</asp:ListItem>
                                    <asp:ListItem Value="2">Last 60 days</asp:ListItem>
                                    <asp:ListItem Value="3">Last 90 days</asp:ListItem>
                                    <asp:ListItem Value="4">Last Month</asp:ListItem>
                                    <asp:ListItem Value="5">Month to Date</asp:ListItem>
                                    <asp:ListItem Selected="True" Value="6">From Beginning</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                From:
                            </td>
                            <td>
                                <asp:TextBox ID="SearchBeginDate" runat="server" Width="120px"></asp:TextBox>
                                <cc1:CalendarExtender ID="calSearchBeginDate" runat="server" Enabled="True" PopupButtonID="imgSearchBeginDate"
                                    TargetControlID="SearchBeginDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgSearchBeginDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="Please enter FROM date."></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                To:
                            </td>
                            <td>
                                <asp:TextBox ID="SearchEndDate" runat="server" Width="120px"></asp:TextBox>
                                <cc1:CalendarExtender ID="calSearchEndDate" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                                    TargetControlID="SearchEndDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter TO date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                            </td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                                CssClass="button" ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"
                                CausesValidation="False" />
                        </center>
                    </td>
                    <td align="right">
                        &nbsp;
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <br />
    <fieldset>
        <legend>Recurring Activity Summary</legend>
        <asp:Panel ID="GridPanel" runat="server">
            <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                OnRowDataBound="grd_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="Type" ItemStyle-HorizontalAlign="Left"
                        HeaderStyle-HorizontalAlign="Left" />
                    <asp:BoundField DataField="Count" HeaderText="Count" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Center">
                    </asp:BoundField>
                </Columns>
                <FooterStyle CssClass="footer" />
                <AlternatingRowStyle CssClass="alt" />
            </asp:GridView>
            <table width="100%">
                <tr>
                    <td align="left">
                        <asp:DropDownList ID="ddlRange" runat="server">
                            <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                            <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                            <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                            <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                            <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnExport" runat="server" Visible="true" CssClass="button" Text="Begin Export"
                            OnClick="btnExport_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        Note: Export contains additional fields.
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </fieldset>
</asp:Content>
