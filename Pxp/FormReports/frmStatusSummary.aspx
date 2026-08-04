<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" Title="Trans Status Summary"
    AutoEventWireup="true" CodeBehind="frmStatusSummary.aspx.cs" Inherits="frmStatusSummary" %>

<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.UltraChart.Data" TagPrefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="680px" DefaultButton="btnSearch">
        <table width="100%">
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary runat="server" ID="validSummary" ShowSummary="true" />
                </td>
            </tr>
            <tr>
                <td valign="top">
                    <asp:UpdatePanel runat="server" ID="pnl" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td class="lblEdit">Payment Method:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="PaymentMethod" runat="server" Width="125px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Time Frame:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlDateRange" class="ddlDateRange" AutoPostBack="true" OnSelectedIndexChanged="ddlDateRange_SelectedIndexChanged"
                                            runat="server" Width="125px">
                                            <asp:ListItem Selected="True" Value="-1">-- Select --</asp:ListItem>
                                            <asp:ListItem Value="1">Last 30 days</asp:ListItem>
                                            <asp:ListItem Value="2">Last 60 days</asp:ListItem>
                                            <asp:ListItem Value="3">Last 90 days</asp:ListItem>
                                            <asp:ListItem Value="4">Last Month</asp:ListItem>
                                            <asp:ListItem Value="5">Month to Date</asp:ListItem>
                                            <asp:ListItem Value="6">From Beginning</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        From:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="SearchBeginDate" runat="server" Width="120px"></asp:TextBox>
                                        <cc1:CalendarExtender ID="calSearchBeginDate" runat="server" Enabled="True" PopupButtonID="imgSearchBeginDate"
                                            TargetControlID="SearchBeginDate">
                                        </cc1:CalendarExtender>
                                        <asp:ImageButton ID="imgSearchBeginDate" runat="Server" AlternateText="Click to show calendar"
                                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                                            Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2079"
                                            MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                                            Display="None" ErrorMessage="Please enter From date."></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        To:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="SearchEndDate" runat="server" Width="120px"></asp:TextBox>
                                        <cc1:CalendarExtender ID="calSearchEndDate" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                                            TargetControlID="SearchEndDate">
                                        </cc1:CalendarExtender>
                                        <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                        <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                                            Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079" MaximumValue="1/1/2079"
                                            MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                            Display="None" ErrorMessage="Please enter To date."></asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="cvDate" runat="server" ControlToValidate="SearchEndDate"
                                            ErrorMessage="From date must be less than To date." Operator="GreaterThanEqual"
                                            ControlToCompare="SearchBeginDate" Type="Date" Display="None" />
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td valign="top" style="width: 50%">
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                                CssClass="button" ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"
                                CausesValidation="False" />
                        </center>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <br />
    <fieldset style="width: 660px;">
        <legend>Trans Status Summary</legend>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="99%" Visible="false">
            <asp:GridView ID="grdStatusSummary" runat="server" AutoGenerateColumns="False" OnRowCommand="grdStatusSummary_RowCommand"
                CssClass="mGrid" OnRowDataBound="grdStatusSummary_RowDataBound" AlternatingRowStyle-CssClass="alt">
                <Columns>
                    <asp:TemplateField HeaderText="Trans Status">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" ID="lbtnStatus" Text='<%# Bind("StatusID") %>' Visible="false"></asp:LinkButton>
                            <asp:Label runat="server" ID="lblStatus"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TotalCount" ItemStyle-HorizontalAlign="Center" HeaderText="Count">
                    </asp:BoundField>
                    <asp:BoundField DataField="TotalAmt" ItemStyle-HorizontalAlign="Center" HeaderText="Amount"
                        DataFormatString="{0:N}"></asp:BoundField>
                    <asp:BoundField DataField="CountPercent" ItemStyle-HorizontalAlign="Center" HeaderText="Count %"
                        DataFormatString="{0:P2}"></asp:BoundField>
                    <asp:BoundField DataField="AmtPercent" ItemStyle-HorizontalAlign="Center" HeaderText="Amount %"
                        DataFormatString="{0:P2}"></asp:BoundField>
                </Columns>
                <AlternatingRowStyle CssClass="alt" />
            </asp:GridView>
            <asp:Panel runat="server" ID="pnlGraphs" Height="" Width="660px">
                <br />
                <div class="graphsingle">
                    <div class="graphcolright">
                        <igchart:UltraChart ID="ucAmount" runat="server" EmptyChartText="Data Not Available"
                            Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                            Height="200px" Width="300px" ChartType="PieChart">
                            <Data UseRowLabelsColumn="True">
                                <EmptyStyle>
                                    <LineStyle DrawStyle="Dash"></LineStyle>
                                </EmptyStyle>
                            </Data>
                            <ColorModel AlphaLevel="150" ModelStyle="CustomSkin" Scaling="Random">
                                <Skin ApplyRowWise="true">
                                    <PEs>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                            FillStopColor="148, 244, 17" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                            FillStopColor="255, 108, 66" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                            FillStopColor="53, 200, 255" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                            FillStopColor="254, 117, 16" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                            FillStopColor="255, 255, 81" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Purple"
                                            FillStopColor="DarkMagenta" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Yellow"
                                            FillStopColor="255, 255, 128" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Maroon"
                                            FillStopColor="SaddleBrown" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Olive"
                                            FillStopColor="192, 192, 0" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="BurlyWood"
                                            FillStopColor="Tan" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Gray"
                                            FillStopColor="LightGray" StrokeWidth="0"></igchartprop:PaintElement>
                                    </PEs>
                                </Skin>
                            </ColorModel>
                            <Axis>
                                <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="50" LineThickness="1"
                                    Extent="15" TickmarkStyle="Smart">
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
                            <TitleBottom Text="" Extent="33" VerticalAlign="near" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                Margins-Right="110">
                            </TitleBottom>
                            <TitleTop Text="Amount" Extent="33" VerticalAlign="near" HorizontalAlign="Center"
                                Font="Microsoft Sans Serif, 8.25pt, style=Bold" Margins-Right="50">
                                <Margins Bottom="0" Left="0" Right="50" Top="0" />
                            </TitleTop>
                   
                            <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                Font-Underline="False"></Tooltips>
                            <Legend SpanPercentage="37" Visible="True" Location="Right" BorderThickness="0" Font="veranda, 7pt">
                                <Margins Bottom="0" Right="0" Left="0" Top="0" />
                            </Legend>
                            <PieChart OthersCategoryPercent="0">
                                <ChartText>
                                    <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="-2" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                        Row="-2" Visible="True"></igchartprop:ChartTextAppearance>
                                </ChartText>
                            </PieChart>
                        </igchart:UltraChart>
                    </div>
                    <div class="graphcolleft">
                        <igchart:UltraChart ID="ucCount" runat="server" EmptyChartText="Data Not Available"
                            Version="10.3" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                            Height="200px" Width="300px" ChartType="PieChart">
                            <Data UseRowLabelsColumn="True">
                                <EmptyStyle>
                                    <LineStyle DrawStyle="Dash"></LineStyle>
                                </EmptyStyle>
                            </Data>
                            <ColorModel AlphaLevel="150" ModelStyle="CustomSkin" Scaling="Random">
                                <Skin ApplyRowWise="true">
                                    <PEs>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                            FillStopColor="148, 244, 17" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                            FillStopColor="255, 108, 66" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                            FillStopColor="53, 200, 255" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                            FillStopColor="254, 117, 16" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                            FillStopColor="255, 255, 81" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Purple"
                                            FillStopColor="DarkMagenta" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Yellow"
                                            FillStopColor="255, 255, 128" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Maroon"
                                            FillStopColor="SaddleBrown" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Olive"
                                            FillStopColor="192, 192, 0" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="BurlyWood"
                                            FillStopColor="Tan" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Gray"
                                            FillStopColor="LightGray" StrokeWidth="0"></igchartprop:PaintElement>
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
                            <TitleBottom Text="" Extent="33" VerticalAlign="near" Font="Microsoft Sans Serif, 8.25pt, style=Bold"
                                Margins-Right="110">
                            </TitleBottom>
                            <TitleTop Text="Count" Extent="33" VerticalAlign="near" HorizontalAlign="Center"
                                Font="Microsoft Sans Serif, 8.25pt, style=Bold" Margins-Right="50">
                                <Margins Bottom="0" Left="0" Right="50" Top="0" />
                            </TitleTop>                   
                            <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                Font-Underline="False"></Tooltips>
                            <Legend SpanPercentage="37" Visible="True" Location="Right" BorderThickness="0" Font="veranda, 7pt">
                                <Margins Bottom="0" Right="0" Left="0" Top="0" />
                            </Legend>
                            <PieChart OthersCategoryPercent="0">
                                <ChartText>
                                    <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="-2" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                        Row="-2" Visible="True"></igchartprop:ChartTextAppearance>
                                </ChartText>
                            </PieChart>
                        </igchart:UltraChart>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel runat="server" ID="pnlBarGraphs" Visible="false" Height="" Width="">
                <br />
                <div class="graphsingle" style="padding-bottom: 10px;">
                    <div class="graphcolright">
                        <igchart:UltraChart ID="rptAmount" runat="server" EmptyChartText="Data Not Available."
                            Version="10.1" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                            Width="300px" Height="200px">
                            <ColorModel AlphaLevel="150" ModelStyle="CustomSkin" Scaling="Random">
                                <Skin ApplyRowWise="true">
                                    <PEs>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                            FillStopColor="148, 244, 17" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                            FillStopColor="255, 108, 66" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                            FillStopColor="53, 200, 255" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                            FillStopColor="254, 117, 16" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                            FillStopColor="255, 255, 81" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Purple"
                                            FillStopColor="DarkMagenta" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Yellow"
                                            FillStopColor="255, 255, 128" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Maroon"
                                            FillStopColor="SaddleBrown" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Olive"
                                            FillStopColor="192, 192, 0" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="BurlyWood"
                                            FillStopColor="Tan" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Gray"
                                            FillStopColor="LightGray" StrokeWidth="0"></igchartprop:PaintElement>
                                    </PEs>
                                </Skin>
                            </ColorModel>
                            <Data ZeroAligned="true">
                            </Data>
                            <ColumnChart>
                                <ChartText>
                                    <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="0" ItemFormatString="&lt;DATA_VALUE:#,##,##0.00&gt;"
                                        Row="-2" Visible="true" VerticalAlign="Near" HorizontalAlign="Center" ></igchartprop:ChartTextAppearance>                                  
                                </ChartText>
                            </ColumnChart>
                            <Axis>
                                <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="100" LineThickness="1"
                                    Extent="35" TickmarkStyle="Smart">
                                    <Labels ItemFormatString="&lt;DATA_VALUE:#,##,##0.00&gt;" VerticalAlign="Center"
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
                            <TitleBottom Text="Reason Code" Extent="33" VerticalAlign="Center" Margins-Right="100"
                                HorizontalAlign="Center">
                            </TitleBottom>
                            <TitleLeft Text="Amount" VerticalAlign="Center" HorizontalAlign="Center" Extent="33"
                                Visible="true">
                            </TitleLeft>
                        
                            <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                Font-Underline="False" Format="custom" FormatString="&lt;DATA_VALUE:#,##,##0.00&gt;">
                            </Tooltips>
                            <Legend SpanPercentage="10" Visible="false" Location="right">
                                <Margins Bottom="0" Right="1" Left="0" Top="0" />
                            </Legend>
                        </igchart:UltraChart>
                    </div>
                    <div class="graphcolleft" style="padding-bottom: 10px;">
                        <igchart:UltraChart ID="rptCount" runat="server" EmptyChartText="Data Not Available."
                            Version="10.1" BackgroundImageFileName="" Border-Color="Black" Border-Thickness="1"
                            Width="300px" Height="200px">
                            <ColorModel AlphaLevel="150" ModelStyle="CustomSkin" Scaling="Random">
                                <Skin ApplyRowWise="true">
                                    <PEs>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="108, 162, 36"
                                            FillStopColor="148, 244, 17" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="252, 122, 10"
                                            FillStopColor="255, 108, 66" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="7, 108, 176"
                                            FillStopColor="53, 200, 255" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="215, 0, 5"
                                            FillStopColor="254, 117, 16" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="230, 190, 2"
                                            FillStopColor="255, 255, 81" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Purple"
                                            FillStopColor="DarkMagenta" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Yellow"
                                            FillStopColor="255, 255, 128" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Maroon"
                                            FillStopColor="SaddleBrown" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Olive"
                                            FillStopColor="192, 192, 0" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="BurlyWood"
                                            FillStopColor="Tan" StrokeWidth="0"></igchartprop:PaintElement>
                                        <igchartprop:PaintElement FillGradientStyle="Horizontal" ElementType="Gradient" Fill="Gray"
                                            FillStopColor="LightGray" StrokeWidth="0"></igchartprop:PaintElement>
                                    </PEs>
                                </Skin>
                            </ColorModel>
                            <Data ZeroAligned="true">
                            </Data>
                            <ColumnChart ColumnSpacing="3">
                                <ChartText >
                                    <igchartprop:ChartTextAppearance ChartTextFont="Arial, 7pt" Column="0" ItemFormatString="&lt;DATA_VALUE:#,##,##0&gt;"
                                        Row="-2" Visible="true" VerticalAlign="Far" HorizontalAlign="Center"></igchartprop:ChartTextAppearance>                                  
                                </ChartText>
                            </ColumnChart>
                            <Axis>
                                <Y LineEndCapStyle="Flat" Visible="True" TickmarkInterval="100" LineThickness="1"
                                    Extent="40" TickmarkStyle="Smart">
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
                            <TitleBottom Text="Reason Code" Extent="33" VerticalAlign="Center" Margins-Right="100"
                                HorizontalAlign="center">
                            </TitleBottom>
                            <TitleLeft Text="Count" VerticalAlign="Center" HorizontalAlign="Center" Extent="23"
                                Visible="true">
                            </TitleLeft>
                       
                            <Tooltips Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                Font-Underline="False" Format="custom"  FormatString="&lt;DATA_VALUE:#,##,##0&gt;">
                            </Tooltips>
                            <Legend SpanPercentage="10" Visible="false" Location="right">
                                <Margins Bottom="0" Right="1" Left="0" Top="0" />
                            </Legend>
                        </igchart:UltraChart>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
    </fieldset>
    <br />
    <asp:Panel ID="pnlIssuerDeclined" runat="server" Visible="false">
        <fieldset>
            <legend>
                <asp:Label runat="server" ID="lblStatusDetail"></asp:Label></legend>
            <asp:Label runat="server" ID="lblStatusDescription"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="grdStatusDetail" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowDataBound="grdStatusDetail_RowDataBound"
                AlternatingRowStyle-CssClass="alt" AllowSorting="true" OnSorting="grdStatusDetail_Sorting">
                <Columns>
                    <asp:TemplateField HeaderText="Reason Code" SortExpression="ResponseCode">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="lnkResponseCode" Visible="true"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DeclineDesc" SortExpression="DeclineDesc" HeaderText="Description">
                    </asp:BoundField>
                    <asp:BoundField DataField="TotalCount" SortExpression="TotalCount" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Count"></asp:BoundField>
                    <asp:BoundField DataField="TotalAmt" SortExpression="TotalAmt" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Amount" DataFormatString="{0:N}"></asp:BoundField>
                    <asp:BoundField DataField="CountPercent" SortExpression="CountPercent" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Count %" DataFormatString="{0:P2}"></asp:BoundField>
                    <asp:BoundField DataField="AmtPercent" SortExpression="AmtPercent" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Amount %" DataFormatString="{0:P2}"></asp:BoundField>
                </Columns>
                <AlternatingRowStyle CssClass="alt" />
            </asp:GridView>
        </fieldset>
    </asp:Panel>
</asp:Content>
