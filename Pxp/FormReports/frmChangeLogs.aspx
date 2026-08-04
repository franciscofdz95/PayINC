<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="FormReports_frmChangeLogs" Title="Change Log" Codebehind="frmChangeLogs.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../FormPanels/wucChangeLogs.ascx" TagName="wucChangeLogs" TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The change log will display a history of changes made to your customer records and
        gateway settings. This page will allow you to review past changes made in the gateway.
    </asp:Panel>
    <uc2:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel runat="server" ID="pnlSearch">
        <asp:UpdatePanel ID="pnlUpdate" runat="server">
            <ContentTemplate>
                <table width="100%">
                    <tr>
                        <td class="lblEdit">
                            Begin Date:</td>
                        <td>
                            <asp:TextBox ID="SearchBeginDate" runat="server" Width="105px"></asp:TextBox>
                            <cc1:CalendarExtender ID="calSearchBeginDate" runat="server" Enabled="True" PopupButtonID="imgSearchBeginDate"
                                TargetControlID="SearchBeginDate">
                            </cc1:CalendarExtender>
                            <asp:ImageButton ID="imgSearchBeginDate" runat="Server" AlternateText="Click to show calendar"
                                CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                            <%-- <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2020"
                                    MaximumValue="1/1/2020" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="Please enter FROM date."></asp:RequiredFieldValidator>--%>
                        </td>
                        <td class="lblEdit">
                            End Date:</td>
                        <td>
                            <asp:TextBox ID="SearchEndDate" runat="server" Width="105px"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                                TargetControlID="SearchEndDate">
                            </cc1:CalendarExtender>
                            <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                                CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                            <%-- <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2020"
                                    MaximumValue="1/1/2020" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter FROM date."></asp:RequiredFieldValidator>--%>
                        </td>
                        <td class="lblEdit">
                            Object Name:</td>
                        <td>
                            <asp:DropDownList runat="server" Width="135px" ID="ObjectName">
                                <asp:ListItem Value="">Select Object</asp:ListItem>
                                <asp:ListItem Value="Customers">Customer Vault</asp:ListItem>
                                <asp:ListItem Value="RecurringCC">Recurring Rule (Credit Card)</asp:ListItem>
                                <asp:ListItem Value="RecurringACH">Recurring Rule (ACH)</asp:ListItem>
                                <asp:ListItem Value="GatewayOptions">Gateway Options</asp:ListItem>
                                <asp:ListItem Value="Users">Users</asp:ListItem>
                                <asp:ListItem Value="FraudXP">FraudXP</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                            Changes:</td>
                        <td>
                            <asp:TextBox runat="server" Width="130px" ID="Change"></asp:TextBox>
                        </td>
                        <td class="lblEdit">
                            ID:</td>
                        <td>
                            <asp:TextBox runat="server" Width="130px" ID="ID"></asp:TextBox></td>
                        <td class="lblEdit">
                            Updated By:</td>
                        <td>
                            <asp:TextBox runat="server" Width="130px" ID="UserID"></asp:TextBox></td>
                    </tr>
                </table>
                </td> </tr> </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <div class="pagefooter">
            <table width="100%">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click" />
                            &nbsp;
                            <asp:Button ID="btnReset" CssClass="button" runat="server" Text="Reset" OnClick="btnReset_Click"
                                CausesValidation="False" />
                           <%-- &nbsp;
                            <asp:Button ID="btnBack" CssClass="button" runat="server" Text="Back" OnClick="btnBack_Click" />--%>
                        </center>
                    </td>
                    <td align="right">
                        Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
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
    <uc1:wucChangeLogs ID="WucChangeLogs1" runat="server" />
</asp:Content>
