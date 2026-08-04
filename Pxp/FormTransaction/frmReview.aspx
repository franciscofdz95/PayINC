<%@ Page Title="Review Transactions" Language="C#" MasterPageFile="~/MasterPageTransactions.master"
    AutoEventWireup="true" CodeBehind="frmReview.aspx.cs" Inherits="frmReview" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Src="../FormPanels/wucACHGrid2.ascx" TagName="wucACHGrid2" TagPrefix="uc3" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../FormPanels/wucCCGrid2.ascx" TagName="wucCCGrid2" TagPrefix="uc2" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebResizingExtender.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics2.WebUI.WebResizingExtender.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        Transactions that were flagged for further review can be found here. These transactions
        triggered various Fraud XP filters and require your attention.
    </asp:Panel>
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    <uc2:wucMessage ID="WucMessage1" runat="server" />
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
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter To date."></asp:RequiredFieldValidator>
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
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="Please enter From date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Trans ID:
                            </td>
                            <td>
                                <asp:TextBox ID="TransID" runat="server" Width="120px"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="TransID"
                                    Display="None" ErrorMessage="Invalid TransID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Acct. Last 4 Digit:
                            </td>
                            <td>
                                <asp:TextBox ID="Last4CC" runat="server" Width="120px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Account Name:
                            </td>
                            <td>
                                <asp:TextBox ID="AccountName" runat="server" MaxLength="22" Width="120px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Amount:
                            </td>
                            <td>
                                <asp:TextBox ID="Amount" runat="server" Width="120px"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="Amount"
                                    Display="None" ErrorMessage="Invalid Amount" MaximumValue="1000000" MinimumValue="0"
                                    Type="Currency"></asp:RangeValidator>
                            </td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                    <fieldset>
                        <legend>Advanced Options</legend>
                        <asp:Panel ID="pnlAdvanceSearch" runat="server" Height="185px" ScrollBars="Vertical"
                            onscroll="SetDivPosition()">
                            <table class="advtable" style="table-layout:fixed">
                                <tr>
                                    <td class="lblEdit" style="width:35%;">
                                        Ref. #:
                                    </td>
                                    <td class="fieldnote" style="width:65%;">
                                        <asp:TextBox ID="ReferenceNumber" runat="server" MaxLength="22" Width="165px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Customer ID:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomerID" runat="server" MaxLength="50" Width="165px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Customer Name:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomerName" runat="server" Width="165px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        <asp:Label ID="lblClerkID" runat="server" Text="Clerk ID:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="ClerkID" runat="server" Width="165px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Recur ID:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="RecurID" runat="server" Width="165px"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="RecurID"
                                            Display="None" ErrorMessage="Invalid RecurID" MaximumValue="2147483647" MinimumValue="1"
                                            Type="Integer"></asp:RangeValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Filter:
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlFilters" width="165px">                                            
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </fieldset>
                </td>
            </tr>
        </table>
        <br />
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
    <br />
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="vwACH" runat="server">
            <uc3:wucACHGrid2 ID="grdACHSales" runat="server" />
        </asp:View>
        <asp:View ID="vwCC" runat="server">
            <uc2:wucCCGrid2 ID="grdCCSales" runat="server" />
        </asp:View>
    </asp:MultiView>
</asp:Content>
