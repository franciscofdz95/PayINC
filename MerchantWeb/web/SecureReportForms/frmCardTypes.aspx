<%@ Page Language="C#" AutoEventWireup="true" Title="CardType Summary"
    Inherits="web_SecureReportForms_CardTypes" MasterPageFile="~/MasterPageReport.master" CodeBehind="frmCardTypes.aspx.cs" %>

<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="../../ucontrol/wucExportBar.ascx" TagName="wucExportBar" TagPrefix="uc24" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page">
        <uc1:BreadCrumb ID="bcBreadCrumbs" runat="server" />
    </div>
    <div class="pageheader">
        Card Types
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
                    <th class="lblEdit"></th>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click"
                            PostBackUrl="~/web/SecureReportForms/frmCardTypes.aspx?fd=0&td=0&batch=0" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlBatchSummary" runat="server" Visible="False">
            <fieldset>
                <legend>Card Type Results</legend>

                <asp:GridView ID="grdCCBatchSummary" runat="server" OnRowCreated="GridView1_RowCreated" AutoGenerateColumns="False" Font-Names="Verdana"
                    Font-Size="X-Small" CellPadding="3" ShowFooter="True" OnRowDataBound="grdCCBatchSummary_RowDataBound"
                    CssClass="mGrid"  DataKeyNames="CardTypeID">
                    <PagerStyle CssClass="pgr" />
                    <HeaderStyle CssClass="header" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                    <Columns>
                        <asp:HyperLinkField DataTextField="CardType" HeaderText="Card Type" />
                        <asp:TemplateField HeaderText="Count">

                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("CountSales") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterTemplate>
                                <asp:Label ID="lblTotalCountSales" runat="server"></asp:Label>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount">

                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%# Bind("AmountSales", "{0:C2}") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" />

                            <FooterTemplate>
                                <asp:Label ID="lblTotalAmountSales" runat="server"></asp:Label>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Count">

                            <ItemTemplate>
                                <asp:Label ID="Label3" runat="server" Text='<%# Bind("CountCredits") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterTemplate>
                                <asp:Label ID="lblTotalCountCredits" runat="server"></asp:Label>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount">

                            <ItemTemplate>
                                <asp:Label ID="Label4" runat="server" Text='<%# Bind("AmountCredits", "{0:C2}") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterTemplate>
                                <asp:Label ID="lblTotalAmountCredits" runat="server"></asp:Label>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Count">

                            <ItemTemplate>
                                <asp:Label ID="Label5" runat="server" Text='<%# Bind("Count") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterTemplate>
                                <asp:Label ID="lblTotalCount" runat="server"></asp:Label>

                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount">

                            <ItemTemplate>
                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("Amount", "{0:C}") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterTemplate>
                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("TotalAmount", "{0:C}") %>'></asp:Label>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:ObjectDataSource ID="odsChargeBack" runat="server" SelectMethod="GetBatchSummary_CardTypes"
                    OldValuesParameterFormatString="original_{0}" OnSelecting="odsChargeBack_Selecting"
                    TypeName="PaymentXP.DataObjects.DataCCBatchDeposits">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                    </SelectParameters>
                </asp:ObjectDataSource>

                <div class="bucketfooter">
                    <uc24:wucExportBar runat="server" ID="ExportRetrievalsDay" />
                    <%--<asp:LinkButton ID="btnExpExcelRetrievalsDay" runat="server" OnClick="btnExpExcelRetrievalsDay_Click">
                        <span style="height: 25px; vertical-align: middle;">
                            <asp:Image ID="Image2" runat="server" SkinID="SaveExcel" /></span> <span style="margin-left: 5px;">Save Excel</span>
                    </asp:LinkButton>&nbsp;&nbsp;--%>
                                            
                                        
                </div>




            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="false">
            No Records Found...
        </asp:Panel>
    </div>
</asp:Content>
