<%@ Page Title="Update XP Summary Report" Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="True" CodeBehind="frmAUSummaryReport.aspx.cs" Inherits="frmAUSummaryReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>--%>
<%@ Register Src="~/FormPanels/wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Src="../FormPanels/wucCCGrid2.ascx" TagName="wucCCGrid2" TagPrefix="uc2" %>
<%@ Register Src="~/FormPanels/AccountUpdater/wucAUSummary.ascx" TagName="wucAUSummary" TagPrefix="uc3" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="intro">
        Search through transactions that were created as a result of an updated card token.
    </div>
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel runat="server" ID="pnlSearch">
        <table width="100%">
            <tr>
                <td valign="top">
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
                            </td>
                        </tr>
                    </table>

                </td>

                <td valign="top" style="width: 50%">
                    <table style="table-layout: fixed">
                        <tr>
                            <td>Account No:
                            </td>
                            <td>
                                <asp:TextBox ID="CardTokenID" runat="server" Width="120px" MaxLength="16"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Token ID:
                            </td>
                            <td>
                                <asp:TextBox ID="TokenID" runat="server" Width="120px"></asp:TextBox>
                            </td>
                        </tr>
                    </table>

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
    <br />
    <asp:Panel runat="server" ID="pnlResults">
        <table cellspacing="5px" border="0" width="100%" style="visibility:hidden;">
            <tr>
                <td style="width: 180px;"><b>Total Accounts Updated:</b></td>
                <td align="left">
                    <asp:Label runat="server" ID="lblTotalTokenUpdates"></asp:Label></td>
                <td colspan="2" style="width: 80px;">&nbsp;</td>
                <td style="width: 200px;"><b>Total Funds Recovered:</b></td>
                <td align="left">
                    <asp:Label runat="server" ID="lblTotalFundsRecovered"></asp:Label></td>
            </tr>
            <tr>
                <td><b>Total Transactions Recovered:</b></td>
                <td align="left">
                    <asp:Label runat="server" ID="lblCountRecovered"></asp:Label></td>
                <td colspan="2">&nbsp;</td>
                <td><b>Average Recovery Per update:</b></td>
                <td align="left">
                    <asp:Label runat="server" ID="lblAmountRecovered"></asp:Label></td>
            </tr>
            <tr>
                <%--   <td><b>Total Fees:</b></td>
                <td>
                    <asp:Label runat="server" ID="lblTotalFees"></asp:Label></td>--%>
                <%--   <td><b>Net Profit:</b></td>
                <td>
                    <asp:Label runat="server" ID="lblNetProfit"></asp:Label></td>--%>
            </tr>
        </table>
        <br />
        <uc3:wucAUSummary ID="grdSummary" runat="server" />
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        <fieldset>
            <legend>
                <asp:Label ID="lblGridTitle" runat="server" Text="Update XP Details"></asp:Label></legend>
            No Records Found....
        </fieldset>
    </asp:Panel>
    <script type="text/javascript">

        $(document).ready(function () {
            loadCC();

        });

        //        this is a really stupid bug. basically, when you're using jquery calls mixed with microsoft ajax (ie update panel stuff), the jquery calls dont work
        //        anymore after and update panel is triggered. because the jquery does not know when the request ended. so the fix is to manually call the jquery code
        //        when the end request event is fired by the update panel.
        //        
        //        http://zeemalik.wordpress.com/2007/11/27/how-to-call-client-side-javascript-function-after-an-updatepanel-asychronous-ajax-request-is-over/

        function loadCC() {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandlerCC);
        }

        function EndRequestHandlerCC() {
        }

    </script>
</asp:Content>
