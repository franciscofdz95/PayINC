<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="FormPanels_wucOpenCCBatch" Codebehind="wucOpenCCBatch.ascx.cs" %>
<div class="pageheader">
    &nbsp;Open Credit Card Batch
</div>
<asp:GridView ID="grdOpenCC" runat="server" AllowPaging="True" AutoGenerateColumns="False"
    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
    DataSourceID="odsOpenCCBatch" AllowSorting="True" OnInit="grdOpenCC_Init" OnRowCommand="grdOpenCC_RowCommand">
    <Columns>
        <asp:TemplateField HeaderText="Type">
            <ItemTemplate>
                <asp:Label ID="Label1" runat="server" Text="Open Batch"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="Debit" HeaderText="Sales Amount" DataFormatString="{0:N}"
            SortExpression="Debit">
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:BoundField DataField="Debit Count" HeaderText="Sales Count" SortExpression="Debit Count">
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:BoundField DataField="Credit" HeaderText="Credit Amount" DataFormatString="{0:N}"
            SortExpression="Credit">
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:BoundField DataField="Credit Count" HeaderText="Credit Count" SortExpression="Credit Count">
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:BoundField DataField="Net Amount" HeaderText="Net Amount" DataFormatString="{0:N}"
            SortExpression="Net Amount">
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
                <asp:Button ID="btnClose" runat="server" Text="Close Batch" CssClass="button" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerStyle CssClass="pgr" />
    <FooterStyle CssClass="footer" />
    <AlternatingRowStyle CssClass="alt" />
</asp:GridView>
<asp:ObjectDataSource ID="odsOpenCCBatch" runat="server" MaximumRowsParameterName=""
    OnSelecting="odsOpenCCBatch_Selecting" StartRowIndexParameterName="" TypeName="PaymentXP.DataObjects.DataCreditCardTransaction"
    SelectMethod="GetOpenBatch">
    <SelectParameters>
        <asp:Parameter Name="prms" Type="Object" />
    </SelectParameters>
</asp:ObjectDataSource>
<br />
<asp:Label ID="lblNodata" runat="server" Text="No data..."></asp:Label>