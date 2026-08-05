<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmRetrivalDetail" Title="Retrieval Details" Codebehind="frmRetrievalDetail.aspx.cs" %>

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
        Retrieval Details
    </div>
    <div style="padding-left: 8px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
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
                                    Card Type:
                                </th>
                                <td>
                                    <asp:DropDownList ID="ddlCardType" runat="server" Width="130px">
                                        <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                        <asp:ListItem Value="1">Visa</asp:ListItem>
                                        <asp:ListItem Value="2">Mastercard</asp:ListItem>
                                        <asp:ListItem Value="3">Amex</asp:ListItem>
                                        <asp:ListItem Value="4">Discover/Novus</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Transaction Amount:
                                </th>
                                <td>
                                    <ig:WebCurrencyEditor ID="wceTransAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                        MinValue="0.01" Width="125px">
                                    </ig:WebCurrencyEditor>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                </th>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" PostBackUrl="~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=0&dt=0&rd=0"
                                        OnClick="btnSearch_Click" />&nbsp;
                                    <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" style="width: 50%; text-align: left;">
                        <fieldset>
                            <legend>Advanced Options</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="90px">
                                <table>
                                    <tr>
                                        <th class="lblEdit">
                                            Last 4 Digit of Card No:
                                        </th>
                                        <td>
                                            <asp:TextBox ID="tbxLastFour" runat="server" MaxLength="4" Width="125px"></asp:TextBox>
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
        <br />
        <h5 class="heading">
            <asp:Label ID="lblReportType" runat="server"></asp:Label></h5>
        <asp:Panel ID="pnlRetrievalDay" runat="server" Visible="False">
            <fieldset>
                <legend>Detail Results</legend>
                <table width="100%">
                    <tr>
                        <td class="lblRight">
                            Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="grdCCRetrievalDetail" runat="server" AutoGenerateColumns="False"
                                AllowPaging="true" AllowSorting="true" OnSorting="grdCCRetrievalDetail_Sorting"
                                OnRowCommand="grdCCRetrievalDetail_RowCommand" ShowFooter="True" CssClass="mGrid"
                                DataSourceID="odsRetrieval" Font-Names="Verdana" Font-Size="x-small" CellPadding="3"
                                DataKeyNames="CardNo" OnRowDataBound="grdCCRetrievalDetail_RowDataBound" OnPageIndexChanging="grdCCRetrievalDetail_PageIndexChanging">
                                <FooterStyle CssClass="footer" />
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                <Columns>
                                    <asp:BoundField DataField="ReportDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Report Date" SortExpression="REPORTDATE" />
                                    <asp:BoundField DataField="TransDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Trans Date" SortExpression="TRANSDATE" />
                                    <asp:BoundField DataField="PostStatementDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Post Date" SortExpression="POSTSTATEMENTDATE" />
                                    <asp:BoundField DataField="RequestID" HeaderText="Request ID" SortExpression="REQUESTID" />
                                    <asp:BoundField DataField="RequestType" HeaderText="Request Type" SortExpression="REQUESTTYPE" />
                                    <asp:BoundField DataField="CardType" HeaderText="Card Type" SortExpression="CARDTYPE" />
                                    <asp:BoundField DataField="CardNumber" HeaderText="Card Number" SortExpression="CARDNUMBER" />
                                    <asp:TemplateField HeaderText="Amount" SortExpression="Amount" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="btnAmount" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CardNo" Visible="False"></asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="bucketfooter">
                                <uc24:wucExportBar runat="server" ID="ExportRetrievalsDay" RangeVisible="true" PageSizeVisible="true" />
                                <%--<table width="100%">
                                    <tr>
                                        <td align="left" style="width: 33%;">                                            
                                            <asp:LinkButton ID="btnExpExcelRetrievalsDay" runat="server" OnClick="btnExpExcelRetrievalsDay_Click">
                                                <span style="height: 25px; vertical-align: middle;">
                                                    <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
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
                <asp:ObjectDataSource ID="odsRetrieval" runat="server" SelectCountMethod="GetRetrievalDetailPagingCount"
                    SelectMethod="GetRetrievalDetailPaging" OldValuesParameterFormatString="original_{0}"
                    EnablePaging="true" MaximumRowsParameterName="PageSize" StartRowIndexParameterName="CurrentPage"
                    TypeName="DataGridPaging" OnSelecting="odsRetrieval_Selecting">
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
                                <legend>Retrieval Amount Details</legend>
                                <table cellpadding="2" cellspacing="2" align="center" width="60%">
                                    <tr>
                                        <td class="lblRight" width="50%">
                                            Retrieval Date:
                                        </td>
                                        <td width="50%" class="lblLeft">
                                            <asp:Label ID="lblDate" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Post Date:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblPDate" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblRight">
                                            Request Type:
                                        </td>
                                        <td class="lblLeft">
                                            <asp:Label ID="lblReqType" runat="server"></asp:Label>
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
                                            Retrieval Amount:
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
        <asp:Panel ID="pnlRetrievalMTD" runat="server" Visible="False">
            <fieldset style="width: 260px;">
                <legend>Month to Date Results</legend>
                <asp:GridView ID="grdCCRetrievalMTD" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                    Font-Size="X-Small" ShowFooter="True" OnRowDataBound="grdCCRetrievalMTD_RowDataBound"
                    CssClass="mGrid">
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
                        <uc24:wucExportBar runat="server" ID="ExportRetrievalsMTD"/>
                        <%--<asp:LinkButton ID="btnExpExcelRetrievalsMTD" runat="server" OnClick="btnExpExcelRetrievalsMTD_Click">
                            <span style="height: 25px; vertical-align: middle;">
                                <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                    Excel</span></asp:LinkButton>&nbsp;&nbsp;--%>
                    </div>
                </div>
            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlRetrievalYTD" runat="server" Visible="False">
            <fieldset style="width: 250px;">
                <legend>Year To Date Results</legend>
                <asp:GridView ID="grdCCRetrievalYTD" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                    Font-Size="X-Small" ShowFooter="True" OnRowDataBound="grdCCRetrievalYTD_RowDataBound"
                    CssClass="mGrid">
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
                        <uc24:wucExportBar runat="server" ID="ExportRetrievalsYTD"/>
                        <%--<asp:LinkButton ID="btnExpExcelRetrievalsYTD" runat="server" OnClick="btnExpExcelRetrievalsYTD_Click">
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
