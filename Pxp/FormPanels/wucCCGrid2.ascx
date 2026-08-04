<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucCCGrid2" CodeBehind="wucCCGrid2.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/FormPanels/wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
    TagPrefix="uc1" %>
<%@ Register Src="wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<uc2:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<fieldset>
    <legend>
        <asp:Label ID="lblGridTitle" runat="server" Text="Label"></asp:Label></legend>
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <table width="100%">
                    <tr>
                        <td class="lblLeft">
                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="1">
                                <ProgressTemplate>
                                    <b>Loading...</b>&nbsp;&nbsp;<asp:Image ID="aspImg1" runat="server" ImageUrl="~/images/ajax-loader4.GIF" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </td>
                        <td class="lblRight">Total Records Found:
                            <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" DataKeyNames="TransID,Action" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    Style="table-layout: fixed;" OnSorting="grd_Sorting" ShowFooter="True" OnDataBinding="grd_DataBinding">
                    <Columns>
                        <asp:TemplateField HeaderText="Action" HeaderStyle-Width="120px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkVoid" runat="server" Text="Void" CausesValidation="false" />
                                <asp:LinkButton ID="lnkCredit" runat="server" Text="Credit" CausesValidation="false" />
                                <asp:LinkButton ID="lnkCreditReversal" runat="server" Text="CreditReversal" CausesValidation="false" />
                                <asp:LinkButton ID="lnkCapture" runat="server" Text="Capture" CausesValidation="false" />
                                <asp:LinkButton ID="lnkCaptured" runat="server" Text="Captured" CausesValidation="false" />
                                <asp:LinkButton ID="lnkAuth" runat="server" Text="Captured" CausesValidation="false" />
                                <asp:LinkButton ID="lnk" runat="server" Text="Captured" CausesValidation="false" />
                                <asp:LinkButton ID="lnkRelease" runat="server" Text="Release" CausesValidation="false" />
                                <asp:LinkButton ID="lnkOverride" runat="server" Text="Override" CausesValidation="false" />
                            </ItemTemplate>
                            <ItemStyle Width="130px" HorizontalAlign="Left" Wrap="False" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ID" SortExpression="TransID" HeaderStyle-Width="50px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkTransID" runat="server" CommandName="TransID" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="43px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status" SortExpression="StatusName" HeaderStyle-Width="50px">
                            <ItemTemplate>
                                <asp:HyperLink ID="hypStatusName" runat="server" Text='<%# Bind("StatusName") %>'></asp:HyperLink>
                                <asp:Label ID="lblStatusName" runat="server" Text='<%# Bind("StatusName") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="60px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="TransDate" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}"
                            HeaderStyle-Width="65px" SortExpression="TransDate">
                            <ItemStyle Width="65px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Acct. #" SortExpression="CardNumberMask" HeaderStyle-Width="80px">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPayPalEmail" Text='<%# Bind("PayPalEmail") %>'></asp:Label>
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
                        <asp:TemplateField HeaderText="Account Name" SortExpression="BillingName" HeaderStyle-Width="90px">
                            <ItemTemplate>
                                <div style="word-wrap: break-word;">
                                    <asp:HyperLink ID="hypBillingName" runat="server"></asp:HyperLink>
                                </div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="TransAmount" HeaderText="Amount" DataFormatString="{0:N}"
                            HeaderStyle-Width="45px" SortExpression="TransAmount">
                            <ItemStyle Width="45px" HorizontalAlign="Right" />
                        </asp:BoundField>
                        <%-- <asp:BoundField DataField="TransTypeName" HeaderText="Type" SortExpression="TransTypeName"
                            HeaderStyle-Width="35px">
                            <ItemStyle HorizontalAlign="Center" Width="35px" />
                        </asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Type" SortExpression="TransTypeName" HeaderStyle-Width="45px">
                            <ItemTemplate>
                                <div style="word-wrap: break-word;">
                                    <asp:Label runat="server" ID="lblTransTypeName" Text='<%# Bind("TransTypeName") %>'></asp:Label>
                                </div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="45px" />
                        </asp:TemplateField>

                        <asp:BoundField HeaderText="Acct. #" SortExpression="CardNumberMask" DataField="CardNumberMask"
                            Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ReferenceNumber" HeaderText="Ref No" SortExpression="ReferenceNumber"
                            Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="VoidDate" HeaderText="Void Date" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="RefundDate" HeaderText="Refund Date" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SettleDatetime" HeaderText="Settle Datetime" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SettleRequestDateTime" HeaderText="Settle RequestDate Time"
                            Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="OrigTransID" HeaderText="Orig Trans ID" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Clerk ID" Visible="False" HeaderStyle-Width="40px">
                            <ItemTemplate>
                                <div style="word-wrap: break-word;">
                                    <asp:Label runat="server" ID="lblClerk" Text='<%# Bind("ClerkID") %>'></asp:Label>
                                </div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="ClerkID" HeaderText="Clerk ID" Visible="False" HeaderStyle-Width="40px">
                            <ItemStyle CssClass="togglehiddenfields" HorizontalAlign="Center" Width="40px" />
                        </asp:BoundField>--%>
                        <asp:BoundField DataField="MerchantID" HeaderText="ZID" Visible="False" SortExpression="MerchantID"
                            HeaderStyle-Width="30px">
                            <ItemStyle CssClass="togglehiddenfields" HorizontalAlign="Center" Width="30px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BusinessDBAName" HeaderText="Merchant Name" Visible="False"
                            SortExpression="BusinessDBAName">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingFirstName" HeaderText="Billing First Name" Visible="False"
                            SortExpression="BillingFirstName">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingLastName" HeaderText="Billing Last Name" Visible="False"
                            SortExpression="BillingLastName">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingAddress" HeaderText="Billing Address" Visible="False"
                            SortExpression="BillingAddress">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingCity" HeaderText="Billing City" Visible="False"
                            SortExpression="BillingCity">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingState" HeaderText="Billing State" Visible="False"
                            SortExpression="BillingState">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingZip" HeaderText="Billing Zip" Visible="False" SortExpression="BillingZip">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingCountry" HeaderText="Billing Country" Visible="False"
                            SortExpression="BillingCountry">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingPhone" HeaderText="Billing Phone" Visible="False"
                            SortExpression="BillingPhone">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingFax" HeaderText="Billing Fax" Visible="False" SortExpression="BillingFax">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BillingEmail" HeaderText="Billing Email" Visible="False"
                            SortExpression="BillingEmail">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="DeviceID" HeaderText="Device ID" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="EndUserIP" HeaderText="End User IP" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo1" HeaderText="Custom Info 1" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo2" HeaderText="Custom Info 2" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo3" HeaderText="Custom Info 3" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo4" HeaderText="Custom Info 4" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo5" HeaderText="Custom Info 5" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo6" HeaderText="Custom Info 6" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo7" HeaderText="Custom Info 7" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo8" HeaderText="Custom Info 8" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo9" HeaderText="Custom Info 9" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo10" HeaderText="Custom Info 10" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo11" HeaderText="Custom Info 11" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo12" HeaderText="Custom Info 12" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo13" HeaderText="Custom Info 13" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo14" HeaderText="Custom Info 14" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo15" HeaderText="Custom Info 15" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo16" HeaderText="Custom Info 16" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo17" HeaderText="Custom Info 17" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo18" HeaderText="Custom Info 18" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo19" HeaderText="Custom Info 19" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CustomInfo20" HeaderText="Custom Info 20" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="UserCreated" HeaderText="User Created" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PurchaseCode" HeaderText="Purchase Order" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ProductDesc" HeaderText="Order Description" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Currency" HeaderText="Currency" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="AuthCode" HeaderText="Auth Code" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="TaxAmount" HeaderText="Sales Tax" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <%--Added code by Ashessh for PXP-8911--%>
                        <asp:BoundField DataField="HostMsg" HeaderText="Host Message" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SourceApp" HeaderText="Source" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ResponseMsg" HeaderText="Response Message" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <FooterStyle CssClass="footer" />
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerSettings Mode="NumericFirstLast" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
                    TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                        <asp:Parameter Name="ControlID" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <ig:WebDialogWindow ID="dlgTransaction" runat="server" Height="690px" Font-Size="12px"
                    InitialLocation="Centered" Modal="True" Width="700px" WindowState="Hidden">
                    <ContentPane ScrollBars="Hidden">
                        <Template>
                            <table>
                                <tr>
                                    <td>
                                        <div id="divTestMode" runat="server" visible="false" style="float: right; padding: 5px; color: #fafafa; font-weight: bold; background: #666;">
                                            Test Mode
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <uc1:wucTransactionCCReadOnly ID="pnlTransaction" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                            </table>

                        </Template>
                    </ContentPane>
                    <Header CaptionText="Credit Card Transaction">
                    </Header>
                </ig:WebDialogWindow>
            </ContentTemplate>
        </asp:UpdatePanel>
        <table width="100%">
            <tr>
                <td align="left">
                    <asp:DropDownList ID="ddlRange" runat="server">
                        <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                        <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                        <asp:ListItem Value="excelxlsx">in Excel Format</asp:ListItem>
                        <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                        <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                        <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                    </asp:DropDownList>
                    <%--  <asp:Button ID="btnExport" runat="server" Visible="false" CssClass="button" Text="Begin Export (old)"
                        OnClick="btnExport_Click" />--%>
                    <asp:Button ID="btnExportNew" runat="server" CssClass="button" Text="Begin Export"
                        OnClick="btnExportNew_Click" />
                </td>
            </tr>
            <tr>
                <td>Note: Export contains additional fields.
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>
    <asp:GridView ID="gvExport" AutoGenerateColumns="False" OnDataBinding="gvExport_DataBinding"
        ShowFooter="true" OnRowDataBound="gvExport_RowDataBound" runat="server">
        <Columns>
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkVoid" runat="server" Text="Void" CausesValidation="false" />
                    <asp:LinkButton ID="lnkCredit" runat="server" Text="Credit" CausesValidation="false" />
                    <asp:LinkButton ID="lnkCreditReversal" runat="server" Text="CreditReversal" CausesValidation="false" />
                    <asp:LinkButton ID="lnkCapture" runat="server" Text="Capture" CausesValidation="false" />
                    <asp:LinkButton ID="lnkCaptured" runat="server" Text="Captured" CausesValidation="false" />
                    <asp:LinkButton ID="lnkAuth" runat="server" Text="Captured" CausesValidation="false" />
                    <asp:LinkButton ID="lnk" runat="server" Text="Captured" CausesValidation="false" />
                    <asp:LinkButton ID="lnkRelease" runat="server" Text="Release" CausesValidation="false" />
                </ItemTemplate>
                <FooterTemplate>
                    Page Total:
                </FooterTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="TransID" HeaderText="ID" />
            <asp:BoundField DataField="StatusName" HeaderText="Status" />
            <asp:BoundField DataField="TransDate" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}" />
            <asp:BoundField HeaderText="Account Name" DataField="BillingName" />
            <asp:TemplateField HeaderText="Amount">
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("TransAmount", "{0:N}") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Type">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblTransTypeName" Text='<%# Bind("TransTypeName") %>'></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>
            <%--<asp:BoundField DataField="TransTypeName" HeaderText="Type" />--%>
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
            <asp:BoundField DataField="HostMsg" HeaderText="Host Message" />
            <asp:BoundField DataField="SourceApp" HeaderText="Source" />
            <asp:BoundField DataField="ResponseMsg" HeaderText="Response Message" />
        </Columns>
    </asp:GridView>
</fieldset>
