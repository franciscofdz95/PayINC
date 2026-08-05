<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBHistoryGrid" Codebehind="wucCBHistoryGrid.ascx.cs" %>
<asp:BulletedList runat="server" ID="blNotes">
</asp:BulletedList>
<asp:GridView ID="GridView1" AutoGenerateColumns="False" CssClass="mGrid" Font-Names="Verdana"
    CellPadding="3" runat="server" OnRowDataBound="GridView1_RowDataBound">
    <AlternatingRowStyle CssClass="alt" />
    <Columns>
        <asp:TemplateField HeaderText="Trans Type">
            <ItemTemplate>
                <asp:Label ID="lblTT" runat="server" Text='<%# Bind("TxnType") %>'></asp:Label>
                <asp:HyperLink ID="hypTT" runat="server" Text='<%# Bind("TxnType") %>'></asp:HyperLink>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Trans Date">
            <ItemTemplate>
                <asp:Label ID="lblTheDate" runat="server" Text=""></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" />
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Amount">
            <ItemTemplate>
                <asp:Label ID="lblAmount" runat="server" Text='<%# Bind("Amount", "{0:C}") %>'></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Right" />
        </asp:TemplateField>
        <asp:BoundField DataField="CardNumber" Visible="False" HeaderText="Card Number">
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:TemplateField HeaderText="AVS">
            <ItemTemplate>
                <asp:Label ID="lblAvs" runat="server" Text='<%# Bind("Avs") %>'></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" />
        </asp:TemplateField>
        <asp:TemplateField HeaderText="CVV">
            <ItemTemplate>
                <asp:Label ID="lblCvv" runat="server" Text=""></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" />
        </asp:TemplateField>
        <asp:BoundField DataField="AuthCode" HeaderText="Auth Code" />
        <asp:TemplateField Visible="False">
            <ItemTemplate>
                <asp:Button runat="server" ID="btnPositiveMatch" CommandArgument='<%# Bind("UID") %>'
                    CommandName="SetAssign" Visible="false" Text="Set As Original" OnClick="btnPositiveMatch_Click" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
<span>Note: Records highlighted in yellow relates to this case.</span>&nbsp;

