<%@ Page Title="Activity Report" Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="True" CodeBehind="frmAUActivityReport.aspx.cs" Inherits="pxp.FormReports.frmAUActivityReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>--%>

<%@ Register Src="~/FormPanels/wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
    TagPrefix="uc1" %>

<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>

<%@ Register Src="../FormPanels/wucCCGrid2.ascx" TagName="wucCCGrid2" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type='text/javascript' src="../js/bootstrap.min.js"></script>
    <script type='text/javascript' src="../js/MPSAddressAutoComplete.js"></script>

    <div class="intro">
        Search through transactions that were created as a result of an updated card token.
    </div>
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel runat="server" ID="pnlSearch">
        <table>
            <tr>
                <td>Time Frame: </td>
                <td>
                    <asp:DropDownList runat="server" AutoPostBack="true" ID="DateRange" OnSelectedIndexChanged="ddlTimeFrame_SelectedIndexChanged">
                        <asp:ListItem Selected="True" Value="-1">Select Time Frame</asp:ListItem>
                        <asp:ListItem Value="1">Last 30 days</asp:ListItem>
                        <asp:ListItem Value="2">Last 60 days</asp:ListItem>
                        <asp:ListItem Value="3">Last 90 days</asp:ListItem>
                        <asp:ListItem Value="4">Last Month</asp:ListItem>
                        <asp:ListItem Value="5">Month to Date</asp:ListItem>
                        <asp:ListItem Value="6">From Beginning</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>Beginning Trans Date:</td>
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
                <td>Ending Trans Date: </td>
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
        <div class="pagefooter">
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button runat="server" CssClass="button" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                            <asp:Button ID="btnReset" CssClass="button" runat="server" Text="Reset" CausesValidation="False" OnClick="btnReset_Click" />
                        </center>
                    </td>
                    <td align="right">Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                            <asp:ListItem Selected="True" Value="10">10</asp:ListItem>
                            <asp:ListItem Value="25">25</asp:ListItem>
                            <asp:ListItem Value="50">50</asp:ListItem>
                            <asp:ListItem Value="100">100</asp:ListItem>
                            <asp:ListItem Value="250">250</asp:ListItem>
                            <asp:ListItem Value="500">500</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <hr />

    <asp:Panel runat="server" ID="pnlResults">
        <table cellpadding="5px">
            <tr>
                <td><b>Total Token Updates:</b></td>
                <td>
                    <asp:Label runat="server" ID="lblTotalTokenUpdates"></asp:Label></td>
            </tr>
            <tr>
                <td><b>Count Recovered:</b></td>
                <td>
                    <asp:Label runat="server" ID="lblCountRecovered"></asp:Label></td>
            </tr>
            <tr>
                <td><b>Amount Recovered:</b></td>
                <td>
                    <asp:Label runat="server" ID="lblAmountRecovered"></asp:Label></td>
            </tr>
        </table>
        <uc2:wucCCGrid2 ID="grdCCSales" runat="server" />
    </asp:Panel>

    <%--<ig:WebDialogWindow ID="dlgTransaction" runat="server" Height="690px" Font-Size="12px"
        InitialLocation="Centered" Modal="True" Width="700px" WindowState="Hidden">
        <ContentPane ScrollBars="Hidden">
            <Template>
                <table>
                    <tr>
                        <td>
                            <div id="divTestMode" runat="server" visible="false" style="float: right; padding: 5px; color: #fafafa; font-weight: bold; background: #666;">
                                Test Mode
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <uc1:wucTransactionCCReadOnly ID="pnlTransaction" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                </table>

            </Template>
        </ContentPane>
        <Header CaptionText="Credit Card Transaction">
        </Header>
    </ig:WebDialogWindow>--%>
</asp:Content>
