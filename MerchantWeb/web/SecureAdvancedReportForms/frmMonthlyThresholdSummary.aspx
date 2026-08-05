<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmMonthlyThresholdSummary"
    Title="Monthly Threshold Summary" Codebehind="frmMonthlyThresholdSummary.aspx.cs" %>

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
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <br />
        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="100%">
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="By Thresholds" EnableDynamicUpdatePanel="False">
                    <Template>
                        <asp:Panel runat="server" ID="pnlMonthlyThresholdDay" Width="100%">
                            <div class="graphsingle">
                                <igchart:UltraChart ID="UltraChart1" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="700px" Height="350px">
                                    <LineChart EndStyle="ArrowAnchor" StartStyle="ArrowAnchor">
                                    </LineChart>
                                    <Axis>
                                        <Y Visible="True" TickmarkInterval="20" LineThickness="1" Extent="65" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;" VerticalAlign="Center"
                                                Font="Verdana, 7pt" Orientation="Horizontal" HorizontalAlign="Far">
                                                <SeriesLabels HorizontalAlign="Far" Orientation="Horizontal" VerticalAlign="far">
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
                                        <X Visible="True" LineThickness="1" Extent="40" TickmarkStyle="Smart" TickmarkPercentage="0">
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
                                    <Legend SpanPercentage="15" Visible="false" Location="Right">
                                        <Margins Bottom="60" Right="1" Left="0" Top="1" />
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
                            </div>
                            <%-- <div class="title1">
                            Thresholds by MID
                            <hr class="line" />
                        </div>--%>
                            <div class="graphsinglegrid">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView1" runat="server"
                                    AutoGenerateColumns="false" AllowSorting="true" OnSorting="GridView1_Sorting"
                                    OnRowCommand="GridView1_RowCommand" CssClass="mGrid" Font-Names="Verdana" Font-Size="x-small"
                                    CellPadding="3" OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="GridView1_PageIndexChanging">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <%--<asp:TemplateField HeaderText="MID" SortExpression="MerchantID" ItemStyle-HorizontalAlign="left">
                            <ItemTemplate>
                                <asp:Label runat="server"  Text='<%# Bind("MerchantID") %>'
                                    ID="lblMID"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="Period" HeaderText="Mon-Year" />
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
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlNoRecords" runat="server" Font-Bold="true" Font-Size="Medium">
                            &nbsp;No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
            <Tabs>
                <ig:ContentTabItem Text="Chargeback Ratios by Card Type" EnableDynamicUpdatePanel="False">
                    <Template>
                        <br />
                        <br />
                        <%--<div class="title1">
                            Chargeback Ratios By Card Type
                            <hr class="line" />
                        </div>--%>
                        <asp:Panel runat="server" ID="pnlGraphs" Width="100%">
                            <div class="graphsingle">
                                <igchart:UltraChart ID="UltraChart2" runat="server" ChartType="LineChart" EmptyChartText="Data Not Available."
                                    Version="19.2" Width="700px" Height="350px">
                                    <LineChart EndStyle="ArrowAnchor" StartStyle="ArrowAnchor">
                                    </LineChart>
                                    <Axis>
                                        <Y Visible="True" TickmarkInterval="20" LineThickness="1" Extent="55" TickmarkStyle="Smart">
                                            <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.##&gt; %" VerticalAlign="Center"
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
                                        <X Visible="True" LineThickness="1" Extent="40" TickmarkStyle="Smart" TickmarkPercentage="0">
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
                                        <Margins Bottom="60" Right="1" Left="0" Top="1" />
                                    </Legend>
                                    <Data ZeroAligned="True" UseRowLabelsColumn="true" SwapRowsAndColumns="true" RowLabelsColumn="2">
                                    </Data>
                                    <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                        Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,##,##0.00 &gt; %" />
                                    <TitleBottom Font="Microsoft Sans Serif, 8.25pt, style=Bold" Text="Month" VerticalAlign="Near"
                                        HorizontalAlign="Center" Margins-Right="350">
                                    </TitleBottom>
                                    <TitleLeft Text="CB Ratio" Extent="33" VerticalAlign="Near" HorizontalAlign="Center"
                                        Font="Microsoft Sans Serif, 8.25pt, style=Bold" Visible="True">
                                    </TitleLeft>
                                </igchart:UltraChart>
                            </div>
                            <div class="graphsinglegrid">
                                <asp:GridView Width="100%" HorizontalAlign="center" ID="GridView2" runat="server"
                                    AutoGenerateColumns="False" CssClass="mGrid" Font-Names="Verdana" Font-Size="X-Small"
                                    CellPadding="3" OnRowDataBound="GridView1_RowDataBound">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                    <Columns>
                                        <%--<asp:TemplateField HeaderText="MID" SortExpression="MerchantID" ItemStyle-HorizontalAlign="left">
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%# Bind("MerchantID") %>' ID="lblMID"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="Period" HeaderText="Mon-Year" />
                                        <asp:BoundField DataField="Visa" DataFormatString="{0:#0.00%}" HtmlEncode="False"
                                            HeaderText="Visa CB Ratio" SortExpression="Visa" ItemStyle-HorizontalAlign="right" />
                                        <asp:BoundField DataField="MC" DataFormatString="{0:#0.00%}" HtmlEncode="False" HeaderText="MC CB Ratio"
                                            SortExpression="MC" ItemStyle-HorizontalAlign="right" />
                                        <%--  <asp:BoundField DataField="Amex" DataFormatString="{0:#0.00%}" HeaderText="Amex CB Ratio"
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
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="Panel2" runat="server" Font-Bold="true" Font-Size="Medium">
                            &nbsp;No Records Found...
                        </asp:Panel>
                    </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>
    </div>
</asp:Content>
