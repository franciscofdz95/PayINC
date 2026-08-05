<%@ Page Language="C#" AutoEventWireup="true"
    Title="Batch Summary" Inherits="web_SecureHomeForms_BatchSummary" MasterPageFile="~/MasterPageReport.master" CodeBehind="frmBatchSummary.aspx.cs" %>

<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page">
        <uc1:BreadCrumb ID="bcBreadCrumbs" runat="server" />
    </div>
    <div class="pageheader">
        Batch Summary
    </div>
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table cellpadding="2" cellspacing="2" border="0" style="text-align: left;">
                <tr>
                    <th class="lblEdit">Report Date From:</th>
                    <td>
                        <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date"
                            Width="130px" Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
                <tr>
                    <th class="lblEdit">Report Date To:</th>
                    <td>
                        <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="To Date"
                            Width="130px" Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
                <tr>
                    <th class="lblEdit">Batch Number:</th>
                    <td>
                        <asp:TextBox ID="txtBatchNumber" runat="server" MaxLength="10" Width="125px"></asp:TextBox>
                        <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="txtBatchNumber"
                            Display="dynamic" Text="Invalid Batch" ErrorMessage="Invalid Batch" MaximumValue="2147483647"
                            MinimumValue="1" Type="Integer"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <th class="lblEdit"></th>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click"
                            PostBackUrl="~/web/SecureReportForms/frmBatchSummary.aspx?fd=0&td=0&batch=0" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlBatchSummary" runat="server" Visible="False">
            <fieldset>
                <legend>Batch Results</legend>
                <table cellpadding="2" cellspacing="1" width="100%">
                    <tr>
                        <td align="left">Page Size:
                            <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                <asp:ListItem>10</asp:ListItem>
                                <asp:ListItem>15</asp:ListItem>
                                <asp:ListItem>20</asp:ListItem>
                                <asp:ListItem>25</asp:ListItem>
                                <asp:ListItem Selected="True">50</asp:ListItem>
                                <asp:ListItem>100</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="lblRight">
                            Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label></td>
                    </tr>
                </table>
                <asp:GridView ID="grdCCBatchSummary" runat="server" AutoGenerateColumns="False" Font-Names="Verdana" OnRowCreated="GridView1_RowCreated"
                    Font-Size="X-Small" CellPadding="3" ShowFooter="True" AllowPaging="True" OnPageIndexChanging="grdCCBatchSummary_PageIndexChanging"
                    OnRowDataBound="grdCCBatchSummary_RowDataBound" CssClass="mGrid"
                    DataSourceID="odsChargeBack" AllowSorting="True">
                    <PagerStyle CssClass="pgr" />
                    <HeaderStyle CssClass="header" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                    <Columns>
                        <asp:HyperLinkField DataTextField="ReportDate" DataTextFormatString="{0:MM/dd/yyyy}"
                            HeaderText="Report Date" SortExpression="ReportDate" />
                        <asp:HyperLinkField DataTextField="BatchNumber" HeaderText="Batch Number" SortExpression="BatchNumber" />
                        <asp:BoundField DataField="SalesCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SalesAmount" DataFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CreditCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CreditAmount" DataFormatString="{0:C}" HeaderText="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BatchCount" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Amount" DataFormatString="{0:C}" HeaderText="Amount" HtmlEncode="False" SortExpression="Amount">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                    </Columns>
                </asp:GridView>
                <asp:ObjectDataSource ID="odsChargeBack" runat="server" SelectMethod="GetBatchSummaryPaging"
                    EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetBatchSummaryPagingCount"
                    StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                    OnSelecting="odsChargeBack_Selecting" TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>

                <div class="bucketfooter">
                    <uc24:wucExportBar runat="server" ID="ExportRetrievalsDay" RangeVisible="true" />
                    <%--<table width="100%">
                        <tr>
                        </tr>
                        <tr>
                            <td align="left" style="width: 33%;">
                                <asp:LinkButton ID="btnExpExcelRetrievalsDay" runat="server" OnClick="btnExpExcelRetrievalsDay_Click">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span> <span style="margin-left: 5px;">Save Excel</span>
                                </asp:LinkButton>&nbsp;&nbsp;
                            </td>
                            <td align="right">Export:&nbsp;</td>
                            <td align="left">
                                <asp:RadioButtonList ID="rdExport" runat="server" RepeatColumns="2">
                                    <asp:ListItem Selected="true" Value="0">Current Page</asp:ListItem>
                                    <asp:ListItem Value="1">All Pages</asp:ListItem>
                                </asp:RadioButtonList></td>
                        </tr>
                    </table>--%>
                </div>


            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="false">
            No Records Found...
        </asp:Panel>
    </div>
</asp:Content>
