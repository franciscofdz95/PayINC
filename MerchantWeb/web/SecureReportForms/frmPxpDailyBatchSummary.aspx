<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true"
    Inherits="frmPxpDailyBatchSummary" Title="Gateway Daily Batch Summary Report" CodeBehind="frmPxpDailyBatchSummary.aspx.cs" %>

<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page">
        <uc1:BreadCrumb ID="bcBreadCrumbs" runat="server" />
    </div>
    <div class="pageheader">
       Gateway Daily Batch Summary Report
    </div>
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
                <tr>
                    <td valign="top">
                        <table>
                            <tr>
                                <td class="lblEdit">
                                    From:
                                </td>
                                <td>
                                    <ig:WebDatePicker ID="SearchBeginDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblEdit">
                                    To:
                                </td>
                                <td>
                                    <ig:WebDatePicker ID="SearchEndDate" runat="server" ToolTip="To Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                        </table>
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
                        <td align="right">
                            <%--  Page Size:
                            <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                <asp:ListItem Selected="True">10</asp:ListItem>
                                <asp:ListItem>15</asp:ListItem>
                                <asp:ListItem>25</asp:ListItem>
                                <asp:ListItem>50</asp:ListItem>
                                <asp:ListItem>100</asp:ListItem>
                                <asp:ListItem>250</asp:ListItem>
                            </asp:DropDownList>--%>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <br />
        <asp:Panel runat="server" ID="pnlRecords" Visible="false">
            <ig:WebTab runat="server" ID="WebTab1" Enabled="true" Width="750px">
                <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
                <Tabs>
                    <ig:ContentTabItem Text="Amount" EnableDynamicUpdatePanel="False" ScrollBars="Hidden">
                        <Template>
                            <div style="width: 735px; overflow: visible; margin: 5px;">
                                <asp:Panel ID="pnlSummary1" runat="server" Width="100%" HorizontalAlign="Center"
                                    ScrollBars="Horizontal">
                                    <table width="100%">
                                        <tr>
                                            <td colspan="2">
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lblLeft">
                                                Page Size:
                                                <asp:DropDownList ID="cboSummary" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboSummary_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True">10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>100</asp:ListItem>
                                                    <asp:ListItem>250</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="lblRight">
                                                <asp:Label ID="lblSummary" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <asp:GridView ID="grdSummary" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                                        AllowPaging="true" OnPageIndexChanging="grd1_PageIndexChanging" Font-Size="X-Small"
                                        DataKeyNames="Date" OnRowDataBound="grd1_RowDataBound" GridLines="Vertical" ShowFooter="True"
                                        OnRowCreated="grd1_RowCreated" CssClass="mGrid" OnRowCommand="grd1_RowCommand"
                                        HorizontalAlign="Center">
                                        <AlternatingRowStyle CssClass="alt" />
                                        <PagerStyle CssClass="pgr" />
                                        <Columns>
                                            <%--<asp:BoundField DataField="Date" HeaderText="Date" />--%>
                                            <asp:TemplateField HeaderText="Posted Date" SortExpression="Date" ItemStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkPostedDate" runat="server" CommandName="PostedDate"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="VisaSalesAmount" DataFormatString="{0:C}" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VisaReturnsAmount" DataFormatString="{0:C}" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VisaNetAmount" DataFormatString="{0:C}" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MCSalesAmount" DataFormatString="{0:C}" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MCReturnsAmount" DataFormatString="{0:C}" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MCNetAmount" DataFormatString="{0:C}" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AmexSalesAmount" DataFormatString="{0:C}" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AmexReturnsAmount" DataFormatString="{0:C}" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AmexNetAmount" DataFormatString="{0:C}" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DiscoverSalesAmount" DataFormatString="{0:C}" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DiscoverReturnsAmount" DataFormatString="{0:C}" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DiscoverNetAmount" DataFormatString="{0:C}" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="OtherSalesAmount" DataFormatString="{0:C}" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="OtherReturnsAmount" DataFormatString="{0:C}" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="OtherNetAmount" DataFormatString="{0:C}" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="TotalSalesVol" DataFormatString="{0:C}" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="TotalReturnsVol" DataFormatString="{0:C}" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="TotalNetVol" DataFormatString="{0:C}" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                        </Columns>
                                        <FooterStyle CssClass="footer" />
                                    </asp:GridView>
                                    <uc24:wucExportBar runat="server" ID="Export1" RangeVisible="true" />
                                    <%--<table width="100%">
                                        <tr>
                                            <td align="left">
                                                <asp:DropDownList ID="ddlRange" runat="server">
                                                    <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                                                    <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                                                    <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                                    <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                                    <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                                    <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Button ID="btnExp" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExp_Click" />
                                            </td>
                                        </tr>
                                    </table>--%>
                                </asp:Panel>
                            </div>
                        </Template>
                    </ig:ContentTabItem>
                    <ig:ContentTabItem Text="Count" EnableDynamicUpdatePanel="False" ScrollBars="Hidden">
                        <Template>
                            <div style="width: 735px; overflow: visible; margin: 5px;">
                                <asp:Panel ID="pnlSummary2" runat="server" Width="100%" HorizontalAlign="Center"
                                    ScrollBars="Horizontal">
                                    <table width="100%">
                                        <tr>
                                            <td colspan="2">
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lblLeft">
                                                Page Size:
                                                <asp:DropDownList ID="cboSummary1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboSummary1_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True">10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>100</asp:ListItem>
                                                    <asp:ListItem>250</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="lblRight">
                                                <asp:Label ID="lblSummary1" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <asp:GridView ID="grdSummary1" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                                        AllowPaging="true" OnPageIndexChanging="grd1_PageIndexChanging" Font-Size="X-Small"
                                        DataKeyNames="Date" OnRowDataBound="grd1_RowDataBound" GridLines="Vertical" ShowFooter="True"
                                        OnRowCreated="grd1_RowCreated" CssClass="mGrid" OnRowCommand="grd1_RowCommand"
                                        HorizontalAlign="Center">
                                        <AlternatingRowStyle CssClass="alt" />
                                        <PagerStyle CssClass="pgr" />
                                        <Columns>
                                            <%-- <asp:BoundField DataField="Date" HeaderText="Date" />--%>
                                            <asp:TemplateField HeaderText="Posted Date" SortExpression="Date" ItemStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkPostedDate" runat="server" CommandName="PostedDate"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="VisaSalesCount" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VisaReturnsCount" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VisaNetCount" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MCSalesCount" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MCReturnsCount" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MCNetCount" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AmexSalesCount" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AmexReturnsCount" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AmexNetCount" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DiscoverSalesCount" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DiscoverReturnsCount" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DiscoverNetCount" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="OtherSalesCount" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="OtherReturnsCount" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="OtherNetCount" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="TotalSalesCount" HeaderText="Sales">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="TotalReturnsCount" HeaderText="Returns">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="TotalNetCount" HeaderText="Net">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                        </Columns>
                                        <FooterStyle CssClass="footer" />
                                    </asp:GridView>
                                    <uc24:wucExportBar runat="server" ID="Export2" RangeVisible="true" />
                                    <%--<table width="100%">
                                        <tr>
                                            <td align="left">
                                                <asp:DropDownList ID="ddlRange1" runat="server">
                                                    <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                                                    <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:DropDownList ID="ddlSelectExportFormat1" runat="server">
                                                    <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                                    <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                                    <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                                    <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Button ID="btnExport1" runat="server" CssClass="button" OnClick="btnExport1_Click"
                                                    Text="Begin Export" />
                                            </td>
                                        </tr>
                                    </table>--%>
                                </asp:Panel>
                            </div>
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
            </ig:WebTab>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlNorecords">
            &nbsp;No Data....
        </asp:Panel>
    </div>
</asp:Content>
