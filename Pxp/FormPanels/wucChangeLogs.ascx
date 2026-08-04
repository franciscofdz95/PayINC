<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="FormPanels_wucChangeLogs" Codebehind="wucChangeLogs.ascx.cs" %>
<asp:Panel runat="server" ID="pnlRecords">
    <fieldset>
        <legend>
            <asp:Label ID="lblGridTitle" runat="server" Text="Label"></asp:Label>
        </legend>
        <div style="text-align:right;">
            <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label>
        </div>
        <asp:Panel runat="server" ID="pnlChange" ScrollBars="horizontal" Width="99%">
        <asp:GridView ID="grd" CssClass="mGrid changelogouter" AllowPaging="True" runat="server"
            OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="grd_PageIndexChanging"
            ShowFooter="True" AutoGenerateColumns="False">
            <Columns>
                <asp:TemplateField HeaderText="Date Changed" SortExpression="DateAdded">
                    
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("DateAdded", "{0:MM/dd/yyyy}") %>'></asp:Label><br />
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("DateAdded", "{0:hh:mm:ss tt}") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ObjectName" HeaderText="Object Name" SortExpression="ObjectName" />
                <asp:BoundField DataField="ID" HeaderText="ID" SortExpression="ID" />
                <asp:BoundField DataField="UserID" HeaderText="Updated By" SortExpression="UserID" />
                <asp:TemplateField HeaderText="Change" SortExpression="Change">
                    <ItemTemplate>
                        <asp:Literal ID="litChanges" runat="server"></asp:Literal>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle CssClass="pgr" />
            <FooterStyle CssClass="footer" />
            <AlternatingRowStyle CssClass="alt" />
        </asp:GridView>
        <asp:ObjectDataSource ID="odsTransactions" TypeName="DataGridPaging" runat="server" StartRowIndexParameterName="CurrentPage"
            EnablePaging="True" MaximumRowsParameterName="PageSize" OnSelecting="odsTransactions_Selecting">
            <SelectParameters>
                <asp:Parameter Name="prms" Type="Object" />
                <asp:Parameter Name="PageSize" Type="Int32" />
                <asp:Parameter Name="CurrentPage" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </asp:Panel>
    </fieldset>
</asp:Panel>
<asp:Panel runat="server" ID="pnlNoRecords">
    No Records Found.
</asp:Panel>
