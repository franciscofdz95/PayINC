<%@ Page Language="C#" MasterPageFile="~/MasterPageSelect.master" AutoEventWireup="true" Inherits="frmCorporateThresholdSummary"
    Title="Corporate Threshold Summary" Codebehind="frmCorporateThresholdSummary.aspx.cs" %>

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
            Monthly Threshold Summary
        </div>
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
                <tr>
                    <td valign="top">
                        <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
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
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <br />
        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="100%">
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="Thresholds by MID" EnableDynamicUpdatePanel="False">
                    <Template>
                        <asp:Panel runat="server" ID="pnlGraphs" Width="100%">
                            <br />
                            <div class="graphsingle">
                                <igchart:UltraChart ID="UltraChart1" runat="server" EmptyChartText="Data Not Available."
                                    Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                                    Height="260px" Width="703px">
                                    <Data>
                                        <EmptyStyle>
                                            <LineStyle DrawStyle="Dash"></LineStyle>
                                        </EmptyStyle>
                                    </Data>
                                    <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
                                        <Skin ApplyRowWise="False">
                                            <PEs>
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                                    FillStopColor="148, 244, 17" StrokeWidth="0">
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
                                                <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                                    FillStopColor="255, 108, 66" StrokeWidth="0">
                                                </igchartprop:PaintElement>
                                            </PEs>
                                        </Skin>
                                    </ColorModel>
                                    <Axis>
                                        <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="50" LineThickness="1"
                                            Extent="45" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.##&gt;" VerticalAlign="Center"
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
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.##&gt;" VerticalAlign="Center"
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
                                        <X LineEndCapStyle="Flat" Visible="True" TickmarkInterval="0" LineThickness="1" Extent="63">
                                            <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                                Thickness="1"></MajorGridLines>
                                            <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                                Thickness="1"></MinorGridLines>
                                            <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Custom" OrientationAngle="45"
                                                VerticalAlign="Center">
                                                <SeriesLabels HorizontalAlign="Center" Font="Verdana, 7pt" Orientation="Custom" OrientationAngle="45"
                                                    VerticalAlign="Center">
                                                </SeriesLabels>
                                            </Labels>
                                        </X>
                                    </Axis>
                                    <TitleBottom Text="MID" Font="Times New Roman, 8.25pt, style=Bold">
                                        <Margins Bottom="1" Left="0" Right="200" Top="17" />
                                    </TitleBottom>
                                    <TitleLeft Text="Amount" Font="Times New Roman, 8.25pt, style=Bold" HorizontalAlign="Center"
                                        Visible="True">
                                    </TitleLeft>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$##,#0.00&gt;">
                                    </Tooltips>
                                    <Legend SpanPercentage="22" Visible="True" BorderThickness="0">
                                        <Margins Bottom="30" Right="1" Left="10" Top="0" />
                                    </Legend>
                                </igchart:UltraChart>
                            </div>
                        </asp:Panel>
                        <div class="graphsinglegrid">
                            <asp:Panel ID="pnlMonthlyThresholdDay" runat="server" Visible="False" Width="100%">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView1" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="GridView1_Sorting"
                                    OnRowCommand="GridView1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="GridView1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="MID" SortExpression="MerchantID" ItemStyle-CssClass="togglehidden"
                                            ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label runat="server" CssClass="tooltipclean discrete fakeab" Text='<%# Bind("MerchantID") %>'
                                                    ID="lblMID"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField SortExpression="MID" Visible="false" DataField="MerchantID" HeaderText="MID"
                                            ItemStyle-CssClass="toggle" />
                                        <asp:BoundField DataField="MTD Sales" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="Current MTD Sales" SortExpression="MTD Sales" ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="Max Monthly" DataFormatString="{0:c}" HtmlEncode="False"
                                            HeaderText="Approved Amount" SortExpression="Max Monthly" ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="% of Monthly Max" DataFormatString="{0:p}" HtmlEncode="False"
                                            HeaderText="% of Approved Amount" SortExpression="% of Monthly Max" ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="Remaining" DataFormatString="{0:c}" HeaderText="Remaining"
                                            SortExpression="Remaining" ItemStyle-HorizontalAlign="right" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="btnExcel" runat="server" OnClick="btnExcel_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlNoRecords" runat="server" Font-Bold="true" Font-Size="Medium">
                                No Records Found...
                            </asp:Panel>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="Chargeback Ratios by Card Type" EnableDynamicUpdatePanel="False">
                    <Template>
                        <div class="graphsingle">
                            <igchart:UltraChart ID="UltraChart2" runat="server" EmptyChartText="Data Not Available."
                                Version="19.2" BackgroundImageFileName="" Height="265px" Width="703px" SplineAreaChart-LineDrawStyle="Solid">
                                <Data>
                                    <EmptyStyle>
                                        <LineStyle DrawStyle="Dash"></LineStyle>
                                    </EmptyStyle>
                                </Data>
                                <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
                                    <Skin ApplyRowWise="False">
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
                                    <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="20" LineThickness="1"
                                        Extent="45" TickmarkStyle="Smart">
                                        <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.##&gt;" VerticalAlign="Center"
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
                                        <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.##&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Near">
                                            <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                    </Y2>
                                    <X LineEndCapStyle="Flat" Visible="True" TickmarkInterval="0" LineThickness="1" Extent="65">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Custom" OrientationAngle="45"
                                            VerticalAlign="Center">
                                            <SeriesLabels HorizontalAlign="Center" Font="Verdana, 7pt" Orientation="Custom" OrientationAngle="45"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </X>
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
                                    <PE ElementType="None" Fill="Cornsilk" />
                                </Axis>
                                <TitleBottom Text="MID" Font="Times New Roman, 8.25pt, style=Bold">
                                    <Margins Bottom="1" Left="0" Right="200" Top="10" />
                                </TitleBottom>
                                <TitleLeft Text="Amount" Font="Times New Roman, 8.25pt, style=Bold" HorizontalAlign="Center"
                                    Visible="True">
                                </TitleLeft>
                                 <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                    Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,#0.#0&gt;">
                                </Tooltips>
                                <Legend SpanPercentage="16" Visible="True" BorderThickness="0">
                                    <Margins Bottom="30" Right="1" Left="10" Top="0" />
                                </Legend>
                            </igchart:UltraChart>
                        </div>
                        <div class="graphsinglegrid">
                            <asp:Panel runat="server" ID="Panel1" Width="100%">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView2" runat="server"
                                    AutoGenerateColumns="False" CssClass="mGrid" Font-Names="Verdana" Font-Size="X-Small"
                                    CellPadding="3" OnRowDataBound="GridView1_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="MID" SortExpression="MerchantID" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label runat="server" CssClass="tooltipclean discrete fakeab" Text='<%# Bind("MerchantID") %>'
                                                    ID="lblMID"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Visa" DataFormatString="{0:#0.00%}" HtmlEncode="False"
                                            HeaderText="Visa CB Ratio" SortExpression="Visa" ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="MC" DataFormatString="{0:#0.00%}" HtmlEncode="False" HeaderText="MC CB Ratio"
                                            SortExpression="MC" ItemStyle-HorizontalAlign="right" />
                                        <%--<asp:BoundField DataField="Amex" DataFormatString="{0:#0.00%}" HeaderText="Amex CB Ratio"
                                            SortExpression="AmexCBRatio" ItemStyle-HorizontalAlign="right" />--%>
                                        <asp:BoundField DataField="Discover" DataFormatString="{0:#0.00%}" HeaderText="Disc CB Ratio"
                                            SortExpression="Discover" ItemStyle-HorizontalAlign="right" />
                                    </Columns>
                                </asp:GridView>
                                <div class="bucketfooter">
                                    <table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="btnExpExcel" runat="server" OnClick="btnExpExcel_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image7" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="Panel2" runat="server" Font-Bold="true" Font-Size="Medium">
                                No Records Found...
                            </asp:Panel>
                        </div>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>
    </div>
</asp:Content>
