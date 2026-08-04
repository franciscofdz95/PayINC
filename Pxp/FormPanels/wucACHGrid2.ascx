<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucACHGrid2" Codebehind="wucACHGrid2.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="wucTransactionACHReadOnly.ascx" TagName="wucTransactionACHReadOnly"
    TagPrefix="uc1" %>
<fieldset>
    <legend>
        <asp:Label ID="lblGridTitle" runat="server" Text="Label"></asp:Label></legend>
    <table width="100%">
        <tr>
            <td class="lblLeft">
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="1">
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
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" DataKeyNames="TransID,Action" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    OnSorting="grd_Sorting" ShowFooter="True" OnDataBinding="grd_DataBinding">
                    <Columns>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk1" runat="server" Text="" CausesValidation="false" />
                                &nbsp;<asp:LinkButton ID="lnk2" runat="server" Text="" CausesValidation="false" />                                                                
                            </ItemTemplate>
                            <ItemStyle Width="80px" HorizontalAlign="Left" Wrap="False" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ID" SortExpression="TransID">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkTransID" runat="server" CommandName="TransID"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="45px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Trans Date" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}"
                            SortExpression="Trans Date">
                            <ItemStyle Width="80px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Acct. #" SortExpression="Masked Account Number">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" ID="hypAccountNumber" Text='<%# Bind("[Masked Account Number]") %>'></asp:HyperLink>
                            </ItemTemplate>
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="TransRoute" HeaderText="Routing #" SortExpression="TransRoute">
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Account Name" SortExpression="Account Name">
                            <ItemTemplate>
                                <asp:HyperLink ID="hypBillingName" runat="server"></asp:HyperLink>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status">
                            <ItemStyle HorizontalAlign="Center" Width="65px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" SortExpression="Amount">
                            <ItemStyle Width="50px" HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PaymentType" HeaderText="Type" SortExpression="PaymentType">
                            <ItemStyle Width="55px" HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Ref ID" HeaderText="Ref No" SortExpression="Ref ID" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomerID" HeaderText="CustomerID" Visible="False" ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomerName" HeaderText="CustomerName" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="Origin" HeaderText="Type" Visible="False" ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="Next Process Date" HeaderText="Next Process Date" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="BankAccountType" HeaderText="BankAccountType" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="PaymentType" HeaderText="PaymentType" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="Description" HeaderText="Description" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="Merchant ID" HeaderText="ZID" Visible="False" ItemStyle-CssClass="togglehiddenfields"
                            SortExpression="Merchant ID" />
                        <asp:BoundField DataField="Merchant Name" HeaderText="Merchant Name" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="Merchant Name" />
                        <asp:BoundField DataField="CustomInfo1" HeaderText="Custom Info 1" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo2" HeaderText="Custom Info 2" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo3" HeaderText="Custom Info 3" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="BillingFirstName" HeaderText="Billing First Name" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingFirstName" />
                        <asp:BoundField DataField="BillingLastName" HeaderText="Billing Last Name" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingLastName" />
                        <asp:BoundField DataField="BillingAddress" HeaderText="Billing Address" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingAddress" />
                        <asp:BoundField DataField="BillingCity" HeaderText="Billing City" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingCity" />
                        <asp:BoundField DataField="BillingState" HeaderText="Billing State" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingState" />
                        <asp:BoundField DataField="BillingZip" HeaderText="Billing Zip" Visible="False" ItemStyle-CssClass="togglehiddenfields"
                            SortExpression="BillingZip" />
                        <asp:BoundField DataField="BillingCountry" HeaderText="Billing Country" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingCountry" />
                        <asp:BoundField DataField="BillingPhone" HeaderText="Billing Phone" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingPhone" />
                        <asp:BoundField DataField="BillingFax" HeaderText="Billing Fax" Visible="False" ItemStyle-CssClass="togglehiddenfields"
                            SortExpression="BillingFax" />
                        <asp:BoundField DataField="BillingEmail" HeaderText="Billing Email" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" SortExpression="BillingEmail" />
                        <asp:BoundField DataField="CustomInfo4" HeaderText="Custom Info 4" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo5" HeaderText="Custom Info 5" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo6" HeaderText="Custom Info 6" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo7" HeaderText="Custom Info 7" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo8" HeaderText="Custom Info 8" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo9" HeaderText="Custom Info 9" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo10" HeaderText="Custom Info 10" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo11" HeaderText="Custom Info 11" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo12" HeaderText="Custom Info 12" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo13" HeaderText="Custom Info 13" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo14" HeaderText="Custom Info 14" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo15" HeaderText="Custom Info 15" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo16" HeaderText="Custom Info 16" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo17" HeaderText="Custom Info 17" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo18" HeaderText="Custom Info 18" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo19" HeaderText="Custom Info 19" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="CustomInfo20" HeaderText="Custom Info 20" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="PurchaseCode" HeaderText="Purchase Order" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="ProductDesc" HeaderText="Order Description" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="Client ID" HeaderText="Client ID" Visible="False" ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="TaxAmount" HeaderText="Sales Tax" Visible="False">
                            <ItemStyle CssClass="togglehiddenfields" />
                        </asp:BoundField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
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
                 <ig:WebDialogWindow ID="dlgTransaction" runat="server" Font-Size="12px" Height="600px" Width="800px"
                    Modal="True" WindowState="Hidden" InitialLocation="Centered">
                    <ContentPane ScrollBars="auto">
                        <Template>
                            <uc1:wucTransactionACHReadOnly ID="pnlTransaction" runat="server" />
                        </Template>
                    </ContentPane>
                    <Header CaptionText="ACH Transaction">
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
                        <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                        <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                        <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                        <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnExport" runat="server" Text="Begin Export" CssClass="button" OnClick="btnExport_Click" />
                </td>
                <tr>
                    <td>
                        Note: Export contains additional fields.
                    </td>
                </tr>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>
</fieldset>
