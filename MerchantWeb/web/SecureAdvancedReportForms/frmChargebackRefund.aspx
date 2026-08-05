<%@ Page Language="C#" AutoEventWireup="true"
    Title="CB Returns Comparison" Inherits="frmChargebackRefund" MasterPageFile="~/MasterPageReport.master" Codebehind="frmChargebackRefund.aspx.cs" %>

<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>

<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            CB Returns Comparison Report
        </div>
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table cellpadding="2" cellspacing="2" border="0" style="text-align: left;">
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
                        Report Date:</th>
                    <td>
                        <%-- <igsch:WebDateChooser ID="wdcFromDate" runat="server"  ToolTip="From Date"
                            Width="130px">
                        </igsch:WebDateChooser>--%>
                        <asp:DropDownList ID="ddpRun" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <th class="lblEdit">
                    </th>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click"
                            PostBackUrl="~/web/SecureAdvancedReportForms/frmChargebackRefund.aspx" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <br />
        <asp:Panel ID="Panel1" runat="server" Width="100%">
            <igchart:UltraChart ID="UltraChart7" runat="server" ChartType="Composite" Width="700px"
                Height="320px" EmptyChartText="Data Not Available." Version="19.2" Border-Thickness="1">
                <ColorModel AlphaLevel="150">
                </ColorModel>
                <CompositeChart>
                    <ChartAreas>
                        <igchartprop:ChartArea Key="area1" Bounds="1, 1, 620, 320">
                            <axes>
                                            <igchartprop:AxisItem Key="axis1" OrientationType="X_Axis" DataType="String" SetLabelAxisType="GroupBySeries" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" HorizontalAlign="Near" VerticalAlign="Center" Orientation="VerticalRightFacing">
                                            <SeriesLabels HorizontalAlign="Center" VerticalAlign="Center" Orientation="Horizontal" visible="false"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                            <igchartprop:AxisItem Key="axis2" OrientationType="Y_Axis" DataType="Numeric" SetLabelAxisType="GroupBySeries" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="&lt;DATA_VALUE:$#,###,##0.00&gt;" HorizontalAlign="Far" VerticalAlign="Near" Orientation="Horizontal">
                                            <SeriesLabels HorizontalAlign="Far" VerticalAlign="Near" Orientation="Horizontal"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                            <igchartprop:AxisItem Key="axis3" OrientationType="Y2_Axis" DataType="Numeric" SetLabelAxisType="GroupBySeries" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,###,##0.## %&gt;" HorizontalAlign="Near" VerticalAlign="Near" Orientation="Horizontal">
                                            <SeriesLabels HorizontalAlign="Center" VerticalAlign="Near" Orientation="Horizontal"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                            <igchartprop:AxisItem Key="axis4" OrientationType="X_Axis" DataType="String" SetLabelAxisType="ContinuousData" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="" HorizontalAlign="Near" VerticalAlign="Center" Orientation="VerticalRightFacing">
                                            <SeriesLabels HorizontalAlign="Center" VerticalAlign="Center" Orientation="Horizontal"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                        </axes>
                            <gridpe elementtype="None"></gridpe>
                            <border thickness="0"></border>
                        </igchartprop:ChartArea>
                    </ChartAreas>
                    <ChartLayers>
                        <igchartprop:ChartLayerAppearance ChartType="ColumnChart" ChartAreaKey="area1" AxisXKey="axis1"
                            AxisYKey="axis2" Key="chartLayer1">
                            <charttypeappearances>
                                            <igchartprop:ColumnChartAppearance ColumnSpacing="1"></igchartprop:ColumnChartAppearance>
                                        </charttypeappearances>
                        </igchartprop:ChartLayerAppearance>
                        <igchartprop:ChartLayerAppearance ChartType="LineChart" ChartAreaKey="area1" AxisXKey="axis4"
                            AxisYKey="axis3" Key="chartLayer2">
                            <charttypeappearances>
                                           <igchartprop:LineChartAppearance></igchartprop:LineChartAppearance>
                                        </charttypeappearances>
                        </igchartprop:ChartLayerAppearance>
                    </ChartLayers>
                    <Legends>
                        <igchartprop:CompositeLegend Bounds="84, 1, 15, 15" BoundsMeasureType="Percentage"
                            ChartLayerList="chartLayer1|chartLayer2">
                            <labelstyle font="Microsoft Sans Serif, 7.8pt"></labelstyle>
                        </igchartprop:CompositeLegend>
                    </Legends>
                </CompositeChart>
                <TitleBottom Text="Month" VerticalAlign="Near" Font="Microsoft Sans Serif, 8.25pt, style=Bold">
                    <Margins Right="340" Bottom="1" Left="0" Top="0"></Margins>
                </TitleBottom>
                <TitleLeft Visible="true" Text="Sales Amount" VerticalAlign="Near" HorizontalAlign="Center"
                    Font="Microsoft Sans Serif, 8.25pt, style=Bold">
                    <Margins Bottom="0" Left="2" Top="0" Right="0" />
                </TitleLeft>
                <TitleRight Visible="true" Text="% of Sales Amount" VerticalAlign="Near" HorizontalAlign="Center"
                    Font="Microsoft Sans Serif, 8.25pt, style=Bold">
                    <Margins Bottom="0" Right="2" Top="0" Left="0" />
                </TitleRight>
                <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                    Font-Underline="False"></Tooltips>
            </igchart:UltraChart>
            <igchart:UltraChart ID="UltraChart6" runat="server" ChartType="Composite" Width="700px"
                Height="320px" EmptyChartText="Data Not Available." Version="19.2" Border-Thickness="1">
                <ColorModel AlphaLevel="150">
                </ColorModel>
                <CompositeChart>
                    <ChartAreas>
                        <igchartprop:ChartArea Key="area1" Bounds="1, 1, 620, 320">
                            <axes>
                                            <igchartprop:AxisItem Key="axis1" OrientationType="X_Axis" DataType="String" SetLabelAxisType="GroupBySeries" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" HorizontalAlign="Near" VerticalAlign="Center" Orientation="VerticalRightFacing">
                                            <SeriesLabels HorizontalAlign="Center" VerticalAlign="Center" Orientation="Horizontal" visible="false"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                            <igchartprop:AxisItem Key="axis2" OrientationType="Y_Axis" DataType="Numeric" SetLabelAxisType="GroupBySeries" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,###,##0&gt;" HorizontalAlign="Far" VerticalAlign="Near" Orientation="Horizontal">
                                            <SeriesLabels HorizontalAlign="Far" VerticalAlign="Near" Orientation="Horizontal"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                            <igchartprop:AxisItem Key="axis3" OrientationType="Y2_Axis" DataType="Numeric" SetLabelAxisType="GroupBySeries" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,###,##0.## %&gt;" HorizontalAlign="Near" VerticalAlign="Near" Orientation="Horizontal">
                                            <SeriesLabels HorizontalAlign="Center" VerticalAlign="Near" Orientation="Horizontal"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                            <igchartprop:AxisItem Key="axis4" OrientationType="X_Axis" DataType="String" SetLabelAxisType="ContinuousData" TickmarkInterval="0" Extent="80">
                                            <MajorGridLines Visible="True" DrawStyle="Dot" Color="Gainsboro" Thickness="1" AlphaLevel="255"></MajorGridLines>
                                            <MinorGridLines Visible="False" DrawStyle="Dot" Color="LightGray" Thickness="1" AlphaLevel="255"></MinorGridLines>
                                            <Labels ItemFormatString="" HorizontalAlign="Near" VerticalAlign="Center" Orientation="VerticalRightFacing">
                                            <SeriesLabels HorizontalAlign="Center" VerticalAlign="Center" Orientation="Horizontal"></SeriesLabels>
                                            </Labels>
                                            </igchartprop:AxisItem>
                                        </axes>
                            <gridpe elementtype="None"></gridpe>
                            <border thickness="0"></border>
                        </igchartprop:ChartArea>
                    </ChartAreas>
                    <ChartLayers>
                        <igchartprop:ChartLayerAppearance ChartType="ColumnChart" ChartAreaKey="area1" AxisXKey="axis1"
                            AxisYKey="axis2" Key="chartLayer1">
                            <charttypeappearances>
                                            <igchartprop:ColumnChartAppearance ColumnSpacing="1"></igchartprop:ColumnChartAppearance>
                                        </charttypeappearances>
                        </igchartprop:ChartLayerAppearance>
                        <igchartprop:ChartLayerAppearance ChartType="LineChart" ChartAreaKey="area1" AxisXKey="axis4"
                            AxisYKey="axis3" Key="chartLayer2">
                            <charttypeappearances>
                                           <igchartprop:LineChartAppearance></igchartprop:LineChartAppearance>
                                        </charttypeappearances>
                        </igchartprop:ChartLayerAppearance>
                    </ChartLayers>
                    <Legends>
                        <igchartprop:CompositeLegend Bounds="84, 1, 15, 15" BoundsMeasureType="Percentage"
                            ChartLayerList="chartLayer1|chartLayer2">
                            <labelstyle font="Microsoft Sans Serif, 7.8pt"></labelstyle>
                        </igchartprop:CompositeLegend>
                    </Legends>
                </CompositeChart>
                <TitleLeft Text="Sales Count" Visible="true" VerticalAlign="Near" HorizontalAlign="Center"
                    Font="Microsoft Sans Serif, 8.25pt, style=Bold">
                    <Margins Right="0" Bottom="0" Left="2" Top="0"></Margins>
                </TitleLeft>
                 <TitleRight Text="% of Sales Count" Visible="true" VerticalAlign="Near" HorizontalAlign="Center"
                    Font="Microsoft Sans Serif, 8.25pt, style=Bold">
                    <Margins Right="2" Bottom="0" Left="0" Top="0"></Margins>
                </TitleRight>
                <TitleBottom Text="Month" VerticalAlign="Far" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                    HorizontalAlign="Far">
                    <Margins Right="340" Bottom="1" Left="0" Top="0"></Margins>
                </TitleBottom>
                <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                    Font-Underline="False"></Tooltips>
                <Data>
                    <EmptyStyle>
                        <PointStyle CharacterFont="Microsoft Sans Serif, 7.8pt"></PointStyle>
                    </EmptyStyle>
                </Data>
            </igchart:UltraChart>
            <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView1" runat="server"
                AutoGenerateColumns="False" Font-Names="Verdana" Font-Size="X-Small" CellPadding="3"
                OnRowCreated="grd1_RowCreated" CssClass="mGrid" AllowSorting="false" OnRowDataBound="grdCCBatchSummary_RowDataBound">
                <PagerStyle CssClass="pgr" />
                <HeaderStyle CssClass="header" />
                <AlternatingRowStyle CssClass="alt" />
                <FooterStyle CssClass="footer" />
                <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                <Columns>
                    <asp:BoundField DataField="Period" HeaderText="Mon-Year" HtmlEncode="False" ItemStyle-Width="65px">
                    </asp:BoundField>
                    <asp:BoundField DataField="SaleCount" HeaderText="Count" DataFormatString="{0:N0}"
                        HtmlEncode="False" ItemStyle-HorizontalAlign="Right"></asp:BoundField>
                    <asp:BoundField DataField="SaleAmount" HeaderText="Amount" DataFormatString="{0:C}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:BoundField DataField="ReturnCount" HeaderText="Count" DataFormatString="{0:N0}"
                        HtmlEncode="False" ItemStyle-HorizontalAlign="Right"></asp:BoundField>
                    <asp:BoundField DataField="ReturnAmount" HeaderText="Amount" DataFormatString="{0:C}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:BoundField DataField="%RetCount" HeaderText="% of Sales Count" DataFormatString="{0:0.00%}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:BoundField DataField="%RetAmount" HeaderText="% of Sales Amount" DataFormatString="{0:0.00%}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CBCount" HeaderText="Count" HtmlEncode="False" ItemStyle-HorizontalAlign="Right">
                    </asp:BoundField>
                    <asp:BoundField DataField="CBAmount" HeaderText="Amount" DataFormatString="{0:C}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:BoundField DataField="%CBCount" HeaderText="% of Sales Count" DataFormatString="{0:0.00%}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:BoundField DataField="%CBAmount" HeaderText="% of Sales Amount" DataFormatString="{0:0.00%}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:BoundField DataField="NetVolume" HeaderText="Net Volume" DataFormatString="{0:C}"
                        HtmlEncode="False">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
            <div class="bucketfooter">
                <div class="bucketfooter">
                    <table width="100%">
                        <tr>
                            <td align="left" style="width: 33%;">
                                <asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnExcelTrans_Click">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image3" runat="server" SkinID="SaveExcel" /></span> <span style="margin-left: 5px;">
                                            Save Excel</span></asp:LinkButton>&nbsp;&nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlReport" Visible="false" Style="visibility: hidden;">
            <div class="title1">
                Chargeback Report
                <hr class="line" />
            </div>
            <asp:Panel ID="pnlBatchSummary" runat="server" Visible="False" Width="100%">
                <asp:GridView Width="100%" HorizontalAlign="center" ID="grdCCBatchSummary" runat="server"
                    AutoGenerateColumns="False" Font-Names="Verdana" Font-Size="X-Small" CellPadding="3"
                    OnRowCreated="grd_RowCreated" CssClass="mGrid" AllowSorting="false" OnRowDataBound="grdCCBatchSummary_RowDataBound">
                    <PagerStyle CssClass="pgr" />
                    <HeaderStyle CssClass="header" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                    <Columns>
                        <%--<asp:BoundField DataField="CBReasonCode" SortExpression="CBReasonCode" HeaderText="CB Reason Code"
                        HtmlEncode="False"></asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Reason Code" SortExpression="CBREASONCODENAME">
                            <ItemTemplate>
                                <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>'
                                    ID="lblCBReasonCode"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" HtmlEncode="False"></asp:BoundField>
                        <asp:BoundField DataField="MTDCount" DataFormatString="{0:N0}" HeaderText="Count"
                            HtmlEncode="False"></asp:BoundField>
                        <asp:BoundField DataField="MTDVolume" HeaderText="Amount" DataFormatString="{0:C}"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PriorMTDCount" DataFormatString="{0:N0}" HeaderText="Count"
                            HtmlEncode="False"></asp:BoundField>
                        <asp:BoundField DataField="PriorMTDVolume" HeaderText="Amount" DataFormatString="{0:C}"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="YTDCount" DataFormatString="{0:N0}" HeaderText="Count"
                            HtmlEncode="False"></asp:BoundField>
                        <asp:BoundField DataField="YTDVolume" HeaderText="Amount" DataFormatString="{0:C}"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                    </Columns>
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooter">
                        <table width="100%">
                            <tr>
                                <td align="left" style="width: 33%;">
                                    <asp:LinkButton ID="btnExpExcelRetrievalsDay" runat="server" OnClick="btnExpExcelRetrievalsDay_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span> <span style="margin-left: 5px;">
                                                Save Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="false" Font-Bold="true"
                Font-Size="Medium">
                &nbsp; No Records Found...
            </asp:Panel>
            <br />
            <div class="title1">
                Returns Report
                <hr class="line" />
            </div>
            <asp:Panel ID="pnlRefunds" runat="server" Visible="False" Width="100%">
                <asp:GridView Width="100%" HorizontalAlign="center" ID="grdRefund" runat="server"
                    AutoGenerateColumns="False" Font-Names="Verdana" Font-Size="X-Small" CellPadding="3"
                    OnRowCreated="grd_RowCreated" CssClass="mGrid" AllowSorting="false">
                    <PagerStyle CssClass="pgr" />
                    <HeaderStyle CssClass="header" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                    <Columns>
                        <asp:BoundField DataField="TransType" HeaderText="Transaction Type" HtmlEncode="False">
                        </asp:BoundField>
                        <asp:BoundField DataField="MTDCount" DataFormatString="{0:N0}" HeaderText="Count"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="MTDVolume" HeaderText="Amount" DataFormatString="{0:C}"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PriorMTDCount" DataFormatString="{0:N0}" HeaderText="Count"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PriorMTDVolume" HeaderText="Amount" DataFormatString="{0:C}"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="YTDCount" DataFormatString="{0:N0}" HeaderText="Count"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="YTDVolume" HeaderText="Amount" DataFormatString="{0:C}"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                    </Columns>
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooter">
                        <table width="100%">
                            <tr>
                                <td align="left" style="width: 33%;">
                                    <asp:LinkButton ID="lnkRefund" runat="server" OnClick="btnExp_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span> <span style="margin-left: 5px;">
                                                Save Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                </td>
                                <td>
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlNoRefunds" runat="server" Height="" Width="100%" Visible="false"
                Font-Bold="true" Font-Size="Medium">
                &nbsp; No Records Found...
            </asp:Panel>
        </asp:Panel>
    </div>
</asp:Content>
