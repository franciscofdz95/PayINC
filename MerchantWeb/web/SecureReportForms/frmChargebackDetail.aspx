<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmChargebackDetail" Title="Chargeback Details" Codebehind="frmChargebackDetail.aspx.cs" %>

<%@ Register Src="~/ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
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
    <uc2:wucMessage ID="WucMessage1" runat="server" />
    <div class="pageheader">
        Chargeback Details
    </div>
    <div class="important-message"> 
        <p style="color: red; text-align: justify">
            First Chargebacks reported may have been Pre-Resolved. <br /> These chargebacks will be presented as CB Type ‘First Chargeback (PR)’. <br />
        These cases can be included or omitted from your search results at your discretion via the “Display Pre-Resolved Cases in Search Results” search criteria below.
        </p>
        
    </div>
    <div style="padding-left: 8px; padding-bottom: 20px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table border="0" cellpadding="0" cellspacing="0" width="680px">
                <tr>
                    <td valign="top">
                        <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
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
                                <th class="lblEdit">
                                    Chargeback Type:
                                </th>
                                <td>
                                    <asp:DropDownList ID="ddlCBType" runat="server" Width="130px">
                                        <asp:ListItem Value="-1" Selected="true">All</asp:ListItem>
                                        <asp:ListItem Value="1">First Chargeback</asp:ListItem>
                                        <asp:ListItem Value="2">Second Presentment</asp:ListItem>
                                        <asp:ListItem Value="3">Arbitration Chargeback</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Transaction Type:
                                </th>
                                <td>
                                    <asp:DropDownList ID="ddlTransType" runat="server" Width="130px">
                                        <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                        <asp:ListItem Value="1">Sale (S)</asp:ListItem>
                                        <asp:ListItem Value="2">Return (R)</asp:ListItem>
                                        <asp:ListItem Value="3">Cash Advance (C)</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Card Type:
                                </th>
                                <td>
                                    <asp:DropDownList ID="ddlCardType" runat="server" Width="130px">
                                        <asp:ListItem Value="-1">All</asp:ListItem>
                                        <asp:ListItem Value="1">Visa</asp:ListItem>
                                        <asp:ListItem Value="2">Mastercard</asp:ListItem>
                                        <asp:ListItem Value="3">Amex</asp:ListItem>
                                        <asp:ListItem Value="4">Discover</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                             <tr>
                                <th class="lblEdit">
                                    Case No:
                                </th>
                                <td>
                                   <asp:TextBox ID="CaseNumber" runat="server" MaxLength="13" Width="125px"></asp:TextBox> 
                                                                      
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Amount:
                                </th>
                                <td>
                                    <ig:WebCurrencyEditor ID="wceTransAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                        MinValue="0.01" Width="125px">
                                    </ig:WebCurrencyEditor>
                                </td>
                            </tr>
                             <tr>
                                 <td>

                                 </td>
                                <td> 
                                    <b>
                                     <asp:CheckBox runat="server" ID="chkRDR"  Text="Display Pre-Resolved Cases in Search Results " TextAlign="Right"/> 
                                     </b>                                   
                                </td> 
                            </tr>
                            <tr>
                                <th>
                                </th>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" PostBackUrl="~/web/SecureReportForms/frmChargebackDetail.aspx?ct=0&dt=0&rd=0"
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
                                            Authorization Code:
                                        </th>
                                        <td>
                                            <ig:WebTextEditor ID="wteAuthCode" runat="server" MaxLength="10" SelectionOnFocus="SelectAll"
                                                ToolTip="Authorization Code" Width="125px">
                                            </ig:WebTextEditor>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            Last 4 Digit of Card No.:
                                        </th>
                                        <td>
                                            <asp:TextBox ID="tbxLastFour" runat="server" MaxLength="4" Width="125px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>                                        
                                        <th class="lblEdit">
                                           ARN (Reference Number):
                                        </th>
                                        <td>
                                             <asp:TextBox ID="ReferenceNumber" runat="server"  Width="125px" MaxLength="50"></asp:TextBox>
                                                                                        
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
        <asp:Panel ID="pnlChargebackDay" runat="server" Visible="False">
            <fieldset style="width: 730px;">
                <legend>Detail Results</legend>
                <table width="99%">
                    <tr>
                        <td class="lblRight">
                            Total Records Found: <asp:Label ID="lblRecordCount" Text="0" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="grdCCChargebackDetail" runat="server" AutoGenerateColumns="False"
                                OnSorting="grdCCChargebackDetail_Sorting" AllowPaging="True" AllowSorting="True"
                                OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                                Font-Size="X-Small" DataSourceID="odsChargeBack" DataKeyNames="CardNo" OnRowDataBound="grdCCChargebackDetail_RowDataBound"
                                OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging" ShowFooter="True">
                                <FooterStyle CssClass="footer" />
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <PagerSettings FirstPageText="&#171;" LastPageText="&#187;" Mode="NumericFirstLast" />
                                <Columns>
                                    <asp:BoundField DataField="ReportDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Report Date" SortExpression="REPORTDATE">
                                        <ItemStyle />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="TransDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Trans Date" SortExpression="TRANSDATE">
                                        <ItemStyle />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="casenumber" HeaderText="Case No" SortExpression="casenumber">
                                        <ItemStyle />
                                    </asp:BoundField>                                   
                                    <asp:BoundField DataField="AuthCode" HeaderText="Auth Code" SortExpression="AUTHCODE">
                                        <ItemStyle />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ReferenceNumber" HeaderText="ARN (Reference Number)" SortExpression="ReferenceNumber">
                                        <ItemStyle /> 
                                    </asp:BoundField>                                    
                                    <asp:BoundField DataField="CardType" HeaderText="Card Type" Visible="false" SortExpression="CARDTYPE">
                                        <ItemStyle />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="CBTransTypeName" HeaderText="Trans Type" SortExpression="CBTransTypeName">
                                        <ItemStyle />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="CBReasonCodeName" HeaderText="Reason" SortExpression="CBREASONCODENAME">
                                        <ItemStyle CssClass="togglehidefields" Width="45px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="CBTypeDescription" HeaderText="CB Type" SortExpression="CBTYPEDESCRIPTION">
                                        <ItemStyle />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Card No" SortExpression="CARDNUMBER">
                                        <ItemTemplate>
                                            <asp:Literal ID="litCard" runat="server"></asp:Literal><asp:Label ID="lblCardNumber"
                                                runat="server" Text='<%# Bind("CardNumber") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="80px" CssClass="togglehidefields" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Card No" DataField="CardNumber" Visible="False">
                                        <ItemStyle CssClass="togglehiddenfields" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Amount" SortExpression="CBAmount">
                                        <ItemTemplate>
                                            <asp:Label ID="btnAmount" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="CBReasonCodeDesc" DataField="CBReasonCodeDesc" Visible="False">
                                        <ItemStyle CssClass="togglehiddenfields" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Reason" DataField="CBReasonCode" Visible="False">
                                        <ItemStyle CssClass="togglehiddenfields" />
                                    </asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="bucketfooter">
                                <uc24:wucExportBar runat="server" ID="ExportChargebackDay" RangeVisible="true" PageSizeVisible="true" />
                                <%--<table width="100%">
                                    <tr>
                                        <td align="left" style="width: 33%">                                            
                                            <asp:LinkButton ID="btnExpExcelChargebackDay" runat="server" OnClick="btnExpExcelChargebackDay_Click">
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
                                        <td align="right" style="width: 33%">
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
                <asp:ObjectDataSource ID="odsChargeBack" runat="server" SelectMethod="GetChargebackDetailPaging"
                    EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetChargebackDetailPagingCount"
                    StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                    OnSelecting="odsChargeBack_Selecting" TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <ig:WebDialogWindow ID="window2" runat="server" Height="260px" Width="430px" Modal="True"
                    InitialLocation="Centered">
                    <ContentPane>
                        <Template>
                            <fieldset class="dialog">
                                <legend>Chargeback Amount Details</legend>
                                <br />
                                <table cellpadding="2" cellspacing="2" align="center" width="60%">
                                    <tr>
                                        <td class="lblRight" style="width: 50%">
                                            Chargeback Date:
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
                                            Case Number:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblCaseNumber" runat="server"></asp:Label>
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
                                            Card Number:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblCardNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Chargeback Type:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblChargebackType" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Chargeback Amount:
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
        <asp:Panel ID="pnlChargebackMTD" runat="server" Visible="False">
            <fieldset style="width: 260px;">
                <legend>Month to Date Results</legend>
                <asp:GridView ID="grdCCChargebackMTD" runat="server" AutoGenerateColumns="False"
                    CssClass="mGrid" CellPadding="3" ShowFooter="True" OnRowDataBound="grdCCChargebackMTD_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small">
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
                        <uc24:wucExportBar runat="server" ID="ExportChargebackMTD"/>
                        <%--<asp:LinkButton ID="btnExpExcelChargebackMTD" runat="server" OnClick="btnExpExcelChargebackMTD_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                    </div>
                </div>
            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlChargebackYTD" runat="server" Visible="False">
            <fieldset style="width: 250px;">
                <legend>Year To Date Results</legend>
                <asp:GridView ID="grdCCChargebackYTD" runat="server" AutoGenerateColumns="False"
                    CssClass="mGrid" CellPadding="3" ShowFooter="True" OnRowDataBound="grdCCChargebackYTD_RowDataBound"
                    Font-Names="Verdana" Font-Size="X-Small">
                    <FooterStyle CssClass="footer" />
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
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
                        <uc24:wucExportBar runat="server" ID="ExportChargebackYTD"/>
                        <%--<asp:LinkButton ID="btnExpExcelChargebackYTD" runat="server" OnClick="btnExpExcelChargebackYTD_Click">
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
