<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucMerchants" Codebehind="wucMerchants.ascx.cs" %>
<fieldset id="fsMerchant" runat="server">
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
                <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label></td>
        </tr>
    </table>
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false" HorizontalAlign="left">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    OnSorting="grd_Sorting">
                    <Columns>
                        <asp:TemplateField HeaderText="ZID" SortExpression="ID">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkZID" runat="server" CommandName="ZID" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="45px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="BusinessDBAName" HeaderText="DBA Name" SortExpression="BusinessDBAName">
                            <ItemStyle Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BusinessLegalName" HeaderText="Legal Name" SortExpression="BusinessLegalName">
                            <ItemStyle Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SettlePlatformMid" HeaderText="MID" SortExpression="SettlePlatformMid">
                            <ItemStyle Width="75px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="AgentFullName" HeaderText="Agent Name" SortExpression="AgentFullName">
                            <ItemStyle Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status">
                            <ItemStyle Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="DateCreated" HeaderText="Date" DataFormatString="{0:MM-dd-yy}"
                            SortExpression="DateCreated" Visible="false">
                            <ItemStyle Width="75px" />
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
                    </SelectParameters>
                </asp:ObjectDataSource>
            </ContentTemplate>
        </asp:UpdatePanel>
        <table style="width: 100%;">
            <tr>
                <td align="right">
                    Page Size:
                    <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                        <asp:ListItem Selected="True">10</asp:ListItem>
                        <asp:ListItem>15</asp:ListItem>
                        <asp:ListItem>25</asp:ListItem>
                        <asp:ListItem>50</asp:ListItem>
                    </asp:DropDownList></td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true" HorizontalAlign="left">
        No data...
    </asp:Panel>
</fieldset>
