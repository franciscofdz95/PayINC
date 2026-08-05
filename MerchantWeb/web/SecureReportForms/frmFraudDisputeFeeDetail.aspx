<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmFraudDisputeFeeDetail" Title="Fraud Dispute Fee Detail" Codebehind="frmFraudDisputeFeeDetail.aspx.cs" %>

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
        Fraud Dispute Fee Detail
    </div>
       <div style="padding-left: 8px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table width="100%">
                <tr>
                    <td class="lblLeft">
                        <h5 class="heading">
                            <asp:Label ID="lblReportType" runat="server"></asp:Label>
                        </h5>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
                            <tr>
                                <th class="lblEdit">
                                    Fraud Dispute Fee From:
                                </th>
                                <td>
                                    <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Fraud Dispute Fee To:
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
                                    <asp:DropDownList ID="ddlCardType" runat="server" Width="130px"   AutoPostBack ="true" OnSelectedIndexChanged="ddlCardType_SelectedIndexChanged">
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
                                    Fraud Type:
                                </th>
                                <td>
                                     <asp:DropDownList ID="ddlFraudType" runat="server" Width="130px">
                                     </asp:DropDownList>
                                </td>
                            </tr>
                             <tr>
                                <th class="lblEdit">
                                   ARN:
                                </th>
                                <td>
                                     <asp:TextBox ID="txtARN" runat="server" MaxLength="25" Width="125px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                    Fraud Amount:
                                </th>
                                <td>
                                    <ig:WebCurrencyEditor ID="wceFraudAmount" runat="server" MaxLength="8" MaxValue="99999.99"
                                        MinValue="0.01" Width="125px">
                                    </ig:WebCurrencyEditor>
                                </td>
                            </tr>
                            <tr>
                                <th class="lblEdit">
                                </th>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                                     <%--PostBackUrl="~/web/SecureReportForms/frmFraudDetail.aspx?ct=0&dt=0&rd=0"--%>   
                                    <asp:Button ID="btnReset" runat="server" Text="Clear"  OnClick="btnReset_Click" />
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
                                            CVV2 Response Type:
                                        </th>
                                        <td>
                                            <asp:TextBox ID="txtCVV2" runat="server" MaxLength="2" Width="125px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            Issuer Country:
                                        </th>
                                        <td>
                                            <asp:TextBox ID="txtCountry" runat="server" MaxLength="10" Width="125px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="lblEdit">
                                            Last 4 Digit of Card No:
                                        </th>
                                        <td>
                                            <asp:TextBox ID="txtCardLastFour" runat="server" MaxLength="4" Width="125px"></asp:TextBox>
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
        
        <asp:Panel ID="pnlRetrievalDay" runat="server" Visible="False">
		 
              <fieldset>
                   <legend>Detail Results</legend>
                    <table width="100%">
                        <tr>
                            <td class="lblRight">Total Records Found: 
                                <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="grdCCFraudDetail" runat="server" AutoGenerateColumns="False"
                                AllowPaging="true" AllowSorting="true" OnSorting="grdCCFraudDetail_Sorting"
                                OnRowCommand="grdCCFraudDetail_RowCommand" ShowFooter="True" CssClass="mGrid"
                                DataSourceID="odsFraudDetail" Font-Names="Verdana" Font-Size="x-small" CellPadding="3"
                                DataKeyNames="CardNumber" OnRowDataBound="grdCCFraudDetail_RowDataBound" OnPageIndexChanging="grdCCFraudDetail_PageIndexChanging">
                                <FooterStyle CssClass="footer" />
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                <Columns>
                                    <asp:BoundField DataField="FraudDisputeFeeDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False" HeaderText="Fraud Dispute Fee Date" SortExpression="DateCreated" />
                                    <asp:BoundField DataField="FraudPostDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Fraud Post Date" SortExpression="FRAUDPOSTDATE" />
                                    <asp:BoundField DataField="MerchantID" HeaderText="Merchant ID" SortExpression="MERCHANTID" />
                                    <asp:BoundField DataField="ARN" HeaderText="ARN" SortExpression="ARN" />
                                     <asp:BoundField DataField="FraudDescription" HeaderText="Fraud Description" SortExpression="FraudDescription" />
                                    <asp:BoundField DataField="CardType" HeaderText="Card Type" SortExpression="CARDTYPE" />
                                    <asp:BoundField DataField="PurchDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                                        HeaderText="Purch Date" SortExpression="PURCHDATE" />
                                    <asp:BoundField DataField="AVSResultCodeAuth" HeaderText="AVS Result Code Auth" SortExpression="AVSResultCodeAuth" />
                                     <asp:TemplateField HeaderText="FraudAmt" SortExpression="FRAUDAMT" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="btnFraudAmount" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="FraudAmt" Visible="False"></asp:BoundField>
                                    <asp:BoundField DataField="CardNumber" HeaderText="Card Number" SortExpression="CARDNUMBER" />
                                    <asp:BoundField DataField="CVV2ResponseTypeAuth" HeaderText="CVV2 Response Type Auth" SortExpression="CVV2ResponseTypeAuth" />
                                    <asp:BoundField DataField="Country" HeaderText="Issuer Country" SortExpression="COUNTRY" />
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
                                                    <asp:Image ID="Image2" runat="server" SkinID="SaveExcel"/></span>
													<span style="margin-left: 5px;">Save Excel</span>
                                                    </asp:LinkButton>&nbsp;&nbsp;
                                                </td>
                                                <td align="right">Export:&nbsp;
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
                  <asp:ObjectDataSource ID="odsFraudDetail" runat="server" SelectCountMethod="GetFraudDetailPagingCount"
                    SelectMethod="GetFraudDetailPaging" OldValuesParameterFormatString="original_{0}"
                    EnablePaging="true" MaximumRowsParameterName="PageSize" StartRowIndexParameterName="CurrentPage"
                    TypeName="DataGridPaging" OnSelecting="odsFraudDetail_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                   <ig:WebDialogWindow ID="window2" runat="server" Height="230px" Width="400px" Modal="True" InitialLocation="Centered">
                        <ContentPane>
                        <Template>
                            <fieldset class="dialog">
                                <legend>Fraud Amount Details</legend>
                                <table cellpadding="2" cellspacing="2" align="center" width="60%">
                                    <tr>
                                        <td class="lblRight" width="50%">
                                            Fraud Date:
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
                                            Fraud Amount:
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
        
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="false">
            No Records Found...
        </asp:Panel>
    </div>
</asp:Content>
