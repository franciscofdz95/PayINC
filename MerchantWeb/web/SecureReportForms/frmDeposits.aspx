<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmDeposits" Title="Deposits" Codebehind="frmDeposits.aspx.cs" %>

<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Batch Deposits</div>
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
        <asp:Panel ID="pnlAchDeposit" runat="server" Visible="false">
            <fieldset style="width: 260px;">
                <legend>Batch Deposits</legend>
                <table>
                    <tr>
                        <td class="lblRight">
                            <asp:Label ID="lblRecordCount" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="grdAchDeposit" runat="server" AutoGenerateColumns="False" CellPadding="3"
                                GridLines="Vertical" ShowFooter="True" CssClass="mGrid" Font-Names="Verdana"
                                Font-Size="X-Small" OnRowDataBound="grdAchDeposit_RowDataBound">
                                <FooterStyle CssClass="footer" />
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <Columns>
                                    <asp:BoundField DataField="ReportDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Report Date" />
                                    <asp:BoundField DataField="TransType" HeaderText="Trans Type" />
                                    <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="bucketfooter">
                                <uc24:wucExportBar runat="server" ID="ExportAdjustmentDay" />
                                <%--<table width="100%">
                                    <tr>
                                        <td align="left">
                                            <asp:LinkButton ID="btnExpExcelAdjustmentDay" runat="server" OnClick="btnExpExcelAdjustmentDay_Click">
                                                <span style="height: 25px; vertical-align: middle;">
                                                    <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                        Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                </table>--%>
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
    <div style="font-size: 9px; padding-bottom: 0px; border-top: 1px solid #e8e8e8;" runat="server" id="divNote">
        &nbsp;&nbsp;<b>Note: ACH deposit totals do not include AMEX. Please contact AMEX at
            800-528-5200 for deposit details.</b>
    </div>
</asp:Content>
