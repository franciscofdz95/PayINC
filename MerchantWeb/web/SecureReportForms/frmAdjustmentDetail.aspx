<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true"
    Inherits="web_SecureHomeForms_frmAdjustmentDetail" Title="Adjustment Details"
    CodeBehind="frmAdjustmentDetail.aspx.cs" %>

<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page">
        <uc1:BreadCrumb ID="bcBreadCrumbs" runat="server" />
    </div>
    <div class="pageheader">
        Adjustment Details
    </div>
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="95%">
            <table width="100%">
                <tr>
                    <td valign="top">
                        <table>
                            <tr>
                                <th class="lblEdit">
                                    Report Date From:
                                </th>
                                <td>
                                    <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Report Date To:
                                </th>
                                <td>
                                    <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="To Date" Width="130px" Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <th>
                                </th>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_CLick"
                                        PostBackUrl="~/web/SecureReportForms/frmAdjustmentDetail.aspx?ct=0&dt=0&rd=0" />&nbsp;
                                    <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" style="width: 50%; text-align: left;">
                        <fieldset style="vertical-align: top;">
                            <legend>Advanced Options</legend>
                            <asp:Panel ID="Panel1" runat="server">
                                <table>
                                    <tr>
                                        <th class="lblEdit">
                                            Amount:
                                        </th>
                                        <td>
                                            <ig:WebCurrencyEditor ID="wceAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                                Width="125px">
                                            </ig:WebCurrencyEditor>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            Net Amount:
                                        </th>
                                        <td>
                                            <ig:WebCurrencyEditor ID="wceNetAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                                Width="125px">
                                            </ig:WebCurrencyEditor>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            ARN (Reference Number):
                                        </th>
                                        <td>
                                            <asp:TextBox ID="ReferenceNumber" runat="server" Width="125px"></asp:TextBox>
                                        </td>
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
            <fieldset style="width: 730px;">
                <legend>Detail Results</legend>
                <table>
                    <tr>
                        <td class="lblRight">
                            Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="grdCCAdjustmentDetail" runat="server" AutoGenerateColumns="False"
                                OnRowCommand="grdCCAdjustmentDetail_RowCommand" DataSourceID="odsAdjustment"
                                DataKeyNames="AdjustmentType,Merchant,CardNo,BatchLocation" CellPadding="3" OnSorting="grdCCAdjustmentDetail_Sorting"
                                ShowFooter="True" OnRowDataBound="grdCCAdjustmentDetail_RowDataBound" AllowPaging="true"
                                AllowSorting="true" OnPageIndexChanging="grdCCAdjustmentDetail_PageIndexChanging"
                                Font-Names="Verdana" Font-Size="X-Small" CssClass="mGrid" Width="708px">
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <FooterStyle CssClass="footer" />
                                <PagerSettings Mode="NumericFirstLast" PageButtonCount="10" FirstPageText="�" LastPageText="�" />
                                <Columns>
                                    <asp:BoundField DataField="ReportDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Report Date" SortExpression="ReportDate" />
                                    <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" SortExpression="Amount"
                                        HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ReturnAmount" HeaderText="Return Amt" DataFormatString="{0:C}"
                                        SortExpression="ReturnAmount" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="PaymentsAmount" HeaderText="Payment Amt" DataFormatString="{0:C}"
                                        SortExpression="PaymentsAmount" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="PrepaidDiscount" HeaderText="Prepaid Discount" DataFormatString="{0:C}"
                                        SortExpression="PrepaidDiscount" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="DiscountAmount" HeaderText="Discount Amt" DataFormatString="{0:C}"
                                        SortExpression="DiscountAmount" HtmlEncode="False">
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Net Amount" SortExpression="NetAmount" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="btnAmount" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="AdjustmentType" Visible="false"></asp:BoundField>
                                    <asp:BoundField DataField="Merchant" Visible="False"></asp:BoundField>
                                    <asp:BoundField DataField="CardNo" Visible="False"></asp:BoundField>
                                    <asp:BoundField DataField="BatchLocation" Visible="False"></asp:BoundField>
                                    <asp:BoundField DataField="ReferenceID" HeaderText="Reference Number" ></asp:BoundField>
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
                                            Export:&nbsp;
                                        </td>
                                        <td align="left">
                                            <asp:RadioButtonList ID="rdExport" runat="server" RepeatColumns="2">
                                                <asp:ListItem Selected="true" Value="0">Current Page</asp:ListItem>
                                                <asp:ListItem Value="1">All Pages</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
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
                <asp:ObjectDataSource ID="odsAdjustment" runat="server" SelectMethod="GetAdjustmentDetailPaging"
                    EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetAdjustmentDetailPagingCount"
                    StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                    OnSelecting="odsAdjustment_Selecting" TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <ig:WebDialogWindow ID="window2" runat="server" Height="340px" Width="400px" Modal="True"
                    InitialLocation="Centered">
                    <ContentPane>
                        <Template>
                            <fieldset class="dialog">
                                <legend>Adjustment Amount Details</legend>
                                <table cellpadding="2" cellspacing="2" align="center" width="60%">
                                    <tr>
                                        <td class="lblRight" width="50%">
                                            Adjustment Date:
                                        </td>
                                        <td width="50%" class="lblLeft">
                                            <asp:Label ID="lblDate" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Adjustment Type:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblAdjType" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Merchant Type:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblMerType" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Card Number:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblCardNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Reference Number:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblReferenceNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Adjustment Amount:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblAmount" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Return Amount:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblRetAmount" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Payment Amount:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblPayAmount" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Prepaid Discount:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblDiscount" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Discount Amount:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblDisAmount" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Net Amount:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblNetAmount" runat="server"></asp:Label>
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
                <asp:GridView ID="grdCCAdjustmentMTD" runat="server" AutoGenerateColumns="False"
                    Font-Names="Verdana" Font-Size="X-Small" CssClass="mGrid" CellPadding="3" ShowFooter="True"
                    OnRowDataBound="grdCCAdjustmentMTD_RowDataBound">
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
                        <uc24:wucExportBar runat="server" ID="ExportAdjustmentMTD"/>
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
                <asp:GridView ID="grdCCAdjustmentYTD" runat="server" AutoGenerateColumns="False"
                    Font-Names="Verdana" Font-Size="X-Small" CssClass="mGrid" CellPadding="3" ShowFooter="True"
                    OnRowDataBound="grdCCAdjustmentYTD_RowDataBound">
                    <FooterStyle CssClass="footer" />
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
                    <Columns>
                        <asp:HyperLinkField DataTextField="Month" HeaderText="Month" />
                        <asp:BoundField DataField="Count" HeaderText="Count">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="NetAmount" HeaderText="Net Amount" DataFormatString="{0:C}"
                            HtmlEncode="False">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                    </Columns>
                </asp:GridView>
                <div class="bucketfooter">
                    <div class="bucketfooterleft">
                        <uc24:wucExportBar runat="server" ID="ExportAdjustmentYTD"/>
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
</asp:Content>
