<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucApiSection.ascx.cs" Inherits="MerchantWeb.ucontrol.wucApiSection" %>
<p>
    <b>Resource Url:</b>
    <asp:Label runat="server" ID="lblUrl"></asp:Label>
</p>
<p>
    <b>Name:</b>
    <asp:Label runat="server" ID="lblName"></asp:Label>
</p>
<p>
    <b>Description:</b>
    <asp:Label runat="server" ID="lblDescription"></asp:Label>
</p>
<p>
    <b>Method:</b>
    <asp:Label runat="server" ID="lblMethod"></asp:Label>
</p>

<h3>Request</h3>

<asp:GridView ID="gvRequest" AutoGenerateColumns="False" CssClass="mGrid" OnRowDataBound="gvRequest_RowDataBound" runat="server">
    <Columns>
        <asp:BoundField DataField="ExternalName" HeaderText="Parameter" />
        <asp:TemplateField HeaderText="Is Required">
            <ItemTemplate>
                <asp:Label ID="lblIsRequired" runat="server"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Data Type">
            <ItemTemplate>
                <asp:Label runat="server" ID="lblDataType"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="DefaultValue" HeaderText="Default Value" />
        <asp:TemplateField HeaderText="Description">
           
            <ItemTemplate>
                <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Description") %>'></asp:Label>

                <asp:HyperLink id="hypMore" runat="server" visible="false">See Possible Values</asp:HyperLink>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <EmptyDataTemplate>
        No additional request parameters required.
    </EmptyDataTemplate>
    <AlternatingRowStyle CssClass="alt" />
</asp:GridView>


<asp:Panel runat="server" ID="pnlResponse" Visible="false">
    <h3>Response</h3>
    <div>
        <p>On Success: HTTP Status: 200 (OK)</p>
        <asp:GridView ID="gvResponse" AutoGenerateColumns="False" CssClass="mGrid" runat="server">
            <Columns>
                <asp:BoundField DataField="ExternalName" HeaderText="Field Name" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:BoundField DataField="HasChildren" HeaderText="Is Nested" />
            </Columns>
            <AlternatingRowStyle CssClass="alt" />
            <EmptyDataTemplate>
                No response fields.
            </EmptyDataTemplate>
        </asp:GridView>
        <asp:PlaceHolder ID="ph" runat="server"></asp:PlaceHolder>
        <br />
        <p>On Error: HTTP Status: 400 (Bad Request). See <a href="#menu_errorresponses">Error Responses</a></p>
    </div>

</asp:Panel>
