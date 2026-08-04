<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucCustomers" CodeBehind="wucCustomers.ascx.cs" %>
<asp:Panel runat="server" DefaultButton="btnSearch" ID="defaultPanel">
    <fieldset style="font-size: 11px;">
        <legend>
            <asp:Label ID="lblGridTitle" runat="server" Text="Label"></asp:Label></legend>
        <table width="100%">
            <tr>
                <td>
                    <table width="100%">
                        <tr>
                            <td class="lblRight">
                                <b>ID:</b></td>
                            <td>
                                <asp:TextBox ID="txtCustomerID" runat="server" Width="125px" MaxLength="50"></asp:TextBox>
                                <asp:DropDownList ID="CustomerIDOperator" runat="server">
                                    <asp:ListItem Value="START">Starts With</asp:ListItem>
                                    <asp:ListItem Value="LIKE">Contains In</asp:ListItem>
                                    <asp:ListItem Value="EQUAL">Equal To</asp:ListItem>
                                </asp:DropDownList></td>
                            <td class="lblRight"></td>
                            <td class="lblRight">
                                <b>Card No:</b></td>
                            <td>
                                <asp:TextBox ID="txtCardNumber" runat="server" MaxLength="50" Width="125px"></asp:TextBox></td>
                            <td>
                                <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click"
                                    CausesValidation="False" Width="85px" /></td>
                        </tr>
                        <tr>
                            <td class="lblRight">
                                <b>Name:</b></td>
                            <td>
                                <asp:TextBox ID="txtCustomerName" runat="server" Width="125px" MaxLength="50"></asp:TextBox>
                                <asp:DropDownList ID="CustomerNameOperator" runat="server">
                                    <asp:ListItem Value="START">Starts With</asp:ListItem>
                                    <asp:ListItem Value="LIKE">Contains In</asp:ListItem>
                                    <asp:ListItem Value="EQUAL">Equal To</asp:ListItem>
                                </asp:DropDownList></td>
                            <td class="lblRight"></td>
                            <td class="lblRight">
                                <b>Acct No:</b></td>
                            <td>
                                <asp:TextBox ID="txtAccountNumber" runat="server" MaxLength="50" Width="125px"></asp:TextBox></td>
                            <td>
                                <asp:Button ID="btnClear" CssClass="button" runat="server" Text="Clear"
                                    CausesValidation="False" Width="85px" OnClick="btnClear_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="lblRight"></td>
            </tr>
        </table>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
            <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                OnSorting="grd_Sorting" DataKeyNames="UID">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkUID" runat="server" CommandName="UID" CausesValidation="false">Select</asp:LinkButton>
                        </ItemTemplate>
                        <ItemStyle Width="40px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="CustomerID" HeaderText="ID" SortExpression="CustomerID" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Name" SortExpression="CustomerName" />
                    <asp:BoundField DataField="CardNumberMask" HeaderText="Card No" SortExpression="CardNumberMask" />
                    <asp:BoundField DataField="AccountNumberMask" HeaderText="Bank Acct No" SortExpression="AccountNumberMask" />
                </Columns>
                <PagerStyle CssClass="pgr" />
                <FooterStyle CssClass="footer" />
                <AlternatingRowStyle CssClass="alt" />
                <PagerSettings Mode="NumericFirstLast" />
            </asp:GridView>
            <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
                TypeName="DataGridPaging" SelectCountMethod="GetCustomersPagingRowCount" SelectMethod="GetCustomersPaging">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                    <asp:Parameter Name="PageSize" Type="Int32" />
                    <asp:Parameter Name="CurrentPage" Type="Int32" />
                    <asp:Parameter Name="ControlID" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
        <table width="100%">
            <tr>
                <td class="lblRight">
                    <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label></td>
            </tr>
        </table>
    </fieldset>
</asp:Panel>
