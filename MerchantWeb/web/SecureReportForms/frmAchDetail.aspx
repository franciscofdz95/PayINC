<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmAchDetail" Title="ACH Details" Codebehind="frmAchDetail.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Label ID="lblMessage" runat="server" ForeColor="red" Text="&nbsp;&nbsp;Please contact your Account Representative to sign-up for an ACH Account and to start processing today!"
        Visible="false" />
    <asp:Panel ID="pnlAchDetailSearch" runat="server" Visible="true">
        <div class="page">
            <uc1:BreadCrumb ID="bcBreadCrumbs" runat="server" />
        </div>
        <div class="pageheader">
            ACH Details
        </div>
        <div style="padding-left: 8px;">
            <asp:Panel ID="pnlDetail" runat="server" Width="100%">
                <table width="100%">
                    <tr>
                        <td valign="top">
                            <table cellpadding="2" cellspacing="2" style="text-align: left">
                                <tr>
                                    <th class="lblEdit">
                                        Report Date From:</th>
                                    <td>
                                        <ig:WebDatePicker ID="wdcFromDate" runat="server"  ToolTip="From Date"
                                            Width="130px" Nullable="False">
                                        </ig:WebDatePicker>
                                    </td>
                                </tr>
                                <tr>
                                    <th class="lblEdit">
                                        Report Date To:</th>
                                    <td>
                                        <ig:WebDatePicker ID="wdcToDate" runat="server"  ToolTip="To Date"
                                            Width="130px" Nullable="False">
                                        </ig:WebDatePicker>
                                    </td>
                                </tr>
                                <tr>
                                    <th class="lblEdit">
                                        Amount:</th>
                                    <td>
                                        <ig:WebCurrencyEditor ID="wceAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                            MinValue="0.01" Width="125px">
                                        </ig:WebCurrencyEditor>
                                    </td>
                                </tr>
                                <tr>
                                    <th class="lblEdit">
                                    </th>
                                    <td>
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" PostBackUrl="~/web/SecureReportForms/frmACHDetail.aspx?ct=0&dt=0&rd=0"
                                            OnClick="btnSearch_Click" />&nbsp;
                                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td valign="top" style="width: 50%; text-align: left;">
                            <fieldset>
                                <legend>Advanced Options</legend>
                                <asp:Panel ID="Panel1" runat="server" Height="100px">
                                    <table>
                                        <tr>
                                            <th class="lblEdit">
                                                Account Name:</th>
                                            <td>
                                                <asp:TextBox ID="txtAccountName" runat="server" MaxLength="23" Width="125px"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <th class="lblEdit">
                                                Account Number:</th>
                                            <td>
                                                <asp:TextBox ID="txtAccountNumber" runat="server" MaxLength="18" Width="125px"></asp:TextBox></td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </fieldset>
                        </td>
                    </tr>
                </table>
                <br />
            </asp:Panel>
            <h5 class="heading">
                <asp:Label ID="lblReportType" runat="server"></asp:Label></h5>
            <asp:Panel ID="pnlAdjustmentDay" runat="server" Visible="False">
                <fieldset>
                    <legend>Detail Results</legend>
                    <table width="100%">
                        <tr>
                            <td class="lblRight">
                                Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="grdACHDetail" runat="server" AutoGenerateColumns="False" CellPadding="3"
                                    GridLines="Vertical" ShowFooter="True" OnRowDataBound="grdACHDetail_RowDataBound"
                                    OnRowCommand="grdACHDetail_RowCommand" CssClass="mGrid" AllowPaging="true" AllowSorting="true"
                                    OnPageIndexChanging="grdACHDetail_PageIndexChanging" OnSorting="grdACHDetail_Sorting"
                                    DataSourceID="odsAchDetail">
                                    <FooterStyle CssClass="footer" />
                                    <PagerStyle CssClass="pgr" />
                                    <AlternatingRowStyle CssClass="alt" />
                                    <PagerSettings Mode="NumericFirstLast" PageButtonCount="10" FirstPageText="�" LastPageText="�" />
                                    <Columns>
                                        <asp:BoundField DataField="ReportDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                            HeaderText="Report Date" SortExpression="ReportDate" />
                                        <asp:BoundField DataField="BatchID" HeaderText="Batch No" HtmlEncode="False" SortExpression="BatchID">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PaymentType" HeaderText="Type" HtmlEncode="False"></asp:BoundField>
                                        <asp:BoundField DataField="TransID" HeaderText="TransID" HtmlEncode="False" SortExpression="TransID">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="TransRoute" HeaderText="ABA" HtmlEncode="False" SortExpression="TransRoute">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="AccountNo" HeaderText="Account No" HtmlEncode="False"
                                            SortExpression="AccountNo"></asp:BoundField>
                                        <asp:BoundField DataField="NameOnAccount" HeaderText="Account Name" HtmlEncode="False"
                                            SortExpression="NameOnAccount"></asp:BoundField>
                                        <asp:BoundField DataField="Description" HeaderText="Description" HtmlEncode="False"
                                            SortExpression="Description"></asp:BoundField>
                                        <asp:BoundField DataField="RefID" HeaderText="Ref No" HtmlEncode="False" SortExpression="RefID">
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Amount" SortExpression="Amount" ItemStyle-HorizontalAlign="right">
                                            <ItemTemplate>
                                                <%--<asp:LinkButton ID="btnAmount" runat="server" CausesValidation="false" CommandName="Amount"></asp:LinkButton>--%>
                                                <asp:Label ID="btnAmount" runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div class="bucketfooter">
                                    <uc24:wucExportBar runat="server" ID="ExportAdjustmentDay" RangeVisible="true" PageSizeVisible="true" />
                                    <%--<table width="100%">
                                        <tr>
                                            <td align="left" style="width: 33%;">
                                                <asp:LinkButton ID="btnExpExcelAdjustmentDay" runat="server" OnClick="btnExpExcelAdjustmentDay_Click">
                                                    <span style="height: 25px; vertical-align: middle;">
                                                        <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            </td>
                                            <td align="right">
                                                Export:&nbsp;</td>
                                            <td align="left">
                                                <asp:RadioButtonList ID="rdExport" runat="server" RepeatColumns="2">
                                                    <asp:ListItem Selected="true" Value="0">Current Page</asp:ListItem>
                                                    <asp:ListItem Value="1">All Pages</asp:ListItem>
                                                </asp:RadioButtonList></td>
                                            <td style="width: 33%;" align="right">
                                                Page Size:
                                                <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True">10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>20</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>100</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>--%>
                                </div>
                            </td>
                        </tr>
                    </table>
                    <asp:ObjectDataSource ID="odsAchDetail" runat="server" SelectMethod="GetACHDetailPaging"
                        EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetACHDetailPagingCount"
                        StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                        OnSelecting="odsAchDetail_Selecting" TypeName="DataGridPaging">
                        <SelectParameters>
                            <asp:Parameter Name="prms" Type="Object" />
                            <asp:Parameter Name="PageSize" Type="Int32" />
                            <asp:Parameter Name="CurrentPage" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <ig:WebDialogWindow ID="window2" runat="server" Height="240px" Width="400px" Modal="True"
                        InitialLocation="Centered">
                        <ContentPane>
                            <Template>
                                <fieldset class="dialog">
                                    <legend>ACH Amount Details</legend>
                                    <br />
                                    <table cellpadding="2" cellspacing="2" align="center" width="60%">
                                        <tr>
                                            <td class="lblRight" style="width: 50%">
                                                Transaction Date:
                                            </td>
                                            <td width="50%" class="lblLeft">
                                                <asp:Label ID="lblDate" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lblRight">
                                                Batch Number:
                                            </td>
                                            <td class="lblLeft">
                                                <asp:Label ID="lblBatch" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lblRight">
                                                Account Number:
                                            </td>
                                            <td class="lblLeft">
                                                <asp:Label ID="lblAccNumber" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lblRight">
                                                Account Name:
                                            </td>
                                            <td class="lblLeft">
                                                <asp:Label ID="lblName" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lblRight">
                                                Transaction Type:
                                            </td>
                                            <td class="lblLeft">
                                                <asp:Label ID="lblTransType" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lblRight">
                                                Transation Amount:
                                            </td>
                                            <td class="lblLeft">
                                                <asp:Label ID="lblAmount" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="Adjustment Details" CaptionAlignment="Left">
                        </Header>
                    </ig:WebDialogWindow>
                </fieldset>
            </asp:Panel>
            <asp:Panel ID="pnlAdjustmentMTD" runat="server" Visible="False">
                <fieldset style="width: 250px;">
                    <legend>Month to Date Results</legend>
                    <asp:GridView ID="grdACHMTD" runat="server" AutoGenerateColumns="False" ShowFooter="True"
                        OnRowDataBound="grdACHMTD_RowDataBound" CellPadding="3" GridLines="Vertical"
                        CssClass="mGrid" Font-Names="verdana" Font-Size="x-Small">
                        <FooterStyle CssClass="footer" />
                        <PagerStyle CssClass="pgr" />
                        <AlternatingRowStyle CssClass="alt" />
                        <Columns>
                            <asp:HyperLinkField DataTextField="ReportDate" DataTextFormatString="{0:MM/dd/yyyy}"
                                HeaderText="Report Date" />
                            <asp:BoundField DataField="Count" HeaderText="Count">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" HtmlEncode="False">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                    <div class="bucketfooter">
                        <div class="bucketfooterleft">
                            <uc24:wucExportBar runat="server" ID="ExportAdjustmentMTD" />
                            <%--<asp:LinkButton ID="btnExpExcelAdjustmentMTD" runat="server" OnClick="btnExpExcelAdjustmentMTD_Click">
                                <span style="height: 25px; vertical-align: middle;">
                                    <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                        Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                        </div>
                    </div>
                </fieldset>
            </asp:Panel>
            <asp:Panel ID="pnlAdjustmentYTD" runat="server" Visible="False">
                <fieldset style="width: 250px;">
                    <legend>Year To Date Results</legend>
                    <asp:GridView ID="grdACHYTD" runat="server" AutoGenerateColumns="False" ShowFooter="True"
                        OnRowDataBound="grdACHYTD_RowDataBound" CellPadding="3" GridLines="Vertical"
                        CssClass="mGrid" Font-Names="verdana" Font-Size="x-Small">
                        <FooterStyle CssClass="footer" />
                        <PagerStyle CssClass="pgr" />
                        <AlternatingRowStyle CssClass="alt" />
                        <Columns>
                            <asp:HyperLinkField DataTextField="Month" HeaderText="Month" />
                            <asp:BoundField DataField="Count" HeaderText="Count">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="NetAmount" HeaderText="NetAmount" DataFormatString="{0:C}"
                                HtmlEncode="False">
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                    <div class="bucketfooter">
                        <div class="bucketfooterleft">
                            <uc24:wucExportBar runat="server" ID="ExportAdjustmentYTD" />
                            <%--<asp:LinkButton ID="btnExpExcelAdjustmentYTD" runat="server" OnClick="btnExpExcelAdjustmentYTD_Click">
                                <span style="height: 25px; vertical-align: middle;">
                                    <asp:Image ID="Image3" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                        Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                        </div>
                    </div>
                </fieldset>
            </asp:Panel>
            <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="false">
                No Records Found...
            </asp:Panel>
        </div>
    </asp:Panel>
</asp:Content>
