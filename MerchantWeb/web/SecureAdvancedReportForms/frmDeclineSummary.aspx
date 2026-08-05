<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="True" Inherits="frmDeclineSummary" Title="Decline Summary" Codebehind="frmDeclineSummary.aspx.cs" %>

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
            Decline Summary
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
                                    <asp:DropDownList ID="ddpRun" runat="server">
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
                        </fieldset> --%>
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <br />
        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="100%">
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="By Card Type" EnableDynamicUpdatePanel="False">
                    <Template>
                        <asp:Panel runat="server" ID="pnlGraphs" Width="100%">
                            <br />
                            <div class="graphcolright">
                                <igchart:UltraChart ID="rptTransCount" runat="server" EmptyChartText="Data Not Available"
                                    Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="200px" Width="340px">
                                    <Data>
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
                                    <%--<ColumnChart>
                                                <ChartText>
                                                    <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="0" ItemFormatString="&lt;DATA_VALUE:#,##,##0.00&gt;"
                                                        Row="-2" Visible="True" VerticalAlign="Far" HorizontalAlign="Center">
                                                    </igchartprop:ChartTextAppearance>
                                                    <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="1" ItemFormatString="&lt;DATA_VALUE:#,##,##0.00&gt;"
                                                        Row="-2" Visible="True" VerticalAlign="Far" PositionFromRadius="0">
                                                    </igchartprop:ChartTextAppearance>
                                                </ChartText>
                                            </ColumnChart>--%>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="100" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Far" Font="veranda, 7pt">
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
                                            <Labels HorizontalAlign="Near" ItemFormatString="" Font="veranda, 7pt" Orientation="Horizontal"
                                                VerticalAlign="Center">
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
                                    <TitleLeft Text="Decline Amount" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Visible="true" HorizontalAlign="center" VerticalAlign="center">
                                    </TitleLeft>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$##,#0.00&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="20" Visible="true" Location="right" BorderThickness="0" Font="veranda, 7pt">
                                        <Margins Bottom="0" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <AreaChart LineDrawStyle="Solid">
                                    </AreaChart>
                                </igchart:UltraChart>
                            </div>
                            <div class="graphcolleft">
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
                                                HorizontalAlign="Near" Font="veranda, 7pt">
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
                                                VerticalAlign="Center" Font="veranda, 7pt">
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
                                    <Legend SpanPercentage="20" Visible="True" Location="Right" BorderThickness="0" Font="veranda, 7pt">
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
                        </asp:Panel>
                        <br />
                        <asp:Panel ID="pnlDeclineDay" runat="server" Visible="False" Width="100%">
                            <div class="graphsinglegrid">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="grdCCDeclineDetail" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCDeclineDetail_Sorting"
                                    OnRowCommand="grdCCDeclineDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="grdCCDeclineDetail_RowDataBound"
                                    OnPageIndexChanging="grdCCDeclineDetail_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <RowStyle HorizontalAlign="right" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="CardType" ItemStyle-HorizontalAlign="left" HtmlEncode="False"
                                            HeaderText="Payment Type" SortExpression="CardType" />
                                        <asp:BoundField DataField="DecCount" HtmlEncode="False" HeaderText="Decline Count"
                                            SortExpression="DecCount" />
                                        <asp:BoundField DataField="DecAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="Decline Amount" SortExpression="DecAmount" />
                                        <asp:BoundField DataField="TransCount" HeaderText="Sales Count" SortExpression="TransCount" />
                                        <asp:BoundField DataField="TransVolume" DataFormatString="{0:c}" HeaderText="Sales Amount"
                                            SortExpression="TransVolume" />
                                        <asp:BoundField DataField="DeclineRatio" DataFormatString="{0:#0.00%}" HeaderText="Decline Ratio"
                                            SortExpression="DeclineRatio" />
                                        <asp:BoundField DataField="% of Sales Amount" DataFormatString="{0:#0.00%}" HeaderText="% of Sales Amount"
                                            SortExpression="% of Sales Amount" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="btnExpExcelDeclinesDay" runat="server" OnClick="btnExpExcelDeclinesDay_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlNoRecords" runat="server" Visible="false" Font-Bold="true" Font-Size="Medium">
                            &nbsp; No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By AVS" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlAVS" ScrollBars="horizontal" Width="100%">
                            <div class="graphsinglegrid">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView1" runat="server"
                                    AutoGenerateColumns="false" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="grdCCDeclineDetail_RowDataBound" OnRowCreated="grd_RowCreated">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <RowStyle HorizontalAlign="right" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <%-- <asp:BoundField DataField="" HtmlEncode="False" HeaderText="Avs Code"
                                        SortExpression="AvsResultID" />--%>
                                        <asp:TemplateField HeaderText="Avs Code" SortExpression="AvsResult" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("AvsResultID") %>'
                                                    ID="lblAvsResultID"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="VisaCount" HeaderText="Visa" SortExpression="VisaCount" />
                                        <asp:BoundField DataField="MCCount" HtmlEncode="False" HeaderText="MC" SortExpression="MCCount" />
                                        <asp:BoundField DataField="AmexCount" HeaderText="Amex" SortExpression="AmexCount" />
                                        <asp:BoundField DataField="DiscoverCount" HeaderText="Disc" SortExpression="DiscoverCount" />
                                        <asp:BoundField DataField="BankCardCount" HeaderText="V/MC (B)" SortExpression="BankCardCount" />
                                        <asp:BoundField HeaderText="Total" DataField="TotalCount" />
                                        <asp:BoundField DataField="VisaAmount" DataFormatString="{0:c}" HeaderText="Visa"
                                            SortExpression="VisaAmount" />
                                        <asp:BoundField DataField="MCAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="MC" SortExpression="MCAmount" />
                                        <asp:BoundField DataField="AmexAmount" DataFormatString="{0:c}" HeaderText="Amex"
                                            SortExpression="AmexAmount" />
                                        <asp:BoundField DataField="DiscoverAmount" HeaderText="Disc" DataFormatString="{0:c}"
                                            SortExpression="DiscoverAmount" />
                                        <asp:BoundField DataField="BankCardAmount" HeaderText="V/MC (B)" DataFormatString="{0:c}"
                                            SortExpression="BankCardAmount" />
                                        <asp:BoundField HeaderText="Total" DataField="TotalAmount" DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="VisaPercent" HeaderText="Visa" SortExpression="VisaPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="MCPercent" HeaderText="MC" SortExpression="MCPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="AmexPercent" HeaderText="Amex" SortExpression="AmexPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="DiscoverPercent" HeaderText="Disc" SortExpression="DiscoverPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="BankCardPercent" HeaderText="V/MC (B)" SortExpression="BankCardPercent"
                                            DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField HeaderText="Total" DataFormatString="{0:#0.00%}" DataField="TotalPercent" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton6" runat="server" OnClick="btnExpExcel_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image7" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel runat="server" ID="Panel1" Font-Bold="true" Font-Size="Medium">
                            &nbsp; No Records Found...
                        </asp:Panel>
                        <br />
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="By Sales Amount" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlTrans" ScrollBars="horizontal" Width="100%">
                            <div class="graphsinglegrid">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView6" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="grdCCDeclineDetail_Sorting"
                                    OnRowCommand="grdCCDeclineDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="grdCCDeclineDetail_RowDataBound"
                                    OnRowCreated="grd_RowCreated" OnPageIndexChanging="grdCCDeclineDetail_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <RowStyle HorizontalAlign="right" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:BoundField DataField="DecAmount" HeaderText="Amount" DataFormatString="{0:c}"
                                            SortExpression="DecAmount" ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="VisaCount" HeaderText="Visa" SortExpression="VisaCount"
                                            ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="MCCount" HtmlEncode="False" HeaderText="MC" SortExpression="MCCount"
                                            ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="AmexCount" HeaderText="Amex" SortExpression="AmexCount"
                                            ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="DiscoverCount" HeaderText="Disc" SortExpression="DiscoverCount"
                                            ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="BankCardCount" HeaderText="V/MC (B)" SortExpression="BankCardCount"
                                            ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField HeaderText="Total" ItemStyle-HorizontalAlign="right" DataField="TotalCount" />
                                        <asp:BoundField DataField="VisaAmount" DataFormatString="{0:c}" HeaderText="Visa"
                                            ItemStyle-HorizontalAlign="right" SortExpression="VisaAmount" />
                                        <asp:BoundField DataField="MCAmount" DataFormatString="{0:c}" HtmlEncode="False"
                                            ItemStyle-HorizontalAlign="right" HeaderText="MC" SortExpression="MCAmount" />
                                        <asp:BoundField DataField="AmexAmount" DataFormatString="{0:c}" HeaderText="Amex"
                                            ItemStyle-HorizontalAlign="right" SortExpression="AmexAmount" />
                                        <asp:BoundField DataField="DiscoverAmount" HeaderText="Disc" DataFormatString="{0:c}"
                                            ItemStyle-HorizontalAlign="right" SortExpression="DiscoverAmount" />
                                        <asp:BoundField DataField="BankCardAmount" HeaderText="V/MC (B)" DataFormatString="{0:c}"
                                            ItemStyle-HorizontalAlign="right" SortExpression="BankCardAmount" />
                                        <asp:BoundField HeaderText="Total" DataField="TotalAmount" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <asp:BoundField DataField="VisaPercent" HeaderText="Visa" SortExpression="VisaPercent"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="MCPercent" HeaderText="MC" SortExpression="MCPercent"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="AmexPercent" HeaderText="Amex" SortExpression="AmexPercent"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="DiscoverPercent" HeaderText="Disc" SortExpression="DiscoverPercent"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField DataField="BankCardPercent" HeaderText="V/MC (B)" SortExpression="BankCardPercent"
                                            ItemStyle-HorizontalAlign="right" DataFormatString="{0:#0.00%}" />
                                        <asp:BoundField HeaderText="Total" ItemStyle-HorizontalAlign="right" DataField="TotalPercent"
                                            DataFormatString="{0:#0.00%}" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton5" runat="server" OnClick="btnExcel_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image6" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel runat="server" ID="Panel2" Font-Bold="true" Font-Size="Medium">
                            &nbsp; No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>
    </div>
</asp:Content>
