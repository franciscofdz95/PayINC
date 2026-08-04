<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPageTransactions.master"  CodeBehind="frmFraudXPSummary.aspx.cs" Inherits="pxp.FormReports.frmFraudXPSummary" Title="Fraud XP Summary" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">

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
                </tr>
            </table>
        </div>
    </asp:Panel>
    <br />
    <fieldset>
        <legend>Search Results</legend>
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
                </td>
            </tr>
        </table>
        <br />
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="grdFXPFilters" runat="server" AllowPaging="false" AutoGenerateColumns="False"
                        CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt" 
                        AllowSorting="True" OnSorting="grd_Sorting" ShowFooter="True">
                        <Columns>
                            <asp:BoundField DataField="Enabled" HeaderText="Filter On" SortExpression="Enabled" >
                                <ItemStyle HorizontalAlign="left"   />
                            </asp:BoundField>
                            <asp:BoundField DataField="FilterName" HeaderText="Fraud XP Filter" SortExpression="FilterName">
                                <ItemStyle HorizontalAlign="left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="UniqueCount" HeaderText="Unique Count" SortExpression="UniqueCount" >
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="HitCount" HeaderText="Count" SortExpression="HitCount">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="UniqueVolume" HeaderText="Unique Amount" DataFormatString="{0:N}" SortExpression="UniqueVolume">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Volume" HeaderText="Amount" DataFormatString="{0:N}" SortExpression="Volume">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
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
                        <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                            <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                            <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                            <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                            <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnExport" runat="server" CssClass="button" CommandName="grd" Text="Begin Export" OnClick="btnExport_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
        <br /><br />
    </fieldset>


</asp:Content>
