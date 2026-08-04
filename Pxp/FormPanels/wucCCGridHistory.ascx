<%@ Control Language="C#" AutoEventWireup="true" Inherits="FormPanels_wucCCGridHistory" Codebehind="wucCCGridHistory.ascx.cs" %>

<asp:GridView ID="grd" runat="server" AllowPaging="False" CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt" AllowSorting="False"  AutoGenerateColumns="False">
    <Columns>
        <asp:BoundField DataField="TransID" HeaderText="TransID" />
        <asp:BoundField DataField="TransDate" HeaderText="Transaction Date" />
        <asp:BoundField DataField="StatusName" HeaderText="Status" />
        <asp:BoundField DataField="TransTypeName" HeaderText="Transaction Type" />
        <asp:BoundField DataField="TransAmount" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HeaderText="Amount" />
    </Columns>
</asp:GridView>

