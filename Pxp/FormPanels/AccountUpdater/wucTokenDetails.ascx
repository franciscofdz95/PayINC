<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucTokenDetails" CodeBehind="wucTokenDetails.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/FormPanels/wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucCustomerVault.ascx" TagName="wucCustomerVault"
    TagPrefix="uc4" %>
<%@ Register Src="~/FormPanels/wucTransactionRecurringCCReadOnly.ascx" TagName="wucTransactionRecurringCCReadOnly"
    TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<uc2:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<fieldset>
    <legend>
        <asp:Label ID="lblGridTitle" runat="server" Text="Search Results"></asp:Label></legend>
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
                    OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    Style="table-layout: fixed;" OnSorting="grd_Sorting">
                    <Columns>
                        <asp:BoundField DataField="Source" HeaderText="Source" SortExpression="Source"
                            HeaderStyle-Width="50px">
                            <ItemStyle Width="50px" Wrap="true" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Source ID" SortExpression="SourceObjectID" HeaderStyle-Width="40px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkSourceID" runat="server" CommandName="SourceID" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="40px"/>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DateUpdated" HeaderText="Date Updated" DataFormatString="{0: MM/dd/yyyy hh:mm tt}"
                            HeaderStyle-Width="45px" SortExpression="DateUpdated">
                            <ItemStyle Width="45px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CardTokenID" HeaderText="Token ID" SortExpression="CardTokenID"
                            HeaderStyle-Width="100px">
                            <ItemStyle Width="100px" CssClass="text" />
                        </asp:BoundField>
                        <asp:BoundField DataField="OldAcct" HeaderText="Old Acct. #" SortExpression="OldAcct"
                            HeaderStyle-Width="40px">
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="NewAcct" HeaderText="New Acct. #" SortExpression="NewAcct"
                            HeaderStyle-Width="40px">
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="UpdatedCardExpMMYY" HeaderText="Card Exp (MMYY)"
                            HeaderStyle-Width="28px">
                            <ItemStyle HorizontalAlign="Center" Width="28px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Account Name" SortExpression="AccountName" HeaderStyle-Width="80px">
                            <ItemTemplate>
                                <div style="word-wrap: break-word;">
                                    <asp:HyperLink ID="hypAccountName" runat="server"></asp:HyperLink>
                                </div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <FooterStyle CssClass="footer" />
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerSettings Mode="NumericFirstLast" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage" SelectMethod="GetAUTokenDetailsPaging"
                    SelectCountMethod="GetAUTokenDetailsPagingRowCount" TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                        <asp:Parameter Name="ControlID" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>                
                <ig:WebDialogWindow ID="dlgTransaction" runat="server" Height="690px" Font-Size="12px"
                    InitialLocation="Centered" Modal="True" Width="720px" WindowState="Hidden">
                    <ContentPane ScrollBars="Auto">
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
                                        <div runat="server" id="dvTrans" style="display: none;">
                                            <uc1:wucTransactionCCReadOnly ID="pnlTransaction" runat="server" />
                                        </div>
                                        <div runat="server" id="dvRecurring" style="display: none;">
                                            <uc3:wucTransactionRecurringCCReadOnly ID="pnlRecurringTransaction" runat="server" />
                                        </div>
                                        <div runat="server" id="dvCustomer" style="display: none;">

                                            <div style="height: 540px; overflow: auto;">
                                                <uc4:wucCustomerVault ID="pnlCustomerVault" ShowButtonRow="false" runat="server" />
                                            </div>
                                            <div class="pagefooter">
                                                <div id="footcommand">
                                                    <asp:Panel runat="server" ID="pnlButtons">
                                                        <asp:Button CssClass="button" runat="server" ID="btnNewTransaction" Text="Charge Again" OnClick="btnNewTransaction_Click" />
                                                        <asp:Button CssClass="button" runat="server" ID="btnAddNewRecurring" Text="Add New Recurring" OnClick="btnAddNewRecurring_Click" />
                                                    </asp:Panel>
                                                </div>
                                            </div>

                                        </div>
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
    <asp:GridView ID="gvExport" AutoGenerateColumns="False" runat="server" OnRowDataBound="gvExport_RowDataBound">
        <Columns>
            <asp:BoundField DataField="Source" HeaderText="Source" SortExpression="Source"
                HeaderStyle-Width="50px">
                <ItemStyle Width="50px" Wrap="true" />
            </asp:BoundField>
            <asp:BoundField DataField="SourceObjectID" HeaderText="Source ID" SortExpression="SourceObjectID" 
                HeaderStyle-Width="40px">
                <ItemStyle HorizontalAlign="Center" Width="40px"/>
            </asp:BoundField>
            <asp:BoundField DataField="DateUpdated" HeaderText="Date Updated" DataFormatString="{0: MM/dd/yyyy hh:mm tt}"
                HeaderStyle-Width="45px" SortExpression="DateUpdated">
                <ItemStyle Width="45px" />
            </asp:BoundField>
            <asp:BoundField DataField="CardTokenID" HeaderText="Token ID" SortExpression="CardTokenID"
                HeaderStyle-Width="100px">
                <ItemStyle Width="100px" CssClass="text" />
            </asp:BoundField>
            <asp:BoundField DataField="OldAcct" HeaderText="Old Acct. #" SortExpression="OldAcct"
                HeaderStyle-Width="30px">
                <ItemStyle HorizontalAlign="Center" Width="30px" />
            </asp:BoundField>
            <asp:BoundField DataField="NewAcct" HeaderText="New Acct. #" SortExpression="NewAcct"
                HeaderStyle-Width="30px">
                <ItemStyle HorizontalAlign="Center" Width="30px" />
            </asp:BoundField>
            <asp:BoundField DataField="UpdatedCardExpMMYY" HeaderText="Card Exp (MMYY)"
                HeaderStyle-Width="30px">
                <ItemStyle HorizontalAlign="Center" Width="30px" />
            </asp:BoundField>
            <asp:BoundField DataField="AccountName" HeaderText="Account Name" SortExpression="AccountName"
                HeaderStyle-Width="40px">
                <ItemStyle HorizontalAlign="Center" Width="40px" />
            </asp:BoundField>
        </Columns>
        <PagerStyle CssClass="pgr" />
        <FooterStyle CssClass="footer" />
        <AlternatingRowStyle CssClass="alt" />
        <PagerSettings Mode="NumericFirstLast" />
    </asp:GridView>
</fieldset>
