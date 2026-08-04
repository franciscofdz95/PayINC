<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucTransLevelDataGrid" CodeBehind="wucTransLevelDataGrid.ascx.cs" %>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<uc2:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<fieldset>
    <legend>Search Results</legend>
    <br />
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <table width="100%">
                    <tr>
                        <td class="lblLeft">
                            <asp:UpdateProgress ID="UpdateProgress2" runat="server" DisplayAfter="1">
                                <ProgressTemplate>
                                    <b>Loading...</b>&nbsp;&nbsp;<asp:Image ID="aspImg1" runat="server" ImageUrl="~/images/ajax-loader4.GIF" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </td>
                        <td class="lblRight">
                            Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" DataKeyNames="TransID" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    Style="table-layout: fixed;" OnSorting="grd_Sorting" ShowFooter="True" OnDataBinding="grd_DataBinding">
                    <Columns>
                        <asp:HyperLinkField DataNavigateUrlFields="TransID,TransTypeID" DataNavigateUrlFormatString="~/FormTransaction/frmAddLevelData.aspx?TransID={0}&EditMode=false&TransTypeID={1}&PostbackUrl=~/FormTransaction/frmLevelDataTrans.aspx"
                            ItemStyle-Width="50px" ControlStyle-Width="50px" HeaderText="ID"
                            HeaderStyle-Width="50px" DataTextField="TransID" />
                        <asp:BoundField DataField="TransDate" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}"
                            HeaderStyle-Width="80px" SortExpression="TransDate">
                            <ItemStyle Width="80px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Acct. #" SortExpression="CardNumberMask" HeaderStyle-Width="150px">
                            <ItemTemplate>
                                <table style="border: 0px; padding: 0; margin: 0px;" runat="server" id="tbCard">
                                    <tr>
                                        <td style="border: 0px; padding: 0; margin: 0px;">
                                            <asp:Literal runat="server" ID="litCard"></asp:Literal>
                                        </td>
                                        <td style="border: 0px; padding: 0; margin: 0px;">
                                            <asp:HyperLink runat="server" ID="hypAccountNumber" Text='<%# Bind("CardNumberMask") %>'></asp:HyperLink>
                                            <asp:Label runat="server" ID="lblAccountNumber" Text='<%# Bind("CardNumberMask") %>'></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                            <ItemStyle Width="55px" CssClass="togglefields" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Account Name" SortExpression="BillingName" HeaderStyle-Width="150px">
                            <ItemTemplate>
                                <asp:HyperLink ID="hypBillingName" runat="server"></asp:HyperLink>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="TransAmount" HeaderText="Amount" DataFormatString="{0:N2}"
                            HeaderStyle-Width="45px" SortExpression="TransAmount">
                            <ItemStyle Width="45px" HorizontalAlign="Right" />
                        </asp:BoundField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <FooterStyle CssClass="footer" />
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerSettings Mode="NumericFirstLast" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
                    SelectMethod="GetLevelDataTransPaging" TypeName="DataGridPaging" SelectCountMethod="GetLevelDataTransPagingRowCount">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                        <asp:Parameter Name="ControlID" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <table width="100%">
                    <tr>
                        <td align="left">
                            <asp:DropDownList ID="ddlRange" runat="server">
                                <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                                <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                                <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnExportNew" runat="server" CssClass="button" Text="Begin Export"
                                OnClick="btnExportNew_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>Note: Export contains additional fields.
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>
    <asp:GridView ID="gvExport" AutoGenerateColumns="False" OnDataBinding="gvExport_DataBinding"
        ShowFooter="false" OnRowDataBound="gvExport_RowDataBound" runat="server">
        <Columns>
            <asp:BoundField DataField="TransID" HeaderText="ID" />
            <asp:BoundField DataField="StatusName" HeaderText="Status" />
            <asp:BoundField DataField="TransDate" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}" />
            <asp:BoundField HeaderText="Account Name" DataField="BillingName" />
            <asp:TemplateField HeaderText="Amount">
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("TransAmount", "{0:N}") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="TransTypeName" HeaderText="Type" />
            <asp:BoundField DataField="CardNumberMask" HeaderText="Acct. #" />
            <asp:BoundField DataField="ReferenceNumber" HeaderText="Ref No" />
            <asp:BoundField DataField="VoidDate" HeaderText="Void Date" />
            <asp:BoundField DataField="RefundDate" HeaderText="Refund Date" />
            <asp:BoundField DataField="SettleDatetime" HeaderText="Settle Datetime" />
            <asp:BoundField DataField="SettleRequestDateTime" HeaderText="Settle RequestDate Time" />
            <asp:BoundField DataField="OrigTransID" HeaderText="Orig Trans ID" />
            <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" />
            <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" />
            <asp:BoundField DataField="ClerkID" HeaderText="Clerk ID" />
            <asp:BoundField DataField="MerchantID" HeaderText="ZID" />
            <asp:BoundField DataField="BusinessDBAName" HeaderText="Merchant Name" />
            <asp:BoundField DataField="BillingFirstName" HeaderText="Billing First Name" />
            <asp:BoundField DataField="BillingLastName" HeaderText="Billing Last Name" />
            <asp:BoundField DataField="BillingAddress" HeaderText="Billing Address" />
            <asp:BoundField DataField="BillingCity" HeaderText="Billing City" />
            <asp:BoundField DataField="BillingState" HeaderText="Billing State" />
            <asp:BoundField DataField="BillingZip" HeaderText="Billing Zip" />
            <asp:BoundField DataField="BillingCountry" HeaderText="Billing Country" />
            <asp:BoundField DataField="BillingPhone" HeaderText="Billing Phone" />
            <asp:BoundField DataField="BillingFax" HeaderText="Billing Fax" />
            <asp:BoundField DataField="BillingEmail" HeaderText="Billing Email" />
            <asp:BoundField DataField="DeviceID" HeaderText="Device ID" />
            <asp:BoundField DataField="EndUserIP" HeaderText="End User IP" />
            <asp:BoundField DataField="CustomInfo1" HeaderText="Custom Info 1" />
            <asp:BoundField DataField="CustomInfo2" HeaderText="Custom Info 2" />
            <asp:BoundField DataField="CustomInfo3" HeaderText="Custom Info 3" />
            <asp:BoundField DataField="CustomInfo4" HeaderText="Custom Info 4" />
            <asp:BoundField DataField="CustomInfo5" HeaderText="Custom Info 5" />
            <asp:BoundField DataField="CustomInfo6" HeaderText="Custom Info 6" />
            <asp:BoundField DataField="CustomInfo7" HeaderText="Custom Info 7" />
            <asp:BoundField DataField="CustomInfo8" HeaderText="Custom Info 8" />
            <asp:BoundField DataField="CustomInfo9" HeaderText="Custom Info 9" />
            <asp:BoundField DataField="CustomInfo10" HeaderText="Custom Info 10" />
            <asp:BoundField DataField="CustomInfo11" HeaderText="Custom Info 11" />
            <asp:BoundField DataField="CustomInfo12" HeaderText="Custom Info 12" />
            <asp:BoundField DataField="CustomInfo13" HeaderText="Custom Info 13" />
            <asp:BoundField DataField="CustomInfo14" HeaderText="Custom Info 14" />
            <asp:BoundField DataField="CustomInfo15" HeaderText="Custom Info 15" />
            <asp:BoundField DataField="CustomInfo16" HeaderText="Custom Info 16" />
            <asp:BoundField DataField="CustomInfo17" HeaderText="Custom Info 17" />
            <asp:BoundField DataField="CustomInfo18" HeaderText="Custom Info 18" />
            <asp:BoundField DataField="CustomInfo19" HeaderText="Custom Info 19" />
            <asp:BoundField DataField="CustomInfo20" HeaderText="Custom Info 20" />
            <asp:BoundField DataField="UserCreated" HeaderText="User Created" />
            <asp:BoundField DataField="PurchaseCode" HeaderText="Purchase Order" />
            <asp:BoundField DataField="ProductDesc" HeaderText="Order Description" />
            <asp:BoundField DataField="Currency" HeaderText="Currency" />
            <asp:BoundField DataField="AuthCode" HeaderText="Auth Code" />
            <asp:BoundField DataField="TaxAmount" HeaderText="Sales Tax" />
        </Columns>
    </asp:GridView>


</fieldset>
