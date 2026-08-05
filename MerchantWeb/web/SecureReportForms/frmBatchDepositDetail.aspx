<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmBatchDepositDetail" Title="Transaction Details" Codebehind="frmBatchDepositDetail.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page">
        <uc1:BreadCrumb ID="bcBreadCrumbs" runat="server" />
    </div>
    <div class="pageheader">
        Transaction Details
    </div>
    <div style="padding-left: 8px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
                <tr>
                    <td valign="top">
                        <table style="text-align: left;">
                            <tr>
                                <th class="lblEdit">
                                    Search Date Type:</th>
                                <td>
                                    <asp:DropDownList runat="server" ID="ddlDateSearchBy" Width="130px">
                                        <asp:ListItem Value="ReportDate">Report Date</asp:ListItem>
                                        <asp:ListItem Value="TransactionDate">Transaction Date</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Report Date From:</th>
                                <td>
                                    <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False" DisplayModeFormat="g" EditModeFormat="g" >
                                    </ig:WebDatePicker>
                                    <%--<ig:WebDateTimeEditor ID="wdcFromDate" runat="server" ToolTip="From Date" Width="125px"
                                        Nullable="false" DisplayModeFormat="g" EditModeFormat="g">
                                    </ig:WebDateTimeEditor>--%>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Report Date To:</th>
                                <td>
                                   <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="To Date" Width="130px" Nullable="False" DisplayModeFormat="g" EditModeFormat="g">
                                    </ig:WebDatePicker>
                                     <%--<ig:WebDateTimeEditor ID="wdcToDate" runat="server" ToolTip="To Date" Width="125px"
                                        Nullable="false" DisplayModeFormat="g" EditModeFormat="g">
                                    </ig:WebDateTimeEditor>--%>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Card Type:</th>
                                <td>
                                    <asp:DropDownList ID="ddlCardType" runat="server" Width="130px">
                                        <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                        <asp:ListItem Value="1">Visa</asp:ListItem>
                                        <asp:ListItem Value="2">Mastercard</asp:ListItem>
                                        <asp:ListItem Value="3">American Express</asp:ListItem>
                                        <asp:ListItem Value="4">Discover/Novus</asp:ListItem>
                                        <asp:ListItem Value="5">Debit</asp:ListItem>
                                        <asp:ListItem Value="6">Diners</asp:ListItem>
                                        <asp:ListItem Value="7">JCB</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Transaction Amount:</th>
                                <td>
                                    <ig:WebCurrencyEditor ID="wceTransAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                        Width="125px">
                                    </ig:WebCurrencyEditor>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit" valign="top">
                                    Transaction Type:</th>
                                <td>
                                    <%--<asp:DropDownList ID= runat="server" Width="130px">--%>
                                    <asp:CheckBoxList runat="server" ID="ddlTransType" RepeatDirection="Horizontal" RepeatColumns="4">
                                        <asp:ListItem Value="1" Selected="true">Sale</asp:ListItem>
                                        <asp:ListItem Value="2" Selected="true">Return</asp:ListItem>
                                        <asp:ListItem Value="3" Selected="true">Authorization</asp:ListItem>
                                        <asp:ListItem Value="5" Selected="true">Void</asp:ListItem>
                                        <asp:ListItem Value="8" Selected="true">Cash</asp:ListItem>
                                        <asp:ListItem Value="7" Selected="true">Sale Void</asp:ListItem>
                                        <asp:ListItem Value="6" Selected="true">Return void</asp:ListItem>
                                    </asp:CheckBoxList>
                                    <%--</asp:DropDownList>--%>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                </th>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" PostBackUrl="~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=0&dt=0&rd=0"
                                        OnClick="btnSearch_Click" />&nbsp;
                                    <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" /></td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" style="width: 40%; text-align: left;">
                        <fieldset>
                            <legend>Advanced Options</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="100px">
                                <table>
                                    <tr>
                                        <th class="lblEdit">
                                            Authorization Code:</th>
                                        <td>
                                            <ig:WebTextEditor ID="wteAuthCode" runat="server" MaxLength="6" SelectionOnFocus="SelectAll"
                                                ToolTip="Authorization Code" Width="125px">
                                            </ig:WebTextEditor>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            Last 4 Digit of Card No:</th>
                                        <td>
                                            <asp:TextBox ID="tbxLastFour" runat="server" MaxLength="4" Width="125px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            Batch Number:</th>
                                        <td>
                                            <asp:TextBox ID="txtBatchNumber" runat="server" Width="125px" MaxLength="10"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            Device ID:</th>
                                        <td>
                                            <asp:TextBox ID="txtDeviceID" runat="server" Width="125px" MaxLength="10"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th>
                                        </th>
                                        <td>
                                            <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="txtBatchNumber"
                                                Display="dynamic" Text="Invalid Batch" ErrorMessage="Invalid Batch" MaximumValue="2147483647"
                                                MinimumValue="1" Type="Integer"></asp:RangeValidator>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <h5 class="heading">
            <asp:Label ID="lblReportType" runat="server"></asp:Label></h5>
        <asp:Panel ID="pnlBatchDepositDay" runat="server" Visible="False">
            <fieldset style="width: 730px;">
                <legend>Detail Results</legend>
                <table cellpadding="2" cellspacing="1" width="100%">
                    <tr>
                        <td class="lblRight">
                            Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label></td>
                    </tr>
                    <tr>
                        <td>                                                  
                            <asp:GridView ID="grdCCBatchDepositDetail" runat="server" AutoGenerateColumns="False"
                                OnRowCommand="grdCCBatchDepositDetail_RowCommand" OnSorting="grdCCBatchDepositDetail_Sorting"
                                CssClass="mGrid" DataSourceID="odsBatchDetails" AllowPaging="True" AllowSorting="True"
                                Font-Size="X-Small" OnPageIndexChanging="grdCCBatchDepositDetail_PageIndexChanging"
                                DataKeyNames="CardNo" OnRowDataBound="grdCCBatchDepositDetail_RowDataBound" ShowFooter="True"
                                Font-Names="Verdana">
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <FooterStyle CssClass="footer" />
                                <PagerSettings FirstPageText="&#171;" LastPageText="&#187;" Mode="NumericFirstLast" />
                                <HeaderStyle HorizontalAlign="left" />
                                <Columns>
                                    <asp:BoundField DataField="ReportDate" HtmlEncode="False"
                                        HeaderText="Report Date" SortExpression="REPORTDATE" ItemStyle-Width="60px" />
                                    <asp:BoundField DataField="TransDateTime" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}"
                                        HtmlEncode="False" HeaderText="Trans Date" SortExpression="TRANSDATETIME" ItemStyle-Width="60px" />
                                    <asp:BoundField DataField="BatchNumber" HeaderText="Batch No" SortExpression="BATCHNUMBER"
                                        ItemStyle-Width="50px" />
                                    <asp:BoundField DataField="CardType" HeaderText="Card Type" SortExpression="CARDTYPE"
                                        ItemStyle-Width="50px" />
                                    <asp:BoundField DataField="TransType" HeaderText="Trans Type" SortExpression="TRANSTYPE"
                                        ItemStyle-Width="50px" />
                                    <asp:BoundField DataField="TerminalNumber" HeaderText="DID" SortExpression="TerminalNumber"
                                        ItemStyle-Width="60px" />
                                    <asp:BoundField DataField="AuthCode" HeaderText="Auth Code" SortExpression="AUTHCODE"
                                        ItemStyle-Width="60px" />
                                    <asp:BoundField DataField="CardNumber" HeaderText="Card Number" SortExpression="CARDNUMBER"
                                        ItemStyle-Width="60px" />
                                    <asp:TemplateField HeaderText="Amount" SortExpression="TransAmount" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:Label ID="btnAmount" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CardNo" Visible="False" />
                                </Columns>
                            </asp:GridView>                                 
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="bucketfooter">
                                <uc24:wucExportBar runat="server" ID="ExportBatchDepositDay" RangeVisible="true" PageSizeVisible="true"/>
                                <%--<table width="100%">
                                    <tr>
                                        <td align="left" style="width: 43%;">
                                            <asp:LinkButton ID="btnExpExcelBatchDepositDay" runat="server" OnClick="btnExpExcelBatchDepositDay_Click">
                                                <span style="height: 25px; vertical-align: middle;">
                                                    <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                                        Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                            <asp:LinkButton ID="btnExport" runat="server" OnClick="btnExport_Click" Visible="false">
                                                <span style="height: 25px; vertical-align: middle;">
                                                    <asp:Image ID="Image5" runat="server" SkinID="SavePDF" /></span> <span style="margin-left: 5px;">
                                                        Save PDF</span></asp:LinkButton>
                                        </td>
                                        <td align="right">
                                            Export:&nbsp;</td>
                                        <td align="left">
                                            <asp:RadioButtonList ID="rdExport" runat="server" RepeatColumns="2">
                                                <asp:ListItem Selected="true" Value="0">Current Page</asp:ListItem>
                                                <asp:ListItem Value="1">All Pages</asp:ListItem>
                                            </asp:RadioButtonList></td>
                                        <td align="right" style="width: 33%;">
                                            Page Size:
                                            <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                                <asp:ListItem Selected="True">10</asp:ListItem> 
                                                <asp:ListItem>25</asp:ListItem>
                                                <asp:ListItem>50</asp:ListItem>
                                                <asp:ListItem>100</asp:ListItem>
                                                <asp:ListItem>500</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>--%>
                            </div>
                        </td>
                    </tr>
                </table>
                <asp:ObjectDataSource ID="odsBatchDetails" runat="server" SelectMethod="GetBatchDepositDetailPaging"
                    EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetBatchDepositDetailPagingCount"
                    StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                    OnSelecting="odsBatchDetails_Selecting" TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <ig:WebDialogWindow ID="window2" runat="server" Height="230px" Width="400px" Modal="True"
                    InitialLocation="Centered">
                    <ContentPane>
                        <Template>
                            <fieldset class="dialog">
                                <legend>Batch Amount Details</legend>
                                <table cellpadding="2" cellspacing="2" align="center" width="60%">
                                    <tr>
                                        <td class="lblRight" width="50%">
                                            Transaction Date:
                                        </td>
                                        <td width="50%" class="lblLeft">
                                            <asp:Label ID="lblDate" runat="server"></asp:Label>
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
                                            Batch Number:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblBatch" runat="server"></asp:Label>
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
                                            Card Type:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblCardType" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Transaction Amount:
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
        <asp:Panel ID="pnlBatchDepositMTD" runat="server" Visible="False">
            <fieldset style="width: 260px;">
                <legend>Month to Date Results</legend>
                <asp:GridView ID="grdCCBatchDepositMTD" runat="server" AutoGenerateColumns="False"
                    CssClass="mGrid" CellPadding="3" ShowFooter="True" OnRowDataBound="grdCCBatchDepositMTD_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small">
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
                    <Columns>
                        <asp:HyperLinkField DataTextField="ReportDate"
                            HeaderText="Report Date" />
                        <asp:HyperLinkField DataTextField="BatchNumber" HeaderText="Batch Number" Visible="true" />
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
                        <uc24:wucExportBar runat="server" ID="ExportBatchDepositMTD"/>
                        <%--<asp:LinkButton ID="btnExpExcelBatchDepositMTD" runat="server" OnClick="btnExpExcelBatchDepositMTD_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                    </div>
                </div>
            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlBatchDepositYTD" runat="server" Visible="False">
            <fieldset style="width: 250px;">
                <legend>Year To Date Results</legend>
                <asp:GridView ID="grdCCBatchDepositYTD" runat="server" AutoGenerateColumns="False"
                    CssClass="mGrid" CellPadding="3" ShowFooter="True" OnRowDataBound="grdCCBatchDepositYTD_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small">
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
                    <Columns>
                        <asp:HyperLinkField DataTextField="Month" HeaderText="Month" />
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
                        <uc24:wucExportBar runat="server" ID="ExportBatchDepositYTD"/>
                        <%--<asp:LinkButton ID="btnExpExcelBatchDepositYTD" runat="server" OnClick="btnExpExcelBatchDepositYTD_Click">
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
