<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackSearch"
    Title="Untitled Page" CodeBehind="frmChargebackSearch.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucCBQueue.ascx" TagName="wucCBQueue" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="Server">
    <script type="text/javascript" src="../../js/jquery.cookie.js"></script>
    <script type="text/javascript" src="../../js/jquery.toggle_heading.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Case Search
        </div>
        <asp:Panel ID="pnlSearch" runat="server" Width="100%">
            <p style="color: red; text-align: justify">
            "Pre-Resolved cases are not disputable chargebacks and are therefore omitted from the Chargeback Management Tool. <br />
            Please see the Pre-Resolved Detail Report for details on your Pre-Resolved cases."
        </p>
            <%-- code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 start--%>
            <p style="text-align: justify">
                “Beginning in April 2018, Visa Claims Resolution guidelines dictate that Visa allocation disputes be handled through pre-arbitration. Filing a pre-arbitration request may cost $500 if you lose the case.  To initiate a pre-arbitration request, please fax case details and compelling evidence to
                <asp:Label ID="lblFaxNumber" runat="server" Text=""></asp:Label>."                
            </p>
            <%-- code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 start--%>
            <%-- Start : code added by Satyajit for PXP-13245 [Placeholder (MDR) - Display static message in CBMS for filing prearb cases] on 06-09-2020--%>
            <p style="text-align: justify">
                "Beginning July 2020, Mastercard Dispute Resolution guidelines require pre-arbitration cases for the following reason codes to be initiated by issuing banks, as opposed to merchants: 4837 (Fraud), 4853 (Cardholder Disputes), and 4834 (Point of Interaction Errors). The cost of pre-arbitration varies, dependent upon merchant action and case result. To inquire regarding a pre-arbitration case related to the reason codes above, please reach out to your bank via fax at
                <asp:Label ID="lblMDRFaxNumber" runat="server" Text=""></asp:Label>."
            </p>
            <%-- End   : code added by Satyajit for PXP-13245 [Placeholder (MDR) - Display static message in CBMS for filing prearb cases] on 06-09-2020--%>
            <table border="0" cellpadding="0" cellspacing="0" width="680px">

                <tr>
                    <td valign="top">
                        <div style="padding-left: 40px;">
                            <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
                                <tr>
                                    <th class="lblEdit">Search Date Type:</th>
                                    <td>
                                        <asp:DropDownList runat="server" ID="SearchBy" Width="130px">
                                            <asp:ListItem Value="ReportDate">Case Date</asp:ListItem>
                                            <asp:ListItem Value="TransactionDate">Transaction Date</asp:ListItem>
                                            <%--<asp:ListItem Value="RespondByDate">Respond By</asp:ListItem>--%>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <th class="lblEdit">Begin Date:</th>
                                    <td>
                                        <ig:WebDatePicker ID="SearchBeginDate" runat="server" ToolTip="From Date" Width="130px"
                                            Nullable="False">
                                        </ig:WebDatePicker>
                                    </td>
                                </tr>
                                <tr>
                                    <th class="lblEdit">End Date:</th>
                                    <td>
                                        <ig:WebDatePicker ID="SearchEndDate" runat="server" ToolTip="To Date" Width="130px"
                                            Nullable="False">
                                        </ig:WebDatePicker>
                                    </td>
                                </tr>
                                <tr>
                                    <th class="lblEdit">Case Number:</th>
                                    <td>
                                        <asp:TextBox ID="CaseNumber" runat="server" Width="125px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <th class="lblEdit">Case Type:</th>
                                    <td>
                                        <asp:DropDownList ID="ChargebackType" runat="server" Width="130px">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="R">Retrievals</asp:ListItem>
                                            <asp:ListItem Value="1" Selected="true">1: First Chargeback</asp:ListItem>
                                            <asp:ListItem Value="2">2: Second Presentment</asp:ListItem>
                                            <asp:ListItem Value="3">3: Arbitration Chargeback</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <%--  <tr>
                            <th class="lblEdit">
                                Transaction Type:</th>
                            <td>
                                <asp:DropDownList ID="ddlTransType" runat="server" Width="130px">
                                    <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                    <asp:ListItem Value="1">Sale (S)</asp:ListItem>
                                    <asp:ListItem Value="2">Return (R)</asp:ListItem>
                                    <asp:ListItem Value="3">Cash Advance (C)</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>--%>
                                <tr>
                                    <th class="lblEdit">Amount:</th>
                                    <td>
                                        <asp:DropDownList ID="AmountOperator" runat="server">
                                            <asp:ListItem Value="1"> &lt; </asp:ListItem>
                                            <asp:ListItem Value="2"> &lt;= </asp:ListItem>
                                            <asp:ListItem Selected="True" Value="3"> = </asp:ListItem>
                                            <asp:ListItem Value="4"> &gt;= </asp:ListItem>
                                            <asp:ListItem Value="5"> &gt; </asp:ListItem>
                                        </asp:DropDownList>
                                        <ig:WebCurrencyEditor ID="wceTransAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                            MinValue="0.01" Width="80px">
                                        </ig:WebCurrencyEditor>
                                    </td>
                                </tr>

                                <%-- <tr>
                                    <th class="lblEdit">
                                        CBCaseID:</th>
                                    <td>
                                        <asp:TextBox ID="CBCaseID" runat="server" Width="125px"></asp:TextBox>
                                    </td>
                                </tr>--%>

                                <tr>
                                    <th></th>
                                    <td>
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                    <td valign="top" style="width: 50%; text-align: left;">
                        <fieldset>
                            <legend>Advanced Options</legend>
                            <asp:Panel ID="Panel1" runat="server">
                                <table>

                                    <tr>
                                        <th class="lblEdit">Reference Number:</th>
                                        <td>
                                            <ig:WebTextEditor ID="ReferenceNumber" runat="server" MaxLength="26" SelectionOnFocus="SelectAll"
                                                ToolTip="ReferenceNumber" Width="125px">
                                            </ig:WebTextEditor>
                                        </td>
                                    </tr>

                                    <tr>
                                        <th class="lblEdit">Authorization Code:</th>
                                        <td>
                                            <ig:WebTextEditor ID="AuthCode" runat="server" MaxLength="10" SelectionOnFocus="SelectAll"
                                                ToolTip="Authorization Code" Width="125px">
                                            </ig:WebTextEditor>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">Last 4 Digit of Card No.:</th>
                                        <td>
                                            <asp:TextBox ID="Last4CC" runat="server" MaxLength="4" Width="125px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">Chargeback Reason Codes:</th>
                                        <td>
                                            <asp:DropDownList ID="ReturnReasonCode" runat="server" Width="130px">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>

                                    <tr>
                                        <th class="lblEdit">Retrieval Reason Codes:</th>
                                        <td>
                                            <asp:DropDownList ID="RRReasonCode" runat="server" Width="130px">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>

                                    <tr>
                                        <th class="lblEdit">Card Type:</th>
                                        <td>
                                            <asp:DropDownList ID="CardType" runat="server" Width="130px">
                                                <asp:ListItem Value="-1">All</asp:ListItem>
                                                <asp:ListItem Value="1">Visa</asp:ListItem>
                                                <asp:ListItem Value="2">Mastercard</asp:ListItem>
                                                <asp:ListItem Value="3">Amex</asp:ListItem>
                                                <asp:ListItem Value="4">Discover</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">Case Status:
                                        </th>
                                        <td>
                                            <asp:DropDownList ID="CaseStatus" runat="server" Width="130px">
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
        </asp:Panel>
        <uc1:wucCBQueue ID="WucCBQueue1" ShowActions="True" runat="server" ShowRecordType="False" ShowRespondBy="false" ShowRecommendedRespondBy="True"/>
    </div>
</asp:Content>
