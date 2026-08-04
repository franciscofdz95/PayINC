<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucTokenTransSummary" CodeBehind="wucTokenTransSummary.ascx.cs" %>
<%@ Register Src="~/FormPanels/wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucCustomerVault.ascx" TagName="wucCustomerVault"
    TagPrefix="uc4" %>
<%@ Register Src="~/FormPanels/wucTransactionRecurringCCReadOnly.ascx" TagName="wucTransactionRecurringCCReadOnly"
    TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<uc2:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<%--<fieldset style="padding:5px;">
    <legend>
        <asp:Label ID="lblGridTitle" runat="server" Text="Transaction Details Report"></asp:Label></legend>--%>
    <div style="padding: 5px;" >
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table width="100%">
                        <tr>
                            <td class="lblLeft">&nbsp;Page Size:
                            <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="10">10</asp:ListItem>
                                <asp:ListItem Value="25">25</asp:ListItem>
                                <asp:ListItem Value="50">50</asp:ListItem>
                                <asp:ListItem Value="100">100</asp:ListItem>
                                <asp:ListItem Value="250">250</asp:ListItem>
                                <asp:ListItem Value="500">500</asp:ListItem>
                            </asp:DropDownList>
                            </td>
                            <td class="lblRight">Total Records Found:
                            <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                        CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                        OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                        DataSourceID="odsTransactions" AllowSorting="True" OnSorting="grd_Sorting">
                        <Columns>
                            <asp:TemplateField HeaderText="Transaction ID" SortExpression="TransID" HeaderStyle-Width="50px">
                                <ItemTemplate>
                                    <asp:Label ID="lnkTransID" runat="server"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="43px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status" SortExpression="StatusName" HeaderStyle-Width="55px">
                                <ItemTemplate>
                                    <asp:Label ID="lblStatusName" runat="server" Text='<%# Bind("StatusName") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="60px" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="TransDate" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}"
                                HeaderStyle-Width="60px" SortExpression="TransDate">
                                <ItemStyle Width="60px" />
                            </asp:BoundField>
                          <%--  <asp:TemplateField HeaderText="Acct. #" SortExpression="CardNumberMask" HeaderStyle-Width="80px">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPayPalEmail" Text='<%# Bind("PayPalEmail") %>'></asp:Label>
                                    <table style="border: 0px; padding: 0; margin: 0px;" runat="server" id="tbCard">
                                        <tr>
                                            <td style="border: 0px; padding: 0; margin: 0px;">
                                                <asp:Literal runat="server" ID="litCard"></asp:Literal>
                                            </td>
                                            <td style="border: 0px; padding: 0; margin: 0px;">
                                                <asp:Label runat="server" ID="lblAccountNumber" Text='<%# Bind("CardNumberMask") %>'></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <ItemStyle Width="55px" CssClass="togglefields" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Account Name" SortExpression="BillingName" HeaderStyle-Width="100px">
                                <ItemTemplate>
                                    <div style="word-wrap: break-word;">
                                        <asp:Label ID="hypBillingName" runat="server"></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="TransAmount" HeaderText="Amount" DataFormatString="{0:N}"
                                HeaderStyle-Width="45px" SortExpression="TransAmount">
                                <ItemStyle Width="45px" HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="TransTypeName" HeaderText="Type" SortExpression="TransTypeName"
                                HeaderStyle-Width="40px">
                                <ItemStyle HorizontalAlign="Center" Width="40px" />
                            </asp:BoundField>
                        </Columns>
                        <PagerStyle CssClass="pgr" />
                        <FooterStyle CssClass="footer" />
                        <AlternatingRowStyle CssClass="alt" />
                        <PagerSettings Mode="NumericFirstLast" />
                    </asp:GridView>
                    <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                        OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage" SelectMethod="GetAUTransDetailsPaging"
                        SelectCountMethod="GetAUTransDetailsPagingRowCount" TypeName="DataGridPaging">
                        <SelectParameters>
                            <asp:Parameter Name="prms" Type="Object" />
                            <asp:Parameter Name="PageSize" Type="Int32" />
                            <asp:Parameter Name="CurrentPage" Type="Int32" />
                            <asp:Parameter Name="ControlID" Type="String" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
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
        <asp:GridView ID="gvExport" AutoGenerateColumns="False" runat="server">
            <Columns>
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
                <asp:BoundField DataField="TransTypeName" HeaderText="Type" />
            </Columns>
            <PagerStyle CssClass="pgr" />
            <FooterStyle CssClass="footer" />
            <AlternatingRowStyle CssClass="alt" />
            <PagerSettings Mode="NumericFirstLast" />
        </asp:GridView>
    </div>
<%--</fieldset>--%>
