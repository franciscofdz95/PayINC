<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmTransactionBreakdown"
    Title="Transaction Breakdown" Codebehind="frmTransactionBreakdown.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Transaction Breakdown
        </div>
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
                <tr>
                    <td colspan="2">
                        <br />
                        This Report was pulled as of
                        <% =DateTime.Now %>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
                            <tr>
                                <th class="lblEdit">
                                    Report Date From:</th>
                                <td>
                                    <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Report Date To:</th>
                                <td>
                                    <ig:WebDatePicker ID="wdcEndDate" runat="server" ToolTip="End Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                </th>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                                    <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" /></td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" style="width: 50%; text-align: left;">
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <br />
        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="100%">
            <Tabs>
                <ig:ContentTabItem Text="By AVS" ScrollBars="Hidden">
                    <Template>
                        <div style="width: 710px;">
                            <asp:Panel ID="pnlAVS" runat="server" Visible="False" Width="100%" HorizontalAlign="center" ScrollBars="horizontal">
                                <asp:GridView Width="100%" HorizontalAlign="Center" ID="GridView1" runat="server"
                                    AutoGenerateColumns="False" AllowSorting="True" OnSorting="grd_Sorting1" CssClass="mGrid"
                                    Font-Names="Verdana" Font-Size="X-Small" ShowFooter="True" CellPadding="3" OnRowCreated="grd_RowCreated"
                                    OnRowDataBound="GridView1_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <RowStyle HorizontalAlign="Right" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="AVS Code" SortExpression="AVS">
                                            <ItemTemplate>
                                                <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("Avs") %>'
                                                    ID="lblAvsResultID"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="VisaCount" HeaderText="Visa" SortExpression="VisaCount" />
                                        <asp:BoundField DataField="MCCount" HtmlEncode="False" HeaderText="MC" SortExpression="MCCount" />
                                        <asp:BoundField DataField="AmexCount" HeaderText="Amex" SortExpression="AmexCount" />
                                        <asp:BoundField DataField="DiscoverCount" HeaderText="Disc" SortExpression="DiscoverCount" />
                                        <%--<asp:BoundField DataField="BankCardCount" HeaderText="V/MC (B)" SortExpression="BankCardCount" />--%>
                                        <asp:BoundField HeaderText="Total" DataField="TotalCount" SortExpression="TotalCount" />
                                        <asp:BoundField DataField="VisaAmount" DataFormatString="{0:c}" HeaderText="Visa"
                                            SortExpression="VisaAmount" />
                                        <asp:BoundField DataField="MCAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="MC" SortExpression="MCAmount" />
                                        <asp:BoundField DataField="AmexAmount" DataFormatString="{0:c}" HeaderText="Amex"
                                            SortExpression="AmexAmount" />
                                        <asp:BoundField DataField="DiscoverAmount" HeaderText="Disc" DataFormatString="{0:c}"
                                            SortExpression="DiscoverAmount" />
                                        <%-- <asp:BoundField DataField="BankCardAmount" HeaderText="V/MC (B)" DataFormatString="{0:c}"
                                            SortExpression="BankCardAmount" />--%>
                                        <asp:BoundField HeaderText="Total" DataField="TotalAmount" SortExpression="TotalAmount"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="VisaPercent" HeaderText="Visa" SortExpression="VisaPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="MCPercent" HeaderText="MC" SortExpression="MCPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="AmexPercent" HeaderText="Amex" SortExpression="AmexPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="DiscoverPercent" HeaderText="Disc" SortExpression="DiscoverPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <%--<asp:BoundField DataField="BankCardPercent" HeaderText="V/MC (B)" SortExpression="BankCardPercent"
                                            DataFormatString="{0:#0.00%}" />--%>
                                        <asp:BoundField HeaderText="Total" DataField="TotalPercent" SortExpression="TotalPercent"
                                            DataFormatString="{0:#0.00%}" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="btnExpExcelTransactionsDay" runat="server" OnClick="btnExpExcel1_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlNoRecordsAVS" runat="server" Height="" Width="100%" Visible="false"
                                Font-Bold="true" Font-Size="Medium">
                                &nbsp; No Records Found...
                            </asp:Panel>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By Sales Amount" ScrollBars="Hidden">
                    <Template>
                        <div style="width: 760px; overflow:visible;">
                            <asp:Panel ID="pnlAmount" runat="server" Visible="False" Width="98%" HorizontalAlign="center" ScrollBars="Horizontal">
                                <div style="text-align: right">
                                    Records Found:
                                    <asp:Label runat="server" ID="lblRecordCount">0</asp:Label>
                                </div>
                                <asp:GridView DataSourceID="ObjectDataSource2" Width="99%" HorizontalAlign="center"
                                    ID="GridView2" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                                    AllowSorting="true" OnRowDataBound="GridView1_RowDataBound" OnSorting="grd_Sorting2"
                                    CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small" ShowFooter="true" CellPadding="3"
                                    OnRowCreated="grd_RowCreated" OnPageIndexChanging="grd_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <RowStyle HorizontalAlign="right" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="TransAmount" HeaderText="Amount" DataFormatString="{0:c}"
                                            SortExpression="TransAmount" />
                                        <asp:BoundField DataField="VisaCount" HeaderText="Visa" SortExpression="VisaCount" />
                                        <asp:BoundField DataField="MCCount" HtmlEncode="False" HeaderText="MC" SortExpression="MCCount" />
                                        <asp:BoundField DataField="AmexCount" HeaderText="Amex" SortExpression="AmexCount" />
                                        <asp:BoundField DataField="DiscoverCount" HeaderText="Disc" SortExpression="DiscoverCount" />
                                        <%--<asp:BoundField DataField="BankCardCount" HeaderText="V/MC (B)" SortExpression="BankCardCount" />--%>
                                        <asp:BoundField HeaderText="Total" DataField="TotalCount" SortExpression="TotalCount" />
                                        <asp:BoundField DataField="VisaAmount" DataFormatString="{0:c}" HeaderText="Visa"
                                            SortExpression="VisaAmount" />
                                        <asp:BoundField DataField="MCAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="MC" SortExpression="MCAmount" />
                                        <asp:BoundField DataField="AmexAmount" DataFormatString="{0:c}" HeaderText="Amex"
                                            SortExpression="AmexAmount" />
                                        <asp:BoundField DataField="DiscoverAmount" HeaderText="Disc" DataFormatString="{0:c}"
                                            SortExpression="DiscoverAmount" />
                                        <%--<asp:BoundField DataField="BankCardAmount" HeaderText="V/MC (B)" DataFormatString="{0:c}"
                                            SortExpression="BankCardAmount" />--%>
                                        <asp:BoundField HeaderText="Total" DataField="TotalAmount" SortExpression="TotalAmount"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="VisaPercent" HeaderText="Visa" SortExpression="VisaPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="MCPercent" HeaderText="MC" SortExpression="MCPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="AmexPercent" HeaderText="Amex" SortExpression="AmexPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="DiscoverPercent" HeaderText="Disc" SortExpression="DiscoverPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <%-- <asp:BoundField DataField="BankCardPercent" HeaderText="V/MC (B)" SortExpression="BankCardPercent"
                                            DataFormatString="{0:#0.00%}" />--%>
                                        <asp:BoundField HeaderText="Total" DataField="TotalPercent" SortExpression="TotalPercent"
                                            DataFormatString="{0:#0.00%}" />
                                    </Columns>
                                </asp:GridView>
                                <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="GetTransactionBreakdownAmountPaging"
                                    EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetTransactionBreakdownAmountPagingCount"
                                    StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                                    OnSelecting="ods_Selecting" TypeName="DataGridPaging">
                                    <SelectParameters>
                                        <asp:Parameter Name="prms" Type="Object" />
                                        <asp:Parameter Name="PageSize" Type="Int32" />
                                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="LinkButton5" runat="server" OnClick="btnExpExcel2_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image6" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                            <td align="right">
                                                Export:&nbsp;</td>
                                            <td align="left">
                                                <asp:RadioButtonList ID="rdExport" runat="server" RepeatColumns="2">
                                                    <asp:ListItem Selected="true" Value="0">Current Page</asp:ListItem>
                                                    <asp:ListItem Value="1">All Pages</asp:ListItem>
                                                </asp:RadioButtonList></td>
                                            <td align="right">
                                                Page Size:
                                                <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>20</asp:ListItem>
                                                    <asp:ListItem Selected="True">25</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>100</asp:ListItem>
                                                    <asp:ListItem>500</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlNoRecordsAmount" runat="server" Height="" Width="100%" Visible="false"
                                Font-Bold="true" Font-Size="Medium">
                                &nbsp;No Records Found...
                            </asp:Panel>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>
    </div>
</asp:Content>
