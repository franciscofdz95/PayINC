<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Inherits="frmHome" Title="Merchant's Dashboard" Codebehind="frmHome.aspx.cs" %>

<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPage.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
       <%-- <div class="pageheader13">
            Merchant Processing Summary
        </div>--%>
         <div class="title13" >
            <%--<asp:DynamicHyperLink runat="server" ID="hyBanner" NavigateUrl="https://www.vmc.mcaginc.com/?code=PSAFEN" target="_blank">
            <img src="~/Images/Visa-Mastercard-ClaimBanner.png" runat="server" alt="" /></asp:DynamicHyperLink>--%>
             <img src="~/Images/blank_banner.png" runat="server" alt="" /> 
           </div>
        <div class="title13">           
         Sales Summary
        </div>
        <div class="graphsingle">
            <igchart:UltraChart ID="UltraChart1" runat="server" EmptyChartText="Data Not Available."
                Version="10.1" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                Width="703px" Height="300px">
                <ColorModel AlphaLevel="150" ModelStyle="CustomSkin">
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
                <Data ZeroAligned="true"></Data>
                <ColumnChart>
                    <ChartText>
                        <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="0" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                            Row="-2" Visible="False" VerticalAlign="Far" HorizontalAlign="Center">
                        </igchartprop:ChartTextAppearance>
                        <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="1" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                            Row="-2" Visible="False" VerticalAlign="Far" PositionFromRadius="0">
                        </igchartprop:ChartTextAppearance>
                    </ChartText>                    
                </ColumnChart>
                <Axis>
                    <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="100" LineThickness="1"
                        Extent="45" TickmarkStyle="Smart">
                        <Labels ItemFormatString="&lt;DATA_VALUE:$#,##,##0.##&gt;" VerticalAlign="Center"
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
                <TitleBottom Text="Merchant Processing Totals" Extent="33" VerticalAlign="near" Margins-Right="300"
                    HorizontalAlign="center">
                </TitleBottom>
                <TitleLeft Text="Amount" VerticalAlign="Center" HorizontalAlign="Center" Extent="33"
                    Visible="true">
                </TitleLeft>
                  <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                    Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:$#,##,##0.00&gt;">
                </Tooltips>
                <Legend SpanPercentage="10" Visible="false" Location="Bottom">
                    <Margins Bottom="0" Right="540" Left="0" Top="0" />
                </Legend>
            </igchart:UltraChart>
        </div>
        <br />
        <asp:Panel runat="server" ID="pnlBatch">
            <div class="title13">
                Batch Summary
            </div>
            <div class="graphsinglegrid">
                <asp:GridView ID="grdCCBatchDepositsSummary" runat="server" AutoGenerateColumns="False"
                    Font-Names="Verdana" Font-Size="X-Small" DataKeyNames="CardTypeID,Date" OnRowDataBound="grdCCBatchDepositsSummary_RowDataBound"
                    GridLines="Vertical" ShowFooter="True" OnRowCreated="grd_RowCreated" CssClass="mGrid">
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerStyle CssClass="pgr" />
                    <Columns>
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" />
                        <asp:HyperLinkField DataTextField="TodayCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="TodayAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthAmount" DataTextFormatString="{0:C}"
                            HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                    </Columns>
                    <FooterStyle CssClass="footer" />
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooterleft">
                        <uc24:wucExportBar runat="server" ID="ExportBatchDeposit"/>
                        <%--<asp:LinkButton ID="btnExcel" runat="server" OnClick="btnExportBatchDeposit_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <br />
        <asp:Panel runat="server" ID="pnlTransaction" Visible="false">
            <div class="title13">
                Transaction Summary
            </div>
            <div class="graphsinglegrid">
                <asp:GridView ID="grdTransaction" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                    Font-Size="X-Small" DataKeyNames="CardTypeID,Date" OnRowDataBound="grdTransaction_RowDataBound"
                    GridLines="Vertical" ShowFooter="True" OnRowCreated="grd_RowCreated" CssClass="mGrid">
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerStyle CssClass="pgr" />
                    <Columns>
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" />
                        <asp:HyperLinkField DataTextField="TodayCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="TodayAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthAmount" DataTextFormatString="{0:C}"
                            HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                    </Columns>
                    <FooterStyle CssClass="footer" />
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooterleft">
                        <uc24:wucExportBar runat="server" ID="ExportTrans"/>
                        <%--<asp:LinkButton ID="btnExportTrans" runat="server" OnClick="btnExportTrans_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnExportPdf_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image5" runat="server" SkinID="SavePDF" /></span> <span style="margin-left: 5px;">
                                    Save PDF</span></asp:LinkButton>--%>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <br />
        <asp:Panel runat="server" ID="pnlChargeback" Visible="true">
            <div class="title13">
                Chargeback Summary
            </div>
            <div class="graphsinglegrid">
                <asp:GridView ID="grdCCChargebackSummary" CssClass="mGrid" runat="server" AutoGenerateColumns="False"
                    GridLines="vertical" DataKeyNames="CardTypeID,Date" OnRowDataBound="grdChargebackSummary_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small" ShowFooter="True" OnRowCreated="grd_RowCreated">
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerStyle CssClass="pgr" />
                    <Columns>
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" />
                        <asp:HyperLinkField DataTextField="TodayCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="TodayAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthAmount" DataTextFormatString="{0:C}"
                            HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                    </Columns>
                    <FooterStyle CssClass="footer" />
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooterleft">
                        <uc24:wucExportBar runat="server" ID="ExportChargebacks"/>
                        <%--<asp:LinkButton ID="btnExportChargebacks" runat="server" OnClick="btnExportChargebacks_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image3" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                    </div>
                </div>
            </div>
        </asp:Panel>
         <br />
        <!-- DM-6775 --> 
        <asp:Panel runat="server" ID="pnlVAMPRatio" Visible="true">
            <div class="title13">
                VAMP Ratio (Visa CNP Only)
            </div>
            <div class="graphsinglegrid">
                <asp:GridView ID="grdVAMPRatio" CssClass="mGrid" runat="server" AutoGenerateColumns="False"
                    GridLines="vertical" DataKeyNames="CardTypeID,Date" OnRowDataBound="grdVAMPRatio_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small" ShowFooter="True" >
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerStyle CssClass="pgr" />
                    <Columns>
                        <asp:BoundField DataField="CardType" HeaderText=" " />
                        <asp:HyperLinkField DataTextField="TodayCount" HeaderText="">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDCount" HeaderText="Current MTD">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthCount" HeaderText="Prior Month">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDCount" HeaderText="Current YTD">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDCount" HeaderText="Prior Year">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                    </Columns>
                    <FooterStyle CssClass="footer" />
                    <FooterStyle CssClass="footer" />
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooterleft">
                        <uc24:wucExportBar runat="server" ID="ExportVAMPRatio" />
                    </div>
                </div>
            </div>
        </asp:Panel>
        <br />
        <!-- DM-6775 -->
        <!-- DM-2165 -->
        <asp:Panel runat="server" ID="pnlPreresolved" Visible="true">
            <div class="title13">
                Pre-Resolved Summary
            </div>
            <div class="graphsinglegrid">
                <asp:GridView ID="grdPreresolvedSummary" CssClass="mGrid" runat="server" AutoGenerateColumns="False"
                    GridLines="vertical" DataKeyNames="CardTypeID,Date" OnRowDataBound="grdPreresolvedSummary_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small" ShowFooter="True" OnRowCreated="grd_RowCreated">
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerStyle CssClass="pgr" />
                    <Columns>
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" />
                        <asp:HyperLinkField DataTextField="TodayCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="TodayAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthAmount" DataTextFormatString="{0:C}"
                            HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                    </Columns>
                    <FooterStyle CssClass="footer" />
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooterleft">
                        <uc24:wucExportBar runat="server" ID="ExportPreresolvedSummary"/>
                        <%--<asp:LinkButton ID="btnPreResolved" runat="server" OnClick="btnPreresolvedSummary_ExportClick">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image6" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <br />
        <asp:Panel runat="server" ID="pnlRetrievals" Visible="true">
            <div class="title13">
                Retrieval Summary
            </div>
            <div class="graphsinglegrid">
                <asp:GridView ID="grdCCRetrievalsSummary" CssClass="mGrid" runat="server" AutoGenerateColumns="False"
                    GridLines="vertical" DataKeyNames="CardTypeID,Date" OnRowDataBound="grdCCRetrievals_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small" ShowFooter="True" OnRowCreated="grd_RowCreated">
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerStyle CssClass="pgr" />
                    <Columns>
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" />
                        <asp:HyperLinkField DataTextField="TodayCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="TodayAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="MTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PrioMonthAmount" DataTextFormatString="{0:C}"
                            HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="YTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                        <asp:HyperLinkField DataTextField="PYTDAmount" DataTextFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:HyperLinkField>
                    </Columns>
                    <FooterStyle CssClass="footer" />
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooterleft">
                        <uc24:wucExportBar runat="server" ID="ExportRetrievals"/>
                        <%--<asp:LinkButton ID="btnExportRetrievals" runat="server" OnClick="btnExportRetrievals_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image4" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
