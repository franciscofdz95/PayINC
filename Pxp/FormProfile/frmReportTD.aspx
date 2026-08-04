<%@ Page Language="C#" MasterPageFile="~/MasterPageAdmin.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmReportTD"
    Title="Transaction Detail" Codebehind="frmReportTD.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../FormPanels/wucACHGrid2.ascx" TagName="wucACHGrid2" TagPrefix="uc3" %>
<%@ Register Src="../FormPanels/wucCCGrid2.ascx" TagName="wucCCGrid2" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        Please select your search within 90 day increments. This report will display all processed transactions. To view more details, click on the transaction ID.
        <asp:Label ID="lblNote" runat="server" EnableViewState="false">Note: The search range must be no greater than 90 day increments.</asp:Label> 
    </asp:Panel>
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <table width="100%">
            <tr>
                <td valign="top">
                    <table>
                        <tr>
                            <td class="lblEdit">
                                Payment Method:</td>
                            <td>
                                <asp:DropDownList ID="PaymentMethod" runat="server" Width="125px" AutoPostBack="True"
                                    OnSelectedIndexChanged="PaymentMethod_SelectedIndexChanged">
                                    <asp:ListItem Value="CC">Credit Card</asp:ListItem>
                                    <asp:ListItem>ACH</asp:ListItem>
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
                                To:</td>
                            <td>
                                <asp:TextBox ID="SearchEndDate" runat="server" Width="120px"></asp:TextBox>
                                <cc1:CalendarExtender ID="calSearchEndDate" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                                    TargetControlID="SearchEndDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter TO date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                ZID:</td>
                            <td>
                                <asp:TextBox ID="MerchantID" runat="server" Width="120px"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="MerchantID"
                                    Display="None" ErrorMessage="Invalid ZID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                DBA Name:</td>
                            <td>
                                <asp:TextBox ID="BusinessDBAName" runat="server" Width="120px"></asp:TextBox></td>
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
                        <tr>
                            <td class="lblEdit">
                                Transaction Types:</td>
                            <td>
                                <asp:CheckBoxList ID="TransTypeList" runat="server" RepeatColumns="2">
                                </asp:CheckBoxList></td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                    <fieldset>
                        <legend>Advanced Options</legend>
                        <asp:Panel ID="Panel1" runat="server" Height="170px" ScrollBars="Vertical">
                            <table class="advtable">
                                <tr>
                                    <td class="lblEdit">
                                        Amount:</td>
                                    <td>
                                        <asp:TextBox ID="Amount" runat="server" Width="120px"></asp:TextBox>
                                       <%-- <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="Amount"
                                            Display="None" ErrorMessage="Invalid Amount" MaximumValue="1000000" MinimumValue="0"
                                            Type="Currency"></asp:RangeValidator>--%>
                                    <%--</td>--%>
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
                                <%--Added code by Ashessh for PXP-8911--%>
                                 <tr id="trResponseMsg" runat="server">
                                    <td class="lblEdit">
                                        ResponseMsg:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ResponseMessage" runat="server" Width="125px">                                            
                                        </asp:DropDownList>
                                    </td>
                                </tr> 
                                <tr>
                                    <td class="lblEdit">
                                        <asp:Label ID="lblClerkID" runat="server" Text="Clerk ID:"></asp:Label></td>
                                    <td>
                                        <asp:TextBox ID="ClerkID" runat="server" Width="120px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Recur ID:</td>
                                    <td>
                                        <asp:TextBox ID="RecurID" runat="server" Width="120px"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="RecurID"
                                            Display="None" ErrorMessage="Invalid RecurID" MaximumValue="2147483647" MinimumValue="1"
                                            Type="Integer"></asp:RangeValidator></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        <asp:Label ID="lblNextProcessDate" runat="server" Text="Process Date:"></asp:Label></td>
                                    <td>
                                        <asp:TextBox ID="NextProcessDate" runat="server" Width="100px"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" PopupButtonID="imgNextProcessDate"
                                            TargetControlID="NextProcessDate">
                                        </cc1:CalendarExtender>
                                        <asp:ImageButton ID="imgNextProcessDate" runat="Server" AlternateText="Click to show calendar"
                                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                        <asp:RangeValidator ID="RangeValidator7" runat="server" ControlToValidate="NextProcessDate"
                                            Display="Dynamic" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                                            MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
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
                            
                                <asp:Button CssClass="button" ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button CssClass="button"
                                    ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" />
                        </center>
                    </td>
                    <td align="right">
                        Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                            <asp:ListItem Selected="True">10</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>
                        </asp:DropDownList></td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="vwACH" runat="server">
            <uc3:wucACHGrid2 ID="grdACHSales" runat="server" />
        </asp:View>
        <asp:View ID="vwCC" runat="server">
            <uc2:wucCCGrid2 ID="grdCCSales" runat="server" />
        </asp:View>
    </asp:MultiView>
</asp:Content>
