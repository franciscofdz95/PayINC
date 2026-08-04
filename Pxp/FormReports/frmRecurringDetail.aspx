<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmRecurringDetail"
    Title="Recurring Rules" Codebehind="frmRecurringDetail.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/wucACHRecurringGrid2.ascx" TagName="wucACHRecurringGrid2"
    TagPrefix="uc3" %>
<%@ Register Src="../FormPanels/wucCCRecurringGrid2.ascx" TagName="wucCCRecurringGrid2"
    TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The recurring rules report will display every recurring subscription rule that
        was created. Click on ID to view details of the transaction. Note: Export contains
        many additional data fields.
    </asp:Panel>
    <uc2:wucMessage ID="WucMessage1" runat="server" />
    <asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <table width="100%">
            <tr>
                <td valign="top">
                    <table>
                        <tr>
                            <td class="lblEdit">
                                Payment Method:</td>
                            <td>
                                <asp:DropDownList ID="PaymentMethod" runat="server" AutoPostBack="True" OnSelectedIndexChanged="PaymentMethod_SelectedIndexChanged"
                                    Width="125px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Date Period:
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlDatePeriod" runat="server" Width="125px">
                                    <asp:ListItem Selected="True" Value="0">Created Date</asp:ListItem>
                                    <asp:ListItem Value="1">Start Date</asp:ListItem>
                                    <asp:ListItem Value="2">End Date</asp:ListItem>
                                    <asp:ListItem Value="3">Next Charge</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Date Range:
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlDateRange" AutoPostBack="true" runat="server" Width="125px" OnSelectedIndexChanged="ddlDateRange_SelectedIndexChanged">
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
                            <td class="lblEdit">
                                From:</td>
                            <td>
                                <asp:TextBox ID="SearchBeginDate" runat="server" Width="120px"></asp:TextBox>
                                <cc1:CalendarExtender ID="calSearchBeginDate" runat="server" Enabled="True" PopupButtonID="imgSearchBeginDate"
                                    TargetControlID="SearchBeginDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgSearchBeginDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" TabIndex="300" />
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="Please enter FROM date."></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                To:</td>
                            <td>
                                <asp:TextBox ID="SearchEndDate" runat="server" Width="120px"></asp:TextBox>
                                <cc1:CalendarExtender ID="calSearchEndDate" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                                    TargetControlID="SearchEndDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" TabIndex="300" />
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter TO date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Recur ID:</td>
                            <td>
                                <asp:TextBox ID="TransID" runat="server" Width="120px"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="TransID"
                                    Display="None" ErrorMessage="Invalid TransID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Acct. Last 4 Digit:</td>
                            <td>
                                <asp:TextBox ID="AccountNoLastFour" runat="server" Width="120px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Account Name:</td>
                            <td>
                                <asp:TextBox ID="AccountName" runat="server" MaxLength="22" Width="120px"></asp:TextBox></td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                    <fieldset>
                        <legend>Advanced Options</legend>
                        <asp:Panel ID="Panel2" runat="server" Height="138px" ScrollBars="Vertical">
                            <table class="advtable">
                                <tr>
                                    <td class="lblEdit">
                                        Run Status:</td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlEnabled">
                                            <asp:ListItem Value="">All</asp:ListItem>
                                            <asp:ListItem Value="1">On</asp:ListItem>
                                            <asp:ListItem Value="0">Off</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Amount:</td>
                                    <td>
                                        <asp:TextBox ID="Amount" runat="server" Width="120px"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="Amount"
                                            Display="None" ErrorMessage="Invalid Amount" MaximumValue="1000000" MinimumValue="0"
                                            Type="Currency"></asp:RangeValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Account No:</td>
                                    <td>
                                        <asp:TextBox ID="AccountNumber" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Ref. #:</td>
                                    <td class="fieldnote">
                                        <asp:TextBox ID="ReferenceNumber" runat="server" MaxLength="22" Width="120px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Customer ID:</td>
                                    <td>
                                        <asp:TextBox ID="CustomerID" runat="server" MaxLength="50" Width="120px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Customer Name:</td>
                                    <td style="width: 85px;">
                                        <asp:TextBox ID="CustomerName" runat="server" Width="120px"></asp:TextBox></td>
                                </tr>
                                <%--<tr>
                                    <td class="lblEdit">
                                        Next Charge Date:</td>
                                    <td>
                                        <asp:TextBox ID="SchedulDate" runat="server" Width="100px"></asp:TextBox>
                                        <cc1:CalendarExtender ID="Calendarextender1" runat="server" Enabled="True" PopupButtonID="imgSchedulDate"
                                            TargetControlID="SchedulDate">
                                        </cc1:CalendarExtender>
                                        <asp:ImageButton ID="imgSchedulDate" runat="Server" AlternateText="Click to show calendar"
                                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" TabIndex="300" />
                                        <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="SchedulDate"
                                            Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2020"
                                            MaximumValue="1/1/2020" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td class="lblEdit">
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </fieldset>
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="button"
                                TabIndex="140" />&nbsp;<asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CssClass="button"
                                    CausesValidation="False" TabIndex="150" />
                        </center>
                    </td>
                    <td align="right">
                        Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged"
                            TabIndex="160">
                            <asp:ListItem Selected="True">10</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>
                            <asp:ListItem>100</asp:ListItem>
                            <asp:ListItem>250</asp:ListItem>
                        </asp:DropDownList></td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <br />
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="vwACH" runat="server">
            <uc3:wucACHRecurringGrid2 ID="grdACHSales" runat="server" />
        </asp:View>
        <asp:View ID="vwCC" runat="server">
            <uc1:wucCCRecurringGrid2 ID="grdCCSales" runat="server" />
        </asp:View>
    </asp:MultiView>
</asp:Content>
