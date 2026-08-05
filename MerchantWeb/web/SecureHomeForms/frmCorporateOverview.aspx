<%@ Page Language="C#" MasterPageFile="~/MasterPageSelect.master" AutoEventWireup="true" Inherits="frmCorporateOverview"
    Title="Corporate Account Summary" Codebehind="frmCorporateOverview.aspx.cs" %>

<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Corporate Overview Report
        </div>
        <asp:Panel ID="pnlDetail" runat="server" Width="100%" Height="100%">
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
                            <%-- <tr>
                                <th class="lblEdit">
                                    Report Date:</th>
                                <td>
                                    <asp:DropDownList ID="ddpRun" runat="server">
                                    </asp:DropDownList>
                                </td>
                            </tr>--%>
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
                <ig:ContentTabItem Text="Summary" EnableDynamicUpdatePanel="False"  ScrollBars="Hidden">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlTransGraphs" Width="100%" ScrollBars="horizontal">
                            <div class="graphsingle" style="visibility: hidden;">
                                <igchart:UltraChart ID="rptTransCount" runat="server" EmptyChartText="Data Not Available"
                                    Version="19.2" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="320px" Width="713px" ChartType="BarChart" Visible="false">
                                    <Data ZeroAligned="true">
                                        <EmptyStyle>
                                            <LineStyle DrawStyle="Dash"></LineStyle>
                                        </EmptyStyle>
                                    </Data>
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
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="2" LineThickness="1" Extent="90"
                                            TickmarkStyle="Smart">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:00.##&gt;" VerticalAlign="Center" Orientation="VerticalLeftFacing"
                                                HorizontalAlign="Far" Visible="False">
                                                <SeriesLabels HorizontalAlign="Far" Orientation="VerticalLeftFacing" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X LineEndCapStyle="Flat" Visible="True" TickmarkInterval="0" LineThickness="1" Extent="45">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                            <Labels HorizontalAlign="Far" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;" Orientation="Custom"
                                                OrientationAngle="45" VerticalAlign="center" Font="Verdana, 8.25pt">
                                            </Labels>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk"></PE>
                                    </Axis>
                                    <TitleLeft Text="MID" VerticalAlign="Near" HorizontalAlign="Center" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Visible="True">
                                    </TitleLeft>
                              
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" FormatString="&lt;DATA_VALUE:#,##,##0&gt;"></Tooltips>
                                    <Legend SpanPercentage="15" Visible="True" BorderThickness="0" Font="Verdana, 7pt">
                                        <Margins Bottom="0" Right="1" Left="0" Top="0" />
                                    </Legend>
                                    <TitleTop Text="Count" Font="Microsoft Sans Serif, 8.25pt, style=Bold" VerticalAlign="Center"
                                        HorizontalAlign="center">
                                    </TitleTop>
                                </igchart:UltraChart>
                                <igchart:UltraChart ID="rptTransAmount" runat="server" EmptyChartText="Data Not Available"
                                    Version="19.2" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="320px" Width="713px" ChartType="BarChart" Visible="false">
                                    <Data ZeroAligned="true">
                                        <EmptyStyle>
                                            <LineStyle DrawStyle="Dash"></LineStyle>
                                        </EmptyStyle>
                                    </Data>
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
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="2" LineThickness="1" Extent="90"
                                            TickmarkStyle="Smart">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y>
                                        <Y2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Y2>
                                        <X2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:00.##&gt;" VerticalAlign="Center" Orientation="VerticalLeftFacing"
                                                HorizontalAlign="Far" Visible="False">
                                                <SeriesLabels HorizontalAlign="Far" Orientation="VerticalLeftFacing" VerticalAlign="Center"
                                                    FormatString="">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </X2>
                                        <Z2 Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z2>
                                        <Z Visible="False" TickmarkInterval="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center" Orientation="Horizontal"
                                                HorizontalAlign="Near" Visible="False">
                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                        </Z>
                                        <X LineEndCapStyle="Flat" Visible="True" TickmarkInterval="0" LineThickness="1" Extent="45">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                            <Labels HorizontalAlign="Far" ItemFormatString="&lt;DATA_VALUE:#,##,##0.##&gt;" Orientation="Custom"
                                                OrientationAngle="45" VerticalAlign="center" Font="Verdana, 8.25pt">
                                            </Labels>
                                        </X>
                                        <PE ElementType="None" Fill="Cornsilk"></PE>
                                    </Axis>
                                    <TitleLeft Text="MID" VerticalAlign="Near" HorizontalAlign="Center" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                        Visible="True">
                                    </TitleLeft>
                             
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;"></Tooltips>
                                    <Legend SpanPercentage="15" Visible="True" BorderThickness="0" Font="Verdana, 8.25pt">
                                        <Margins Bottom="0" Right="2" Left="0" Top="0" />
                                    </Legend>
                                    <TitleTop Text="Amount" Font="Microsoft Sans Serif, 8.25pt, style=Bold" VerticalAlign="Center"
                                        HorizontalAlign="center">
                                    </TitleTop>
                                </igchart:UltraChart>
                                <br />
                            </div>
                            <asp:GridView Width="100%" HorizontalAlign="center" ID="Gridview1" runat="server"
                                AutoGenerateColumns="false" AllowSorting="true" OnSorting="Gridview1_Sorting"
                                OnRowCommand="Gridview1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                CellPadding="3" OnRowDataBound="Gridview1_RowDataBound" OnRowCreated="grd_RowCreated"
                                OnPageIndexChanging="Gridview1_PageIndexChanging">
                                <FooterStyle CssClass="footer" />
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                <Columns>
                                    <%--<asp:BoundField DataField="MerchantID" HtmlEncode="False" HeaderText="MID" />--%>
                                    <asp:TemplateField HeaderText="MID" SortExpression="MerchantID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDBA" CssClass="tooltipclean discrete fakeab" Text='<%# Bind("MerchantID") %>'
                                                runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="right" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="SalesCount" HeaderText="Count" SortExpression="SalesCount"
                                        ItemStyle-HorizontalAlign="right" DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="SalesVolume" HeaderText="Amount" ItemStyle-HorizontalAlign="right"
                                        SortExpression="SalesVolume" DataFormatString="{0:c}" />
                                    <asp:BoundField DataField="ReturnCount" HeaderText="Count" SortExpression="ReturnCount"
                                        ItemStyle-HorizontalAlign="right" DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="ReturnVolume" HeaderText="Amount" ItemStyle-HorizontalAlign="right"
                                        SortExpression="ReturnVolume" DataFormatString="{0:c}" />
                                    <asp:BoundField DataField="%ReturnCount" HeaderText="% Sales Count" SortExpression="%ReturnCount"
                                        ItemStyle-HorizontalAlign="right" DataFormatString="{0:#0.00%}" />
                                    <asp:BoundField DataField="%ReturnVol" HeaderText="% Sales Amount" ItemStyle-HorizontalAlign="right"
                                        SortExpression="%ReturnVol" DataFormatString="{0:#0.00%}" />
                                    <asp:BoundField DataField="CBCount" HeaderText="Count" SortExpression="CBCount" ItemStyle-HorizontalAlign="right"
                                        DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="CBVolume" HeaderText="Amount" ItemStyle-HorizontalAlign="right"
                                        SortExpression="CBVolume" DataFormatString="{0:c}" />
                                    <asp:BoundField DataField="%CBCount" HeaderText="% Sales Count" SortExpression="%CBCount"
                                        ItemStyle-HorizontalAlign="right" DataFormatString="{0:#0.00%}" />
                                    <asp:BoundField DataField="%CBVol" HeaderText="% Sales Amount" ItemStyle-HorizontalAlign="right"
                                        SortExpression="%CBVol" DataFormatString="{0:#0.00%}" />
                                    <asp:BoundField DataField="NetVolume" HtmlEncode="False" HeaderText="Net Volume"
                                        SortExpression="NetVolume" DataFormatString="{0:c}" />
                                </Columns>
                            </asp:GridView>
                            <div class="bucketfooter">
                                <asp:LinkButton ID="btnExpExcelAccountsDay" runat="server" OnClick="btnExpExcelAccountsDay_Click">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                            </div>
                        </asp:Panel>
                        <asp:Label ID="pnlNoRecords1" runat="server" Visible="false" Font-Bold="true" Font-Size="Medium">
                                &nbsp; No Records Found...
                        </asp:Label>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="Sales" EnableDynamicUpdatePanel="False" ScrollBars="Hidden">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlSalesGraph" Width="100%" Visible="false">
                            <div class="graphsingle" style="visibility: hidden;">
                                <igchart:UltraChart ID="rptSales" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="713px" Visible="false">
                                    <LineChart EndStyle="ArrowAnchor">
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
                                        <X Visible="True" LineThickness="1" TickmarkStyle="Smart" TickmarkPercentage="0"
                                            Extent="40">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" Font="Verdana, 7pt" Orientation="verticalleftfacing">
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
                                
                                    <Legend Visible="True" BorderThickness="0" Font="Verdana, 7pt" SpanPercentage="20"></Legend>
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
                            </div>
                        </asp:Panel>
                        <br />
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlSales" runat="server" Width="100%" ScrollBars="horizontal">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView2" runat="server"
                                    AutoGenerateColumns="false" CssClass="mGrid" ShowFooter="true" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="Gridview2_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <%--<asp:BoundField DataField="MerchantID" HeaderText="MID" />--%>
                                        <asp:TemplateField HeaderText="MID" SortExpression="MerchantID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDBA" CssClass="tooltipclean discrete fakeab" Text='<%# Bind("MerchantID") %>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="right" />
                                        </asp:TemplateField>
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
                                        <asp:BoundField HeaderText="Total" ItemStyle-CssClass="Total" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <%--<asp:BoundField HeaderText="Total Growth Rate" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:0.00%}" ItemStyle-CssClass="TotalRate" />
                                        <asp:BoundField HeaderText="Avg Growth Rate" ItemStyle-HorizontalAlign="right" DataFormatString="{0:0.00%}"
                                            ItemStyle-CssClass="AvgRate" />--%>
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <asp:LinkButton ID="LinkButton6" runat="server" OnClick="btnExpExcel_Click">
                                        <span style="height: 25px; vertical-align: middle;">
                                            <asp:Image ID="Image7" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                Excel</span></asp:LinkButton>
                                </div>
                            </asp:Panel>
                            <asp:Label ID="pnlNoSales" runat="server" Font-Bold="true" Font-Size="Medium" Visible="false">
                                &nbsp;No Records Found...
                            </asp:Label>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="Returns" EnableDynamicUpdatePanel="False" ScrollBars="Hidden">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlReturnGraph" Width="100%" Visible="false">
                            <div class="graphsingle" style="visibility: hidden;">
                                <igchart:UltraChart ID="rptReturns" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="713px" Visible="false">
                                    <LineChart EndStyle="ArrowAnchor">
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
                                        <X Visible="True" LineThickness="1" Extent="40" TickmarkStyle="Smart" TickmarkPercentage="0">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Far" Orientation="VerticalLeftFacing"
                                                HorizontalAlign="Far" Font="Verdana, 7pt">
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
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0&gt;" />
                                    <TitleBottom Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Month" VerticalAlign="Near"
                                        HorizontalAlign="Center" Margins-Right="350">
                                    </TitleBottom>
                                    <TitleLeft Text="Amount" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                            </div>
                            <br />
                        </asp:Panel>
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlReturns" runat="server" Width="100%" ScrollBars="horizontal">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView3" runat="server"
                                    AutoGenerateColumns="false" CssClass="mGrid" ShowFooter="true" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="Gridview2_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <%--<asp:BoundField DataField="MerchantID" HeaderText="MID" />--%>
                                        <asp:TemplateField HeaderText="MID" SortExpression="MerchantID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDBA" CssClass="tooltipclean discrete fakeab" Text='<%# Bind("MerchantID") %>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="right" />
                                        </asp:TemplateField>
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
                                        <asp:BoundField HeaderText="Total" ItemStyle-CssClass="Total" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <%--<asp:BoundField HeaderText="Total Growth Rate" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:0.00%}" ItemStyle-CssClass="TotalRate" />
                                        <asp:BoundField HeaderText="Avg Growth Rate" ItemStyle-HorizontalAlign="right" DataFormatString="{0:0.00%}"
                                            ItemStyle-CssClass="AvgRate" />--%>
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
                            <asp:Label ID="pnlNoReturns" runat="server" Visible="False" Font-Bold="true" Font-Size="Medium">
                                &nbsp; No Records Found...
                            </asp:Label>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="Chargebacks" EnableDynamicUpdatePanel="False" ScrollBars="Hidden">
                    <Template>
                        <br />
                        <asp:Panel runat="server" ID="pnlChargebacks" Width="100%" Visible="false">
                            <div class="graphsingle" style="visibility: hidden;">
                                <igchart:UltraChart ID="rptChargebacks" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="713px" Visible="false">
                                    <LineChart EndStyle="ArrowAnchor">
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
                                        <X Visible="True" LineThickness="1" TickmarkStyle="Smart" TickmarkPercentage="0"
                                            Extent="40">
                                            <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Far" Orientation="VerticalLeftFacing"
                                                HorizontalAlign="Far" Font="Verdana, 7pt">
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
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0&gt;" />
                                    <TitleBottom Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Month" VerticalAlign="Near"
                                        HorizontalAlign="Center" Margins-Right="350">
                                    </TitleBottom>
                                    <TitleLeft Text="Amount" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                            </div>
                            <br />
                        </asp:Panel>
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlCB" runat="server" Width="100%" ScrollBars="horizontal">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView4" runat="server"
                                    AutoGenerateColumns="false" CssClass="mGrid" ShowFooter="true" Font-Names="Verdana"
                                    Font-Size="x-small" CellPadding="3" OnRowDataBound="Gridview2_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <%--<asp:BoundField DataField="MerchantID" HeaderText="MID" />--%>
                                        <asp:TemplateField HeaderText="MID" SortExpression="MerchantID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDBA" CssClass="tooltipclean discrete fakeab" Text='<%# Bind("MerchantID") %>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="right" />
                                        </asp:TemplateField>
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
                                        <asp:BoundField HeaderText="Total" ItemStyle-CssClass="Total" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:c}" />
                                        <%-- <asp:BoundField HeaderText="Total Growth Rate" ItemStyle-HorizontalAlign="right"
                                            DataFormatString="{0:0.00%}" ItemStyle-CssClass="TotalRate" />
                                        <asp:BoundField HeaderText="Avg Growth Rate" ItemStyle-HorizontalAlign="right" DataFormatString="{0:0.00%}"
                                            ItemStyle-CssClass="AvgRate" />--%>
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnExcel2_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </asp:Panel>
                            <asp:Label ID="pnlNoCB" runat="server" Visible="False" Font-Bold="true" Font-Size="Medium">
                                &nbsp; No Records Found...
                            </asp:Label>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <ContentPane>
                <RoundedBackground Enabled="True" />
            </ContentPane>
        </ig:WebTab>
    </div>
</asp:Content>
