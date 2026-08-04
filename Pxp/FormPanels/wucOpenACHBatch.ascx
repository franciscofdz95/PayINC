<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="FormPanels_wucOpenACHBatch" Codebehind="wucOpenACHBatch.ascx.cs" %>
<div class="pageheader">
    &nbsp;Open ACH Batch
</div>
<asp:GridView ID="grdOpenACH" runat="server" AllowPaging="True" AutoGenerateColumns="False"
    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
    DataSourceID="odsOpenACHBatch" AllowSorting="True">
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
    </Columns>
    <PagerStyle CssClass="pgr" />
    <FooterStyle CssClass="footer" />
    <AlternatingRowStyle CssClass="alt" />
</asp:GridView>
<asp:ObjectDataSource ID="odsOpenACHBatch" runat="server" MaximumRowsParameterName=""
    OnSelecting="odsOpenACHBatch_Selecting" StartRowIndexParameterName="" TypeName="PaymentXP.DataObjects.DataAchTransaction"
    SelectMethod="GetOpenBatch">
    <SelectParameters>
        <asp:Parameter Name="prms" Type="Object" />
    </SelectParameters>
</asp:ObjectDataSource>
<br />
<asp:Label ID="lblNodata" runat="server" Text="No data..."></asp:Label>