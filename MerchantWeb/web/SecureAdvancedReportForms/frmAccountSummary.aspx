<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="True" Inherits="frmAccountSummary" Title="Account Summary" Codebehind="frmAccountSummary.aspx.cs" %>

<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Account Summary Report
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
                                    Report Date:
                                </th>
                                <td>
                                    <asp:DropDownList ID="ddpRun" runat="server">
                                    </asp:DropDownList>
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
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <br />
        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="810px">
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="By Trend" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlTransGraphs" Width="100%" Visible="false" Style="display: inline;">
                            <div class="graphsingle">
                                <igchart:UltraChart ID="rptTransAmount" runat="server" EmptyChartText="Data Not Available."
                                    Version="10.1" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Width="703px" Height="300px">
                                    <Data SwapRowsAndColumns="true">
                                    </Data>
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
                                        <Skin ApplyRowWise="False">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                                    FillStopColor="53, 200, 255" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                                    FillStopColor="255, 255, 81" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                                    FillStopColor="254, 117, 16" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 100, 30"
                                                    FillStopColor="148, 89, 47" StrokeWidth="0"></igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <ColumnChart>
                                        <ChartText>
                                            <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="0" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                                Row="-2" Visible="False" VerticalAlign="Far" HorizontalAlign="Center"></igchartprop:ChartTextAppearance>
                                            <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="1" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                                Row="-2" Visible="False" VerticalAlign="Far" PositionFromRadius="0"></igchartprop:ChartTextAppearance>
                                        </ChartText>
                                    </ColumnChart>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="5000" LineThickness="1"
                                            Extent="60">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;" VerticalAlign="Center"
                                                Font="Verdana, 7pt" Orientation="Horizontal" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="VerticalLeftFacing"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X LineEndCapStyle="Flat" Visible="True" TickmarkInterval="0" LineThickness="1" Extent="25">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                            <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <TitleBottom Text="Month" Font="Microsoft Sans Serif, 8.25pt, style=Bold" Extent="33"
                                        VerticalAlign="near" Margins-Right="300" HorizontalAlign="center">
                                    </TitleBottom>
                                    <TitleLeft Text="Amount" Font="Microsoft Sans Serif, 8.25pt, style=Bold" VerticalAlign="Center"
                                        HorizontalAlign="Center" Extent="33" Visible="true">
                                    </TitleLeft>
                                   
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="15" Visible="true" Location="Right">
                                        <Margins Bottom="50" Right="1" Left="0" Top="1" />
                                    </Legend>
                                </igchart:UltraChart>
                                <igchart:UltraChart ID="rptTransCount" runat="server" EmptyChartText="Data Not Available."
                                    Version="10.1" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Width="703px" Height="300px">
                                    <Data SwapRowsAndColumns="true">
                                    </Data>
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
                                        <Skin ApplyRowWise="False">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                                    FillStopColor="53, 200, 255" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                                    FillStopColor="255, 255, 81" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                                    FillStopColor="254, 117, 16" StrokeWidth="0"></igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 100, 30"
                                                    FillStopColor="148, 89, 47" StrokeWidth="0"></igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <ColumnChart>
                                        <ChartText>
                                            <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="0" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                                Row="-2" Visible="False" VerticalAlign="Far" HorizontalAlign="Center"></igchartprop:ChartTextAppearance>
                                            <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="1" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                                Row="-2" Visible="False" VerticalAlign="Far" PositionFromRadius="0"></igchartprop:ChartTextAppearance>
                                        </ChartText>
                                    </ColumnChart>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="100" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Font="Verdana, 7pt"
                                                Orientation="Horizontal" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="VerticalLeftFacing"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X LineEndCapStyle="Flat" Visible="True" TickmarkInterval="0" LineThickness="1" Extent="25">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                            <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <TitleBottom Text="Month" Font="Microsoft Sans Serif, 8.25pt, style=Bold" Extent="33"
                                        VerticalAlign="near" Margins-Right="300" HorizontalAlign="center">
                                    </TitleBottom>
                                    <TitleLeft Text="Count" Font="Microsoft Sans Serif, 8.25pt, style=Bold" VerticalAlign="Center"
                                        HorizontalAlign="Center" Extent="33" Visible="true">
                                    </TitleLeft>
                                  
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,##,##0&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="15" Visible="true" Location="Right">
                                        <Margins Bottom="50" Right="1" Left="0" Top="1" />
                                    </Legend>
                                </igchart:UltraChart>
                            </div>
                        </asp:Panel>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlTransAccount" runat="server" Width="100%">
                                <br />
                                <div class="title1">
                                    Trans Type By Amount
                                    <hr class="line" />
                                </div>
                                <asp:GridView Width="700px" HorizontalAlign="center" ID="Gridview1" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="Gridview1_Sorting"
                                    OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="Gridview1_RowDataBound" OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <HeaderStyle Width="80px" />
                                    <Columns>
                                        <asp:BoundField DataField="TransType" HtmlEncode="False" HeaderText="Trans Type"
                                            SortExpression="TransType" ControlStyle-Width="120px" HeaderStyle-Width="120px" />
                                        <asp:BoundField DataField="Col1" SortExpression="Col1" ItemStyle-HorizontalAlign="right"
                                            ControlStyle-Width="80px" />
                                        <asp:BoundField DataField="Col2" SortExpression="Col2" ItemStyle-HorizontalAlign="right"
                                            ControlStyle-Width="80px" />
                                        <asp:BoundField DataField="Col3" SortExpression="Col3" ItemStyle-HorizontalAlign="right"
                                            ControlStyle-Width="80px" />
                                        <asp:BoundField DataField="Col4" SortExpression="Col4" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="80px" />
                                        <asp:BoundField DataField="Col5" SortExpression="Col5" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="80px" />
                                        <asp:BoundField DataField="Col6" SortExpression="Col6" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="80px" />
                                        <%--<asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="50px" />
                                        <asp:BoundField DataField="Col8" SortExpression="Col8" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="50px" />
                                        <asp:BoundField DataField="Col9" SortExpression="Col9" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="50px" />
                                        <asp:BoundField DataField="Col10" SortExpression="Col10" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="50px" />
                                        <asp:BoundField DataField="Col11" SortExpression="Col11" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="50px" />
                                        <asp:BoundField DataField="Col12" SortExpression="Col12" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="50px" />--%>
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="btnExpExcelAccountsDay" runat="server" OnClick="btnExpExcelAccountsDay_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                </div>
                                <br />
                                <div class="title1">
                                    Trans Type By Count
                                    <hr class="line" />
                                </div>
                                <asp:GridView Width="700px" HorizontalAlign="center" ID="Gridview4" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="Gridview1_Sorting"
                                    OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="Gridview4_RowDataBound" OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="TransType" HtmlEncode="False" HeaderText="Trans Type"
                                            SortExpression="TransType" ItemStyle-Width="90px" />
                                        <asp:BoundField DataField="Col1" SortExpression="Col1" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col2" SortExpression="Col2" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col3" SortExpression="Col3" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col4" SortExpression="Col4" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col5" SortExpression="Col5" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col6" SortExpression="Col6" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <%-- <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col8" SortExpression="Col8" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col9" SortExpression="Col9" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col10" SortExpression="Col10" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col11" SortExpression="Col11" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />
                                        <asp:BoundField DataField="Col12" SortExpression="Col12" ItemStyle-HorizontalAlign="right"
                                            ItemStyle-Width="70px" />--%>
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnExpExcelAccountsTrendCount_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlNoRecords1" runat="server" Visible="false" Font-Bold="true" Font-Size="Medium">
                                &nbsp; No Records Found...
                            </asp:Panel>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By Payment Type" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        Contains sales, returns, and voids
                        <br />
                        <asp:Panel runat="server" ID="pnlCardGraphs" Width="100%">
                            <div class="graphsingle">
                                <igchart:UltraChart ID="rptCardAmount" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="700px">
                                    <LineChart EndStyle="ArrowAnchor" StartStyle="ArrowAnchor">
                                    </LineChart>
                                    <Axis>
                                        <Y Visible="True" TickmarkInterval="20" LineThickness="1" Extent="65" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;" VerticalAlign="Center"
                                                Font="Verdana, 7pt" Orientation="Horizontal" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;"
                                                    Orientation="Horizontal" VerticalAlign="far">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="20" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#0.##&gt;" VerticalAlign="Center" FontColor="Gray"
                                                Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal" FontColor="Gray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Near" FontColor="Gray"
                                                Orientation="VerticalLeftFacing" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="VerticalLeftFacing"
                                                    FontColor="Gray" VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="Gray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="Gray" VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="DimGray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="DimGray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X Visible="True" LineThickness="1" Extent="35" TickmarkStyle="Smart" TickmarkPercentage="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Far" Orientation="horizontal"
                                                HorizontalAlign="Far" Font="Verdana, 8pt">
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <ColorModel AlphaLevel="150" ColorBegin="Pink" ColorEnd="DarkRed" ModelStyle="CustomLinear">
                                    </ColorModel>
                                    <Effects>
                                        <Effects>
                                            <igchartprop:GradientEffect>
                                            </igchartprop:GradientEffect>
                                        </Effects>
                                    </Effects>
                                
                                    <Legend SpanPercentage="15" Visible="true" Location="Right">
                                        <Margins Bottom="50" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <Data ZeroAligned="True">
                                    </Data>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;" />
                                    <TitleBottom Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Month" VerticalAlign="Near"
                                        HorizontalAlign="Center" Margins-Right="350">
                                    </TitleBottom>
                                    <TitleLeft Text="Amount" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                                <igchart:UltraChart ID="rptCardCount" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="700px">
                                    <LineChart EndStyle="ArrowAnchor" StartStyle="ArrowAnchor">
                                    </LineChart>
                                    <Axis>
                                        <Y Visible="True" TickmarkInterval="50" LineThickness="1" Extent="35" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Far" Font="Verdana, 7pt">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="&lt;DATA_VALUE:##,##0&gt;" Orientation="Horizontal"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="50" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#0.##&gt;" VerticalAlign="Center" FontColor="Gray"
                                                Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal" FontColor="Gray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Near" FontColor="Gray"
                                                Orientation="VerticalLeftFacing" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="VerticalLeftFacing"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="Gray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="Gray" VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="DimGray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="DimGray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X Visible="True" LineThickness="1" Extent="35" TickmarkStyle="Smart" TickmarkPercentage="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Far" Orientation="horizontal"
                                                HorizontalAlign="Far" Font="Verdana, 8pt">
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <ColorModel AlphaLevel="150" ColorBegin="Pink" ColorEnd="DarkRed" ModelStyle="CustomLinear">
                                    </ColorModel>
                                    <Effects>
                                        <Effects>
                                            <igchartprop:GradientEffect>
                                            </igchartprop:GradientEffect>
                                        </Effects>
                                    </Effects>
                                    <Legend SpanPercentage="15" Visible="true" Location="Right">
                                        <Margins Bottom="50" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <Data ZeroAligned="True">
                                    </Data>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,##,##0&gt;" />
                                    <TitleBottom Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Month" VerticalAlign="Near"
                                        HorizontalAlign="Center" Margins-Right="350">
                                    </TitleBottom>
                                    <TitleLeft Text="Count" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                            </div>
                        </asp:Panel>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlCardAccount" runat="server" Width="700px">
                                <div class="title1">
                                    Payment Type By Amount
                                    <hr class="line" />
                                </div>
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView2" runat="server"
                                    AutoGenerateColumns="false" CssClass="mGrid" ShowFooter="false" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="Gridview2_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="CardType" HeaderText="Payment Type" SortExpression="CardType" />
                                        <asp:BoundField DataField="Col1" SortExpression="Col1" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col2" SortExpression="Col2" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col3" SortExpression="Col3" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col4" SortExpression="Col4" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col5" SortExpression="Col5" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col6" SortExpression="Col6" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <%-- <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col8" SortExpression="Col8" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col9" SortExpression="Col9" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col10" SortExpression="Col10" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col11" SortExpression="Col11" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="Col12" SortExpression="Col12" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />--%>
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton6" runat="server" OnClick="btnExpExcel_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image7" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>
                                </div>
                                <div class="title1">
                                    Payment Type By Count
                                    <hr class="line" />
                                </div>
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="Gridview5" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="Gridview1_Sorting"
                                    OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="Gridview2_RowDataBound" OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="CardType" HtmlEncode="False" HeaderText="Payment Type"
                                            SortExpression="CardType" />
                                        <asp:BoundField DataField="Col1" SortExpression="Col1" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col2" SortExpression="Col2" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col3" SortExpression="Col3" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col4" SortExpression="Col4" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col5" SortExpression="Col5" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col6" SortExpression="Col6" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <%-- <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col8" SortExpression="Col8" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col9" SortExpression="Col9" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col10" SortExpression="Col10" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col11" SortExpression="Col11" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="Col12" SortExpression="Col12" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:N0}" />--%>
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton2" runat="server" OnClick="btnExpExcelAccountsPaymentTypeCount_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image3" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlNoRecords2" runat="server" Font-Bold="true" Font-Size="Medium"
                                Visible="false">
                                &nbsp;No Records Found...
                            </asp:Panel>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By Day" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        Contains sales, returns, and voids
                        <br />
                        <asp:Panel runat="server" ID="pnlDayGraphs" Width="700px">
                            <div class="graphsingle">
                                <igchart:UltraChart ID="rptDayCount" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="700px">
                                    <LineChart EndStyle="ArrowAnchor" StartStyle="ArrowAnchor">
                                    </LineChart>
                                    <Axis>
                                        <Y Visible="True" TickmarkInterval="50" LineThickness="1" Extent="55" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:$#,###,##0.00&gt;" VerticalAlign="Center"
                                                Orientation="Horizontal" HorizontalAlign="Far" Font="Verdana, 7pt">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="&lt;DATA_VALUE:$#,###,##0.00&gt;"
                                                    Orientation="Horizontal" VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="50" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#0.##&gt;" VerticalAlign="Center" FontColor="Gray"
                                                Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal" FontColor="Gray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Near" FontColor="Gray"
                                                Orientation="VerticalLeftFacing" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="VerticalLeftFacing"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="Gray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="Gray" VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="DimGray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="DimGray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X Visible="True" LineThickness="1" Extent="30" TickmarkStyle="Smart" TickmarkPercentage="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Far" Orientation="Horizontal"
                                                HorizontalAlign="Far" Font="Verdana, 7pt">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="Horizontal" VerticalAlign="Far">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <ColorModel AlphaLevel="150" ColorBegin="Pink" ColorEnd="DarkRed" ModelStyle="CustomLinear">
                                    </ColorModel>
                                    <Effects>
                                        <Effects>
                                            <igchartprop:GradientEffect>
                                            </igchartprop:GradientEffect>
                                        </Effects>
                                    </Effects>
                                    <Legend SpanPercentage="15" Visible="true" Location="Right">
                                        <Margins Bottom="50" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <Data ZeroAligned="True">
                                    </Data>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;" />
                                    <TitleBottom Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Day" VerticalAlign="Near"
                                        HorizontalAlign="Center" Margins-Right="350">
                                    </TitleBottom>
                                    <TitleLeft Text="Amount" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                            </div>
                            <div class="graphsingle">
                                <igchart:UltraChart ID="rptDayAmount" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="700px">
                                    <LineChart EndStyle="ArrowAnchor" StartStyle="ArrowAnchor">
                                    </LineChart>
                                    <Axis>
                                        <Y Visible="True" TickmarkInterval="20" LineThickness="1" Extent="65" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.##&gt;" VerticalAlign="Center"
                                                Font="Verdana, 7pt" Orientation="Horizontal" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="&lt;DATA_VALUE:#,##,##0.##&gt;"
                                                    Orientation="Horizontal" VerticalAlign="far">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="20" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#0.##&gt;" VerticalAlign="Center" FontColor="Gray"
                                                Orientation="Horizontal" HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal" FontColor="Gray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Near" FontColor="Gray"
                                                Orientation="VerticalLeftFacing" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="VerticalLeftFacing"
                                                    FontColor="Gray" VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="Gray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="Gray" VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0" LineThickness="1" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="" VerticalAlign="Center" FontColor="DimGray" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" FontColor="DimGray"
                                                    VerticalAlign="Center">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X Visible="True" LineThickness="1" Extent="30" TickmarkStyle="Smart" TickmarkPercentage="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Far" Orientation="horizontal"
                                                HorizontalAlign="Far" Font="Verdana, 7pt">
                                                <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="Horizontal" VerticalAlign="Far">
                                                    <Layout Behavior="Auto">
                                                    </Layout>
                                                </SeriesLabels>
                                                <Layout Behavior="Auto">
                                                </Layout>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <ColorModel AlphaLevel="150" ColorBegin="Pink" ColorEnd="DarkRed" ModelStyle="CustomLinear">
                                    </ColorModel>
                                    <Effects>
                                        <Effects>
                                            <igchartprop:GradientEffect>
                                            </igchartprop:GradientEffect>
                                        </Effects>
                                    </Effects>
                                     <Legend SpanPercentage="15" Visible="true" Location="Right">
                                        <Margins Bottom="50" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <Data ZeroAligned="True">
                                    </Data>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,##,##0&gt;" />
                                    <TitleBottom Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Day" VerticalAlign="Near"
                                        HorizontalAlign="Center" Margins-Right="350">
                                    </TitleBottom>
                                    <TitleLeft Text="Count" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                            </div>
                        </asp:Panel>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlDayAccount" runat="server" Width="100%">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView3" runat="server"
                                    AutoGenerateColumns="False" AllowSorting="True" OnSorting="Gridview1_Sorting"
                                    ShowFooter="true" OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                    Font-Size="X-Small" CellPadding="3" OnRowDataBound="Gridview3_RowDataBound" OnRowCreated="grd_RowCreated"
                                    OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="Day" HeaderText="Day" SortExpression="Day" />
                                        <asp:BoundField DataField="MTDCount" HeaderText="Count" SortExpression="MTDCount"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="MTDVolume" DataFormatString="{0:c}" HeaderText="Amount"
                                            ItemStyle-HorizontalAlign="right" SortExpression="MTDVolume" />
                                        <asp:BoundField DataField="PriorMTDCount" HeaderText="Count" SortExpression="PriorMTDCount"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="PriorMTDVolume" DataFormatString="{0:c}" HeaderText="Amount"
                                            ItemStyle-HorizontalAlign="right" SortExpression="PriorMTDVolume" />
                                        <asp:BoundField DataField="YTDCount" HeaderText="Count" SortExpression="YTDCount"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:N2}" />
                                        <asp:BoundField DataField="YTDVolume" DataFormatString="{0:c}" HeaderText="Amount"
                                            ItemStyle-HorizontalAlign="right" SortExpression="YTDVolume" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="LinkButton5" runat="server" OnClick="btnExcel_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image6" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlNoRecords3" runat="server" Visible="False" Font-Bold="true" Font-Size="Medium">
                                &nbsp; No Records Found...
                            </asp:Panel>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>
    </div>
</asp:Content>
