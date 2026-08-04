<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucAUSummary" CodeBehind="wucAUSummary.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<%@ Register Src="~/FormPanels/AccountUpdater/wucTokenTransSummary.ascx" TagName="wucTokenTransSummary" TagPrefix="uc3" %>
<uc2:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<fieldset>
    <legend>
        <asp:Label ID="lblGridTitle" runat="server" Text="Update XP Details"></asp:Label></legend>
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" >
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
                    Style="table-layout: fixed;" OnSorting="grd_Sorting" ShowHeaderWhenEmpty="true" OnRowCreated="grdCC_RowCreated">
                    <PagerSettings Mode="NumericFirstLast" PageButtonCount="10" FirstPageText="Prev" LastPageText="Next" />
                    <EmptyDataTemplate>
                        No Records Found....
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:BoundField DataField="PaymentTokenID" HeaderText="Token ID" SortExpression="PaymentTokenID"
                            HeaderStyle-Width="14%">
                            <ItemStyle Width="14%"/>
                        </asp:BoundField>
                        <asp:BoundField DataField="DateUpdated" HeaderText="Date Updated" DataFormatString="{0: MM/dd/yyyy hh:mm tt}"
                            HeaderStyle-Width="20%" SortExpression="DateUpdated">
                            <ItemStyle Width="20%" />
                        </asp:BoundField> 
                        <%-- <asp:BoundField DataField="UpdateType" HeaderText="Update Type"
                            HeaderStyle-Width="16%" SortExpression="UpdateType">
                            <ItemStyle Width="16%" />
                        </asp:BoundField>--%>
                       <%-- <asp:BoundField DataField="OldAcct" HeaderText="Old Value" SortExpression="OldAcct"
                            HeaderStyle-Width="40px">
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="NewAcct" HeaderText="New Value" SortExpression="NewAcct"
                            HeaderStyle-Width="40px">
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
                        </asp:BoundField>--%>

                         <asp:BoundField DataField="StatusTypeName" HeaderText="Update Status"
                            HeaderStyle-Width="25%" SortExpression="ResponseStatus">
                            <ItemStyle Width="25%" />
                        </asp:BoundField>
                        <%-- <asp:TemplateField HeaderText="Response Status">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblResponseStatus" Text='<%# Bind("AUResponseStatusID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <asp:TemplateField HeaderText="Old Value" SortExpression="OldAcct">
                            <ItemTemplate>
                                <table style="border: 0px; padding: 0; margin: 0px;" runat="server" id="tbCard">
                                    <tr>
                                        <td style="border: 0px; padding: 0; margin: 0px;">
                                            <asp:Literal runat="server" ID="litCard"></asp:Literal>
                                        </td>
                                        <td style="border: 0px; padding: 0; margin: 0px;">
                                            <asp:Label runat="server" ID="lblAccountNumber" Text='<%# Bind("OldAcct") %>'></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                            <ItemStyle Width="35px" CssClass="togglefields" />
                        </asp:TemplateField>



            <asp:TemplateField HeaderText="New Value" SortExpression="NewAcct">
                <ItemTemplate>
                    <table style="border: 0px; padding: 0; margin: 0px;" runat="server" id="tbCard1">
                        <tr>
                            <td style="border: 0px; padding: 0; margin: 0px;">
                                <asp:Literal runat="server" ID="litCard1"></asp:Literal>
                            </td>
                            <td style="border: 0px; padding: 0; margin: 0px;">
                                <asp:Label runat="server" ID="lblAccountNumber1" Text='<%# Bind("NewAcct") %>'></asp:Label>
                            </td>
                        </tr>
                    </table>
                </ItemTemplate>
                <ItemStyle Width="35px" CssClass="togglefields" />
            </asp:TemplateField>
                      <%--  <asp:TemplateField HeaderText="Total Attempts"
                            HeaderStyle-Width="30px">
                            <ItemStyle HorizontalAlign="Center" Width="28px" />
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="Attempt" CommandName="View" Text='<%#Eval("Attempts") %>' CommandArgument='<%#Eval("PaymentTokenID") %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Amount" HeaderText="Amount of Total Attempts" DataFormatString="{0:N}"
                            HeaderStyle-Width="40px">
                            <ItemStyle HorizontalAlign="Center" Width="28px" />
                        </asp:BoundField>--%>
                        
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <FooterStyle CssClass="footer" />
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerSettings Mode="NumericFirstLast" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage" SelectMethod="GetAUSummaryPaging"
                    SelectCountMethod="GetAUSummaryPagingRowCount" TypeName="DataGridPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                        <asp:Parameter Name="ControlID" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <ig:WebDialogWindow ID="dlgTransaction" runat="server" Height="600px" Font-Size="12px"
                    InitialLocation="Centered" Modal="True" Width="720px" WindowState="Hidden">
                    <ContentPane ScrollBars="Auto">
                        <Template>
                             <uc3:wucTokenTransSummary ID="grdSummary" runat="server" />
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Update XP Transactions">
                    </Header>
                </ig:WebDialogWindow>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:Panel ID="pnlExport" runat="server" Height="" Width="" Visible="false">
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
    </asp:Panel>
   <%-- <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>--%>
    <asp:GridView ID="gvExport" AutoGenerateColumns="False" runat="server" OnRowDataBound="gvExport_RowDataBound">
        <Columns>
            <asp:BoundField DataField="PaymentTokenID" HeaderText="Token ID" SortExpression="PaymentTokenID"
                HeaderStyle-Width="100px">
                <ItemStyle Width="100px" CssClass="text" />
            </asp:BoundField>
            <asp:BoundField DataField="DateUpdated" HeaderText="Date Updated" DataFormatString="{0: MM/dd/yyyy hh:mm tt}"
                HeaderStyle-Width="45px" SortExpression="DateUpdated">
                <ItemStyle Width="45px" />
            </asp:BoundField>
            <asp:BoundField DataField="StatusTypeName" HeaderText="Update Status"
                HeaderStyle-Width="45px" SortExpression="UpdateType">
                <ItemStyle Width="45px" />
            </asp:BoundField>
            <asp:BoundField DataField="OldAcct" HeaderText="Old Value" SortExpression="OldAcct"
                HeaderStyle-Width="40px">
                <ItemStyle HorizontalAlign="Center" Width="40px" />
            </asp:BoundField>
            <asp:BoundField DataField="NewAcct" HeaderText="New Value" SortExpression="NewAcct"
                HeaderStyle-Width="40px">
                <ItemStyle HorizontalAlign="Center" Width="40px" />
            </asp:BoundField>
          <%--  <asp:BoundField DataField="Attempts" HeaderText="Total Attempts"
                HeaderStyle-Width="28px">
                <ItemStyle HorizontalAlign="Center" Width="28px" />
            </asp:BoundField>
            <asp:BoundField DataField="Amount" HeaderText="Amount of Total Attempts"  DataFormatString="{0:N}"
                HeaderStyle-Width="28px">
                <ItemStyle HorizontalAlign="Center" Width="28px" />
            </asp:BoundField>--%>
        </Columns>
        <PagerStyle CssClass="pgr" />
        <FooterStyle CssClass="footer" />
        <AlternatingRowStyle CssClass="alt" />
        <PagerSettings Mode="NumericFirstLast" />
    </asp:GridView>

</fieldset>
