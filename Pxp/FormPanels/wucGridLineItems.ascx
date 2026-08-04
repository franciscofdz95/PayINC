<%@ Control Language="C#" AutoEventWireup="true" Inherits="FormPanels_wucGridLineItems" Codebehind="wucGridLineItems.ascx.cs" %>

<asp:GridView ID="grd" runat="server" CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"  AutoGenerateColumns="False">
    <Columns>
        <asp:BoundField DataField="Name" HeaderText="Name" />
        <asp:BoundField DataField="ProductCode" HeaderText="ProductCode" />
        <asp:BoundField DataField="Description" HeaderText="Description" />
        <asp:BoundField DataField="UnitCost" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HeaderText="UnitCost" />
        <asp:BoundField DataField="Quantity" ItemStyle-HorizontalAlign="right" HeaderText="Quantity" />
    </Columns>
    <PagerStyle CssClass="pgr" />
    <AlternatingRowStyle CssClass="alt" />
</asp:GridView>