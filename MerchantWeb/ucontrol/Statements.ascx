<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_Statements" Codebehind="Statements.ascx.cs" %>
<asp:GridView ID="grdStatements" runat="server" AutoGenerateColumns="False" ShowFooter="True"
    OnRowDataBound="grdStatements_RowDataBound" CssClass="mGrid">
    <PagerStyle CssClass="pgr" />
    <AlternatingRowStyle CssClass="alt" />
    <FooterStyle CssClass="footer" />
    <Columns>
        <asp:BoundField DataField="Year" HeaderText="Year" />
        <asp:BoundField DataField="Month" HeaderText="Month" />
        <asp:HyperLinkField DataNavigateUrlFields="View" DataTextField="View" Target="_blank" />
    </Columns>
</asp:GridView>
