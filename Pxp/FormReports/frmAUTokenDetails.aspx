<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPageTransactions.master" Title="Token Details" 
    CodeBehind="frmAUTokenDetails.aspx.cs" Inherits="frmAUTokenDetails" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<%@ Register Src="~/FormPanels/AccountUpdater/wucTokenDetails.ascx" TagName="wucTokenDetails" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<script type='text/javascript' src="../js/bootstrap.min.js"></script>
<script type='text/javascript' src="../js/MPSAddressAutoComplete.js"></script>

    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The AU token detail report will display every update made on the accounts. Click on
        Source ID to view the details of the transaction/recurring rules/customer. 
    </asp:Panel>
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    <uc2:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="" DefaultButton="btnSearch">
        <table width="100%">
            <tr>
                <td valign="top">
                    <table>
                        <tr>
                             <td class="lblEdit">
                        Time Frame:
                    </td>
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
                            </td>
                        </tr>
                         <tr>
                            <td class="lblEdit">Source:
                            </td>
                            <td>
                                <asp:DropDownList ID="Source" runat="server" Width="125px">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Transactions</asp:ListItem>
                                    <asp:ListItem Value="2">Recurring Rules</asp:ListItem>
                                    <asp:ListItem Value="3">Customer Vault</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                    <table style="table-layout: fixed">
                        <tr>
                            <td class="lblEdit">Account No:
                            </td>
                            <td>
                                <asp:TextBox ID="CardTokenID" runat="server" Width="120px" MaxLength="16"></asp:TextBox>
                                  <%--<asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="CardTokenID"
                                    Display="None" ErrorMessage="Invalid CardTokenID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator>   --%>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">Source ID:
                            </td>
                            <td>
                                <asp:TextBox ID="SourceID" runat="server" Width="120px"></asp:TextBox>
                              <%--   <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="SourceID"
                                    Display="None" ErrorMessage="Invalid SourceID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator>   --%>      
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">Token ID:
                            </td>
                            <td>
                                <asp:TextBox ID="TokenID" runat="server" Width="120px"></asp:TextBox>
                                <%--<asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="TokenID"
                                    Display="None" ErrorMessage="Invalid TokenID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator>     --%>                           
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">Account Name:
                            </td>
                            <td>
                                <asp:TextBox ID="AccountName" runat="server" MaxLength="22" Width="120px"></asp:TextBox>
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
                            <asp:Button ID="btnSearch" runat="server" CssClass="button" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                                CssClass="button" ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"
                                CausesValidation="False" />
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
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
   <uc1:wucTokenDetails ID="grdToken" runat="server" />
</asp:Content>
