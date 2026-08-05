<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmBatchDepositDetails" Title="Batch Deposit Details" CodeBehind="frmBatchDepositDetails.aspx.cs"  %>


<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Batch Deposit Details</div>
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
                <tr>
                    <th class="lblEdit">
                        Report Date From:</th>
                    <td>
                        <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date"
                            Width="130px" Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
                <tr>
                    <th class="lblEdit">
                        Report Date To:</th>
                    <td>
                        <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="To Date"
                            Width="130px" Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
            </table>
            <br />
            <div class="pagefooter">
                <table width="100%">
                    <tr>
                        <td style="width: 43%">
                            <center>
                                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                                <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                            </center>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlBatchDepositDetails" runat="server" Visible="false">
            <fieldset>
                <legend>Batch Deposit Details</legend>
                <table cellpadding="2" cellspacing="1" width="100%">
                    <tr>
                        <td class="lblRight">
                            Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                        </td>
                    </tr> 
                    <tr>
                        <td>
                            <%--OnPageIndexChanging="grdBatchDepositDetails_PageIndexChanging" --%>
                            <asp:GridView ID="grdBatchDepositDetails" runat="server" AutoGenerateColumns="False" 
                                CssClass="mGrid" DataSourceID="odsBatchDepositDetails" AllowSorting="True" CellPadding="3" 
                                Font-Size="X-Small" AllowPaging="True" OnPageIndexChanging="grdBatchDepositDetails_PageIndexChanging"
                                OnRowDataBound="grdBatchDepositDetails_RowDataBound" ShowFooter="True" 
                                Font-Names="Verdana" GridLines="Vertical" >
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <FooterStyle CssClass="footer" />                 
                                <PagerSettings FirstPageText="&#171;" LastPageText="&#187;" Mode="NumericFirstLast" />
                                <HeaderStyle HorizontalAlign="left" />
                                <Columns>
                                    <asp:BoundField DataField="ReportDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Date" />
                                    <asp:BoundField DataField="MaskedAccountNumber" HeaderText="Account Number" />
                                    <asp:BoundField DataField="RoutingNumber" HeaderText="Routing Number" />
                                    <asp:BoundField DataField="Transaction" HeaderText="Transaction" />
                                    <asp:BoundField DataField="SubmittedAmount" HeaderText="Batch Totals" DataFormatString="{0:C}" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Discount" HeaderText="Discount" DataFormatString="{0:C}" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="AdjustmentAmount" HeaderText="Adjustments" DataFormatString="{0:C}" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ReservesAmount" HeaderText="Reserve Amount" DataFormatString="{0:C}" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="DepositAmount" HeaderText="Total Funded" DataFormatString="{0:C}" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                </Columns> 
                            </asp:GridView>
                            <asp:ObjectDataSource ID="odsBatchDepositDetails" runat="server" SelectMethod="GetDepositDetailsPaging"
                                SelectCountMethod="GetDepositDetailsPagingCount" EnablePaging="True" MaximumRowsParameterName="PageSize" 
                                StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                                OnSelecting="odsBatchDepositDetails_Selecting" TypeName="DataGridPaging">
                                <SelectParameters>
                                    <asp:Parameter Name="prms" Type="Object" />
                                    <asp:Parameter Name="PageSize" Type="Int32" />
                                    <asp:Parameter Name="CurrentPage" Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="bucketfooter">
                                <uc24:wucExportBar runat="server" ID="ExportBatchDepositDetailsReport" RangeVisible="true" PageSizeVisible="true" PageSizeSelectedIndex="1" />                               
                            </div>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="">
            No Records Found...
        </asp:Panel>
        <br />
    </div>
</asp:Content>
