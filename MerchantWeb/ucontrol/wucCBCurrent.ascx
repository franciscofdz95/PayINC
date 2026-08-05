<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBCurrent" Codebehind="wucCBCurrent.ascx.cs" %>
<asp:GridView OnRowDataBound="GridView1_RowDataBound" ID="GridView1" AutoGenerateColumns="False"
    ShowHeader="true" runat="server" OnRowCommand="GridView1_RowCommand" DataSourceID=""
    CssClass="mGrid" Font-Names="Verdana" Font-Size="X-Small" CellPadding="3">
    <AlternatingRowStyle CssClass="alt" />
    <HeaderStyle Font-Size="x-Small" />
    <Columns>
        <asp:BoundField DataField="CBReasonCode" HeaderText="Reason Code" />
        <asp:BoundField DataField="description" HeaderText="Description" />
        <asp:BoundField DataField="NEW" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" HeaderText="New" />
        <asp:BoundField DataField="PENDING" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" HeaderText="Pending" />
        <asp:BoundField DataField="INPROCESS" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" HeaderText="In Process" />
        <asp:BoundField DataField="SENTTOBANK" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" HeaderText="Sent to Bank" />
        <asp:BoundField DataField="WON" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" HeaderText="Won" />
        <asp:BoundField DataField="LOST" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" HeaderText="Lost" />
        <asp:BoundField DataField="ACCEPTED" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" HeaderText="Accepted" />
    </Columns>
</asp:GridView>
<asp:ObjectDataSource ID="ods" runat="server" SelectMethod="GetReportChargebackCurrent"
    EnablePaging="False" StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
    OnSelecting="odsDocument_Selecting" TypeName="PaymentXP.DataObjects.DataCBCase">
    <SelectParameters>
        <asp:Parameter Name="prms" Type="Object" />
    </SelectParameters>
</asp:ObjectDataSource>
