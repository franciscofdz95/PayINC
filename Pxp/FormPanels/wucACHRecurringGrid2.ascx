<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucACHRecurringGrid2" Codebehind="wucACHRecurringGrid2.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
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
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label></ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="grd" EventName="RowCommand" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    OnSorting="grd_Sorting" ShowFooter="True" OnDataBinding="grd_DataBinding">
                    <Columns>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk1" runat="server" Text="Enable" CssClass="fxpslideron" CausesValidation="false" />
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="Left" Wrap="False" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ID" SortExpression="Recur_ID">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkTransID" runat="server" CommandName="TransID" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="DateAdded" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}"
                            SortExpression="DateAdded">
                            <ItemStyle Width="80px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="MaskedAccountNo" HeaderText="Acct. #" SortExpression="MaskedAccountNo">
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Account Name" SortExpression="NameOnAccount">
                            <ItemTemplate>
                                <asp:HyperLink ID="hypNameOnAccount" runat="server"></asp:HyperLink>
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" SortExpression="Amount">
                            <ItemStyle Width="65px" HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Description" HeaderText="Schedule Description" SortExpression="Description">
                            <ItemStyle Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:MM/dd/yy}"
                            SortExpression="StartDate">
                            <ItemStyle Width="50px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="EndDate" HeaderText="End Date" DataFormatString="{0:MM/dd/yy}"
                            SortExpression="EndDate">
                            <ItemStyle Width="50px" />
                        </asp:BoundField>
                        <asp:TemplateField SortExpression="Schedule_Date" HeaderText="Next Charge">
							<ItemTemplate>
								<asp:Literal ID="ltlNextCharge" runat="server" />
							</ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PurchaseCode" HeaderText="Purchase Order" Visible="False"
                            ItemStyle-CssClass="togglehiddenfields" />
                        <asp:BoundField DataField="BillingAddress" HeaderText="Billing Address" Visible="False" />
                        <asp:BoundField DataField="BillingCity" HeaderText="Billing City" Visible="False" />
                        <asp:BoundField DataField="BillingState" HeaderText="Billing State" Visible="False" />
                        <asp:BoundField DataField="BillingZip" HeaderText="Billing Zip" Visible="False" />
                        <asp:BoundField DataField="BillingPhone" HeaderText="Billing Phone" Visible="False" />
                        <asp:BoundField DataField="BillingFax" HeaderText="Billing Fax" Visible="False" />
                        <asp:BoundField DataField="BillingEmail" HeaderText="Billing Email" Visible="False" />
                        <asp:BoundField DataField="BillingCountry" HeaderText="Billing Country" Visible="False" />
                        <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" Visible="False" />
                        <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" Visible="False" />
                        <asp:BoundField DataField="CustomInfo1" HeaderText="Custom Info 1" Visible="False" />
                        <asp:BoundField DataField="CustomInfo2" HeaderText="Custom Info 2" Visible="False" />
                        <asp:BoundField DataField="CustomInfo3" HeaderText="Custom Info 3" Visible="False" />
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
                <ig:WebDialogWindow ID="dlgTransaction" runat="server" Height="500px" Width="610px"
                    Modal="True" InitialLocation="Centered" WindowState="Hidden">
                    <ContentPane>
                        <Template>
                            <uc1:wucTransactionCCReadOnly ID="pnlTransaction" runat="server" />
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
                    <asp:Button ID="btnExport" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExport_Click" />
                </td></tr><tr>
                <td>
                    Note: Export contains additional fields.
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>
</fieldset>
