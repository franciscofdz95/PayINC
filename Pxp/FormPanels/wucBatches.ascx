<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucBatches" CodeBehind="wucBatches.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
    TagPrefix="uc1" %>
<fieldset>
    <legend>
        <asp:Label ID="lblGridTitle" runat="server" Text="Label"></asp:Label></legend>
    <table width="100%">
        <tr>
            <td class="lblLeft">
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="1">
                    <ProgressTemplate>
                        <b>Loading...</b>&nbsp;&nbsp;<asp:Image ID="aspImg1" runat="server" ImageUrl="~/images/ajax-loader4.GIF" />
                    </ProgressTemplate>
                </asp:UpdateProgress>
            </td>
            <td class="lblRight">
                Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label>
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    OnSorting="grd_Sorting" ShowFooter="True">
                    <Columns>
                        <asp:TemplateField HeaderText="Posted Date" SortExpression="Posted Date">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkPostedDate" runat="server" CommandName="PostedDate"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Debit" HeaderText="Sales Amount" DataFormatString="{0:N}"
                            SortExpression="Debit">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Debit Count" HeaderText="Sales Count" SortExpression="Debit Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Credit" HeaderText="Credit Amount" DataFormatString="{0:N}"
                            SortExpression="Credit">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Credit Count" HeaderText="Credit Count" SortExpression="Credit Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Daily Total" HeaderText="Daily Total" DataFormatString="{0:N}"
                            SortExpression="Daily Total">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
                        <asp:BoundField DataField="Merchant ID" HeaderText="ZID" Visible="False" SortExpression="Merchant ID" />
                        <asp:BoundField DataField="Merchant Name" HeaderText="Merchant Name" Visible="False"
                            SortExpression="Merchant Name" />
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <FooterStyle CssClass="footer" />
                    <AlternatingRowStyle CssClass="alt" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
                    TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                        <asp:Parameter Name="ControlID" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </ContentTemplate>
        </asp:UpdatePanel>
        <table width="100%">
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
                    <asp:Button ID="btnExport" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExport_Click" />
                    <asp:Button ID="btnView" runat="server" CssClass="button" Width="150px" Visible="false"
                        Text="View by Card Type" OnClick="btnView_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>
    <ig:WebDialogWindow ID="dlgBatches" runat="server" Height="630px" Width="900px" Modal="True"
        InitialLocation="Centered" WindowState="Hidden" UseBodyAsParent="true">
        <ContentPane ScrollBars="Hidden">
            <Template>
                <fieldset style="margin: 0px 10px 10px 10px; font-weight: bold; font-size: 10pt;
                    height: 600px;">
                    <legend>Batch Summary by Card Type</legend>
                    <div style="height: 10px;">
                    </div>
                    <ig:WebTab runat="server" ID="WebTab1" Enabled="true" Width="850px" Height="550px">
                        <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
                        <Tabs>
                            <ig:ContentTabItem Text="Amount" EnableDynamicUpdatePanel="False">
                                <Template>
                                    <asp:Panel ID="pnlSummary1" runat="server" Width="100%" ScrollBars="Horizontal" Height="500px">
                                        <table width="100%">
                                            <tr>
                                                <td class="lblLeft">
                                                    <%--Page Size:
                                                    <asp:DropDownList ID="cboSummary" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboSummary_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True">10</asp:ListItem>
                                                        <asp:ListItem>15</asp:ListItem>
                                                        <asp:ListItem>25</asp:ListItem>
                                                        <asp:ListItem>50</asp:ListItem>
                                                        <asp:ListItem>100</asp:ListItem>
                                                        <asp:ListItem>250</asp:ListItem>
                                                    </asp:DropDownList>--%>
                                                </td>
                                                <td class="lblRight">
                                                    <asp:Label ID="lblSummary" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:GridView ID="grdSummary" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                                            Font-Size="X-Small" DataKeyNames="Date" OnRowDataBound="grd1_RowDataBound" GridLines="Vertical"
                                            ShowFooter="True" OnRowCreated="grd1_RowCreated" CssClass="mGrid" Width="95%"
                                            OnRowCommand="grd1_RowCommand" HorizontalAlign="Center">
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
                                                <asp:BoundField DataField="VisaSalesAmount" DataFormatString="{0:N}" HeaderText="Sales">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VisaReturnsAmount" DataFormatString="{0:N}" HeaderText="Retuns">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VisaNetAmount" DataFormatString="{0:N}" HeaderText="Net">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MCSalesAmount" DataFormatString="{0:N}" HeaderText="Sales">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MCReturnsAmount" DataFormatString="{0:N}" HeaderText="Retuns">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MCNetAmount" DataFormatString="{0:N}" HeaderText="Net">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AmexSalesAmount" DataFormatString="{0:N}" HeaderText="Sales">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AmexReturnsAmount" DataFormatString="{0:N}" HeaderText="Retuns">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AmexNetAmount" DataFormatString="{0:N}" HeaderText="Net">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DiscoverSalesAmount" DataFormatString="{0:N}" HeaderText="Sales">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DiscoverReturnsAmount" DataFormatString="{0:N}" HeaderText="Retuns">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DiscoverNetAmount" DataFormatString="{0:N}" HeaderText="Net">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="OtherSalesAmount" DataFormatString="{0:N}" HeaderText="Sales">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="OtherReturnsAmount" DataFormatString="{0:N}" HeaderText="Retuns">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="OtherNetAmount" DataFormatString="{0:N}" HeaderText="Net">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TotalSalesVol" DataFormatString="{0:N}" HeaderText="Sales">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TotalReturnsVol" DataFormatString="{0:N}" HeaderText="Returns">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TotalNetVol" DataFormatString="{0:N}" HeaderText="Net">
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>
                                            </Columns>
                                            <FooterStyle CssClass="footer" />
                                        </asp:GridView>
                                        <asp:Panel ID="Panel1" runat="server" Width="100%">
                                            <table width="100%">
                                                <tr>
                                                    <td align="left">
                                                        <asp:DropDownList ID="DropDownList1" runat="server">
                                                            <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                                                            <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="DropDownList2" runat="server">
                                                            <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                                            <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                                            <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                                            <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:Button ID="btnExp" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExp_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </asp:Panel>
                                </Template>
                            </ig:ContentTabItem>
                            <ig:ContentTabItem Text="Count" EnableDynamicUpdatePanel="False">
                                <Template>
                                    <asp:Panel ID="pnlSummary2" runat="server" Width="100%" HorizontalAlign="Center"
                                        Height="500px" ScrollBars="Horizontal">
                                        <table width="100%">
                                            <tr>
                                                <td class="lblLeft">
                                                </td>
                                                <td class="lblRight">
                                                    <asp:Label ID="lblSummary1" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:GridView ID="grdSummary1" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                                            Font-Size="X-Small" DataKeyNames="Date" OnRowDataBound="grd1_RowDataBound" GridLines="Vertical"
                                            ShowFooter="True" OnRowCreated="grd1_RowCreated" CssClass="mGrid" Width="95%"
                                            OnRowCommand="grd1_RowCommand" HorizontalAlign="Center">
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
                                        <asp:Panel ID="Panel2" runat="server" Width="100%">
                                            <table width="100%">
                                                <tr>
                                                    <td align="left">
                                                        <asp:DropDownList ID="DropDownList3" runat="server">
                                                            <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                                                            <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="DropDownList4" runat="server">
                                                            <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                                            <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                                            <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                                            <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:Button ID="btnExport1" runat="server" CssClass="button" OnClick="btnExport1_Click"
                                                            Text="Begin Export" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </asp:Panel>
                                </Template>
                            </ig:ContentTabItem>
                        </Tabs>
                    </ig:WebTab>
                </fieldset>
                <br />
            </Template>
        </ContentPane>
        <Header CaptionText="Batch Summary by Card Type">
        </Header>
    </ig:WebDialogWindow>
</fieldset>
