<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmDefenderActivity.aspx.cs" Inherits="frmDefenderActivity" MasterPageFile="~/MasterPageReport.master" Title="Defender Activity report" %>

<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Alert Summary
    </div>
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
                <tr>
                    <td valign="top">
                        <table>
                            <tr>
                                <td class="lblEdit">From:
                                </td>
                                <td>
                                    <ig:WebDatePicker ID="SearchBeginDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblEdit">To:
                                </td>
                                <td>
                                    <ig:WebDatePicker ID="SearchEndDate" runat="server" ToolTip="To Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" style="width: 50%"></td>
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
        <%--  <ig:WebTab runat="server" ID="WebTab1" Enabled="true" Width="550px">
            <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
            <Tabs>
                <ig:ContentTabItem Text="" EnableDynamicUpdatePanel="False" ScrollBars="Hidden">
                    <Template>--%>
        <div style="width: 535px; overflow: visible; margin: 5px;">
            <fieldset>
                <legend>Alerts Received</legend>
                <asp:Panel ID="pnlRecords" runat="server" Width="100%" HorizontalAlign="Center" Visible="false">
                    <table width="100%">
                        <tr>
                            <td colspan="2">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td class="lblLeft">Page Size:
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
                        AllowPaging="true" OnPageIndexChanging="grd_PageIndexChanging" Font-Size="X-Small"
                        OnRowDataBound="grd_RowDataBound" GridLines="Vertical" ShowFooter="True"
                        OnRowCreated="grd_RowCreated" CssClass="mGrid">
                        <AlternatingRowStyle CssClass="alt" />
                        <PagerStyle CssClass="pgr" />
                        <Columns>
                            <asp:BoundField DataField="CardName" HeaderText="Card Type" ItemStyle-HorizontalAlign="Left" />
                            <asp:BoundField DataField="AlertCount" DataFormatString="{0:N0}" HeaderText="Count">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="AlertAmount" DataFormatString="{0:C}" HeaderText="Amount">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="RefundCount" DataFormatString="{0:N0}" HeaderText="Count">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="RefundAmount" DataFormatString="{0:C}" HeaderText="Amount">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                        </Columns>
                        <FooterStyle CssClass="footer" />
                    </asp:GridView>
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
                                <asp:Button ID="btnExp" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExp_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>

                <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="">
                    No Records Found...
                    <br />
                </asp:Panel>

            </fieldset>
            <br />
            <br />
            <%--   </Template>
                </ig:ContentTabItem>
                <ig:ContentTabItem Text="Dispute Reason Details" EnableDynamicUpdatePanel="False" ScrollBars="Hidden">
                    <Template>--%>
            <fieldset>
                <legend>Alert Reason Details</legend>
                <asp:Panel ID="pnlRecords1" runat="server" Width="100%" HorizontalAlign="Center" Visible="false">
                    <table width="100%">
                        <tr>
                            <td colspan="2">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td class="lblLeft">
                                <%--   Page Size:
                                                <asp:DropDownList ID="cboSummary1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboSummary1_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True">10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>100</asp:ListItem>
                                                    <asp:ListItem>250</asp:ListItem>
                                                </asp:DropDownList>--%>
                            </td>
                            <td class="lblRight">
                                <asp:Label ID="lblSummary1" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <asp:GridView ID="grdSummary1" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                        Font-Size="X-Small" CssClass="mGrid" HorizontalAlign="Center">
                        <AlternatingRowStyle CssClass="alt" />
                        <PagerStyle CssClass="pgr" />
                        <Columns>
                            <asp:BoundField DataField="AlertReasonDescription" HeaderText="Description" />
                            <asp:BoundField DataField="AlertCount" DataFormatString="{0:N0}" HeaderText="Alert Count">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="AlertAmount" DataFormatString="{0:C}" HeaderText="Alert Amount">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                        </Columns>
                        <FooterStyle CssClass="footer" />
                    </asp:GridView>
                    <%-- <table width="100%">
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

                <asp:Panel ID="pnlNoRecords1" runat="server" Height="" Width="">
                    No Records Found...
                    <br />
                </asp:Panel>
            </fieldset>
        </div>
        <%--   </Template>
                </ig:ContentTabItem>
            </Tabs>
        </ig:WebTab>--%>
    </div>
</asp:Content>
