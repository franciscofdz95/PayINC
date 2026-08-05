<%@ Page Language="C#" MasterPageFile="~/MasterPageSelect.master" AutoEventWireup="true" Inherits="frmCorporateAccountSummary" Title="Account Summary" Codebehind="frmCorporateAccountSummary.aspx.cs" %>

<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Corporate Account Summary Report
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
                                    <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="To Date" Width="130px" Nullable="False">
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
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="By Trans Type" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlTransGraphs" Width="100%">
                            <div class="graphsingle">
                                <igchart:UltraChart ID="rptTransAmount" runat="server" EmptyChartText="Data Not Available"
                                    Version="19.2" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="320px" Width="703px">
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin" Scaling="Random">
                                        <Skin ApplyRowWise="False">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                                    FillStopColor="53, 200, 255" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                                    FillStopColor="255, 255, 81" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                                    FillStopColor="254, 117, 16" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="20" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Far" Font="verdana, 7pt">
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.#0&gt;" VerticalAlign="Center"
                                                Orientation="Horizontal" HorizontalAlign="Near">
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
                                        <X LineEndCapStyle="Flat" Visible="True" TickmarkInterval="0" LineThickness="1" Extent="80">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                            <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="VerticalLeftFacing"
                                                VerticalAlign="Center" Font="verdana, 7pt">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="VerticalrightFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                        </X>
                                    </Axis>
                                    <TitleLeft Text="Amount" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                     <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="13" Visible="True" Location="Right" BorderThickness="0" Font="verdana, 7pt">
                                        <Margins Bottom="0" Right="1" Left="0" Top="0" />
                                    </Legend>
                                    <TitleTop Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Trans Type" VerticalAlign="Near"
                                        HorizontalAlign="far" Margins-Right="350">
                                    </TitleTop>
                                </igchart:UltraChart>
                                <div class="graphcolright">
                                    <igchart:UltraChart ID="rptCount" runat="server" EmptyChartText="Data Not Available"
                                        Version="19.2" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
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
                                                <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                    HorizontalAlign="Near" Font="verdana, 7pt">
                                                    <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                        FormatString="&lt;DATA_VALUE:#,##,##0&gt;">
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
                                                    VerticalAlign="Center" Font="verdana, 7pt">
                                                    <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                        FormatString="">
                                                    </SeriesLabels>
                                                </Labels>
                                            </X>
                                            <PE ElementType="None" Fill="Cornsilk" />
                                        </Axis>
                                        <TitleBottom Text="Count By Trans Type" Extent="33" VerticalAlign="near" Font="Microsoft Sans Serif, 8.25pt, style=Bold">
                                            <Margins Bottom="0" Left="0" Right="130" Top="0" />
                                        </TitleBottom>
                                        <TitleTop Text="Prev Month" Extent="33" VerticalAlign="near" HorizontalAlign="Center"
                                            Font="Microsoft Sans Serif, 8.25pt, style=Bold" Margins-Right="50">
                                        </TitleTop>
                                   
                                        <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                            Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,##,##0&gt;">
                                        </Tooltips>
                                        <Legend SpanPercentage="30" Visible="True" Location="Right" BorderThickness="0" Font="verdana, 7pt">
                                            <Margins Bottom="0" Right="5" Left="0" Top="1" />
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
                                            <OwnersLabelStyle Font="verdana, 7pt" />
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
                                        Version="19.2" Border-Color="Black" Border-Thickness="1" Height="200px" Width="340px"
                                        ChartType="PieChart">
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
                                                <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                    HorizontalAlign="Near" Font="verdana, 7pt">
                                                    <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                        FormatString="&lt;DATA_VALUE:#,##,##0&gt;">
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
                                                    VerticalAlign="Center" Font="verdana, 7pt">
                                                    <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center"
                                                        FormatString="">
                                                    </SeriesLabels>
                                                </Labels>
                                            </X>
                                            <PE ElementType="None" Fill="Cornsilk" />
                                        </Axis>
                                        <TitleBottom Text="Count By Trans Type" Extent="33" VerticalAlign="near" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                            Margins-Right="130">
                                        </TitleBottom>
                                        <TitleTop Text="MTD" Extent="33" VerticalAlign="near" HorizontalAlign="Center" Font="Microsoft Sans Serif, 8.25pt, style=Bold">
                                            <Margins Bottom="0" Left="0" Right="50" Top="1" />
                                        </TitleTop>
                               
                                        <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                            Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,##,##0&gt;">
                                        </Tooltips>
                                        <Legend SpanPercentage="30" Visible="True" Location="Right" BorderThickness="0" Font="verdana, 7pt">
                                            <Margins Bottom="0" Right="5" Left="0" Top="1" />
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
                                            <OwnersLabelStyle Font="verdana, 7pt" />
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
                            </div>
                        </asp:Panel>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlTransAccount" runat="server" Width="100%">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="Gridview1" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="Gridview1_Sorting"
                                    OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="Gridview1_RowDataBound"
                                    OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="TransType" HtmlEncode="False" HeaderText="Trans Type"
                                            SortExpression="TransType" />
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
                                        <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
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
                                            DataFormatString="{0:c}" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="btnExpExcelAccountsDay" runat="server" OnClick="btnExpExcelAccountsDay_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                </div>
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="Gridview4" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="Gridview1_Sorting"
                                    OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="Gridview1_RowDataBound"
                                    OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="TransType" HtmlEncode="False" HeaderText="Trans Type"
                                            SortExpression="TransType" />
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
                                        <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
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
                                            DataFormatString="{0:N0}" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnExpExcelAccountsDay_Click">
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
                <ig:ContentTabItem Text="By Card Type" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        Contains sales, returns, and voids
                        <br />
                        <asp:Panel runat="server" ID="pnlCardGraphs" Width="100%">
                            <div class="graphsingle">
                                <igchart:UltraChart ID="rptCardCount" runat="server" EmptyChartText="Data Not Available"
                                    Version="19.2" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="320px" Width="703px">
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin" Scaling="Random">
                                        <Skin ApplyRowWise="False">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                                    FillStopColor="53, 200, 255" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                                    FillStopColor="255, 255, 81" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                                    FillStopColor="254, 117, 16" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="20" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Far" Font="verdana, 7pt">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:###,#0&gt;" VerticalAlign="Center" Orientation="Horizontal"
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
                                            <Labels HorizontalAlign="Near" Font="Verdana, 7pt" ItemFormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk" />
                                    </Axis>
                             
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="13" Visible="True" Location="Right" BorderThickness="0" Font="Verdana, 7pt">
                                        <Margins Bottom="0" Right="1" Left="0" Top="0" />
                                    </Legend>
                                    <TitleTop Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Card Type" VerticalAlign="Near"
                                        HorizontalAlign="Center">
                                    </TitleTop>
                                    <TitleLeft Text="Amount" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                                <div class="graphcolright">
                                    <igchart:UltraChart ID="rptCardAmount" runat="server" EmptyChartText="Data Not Available"
                                        Version="19.2" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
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
                                                <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                    HorizontalAlign="Near" Font="verdana, 7pt">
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
                                                    VerticalAlign="Center" Font="Verdana, 7pt">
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
                                            Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0&gt;">
                                        </Tooltips>
                                        <Legend SpanPercentage="33" Visible="True" Location="Right" BorderThickness="0" Font="Verdana, 7pt">
                                            <Margins Bottom="0" Right="5" Left="0" Top="1" />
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
                                            <OwnersLabelStyle Font="verdana, 7pt" />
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
                                    <igchart:UltraChart ID="rptMTDAmount" runat="server" EmptyChartText="Data Not Available"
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
                                                <Labels ItemFormatString="&lt;DATA_VALUE:#,##,###&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                    HorizontalAlign="Near" Font="Verdana, 7pt">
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
                                                    VerticalAlign="Center" Font="Verdana, 7pt">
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
                                        <TitleTop Text="Prev Month" Extent="33" VerticalAlign="near" HorizontalAlign="Center"
                                            Font="Microsoft Sans Serif, 8.25pt, style=Bold" Margins-Right="50">
                                            <Margins Bottom="0" Left="0" Right="50" Top="0" />
                                        </TitleTop>
                            
                                        <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                            Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0&gt;">
                                        </Tooltips>
                                        <Legend SpanPercentage="33" Visible="True" Location="Right" BorderThickness="0" Font="Verdana, 7pt">
                                            <Margins Bottom="0" Right="5" Left="0" Top="1" />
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
                                            <OwnersLabelStyle Font="verdana , 7pt" />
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
                            </div>
                        </asp:Panel>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlCardAccount" runat="server" Width="700px">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView2" runat="server"
                                    AutoGenerateColumns="false" CssClass="mGrid" ShowFooter="true"
                                    Font-Names="Verdana" Font-Size="x-small" CellPadding="3" OnRowDataBound="Gridview2_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="CardType" HeaderText="Card Type" SortExpression="CardType" />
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
                                        <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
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
                                            DataFormatString="{0:c}" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton6" runat="server" OnClick="btnExpExcel_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image7" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>
                                </div>
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="Gridview5" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="Gridview1_Sorting"
                                    OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="Gridview1_RowDataBound"
                                    OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="CardType" HtmlEncode="False" HeaderText="Card Type"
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
                                        <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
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
                                            DataFormatString="{0:N0}" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton2" runat="server" OnClick="btnExpExcelAccountsDay_Click">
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
                           
                                    <Legend Visible="True" BorderThickness="0" Font="Verdana, 7pt"></Legend>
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
                                
                                    <Legend Visible="True" BorderThickness="0" Font="Verdana, 7pt"></Legend>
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
                        </asp:Panel>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlDayAccount" runat="server" Width="100%">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView3" runat="server"
                                    AutoGenerateColumns="False" AllowSorting="True" OnSorting="Gridview1_Sorting"
                                    ShowFooter="true" OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                    Font-Size="X-Small" CellPadding="3" OnRowDataBound="Gridview3_RowDataBound"
                                    OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="Day" HeaderText="Day" SortExpression="Day" />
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
                                        <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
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
                                            DataFormatString="{0:c}" />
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
                                 <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView6" runat="server"
                                    AutoGenerateColumns="False" AllowSorting="True" OnSorting="Gridview1_Sorting"
                                    ShowFooter="true" OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                    Font-Size="X-Small" CellPadding="3" OnRowDataBound="Gridview3_RowDataBound"
                                    OnPageIndexChanging="Gridview1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="Day" HeaderText="Day" SortExpression="Day" />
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
                                        <asp:BoundField DataField="Col7" SortExpression="Col7" ItemStyle-HorizontalAlign="right"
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
                                            DataFormatString="{0:N0}" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="LinkButton3" runat="server" OnClick="btnExcel_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image4" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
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
