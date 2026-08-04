<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucCCRecurringGrid2" Codebehind="wucCCRecurringGrid2.ascx.cs" %>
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
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True" 
                    OnSorting="grd_Sorting" ShowFooter="True" OnDataBinding="grd_DataBinding" Style="table-layout: fixed;" >
                    <Columns>
                        <asp:TemplateField HeaderText="Action" HeaderStyle-Width="72px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk1" runat="server" Text="Enable" CssClass="fxpslideron" CausesValidation="false" /> 
                            </ItemTemplate>
                            <ItemStyle Width="72px" HorizontalAlign="Left" Wrap="False" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ID" SortExpression="Recur_ID" HeaderStyle-Width="43px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkTransID" runat="server" CommandName="TransID" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="45px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="DateCreated" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}" HeaderStyle-Width="60px"
                            SortExpression="DateCreated">
                            <ItemStyle Width="60px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Acct. #" SortExpression="CCNumMask" HeaderStyle-Width="80px">
                            <ItemTemplate>
                                <table style="border: 0px; padding: 0; margin: 0px;">
                                    <tr>
                                        <td style="border: 0px; padding: 0; margin: 0px;">
                                            <asp:Literal runat="server" ID="litCard"></asp:Literal></td>
                                        <td style="border: 0px; padding: 0; margin: 0px;">
                                            <asp:Label ID="lblCCNumMask" runat="server" Text='<%# Bind("CCNumMask") %>'></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                            <ItemStyle Width="85px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Account Name" SortExpression="Name" HeaderStyle-Width="70px">
                            <ItemTemplate>
                                 <div style="word-break:break-all;word-wrap:break-word; ">
                                    <asp:HyperLink ID="hypName" runat="server" Text='<%# Bind("Name") %>'></asp:HyperLink></div>
                            </ItemTemplate>
                            <ItemStyle Width="80px" HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" SortExpression="Amount" HeaderStyle-Width="45px">
                            <ItemStyle Width="45px" HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Description" HeaderText="Schedule Desc" SortExpression="Description" HeaderStyle-Width="60px">
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:MM/dd/yy}" HeaderStyle-Width="43px"
                            SortExpression="StartDate">
                            <ItemStyle Width="45px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="EndDate" HeaderText="End Date" DataFormatString="{0:MM/dd/yy}" HeaderStyle-Width="43px"
                            SortExpression="EndDate">
                            <ItemStyle Width="45px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Next Charge" SortExpression="ScheduleDate" HeaderStyle-Width="43px">
							<ItemStyle Width="45px" />
							<ItemTemplate>
								<asp:Literal ID="ltlNextCharge" runat="server" />
							</ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PurchaseCode" HeaderText="Purchase Order" Visible="False" />
                        <asp:BoundField DataField="ExpMMYY" HeaderText="Card Expiration Date" Visible="False" />
                        <asp:BoundField DataField="BillingAddress" HeaderText="Billing Address" Visible="False" />
                        <asp:BoundField DataField="BillingCity" HeaderText="Billing City" Visible="False" />
                        <asp:BoundField DataField="BillingState" HeaderText="Billing State" Visible="False" />
                        <asp:BoundField DataField="BillingZip" HeaderText="Billing Zip" Visible="False" />
                        <asp:BoundField DataField="BillingPhone" HeaderText="Billing Phone" Visible="False" />
                        <asp:BoundField DataField="BillingFax" HeaderText="Billing Fax" Visible="False" />
                        <asp:BoundField DataField="BillingEmail" HeaderText="Billing Email" Visible="False" />
                        <asp:BoundField DataField="BillingCountry" HeaderText="Billing Country" Visible="False" />
                        <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" Visible="False" />
                        <asp:BoundField DataField="Name" HeaderText="Customer Name" Visible="False" />
                        <asp:BoundField DataField="CustomInfo1" HeaderText="Custom Info 1" Visible="False" />
                        <asp:BoundField DataField="CustomInfo2" HeaderText="Custom Info 2" Visible="False" />
                        <asp:BoundField DataField="CustomInfo3" HeaderText="Custom Info 3" Visible="False" />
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
                </td>
            </tr>
            <tr>
                <td align="right">
                    Note: Export contains additional fields.
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>    
    <asp:GridView ID="gvExport" AutoGenerateColumns="False"
        ShowFooter="true" OnRowDataBound="gvExport_RowDataBound" runat="server">
        <Columns>
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton ID="lnk1" runat="server" Text="Enable" CssClass="fxpslideron" CausesValidation="false" />
                </ItemTemplate>
                <ItemStyle Width="50px" HorizontalAlign="Left" Wrap="False" />
            </asp:TemplateField>
            <asp:BoundField HeaderText="ID" SortExpression="Recur_ID" DataField="Recur_ID">
                <ItemStyle Width="50px" />
            </asp:BoundField>
            <asp:BoundField DataField="DateCreated" HeaderText="Time" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}"
                SortExpression="DateCreated">
                <ItemStyle Width="75px" />
            </asp:BoundField>
            <asp:BoundField HeaderText="Acct. #" SortExpression="CCNumMask" DataField="CCNumMask">
                <ItemStyle Width="55px" />
            </asp:BoundField>
            <asp:BoundField HeaderText="Account Name" SortExpression="Name" DataField="Name"></asp:BoundField>
            <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}">
                <ItemStyle Width="55px" HorizontalAlign="Right" />
            </asp:BoundField>
            <asp:BoundField DataField="Description" HeaderText="Schedule Description" SortExpression="Description">
                <ItemStyle Width="85px" />
            </asp:BoundField>
            <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:MM/dd/yy}"
                SortExpression="StartDate">
                <ItemStyle Width="50px" />
            </asp:BoundField>
            <asp:BoundField DataField="EndDate" HeaderText="End Date" DataFormatString="{0:MM/dd/yy}"
                SortExpression="EndDate">
                <ItemStyle Width="50px" />
            </asp:BoundField>
            <asp:BoundField HeaderText="Next Charge" SortExpression="ScheduleDate">
                <ItemStyle Width="50px" />
            </asp:BoundField>
            <asp:BoundField DataField="PurchaseCode" HeaderText="Purchase Order" />
            <asp:BoundField DataField="ExpMMYY" HeaderText="Card Expiration Date" />
            <asp:BoundField DataField="BillingAddress" HeaderText="Billing Address" />
            <asp:BoundField DataField="BillingCity" HeaderText="Billing City" />
            <asp:BoundField DataField="BillingState" HeaderText="Billing State" />
            <asp:BoundField DataField="BillingZip" HeaderText="Billing Zip" />
            <asp:BoundField DataField="BillingPhone" HeaderText="Billing Phone" />
            <asp:BoundField DataField="BillingFax" HeaderText="Billing Fax" />
            <asp:BoundField DataField="BillingEmail" HeaderText="Billing Email" />
            <asp:BoundField DataField="BillingCountry" HeaderText="Billing Country" />
            <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" />
            <asp:BoundField DataField="Name" HeaderText="Customer Name" />
            <asp:BoundField DataField="CustomInfo1" HeaderText="Custom Info 1" />
            <asp:BoundField DataField="CustomInfo2" HeaderText="Custom Info 2" />
            <asp:BoundField DataField="CustomInfo3" HeaderText="Custom Info 3" />
            <asp:BoundField DataField="CustomInfo4" HeaderText="Custom Info 4"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo5" HeaderText="Custom Info 5"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo6" HeaderText="Custom Info 6"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo7" HeaderText="Custom Info 7"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo8" HeaderText="Custom Info 8"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo9" HeaderText="Custom Info 9"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo10" HeaderText="Custom Info 10"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo11" HeaderText="Custom Info 11"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo12" HeaderText="Custom Info 12"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo13" HeaderText="Custom Info 13"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo14" HeaderText="Custom Info 14"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo15" HeaderText="Custom Info 15"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo16" HeaderText="Custom Info 16"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo17" HeaderText="Custom Info 17"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo18" HeaderText="Custom Info 18"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo19" HeaderText="Custom Info 19"></asp:BoundField>
            <asp:BoundField DataField="CustomInfo20" HeaderText="Custom Info 20"></asp:BoundField>
        </Columns>
    </asp:GridView>
</fieldset>
