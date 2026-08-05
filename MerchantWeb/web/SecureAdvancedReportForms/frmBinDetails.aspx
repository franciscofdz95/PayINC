<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmBinDetailsSummary" Title="BIN Details Summary" Codebehind="frmBinDetails.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            BIN Details Summary
        </div>
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
                <tr>
                    <td valign="top">
                        <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
                            <tr>
                                <td colspan="2">
                                    <br />
                                    This Report was pulled as of
                                    <% =DateTime.Now %>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Report Date From:
                                </th>
                                <td>
                                    <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Report Date To:
                                </th>
                                <td>
                                    <ig:WebDatePicker ID="wdcEndDate" runat="server" ToolTip="End Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    BIN:
                                </th>
                                <td>
                                    <asp:TextBox runat="server" ID="tbBin" Width="125px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                </th>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                                    <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" style="width: 50%; text-align: left;">
                        <%-- <fieldset>
                            <legend>Advanced Options</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="90px">
                                <table>
                                    <tr>
                                        <th class="lblEdit">
                                            Last 4 Digit of Card No:</th>
                                        <td>
                                            <asp:TextBox ID="tbxLastFour" runat="server" MaxLength="4" Width="125px"></asp:TextBox></td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </fieldset>--%>
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <br />
        <asp:Panel runat="server" ID="pnlReport">
            <fieldset style="width: 810px; overflow: auto;">
                <legend>BIN Details Summary</legend>
                <asp:Panel runat="Server" ID="pnlBinDetails" Width="800px" ScrollBars="None">
                    <table width="100%">
                        <tr>
                            <td class="lblRight">
                                <asp:Label ID="lblRecordCount" runat="server" Text="Total Records Found: "></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="1">
                                <asp:GridView ID="grdCCBinDetail" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                                    ShowFooter="true" AllowSorting="true" OnSorting="grdCCBinDetail_Sorting" CssClass="mGrid"
                                    Font-Names="Verdana" Font-Size="x-small" CellPadding="3" OnRowDataBound="grdCCBinDetail_RowDataBound"
                                    OnRowCreated="grd_RowCreated" OnPageIndexChanging="grdCCBinDetail_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="Bin" HeaderText="BIN" />
                                        <asp:BoundField DataField="AuthCount" HeaderText="Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="AuthAmount" HeaderText="Amount" DataFormatString="{0:c}"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="AuthPercent" HeaderText="%" DataFormatString="{0:#0.00%}"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="SaleCount" HeaderText="Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="SaleAmount" DataFormatString="{0:c}" HeaderText="Amount"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="SalePercent" HeaderText="%" DataFormatString="{0:#0.00%}"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="ReturnCount" HtmlEncode="False" HeaderText="Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="ReturnAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="Amount" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="ReturnPercent" HeaderText="%" DataFormatString="{0:#0.00%}"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="DeclineCount" HeaderText="Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="DeclineAmount" DataFormatString="{0:c}" HeaderText="Amount"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="DeclinePercent" HeaderText="%" DataFormatString="{0:#0.00%}"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="CBCount" HeaderText="Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="CBAmount" HeaderText="Amount" DataFormatString="{0:c}"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="CBPercent" HeaderText="%" ItemStyle-HorizontalAlign="Right"
                                            DataFormatString="{0:#0.00%}" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="1">
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="LinkButton5" runat="server" OnClick="btnExpExcelBinsDay_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image6" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                            <td align="right">
                                                Export:&nbsp;
                                            </td>
                                            <td align="left">
                                                <asp:RadioButtonList ID="rdExport" runat="server" RepeatColumns="2">
                                                    <asp:ListItem Selected="true" Value="0">Current Page</asp:ListItem>
                                                    <asp:ListItem Value="1">All Pages</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                            <td align="right">
                                                Page Size:
                                                <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>20</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem Selected="True">50</asp:ListItem>
                                                    <asp:ListItem>100</asp:ListItem>
                                                    <asp:ListItem>500</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel runat="server" ID="pnlNoRecords" Visible="false">
                    No Data....
                </asp:Panel>
            </fieldset>
            <br />
        </asp:Panel>
    </div>
</asp:Content>
