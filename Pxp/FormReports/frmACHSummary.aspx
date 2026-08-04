<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmACHSummary" Title="ACH Summary" Codebehind="frmACHSummary.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The ACH Summary can be reviewed here. This report will detail all transactions
        related to your ACH account.
    </asp:Panel>
    <asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <table width="100%">
            <tr>
                <td valign="top">
                    <table>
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
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter TO date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                            </td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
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
    <fieldset>
        <legend>
            <asp:Label ID="lblGridTitle" runat="server" Text=""></asp:Label></legend>
        <table width="100%">
            <tr>
                <td class="lblLeft">
                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="1">
                        <ProgressTemplate>
                            <b>Loading...</b>&nbsp;&nbsp;<asp:Image ID="aspImg1" runat="server" ImageUrl="~/images/ajax-loader4.GIF" />
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </td>
                <td class="lblRight">
                    Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="645px" Visible="false"
            ScrollBars="horizontal">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="grd" runat="server" AllowPaging="false" AutoGenerateColumns="False"
                        CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                        OnPageIndexChanging="grd_PageIndexChanging" OnRowCreated="grd_RowCreated" AllowSorting="false"
                        OnSorting="grd_Sorting" ShowFooter="True" OnRowDataBound="grd_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="Date" HeaderText="Date">
                                <ItemStyle HorizontalAlign="left" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="cnt">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="DebitCnt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Amount">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="DebitAmt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="cnt">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="CreditCnt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Amount">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="CreditAmt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="cnt">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="ReturnCnt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Amount">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="ReturnAmt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Trans Amount">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="FeeTransAmt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Return Amount">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="FeeReturnAmt" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Deposit" ItemStyle-Width="50px" HeaderStyle-Width="50px">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="Deposit" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Withdrawal">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="Withdraw" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="End of Day Balance">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server" ID="Balance" NavigateUrl="" ForeColor="black" Font-Underline="false"></asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" />
                        <FooterStyle CssClass="footer" />
                        <AlternatingRowStyle CssClass="alt" />
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
            <table width="100%">
                <tr>
                    <td align="left">
                        <asp:DropDownList ID="ddlRange" runat="server">
                            <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                            <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                            <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                            <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                            <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                            <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnExport" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExport_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        Note: Export contains additional fields.</td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
    </fieldset>
</asp:Content>
