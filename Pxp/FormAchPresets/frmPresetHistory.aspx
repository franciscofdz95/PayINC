<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmPresetHistory"
    Title="Preset History" Codebehind="frmPresetHistory.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="../FormPanels/wucACHGrid2.ascx" TagName="wucACHGrid2" TagPrefix="uc4" %>
<%@ Register Src="../FormPanels/wucTransaction.ascx" TagName="wucTransaction" TagPrefix="uc1" %>
<%@ Register Src="../FormPanels/wucTransactionACHReadOnly.ascx" TagName="wucTransactionACHReadOnly"
    TagPrefix="uc3" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        ACH Presets are similar to recurring subscription rules. Presets will allow you
        to process a recurring transaction with a variable transaction amount. This page
        will display a history of all presets that were processed
    </asp:Panel>
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowSummary="true" />
        <table width="100%">
            <tr>
                <td valign="top">
                    <table>
                        <tr>
                            <td class="lblEdit">
                                From:</td>
                            <td>
                                <asp:TextBox ID="SearchBeginDate" runat="server" Width="120px" TabIndex="14"></asp:TextBox>
                                <cc1:CalendarExtender ID="cetdCal" runat="server" Enabled="True" PopupButtonID="imgNextProcessDate"
                                    TargetControlID="SearchBeginDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgNextProcessDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                                    ErrorMessage="From date must be between 1/1/1950 to 1/1/2079" MaximumValue="1/1/2079"
                                    MinimumValue="1/1/1950" Display="None" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="valProcessDateReq" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="Dynamic" Text="*" ErrorMessage="Please Enter From Date."></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                To:</td>
                            <td>
                                <asp:TextBox ID="SearchEndDate" runat="server" Width="120px" TabIndex="14"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" PopupButtonID="ImageButton1"
                                    TargetControlID="SearchEndDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="ImageButton1" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="SearchEndDate"
                                    ErrorMessage="To date must be between 1/1/1950 to 1/1/2079" MaximumValue="1/1/2079"
                                    MinimumValue="1/1/1950" Display="None" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchEndDate"
                                    Display="Dynamic" Text="*" ErrorMessage="Please Enter To Date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Trans ID:</td>
                            <td>
                                <asp:TextBox ID="TransID" runat="server" Width="120px"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="TransID"
                                    Display="None" ErrorMessage="Invalid TransID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator>
                            </td>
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
                        <asp:Panel ID="Panel1" runat="server" Height="138px" ScrollBars="Vertical">
                            <table class="advtablesmall">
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
                                    <td style="width: 85px">
                                        <asp:TextBox ID="CustomerName" runat="server" Width="120px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Status:</td>
                                    <td>
                                        <asp:DropDownList ID="StatusID" runat="server" Width="125px">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="0">Open</asp:ListItem>
                                            <asp:ListItem Value="3">Cancelled</asp:ListItem>
                                            <asp:ListItem Value="4">Closed</asp:ListItem>
                                            <asp:ListItem Value="9">Returned</asp:ListItem>
                                            <asp:ListItem Value="8">Voided</asp:ListItem>
                                            <asp:ListItem Value="11">Rejected</asp:ListItem>
                                        </asp:DropDownList></td>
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
                            <asp:Button CssClass="button" ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                                CssClass="button" ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" />
                        </center>
                    </td>
                    <td align="right">
                        Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                            <asp:ListItem Selected="True">10</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>
                            <asp:ListItem>100</asp:ListItem>
                            <asp:ListItem>250</asp:ListItem>
                            <asp:ListItem>500</asp:ListItem>
                        </asp:DropDownList></td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <uc4:wucACHGrid2 ID="grdACHSales" runat="server" />
    <br />
    <uc4:wucACHGrid2 ID="grdACHCredit" runat="server" />
    <ig:WebDialogWindow ID="dlgTransaction" runat="server" Height="675px" Width="610px"
        Modal="True" InitialLocation="Centered" WindowState="Hidden">
        <ContentPane>
            <Template>
                <uc3:wucTransactionACHReadOnly ID="pnlTransaction" runat="server" />
            </Template>
        </ContentPane>
        <Header CaptionText="ACH Transaction">
        </Header>
    </ig:WebDialogWindow>
</asp:Content>
