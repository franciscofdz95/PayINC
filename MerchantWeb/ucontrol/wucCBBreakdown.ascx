<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBBreakdown" Codebehind="wucCBBreakdown.ascx.cs" %>
<asp:GridView OnRowDataBound="GridView1_RowDataBound" ID="GridView1" AutoGenerateColumns="False"
    runat="server" OnRowCommand="GridView1_RowCommand" Font-Names="Verdana" Font-Size="X-Small" CssClass="mGrid" 
    CellPadding="3">
    <AlternatingRowStyle CssClass="alt" />
    <Columns>
        <asp:BoundField DataField="CardTypeID" Visible="False" HeaderText="Card Type" />
        <asp:BoundField DataField="CBReasonCode" HeaderText="Reason Code" />
        <asp:BoundField DataField="Description" HeaderText="Description" />
        <asp:BoundField DataField="Type 1 Count" HeaderText="Type 1 Count" >
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:TemplateField HeaderText="Type 1 Amount">
            
            <ItemTemplate>
                <asp:Label ID="Label1" runat="server" Text='<%# Bind("[Type 1 Amount]", "{0:c}") %>'></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Right" />
        </asp:TemplateField>
        <asp:BoundField DataField="Type 2 Count"  HeaderText="Type 2 Count" >
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:TemplateField HeaderText="Type 2 Amount">
           
            <ItemTemplate>
                <asp:Label ID="Label2" runat="server" Text='<%# Bind("[Type 2 Amount]", "{0:c}") %>'></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Right" />
        </asp:TemplateField>
        <asp:BoundField DataField="Type 3 Count"  HeaderText="Type 3 Count" >
            <ItemStyle HorizontalAlign="Right" />
        </asp:BoundField>
        <asp:TemplateField HeaderText="Type 3 Amount">
            
            <ItemTemplate>
                <asp:Label ID="Label3" runat="server" Text='<%# Bind("[Type 3 Amount]", "{0:c}") %>'></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Right" />
        </asp:TemplateField>
    </Columns>
</asp:GridView>
<asp:ObjectDataSource ID="ods" runat="server" SelectMethod="GetReportChargebackBreakdown"
    EnablePaging="False"
    StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
    OnSelecting="odsDocument_Selecting" TypeName="PaymentXP.DataObjects.DataCBCase">
    <SelectParameters>
        <asp:Parameter Name="prms" Type="Object" />
        <%--<asp:Parameter Name="PageSize" Type="Int32" />
        <asp:Parameter Name="CurrentPage" Type="Int32" />--%>
    </SelectParameters>
</asp:ObjectDataSource>
