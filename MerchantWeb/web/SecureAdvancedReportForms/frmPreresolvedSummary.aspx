<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmPreresolvedSummary" Title="Pre-Resolved Summary" Codebehind="frmPreresolvedSummary.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script id="Infragistics" type="text/javascript">

    function UltraChart7_ClientOnShowTooltip(text, tooltip_ref)
    {
        alert(text);
        if (text.length > 0)
        {
            if (text.indexOf(' ') == 0)
            {  
                 //chart area that does not have an item label reformat
                tooltip_ref.innerHTML = Math.round(Number(text.substring(0, text.length - 1)) / 100);
            }
            else if (text.indexOf(' ') > 0)
            {  
                //chart area that has an item label remove the item label
                tooltip_ref.innerHTML = text.substring(text.indexOf(' ') + 1);
            }
        }
    }
    </script>

    <div class="outer13">
        <div class="pageheader13">
            Pre-resolved Summary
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
                                    Report Date:</th>
                                <td>
                                    <%-- <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>--%>
                                    <asp:DropDownList runat="server" ID="ddpRun" Width="100px">
                                    </asp:DropDownList>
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
        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="810px">
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="By Trend" EnableDynamicUpdatePanel="False">
                    <Template>
                        <asp:Panel runat="server" ID="Panel3" Width="100%">
                            <br />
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
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" HorizontalAlign="Near" VerticalAlign="Center" Orientation="horizontal">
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
                                            <Labels ItemFormatString="" HorizontalAlign="Near" VerticalAlign="Center" Orientation="horizontal">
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
                                    Font-Underline="False" Format="custom" FormatString="<LABEL>"></Tooltips>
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
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" HorizontalAlign="Near" VerticalAlign="Center" Orientation="horizontal">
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
                                            <Labels ItemFormatString="" HorizontalAlign="Near" VerticalAlign="Center" Orientation="horizontal">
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
                        </asp:Panel>
                        <br />
                        <asp:Panel ID="Panel4" runat="server" Width="100%">
                            <div class="graphsinglegrid">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="grdTrend" runat="server"
                                    AutoGenerateColumns="False" Font-Names="Verdana" Font-Size="X-Small" CellPadding="3"
                                    OnRowCreated="grd1_RowCreated" CssClass="mGrid" AllowSorting="false" OnRowDataBound="grdTrend_RowDataBound">
                                    <PagerStyle CssClass="pgr" />
                                    <HeaderStyle CssClass="header" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <FooterStyle CssClass="footer" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="Period" HeaderText="Mon-Year" HtmlEncode="False" ItemStyle-Width="65px">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="TransCount" HeaderText="Count" HtmlEncode="False" ItemStyle-HorizontalAlign="Right"
                                            DataFormatString="{0:N0}"></asp:BoundField>
                                        <asp:BoundField DataField="TransVolume" HeaderText="Amount" DataFormatString="{0:c}"
                                            HtmlEncode="False">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CBCount" HeaderText="Count" HtmlEncode="False" ItemStyle-HorizontalAlign="Right"
                                            DataFormatString="{0:N0}"></asp:BoundField>
                                        <asp:BoundField DataField="CBAmount" HeaderText="Amount" DataFormatString="{0:c}"
                                            HtmlEncode="False">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ChargebackRatio" HeaderText="% of Pre-Resolved Count" DataFormatString="{0:0.00%}"
                                            HtmlEncode="False">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="% of Sales Amount" HeaderText="% of Pre-Resolved Amount" DataFormatString="{0:0.00%}"
                                            HtmlEncode="False">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnExcelChargebacks_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="Panel5" runat="server" Height="" Width="100%" Visible="false" Font-Bold="true"
                            Font-Size="Medium">
                            No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By Card Type" EnableDynamicUpdatePanel="False">
                    <Template>
                        <asp:Panel runat="server" ID="pnlGraphs" Width="100%">
                            <br />
                            <br />
                            <br />
                            <br />
                            <div class="graphcolright">
                                <igchart:UltraChart ID="UltraChart1" runat="server" EmptyChartText="Data Not Available"
                                    Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="200px" Width="340px" ChartType="PieChart">
                                    <Data UseRowLabelsColumn="True">
                                        <EmptyStyle>
                                            <LineStyle DrawStyle="Dash"></LineStyle>
                                        </EmptyStyle>
                                    </Data>
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin" Scaling="Random">
                                        <Skin ApplyRowWise="true">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                                    FillStopColor="53, 200, 255" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                                    FillStopColor="254, 117, 16" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                                    FillStopColor="255, 255, 81" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Crimson"
                                                    FillStopColor="Brown" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Fuchsia"
                                                    FillStopColor="255, 128, 255" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Purple"
                                                    FillStopColor="DarkMagenta" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Yellow"
                                                    FillStopColor="255, 255, 128" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Maroon"
                                                    FillStopColor="SaddleBrown" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Olive"
                                                    FillStopColor="192, 192, 0" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="BurlyWood"
                                                    FillStopColor="Tan" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Gray"
                                                    FillStopColor="LightGray" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="50" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,###,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0">
                                            <Labels VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near"
                                                Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near"
                                                Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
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
                                            <Labels HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <TitleBottom Text="Count By Card Type" Extent="33" VerticalAlign="near" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Margins-Right="110">
                                    </TitleBottom>
                                    <TitleTop Text="MTD" Extent="33" VerticalAlign="near" HorizontalAlign="Center" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Margins-Right="50">
                                        <Margins Bottom="0" Left="0" Right="50" Top="0" />
                                    </TitleTop>
                                     <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False"></Tooltips>
                                    <Legend SpanPercentage="33" Visible="True" Location="Right" BorderThickness="0">
                                        <Margins Bottom="0" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <PieChart OthersCategoryPercent="0">
                                        <ChartText>
                                            <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="-2" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                                Row="-2" Visible="True">
                                            </igchartprop:ChartTextAppearance>
                                        </ChartText>
                                    </PieChart>
                                    <GanttChart>
                                        <CompletePercentagesPE Fill="Yellow" />
                                        <EmptyPercentagesPE Fill="White" />
                                        <LinkLineStyle EndStyle="ArrowAnchor" />
                                        <OwnersLabelStyle Font="Microsoft Sans Serif, 7.8pt" />
                                    </GanttChart>
                                    <AreaChart LineDrawStyle="Solid">
                                    </AreaChart>
                                    <HistogramChart>
                                        <ColumnAppearance ColumnSpacing="0" />
                                        <LineAppearance>
                                            <PE Fill="Red" />
                                        </LineAppearance>
                                    </HistogramChart>
                                </igchart:UltraChart>
                            </div>
                            <div class="graphcolleft">
                                <igchart:UltraChart ID="rptTransCount" runat="server" EmptyChartText="Data Not Available"
                                    Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="200px" Width="340px">
                                    <Data ZeroAligned="true">
                                        <EmptyStyle>
                                            <LineStyle DrawStyle="Dash"></LineStyle>
                                        </EmptyStyle>
                                    </Data>
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
                                        <Skin ApplyRowWise="True">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                                    FillStopColor="53, 200, 255" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                                    FillStopColor="254, 117, 16" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                                    FillStopColor="255, 255, 81" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="100" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:$#,###,##0.00&gt;" VerticalAlign="Center"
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
                                    <TitleBottom Text="Card Type" Font="Microsoft Sans Serif, 8.25pt, style=Bold" Extent="33"
                                        VerticalAlign="near" HorizontalAlign="center">
                                        <Margins Right="100" />
                                    </TitleBottom>
                                    <TitleLeft Text="Pre-Resolved Amount" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Visible="true" HorizontalAlign="center" VerticalAlign="center">
                                    </TitleLeft>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$##,#0.00&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="21" Visible="false" Location="right" BorderThickness="0">
                                        <Margins Bottom="0" Right="1" Left="0" Top="1" />
                                    </Legend>
                                </igchart:UltraChart>
                            </div>
                        </asp:Panel>
                        <br />
                        <asp:Panel ID="pnlPreResolvedDay" runat="server" Visible="False" Width="100%">
                            <div class="graphsinglegrid">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="grdCCPreResolvedDetail" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCChargebackDetail_Sorting"
                                    OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="grdCCChargebackDetail_RowDataBound"
                                    OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging" ShowFooter="true">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <RowStyle HorizontalAlign="right" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="CardType" ItemStyle-HorizontalAlign="left" HtmlEncode="False"
                                            HeaderText="Card Type" SortExpression="CardType" />
                                        <asp:BoundField DataField="CBCount" HtmlEncode="False" HeaderText="Pre-Resolved  Count"
                                            SortExpression="CBCount" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="CBAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="Pre-Resolved Amount" SortExpression="CBAmount" ControlStyle-CssClass="decValue" />
                                        <asp:BoundField DataField="TransCount" HeaderText="Sales Count" SortExpression="TransCount"
                                            ControlStyle-CssClass="intValue" DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="TransVolume" DataFormatString="{0:c}" HeaderText="Pre-Resolved Amount"
                                            SortExpression="TransVolume" ControlStyle-CssClass="decValue" />
                                        <asp:BoundField DataField="ChargebackRatio" DataFormatString="{0:#0.00%}" HeaderText="Pre-Resolved Ratio"
                                            SortExpression="ChargebackRatio" ControlStyle-CssClass="perValue" />
                                        <asp:BoundField DataField="% of Sales Amount" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Amount"
                                            SortExpression="% of Sales Amount" ControlStyle-CssClass="perValue" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="btnExpExcelPreResolvedDay" runat="server" OnClick="btnExpExcelPreResolvedDay_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="100%" Visible="false"
                            Font-Bold="true" Font-Size="Medium">
                            No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By Reason Code" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlReasonCharts" Width="100%">
                            <div>
                                <igchart:UltraChart ID="UltraChart2" runat="server" EmptyChartText="Data Not Available"
                                    Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="200px" Width="340px" ChartType="PieChart">
                                    <Data UseRowLabelsColumn="True">
                                        <EmptyStyle>
                                            <LineStyle DrawStyle="Dash"></LineStyle>
                                        </EmptyStyle>
                                    </Data>
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
                                        <Skin ApplyRowWise="true">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Blue"
                                                    FillStopColor="RoyalBlue" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Crimson"
                                                    FillStopColor="Brown" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Fuchsia"
                                                    FillStopColor="255, 128, 255" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Purple"
                                                    FillStopColor="DarkMagenta" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Yellow"
                                                    FillStopColor="255, 255, 128" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Maroon"
                                                    FillStopColor="SaddleBrown" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Olive"
                                                    FillStopColor="192, 192, 0" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="BurlyWood"
                                                    FillStopColor="Tan" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Gray"
                                                    FillStopColor="LightGray" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="50" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,###,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0">
                                            <Labels VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near"
                                                Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal" HorizontalAlign="Near"
                                                Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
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
                                            <Labels HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                                    <TitleBottom Text="Count By Card Type" Extent="33" VerticalAlign="near" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Margins-Right="110">
                                    </TitleBottom>
                                    <TitleTop Text="MTD" Extent="33" VerticalAlign="near" HorizontalAlign="Center" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Margins-Right="50">
                                        <Margins Bottom="0" Left="0" Right="50" Top="0" />
                                    </TitleTop>
                                     <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False"></Tooltips>
                                    <Legend SpanPercentage="20" Visible="True" Location="Right" BorderThickness="0">
                                        <Margins Bottom="0" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <PieChart OthersCategoryPercent="0">
                                        <ChartText>
                                            <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="-2" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                                Row="-2" Visible="True">
                                            </igchartprop:ChartTextAppearance>
                                        </ChartText>
                                    </PieChart>
                                    <GanttChart>
                                        <CompletePercentagesPE Fill="Yellow" />
                                        <EmptyPercentagesPE Fill="White" />
                                        <LinkLineStyle EndStyle="ArrowAnchor" />
                                        <OwnersLabelStyle Font="Microsoft Sans Serif, 7.8pt" />
                                    </GanttChart>
                                    <AreaChart LineDrawStyle="Solid">
                                    </AreaChart>
                                    <HistogramChart>
                                        <ColumnAppearance ColumnSpacing="0" />
                                        <LineAppearance>
                                            <PE Fill="Red" />
                                        </LineAppearance>
                                    </HistogramChart>
                                </igchart:UltraChart>
                            </div>
                            <div>
                                <igchart:UltraChart ID="UltraChart3" runat="server" EmptyChartText="Data Not Available"
                                    Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="200px" Width="340px">
                                    <Data ZeroAligned="true">
                                        <EmptyStyle>
                                            <LineStyle DrawStyle="Dash"></LineStyle>
                                        </EmptyStyle>
                                    </Data>
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
                                        <Skin ApplyRowWise="true">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Blue"
                                                    FillStopColor="RoyalBlue" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Crimson"
                                                    FillStopColor="Brown" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Fuchsia"
                                                    FillStopColor="255, 128, 255" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Purple"
                                                    FillStopColor="DarkMagenta" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Yellow"
                                                    FillStopColor="255, 255, 128" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Maroon"
                                                    FillStopColor="SaddleBrown" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Olive"
                                                    FillStopColor="192, 192, 0" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="BurlyWood"
                                                    FillStopColor="Tan" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Gray"
                                                    FillStopColor="LightGray" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="500" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart" RangeMin="00">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:$#,###,##0.00&gt;" VerticalAlign="Center"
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
                                            <Labels ItemFormatString="&lt;DATA_VALUE:00&gt;" VerticalAlign="Center" Orientation="Horizontal"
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
                                    <TitleBottom Text="Reason Code" Font="Microsoft Sans Serif, 8.25pt, style=Bold" Extent="33"
                                        VerticalAlign="near" HorizontalAlign="center">
                                        <Margins Right="100" />
                                    </TitleBottom>
                                    <TitleLeft Text="Pre-Resolved Amount" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Visible="true" HorizontalAlign="center" VerticalAlign="center">
                                    </TitleLeft>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$##,#0.00&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="20" Visible="false" Location="right" BorderThickness="0">
                                        <Margins Bottom="0" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <AreaChart LineDrawStyle="Solid">
                                    </AreaChart>
                                </igchart:UltraChart>
                            </div>
                        </asp:Panel>
                        <br />
                        <asp:Panel runat="server" ID="pnlCBReason" Width="100%">
                            <div class="graphsinglegrid">
                                <fieldset>
                                    <legend>All Pre-Resolved by Reason Code</legend>
                                    <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView1" runat="server"
                                        AutoGenerateColumns="false" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                        CellPadding="3" OnRowDataBound="GridView1_RowDataBound" ShowFooter="true">
                                        <FooterStyle CssClass="footer" />
                                        <PagerStyle CssClass="pgr" />
                                        <AlternatingRowStyle CssClass="alt" />
                                        <RowStyle HorizontalAlign="right" />
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Reason Code" SortExpression="CBREASONCODENAME" ItemStyle-HorizontalAlign="left"
                                                ItemStyle-CssClass="togglehidden">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>'
                                                        ID="lblCBReasonCode"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CBReasonCode" ItemStyle-HorizontalAlign="Left" HeaderText="CB Reason Code"
                                                SortExpression="CBReasonCode" ItemStyle-CssClass="toggle" Visible="false" />
                                            <asp:BoundField DataField="CBReasonDesc" ItemStyle-HorizontalAlign="Left" HeaderText=" CB Reason Desc"
                                                SortExpression="CBReasonDesc" ItemStyle-CssClass="toggle" Visible="false" />
                                            <asp:BoundField DataField="CBCount" HtmlEncode="False" HeaderText="Pre-Resolved Count"
                                                SortExpression="CBCount" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="intValue"
                                                DataFormatString="{0:N0}" />
                                            <asp:BoundField DataField="CBAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                                HeaderText="Pre-Resolved Amount" SortExpression="CBAmount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="decValue" />
                                            <asp:BoundField DataField="ChargebackRatio" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Count"
                                                SortExpression="ChargebackRatio" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                            <asp:BoundField DataField="% of Sales Amount" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Amount"
                                                SortExpression="% of Sales Amount" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                        </Columns>
                                    </asp:GridView>
                                    <div class="bucketfooter">
                                        <asp:LinkButton ID="LinkButton6" runat="server" OnClick="btnExpExcel_Click">
                                            <span style="height: 25px; vertical-align: middle;">
                                                <asp:Image ID="Image7" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                    Excel</span></asp:LinkButton>
                                    </div>
                                </fieldset>
                            </div>
                            <br />
                            <div class="graphsinglegrid">
                                <fieldset>
                                    <legend>Visa Pre-Resolved by Reason Code</legend>
                                    <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView2" runat="server"
                                        AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCChargebackDetail_Sorting"
                                        OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                        Font-Size="x-small" CellPadding="3" OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging"
                                        ShowFooter="true">
                                        <FooterStyle CssClass="footer" />
                                        <PagerStyle CssClass="pgr" />
                                        <AlternatingRowStyle CssClass="alt" />
                                        <RowStyle HorizontalAlign="right" />
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                        <Columns>
                                            <asp:BoundField DataField="CBReasonCode" ItemStyle-HorizontalAlign="Left" HtmlEncode="False"
                                            HeaderText="CB Reason Code" SortExpression="CBReasonCode" />
                                            <asp:TemplateField HeaderText="Reason Code" SortExpression="CBREASONCODENAME" ItemStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>'
                                                        ID="lblCBReasonCode"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CBCount" HtmlEncode="False" HeaderText="Pre-Resolved Count"
                                                DataFormatString="{0:N0}" SortExpression="CBCount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="intValue" />
                                            <asp:BoundField DataField="CBAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                                HeaderText="Pre-Resolved Amount" SortExpression="CBAmount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="decValue" />
                                            <asp:BoundField DataField="ChargebackRatio" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Count"
                                                SortExpression="ChargebackRatio" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                            <asp:BoundField DataField="% of Sales Amount" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Amount"
                                                SortExpression="% of Sales Amount" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                        </Columns>
                                    </asp:GridView>
                                </fieldset>
                            </div>
                            <br />
                            <div class="graphsinglegrid" hidden="true" >
                                <fieldset>
                                    <legend>MasterCard Pre-Resolved by Reason Code</legend>
                                    <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView3" runat="server"
                                        AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCChargebackDetail_Sorting"
                                        OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                        Font-Size="x-small" CellPadding="3" OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging"
                                        ShowFooter="true">
                                        <FooterStyle CssClass="footer" />
                                        <PagerStyle CssClass="pgr" />
                                        <AlternatingRowStyle CssClass="alt" />
                                        <RowStyle HorizontalAlign="right" />
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                        <Columns>
                                            <%-- <asp:BoundField DataField="CBReasonCode" ItemStyle-HorizontalAlign="Left" HtmlEncode="False"
                                            HeaderText="CB Reason Code" SortExpression="CBReasonCode" />--%>
                                            <asp:TemplateField HeaderText="Reason Code" SortExpression="CBREASONCODENAME" ItemStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>'
                                                        ID="lblCBReasonCode"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CBCount" HtmlEncode="False" HeaderText="Pre-Resolved Count"
                                                DataFormatString="{0:N0}" SortExpression="CBCount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="intValue" />
                                            <asp:BoundField DataField="CBAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                                HeaderText="Pre-Resolved Amount" SortExpression="CBAmount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="decValue" />
                                            <asp:BoundField DataField="ChargebackRatio" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Count"
                                                SortExpression="ChargebackRatio" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                            <asp:BoundField DataField="% of Sales Amount" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Amount"
                                                SortExpression="% of Sales Amount" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                        </Columns>
                                    </asp:GridView>
                                </fieldset>
                            </div>
                            <br />
                            <div class="graphsinglegrid " hidden="true">
                                <fieldset>
                                    <legend>Amex Pre-Resolved by Reason Code</legend>
                                    <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView4" runat="server"
                                        AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCChargebackDetail_Sorting"
                                        OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                        Font-Size="x-small" CellPadding="3" OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging"
                                        ShowFooter="true">
                                        <FooterStyle CssClass="footer" />
                                        <PagerStyle CssClass="pgr" />
                                        <AlternatingRowStyle CssClass="alt" />
                                        <RowStyle HorizontalAlign="right" />
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                        <Columns>
                                            <%-- <asp:BoundField DataField="CBReasonCode" ItemStyle-HorizontalAlign="left" HtmlEncode="False"
                                            HeaderText="CB Reason Code" SortExpression="CBReasonCode" />--%>
                                            <asp:TemplateField HeaderText="Reason Code" SortExpression="CBREASONCODENAME" ItemStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>'
                                                        ID="lblCBReasonCode"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CBCount" HtmlEncode="False" HeaderText="Pre-Resolved Count"
                                                DataFormatString="{0:N0}" SortExpression="CBCount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="intValue" />
                                            <asp:BoundField DataField="CBAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                                HeaderText="Pre-Resolved Amount" SortExpression="CBAmount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="decValue" />
                                            <asp:BoundField DataField="ChargebackRatio" DataFormatString="{0:#0.00%}" HeaderText="% of CB Count"
                                                SortExpression="ChargebackRatio" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                            <asp:BoundField DataField="% of Sales Amount" DataFormatString="{0:#0.00%}" HeaderText="% of CB Amount"
                                                SortExpression="% of Sales Amount" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                        </Columns>
                                    </asp:GridView>
                                </fieldset>
                            </div>
                            <br />
                            <div class="graphsinglegrid" style="display: none;">
                                <fieldset>
                                    <legend>Discover Pre-Resolved by Reason Code</legend>
                                    <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView5" runat="server"
                                        AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCChargebackDetail_Sorting"
                                        OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                        Font-Size="x-small" CellPadding="3" OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging"
                                        ShowFooter="true">
                                        <FooterStyle CssClass="footer" />
                                        <PagerStyle CssClass="pgr" />
                                        <AlternatingRowStyle CssClass="alt" />
                                        <RowStyle HorizontalAlign="right" />
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                        <Columns>
                                            <%-- <asp:BoundField DataField="CBReasonCode" ItemStyle-HorizontalAlign="left" HtmlEncode="False"
                                            HeaderText="CB Reason Code" SortExpression="CBReasonCode" />--%>
                                            <asp:TemplateField HeaderText="Reason Code" SortExpression="CBREASONCODENAME" ItemStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>'
                                                        ID="lblCBReasonCode"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CBCount" HtmlEncode="False" HeaderText="Pre-Resolved Count"
                                                DataFormatString="{0:N0}" SortExpression="CBCount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="intValue" />
                                            <asp:BoundField DataField="CBAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                                HeaderText="Pre-Resolved Amount" SortExpression="CBAmount" ItemStyle-HorizontalAlign="right"
                                                ControlStyle-CssClass="decValue" />
                                            <asp:BoundField DataField="ChargebackRatio" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Count"
                                                SortExpression="ChargebackRatio" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                            <asp:BoundField DataField="% of Sales Amount" DataFormatString="{0:#0.00%}" HeaderText="% of Pre-Resolved Amount"
                                                SortExpression="% of Sales Amount" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />
                                        </Columns>
                                    </asp:GridView>
                                </fieldset>
                            </div>
                            <br />
                        </asp:Panel>
                        <asp:Panel ID="Panel2" runat="server" Height="" Width="100%" Visible="false" Font-Bold="true"
                            Font-Size="Medium">
                            No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By Sales Amount" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel runat="server" ID="pnlTransAmount">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView6" runat="server"
                                    ShowFooter="true" AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCChargebackDetail_Sorting"
                                    OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="GridView6_RowDataBound" OnRowCreated="grd_RowCreated"
                                    OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <RowStyle HorizontalAlign="right" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="CBAmount" HeaderText="Amount" DataFormatString="{0:c}"
                                            SortExpression="CBAmount" ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="VisaCount" ItemStyle-HorizontalAlign="right" HeaderText="Visa"
                                            SortExpression="VisaCount" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="MCCount" ItemStyle-HorizontalAlign="right" HtmlEncode="False"
                                            HeaderText="MC" SortExpression="MCCount" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}" />
                                        <%--<asp:BoundField DataField="AmexCount" ItemStyle-HorizontalAlign="right" HeaderText="Amex"
                                            SortExpression="AmexCount" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}" />--%>
                                        <asp:BoundField DataField="DiscoverCount" ItemStyle-HorizontalAlign="right" HeaderText="Disc"
                                            SortExpression="DiscoverCount" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}" />
                                        <%-- <asp:BoundField DataField="BankCardCount" ItemStyle-HorizontalAlign="right" HeaderText="V/MC (B)"
                                            SortExpression="BankCardCount" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}" />--%>
                                        <asp:BoundField HeaderText="Total" ItemStyle-HorizontalAlign="right" DataField="TotalCount"
                                            ControlStyle-CssClass="intValue" DataFormatString="{0:N0}" />
                                        <asp:BoundField DataField="VisaAmount" ItemStyle-HorizontalAlign="right" DataFormatString="{0:c}"
                                            HeaderText="Visa" SortExpression="VisaAmount" ControlStyle-CssClass="decValue" />
                                        <asp:BoundField DataField="MCAmount" ItemStyle-HorizontalAlign="right" DataFormatString="{0:c}"
                                            HtmlEncode="False" HeaderText="MC" SortExpression="MCAmount" ControlStyle-CssClass="decValue" />
                                        <%-- <asp:BoundField DataField="AmexAmount" ItemStyle-HorizontalAlign="right" DataFormatString="{0:c}"
                                            HeaderText="Amex" SortExpression="AmexAmount" ControlStyle-CssClass="decValue" />--%>
                                        <asp:BoundField DataField="DiscoverAmount" ItemStyle-HorizontalAlign="right" HeaderText="Disc"
                                            DataFormatString="{0:c}" SortExpression="DiscoverAmount" ControlStyle-CssClass="decValue" />
                                        <%--<asp:BoundField DataField="BankCardAmount" ItemStyle-HorizontalAlign="right" HeaderText="V/MC (B)"
                                            DataFormatString="{0:c}" SortExpression="BankCardAmount" ControlStyle-CssClass="decValue" />--%>
                                        <asp:BoundField HeaderText="Total" ItemStyle-HorizontalAlign="right" DataField="TotalAmount"
                                            DataFormatString="{0:c}" ControlStyle-CssClass="decValue" />
                                       <%-- <asp:BoundField DataField="VisaPercent" ItemStyle-HorizontalAlign="right" HeaderText="Visa"
                                            SortExpression="VisaPercent" DataFormatString="{0:#0.00%}" ControlStyle-CssClass="perValue" />
                                        <asp:BoundField DataField="MCPercent" ItemStyle-HorizontalAlign="right" HeaderText="MC"
                                            SortExpression="MCPercent" DataFormatString="{0:#0.00%}" ControlStyle-CssClass="perValue" />--%>
                                        <%--<asp:BoundField DataField="AmexPercent" ItemStyle-HorizontalAlign="right" HeaderText="Amex"
                                            SortExpression="AmexPercent" DataFormatString="{0:#0.00%}" ControlStyle-CssClass="perValue" />--%>
                                        <%--<asp:BoundField DataField="DiscoverPercent" HeaderText="Disc" SortExpression="DiscoverPercent"
                                            DataFormatString="{0:#0.00%}" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />--%>
                                        <%--<asp:BoundField DataField="BankCardPercent" HeaderText="V/MC (B)" SortExpression="BankCardPercent"
                                            DataFormatString="{0:#0.00%}" ItemStyle-HorizontalAlign="right" ControlStyle-CssClass="perValue" />--%>
                                        <asp:BoundField HeaderText="Total" ItemStyle-HorizontalAlign="right" DataField="TotalPercent"
                                            DataFormatString="{0:#0.00%}" ControlStyle-CssClass="perValue" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton5" runat="server" OnClick="btnExcel_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image6" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>
                                </div>
                            </asp:Panel>
                        </div>
                        <asp:Panel ID="Panel1" runat="server" Height="" Width="100%" Visible="false" Font-Bold="true"
                            Font-Size="Medium">
                            No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>
    </div>

</asp:Content>
