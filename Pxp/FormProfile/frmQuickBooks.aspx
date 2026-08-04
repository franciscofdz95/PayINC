<%@ Page Language="C#" AutoEventWireup="true" Inherits="FormProfile_frmQuickBooks"
    Title="Quick Books" MasterPageFile="~/MasterPageTransactions.master" Codebehind="frmQuickBooks.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ValidationSummary CssClass="error" runat="server" DisplayMode="BulletList" ID="vs"
        ValidationGroup="group1" />
    <asp:ValidationSummary CssClass="error" runat="server" DisplayMode="BulletList" ID="ValidationSummary1"
        ValidationGroup="group2" />
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="" DefaultButton="btnSubmit">
        <fieldset>
            <legend>Transactions Search</legend>
            <table cellspacing="3" width="90%" align="center">
                <tr>
                    <td class="lblRight">
                        Begin Date:</td>
                    <td>
                        <asp:TextBox ID="SearchBeginDate" runat="server" Width="120px" ValidationGroup="group1"></asp:TextBox>
                        <cc1:CalendarExtender ID="calSearchBeginDate" runat="server" Enabled="True" PopupButtonID="imgSearchBeginDate"
                            TargetControlID="SearchBeginDate">
                        </cc1:CalendarExtender>
                        <asp:ImageButton ID="imgSearchBeginDate" runat="Server" AlternateText="Click to show calendar"
                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" ValidationGroup="group1" />
                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                            Display="None" ErrorMessage="Begin date must be between 1/1/1950 to 1/1/2079"
                            MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date" ValidationGroup="group1"></asp:RangeValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                            Display="None" ErrorMessage="Please Enter Begin date." ValidationGroup="group1"></asp:RequiredFieldValidator>
                    </td>
                    <td class="lblRight">
                        End Date:</td>
                    <td>
                        <asp:TextBox ID="SearchEndDate" runat="server" Width="120px" ValidationGroup="group1"></asp:TextBox>
                        <cc1:CalendarExtender ID="calSearchEndDate" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                            TargetControlID="SearchEndDate">
                        </cc1:CalendarExtender>
                        <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" ValidationGroup="group1" />
                        <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                            Display="None" ErrorMessage="End date must be between 1/1/1950 to 1/1/2079" MaximumValue="1/1/2079"
                            MinimumValue="1/1/1950" Type="Date" ValidationGroup="group1"></asp:RangeValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchEndDate"
                            Display="None" ErrorMessage="Please Enter End date." ValidationGroup="group1"></asp:RequiredFieldValidator>
                        <asp:CompareValidator runat="server" ControlToCompare="SearchBeginDate" ControlToValidate="SearchEndDate"
                            ValidationGroup="group1" Display="none" ErrorMessage="From date should be less than End date"
                            Operator="GreaterThanEqual" Type="Date"></asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="center" colspan="4">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click"
                            ValidationGroup="group1" OnClientClick="openlink()" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <fieldset>
        <legend>Export to QuickBook</legend>
        <asp:Panel ID="pnlDetail" runat="server" Height="" Width="" Visible="false" DefaultButton="btnExport">
            <table cellspacing="3" width="90%" align="center">
                <tr>
                    <td colspan="2">
                        <span style="font-size: xx-small; font-style: italic;">QuickBooks Data is ready for
                            Export.Please set the Revenue and Deposit accounts and click the Export to QuickBooks
                            button</span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label runat="server" ID="lblDate"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <b style="font-size: medium;"><u>Account Info</u></b>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" style="width: 10%;">
                        Revenue Account:</td>
                    <td>
                        <asp:TextBox runat="server" ID="txtRevenue" ValidationGroup="group2"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtRevenue"
                            Display="None" ErrorMessage="Please Enter Revenue Account." ValidationGroup="group2"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="reg1" runat="server" ControlToValidate="txtRevenue"
                            Display="none" ErrorMessage="Invalid Revenue Account" ValidationExpression="^[0-9]+$"
                            ValidationGroup="group2"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" style="width: 10%;">
                        Deposit Account:</td>
                    <td>
                        <asp:TextBox runat="server" ID="txtDeposit" ValidationGroup="group2"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtDeposit"
                            Display="None" ErrorMessage="Please Enter Deposit Account." ValidationGroup="group2"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtDeposit"
                            Display="none" ErrorMessage="Invalid Deposit Account" ValidationExpression="^[0-9]+$"
                            ValidationGroup="group2"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="grdBatch" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                            ShowFooter="True" OnRowCreated="grd_RowCreated" OnRowDataBound="grdBatch_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="CardType" />
                                <asp:BoundField HeaderText="Count" DataField="ChargeCnt" ItemStyle-HorizontalAlign="right"
                                    DataFormatString="{0:D0}" />
                                <asp:BoundField HeaderText="Amount" DataField="ChargeAmt" ItemStyle-HorizontalAlign="right"
                                    DataFormatString="{0:N}" />
                                <asp:BoundField HeaderText="Count" DataField="RefundCnt" ItemStyle-HorizontalAlign="right"
                                    DataFormatString="{0:D0}" />
                                <asp:BoundField HeaderText="Amount" DataField="RefundAmt" ItemStyle-HorizontalAlign="right"
                                    DataFormatString="{0:N}" />
                                <asp:BoundField HeaderText="Count" DataField="TotalCnt" ItemStyle-HorizontalAlign="right"
                                    DataFormatString="{0:D0}" />
                                <asp:BoundField HeaderText="Amount" DataField="TotalAmt" ItemStyle-HorizontalAlign="right"
                                    DataFormatString="{0:N}" />
                            </Columns>
                            <PagerStyle CssClass="pgr" />
                            <FooterStyle CssClass="footer" HorizontalAlign="right" />
                            <AlternatingRowStyle CssClass="alt" />
                            <PagerSettings Mode="NumericFirstLast" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                        <asp:Label runat="server" ID="lblNote" Font-Size="XX-Small">
                <b>Please Note:</b>You must save this file to your computer's hard drive and import it using 
                "File -> Import -> IIF Files..." in QuickBooks
                        </asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnExport" runat="server" Text="Export to QuickBooks" OnClick="btnExport_Click"
                            ValidationGroup="group2" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                            Visible="false" ShowFooter="True" OnRowDataBound="grd_RowDataBound">
                            <Columns>
                                <asp:BoundField HeaderText="!TRNS" DataField="!TRNS" />
                                <asp:BoundField HeaderText="TRNSID" DataField="TRNSID" />
                                <asp:BoundField HeaderText="TRNSTYPE" DataField="TRNSTYPE" />
                                <asp:BoundField HeaderText="DATE" DataField="DATE" DataFormatString="{0:MM/dd/yy}" />
                                <asp:BoundField HeaderText="ACCNT" DataField="ACCNT" />
                                <asp:BoundField HeaderText="NAME" DataField="NAME" />
                                <asp:BoundField HeaderText="CLASS" DataField="CLASS" />
                                <asp:BoundField HeaderText="AMOUNT" DataField="AMOUNT" />
                                <asp:BoundField HeaderText="DOCNUM" DataField="DOCNUM" />
                                <asp:BoundField HeaderText="MEMO" DataField="MEMO" HtmlEncode="false" />
                                <asp:BoundField HeaderText="CLEAR" DataField="CLEAR" />
                                <asp:BoundField HeaderText="PAYMETH" DataField="PAYMETH" />
                                <asp:BoundField DataField="TransType" />
                                <asp:BoundField DataField="CardType" />
                            </Columns>
                            <PagerStyle CssClass="pgr" />
                            <FooterStyle CssClass="footer" />
                            <AlternatingRowStyle CssClass="alt" />
                            <PagerSettings Mode="NumericFirstLast" />
                        </asp:GridView>
                        <asp:GridView ID="grd2" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                            Visible="false" ShowFooter="True">
                            <Columns>
                                <asp:BoundField HeaderText="!SPL" DataField="!SPL" />
                                <asp:BoundField HeaderText="SPLID" DataField="SPLID" />
                                <asp:BoundField HeaderText="TRNSTYPE" DataField="TRNSTYPE" />
                                <asp:BoundField HeaderText="DATE" DataField="DATE" DataFormatString="{0:MM/dd/yy}" />
                                <asp:BoundField HeaderText="ACCNT" DataField="ACCNT" />
                                <asp:BoundField HeaderText="NAME" DataField="NAME" />
                                <asp:BoundField HeaderText="CLASS" DataField="CLASS" />
                                <asp:BoundField HeaderText="AMOUNT" DataField="AMOUNT" />
                                <asp:BoundField HeaderText="DOCNUM" DataField="DOCNUM" />
                                <asp:BoundField HeaderText="MEMO" DataField="MEMO" />
                                <asp:BoundField HeaderText="CLEAR" DataField="CLEAR" />
                                <asp:BoundField HeaderText="PAYMETH" DataField="PAYMETH" />
                            </Columns>
                            <PagerStyle CssClass="pgr" />
                            <FooterStyle CssClass="footer" />
                            <AlternatingRowStyle CssClass="alt" />
                            <PagerSettings Mode="NumericFirstLast" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Label runat="server" ID="lblData" Text="No Data...." Visible="false"></asp:Label>
    </fieldset>
</asp:Content>
